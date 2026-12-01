using UnityEngine;
using UnityEngine.UI;
using BenVang.Core;
using BenVang.Data;

namespace BenVang.UI
{
    public sealed class BenVangHUDView : MonoBehaviour
    {
        private GameObject root;
        private Text headerMetaText;
        private Text objectiveText;
        private Text statusPillText;
        private Image warningVignette;

        private GameObject promptBox;
        private Text promptText;
        private Image holdBarBg;
        private Image holdBarFill;
        private Image reticle;

        private GameObject subtitleBox;
        private Text subtitleSpeaker;
        private Text subtitleBody;
        private float subtitleUntil;

        private GameObject boatHudBox;
        private Text boatHudText;

        private GameObject caughtOverlay;

        public void Build(Transform canvasRoot)
        {
            root = UITheme.CreateRect("HUDRoot", canvasRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;

            // Vignette for entity proximity
            warningVignette = UITheme.CreatePanel("WarningVignette", root.transform, new Color(0.28f, 0.05f, 0.04f, 0f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
            warningVignette.raycastTarget = false;

            // Top-Left Station / Chapter / Water / Objective card (always inside safe margin)
            var objCard = UITheme.CreatePanel("ObjectiveCard", root.transform, UITheme.BgVoid,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -152f), new Vector2(480f, -20f));
            var headerRect = UITheme.CreateRect("Header", objCard.transform, new Vector2(0f, 0.62f), new Vector2(1f, 1f), new Vector2(16f, 0f), new Vector2(-16f, -10f));
            headerMetaText = UITheme.CreateText("HeaderMeta", headerRect, "", 14, UITheme.WaterSlate, TextAnchor.UpperLeft);

            var objRect = UITheme.CreateRect("ObjBody", objCard.transform, new Vector2(0f, 0f), new Vector2(1f, 0.62f), new Vector2(16f, 10f), new Vector2(-16f, 0f));
            objectiveText = UITheme.CreateText("ObjectiveText", objRect, "", 16, UITheme.InkLight, TextAnchor.UpperLeft);

            // Top-Right Status Pill (Lantern, Crouch/Hidden, Entity Warning)
            var statusCard = UITheme.CreatePanel("StatusCard", root.transform, UITheme.BgVoid,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-360f, -96f), new Vector2(-24f, -20f));
            var stRect = UITheme.CreateRect("StatusInner", statusCard.transform, Vector2.zero, Vector2.one, new Vector2(14f, 8f), new Vector2(-14f, -8f));
            statusPillText = UITheme.CreateText("StatusText", stRect, "", 14, UITheme.InkMuted, TextAnchor.MiddleRight);

            // Center minimal reticle
            reticle = UITheme.CreatePanel("Reticle", root.transform, new Color(0.92f, 0.76f, 0.50f, 0.85f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-2.5f, -2.5f), new Vector2(2.5f, 2.5f), false);
            reticle.raycastTarget = false;

            // Interaction prompt + Hold progress
            promptBox = UITheme.CreatePanel("PromptBox", root.transform, UITheme.BgPanel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-190f, -120f), new Vector2(190f, -72f)).gameObject;
            var pRect = UITheme.CreateRect("PromptInner", promptBox.transform, Vector2.zero, Vector2.one, new Vector2(12f, 6f), new Vector2(-12f, -6f));
            promptText = UITheme.CreateText("PromptText", pRect, "", 16, UITheme.AmberLamp, TextAnchor.MiddleCenter);

            holdBarBg = UITheme.CreatePanel("HoldBarBg", promptBox.transform, new Color(0.02f, 0.03f, 0.03f, 0.95f),
                new Vector2(0.08f, 0f), new Vector2(0.92f, 0f), new Vector2(0f, -10f), new Vector2(0f, -4f), false);
            holdBarFill = UITheme.CreatePanel("HoldBarFill", holdBarBg.transform, UITheme.AmberLamp,
                new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, Vector2.zero, false);
            holdBarBg.gameObject.SetActive(false);
            promptBox.SetActive(false);

            // Subtitle / Narration card (bottom center)
            subtitleBox = UITheme.CreatePanel("SubtitleBox", root.transform, UITheme.BgVoid,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-410f, 74f), new Vector2(410f, 178f)).gameObject;
            var spkRect = UITheme.CreateRect("SpeakerRect", subtitleBox.transform, new Vector2(0f, 0.68f), new Vector2(1f, 1f), new Vector2(18f, 0f), new Vector2(-18f, -8f));
            subtitleSpeaker = UITheme.CreateText("Speaker", spkRect, "", 14, UITheme.AmberLamp, TextAnchor.MiddleLeft);
            var bodyRect = UITheme.CreateRect("BodyRect", subtitleBox.transform, new Vector2(0f, 0f), new Vector2(1f, 0.68f), new Vector2(18f, 10f), new Vector2(-18f, -2f));
            subtitleBody = UITheme.CreateText("Body", bodyRect, "", 17, UITheme.InkLight, TextAnchor.UpperLeft);
            subtitleBox.SetActive(false);

            // Bottom-left compact controls / Boat strip
            boatHudBox = UITheme.CreatePanel("ControlStrip", root.transform, UITheme.BgVoid,
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(24f, 20f), new Vector2(760f, 56f)).gameObject;
            var bhRect = UITheme.CreateRect("ControlsInner", boatHudBox.transform, Vector2.zero, Vector2.one, new Vector2(14f, 4f), new Vector2(-14f, -4f));
            boatHudText = UITheme.CreateText("ControlsText", bhRect, "", 13, UITheme.InkMuted, TextAnchor.MiddleLeft);

