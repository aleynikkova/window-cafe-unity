using UnityEngine;
using UnityEngine.UIElements;

namespace WindowCafe
{
    public static class CafePanel
    {
        private const float Width = 1280;
        private const float Height = 720;

        public static PanelSettings Create(Component owner, string layout, out VisualElement screen)
        {
            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = Resources.Load<ThemeStyleSheet>("CafeUI/CafeTheme");

            var ui = new GameObject("Интерфейс");
            ui.SetActive(false);
            ui.transform.SetParent(owner.transform, false);

            var document = ui.AddComponent<UIDocument>();
            document.panelSettings = settings;
            document.visualTreeAsset = Resources.Load<VisualTreeAsset>($"CafeUI/{layout}");
            ui.SetActive(true);

            VisualElement root = document.rootVisualElement;
            root.AddToClassList("viewport");
            VisualElement canvas = root.Q("screen");
            root.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                float scale = Mathf.Min(evt.newRect.width / Width, evt.newRect.height / Height);
                canvas.style.scale = new Scale(new Vector2(scale, scale));
            });

            screen = canvas;
            return settings;
        }
    }
}
