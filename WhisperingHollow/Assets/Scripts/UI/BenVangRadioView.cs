using UnityEngine;
using UnityEngine.UI;
using BenVang.Core;
using BenVang.Gameplay;

namespace BenVang.UI
{
    public sealed class BenVangRadioView : MonoBehaviour
    {
        private GameObject root;
        private Text freqReadout;
        private Text stationLabel;
        private Text powerLabel;
        private Text transcriptText;
        private Slider freqSlider;
        private Image strengthFill;
        private Image dialNeedle;
        private Button listenButton;

        private bool suppressSliderCallback;

        public void Build(Transform canvasRoot)
        {
            root = UITheme.CreatePanel("RadioTunerOverlay", canvasRoot, new Color(0.015f, 0.025f, 0.024f, 0.86f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false).gameObject;

            var card = UITheme.CreatePanel("RadioDevice", root.transform, UITheme.BgPanel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-380f, -240f), new Vector2(380f, 240f));

            var titleRect = UITheme.CreateRect("Title", card.transform, new Vector2(0f, 0.84f), new Vector2(0.75f, 1f), new Vector2(24f, 0f), new Vector2(0f, -12f));
            UITheme.CreateText("TitleTxt", titleRect, "MÁY VÔ TUYẾN SÓNG NGẮN · 1998", 20, UITheme.AmberLamp, TextAnchor.MiddleLeft, useSerif: true);

            // Power button
            var pwrRect = UITheme.CreateRect("PowerBtnRect", card.transform, new Vector2(0.74f, 0.85f), new Vector2(0.96f, 0.95f), Vector2.zero, Vector2.zero);
            var pwrBtn = UITheme.CreateButton("PowerBtn", pwrRect, "NGUỒN: BẬT", () =>
            {
                GameManager.Instance.Radio.TogglePower();
            }, UITheme.BgCard, UITheme.InkLight, 14);
            powerLabel = pwrBtn.GetComponentInChildren<Text>();

            // Analog Scale Box
            var scaleBox = UITheme.CreatePanel("DialScale", card.transform, new Color(0.04f, 0.055f, 0.05f, 0.98f),
                new Vector2(0.05f, 0.56f), new Vector2(0.95f, 0.80f), Vector2.zero, Vector2.zero);

            var freqRect = UITheme.CreateRect("FreqTxt", scaleBox.transform, new Vector2(0.04f, 0.52f), new Vector2(0.45f, 0.94f), Vector2.zero, Vector2.zero);
            freqReadout = UITheme.CreateText("Freq", freqRect, "5.40 MHz", 26, UITheme.AmberLamp, TextAnchor.MiddleLeft, useMono: true);

            var stRect = UITheme.CreateRect("StationTxt", scaleBox.transform, new Vector2(0.45f, 0.52f), new Vector2(0.96f, 0.94f), Vector2.zero, Vector2.zero);
            stationLabel = UITheme.CreateText("Station", stRect, "Nhiễu nền...", 16, UITheme.InkMuted, TextAnchor.MiddleRight);

            // Dial track & needle
            var track = UITheme.CreatePanel("DialTrack", scaleBox.transform, new Color(0.18f, 0.22f, 0.20f, 1f),
                new Vector2(0.04f, 0.24f), new Vector2(0.96f, 0.30f), Vector2.zero, Vector2.zero, false);
            dialNeedle = UITheme.CreatePanel("DialNeedle", track.transform, UITheme.StampRed,
                new Vector2(0.25f, -0.8f), new Vector2(0.25f, 1.8f), new Vector2(-2f, 0f), new Vector2(2f, 0f), false);

            var markersRect = UITheme.CreateRect("Markers", scaleBox.transform, new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.22f), Vector2.zero, Vector2.zero);
            UITheme.CreateText("Marks", markersRect, "4.80          5.12          5.84          6.35          6.92          7.20 MHz", 12, UITheme.InkMuted, TextAnchor.MiddleCenter, useMono: true);

