using System.Collections;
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
        private Label clock;
        private VisualElement lives;
        private Label mistake;
        private KitchenStation station;
        private OrderDefinition order;
        private double deadline;
        private double hideMistakeAt;
        private int displayedSeconds = -1;
        private int lastMistakeFrame = -1;
        private bool failed;
        public bool CanPlay => !Ready && !Leaving && !failed && Time.frameCount != lastMistakeFrame && Time.timeAsDouble < deadline;
        public bool Ready { get; private set; }
        public bool Leaving { get; private set; }

        private void Start()
        {
            panel = CafePanel.Create(this, "StationScreen", out VisualElement screen);
            var root = screen;
            while (root.parent != null && !root.ClassListContains("viewport")) root = root.parent;
            root.style.backgroundColor = Color.clear;
            order = CafeShift.ActiveOrder ?? sampleOrder;
            screen.Q<Label>("station-name").text = order.Station;
            status = screen.Q<Label>("status");
            instruction = screen.Q<Label>("instruction");
            serve = screen.Q<Button>("serve");
            serve.style.display = DisplayStyle.None;
            serve.clicked += () => Leave(true);
            screen.Q<Button>("back").clicked += () => Leave(false);
            station = GetComponent<KitchenStation>();
            lives = screen.Q("lives");
            mistake = screen.Q<Label>("mistake");
            clock = screen.Q<Label>("clock");
            deadline = Time.timeAsDouble + station.SecondsAllowed;
            UpdateClock();
            station.Open(this);
        }

        private void Update()
        {
            if (clock == null || Ready || Leaving || failed) return;
            if (hideMistakeAt > 0 && Time.timeAsDouble >= hideMistakeAt)
            {
                mistake.style.display = DisplayStyle.None;
                hideMistakeAt = 0;
            }
            if (Time.timeAsDouble >= deadline) Fail("Время вышло");
            UpdateClock();
        }

        private void UpdateClock()
        {
            int seconds = Mathf.Max(0, Mathf.CeilToInt((float)(deadline - Time.timeAsDouble)));
            if (seconds == displayedSeconds) return;
            displayedSeconds = seconds;
            clock.text = $"Осталось  {seconds} с";
            clock.EnableInClassList("clock-urgent", seconds <= 5);
        }

        public void Fail(string reason)
        {
            if (Ready || Leaving || failed || Time.frameCount == lastMistakeFrame) return;
            lastMistakeFrame = Time.frameCount;
            station.CancelAction();
            CafeShift.LoseLife(order);
            lives.MarkDirtyRepaint();
            if (CafeShift.Result == RunResult.Playing)
            {
                if (Time.timeAsDouble >= deadline) deadline = Time.timeAsDouble + station.SecondsAllowed;
                mistake.text = $"{reason}  ·  −1 жизнь";
                mistake.style.display = DisplayStyle.Flex;
                hideMistakeAt = Time.timeAsDouble + 1.8;
                return;
            }
            failed = true;
            mistake.style.display = DisplayStyle.None;
            Message(reason, "Гость ждёт у стойки.");
            StartCoroutine(ReturnAfterFailure());
        }

        private IEnumerator ReturnAfterFailure()
        {
            yield return new WaitForSecondsRealtime(1.1f);
            Leave(false);
        }

        public void Message(string title, string hint)
        {
            status.text = title;
            instruction.text = hint;
        }

        public void Finish(string dish)
        {
            if (!CanPlay) return;
            Ready = true;
            mistake.style.display = DisplayStyle.None;
            clock.text = "Заказ готов";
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
