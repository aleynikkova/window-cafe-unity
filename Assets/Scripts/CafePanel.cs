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
            canvas.Q("lives").generateVisualContent += DrawLives;
            root.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                float scale = Mathf.Min(evt.newRect.width / Width, evt.newRect.height / Height);
                canvas.style.scale = new Scale(new Vector2(scale, scale));
            });

            screen = canvas;
            return settings;
        }

        private static void DrawLives(MeshGenerationContext context)
        {
            var painter = context.painter2D;
            painter.strokeColor = new Color32(149, 58, 46, 255);
            painter.lineWidth = 1.5f;
            for (int index = 0; index < CafeShift.MaxLives; index++)
            {
                float center = 15 + index * 30;
                painter.fillColor = index < CafeShift.Lives
                    ? new Color32(207, 72, 59, 255)
                    : new Color32(255, 243, 218, 255);
                painter.BeginPath();
                painter.MoveTo(new Vector2(center, 22));
                painter.BezierCurveTo(new Vector2(center - 23, 7), new Vector2(center - 6, -4), new Vector2(center, 6));
                painter.BezierCurveTo(new Vector2(center + 6, -4), new Vector2(center + 23, 7), new Vector2(center, 22));
                painter.ClosePath();
                painter.Fill();
                painter.Stroke();
            }
        }
    }
}
