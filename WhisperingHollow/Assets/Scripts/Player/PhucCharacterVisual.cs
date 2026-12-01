using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using BenVang.Core;

namespace BenVang.Player
{
    /// <summary>
    /// Procedural first character model for Phuc. The full low-poly body is used for the main-menu
    /// preview; during first-person play, articulated hands and the oil lantern remain visible.
    /// </summary>
    public sealed class PhucCharacterVisual : MonoBehaviour
    {
        private Transform body, torso, head, leftArm, rightArm, leftLeg, rightLeg;
        private Transform viewArms, viewLeft, viewRight;
        private PlayerController player;
        private float gestureTime;
        private float movePhase;
        private bool wasLanternOn = true;
        private Camera playerCamera;
        private readonly List<Material> runtimeMaterials = new List<Material>();

        private readonly Color skinColor = new Color(0.55f, 0.34f, 0.22f);
        private readonly Color shirtColor = new Color(0.10f, 0.20f, 0.19f);
        private readonly Color pantsColor = new Color(0.095f, 0.105f, 0.11f);
        private readonly Color hairColor = new Color(0.035f, 0.032f, 0.029f);
        private readonly Color clothColor = new Color(0.55f, 0.13f, 0.085f);

        public void Initialize(Camera cam, PlayerController controller)
        {
            playerCamera = cam;
            player = controller;
            BuildFullBody();
            BuildFirstPersonArms();
        }

        private void BuildFullBody()
        {
            body = new GameObject("Phúc · mô hình nhân vật đầy đủ").transform;
            body.SetParent(transform, false);
            // The menu camera approaches from the river-facing side, so show the character's face.
            body.localRotation = Quaternion.Euler(0f, 180f, 0f);

            torso = Part("Thân áo bà ba xanh rêu", PrimitiveType.Capsule, body,
                new Vector3(0f, 1.02f, 0f), new Vector3(0.54f, 0.48f, 0.34f), shirtColor);
            Part("Cổ áo", PrimitiveType.Cylinder, body, new Vector3(0f, 1.40f, 0f),
                new Vector3(0.17f, 0.08f, 0.17f), skinColor);

            head = Part("Đầu", PrimitiveType.Sphere, body, new Vector3(0f, 1.70f, 0f),
                new Vector3(0.34f, 0.40f, 0.32f), skinColor);
            Part("Tóc", PrimitiveType.Sphere, body, new Vector3(0f, 1.91f, 0.015f),
                new Vector3(0.355f, 0.245f, 0.34f), hairColor);
            Part("Tóc mai trái", PrimitiveType.Cube, body, new Vector3(-0.30f, 1.72f, 0.015f),
                new Vector3(0.085f, 0.30f, 0.26f), hairColor);
            Part("Tóc mai phải", PrimitiveType.Cube, body, new Vector3(0.30f, 1.72f, 0.015f),
                new Vector3(0.085f, 0.30f, 0.26f), hairColor);

            // Face points along the character's local -Z direction.
            foreach (float x in new[] { -0.115f, 0.115f })
            {
                Part("Tròng mắt", PrimitiveType.Sphere, body, new Vector3(x, 1.73f, -0.285f),
                    new Vector3(0.072f, 0.055f, 0.035f), Color.white);
                Part("Đồng tử", PrimitiveType.Sphere, body, new Vector3(x, 1.73f, -0.315f),
                    new Vector3(0.028f, 0.036f, 0.018f), new Color(0.07f, 0.055f, 0.045f));
                var brow = Part("Chân mày", PrimitiveType.Cube, body, new Vector3(x, 1.815f, -0.28f),
                    new Vector3(0.09f, 0.025f, 0.035f), hairColor);
                brow.localRotation = Quaternion.Euler(0f, 0f, x < 0f ? -8f : 8f);
            }
            Part("Mũi", PrimitiveType.Sphere, body, new Vector3(0f, 1.655f, -0.325f),
                new Vector3(0.064f, 0.09f, 0.075f), skinColor * 1.12f);
            Part("Miệng", PrimitiveType.Cube, body, new Vector3(0f, 1.565f, -0.296f),
                new Vector3(0.095f, 0.018f, 0.018f), new Color(0.22f, 0.09f, 0.07f));
            foreach (float x in new[] { -0.34f, 0.34f })
                Part("Tai", PrimitiveType.Sphere, body, new Vector3(x, 1.68f, -0.015f),
                    new Vector3(0.09f, 0.13f, 0.09f), skinColor);

            // A practical red cotton scarf gives the radio operator a readable silhouette.
            Part("Khăn cổ đỏ gạch", PrimitiveType.Cube, body, new Vector3(0f, 1.39f, -0.04f),
                new Vector3(0.37f, 0.075f, 0.37f), clothColor);
            Part("Vạt khăn", PrimitiveType.Cube, body, new Vector3(0.12f, 1.25f, -0.18f),
                new Vector3(0.10f, 0.30f, 0.035f), clothColor);

            leftArm = BuildLimb("Tay trái", body, new Vector3(-0.36f, 1.26f, 0f), shirtColor, skinColor);
            rightArm = BuildLimb("Tay phải", body, new Vector3(0.36f, 1.26f, 0f), shirtColor, skinColor);
            leftLeg = BuildLeg("Ống quần trái", body, new Vector3(-0.16f, 0.64f, 0f));
            rightLeg = BuildLeg("Ống quần phải", body, new Vector3(0.16f, 0.64f, 0f));
        }

