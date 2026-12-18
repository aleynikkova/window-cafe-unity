using System.Collections.Generic;
using UnityEngine;

namespace WindowCafe
{
    public sealed class SandwichStation : KitchenStation
    {
        public override int SecondsAllowed => 30 - 4 * CafeShift.Level;
        private static readonly string[] Recipe = { "bread", "cheese", "tomato", "bread" };
        private static readonly string[] Names = { "хлеб", "сыр", "томат", "хлеб" };
        private static readonly string[] Supply = { "bread", "leaf", "cheese", "tomato", "leaf" };
        private readonly List<SpriteRenderer> moving = new();
        private readonly List<SpriteRenderer> tickets = new();
        private PhysicsMaterial2D beltMaterial;
        private float nextSpawn;
        private int supplied, assembled;

        protected override void SetUp()
        {
            beltMaterial = new PhysicsMaterial2D("Резиновая лента") { friction = .95f };
            var belt = Plate("Конвейер", 0,-1.48f,13.3f,.55f,"#41594e");
            var collider = belt.gameObject.AddComponent<BoxCollider2D>();
            collider.sharedMaterial = beltMaterial;
            collider.usedByEffector = true;
            var drive = belt.gameObject.AddComponent<SurfaceEffector2D>();
            drive.speed = 2.45f + .62f * CafeShift.Level;
            drive.forceScale = 1;
            drive.useContactForce = false;
            for (int i = -6; i <= 6; i++)
                Plate("Разметка ленты",i,-1.51f,.35f,.07f,"#9fba9c",1);
            Plate("Рецепт",0,1.34f,6.6f,1.24f,"#fff2d6");
            for (int i=0; i<Recipe.Length;i++)
                tickets.Add(Food(Recipe[i],-2.25f + 1.5f*i,1.34f,.95f));
            // Первая порция уже на ленте при входе на станцию.
            Spawn(-3f);
            nextSpawn = 1f;
            Prompt();
        }

        private void Spawn(float x)
        {
            string key = Supply[supplied++ % Supply.Length];
            var food = Food(key,x,-.40f,1.1f,5);
            var col = food.gameObject.AddComponent<BoxCollider2D>();
            col.size = new Vector2(.76f,.63f);
            col.sharedMaterial = beltMaterial;
            var body = food.gameObject.AddComponent<Rigidbody2D>();
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            moving.Add(food);
        }

        private void Prompt()
        {
            Hud.Message($"Следующий слой — {Names[assembled]}   ·   {assembled} / {Recipe.Length}",
                "Нажимай на продукты на ленте в порядке рецепта слева направо.");
        }

        protected override void Tick()
        {
            nextSpawn -= Time.deltaTime;
            if (nextSpawn <= 0)
            {
                nextSpawn = 1.18f - .09f * CafeShift.Level;
                Spawn(-6.12f);
            }
            for (int i = moving.Count - 1; i >= 0; i--)
            {
                var position = moving[i].transform.position;
                if (Mathf.Abs(position.x) <= 7 && position.y >= -3.4f) continue;

                bool missed = moving[i].name == Recipe[assembled];
                Remove(i);
                if (missed)
                {
                    Hud.Fail($"Пропущен {Names[assembled]}");
                    return;
                }
            }
            if (!ClickOnBoard()) return;
            Vector2 point = View.ScreenToWorldPoint(Input.mousePosition);
            var hit = Physics2D.OverlapPoint(point);
            int index = hit == null ? -1 : moving.FindIndex(item => item.gameObject == hit.gameObject);
            if (index < 0)
            {
                if (Mathf.Abs(point.x) <= 6.65f && point.y >= -1.76f && point.y <= .18f)
                    Hud.Fail("Промах по ленте");
                return;
            }
            if (moving[index].name != Recipe[assembled])
            {
                Hud.Fail($"Неверный ингредиент. Нужен {Names[assembled]}");
                return;
            }
            Remove(index);
            tickets[assembled].color = new Color(.52f,.68f,.53f,.7f);
            if (++assembled < Recipe.Length)
            {
                Prompt();
                return;
            }
            for (int i=moving.Count-1;i>=0;i--) Remove(i);
            Food("sandwich",0,-.24f,2.4f,6);
            Hud.Finish("Сэндвич для Серёжи готов");
        }

        private void Remove(int index)
        {
            Destroy(moving[index].gameObject);
            moving.RemoveAt(index);
        }

        protected override void OnDestroy()
        {
            Destroy(beltMaterial);
            base.OnDestroy();
        }
    }
}
