using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace WindowCafe
{
    public sealed class CafeScreen : MonoBehaviour
    {
        [SerializeField] private OrderDefinition[] orders;

        private PanelSettings panel;

        private void Start()
        {
            panel = CafePanel.Create(this, "CafeScreen", out VisualElement screen);
            screen.Q("art").style.backgroundImage = new StyleBackground(
                Resources.Load<Texture2D>("CafeUI/Cafe"));

            int served = orders.Count(CafeShift.IsServed);
            screen.Q<Label>("shift-count").text = $"Готово  {served} / {orders.Length}";
            screen.Q<Label>("prompt").text = served == orders.Length
                ? "Все заказы готовы!"
                : "Выбери гостя, чтобы принять заказ";

            if (served == orders.Length)
            {
                var next = new Button(CafeShift.NewShift) { text = "Начать новую смену" };
                next.AddToClassList("ticket-button");
                next.AddToClassList("complete");
                next.AddToClassList("new-shift");
                screen.Add(next);
            }

            VisualElement cards = screen.Q("cards");
            VisualElement guests = screen.Q("guests");

            foreach (OrderDefinition order in orders)
            {
                bool completed = CafeShift.IsServed(order);
                var card = new Button(() => CafeShift.StartOrder(order));
                card.AddToClassList("order-card");
                AddLabel(card, completed ? "ЗАКАЗ ГОТОВ" : order.Category.ToUpperInvariant(), "order-category");
                AddLabel(card, order.Dish, "order-dish");
                AddLabel(card, order.Guest, "order-guest");
                card.SetEnabled(!completed);
                cards.Add(card);

                var guest = new Button(() => CafeShift.StartOrder(order)) { tooltip = order.Guest };
                guest.AddToClassList("guest-hit");
                guest.focusable = false;
                guest.SetEnabled(!completed);
                guests.Add(guest);
            }
        }

        private static void AddLabel(VisualElement parent, string text, string className)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(className);
            parent.Add(label);
        }

        private void OnDestroy() => Destroy(panel);
    }
}
