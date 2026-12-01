using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BenVang.Core;
using BenVang.Gameplay;
using BenVang.Save;

namespace BenVang.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        public Camera PlayerCamera { get; private set; }
        public Light HandheldLantern { get; private set; }
        public bool IsCrouching { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsHiddenInCover => activeHidingSpots.Count > 0 && IsCrouching;
        public bool IsLanternOn { get; private set; } = true;
        public bool IsInBoat => ActiveBoat != null;
        public bool IsThirdPersonPreview { get; private set; }
        public BoatController ActiveBoat { get; private set; }

        private CharacterController controller;
        private Transform cameraPivot;
        private float lookYaw = 180f;
        private float lookPitch;
        private float mouseSensitivity = 0.14f;
        private bool reducedShake;
        private float verticalVelocity;
        private float stepTimer;
        private float bobTimer;
        private float defaultLanternIntensity = 2.6f;

        private readonly HashSet<int> activeHidingSpots = new HashSet<int>();
        private Vector3 menuOrbitAnchor = new Vector3(0f, 1.8f, 3.5f);

        private const float StandHeight = 1.75f;
        private const float CrouchHeight = 1.05f;
        private const float StandEyeY = 1.54f;
        private const float CrouchEyeY = 0.88f;

        public void InitializeCameraAndLantern(Camera cam, Light lantern)
        {
            controller = GetComponent<CharacterController>();
            PlayerCamera = cam;
            cameraPivot = cam.transform;
            HandheldLantern = lantern;
            if (lantern != null)
            {
                defaultLanternIntensity = lantern.intensity;
            }
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public float GetYaw() => lookYaw;

        public void SetThirdPersonPreview(bool enabled)
        {
            IsThirdPersonPreview = enabled;
            if (cameraPivot == null) return;
            cameraPivot.localPosition = enabled ? new Vector3(0f, 2.05f, -3.8f) : new Vector3(0f, IsCrouching ? CrouchEyeY : StandEyeY, 0f);
            cameraPivot.localRotation = Quaternion.Euler(lookPitch, 0f, 0f);
        }

        public void ApplySettings(GameSettingsData settings)
        {
            if (settings == null) return;
            mouseSensitivity = Mathf.Clamp(settings.mouseSensitivity, 0.04f, 0.45f);
            reducedShake = settings.reducedCameraShake;
            if (PlayerCamera != null)
            {
                PlayerCamera.fieldOfView = Mathf.Clamp(settings.fieldOfView, 60f, 95f);
            }
        }

        public void TeleportTo(Vector3 position, float yaw)
        {
            if (controller != null) controller.enabled = false;
            transform.position = position;
            lookYaw = yaw;
            lookPitch = 0f;
            verticalVelocity = 0f;
            transform.rotation = Quaternion.Euler(0f, lookYaw, 0f);
            if (cameraPivot != null)
            {
                cameraPivot.localPosition = IsThirdPersonPreview ? new Vector3(0f, 2.05f, -3.8f) : new Vector3(0f, StandEyeY, 0f);
                cameraPivot.localRotation = Quaternion.Euler(lookPitch, 0f, 0f);
            }
            IsCrouching = false;
            if (controller != null)
            {
                controller.height = StandHeight;
                controller.center = new Vector3(0f, StandHeight * 0.5f, 0f);
                controller.enabled = true;
            }
        }

        public void SetLantern(bool on, bool silent = false)
        {
            if (IsLanternOn == on && !silent) return;
            IsLanternOn = on;
            if (HandheldLantern != null)
            {
                HandheldLantern.enabled = on;
            }
            if (!silent && GameManager.Instance != null && GameManager.Instance.Audio != null)
            {
                GameManager.Instance.Audio.PlaySwitchCue();
            }
            GameEvents.RaisePlayerLanternChanged(on);
        }

        public void SetEntityFlicker(float warningStrength)
        {
            if (HandheldLantern == null || !IsLanternOn) return;
            if (warningStrength <= 0.01f)
            {
                HandheldLantern.intensity = defaultLanternIntensity;
                return;
            }
            float noise = Mathf.PerlinNoise(Time.time * 16f, 3.7f);
            float dip = Mathf.Lerp(1f, 0.25f + noise * 0.7f, warningStrength);
            HandheldLantern.intensity = defaultLanternIntensity * dip;
        }

        public void BoardBoat(BoatController boat, bool silent = false)
        {
            if (boat == null) return;
            SetThirdPersonPreview(false);
            SetThirdPersonPreview(false);
            ActiveBoat = boat;
            IsCrouching = false;
            if (controller != null) controller.enabled = false;
            boat.SetPilot(this);
            if (!silent)
            {
                GameEvents.RaiseBoatModeChanged(true, boat.CurrentDockName);
            }
        }

        public void ExitBoatTo(Vector3 dockPosition, float dockYaw)
        {
            if (ActiveBoat == null) return;
            var prevBoat = ActiveBoat;
            ActiveBoat = null;
            prevBoat.ClearPilot();
            TeleportTo(dockPosition, dockYaw);
            GameEvents.RaiseBoatModeChanged(false, "");
        }

        public void ExitBoatImmediate()
        {
            if (ActiveBoat != null)
            {
                ActiveBoat.ClearPilot();
                ActiveBoat = null;
            }
            if (controller != null) controller.enabled = true;
        }

        public void RegisterHidingSpot(int id, bool inside)
        {
            bool prev = IsHiddenInCover;
            if (inside) activeHidingSpots.Add(id);
            else activeHidingSpots.Remove(id);

            if (prev != IsHiddenInCover)
            {
                GameEvents.RaisePlayerHiddenChanged(IsHiddenInCover);
            }
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            if (gm.CurrentState == GameState.MainMenu)
            {
                UpdateMenuCamera();
                return;
            }

            if (gm.CurrentState != GameState.Playing)
            {
                IsSprinting = false;
                return;
            }

            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb == null || mouse == null) return;

            HandleMouseLook(mouse);

            if (kb.fKey.wasPressedThisFrame)
            {
                SetLantern(!IsLanternOn);
            }

            if (IsInBoat)
            {
                UpdateInBoat();
                return;
            }

            HandleCrouch(kb);
            HandleMovement(kb);
            UpdateZoneTracking();
        }

        private void UpdateMenuCamera()
        {
            if (cameraPivot == null) return;
            float t = Time.time * 0.12f;
            Vector3 lookPos = new Vector3(Mathf.Sin(t) * 1.8f, 1.9f, -1.0f);
            cameraPivot.position = menuOrbitAnchor + new Vector3(Mathf.Sin(t * 0.7f) * 1.4f, Mathf.Cos(t * 0.5f) * 0.15f, Mathf.Cos(t * 0.4f) * 1.1f);
            cameraPivot.LookAt(lookPos);
        }

        private bool ignoreNextMouseDelta;

        private void HandleMouseLook(Mouse mouse)
        {
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    ignoreNextMouseDelta = true;
                }
                return;
            }

            if (ignoreNextMouseDelta)
            {
                ignoreNextMouseDelta = false;
                return;
            }

            Vector2 delta = mouse.delta.ReadValue();
            lookYaw += delta.x * mouseSensitivity;
            lookPitch = Mathf.Clamp(lookPitch - delta.y * mouseSensitivity, -82f, 82f);

            var kb = Keyboard.current;
            if (kb != null && kb.vKey.wasPressedThisFrame) SetThirdPersonPreview(!IsThirdPersonPreview);

            transform.rotation = Quaternion.Euler(0f, lookYaw, 0f);
            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.Euler(lookPitch, 0f, 0f);
            }
        }

        private void HandleCrouch(Keyboard kb)
        {
            if (kb.cKey.wasPressedThisFrame)
            {
                bool prevHidden = IsHiddenInCover;
                IsCrouching = !IsCrouching;
                if (prevHidden != IsHiddenInCover)
                {
                    GameEvents.RaisePlayerHiddenChanged(IsHiddenInCover);
                }
            }

            float targetH = IsCrouching ? CrouchHeight : StandHeight;
            controller.height = Mathf.Lerp(controller.height, targetH, Time.deltaTime * 10f);
            controller.center = new Vector3(0f, controller.height * 0.5f, 0f);

            if (cameraPivot != null)
            {
                float targetEye = IsThirdPersonPreview ? (IsCrouching ? 1.55f : 2.05f) : (IsCrouching ? CrouchEyeY : StandEyeY);
                var lp = cameraPivot.localPosition;
                lp.y = Mathf.Lerp(lp.y, targetEye, Time.deltaTime * 10f);
                cameraPivot.localPosition = lp;
            }
        }

        private void HandleMovement(Keyboard kb)
        {
            Vector3 move = Vector3.zero;
            if (kb.wKey.isPressed) move += transform.forward;
            if (kb.sKey.isPressed) move -= transform.forward;
            if (kb.aKey.isPressed) move -= transform.right;
            if (kb.dKey.isPressed) move += transform.right;
            move.y = 0f;
            if (move.sqrMagnitude > 1f) move.Normalize();

            var gm = GameManager.Instance;
            float waterY = gm.Water != null ? gm.Water.GetWaterHeight() : -0.24f;
            bool inWater = transform.position.y < waterY + 0.14f;

            bool wantsSprint = kb.leftShiftKey.isPressed && !IsCrouching && move.sqrMagnitude > 0.05f;
            IsSprinting = wantsSprint;

            float speed = IsCrouching ? 1.55f : (wantsSprint ? 4.15f : 2.55f);
            if (inWater) speed *= 0.68f;

            if (controller.isGrounded)
            {
                verticalVelocity = -1.5f;
            }
            else
            {
                verticalVelocity -= 14f * Time.deltaTime;
            }

            Vector3 velocity = move * speed + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);

            // Prevent player from wading off into deep abyss outside playable canal bounds
            var pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -11.5f, 11.5f);
            pos.z = Mathf.Clamp(pos.z, -3.5f, 74f);
            transform.position = pos;

            // Subtle head-bob and footstep audio
            float horizSpeed = move.magnitude * speed;
            if (horizSpeed > 0.2f && controller.isGrounded)
            {
                float stepInterval = wantsSprint ? 0.36f : (IsCrouching ? 0.66f : 0.50f);
                stepTimer += Time.deltaTime;
                if (stepTimer >= stepInterval)
                {
                    stepTimer = 0f;
                    if (gm.Audio != null) gm.Audio.PlayFootstepCue(inWater);
                }

                if (!reducedShake && cameraPivot != null)
                {
                    bobTimer += Time.deltaTime * (wantsSprint ? 11f : 7.5f);
                    var lp = cameraPivot.localPosition;
                    float baseEye = IsThirdPersonPreview ? (IsCrouching ? 1.55f : 2.05f) : (IsCrouching ? CrouchEyeY : StandEyeY);
                    lp.y = Mathf.Lerp(lp.y, baseEye + Mathf.Sin(bobTimer) * (wantsSprint ? 0.036f : 0.02f), Time.deltaTime * 14f);
                    cameraPivot.localPosition = lp;
                }
            }
        }

        private void UpdateInBoat()
        {
            if (ActiveBoat == null) return;
            transform.position = ActiveBoat.GetSeatWorldPosition();
            if (cameraPivot != null)
            {
                float sway = reducedShake ? 0f : Mathf.Sin(Time.time * 1.4f) * 0.015f;
                cameraPivot.localPosition = new Vector3(0f, 1.18f + sway, 0f);
            }
            UpdateZoneTracking();
        }

        private void UpdateZoneTracking()
        {
            var gm = GameManager.Instance;
            float z = transform.position.z;
            if (z < 2.2f) gm.SetZone("Trạm Liên Lạc Mộc Hóa");
            else if (z < 13.5f) gm.SetZone(transform.position.x > 3.2f ? "Hàng Nước Bà Sáu" : "Bến Tàu Cũ");
            else if (z < 23f) gm.SetZone("Bến Phụ · Cống Điều Tiết");
            else if (z < 44f)
            {
                gm.SetZone("Rạch Tràm");
                gm.SetFlag("EnteredRachTram");
            }
            else if (z < 62f)
            {
                gm.SetZone("Vùng Ngập Sâu");
                gm.SetFlag("EnteredDeepFlooded");
            }
            else
            {
                gm.SetZone("Bến Cuối");
                gm.SetFlag("EnteredFinalZone");
            }
        }
    }
}
