using UnityEngine;

namespace WindowCafe
{
    // Табло на корпусе кофемашины показывает реакцию на удачную порцию.
    public sealed class BaristaDisplay : MonoBehaviour
    {
        private readonly Sprite[] frames = new Sprite[3];
        private SpriteRenderer display;
        private float smileUntil;

        private void Awake()
        {
            var atlas = Resources.Load<Texture2D>("Kitchen/barista");
            int width = atlas.width / frames.Length;
            for (int i = 0; i < frames.Length; i++)
                frames[i] = Sprite.Create(atlas, new Rect(i * width, 0, width, atlas.height),
                    new Vector2(.5f, .5f), width, 0, SpriteMeshType.FullRect);
            display = gameObject.AddComponent<SpriteRenderer>();
            display.sortingOrder = 5;
            display.sprite = frames[0];
        }

        public void Smile() => smileUntil = Time.time + 1.8f;

        private void Update()
        {
            int frame = Time.time < smileUntil ? 2 : (Time.time % 2.8f < .16f ? 1 : 0);
            display.sprite = frames[frame];
        }

        private void OnDestroy()
        {
            foreach (var frame in frames) Destroy(frame);
        }
    }
}
