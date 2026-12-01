using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using BenVang.Core;
using BenVang.Save;

namespace BenVang.UI
{
    public sealed class BenVangMenuAndScreensView : MonoBehaviour
    {
        private GameObject mainMenuRoot;
        private Button continueBtn;
        private Text continueSubtext;
        private GameObject infoModal;
        private Text infoModalTitle;
        private Text infoModalBody;

        private GameObject pauseRoot;
        private Text pauseFeedbackText;

        private GameObject settingsRoot;
        private GameObject dialogueRoot;
        private Text dlgSpeakerText;
        private Text dlgBodyText;
        private GameObject dlgContinueHint;
        private readonly List<Button> dlgChoiceButtons = new List<Button>();

        private GameObject endingRoot;
        private GameObject endingSelectGroup;
        private GameObject endingEpilogueGroup;
        private Button secretEndingBtn;
        private Text secretEndingHintText;
        private Text epilogueCodeText;
        private Text epilogueTitleText;
        private Text epilogueBodyText;

        private GameState settingsReturnState = GameState.MainMenu;
        private bool settingsOpen;

        public void Build(Transform canvasRoot)
        {
            BuildMainMenu(canvasRoot);
            BuildPauseMenu(canvasRoot);
            BuildSettingsScreen(canvasRoot);
            BuildDialogueOverlay(canvasRoot);
            BuildEndingScreen(canvasRoot);
        }