            // Caught blackout overlay
            caughtOverlay = UITheme.CreatePanel("CaughtOverlay", root.transform, new Color(0.02f, 0.02f, 0.02f, 0.88f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false).gameObject;
            var caughtTxt = UITheme.CreateText("CaughtText", caughtOverlay.transform,
                "BÓNG ÁO BÀ BA LƯỚT QUA MẶT NƯỚC...", 24, UITheme.StampRed, TextAnchor.MiddleCenter, useSerif: true);
            caughtOverlay.SetActive(false);

            GameEvents.OnNotification += ShowNotification;
        }

        private void OnDestroy()
        {
            GameEvents.OnNotification -= ShowNotification;
        }

        public void ShowNotification(string speaker, string body, float duration)
        {
            var gm = GameManager.Instance;
            if (gm != null && gm.Settings != null && !gm.Settings.subtitlesEnabled && speaker == "ÂM THANH")
                return;

            subtitleSpeaker.text = string.IsNullOrEmpty(speaker) ? "GHI CHÚ" : speaker.ToUpperInvariant();
            subtitleBody.text = body;
            subtitleUntil = Time.unscaledTime + Mathf.Max(2f, duration);
            subtitleBox.SetActive(true);
        }

        public void Refresh(GameManager gm, Player.PlayerInteractor interactor)
        {
            if (gm == null || root == null) return;
            bool showHud = gm.CurrentState == GameState.Playing || gm.CurrentState == GameState.Caught;
            root.SetActive(showHud);
            if (!showHud) return;

            caughtOverlay.SetActive(gm.CurrentState == GameState.Caught);

            string waterLabel = gm.Water != null ? gm.Water.GetDisplayLabel() : "Nước trung bình";
            headerMetaText.text = $"<b>BẾN VẮNG · 1998</b>   |   CHƯƠNG {(int)gm.CurrentChapter}/6 · {gm.CurrentZoneName}   |   {waterLabel}";
            string objTitle = gm.CurrentObjective != null ? gm.CurrentObjective.title : "Khám phá bến đò";
            string objDesc = gm.CurrentObjective != null ? gm.CurrentObjective.description : "";
            objectiveText.text = $"<color=#D99B52><b>{objTitle}</b></color>\n{objDesc}";

            // Status pill
            var p = gm.Player;
            string lanternStr = (p != null && p.IsLanternOn) ? "<color=#D99B52>Đèn dầu: BẬT</color>" : "Đèn dầu: TẮT";
            string stealthStr = (p != null && p.IsHiddenInCover)
                ? "<color=#8FA7A4> · Đang ẩn nấp trong sậy</color>"
                : ((p != null && p.IsCrouching) ? " · Ngồi thấp" : "");

            float warn = gm.Entity != null ? gm.Entity.WarningIntensity : 0f;
            string warnStr = "";
            if (gm.Entity != null && (gm.Entity.CurrentState == EntityAIState.Warning || gm.Entity.CurrentState == EntityAIState.Pursuing))
            {
                warnStr = "\n<color=#E06558>⚠ Nghe tiếng nước sát mạn ghe (Tắt đèn F & Cúi C)</color>";
            }
            else if (warn > 0.35f)
            {
                warnStr = "\n<color=#D99B52>Đèn dầu chao nhẹ…</color>";
            }
            statusPillText.text = lanternStr + stealthStr + warnStr;

            // Subtle red/dark edge pulse on warning
            warningVignette.color = new Color(0.24f, 0.04f, 0.03f, warn * 0.28f);

            // Interaction prompt
            string prompt = interactor != null ? interactor.CurrentPrompt : "";
            bool hasPrompt = !string.IsNullOrEmpty(prompt) && gm.CurrentState == GameState.Playing;
            promptBox.SetActive(hasPrompt);
            if (hasPrompt)
            {
                promptText.text = prompt;
                bool holding = interactor.IsHolding;
                holdBarBg.gameObject.SetActive(holding);
                if (holding)
                {
                    holdBarFill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(interactor.HoldProgress), 1f);
                }
            }

            // Subtitle timeout
            if (subtitleBox.activeSelf && Time.unscaledTime >= subtitleUntil)
            {
                subtitleBox.SetActive(false);
            }

            // Controls strip (adapts automatically between On Foot and Boat!)
            if (p != null && p.IsInBoat)
            {
                boatHudText.text = "XUỒNG BA LÁ:   W/S Chèo tiến/lùi   ·   A/D Lái lái   ·   F Đèn mũi   ·   E Cập bến   ·   Tab Sổ tay   ·   Esc Tạm dừng";
            }
            else
            {
                boatHudText.text = "WASD Di chuyển   ·   Shift Chạy   ·   C Ngồi thấp   ·   F Đèn dầu   ·   E Tương tác   ·   Tab Sổ tay   ·   Esc Tạm dừng";
            }

            // Lock prompt reminder if cursor isn't locked during Playing
            if (gm.CurrentState == GameState.Playing && Cursor.lockState != CursorLockMode.Locked && !hasPrompt)
            {
                promptBox.SetActive(true);
                promptText.text = "Nhấn chuột trái vào màn hình để khóa chuột";
                holdBarBg.gameObject.SetActive(false);
            }
        }
    }
}
