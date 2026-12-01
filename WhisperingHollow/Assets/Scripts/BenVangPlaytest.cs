using UnityEngine;
using BenVang.Core;
using BenVang.Player;
using BenVang.Gameplay;
using BenVang.Audio;
using BenVang.World;
using BenVang.UI;

/// <summary>
/// Bootstrap entry point for Bến Vắng – Con Nước Không Trả Người.
/// Keeps compatibility with BenVang_Playtest.unity while initializing all modular GDD/TDD systems.
/// </summary>
public sealed class BenVangPlaytest : MonoBehaviour
{
    [SerializeField] private bool startDirectlyWithoutMainMenu = false;

    private void Awake()
    {
        var systemsRoot = new GameObject("BenVang_Systems");

        var gameManager = systemsRoot.AddComponent<GameManager>();
        var journal = systemsRoot.AddComponent<ClueJournalManager>();
        var dialogue = systemsRoot.AddComponent<DialogueManager>();
        var radio = systemsRoot.AddComponent<RadioController>();
        var water = systemsRoot.AddComponent<WaterLevelController>();
        var audioMgr = systemsRoot.AddComponent<ProceduralAudioManager>();
        var worldBuilder = systemsRoot.AddComponent<BenVangWorldBuilder>();
        var uiManager = systemsRoot.AddComponent<BenVangUIManager>();

        // Create Player + First Person Camera + Handheld Oil Lantern
        var playerGo = new GameObject("Nguyễn Thành Phúc · Người chơi");
        var cc = playerGo.AddComponent<CharacterController>();
        cc.height = 1.75f;
        cc.radius = 0.32f;
        cc.center = new Vector3(0f, 0.875f, 0f);

        var player = playerGo.AddComponent<PlayerController>();
        var interactor = playerGo.AddComponent<PlayerInteractor>();
        var characterVisual = playerGo.AddComponent<PhucCharacterVisual>();

        var camGo = new GameObject("Camera góc nhìn thứ nhất");
        camGo.transform.SetParent(playerGo.transform, false);
        camGo.transform.localPosition = new Vector3(0f, 1.54f, 0f);
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.03f;
        cam.clearFlags = CameraClearFlags.Skybox;
        playerGo.AddComponent<AudioListener>();

        var lanternGo = new GameObject("Đèn dầu cầm tay");
        lanternGo.transform.SetParent(camGo.transform, false);
        lanternGo.transform.localPosition = new Vector3(0.22f, -0.18f, 0.35f);
        var lanternLight = lanternGo.AddComponent<Light>();
        lanternLight.type = LightType.Point;
        lanternLight.color = new Color(1f, 0.75f, 0.48f);
        lanternLight.range = 8.5f;
        lanternLight.intensity = 2.4f;

        player.InitializeCameraAndLantern(cam, lanternLight);
        characterVisual.Initialize(cam, player);

        // Initialize Audio, World (7 zones + boat + entity), Water, UI, and GameManager
        audioMgr.Initialize();
        worldBuilder.BuildWorld(interactor, water);
        water.Initialize(worldBuilder.WaterMeshTransform, worldBuilder.WallGaugeMarker);
        uiManager.Initialize(interactor);

        gameManager.Initialize(
            player,
            journal,
            dialogue,
            radio,
            water,
            worldBuilder.Boat,
            worldBuilder.Entity,
            audioMgr,
            worldBuilder,
            startDirectlyWithoutMainMenu);
    }
}
