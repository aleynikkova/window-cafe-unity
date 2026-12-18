using UnityEngine;

namespace WindowCafe
{
    [CreateAssetMenu(menuName = "Кафе/Заказ")]
    public sealed class OrderDefinition : ScriptableObject
    {
        [SerializeField] private string guest;
        [SerializeField] private string request;
        [SerializeField] private Texture2D portrait;
        [SerializeField] private string dish;
        [SerializeField] private string category;
        [SerializeField] private string station;
        [SerializeField] private string scenePath;

        [SerializeField] private Texture2D sadPortrait;
        [SerializeField] private string complaint;
        public Texture2D SadPortrait => sadPortrait;
        public string Complaint => complaint;

        public string Guest => guest;
        public string Request => request;
        public Texture2D Portrait => portrait;
        public string Dish => dish;
        public string Category => category;
        public string Station => station;
        public string ScenePath => scenePath;
    }
}
