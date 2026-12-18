using UnityEngine;

namespace WindowCafe
{
    public sealed class CoffeeStation : KitchenStation
    {
        private BoxCollider2D cup;
        private Transform needle, target;
        private LineRenderer pour;
        private ParticleSystem steam;
        private HingeJoint2D lever;
        private BaristaDisplay barista;
        private bool pouring;
        private int stage;
        private float amount;
        private float Goal => stage == 0 ? .50f : .76f;
        public override int SecondsAllowed => 24 - 3 * CafeShift.Level;
        private float Margin => .12f - .016f * CafeShift.Level;
        private const string Controls = "Зажми пробел или кнопку мыши. Отпусти, когда стрелка войдёт в зелёную зону.";

        protected override void SetUp()
        {
            Plate("Корпус", -2, .15f, 3.8f, 3.7f, "#425e55");
            Plate("Ниша", -1.65f, -.3f, 2.45f, 2.55f, "#283b34");
            Plate("Бойлер", -2, 1.65f, 4.1f, 1.1f, "#edc789");
            var face = new GameObject("Бариста");
            face.transform.SetParent(transform, false);
            face.transform.localPosition = new Vector3(-3.3f, 1.67f);
            face.transform.localScale = Vector3.one * .95f;
            barista = face.AddComponent<BaristaDisplay>();

            var handle = Plate("Рычаг помпы", -3.49f, .39f, .21f, .91f, "#e4ae72", 4);
            var body = handle.gameObject.AddComponent<Rigidbody2D>();
            body.gravityScale = 0;
            lever = handle.gameObject.AddComponent<HingeJoint2D>();
            lever.autoConfigureConnectedAnchor = false;
            lever.anchor = Vector2.up * .42f;
            lever.connectedAnchor = handle.transform.TransformPoint(lever.anchor);
            lever.useLimits = true;
            lever.limits = new JointAngleLimits2D { min = -35, max = 0 };
            lever.useMotor = true;
            Plate("Носик", -1.7f, .95f, .38f, .45f, "#9d704d");
            cup = Food("cup", -1.7f, -.98f, 2.3f).gameObject.AddComponent<BoxCollider2D>();
            cup.size = new Vector2(.66f,.44f);
            Plate("Поддон", -2, -1.86f, 4.2f, .27f, "#32473d");

            Plate("Шкала дозатора", 2.85f, 0, 4.9f, .68f, "#314b42");
            target = Plate("Нужная порция", 0, 0, 4.5f * Margin * 2, .48f, "#a9db81", 1).transform;
            needle = Plate("Стрелка", 0, 0, .09f, .95f, "#fff3d4", 3).transform;
            pour = Line("Струя", Tint("#955829"), .10f, 2);
            pour.SetPosition(0, new Vector3(-1.7f, .82f));
            pour.SetPosition(1, new Vector3(-1.7f, -.62f));
            pour.enabled = false;

            var vapour = new GameObject("Пар");
            vapour.transform.SetParent(transform, false);
            vapour.transform.position = new Vector3(-1.7f, -.35f, 0);
            steam = vapour.AddComponent<ParticleSystem>();
            steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = steam.main;
            main.startLifetime = 1.3f;
            main.startSpeed = 0;
            main.startSize = new ParticleSystem.MinMaxCurve(.045f, .11f);
            main.startColor = new Color(1, .95f, .86f, .65f);
            var emission = steam.emission;
            emission.rateOverTime = 12;
            var shape = steam.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = .17f;
            var velocity = steam.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.y = .8f;
            var renderer = vapour.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = SpriteMaterial;
            renderer.sortingOrder = 5;
            Prepare("1 / 2   Эспрессо");
        }

        private void DriveLever(bool pressed)
        {
            lever.motor = new JointMotor2D { motorSpeed = pressed ? -150 : 150, maxMotorTorque = 20 };
        }

        private void Prepare(string message)
        {
            CancelAction();
            target.position = new Vector3(.6f + Goal * 4.5f, 0);
            Hud.Message(message, Controls);
        }

        public override void CancelAction()
        {
            DriveLever(false);
            amount = 0;
            pouring = false;
            pour.enabled = false;
            needle.position = new Vector3(.6f, 0);
        }

        protected override void Tick()
        {
            if (Input.GetKeyDown(KeyCode.Space) || ClickOnBoard())
                pouring = Physics2D.Raycast(new Vector2(-1.7f,.80f), Vector2.down, 3f).collider == cup;
            DriveLever(pouring);
            if (!pouring) return;
            amount = Mathf.Min(1, amount + Time.deltaTime * ((stage == 0 ? .48f : .57f) + .09f * CafeShift.Level));
            needle.position = new Vector3(.6f + amount * 4.5f, 0);
            pour.enabled = true;
            if (amount < 1 && (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0))) return;
            if (Mathf.Abs(amount - Goal) > Margin)
            {
                Hud.Fail(amount < Goal ? "Слишком маленькая порция" : "Чашка переполнена");
                return;
            }
            barista.Smile();
            DriveLever(false);
            if (++stage == 1)
            {
                steam.Play();
                pour.startColor = pour.endColor = Tint("#fff1ce");
                Prepare("2 / 2   Молочная пена");
                return;
            }
            pour.enabled = false;
            Hud.Finish("Капучино для Насти готов");
        }
    }
}
