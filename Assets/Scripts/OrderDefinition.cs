using UnityEngine;

namespace WindowCafe
{
    [CreateAssetMenu(menuName = "Кафе/Заказ")]
    public sealed class OrderDefinition : ScriptableObject
    {
        [SerializeField] private string guest;
        [SerializeField] private string dish;
        [SerializeField] private string category;
        [SerializeField] private string station;
        [SerializeField] private string scenePath;

        public string Guest => guest;
        public string Dish => dish;
        public string Category => category;
        public string Station => station;
        public string ScenePath => scenePath;
    }
}
