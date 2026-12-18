using System.Collections.Generic;
using UnityEngine;

namespace WindowCafe
{
    // Размер рабочей поверхности камеры — 16 × 9 единиц.
    public abstract class KitchenStation : MonoBehaviour
    {
        protected StationScreen Hud { get; private set; }
        protected Camera View { get; private set; }
        protected Material SpriteMaterial => whiteRenderer.sharedMaterial;
        public abstract int SecondsAllowed { get; }
        protected bool Playing => Hud.CanPlay;

        private SpriteRenderer whiteRenderer;
        private readonly Dictionary<string, Sprite> sprites = new();
        private int lastWidth, lastHeight;

        public void Open(StationScreen hud)
        {
            Hud = hud;
            View = Camera.main;
            View.backgroundColor = Tint("#25453d");
            Resize();
            var pixel = Texture2D.whiteTexture;
            sprites["tile"] = Sprite.Create(pixel, new Rect(0, 0, pixel.width, pixel.height),
                new Vector2(.5f, .5f), pixel.width, 0, SpriteMeshType.FullRect);
            whiteRenderer = Plate("Фартук", 0, 0, 16, 9, "#a9c8b7", -12);
            for (int i = -8; i <= 8; i++)
                Plate("Шов", i * 1.4f, 0, .023f, 9, "#94b5a5", -11);
            for (int i = -3; i <= 3; i++)
                Plate("Шов", 0, i * 1.4f, 16, .025f, "#94b5a5", -11);
            Plate("Столешница", 0, -2.35f, 16, 1.9f, "#c98f59", -10);
            Plate("Край стойки", 0, -3.64f, 16, .7f, "#855434", -10);
            Plate("Блик", 0, -1.45f, 16, .08f, "#f5d399", -9);
            SetUp();
        }

        protected abstract void SetUp();
        protected abstract void Tick();
        public virtual void CancelAction() { }

        private void Update()
        {
            if (Hud == null) return;
            if (lastWidth != Screen.width || lastHeight != Screen.height) Resize();
            if (Playing) Tick();
        }

        private void Resize()
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            View.orthographicSize = Mathf.Max(4.5f, 8f / ((float)Mathf.Max(lastWidth, 1) / Mathf.Max(lastHeight, 1)));
        }

        protected bool ClickOnBoard()
        {
            if (!Input.GetMouseButtonDown(0)) return false;
            Vector3 point = View.ScreenToWorldPoint(Input.mousePosition);
            return Mathf.Abs(point.x) < 8 && point.y > -2.9f && point.y < 2.45f;
        }

        protected static Color Tint(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }

        protected SpriteRenderer Food(string key, float x, float y, float size, int layer = 3)
        {
            if (!sprites.TryGetValue(key, out Sprite sprite))
            {
                var tex = Resources.Load<Texture2D>("Kitchen/" + key);
                sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height),
                    new Vector2(.5f, .5f), tex.width, 0, SpriteMeshType.FullRect);
                sprites.Add(key, sprite);
            }
            return Draw(key, sprite, x, y, size, size, layer);
        }

        protected SpriteRenderer Plate(string name, float x, float y, float w, float h, string color, int order = 0)
        {
            var renderer = Draw(name, sprites["tile"], x, y, w, h, order);
            renderer.color = Tint(color);
            return renderer;
        }

        private SpriteRenderer Draw(string label, Sprite sprite, float x, float y, float w, float h, int order)
        {
            var obj = new GameObject(label);
            obj.transform.SetParent(transform, false);
            obj.transform.localPosition = new Vector3(x, y, 0);
            obj.transform.localScale = new Vector3(w, h, 1);
            var renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }

        protected LineRenderer Line(string label, Color color, float width, int count)
        {
            var obj = new GameObject(label);
            obj.transform.SetParent(transform, false);
            var line = obj.AddComponent<LineRenderer>();
            line.sharedMaterial = SpriteMaterial;
            line.startColor = line.endColor = color;
            line.startWidth = line.endWidth = width;
            line.numCapVertices = 5;
            line.positionCount = count;
            line.sortingOrder = 2;
            return line;
        }

        protected virtual void OnDestroy()
        {
            foreach (var sprite in sprites.Values) Destroy(sprite);
        }
    }
}
