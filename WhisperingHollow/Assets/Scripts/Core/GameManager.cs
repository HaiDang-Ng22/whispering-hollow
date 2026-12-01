using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using BenVang.Data;
using BenVang.Save;
using BenVang.Player;
using BenVang.Gameplay;
using BenVang.Audio;
using BenVang.World;
using BenVang.AI;

namespace BenVang.Core
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; } = GameState.MainMenu;
        public ChapterId CurrentChapter { get; private set; } = ChapterId.Chapter1_CaTruc;
        public ObjectiveDefinition CurrentObjective { get; private set; }
        public GameSettingsData Settings { get; private set; }
        public EndingDefinition ActiveEnding { get; private set; }
        public string CurrentZoneName { get; private set; } = "Trạm Liên Lạc Mộc Hóa";

        private readonly HashSet<string> storyFlags = new HashSet<string>();
        private readonly HashSet<string> completedObjectives = new HashSet<string>();

        private Vector3 checkpointPos = new Vector3(-1.05f, 0.22f, 0.45f);
        private float checkpointYaw = 180f;
        private string checkpointId = "station_start";
        private WaterLevelState checkpointWater = WaterLevelState.Normal;

        public PlayerController Player { get; private set; }
        public ClueJournalManager Journal { get; private set; }
        public DialogueManager Dialogue { get; private set; }
        public RadioController Radio { get; private set; }
        public WaterLevelController Water { get; private set; }
        public BoatController Boat { get; private set; }
        public EntityAIController Entity { get; private set; }
        public ProceduralAudioManager Audio { get; private set; }
        public BenVangWorldBuilder WorldBuilder { get; private set; }

        private bool skipMenuOnBoot;
        private float caughtTimer;

        public void Initialize(
            PlayerController player,
            ClueJournalManager journal,
            DialogueManager dialogue,
            RadioController radio,
            WaterLevelController water,
            BoatController boat,
            EntityAIController entity,
            ProceduralAudioManager audio,
            BenVangWorldBuilder worldBuilder,
            bool startDirectly = false)
        {
            Instance = this;
            BenVangCatalog.EnsureInitialized();
            Settings = SaveSystem.LoadSettings();

            Player = player;
            Journal = journal;
            Dialogue = dialogue;
            Radio = radio;
            Water = water;
            Boat = boat;
            Entity = entity;
            Audio = audio;
            WorldBuilder = worldBuilder;
            skipMenuOnBoot = startDirectly;

            ApplySettingsToSystems();

            if (skipMenuOnBoot)
            {
                StartNewGame();
            }
            else
            {
                SetState(GameState.MainMenu);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            BenVangCatalog.EnsureInitialized();
            if (Settings == null) Settings = SaveSystem.LoadSettings();
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            if (CurrentState == GameState.Caught)
            {
                caughtTimer -= Time.deltaTime;
                if (caughtTimer <= 0f)
                {
                    RespawnAtCheckpoint();
                }
                return;
            }

            if (kb.tabKey.wasPressedThisFrame)
            {
                if (CurrentState == GameState.Playing)
                {
                    SetState(GameState.Journal);
                }
                else if (CurrentState == GameState.Journal)
                {
                    SetState(GameState.Playing);
                }
            }

            if (kb.escapeKey.wasPressedThisFrame)
            {
                if (CurrentState == GameState.Playing)
                {
                    SetState(GameState.Paused);
                }
                else if (CurrentState == GameState.Paused || CurrentState == GameState.Journal || CurrentState == GameState.RadioTuner)
                {
                    SetState(GameState.Playing);
                }
            }
        }

        public void SetState(GameState next)
        {
            if (CurrentState == next && next != GameState.MainMenu) return;
            var prev = CurrentState;
            CurrentState = next;

            bool lockCursor = next == GameState.Playing;
            Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockCursor;

            Time.timeScale = (next == GameState.Paused) ? 0f : 1f;
            GameEvents.RaiseGameStateChanged(prev, next);
        }

        public void StartNewGame()
        {
            storyFlags.Clear();
            completedObjectives.Clear();
            ActiveEnding = null;

            Journal.ResetAll();
            Radio.ResetAll();
            WorldBuilder.ResetWorldInteractiveState();
            Water.SetWaterLevel(WaterLevelState.Normal, immediate: true, silent: true);

            checkpointPos = new Vector3(-1.05f, 0.22f, 0.45f);
            checkpointYaw = 180f;
            checkpointId = "station_start";
            checkpointWater = WaterLevelState.Normal;

            if (Boat != null) Boat.ResetBoatPosition();
            if (Player != null)
            {
                Player.ExitBoatImmediate();
                Player.TeleportTo(checkpointPos, checkpointYaw);
                Player.SetLantern(true, silent: true);
            }
            if (Entity != null) Entity.ForceReset();

            // Starting item: oil lantern
            Journal.AddItem("item_lantern", silent: true);

            SetChapter(ChapterId.Chapter1_CaTruc);
            SetObjective("obj_ch1_radio");
            SetZone("Trạm Liên Lạc Mộc Hóa");
            SetState(GameState.Playing);

            GameEvents.RaiseNotification(
                "MỘC HÓA · 1998",
                "Ca trực 23:47. Mưa tạnh nhưng nước kênh vẫn dâng. Hãy kiểm tra máy vô tuyến trên bàn trực.",
                6.5f);
        }

        public bool SaveCurrentGame(out string error)
        {
            if (Player == null)
            {
                error = "Không tìm thấy người chơi.";
                return false;
            }

            var data = new SaveData
            {
                currentChapter = (int)CurrentChapter,
                waterLevel = (int)Water.CurrentLevel,
                checkpointId = checkpointId,
                currentObjectiveId = CurrentObjective != null ? CurrentObjective.id : "obj_ch1_radio",
                playerPosition = new[] { Player.transform.position.x, Player.transform.position.y, Player.transform.position.z },
                playerYaw = Player.GetYaw(),
                boatPosition = Boat != null
                    ? new[] { Boat.transform.position.x, Boat.transform.position.y, Boat.transform.position.z }
                    : new float[3],
                boatYaw = Boat != null ? Boat.transform.eulerAngles.y : 0f,
                inBoat = Player.IsInBoat,
                lanternOn = Player.IsLanternOn,
                doorOpen = WorldBuilder.IsDoorOpen,
                stationLightsOn = WorldBuilder.AreStationLightsOn,
                collectedClueIds = Journal.GetCollectedClueIds().ToArray(),
                collectedItemIds = Journal.GetCollectedItemIds().ToArray(),
                completedObjectiveIds = completedObjectives.ToArray(),
                storyFlags = storyFlags.ToArray(),
                heardRadioIds = Radio.GetHeardSignalIds().ToArray()
            };

            bool ok = SaveSystem.SaveGame(data, out error);
            if (ok)
            {
                GameEvents.RaiseGameSaved();
                GameEvents.RaiseNotification("HỆ THỐNG", "Đã ghi sổ lưu tiến trình tại " + CurrentZoneName + ".", 3.2f);
            }
            return ok;
        }

        public bool LoadSavedGame(out string error)
        {
            if (!SaveSystem.TryLoadGame(out var data, out error))
            {
                return false;
            }

            storyFlags.Clear();
            foreach (var f in data.storyFlags ?? new string[0]) storyFlags.Add(f);

            completedObjectives.Clear();
            foreach (var o in data.completedObjectiveIds ?? new string[0]) completedObjectives.Add(o);

            Journal.RestoreFromSave(data.collectedClueIds, data.collectedItemIds);
            Radio.RestoreFromSave(data.heardRadioIds);
            WorldBuilder.RestoreInteractiveState(data.doorOpen, data.stationLightsOn);
            Water.SetWaterLevel((WaterLevelState)Mathf.Clamp(data.waterLevel, 0, 2), immediate: true, silent: true);

            if (Boat != null && data.boatPosition != null && data.boatPosition.Length >= 3)
            {
                Boat.SetBoatTransform(
                    new Vector3(data.boatPosition[0], data.boatPosition[1], data.boatPosition[2]),
                    data.boatYaw);
            }

            if (Player != null)
            {
                Player.ExitBoatImmediate();
                var p = new Vector3(data.playerPosition[0], data.playerPosition[1], data.playerPosition[2]);
                Player.TeleportTo(p, data.playerYaw);
                Player.SetLantern(data.lanternOn, silent: true);
                if (data.inBoat && Boat != null)
                {
                    Player.BoardBoat(Boat, silent: true);
                }
            }

            checkpointId = string.IsNullOrEmpty(data.checkpointId) ? "loaded_save" : data.checkpointId;
            checkpointPos = Player != null ? Player.transform.position : checkpointPos;
            checkpointYaw = data.playerYaw;
            checkpointWater = Water.CurrentLevel;

            if (Entity != null) Entity.ForceReset();

            SetChapter((ChapterId)Mathf.Clamp(data.currentChapter, 1, 6));
            SetObjective(string.IsNullOrEmpty(data.currentObjectiveId) ? "obj_ch1_radio" : data.currentObjectiveId);

            SetState(GameState.Playing);
            GameEvents.RaiseGameLoaded();
            GameEvents.RaiseNotification("TẢI TIẾN TRÌNH", "Đã khôi phục ca trực lúc " + data.savedAtDisplay + ".", 4f);
            return true;
        }

        public void RegisterCheckpoint(string id, Vector3 pos, float yaw, bool autosave = true)
        {
            if (checkpointId == id) return;
            checkpointId = id;
            checkpointPos = pos;
            checkpointYaw = yaw;
            checkpointWater = Water.CurrentLevel;

            if (autosave && CurrentState == GameState.Playing)
            {
                SaveCurrentGame(out _);
            }
        }

        public void OnPlayerCaughtByEntity()
        {
            if (CurrentState == GameState.Caught || CurrentState == GameState.Ending) return;
            caughtTimer = 2.4f;
            SetState(GameState.Caught);
            if (Audio != null) Audio.PlayEntityCatchCue();
            GameEvents.RaiseNotification("CẢNH BÁO", "Bóng áo bà ba lướt qua mặt nước. Phúc giật mình lùi về điểm tựa gần nhất...", 2.4f);
        }

        public void RespawnAtCheckpoint()
        {
            if (Player != null)
            {
                Player.ExitBoatImmediate();
                Player.TeleportTo(checkpointPos, checkpointYaw);
                Player.SetLantern(false, silent: true);
            }
            if (Boat != null)
            {
                Boat.SnapToNearestSafeDock(checkpointPos);
            }
            if (Water != null)
            {
                Water.SetWaterLevel(checkpointWater, immediate: true, silent: true);
            }
            if (Entity != null)
            {
                Entity.ForceReset();
            }
            SetState(GameState.Playing);
            GameEvents.RaiseNotification("TRẤN TĨNH", "Hãy tắt đèn dầu (F) và cúi thấp (C) vào bụi sậy khi nghe tiếng nước sát mạn ghe.", 5.5f);
        }

        public void SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return;
            if (storyFlags.Add(flag))
            {
                GameEvents.RaiseFlagSet(flag);
                EvaluateProgression();
            }
        }

        public bool HasFlag(string flag)
        {
            return string.IsNullOrEmpty(flag) || storyFlags.Contains(flag);
        }

        public void SetZone(string zoneName)
        {
            if (string.IsNullOrEmpty(zoneName) || CurrentZoneName == zoneName) return;
            CurrentZoneName = zoneName;
            GameEvents.RaiseZoneChanged(zoneName);
        }

        public void SetChapter(ChapterId chapter)
        {
            if (CurrentChapter == chapter) return;
            CurrentChapter = chapter;
            GameEvents.RaiseChapterChanged(chapter);
        }

        public void SetObjective(string objectiveId)
        {
            if (BenVangCatalog.Objectives.TryGetValue(objectiveId, out var obj))
            {
                if (CurrentObjective != null && CurrentObjective.id != objectiveId)
                {
                    completedObjectives.Add(CurrentObjective.id);
                }
                CurrentObjective = obj;
                GameEvents.RaiseObjectiveChanged(obj);
            }
        }

        public void EvaluateProgression()
        {
            // Chapter 1 -> 2: Heard 23:47 signal
            if (HasFlag("HeardSignal_2347") && CurrentChapter < ChapterId.Chapter2_ChuyenSo17)
            {
                SetChapter(ChapterId.Chapter2_ChuyenSo17);
                SetObjective("obj_ch2_manifest");
            }

            // Chapter 2 -> 3: Found manifest + talked to Ba Sau
            if (HasFlag("FoundManifest_1988") && HasFlag("TalkedToBaSau") && CurrentChapter < ChapterId.Chapter3_ConRachCu)
            {
                SetChapter(ChapterId.Chapter3_ConRachCu);
                SetObjective("obj_ch3_rach_tram");
                // Water rises slightly when night deepens
                if (Water != null && Water.CurrentLevel == WaterLevelState.Low)
                {
                    Water.SetWaterLevel(WaterLevelState.Normal);
                }
            }

            // Chapter 3 -> 4: Entered Rach Tram
            if (HasFlag("EnteredRachTram") && CurrentChapter < ChapterId.Chapter4_DemNuocLon)
            {
                SetChapter(ChapterId.Chapter4_DemNuocLon);
                SetObjective("obj_ch4_diary");
                if (Water != null && !HasFlag("ManualWaterOverride"))
                {
                    Water.SetWaterLevel(WaterLevelState.High);
                }
                if (Entity != null)
                {
                    Entity.ActivatePatrol();
                }
            }

            // Chapter 4 -> 5: Found Keeper Diary
            if (HasFlag("FoundKeeperDiary") && CurrentChapter < ChapterId.Chapter5_HanhKhachSo9)
            {
                SetChapter(ChapterId.Chapter5_HanhKhachSo9);
                SetObjective("obj_ch5_memory");
            }

            // Chapter 5 -> 6: Either IdentifiedPassenger9 OR FoundChildToken OR EnteredDeepFlooded
            if ((HasFlag("IdentifiedPassenger9") || HasFlag("EnteredFinalZone")) && CurrentChapter < ChapterId.Chapter6_BenCuoi)
            {
                SetChapter(ChapterId.Chapter6_BenCuoi);
                SetObjective("obj_ch6_ending");
            }
        }

        public bool CanUnlockSecretEnding()
        {
            return HasFlag("FoundManifest_1988")
                && HasFlag("FoundKeeperDiary")
                && HasFlag("FoundChildToken")
                && HasFlag("IdentifiedPassenger9");
        }

        public void TriggerEndingChoice(EndingType choice)
        {
            if (choice == EndingType.NguoiChuaTungCapBen && !CanUnlockSecretEnding())
            {
                GameEvents.RaiseNotification(
                    "BẾN CUỐI",
                    "Chưa đủ manh mối để giải mã Hành khách số 9 (cần Danh sách 1988, Nhật ký người giữ trạm, Chiếc dép nhỏ và Đối chiếu trong Sổ tay).",
                    5f);
                return;
            }

            if (BenVangCatalog.Endings.TryGetValue(choice, out var def))
            {
                ActiveEnding = def;
                SetState(GameState.Ending);
            }
        }

        public void ApplySettings(GameSettingsData updated)
        {
            Settings = updated;
            SaveSystem.SaveSettings(Settings);
            ApplySettingsToSystems();
        }

        private void ApplySettingsToSystems()
        {
            if (Settings == null) return;
            if (Audio != null) Audio.ApplyVolumeSettings(Settings);
            if (Player != null) Player.ApplySettings(Settings);
            RenderSettings.fog = true;
            RenderSettings.fogDensity = Settings.highFogAtmosphere ? 0.025f : 0.013f;
        }
    }
}