        private Transform BuildLimb(string name, Transform parent, Vector3 pivot, Color sleeve, Color skin)
        {
            var joint = new GameObject(name).transform;
            joint.SetParent(parent, false);
            joint.localPosition = pivot;
            Part(name + " · tay áo", PrimitiveType.Capsule, joint, new Vector3(0f, -0.27f, 0f),
                new Vector3(0.16f, 0.30f, 0.16f), sleeve);
            Part(name + " · cổ tay", PrimitiveType.Sphere, joint, new Vector3(0f, -0.54f, 0f),
                new Vector3(0.12f, 0.11f, 0.12f), skin);
            Part(name + " · bàn tay", PrimitiveType.Sphere, joint, new Vector3(0f, -0.65f, -0.015f),
                new Vector3(0.14f, 0.17f, 0.10f), skin);
            for (int i = 0; i < 4; i++)
            {
                float x = -0.075f + i * 0.05f;
                Part(name + " · ngón tay", PrimitiveType.Capsule, joint,
                    new Vector3(x, -0.77f, -0.035f), new Vector3(0.026f, 0.055f, 0.026f), skin);
            }
            return joint;
        }

        private Transform BuildLeg(string name, Transform parent, Vector3 pivot)
        {
            var joint = new GameObject(name).transform;
            joint.SetParent(parent, false);
            joint.localPosition = pivot;
            Part(name + " · chân", PrimitiveType.Capsule, joint, new Vector3(0f, -0.28f, 0f),
                new Vector3(0.18f, 0.34f, 0.19f), pantsColor);
            Part(name + " · dép cao su", PrimitiveType.Cube, joint, new Vector3(0f, -0.59f, -0.075f),
                new Vector3(0.22f, 0.08f, 0.34f), new Color(0.055f, 0.05f, 0.045f));
            return joint;
        }

        private void BuildFirstPersonArms()
        {
            viewArms = new GameObject("Hai tay Phúc · góc nhìn người chơi").transform;
            viewArms.SetParent(playerCamera.transform, false);
            viewArms.localPosition = Vector3.zero;

            viewLeft = BuildViewArm("Tay trái trước camera", viewArms, new Vector3(-0.34f, -0.37f, 0.54f), false);
            viewRight = BuildViewArm("Tay phải cầm đèn", viewArms, new Vector3(0.30f, -0.35f, 0.56f), true);

            var lantern = Part("Thân đèn dầu cầm tay", PrimitiveType.Cylinder, viewArms,
                new Vector3(0.23f, -0.31f, 0.72f), new Vector3(0.085f, 0.13f, 0.085f),
                new Color(0.30f, 0.12f, 0.07f));
            Part("Kính đèn dầu", PrimitiveType.Sphere, viewArms, new Vector3(0.23f, -0.30f, 0.73f),
                new Vector3(0.10f, 0.10f, 0.10f), new Color(1f, 0.60f, 0.22f));
            Part("Móc xách đèn", PrimitiveType.Cylinder, viewArms, new Vector3(0.23f, -0.19f, 0.72f),
                new Vector3(0.035f, 0.045f, 0.035f), new Color(0.30f, 0.25f, 0.16f));
        }

        private Transform BuildViewArm(string name, Transform parent, Vector3 position, bool right)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = position;
            pivot.localRotation = Quaternion.Euler(right ? -12f : 8f, right ? -8f : 10f, right ? -20f : 20f);
            Part(name + " · tay áo bà ba", PrimitiveType.Capsule, pivot,
                new Vector3(right ? -0.025f : 0.025f, -0.16f, 0.08f),
                new Vector3(0.13f, 0.23f, 0.13f), shirtColor);
            Part(name + " · bàn tay", PrimitiveType.Sphere, pivot,
                new Vector3(right ? -0.035f : 0.035f, -0.34f, 0.19f),
                new Vector3(0.13f, 0.105f, 0.12f), skinColor);
            for (int i = 0; i < 4; i++)
            {
                float x = (right ? -0.09f : -0.055f) + i * 0.045f;
                Part(name + " · ngón tay", PrimitiveType.Capsule, pivot,
                    new Vector3(x, -0.41f, 0.25f), new Vector3(0.022f, 0.045f, 0.022f), skinColor);
            }
            Part(name + " · ngón cái", PrimitiveType.Capsule, pivot,
                new Vector3(right ? 0.075f : -0.075f, -0.34f, 0.23f),
                new Vector3(0.026f, 0.055f, 0.026f), skinColor);
            return pivot;
        }

