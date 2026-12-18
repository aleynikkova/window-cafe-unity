using UnityEngine;

namespace WindowCafe
{
    public sealed class TartStation : KitchenStation
    {
        public override int SecondsAllowed => 40 - 4 * CafeShift.Level;
        private int Required => 3 + CafeShift.Level;
        private float Spot => Mathf.Lerp(-1.06f, 1.06f, (float)berries / (Required - 1));
        private Transform hand, upper, forearm;
        private SpriteRenderer held, marker;
        private Rigidbody2D falling;
        private PhysicsMaterial2D pastry;
        private Collider2D tray;
        private float phase;
        private int berries;
        private const string Controls = "Нажми пробел или щёлкни, чтобы уронить ягоду на подсвеченное место.";

        protected override void SetUp()
        {
            Food("tart", 0, -1.18f, 3.85f);
            pastry = new PhysicsMaterial2D("Песочная основа") { friction = .85f, bounciness = .08f };
            var rim = Plate("Основа тарта", 0, -1.03f, 3.0f, .10f, "#db9c58", 1);
            tray = rim.gameObject.AddComponent<BoxCollider2D>();
            tray.sharedMaterial = pastry;

            upper = new GameObject("Плечо дозатора").transform;
            upper.SetParent(transform, false);
            upper.position = new Vector3(0,2.17f);
            forearm = new GameObject("Локоть дозатора").transform;
            forearm.SetParent(upper, false);
            forearm.localPosition = Vector3.right * 1.86f;
            hand = new GameObject("Захват").transform;
            hand.SetParent(forearm, false);
            hand.localPosition = Vector3.right * 1.86f;
            var first = Plate("Верхний рычаг",0,0,1.86f,.18f,"#546e60", 1);
            first.transform.SetParent(upper, true);
            first.transform.localPosition = new Vector3(.93f,0);
            var second = Plate("Нижний рычаг",0,0,1.86f,.14f,"#8d7256", 2);
            second.transform.SetParent(forearm,true);
            second.transform.localPosition = new Vector3(.93f,0);

            held = Food("berry",0,1,.62f,5);
            marker = Plate("Место для ягоды",Spot,-.94f,.76f,.09f,"#fff4c4",6);
            Prompt();
        }

        private void Prompt() => Hud.Message($"Укрась тарт   {berries} / {Required}", Controls);

        private void Aim()
        {
            phase += Time.deltaTime * 1.5f;
            Vector2 goal = new Vector2(Mathf.Sin(phase) * 3.25f, 1.24f);
            Vector2 delta = goal - (Vector2)upper.position;
            const float length = 1.86f;
            float bend = Mathf.Acos(Mathf.Clamp(delta.sqrMagnitude / (2 * length * length) - 1, -1, 1));
            float angle = Mathf.Atan2(delta.y,delta.x) - bend / 2;
            upper.rotation = Quaternion.Euler(0,0,angle * Mathf.Rad2Deg);
            forearm.localRotation = Quaternion.Euler(0,0,bend * Mathf.Rad2Deg);
            held.transform.position = hand.position;
        }

        protected override void Tick()
        {
            Aim();
            if (falling == null)
            {
                if (!Input.GetKeyDown(KeyCode.Space) && !ClickOnBoard()) return;
                var drop = Food("berry", hand.position.x, hand.position.y, .52f, 6);
                var collider = drop.gameObject.AddComponent<CircleCollider2D>();
                collider.radius = .39f;
                collider.sharedMaterial = pastry;
                falling = drop.gameObject.AddComponent<Rigidbody2D>();
                falling.AddForce(Vector2.down * .26f, ForceMode2D.Impulse);
                falling.AddTorque(.05f, ForceMode2D.Impulse);
                held.enabled = false;
                return;
            }
            bool hit = falling.IsTouching(tray);
            if (!hit && falling.position.y > -3.3f) return;
            bool placed = hit && Mathf.Abs(falling.position.x - Spot) <= .48f;
            if (!placed)
            {
                Hud.Fail(hit ? "Ягода упала мимо отметки" : "Ягода упала со стойки");
                return;
            }
            CancelAction();
            Food("berry", Spot, -.81f, Mathf.Min(.64f, 2.8f / Required), 6);
            if (++berries == Required)
            {
                held.enabled = marker.enabled = false;
                Hud.Finish("Ягодный тарт для Насти готов");
                return;
            }
            marker.transform.position = new Vector3(Spot, -.94f);
            Prompt();
        }

        public override void CancelAction()
        {
            if (falling == null) return;
            Destroy(falling.gameObject);
            falling = null;
            held.enabled = true;
        }

        protected override void OnDestroy()
        {
            Destroy(pastry);
            base.OnDestroy();
        }
    }
}
