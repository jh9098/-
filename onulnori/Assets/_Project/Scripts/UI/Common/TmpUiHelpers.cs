using TMPro;
using UnityEngine;
using UnityEngine.UI;
using OnulNori.Core;

namespace OnulNori.UI.Common
{
    public static class TmpUiHelpers
    {
        public static void ClearChildren(Transform root)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(root.GetChild(i).gameObject);
            }
        }

        public static GameObject CreateCard(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            go.transform.SetParent(parent, false);

            var image = go.GetComponent<Image>();
            image.color = AppPalette.Surface;

            var layout = go.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 20, 20);
            layout.spacing = 10;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;

            var fitter = go.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            return go;
        }

        public static TextMeshProUGUI CreateText(Transform parent, string name, string text, int size, FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = AppPalette.TextPrimary;
            tmp.enableWordWrapping = true;
            if (TMP_Settings.instance != null && TMP_Settings.instance.defaultFontAsset != null)
            {
                tmp.font = TMP_Settings.instance.defaultFontAsset;
            }
            return tmp;
        }

        public static Button CreateButton(Transform parent, string name, string label, Color bgColor, int height = 110)
        {
            var buttonGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            buttonGo.transform.SetParent(parent, false);

            var image = buttonGo.GetComponent<Image>();
            image.color = bgColor;

            var layout = buttonGo.GetComponent<LayoutElement>();
            layout.preferredHeight = height;

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(buttonGo.transform, false);
            var text = labelGo.GetComponent<TextMeshProUGUI>();
            text.text = label;
            text.fontSize = 34;
            text.alignment = TextAlignmentOptions.Center;
            text.color = AppPalette.TextPrimary;
            if (TMP_Settings.instance != null && TMP_Settings.instance.defaultFontAsset != null)
            {
                text.font = TMP_Settings.instance.defaultFontAsset;
            }

            var rect = labelGo.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(20, 12);
            rect.offsetMax = new Vector2(-20, -12);

            return buttonGo.GetComponent<Button>();
        }
    }
}
