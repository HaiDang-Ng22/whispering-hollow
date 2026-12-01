using UnityEngine;
using UnityEngine.UI;

namespace BenVang.UI
{
    public static class UITheme
    {
        // Authentic 1998 Mekong Delta nocturnal waterways palette (no neon/purple slop)
        public static readonly Color BgVoid = new Color(0.031f, 0.047f, 0.047f, 0.92f);
        public static readonly Color BgPanel = new Color(0.055f, 0.082f, 0.078f, 0.94f);
        public static readonly Color BgCard = new Color(0.086f, 0.122f, 0.114f, 0.92f);
        public static readonly Color PaperGround = new Color(0.86f, 0.80f, 0.68f, 0.98f);
        public static readonly Color PaperDark = new Color(0.75f, 0.68f, 0.55f, 0.98f);

        public static readonly Color InkLight = new Color(0.93f, 0.91f, 0.85f, 1f);
        public static readonly Color InkMuted = new Color(0.62f, 0.71f, 0.69f, 1f);
        public static readonly Color InkDark = new Color(0.12f, 0.10f, 0.08f, 1f);
        public static readonly Color AmberLamp = new Color(0.85f, 0.61f, 0.32f, 1f);
        public static readonly Color StampRed = new Color(0.68f, 0.24f, 0.19f, 1f);
        public static readonly Color WaterSlate = new Color(0.45f, 0.64f, 0.66f, 1f);
        public static readonly Color BorderWeathered = new Color(0.42f, 0.36f, 0.26f, 0.75f);

        private static Font bodyFont;
        private static Font serifFont;
        private static Font monoFont;

        public static void EnsureFonts()
        {
            if (bodyFont == null)
                bodyFont = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI", "Tahoma", "Arial" }, 18);
            if (serifFont == null)
                serifFont = Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Palatino Linotype", "Times New Roman", "Segoe UI" }, 22);
            if (monoFont == null)
                monoFont = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New", "Segoe UI" }, 18);
        }

        public static Font BodyFont { get { EnsureFonts(); return bodyFont; } }
        public static Font SerifFont { get { EnsureFonts(); return serifFont; } }
        public static Font MonoFont { get { EnsureFonts(); return monoFont; } }

        public static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        public static Image CreatePanel(string name, Transform parent, Color bgColor, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, bool withBorder = true)
        {
            var rt = CreateRect(name, parent, anchorMin, anchorMax, offsetMin, offsetMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = bgColor;
            if (withBorder)
            {
                var outline = rt.gameObject.AddComponent<Outline>();
                outline.effectColor = BorderWeathered;
                outline.effectDistance = new Vector2(1f, -1f);
            }
            return img;
        }

        public static Text CreateText(
            string name,
            Transform parent,
            string content,
            int size,
            Color color,
            TextAnchor align = TextAnchor.UpperLeft,
            bool useSerif = false,
            bool useMono = false)
        {
            var rt = CreateRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = useMono ? MonoFont : (useSerif ? SerifFont : BodyFont);
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.text = content;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Button CreateButton(
            string name,
            Transform parent,
            string label,
            UnityEngine.Events.UnityAction onClick,
            Color? bgColor = null,
            Color? textColor = null,
            int fontSize = 18)
        {
            var img = CreatePanel(name, parent, bgColor ?? BgCard, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var btn = img.gameObject.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.18f, 1.12f, 1.02f, 1f);
            colors.pressedColor = new Color(0.82f, 0.78f, 0.72f, 1f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            btn.colors = colors;
            if (onClick != null) btn.onClick.AddListener(onClick);

            var txt = CreateText("Label", img.transform, label, fontSize, textColor ?? InkLight, TextAnchor.MiddleCenter);
            txt.rectTransform.offsetMin = new Vector2(12f, 4f);
            txt.rectTransform.offsetMax = new Vector2(-12f, -4f);
            return btn;
        }

        public static Slider CreateSlider(string name, Transform parent, float min, float max, float value, UnityEngine.Events.UnityAction<float> onChanged)
        {
            var root = CreateRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var slider = root.gameObject.AddComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = value;

            var bg = CreatePanel("Background", root, new Color(0.03f, 0.05f, 0.05f, 0.95f),
                new Vector2(0f, 0.32f), new Vector2(1f, 0.68f), Vector2.zero, Vector2.zero);

            var fillArea = CreateRect("FillArea", root, new Vector2(0f, 0.32f), new Vector2(1f, 0.68f), new Vector2(4f, 2f), new Vector2(-4f, -2f));
            var fill = CreatePanel("Fill", fillArea, AmberLamp, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, false);
            slider.fillRect = fill.rectTransform;

            var handleArea = CreateRect("HandleArea", root, Vector2.zero, Vector2.one, new Vector2(8f, 0f), new Vector2(-8f, 0f));
            var handle = CreatePanel("Handle", handleArea, PaperGround, new Vector2(0.5f, 0.1f), new Vector2(0.5f, 0.9f), new Vector2(-8f, 0f), new Vector2(8f, 0f));
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;

            if (onChanged != null) slider.onValueChanged.AddListener(onChanged);
            return slider;
        }
    }
}