        private Transform Part(string name, PrimitiveType shape, Transform parent, Vector3 localPosition,
            Vector3 localScale, Color color)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            var collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name + " · vật liệu", color = color };
            runtimeMaterials.Add(material);
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go.transform;
        }

        private void Update()
        {
            if (playerCamera == null || player == null) return;
            var state = GameManager.Instance != null ? GameManager.Instance.CurrentState : GameState.MainMenu;
            bool inMenu = state == GameState.MainMenu;
            bool showFullBody = inMenu || player.IsThirdPersonPreview;
            if (body.gameObject.activeSelf != showFullBody) body.gameObject.SetActive(showFullBody);
            bool showHands = !inMenu && !player.IsThirdPersonPreview;
            if (viewArms.gameObject.activeSelf != showHands) viewArms.gameObject.SetActive(showHands);

            if (inMenu)
            {
                body.localRotation = Quaternion.Euler(0f, 180f, 0f);
                body.localPosition = Vector3.zero;
                torso.localPosition = new Vector3(0f, 1.02f + Mathf.Sin(Time.time * 1.3f) * 0.012f, 0f);
            }

            var kb = Keyboard.current;
            if (kb == null) return;
            Vector2 input = Vector2.zero;
            if (kb.wKey.isPressed) input.y += 1f;
            if (kb.sKey.isPressed) input.y -= 1f;
            if (kb.dKey.isPressed) input.x += 1f;
            if (kb.aKey.isPressed) input.x -= 1f;
            bool moving = state == GameState.Playing && input.sqrMagnitude > 0.01f;
            bool sprinting = moving && kb.leftShiftKey.isPressed;
            float rate = sprinting ? 12f : 8f;
            float swing = moving ? (sprinting ? 28f : 18f) : 2f;
            if (moving) movePhase += Time.deltaTime * rate;

            if (inMenu)
            {
                float idle = Mathf.Sin(Time.time * 1.6f) * 2.2f;
                leftArm.localRotation = Quaternion.Euler(idle, 0f, -2f);
                rightArm.localRotation = Quaternion.Euler(-idle, 0f, 2f);
                leftLeg.localRotation = Quaternion.identity;
                rightLeg.localRotation = Quaternion.identity;
                head.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 0.55f) * 1.5f, 0f, 0f);
            }
            else if (player.IsThirdPersonPreview)
            {
                body.localRotation = Quaternion.Euler(0f, 180f, 0f);
                body.localPosition = new Vector3(0f, player.IsCrouching ? -0.28f : 0f, 0f);
                float walk = moving ? Mathf.Sin(movePhase) * swing : Mathf.Sin(Time.time * 1.4f) * 2f;
                leftArm.localRotation = Quaternion.Euler(-walk, 0f, -2f);
                rightArm.localRotation = Quaternion.Euler(walk, 0f, 2f);
                leftLeg.localRotation = Quaternion.Euler(walk, 0f, 0f);
                rightLeg.localRotation = Quaternion.Euler(-walk, 0f, 0f);
                head.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 0.6f) * 1.2f, 0f, 0f);
                torso.localPosition = new Vector3(0f, 1.02f + Mathf.Sin(Time.time * (moving ? rate : 1.3f)) * (moving ? 0.018f : 0.009f), 0f);
            }

            if (showHands)
            {
                if (kb.eKey.wasPressedThisFrame) gestureTime = 0.7f;
                if (player.IsLanternOn != wasLanternOn)
                {
                    wasLanternOn = player.IsLanternOn;
                    gestureTime = 0.38f;
                }
                gestureTime = Mathf.Max(0f, gestureTime - Time.deltaTime);
                float walk = moving ? Mathf.Sin(movePhase) * swing : Mathf.Sin(Time.time * 1.3f) * 1.6f;
                float reach = gestureTime > 0f ? Mathf.Sin((1f - gestureTime / 0.7f) * Mathf.PI) * 32f : 0f;
                viewLeft.localRotation = Quaternion.Euler(walk, 0f, 4f + walk * 0.45f);
                viewRight.localRotation = Quaternion.Euler(-walk - reach, 0f, -5f - walk * 0.35f);
            }
        }

        private void OnDestroy()
        {
            foreach (var material in runtimeMaterials)
            {
                if (material != null) Destroy(material);
            }
            runtimeMaterials.Clear();
        }
    }
}
