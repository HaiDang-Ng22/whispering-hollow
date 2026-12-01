using System;
using System.IO;
using UnityEngine;

namespace BenVang.Save
{
    [Serializable]
    public class GameSettingsData
    {
        public int settingsVersion = 1;
        public float masterVolume = 0.85f;
        public float ambienceVolume = 0.75f;
        public float sfxVolume = 0.85f;
        public float voiceVolume = 0.90f;
        public float mouseSensitivity = 0.14f;
        public float fieldOfView = 75f;
        public bool subtitlesEnabled = true;
        public bool reducedCameraShake = false;
        public bool highFogAtmosphere = true;
    }

    [Serializable]
    public class SaveData
    {
        public int saveVersion = 1;
        public int currentChapter = 1;
        public int waterLevel = 1; // 0=Low, 1=Normal, 2=High
        public string checkpointId = "station_start";
        public string currentObjectiveId = "obj_ch1_radio";
        public string savedAtDisplay = "";

        public float[] playerPosition = new float[3];
        public float playerYaw = 180f;
        public float[] boatPosition = new float[3];
        public float boatYaw = 0f;
        public bool inBoat = false;
        public bool lanternOn = true;
        public bool doorOpen = false;
        public bool stationLightsOn = true;

        public string[] collectedClueIds = new string[0];
        public string[] collectedItemIds = new string[0];
        public string[] completedObjectiveIds = new string[0];
        public string[] storyFlags = new string[0];
        public string[] heardRadioIds = new string[0];
    }

    public static class SaveSystem
    {
        private const int CurrentSaveVersion = 1;
        private static string SavePath => Path.Combine(Application.persistentDataPath, "benvang_save.json");
        private static string SettingsPath => Path.Combine(Application.persistentDataPath, "benvang_settings.json");

        public static bool HasValidSave()
        {
            return TryLoadGame(out _, out _);
        }

        public static bool SaveGame(SaveData data, out string error)
        {
            error = null;
            try
            {
                data.saveVersion = CurrentSaveVersion;
                data.savedAtDisplay = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SavePath, json);
                return true;
            }
            catch (Exception ex)
            {
                error = "Không thể lưu tiến trình: " + ex.Message;
                Debug.LogWarning(error);
                return false;
            }
        }

        public static bool TryLoadGame(out SaveData data, out string error)
        {
            data = null;
            error = null;
            if (!File.Exists(SavePath))
            {
                error = "Chưa có dữ liệu lưu.";
                return false;
            }

            try
            {
                string json = File.ReadAllText(SavePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    error = "File lưu trống hoặc bị hỏng.";
                    return false;
                }

                data = JsonUtility.FromJson<SaveData>(json);
                if (data == null || data.saveVersion <= 0 || data.playerPosition == null || data.playerPosition.Length < 3)
                {
                    data = null;
                    error = "Dữ liệu lưu không hợp lệ hoặc phiên bản không tương thích.";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                data = null;
                error = "File lưu bị lỗi định dạng (" + ex.Message + "). Có thể bắt đầu ca trực mới.";
                Debug.LogWarning(error);
                return false;
            }
        }

        public static void DeleteSave()
        {
            try
            {
                if (File.Exists(SavePath)) File.Delete(SavePath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Không thể xóa save: " + ex.Message);
            }
        }

        public static GameSettingsData LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    string json = File.ReadAllText(SettingsPath);
                    var parsed = JsonUtility.FromJson<GameSettingsData>(json);
                    if (parsed != null && parsed.settingsVersion > 0) return parsed;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Lỗi đọc cài đặt, dùng mặc định: " + ex.Message);
            }
            return new GameSettingsData();
        }

        public static void SaveSettings(GameSettingsData settings)
        {
            try
            {
                settings.settingsVersion = 1;
                File.WriteAllText(SettingsPath, JsonUtility.ToJson(settings, true));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("Không thể lưu cài đặt: " + ex.Message);
            }
        }
    }
}
