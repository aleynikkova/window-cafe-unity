using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WindowCafe
{
    public enum RunResult { Playing, Lost, Won }

    public static class CafeShift
    {
        private const string CafeScene = "Assets/Scenes/Cafe.unity";
        public const int LastLevel = 4;
        public const int MaxLives = 3;
        private static readonly HashSet<string> Served = new();

        public static bool IsOpen { get; private set; }
        public static int Level { get; private set; }
        public static int Lives { get; private set; } = MaxLives;
        public static RunResult Result { get; private set; }
        public static string UnhappyGuest { get; private set; }
        public static OrderDefinition ActiveOrder { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            ActiveOrder = null;
            IsOpen = false;
            Served.Clear();
            var data = ShiftSave.Read();
            Level = data.level;
            Lives = data.lives;
            Result = data.result;
            UnhappyGuest = data.unhappyGuest;
            Served.UnionWith(data.served);
        }

        public static bool IsServed(OrderDefinition order) => Served.Contains(order.name);
        public static void Open() => IsOpen = Result == RunResult.Playing;

        private static void Save() => ShiftSave.Write(Level, Lives, Served, Result, UnhappyGuest);

        public static void Restart()
        {
            Level = 0;
            Lives = MaxLives;
            IsOpen = true;
            Result = RunResult.Playing;
            UnhappyGuest = null;
            ActiveOrder = null;
            Served.Clear();
            Save();
            SceneManager.LoadScene(CafeScene);
        }

        public static void FinishShift()
        {
            if (Result != RunResult.Playing) return;
            Served.Clear();
            IsOpen = false;
            if (Level == LastLevel) Result = RunResult.Won;
            else Level++;
            Save();
        }

        public static void StartOrder(OrderDefinition order)
        {
            if (!IsOpen || Result != RunResult.Playing || order == null || IsServed(order) || ActiveOrder != null)
                return;
            if (!Application.CanStreamedLevelBeLoaded(order.ScenePath))
            {
                Debug.LogError($"Добавьте сцену {order.ScenePath} в список сцен Build Profiles.");
                return;
            }
            ActiveOrder = order;
            SceneManager.LoadScene(order.ScenePath);
        }

        public static void LoseLife(OrderDefinition order)
        {
            if (Result != RunResult.Playing) return;
            Lives--;
            if (Lives == 0)
            {
                UnhappyGuest = order.name;
                Result = RunResult.Lost;
                IsOpen = false;
            }
            Save();
        }

        public static void ReturnToCafe(bool completed)
        {
            if (completed && ActiveOrder != null && Result == RunResult.Playing)
            {
                Served.Add(ActiveOrder.name);
                Save();
            }
            ActiveOrder = null;
            SceneManager.LoadScene(CafeScene);
        }
    }
}
