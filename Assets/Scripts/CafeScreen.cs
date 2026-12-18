using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace WindowCafe
{
    public sealed class CafeScreen : MonoBehaviour
    {
        [SerializeField] private OrderDefinition[] orders;
        private PanelSettings panel;
        private VisualElement screen, row, bubble;
        private Button open;
        private OrderDefinition selected;
        private static int LevelNumber => CafeShift.Level + 1;

        private void Start()
        {
            panel = CafePanel.Create(this, "CafeScreen", out screen);
            var art = screen.Q("art");
            art.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("CafeUI/Cafe"));
            art.RegisterCallback<ClickEvent>(_ => { if (CafeShift.Result == RunResult.Playing) CloseBubble(); });
            row = screen.Q("guests");
            bubble = screen.Q("bubble");
            CloseBubble();
            screen.Q<Button>("accept").clicked += () => CafeShift.StartOrder(selected);
            open = screen.Q<Button>("open");
            open.clicked += () =>
            {
                CafeShift.Open();
                ShowGuests(true);
            };

            screen.Q("ending").style.display = DisplayStyle.None;
            screen.Q<Button>("restart").clicked += CafeShift.Restart;
            if (orders.Length > 0 && orders.All(CafeShift.IsServed))
                CafeShift.FinishShift();
            screen.Q<Label>("level").text = $"Уровень {LevelNumber}";
            if (CafeShift.Result == RunResult.Lost) StartCoroutine(GuestLeaves());
            else if (CafeShift.Result == RunResult.Won) ShowEnding();
            else if (CafeShift.IsOpen) ShowGuests(false);
        }

        private void ShowGuests(bool fade)
        {
            open.style.display = DisplayStyle.None;
            for (int i = 0; i < orders.Length; i++)
            {
                var order = orders[i];
                if (CafeShift.IsServed(order)) continue;
                float center = 310 + i * 330;
                var guest = new Button(() => ShowBubble(order, center)) { name = order.name, tooltip = order.Guest };
                guest.AddToClassList("guest-portrait");
                guest.style.left = center - 149;
                guest.style.backgroundImage = new StyleBackground(order.Portrait);
                row.Add(guest);
                if (fade) StartCoroutine(Arrive(guest, i * .16f));
            }
        }

        private static IEnumerator Arrive(Button guest, float delay)
        {
            guest.style.opacity = 0;
            guest.SetEnabled(false);
            float start = Time.unscaledTime + delay;
            while (Time.unscaledTime < start + .85f)
            {
                guest.style.opacity = Mathf.SmoothStep(0, 1, (Time.unscaledTime - start) / .85f);
                yield return null;
            }
            guest.style.opacity = 1;
            guest.SetEnabled(true);
        }

        private void ShowBubble(OrderDefinition order, float center)
        {
            selected = order;
            bubble.Q<Label>("speaker").text = order.Guest;
            bubble.Q<Label>("request").text = order.Request;
            bubble.style.left = center - 152;
            bubble.style.display = DisplayStyle.Flex;
        }

        private IEnumerator GuestLeaves()
        {
            open.style.display = DisplayStyle.None;
            int index = System.Array.FindIndex(orders, order => order.name == CafeShift.UnhappyGuest);
            if (index >= 0)
            {
                var order = orders[index];
                float center = 310 + index * 330;
                var portrait = new VisualElement { pickingMode = PickingMode.Ignore };
                portrait.AddToClassList("guest-portrait");
                portrait.style.left = center - 149;
                portrait.style.backgroundImage = new StyleBackground(order.SadPortrait);
                row.Add(portrait);
                ShowBubble(order, center);
                bubble.Q<Label>("request").text = order.Complaint;
                bubble.Q<Button>("accept").style.display = DisplayStyle.None;
                yield return new WaitForSecondsRealtime(3.2f);
                float elapsed = 0;
                while (elapsed < .85f)
                {
                    float opacity = 1 - Mathf.SmoothStep(0, 1, elapsed / .85f);
                    portrait.style.opacity = opacity;
                    bubble.style.opacity = opacity;
                    yield return null;
                    elapsed += Time.unscaledDeltaTime;
                }
                portrait.RemoveFromHierarchy();
                bubble.style.display = DisplayStyle.None;
            }
            ShowEnding();
        }

        private void ShowEnding()
        {
            bool won = CafeShift.Result == RunResult.Won;
            open.style.display = DisplayStyle.None;
            screen.Q<Label>("ending-title").text = won ? "Поздравляем!" : "Игра окончена";
            screen.Q<Label>("ending-detail").text = won
                ? "Все 15 заказов поданы."
                : $"Гость ушёл недовольным. Попытка закончилась на уровне {LevelNumber}.";
            screen.Q("ending").style.display = DisplayStyle.Flex;
        }

        private void CloseBubble()
        {
            selected = null;
            bubble.style.display = DisplayStyle.None;
        }

        private void OnDestroy() => Destroy(panel);
    }
}