            // Frequency Slider + Fine step buttons
            var minusRect = UITheme.CreateRect("MinusRect", card.transform, new Vector2(0.05f, 0.44f), new Vector2(0.15f, 0.53f), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("MinusBtn", minusRect, "◀ -0.04", () => GameManager.Instance.Radio.TuneStep(-0.04f), fontSize: 13);

            var sliderRect = UITheme.CreateRect("SliderRect", card.transform, new Vector2(0.17f, 0.44f), new Vector2(0.83f, 0.53f), Vector2.zero, Vector2.zero);
            freqSlider = UITheme.CreateSlider("FreqSlider", sliderRect, RadioController.MinFreq, RadioController.MaxFreq, 5.40f, val =>
            {
                if (!suppressSliderCallback && GameManager.Instance != null)
                {
                    GameManager.Instance.Radio.SetFrequency(val);
                }
            });

            var plusRect = UITheme.CreateRect("PlusRect", card.transform, new Vector2(0.85f, 0.44f), new Vector2(0.95f, 0.53f), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("PlusBtn", plusRect, "+0.04 ▶", () => GameManager.Instance.Radio.TuneStep(0.04f), fontSize: 13);

            // Signal Strength bar
            var sigBg = UITheme.CreatePanel("SigBg", card.transform, new Color(0.03f, 0.04f, 0.04f, 1f),
                new Vector2(0.05f, 0.37f), new Vector2(0.95f, 0.41f), Vector2.zero, Vector2.zero);
            strengthFill = UITheme.CreatePanel("SigFill", sigBg.transform, UITheme.WaterSlate,
                Vector2.zero, new Vector2(0f, 1f), Vector2.zero, Vector2.zero, false);

            // Transcript box
            var transPanel = UITheme.CreatePanel("TranscriptPanel", card.transform, UITheme.BgVoid,
                new Vector2(0.05f, 0.14f), new Vector2(0.95f, 0.34f), Vector2.zero, Vector2.zero);
            var trRect = UITheme.CreateRect("TransInner", transPanel.transform, Vector2.zero, Vector2.one, new Vector2(14f, 8f), new Vector2(-14f, -8f));
            transcriptText = UITheme.CreateText("Transcript", trRect, "Dùng thanh kéo hoặc phím A / D để dò tần số (gợi ý: 5.84 MHz).", 15, UITheme.InkLight, TextAnchor.MiddleLeft);

            // Footer actions
            var listenRect = UITheme.CreateRect("ListenRect", card.transform, new Vector2(0.05f, 0.03f), new Vector2(0.54f, 0.11f), Vector2.zero, Vector2.zero);
            listenButton = UITheme.CreateButton("ListenBtn", listenRect, "NGHE & GHI VÀO SỔ TAY [Space]", () =>
            {
                GameManager.Instance.Radio.ListenToLockedSignal();
            }, new Color(0.28f, 0.21f, 0.11f, 1f), UITheme.AmberLamp, 15);

            var closeRect = UITheme.CreateRect("CloseRect", card.transform, new Vector2(0.68f, 0.03f), new Vector2(0.95f, 0.11f), Vector2.zero, Vector2.zero);
            UITheme.CreateButton("CloseBtn", closeRect, "ĐÓNG [Esc]", () =>
            {
                GameManager.Instance.Radio.CloseRadioTuner();
            }, fontSize: 15);

            root.SetActive(false);
        }

        public void Refresh(GameManager gm)
        {
            if (gm == null || root == null) return;
            bool visible = gm.CurrentState == GameState.RadioTuner;
            root.SetActive(visible);
            if (!visible) return;

            var radio = gm.Radio;
            powerLabel.text = radio.IsRadioPowered ? "NGUỒN: BẬT" : "NGUỒN: TẮT";
            freqReadout.text = radio.IsRadioPowered ? radio.CurrentFrequency.ToString("0.00") + " MHz" : "--.-- MHz";

            float norm = Mathf.InverseLerp(RadioController.MinFreq, RadioController.MaxFreq, radio.CurrentFrequency);
            suppressSliderCallback = true;
            freqSlider.value = radio.CurrentFrequency;
            suppressSliderCallback = false;

            dialNeedle.rectTransform.anchorMin = new Vector2(norm, -0.8f);
            dialNeedle.rectTransform.anchorMax = new Vector2(norm, 1.8f);

            strengthFill.rectTransform.anchorMax = new Vector2(radio.SignalStrength, 1f);
            strengthFill.color = radio.SignalStrength > 0.72f ? UITheme.AmberLamp : UITheme.WaterSlate;

            if (!radio.IsRadioPowered)
            {
                stationLabel.text = "Máy đã tắt";
                transcriptText.text = "Bật nguồn máy vô tuyến để dò sóng liên lạc đường thủy.";
                listenButton.interactable = false;
            }
            else if (radio.LockedSignal != null && radio.SignalStrength >= 0.72f)
            {
                stationLabel.text = "<color=#D99B52>● BẮT SÓNG: " + radio.LockedSignal.stationLabel + "</color>";
                transcriptText.text = $"<b>{radio.LockedSignal.speaker}:</b> {radio.LockedSignal.transcript}";
                listenButton.interactable = true;
            }
            else if (radio.LockedSignal != null)
            {
                stationLabel.text = "Tín hiệu yếu — chỉnh sát tần số…";
                transcriptText.text = "Đang nghe tiếng rè đứt quãng… dùng A/D để chỉnh mịn tần số.";
                listenButton.interactable = false;
            }
            else
            {
                stationLabel.text = "Nhiễu trắng";
                transcriptText.text = "Không có sóng liên lạc ở tần số này. Thử dò quanh 5.12, 5.84, 6.35 hoặc 6.92 MHz.";
                listenButton.interactable = false;
            }
        }
    }
}
