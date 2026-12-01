using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BenVang.Core;
using BenVang.Interaction;

namespace BenVang.Player
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private float interactDistance = 3.25f;

        public IInteractable CurrentTarget { get; private set; }
        public string CurrentPrompt { get; private set; } = "";
        public float HoldProgress { get; private set; }
        public bool IsHolding { get; private set; }

        private PlayerController player;
        private float holdElapsed;
        private IInteractable holdTarget;

        private readonly List<InteractableProp> registeredProps = new List<InteractableProp>();

        public void RegisterProp(InteractableProp prop)
        {
            if (prop != null && !registeredProps.Contains(prop))
            {
                registeredProps.Add(prop);
            }
        }

        private void Awake()
        {
            player = GetComponent<PlayerController>();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.CurrentState != GameState.Playing || player == null || player.PlayerCamera == null)
            {
                ClearTarget();
                return;
            }

            if (player.IsInBoat)
            {
                // While in boat, check nearby docks for disembark or allow boat's own prompt
                HandleBoatInteraction();
                return;
            }

            FindBestTarget();

            var kb = Keyboard.current;
            if (kb == null || CurrentTarget == null)
            {
                ResetHold();
                return;
            }

            if (!CurrentTarget.RequiresHold)
            {
                HoldProgress = 0f;
                IsHolding = false;
                if (kb.eKey.wasPressedThisFrame)
                {
                    CurrentTarget.Interact(gameObject);
                }
            }
            else
            {
                if (kb.eKey.isPressed)
                {
                    if (holdTarget != CurrentTarget)
                    {
                        holdTarget = CurrentTarget;
                        holdElapsed = 0f;
                    }
                    IsHolding = true;
                    holdElapsed += Time.deltaTime;
                    float dur = Mathf.Max(0.15f, CurrentTarget.HoldDuration);
                    HoldProgress = Mathf.Clamp01(holdElapsed / dur);
                    if (holdElapsed >= dur)
                    {
                        var targetToInvoke = CurrentTarget;
                        ResetHold();
                        targetToInvoke.Interact(gameObject);
                    }
                }
                else
                {
                    ResetHold();
                }
            }
        }

        private void HandleBoatInteraction()
        {
            ResetHold();
            var boat = player.ActiveBoat;
            if (boat == null)
            {
                ClearTarget();
                return;
            }

            if (boat.TryGetNearbyDockPrompt(out string dockPrompt))
            {
                CurrentPrompt = dockPrompt;
                var kb = Keyboard.current;
                if (kb != null && kb.eKey.wasPressedThisFrame)
                {
                    boat.TryDisembark();
                }
            }
            else
            {
                CurrentPrompt = "";
            }
        }

        private void FindBestTarget()
        {
            Camera cam = player.PlayerCamera;
            IInteractable best = null;

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
            {
                var direct = hit.collider.GetComponentInParent<IInteractable>();
                if (direct != null && direct.CanInteract(gameObject))
                {
                    best = direct;
                }
            }

            // Soft cone fallback for small props without large box colliders
            if (best == null)
            {
                float bestScore = float.MaxValue;
                foreach (var prop in registeredProps)
                {
                    if (prop == null || !prop.CanInteract(gameObject)) continue;
                    Vector3 toProp = prop.transform.position - cam.transform.position;
                    float dist = toProp.magnitude;
                    if (dist > interactDistance) continue;
                    float angle = Vector3.Angle(cam.transform.forward, toProp);
                    if (angle > 34f) continue;

                    float score = dist + angle * 0.04f;
                    if (score < bestScore)
                    {
                        bestScore = score;
                        best = prop;
                    }
                }
            }

            CurrentTarget = best;
            CurrentPrompt = best != null ? best.GetPrompt() : "";
        }

        private void ResetHold()
        {
            holdElapsed = 0f;
            holdTarget = null;
            HoldProgress = 0f;
            IsHolding = false;
        }

        private void ClearTarget()
        {
            CurrentTarget = null;
            CurrentPrompt = "";
            ResetHold();
        }
    }
}