        private void BuildMainMenu(Transform canvasRoot)
        {
            mainMenuRoot = UITheme.CreatePanel("MainMenuOverlay", canvasRoot, new Color(0.02f, 0.035f, 0.035f, 0.62f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false).gameObject;

            var sidePanel = UITheme.CreatePanel("TitleColumn", mainMenuRoot.transform, new Color(0.03f, 0.05f, 0.048f, 0.92f),
                new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(56f, 56f), new Vector2(500f, -56f));

            var titleRect = UITheme.CreateRect("TitleArea", sidePanel.transform, new Vector2(0.08f, 0.66f), new Vector2(0.92f, 0.94f), Vector2.zero, Vector2.zero);
            UITheme.CreateText("GameTitle", titleRect,
                "<size=42><b>BẾN VẮNG</b></size>\n<color=#D99B52><size=19>CON NƯỚC KHÔNG TRẢ NGƯỜI</size></color>\n\n<color=#8FA7A4><size=14>Mộc Hóa, Long An · 1998 · Kinh dị tâm lý góc nhìn thứ nhất</size></color>",
                18, UITheme.InkLight, TextAnchor.UpperLeft, useSerif: true);

            // Buttons stack
            float yTop = 0.60f;
            float btnH = 0.082f;
            float gap = 0.018f;

            var newRect = UITheme.CreateRect("BtnNew", sidePanel.transform, new Vector2(0.08f, yTop - btnH), new Vector2(0.92f, yTop), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("NewGameBtn", newRect, "CHƠI MỚI · BẮT ĐẦU CA TRỰC", () =>
            {
                GameManager.Instance.StartNewGame();
            }, new Color(0.24f, 0.18f, 0.10f, 1f), UITheme.AmberLamp, 16);

            yTop -= btnH + gap;
            var contRect = UITheme.CreateRect("BtnContinue", sidePanel.transform, new Vector2(0.08f, yTop - btnH), new Vector2(0.92f, yTop), Vector2.zero, Vector2.zero);
            continueBtn = UITheme.CreateButton("ContinueBtn", contRect, "TIẾP TỤC TIẾN TRÌNH", () =>
            {
                if (!GameManager.Instance.LoadSavedGame(out string err))
                {
                    ShowInfoModal("KHÔNG THỂ TẢI TIẾN TRÌNH", err);
                }
            }, fontSize: 16);
            continueSubtext = continueBtn.GetComponentInChildren<Text>();

            yTop -= btnH + gap;
            var guideRect = UITheme.CreateRect("BtnGuide", sidePanel.transform, new Vector2(0.08f, yTop - btnH), new Vector2(0.92f, yTop), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("GuideBtn", guideRect, "ĐIỀU KHIỂN & SINH TỒN", () =>
            {
                ShowInfoModal("HƯỚNG DẪN CA TRỰC MỘC HÓA",
                    "• WASD: Di chuyển / Chèo xuồng (W/S tiến lùi, A/D lái)\n" +
                    "• Shift: Chạy (chậm lại khi lội nước)\n" +
                    "• C: Ngồi thấp · Ẩn nấp trong bụi sậy\n" +
                    "• F: Bật/tắt đèn dầu (Tắt đèn & cúi thấp khi thấy Người Đứng Mũi Ghe)\n" +
                    "• E (Nhấn / Giữ): Tương tác thiết bị, nói chuyện, lên/cập bến xuồng, xoay van nước\n" +
                    "• Tab: Mở Sổ tay công tác & Đối chiếu 2 manh mối\n" +
                    "• Esc: Tạm dừng & Lưu game");
            }, fontSize: 16);

            yTop -= btnH + gap;
            var setRect = UITheme.CreateRect("BtnSettings", sidePanel.transform, new Vector2(0.08f, yTop - btnH), new Vector2(0.92f, yTop), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("SettingsBtn", setRect, "CÀI ĐẶT", () =>
            {
                OpenSettings(GameState.MainMenu);
            }, fontSize: 16);

            yTop -= btnH + gap;
            var credRect = UITheme.CreateRect("BtnCredits", sidePanel.transform, new Vector2(0.08f, yTop - btnH), new Vector2(0.92f, yTop), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("CreditsBtn", credRect, "BỐI CẢNH & LƯU Ý", () =>
            {
                ShowInfoModal("BẾN VẮNG · GHI CHÚ BỐI CẢNH",
                    "Bối cảnh trò chơi sử dụng cách gọi lịch sử “huyện Mộc Hóa, tỉnh Long An” năm 1998, lấy cảm hứng từ không gian sông nước và mùa nước nổi Đồng Tháp Mười.\n\n" +
                    "Vụ mất tích chuyến đò số 17 năm 1988, Rạch Tràm, danh sách hành khách và các yếu tố siêu nhiên đều là nội dung hư cấu sáng tác phục vụ trải nghiệm kinh dị tâm lý.");
            }, fontSize: 16);

            yTop -= btnH + gap;
            var quitRect = UITheme.CreateRect("BtnQuit", sidePanel.transform, new Vector2(0.08f, yTop - btnH), new Vector2(0.92f, yTop), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("QuitBtn", quitRect, "THOÁT TRÒ CHƠI", () =>
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }, fontSize: 16);

            // Info modal on Main Menu
            infoModal = UITheme.CreatePanel("InfoModal", mainMenuRoot.transform, UITheme.BgPanel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-180f, -210f), new Vector2(440f, 210f)).gameObject;
            var imT = UITheme.CreateRect("Title", infoModal.transform, new Vector2(0.06f, 0.78f), new Vector2(0.94f, 0.94f), Vector2.zero, Vector2.zero);
            infoModalTitle = UITheme.CreateText("T", imT, "", 20, UITheme.AmberLamp, TextAnchor.MiddleLeft, useSerif: true);
            var imB = UITheme.CreateRect("Body", infoModal.transform, new Vector2(0.06f, 0.20f), new Vector2(0.94f, 0.76f), Vector2.zero, Vector2.zero);
            infoModalBody = UITheme.CreateText("B", imB, "", 15, UITheme.InkLight, TextAnchor.UpperLeft);
            var imClose = UITheme.CreateRect("Close", infoModal.transform, new Vector2(0.68f, 0.05f), new Vector2(0.94f, 0.16f), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("CloseModal", imClose, "ĐÓNG", () => infoModal.SetActive(false), fontSize: 14);
            infoModal.SetActive(false);
        }

        private void ShowInfoModal(string title, string body)
        {
            infoModalTitle.text = title;
            infoModalBody.text = body;
            infoModal.SetActive(true);
        }

        private void BuildPauseMenu(Transform canvasRoot)
        {
            pauseRoot = UITheme.CreatePanel("PauseOverlay", canvasRoot, new Color(0.01f, 0.02f, 0.02f, 0.80f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false).gameObject;

            var card = UITheme.CreatePanel("PauseCard", pauseRoot.transform, UITheme.BgPanel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-220f, -240f), new Vector2(220f, 240f));

            var hdr = UITheme.CreateRect("Hdr", card.transform, new Vector2(0.08f, 0.82f), new Vector2(0.92f, 0.95f), Vector2.zero, Vector2.zero);
            UITheme.CreateText("T", hdr, "TẠM DỪNG CA TRỰC", 24, UITheme.AmberLamp, TextAnchor.MiddleCenter, useSerif: true);

            float y = 0.77f;
            float h = 0.105f;
            float g = 0.025f;

            UITheme.CreateButton("ResumeBtn", UITheme.CreateRect("R1", card.transform, new Vector2(0.10f, y - h), new Vector2(0.90f, y), Vector2.zero, Vector2.zero),
                "TIẾP TỤC [Esc]", () => GameManager.Instance.SetState(GameState.Playing), new Color(0.24f, 0.18f, 0.10f, 1f), UITheme.AmberLamp, 16);

            y -= h + g;
            UITheme.CreateButton("SaveBtn", UITheme.CreateRect("R2", card.transform, new Vector2(0.10f, y - h), new Vector2(0.90f, y), Vector2.zero, Vector2.zero),
                "LƯU TIẾN TRÌNH", () =>
                {
                    if (GameManager.Instance.SaveCurrentGame(out string err))
                        pauseFeedbackText.text = "Đã lưu tiến trình thành công.";
                    else
                        pauseFeedbackText.text = err;
                }, fontSize: 16);

            y -= h + g;
            UITheme.CreateButton("LoadBtn", UITheme.CreateRect("R3", card.transform, new Vector2(0.10f, y - h), new Vector2(0.90f, y), Vector2.zero, Vector2.zero),
                "TẢI LẠI ĐIỂM LƯU", () =>
                {
                    if (!GameManager.Instance.LoadSavedGame(out string err))
                        pauseFeedbackText.text = err;
                }, fontSize: 16);

            y -= h + g;
            UITheme.CreateButton("SetBtn", UITheme.CreateRect("R4", card.transform, new Vector2(0.10f, y - h), new Vector2(0.90f, y), Vector2.zero, Vector2.zero),
                "CÀI ĐẶT", () => OpenSettings(GameState.Paused), fontSize: 16);

            y -= h + g;
            UITheme.CreateButton("MenuBtn", UITheme.CreateRect("R5", card.transform, new Vector2(0.10f, y - h), new Vector2(0.90f, y), Vector2.zero, Vector2.zero),
                "VỀ MENU CHÍNH", () => GameManager.Instance.SetState(GameState.MainMenu), fontSize: 16);

            var fb = UITheme.CreateRect("Feedback", card.transform, new Vector2(0.08f, 0.03f), new Vector2(0.92f, 0.13f), Vector2.zero, Vector2.zero);
            pauseFeedbackText = UITheme.CreateText("FbTxt", fb, "", 13, UITheme.WaterSlate, TextAnchor.MiddleCenter);

            pauseRoot.SetActive(false);
        }

        private void BuildSettingsScreen(Transform canvasRoot)
        {
            settingsRoot = UITheme.CreatePanel("SettingsOverlay", canvasRoot, new Color(0.01f, 0.02f, 0.02f, 0.88f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false).gameObject;

            var card = UITheme.CreatePanel("SettingsCard", settingsRoot.transform, UITheme.BgPanel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-340f, -290f), new Vector2(340f, 290f));

            var hdr = UITheme.CreateRect("Hdr", card.transform, new Vector2(0.06f, 0.88f), new Vector2(0.94f, 0.97f), Vector2.zero, Vector2.zero);
            UITheme.CreateText("T", hdr, "CÀI ĐẶT HỆ THỐNG & TRỢ NĂNG", 22, UITheme.AmberLamp, TextAnchor.MiddleLeft, useSerif: true);

            var s = GameManager.Instance != null && GameManager.Instance.Settings != null
                ? GameManager.Instance.Settings
                : SaveSystem.LoadSettings();

            float y = 0.80f;
            float rowH = 0.075f;

            AddSettingSlider(card.transform, "Âm lượng tổng", 0f, 1f, s.masterVolume, ref y, rowH, v => { GameManager.Instance.Settings.masterVolume = v; GameManager.Instance.ApplySettings(GameManager.Instance.Settings); });
            AddSettingSlider(card.transform, "Âm thanh môi trường", 0f, 1f, s.ambienceVolume, ref y, rowH, v => { GameManager.Instance.Settings.ambienceVolume = v; GameManager.Instance.ApplySettings(GameManager.Instance.Settings); });
            AddSettingSlider(card.transform, "Hiệu ứng & Radio", 0f, 1f, s.sfxVolume, ref y, rowH, v => { GameManager.Instance.Settings.sfxVolume = v; GameManager.Instance.Settings.voiceVolume = v; GameManager.Instance.ApplySettings(GameManager.Instance.Settings); });
            AddSettingSlider(card.transform, "Độ nhạy chuột", 0.05f, 0.35f, s.mouseSensitivity, ref y, rowH, v => { GameManager.Instance.Settings.mouseSensitivity = v; GameManager.Instance.ApplySettings(GameManager.Instance.Settings); });
            AddSettingSlider(card.transform, "Góc nhìn (FOV)", 60f, 90f, s.fieldOfView, ref y, rowH, v => { GameManager.Instance.Settings.fieldOfView = v; GameManager.Instance.ApplySettings(GameManager.Instance.Settings); });

            // Toggle buttons for Subtitles, Reduced Shake, Fog
            y -= 0.02f;
            AddSettingToggle(card.transform, "Phụ đề âm thanh", () => GameManager.Instance.Settings.subtitlesEnabled, v => { GameManager.Instance.Settings.subtitlesEnabled = v; GameManager.Instance.ApplySettings(GameManager.Instance.Settings); }, ref y, rowH);
            AddSettingToggle(card.transform, "Giảm rung camera (Trợ năng)", () => GameManager.Instance.Settings.reducedCameraShake, v => { GameManager.Instance.Settings.reducedCameraShake = v; GameManager.Instance.ApplySettings(GameManager.Instance.Settings); }, ref y, rowH);
            AddSettingToggle(card.transform, "Sương mù dày trên rạch", () => GameManager.Instance.Settings.highFogAtmosphere, v => { GameManager.Instance.Settings.highFogAtmosphere = v; GameManager.Instance.ApplySettings(GameManager.Instance.Settings); }, ref y, rowH);

            var backRect = UITheme.CreateRect("BackRect", card.transform, new Vector2(0.62f, 0.04f), new Vector2(0.94f, 0.12f), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("BackBtn", backRect, "XONG & QUAY LẠI", () =>
            {
                settingsOpen = false;
                settingsRoot.SetActive(false);
                if (settingsReturnState == GameState.Paused) pauseRoot.SetActive(true);
                else mainMenuRoot.SetActive(true);
            }, new Color(0.24f, 0.18f, 0.10f, 1f), UITheme.AmberLamp, 14);

            settingsRoot.SetActive(false);
        }

        private void AddSettingSlider(Transform parent, string label, float min, float max, float initial, ref float yTop, float rowH, UnityEngine.Events.UnityAction<float> onChanged)
        {
            var lblRect = UITheme.CreateRect("Lbl_" + label, parent, new Vector2(0.06f, yTop - rowH), new Vector2(0.45f, yTop), Vector2.zero, Vector2.zero);
            UITheme.CreateText("Txt", lblRect, label, 15, UITheme.InkLight, TextAnchor.MiddleLeft);

            var slRect = UITheme.CreateRect("Sl_" + label, parent, new Vector2(0.48f, yTop - rowH), new Vector2(0.94f, yTop), Vector2.zero, Vector2.zero);
            UITheme.CreateSlider("Slider", slRect, min, max, initial, onChanged);
            yTop -= rowH + 0.012f;
        }

        private void AddSettingToggle(Transform parent, string label, System.Func<bool> getter, System.Action<bool> setter, ref float yTop, float rowH)
        {
            var rowRect = UITheme.CreateRect("Tgl_" + label, parent, new Vector2(0.06f, yTop - rowH), new Vector2(0.94f, yTop), Vector2.zero, Vector2.zero);
            Text btnText = null;
            var btn = UITheme.CreateButton("ToggleBtn", rowRect, label + ": " + (getter() ? "BẬT" : "TẮT"), () =>
            {
                bool next = !getter();
                setter(next);
                if (btnText != null) btnText.text = label + ": " + (next ? "BẬT" : "TẮT");
            }, UITheme.BgCard, UITheme.InkLight, 14);
            btnText = btn.GetComponentInChildren<Text>();
            yTop -= rowH + 0.012f;
        }

        private void OpenSettings(GameState returnTo)
        {
            settingsReturnState = returnTo;
            settingsOpen = true;
            mainMenuRoot.SetActive(false);
            pauseRoot.SetActive(false);
            settingsRoot.SetActive(true);
        }

        private void BuildDialogueOverlay(Transform canvasRoot)
        {
            dialogueRoot = UITheme.CreateRect("DialogueOverlay", canvasRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;

            var panel = UITheme.CreatePanel("DialogueBox", dialogueRoot.transform, UITheme.BgVoid,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-460f, 36f), new Vector2(460f, 290f));

            var spkRect = UITheme.CreateRect("Speaker", panel.transform, new Vector2(0.04f, 0.78f), new Vector2(0.96f, 0.94f), Vector2.zero, Vector2.zero);
            dlgSpeakerText = UITheme.CreateText("SpkTxt", spkRect, "", 18, UITheme.AmberLamp, TextAnchor.MiddleLeft, useSerif: true);

            var bodyRect = UITheme.CreateRect("Body", panel.transform, new Vector2(0.04f, 0.44f), new Vector2(0.96f, 0.77f), Vector2.zero, Vector2.zero);
            dlgBodyText = UITheme.CreateText("BodyTxt", bodyRect, "", 17, UITheme.InkLight, TextAnchor.UpperLeft);

            var hintRect = UITheme.CreateRect("ContinueBtnRect", panel.transform, new Vector2(0.68f, 0.08f), new Vector2(0.96f, 0.25f), Vector2.zero, Vector2.zero);
            var contBtn = UITheme.CreateButton("ContinueBtn", hintRect, "TIẾP TỤC [Space / E]", () =>
            {
                GameManager.Instance.Dialogue.AdvanceLine();
            }, UITheme.BgCard, UITheme.AmberLamp, 14);
            dlgContinueHint = contBtn.gameObject;

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var cRect = UITheme.CreateRect("Choice_" + i, panel.transform,
                    new Vector2(0.04f, 0.30f - i * 0.13f), new Vector2(0.96f, 0.41f - i * 0.13f), Vector2.zero, Vector2.zero);
                var cBtn = UITheme.CreateButton("ChoiceBtn_" + i, cRect, "", () =>
                {
                    GameManager.Instance.Dialogue.SelectChoice(idx);
                }, UITheme.BgCard, UITheme.InkLight, 14);
                dlgChoiceButtons.Add(cBtn);
            }

            dialogueRoot.SetActive(false);
        }

        private void BuildEndingScreen(Transform canvasRoot)
        {
            endingRoot = UITheme.CreatePanel("EndingOverlay", canvasRoot, new Color(0.012f, 0.02f, 0.02f, 0.94f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false).gameObject;

            var card = UITheme.CreatePanel("EndingCard", endingRoot.transform, UITheme.BgPanel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-420f, -270f), new Vector2(420f, 270f));

            // Group 1: Final Choice at Bến cuối
            endingSelectGroup = UITheme.CreateRect("ChoiceGroup", card.transform, Vector2.zero, Vector2.one, new Vector2(28f, 24f), new Vector2(-28f, -24f)).gameObject;
            UITheme.CreateText("EndHdr", UITheme.CreateRect("EH", endingSelectGroup.transform, new Vector2(0f, 0.80f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero),
                "<size=28><b>BẾN CUỐI · LỰA CHỌN SỐ PHẬN</b></size>\n<color=#8FA7A4><size=15>Chuyến đò số 17 đang đợi bên bến sương.</size></color>",
                18, UITheme.AmberLamp, TextAnchor.UpperLeft, useSerif: true);

            UITheme.CreateButton("End1", UITheme.CreateRect("E1", endingSelectGroup.transform, new Vector2(0f, 0.62f), new Vector2(1f, 0.74f), Vector2.zero, Vector2.zero),
                "1 · Rời bến — Khép sổ ca trực và rời Mộc Hóa khi bình minh lên", () => GameManager.Instance.TriggerEndingChoice(EndingType.RoiBen), fontSize: 15);

            UITheme.CreateButton("End2", UITheme.CreateRect("E2", endingSelectGroup.transform, new Vector2(0f, 0.47f), new Vector2(1f, 0.59f), Vector2.zero, Vector2.zero),
                "2 · Bước lên mũi ghe — Hoàn tất chuyến đò năm 1988", () => GameManager.Instance.TriggerEndingChoice(EndingType.ChuyenDoHoanTat), fontSize: 15);

            UITheme.CreateButton("End3", UITheme.CreateRect("E3", endingSelectGroup.transform, new Vector2(0f, 0.32f), new Vector2(1f, 0.44f), Vector2.zero, Vector2.zero),
                "3 · Quay về trạm — Ở lại giữ bến và canh sóng 23:47", () => GameManager.Instance.TriggerEndingChoice(EndingType.NguoiGiuBen), fontSize: 15);

            secretEndingBtn = UITheme.CreateButton("End4", UITheme.CreateRect("E4", endingSelectGroup.transform, new Vector2(0f, 0.16f), new Vector2(1f, 0.29f), Vector2.zero, Vector2.zero),
                "4 · [BÍ MẬT] Đặt chiếc dép trẻ con lên bệ miếu — Giải mã Hành khách số 9",
                () => GameManager.Instance.TriggerEndingChoice(EndingType.NguoiChuaTungCapBen),
                new Color(0.28f, 0.14f, 0.11f, 1f), UITheme.AmberLamp, 15);

            secretEndingHintText = UITheme.CreateText("SecretHint",
                UITheme.CreateRect("SH", endingSelectGroup.transform, new Vector2(0f, 0.02f), new Vector2(1f, 0.13f), Vector2.zero, Vector2.zero),
                "", 14, UITheme.InkMuted, TextAnchor.MiddleLeft);

            // Group 2: Epilogue summary
            endingEpilogueGroup = UITheme.CreateRect("EpilogueGroup", card.transform, Vector2.zero, Vector2.one, new Vector2(32f, 28f), new Vector2(-32f, -28f)).gameObject;
            epilogueCodeText = UITheme.CreateText("EpCode", UITheme.CreateRect("EC", endingEpilogueGroup.transform, new Vector2(0f, 0.84f), new Vector2(1f, 0.98f), Vector2.zero, Vector2.zero), "", 15, UITheme.WaterSlate, TextAnchor.MiddleLeft);
            epilogueTitleText = UITheme.CreateText("EpTitle", UITheme.CreateRect("ET", endingEpilogueGroup.transform, new Vector2(0f, 0.66f), new Vector2(1f, 0.84f), Vector2.zero, Vector2.zero), "", 30, UITheme.AmberLamp, TextAnchor.MiddleLeft, useSerif: true);
            epilogueBodyText = UITheme.CreateText("EpBody", UITheme.CreateRect("EB", endingEpilogueGroup.transform, new Vector2(0f, 0.18f), new Vector2(1f, 0.64f), Vector2.zero, Vector2.zero), "", 17, UITheme.InkLight, TextAnchor.UpperLeft);

            UITheme.CreateButton("ReplayBtn", UITheme.CreateRect("Rep", endingEpilogueGroup.transform, new Vector2(0f, 0.02f), new Vector2(0.46f, 0.13f), Vector2.zero, Vector2.zero),
                "CHƠI LẠI CA TRỰC", () => GameManager.Instance.StartNewGame(), new Color(0.24f, 0.18f, 0.10f, 1f), UITheme.AmberLamp, 15);
            UITheme.CreateButton("EndMenuBtn", UITheme.CreateRect("EM", endingEpilogueGroup.transform, new Vector2(0.54f, 0.02f), new Vector2(1f, 0.13f), Vector2.zero, Vector2.zero),
                "VỀ MENU CHÍNH", () => GameManager.Instance.SetState(GameState.MainMenu), fontSize: 15);

            endingRoot.SetActive(false);
        }

        public void Refresh(GameManager gm)
        {
            if (gm == null) return;

            bool isMain = gm.CurrentState == GameState.MainMenu;
            mainMenuRoot.SetActive(isMain && !settingsOpen);
            if (isMain)
            {
                bool hasSave = SaveSystem.HasValidSave();
                continueBtn.interactable = hasSave;
                continueSubtext.text = hasSave ? "TIẾP TỤC TIẾN TRÌNH ĐÃ LƯU" : "TIẾP TỤC (Chưa có điểm lưu)";
            }

            bool isPause = gm.CurrentState == GameState.Paused;
            pauseRoot.SetActive(isPause && !settingsOpen);
            if (!isPause && settingsReturnState == GameState.Paused && settingsOpen)
            {
                settingsOpen = false;
                settingsRoot.SetActive(false);
            }

            // Dialogue overlay
            bool isDlg = gm.CurrentState == GameState.Dialogue && gm.Dialogue.IsActive;
            dialogueRoot.SetActive(isDlg);
            if (isDlg)
            {
                RefreshDialogue(gm);
            }

            // Ending overlay
            bool isEnd = gm.CurrentState == GameState.Ending;
            endingRoot.SetActive(isEnd);
            if (isEnd)
            {
                RefreshEnding(gm);
            }
        }

        private void RefreshDialogue(GameManager gm)
        {
            var dlg = gm.Dialogue;
            var kb = Keyboard.current;

            if (!dlg.IsWaitingForChoice)
            {
                var line = dlg.GetCurrentLine();
                if (line != null)
                {
                    dlgSpeakerText.text = line.speaker.ToUpperInvariant();
                    dlgBodyText.text = line.text;
                }
                dlgContinueHint.SetActive(true);
                foreach (var b in dlgChoiceButtons) b.gameObject.SetActive(false);

                if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame))
                {
                    dlg.AdvanceLine();
                }
            }
            else
            {
                dlgContinueHint.SetActive(false);
                var choices = dlg.GetAvailableChoices();
                for (int i = 0; i < dlgChoiceButtons.Count; i++)
                {
                    bool show = i < choices.Count;
                    dlgChoiceButtons[i].gameObject.SetActive(show);
                    if (show)
                    {
                        dlgChoiceButtons[i].GetComponentInChildren<Text>().text = $"[{i + 1}] {choices[i].label}";
                    }
                }
                if (kb != null)
                {
                    if (kb.digit1Key.wasPressedThisFrame && choices.Count >= 1) dlg.SelectChoice(0);
                    if (kb.digit2Key.wasPressedThisFrame && choices.Count >= 2) dlg.SelectChoice(1);
                    if (kb.digit3Key.wasPressedThisFrame && choices.Count >= 3) dlg.SelectChoice(2);
                }
            }
        }

        private void RefreshEnding(GameManager gm)
        {
            bool hasChosen = gm.ActiveEnding != null;
            endingSelectGroup.SetActive(!hasChosen);
            endingEpilogueGroup.SetActive(hasChosen);

            if (!hasChosen)
            {
                bool secretReady = gm.CanUnlockSecretEnding();
                secretEndingBtn.interactable = secretReady;
                secretEndingHintText.text = secretReady
                    ? "Đã đủ chứng cứ giải mã Hành khách số 9 — Có thể chọn Kết thúc 4!"
                    : "Cần đủ: Danh sách 1988 + Nhật ký người giữ trạm + Chiếc dép trẻ con + Đối chiếu trong Sổ tay (Tab).";

                var kb = Keyboard.current;
                if (kb != null)
                {
                    if (kb.digit1Key.wasPressedThisFrame) gm.TriggerEndingChoice(EndingType.RoiBen);
                    if (kb.digit2Key.wasPressedThisFrame) gm.TriggerEndingChoice(EndingType.ChuyenDoHoanTat);
                    if (kb.digit3Key.wasPressedThisFrame) gm.TriggerEndingChoice(EndingType.NguoiGiuBen);
                    if (kb.digit4Key.wasPressedThisFrame && secretReady) gm.TriggerEndingChoice(EndingType.NguoiChuaTungCapBen);
                }
            }
            else
            {
                var e = gm.ActiveEnding;
                epilogueCodeText.text = $"{e.code}   ·   MỘC HÓA 1998";
                epilogueTitleText.text = $"{e.title}\n<size=16><color=#8FA7A4>{e.subtitle}</color></size>";
                epilogueBodyText.text = $"{e.epilogue}\n\n<color=#8FA7A4>Manh mối đã thu thập: {gm.Journal.GetCollectedClueCount()}/{gm.Journal.GetTotalClueCount()}</color>";
            }
        }
    }
}
