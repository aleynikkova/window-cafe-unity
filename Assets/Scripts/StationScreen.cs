using UnityEngine;
using UnityEngine.UIElements;

namespace WindowCafe
{
    public sealed class StationScreen : MonoBehaviour
    {
        [SerializeField] private OrderDefinition sampleOrder;

        private PanelSettings panel;
        private bool returning;

        private void Start()
        {
            panel = CafePanel.Create(this, "StationScreen", out VisualElement screen);

            OrderDefinition order = CafeShift.ActiveOrder ?? sampleOrder;
            screen.Q<Label>("station-category").text = order.Category.ToUpperInvariant();
            screen.Q<Label>("station-name").text = order.Station;
            screen.Q<Label>("station-order").text = $"{order.Guest} · {order.Dish}";
            screen.Q<Button>("complete").clicked += CompleteOrder;
            screen.Q<Button>("back").clicked += () => Return(false);
            screen.Q<Button>("complete").SetEnabled(CafeShift.ActiveOrder != null);
        }

        // Вызвать после победы, когда кнопка будет заменена мини-игрой.
        public void CompleteOrder() => Return(true);

        private void Return(bool completed)
        {
            if (returning)
                return;

            returning = true;
            CafeShift.ReturnToCafe(completed);
        }

        private void OnDestroy() => Destroy(panel);
    }
}
