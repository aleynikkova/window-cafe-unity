using UnityEngine;
using UnityEngine.UIElements;

namespace WindowCafe
{
    public sealed class StationScreen : MonoBehaviour
    {
        [SerializeField] private OrderDefinition sampleOrder;
        private PanelSettings panel;
        private Label status, instruction;
        private Button serve;
        public bool Ready { get; private set; }
        public bool Leaving { get; private set; }

        private void Start()
        {
            panel = CafePanel.Create(this, "StationScreen", out VisualElement screen);
            var root = screen;
            while (root.parent != null && !root.ClassListContains("viewport")) root = root.parent;
            root.style.backgroundColor = Color.clear;
            var order = CafeShift.ActiveOrder ?? sampleOrder;
            screen.Q<Label>("station-name").text = order.Station;
            screen.Q<Label>("station-order").text = $"{order.Guest}  /  {order.Dish}";
            status = screen.Q<Label>("status");
            instruction = screen.Q<Label>("instruction");
            serve = screen.Q<Button>("serve");
            serve.style.display = DisplayStyle.None;
            serve.clicked += () => Leave(true);
            screen.Q<Button>("back").clicked += () => Leave(false);
            GetComponent<KitchenStation>().Open(this);
        }

        public void Message(string title, string hint)
        {
            status.text = title;
            instruction.text = hint;
        }

        public void Finish(string dish)
        {
            Ready = true;
            Message(dish, "Заказ готов к подаче.");
            serve.style.display = DisplayStyle.Flex;
        }

        private void Leave(bool success)
        {
            if (Leaving || (success && !Ready)) return;
            Leaving = true;
            CafeShift.ReturnToCafe(success);
        }

        private void OnDestroy() => Destroy(panel);
    }
}
