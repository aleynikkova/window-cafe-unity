using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WindowCafe
{
    public static class CafeShift
    {
        private const string CafeScene = "Assets/Scenes/Cafe.unity";
        private static readonly HashSet<string> Served = new();

        public static OrderDefinition ActiveOrder { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            ActiveOrder = null;
            Served.Clear();
            ShiftSave.Read(Served);
        }

        public static bool IsServed(OrderDefinition order) => Served.Contains(order.name);

        public static void NewShift()
        {
            Served.Clear();
            ShiftSave.Write(Served);
            SceneManager.LoadScene(CafeScene);
        }

        public static void StartOrder(OrderDefinition order)
        {
            if (order == null || IsServed(order) || ActiveOrder != null)
                return;

            if (!Application.CanStreamedLevelBeLoaded(order.ScenePath))
            {
                Debug.LogError($"Добавьте сцену {order.ScenePath} в список сцен Build Profiles.");
                return;
            }

            ActiveOrder = order;
            SceneManager.LoadScene(order.ScenePath);
        }

        public static void ReturnToCafe(bool completed)
        {
            if (completed && ActiveOrder != null)
            {
                Served.Add(ActiveOrder.name);
                ShiftSave.Write(Served);
            }

            ActiveOrder = null;
            SceneManager.LoadScene(CafeScene);
        }
    }
}
