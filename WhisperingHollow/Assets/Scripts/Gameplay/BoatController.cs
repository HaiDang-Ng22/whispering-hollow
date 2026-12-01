using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BenVang.Core;
using BenVang.Player;

namespace BenVang.Gameplay
{
    public struct BoatDockPoint
    {
        public string dockName;
        public Vector3 boatAnchor;
        public Vector3 disembarkPos;
        public float disembarkYaw;
        public float radius;
        public WaterLevelState? requiredMinWater;
    }

    public sealed class BoatController : MonoBehaviour
    {
        public string CurrentDockName { get; private set; } = "Bến tàu cũ";
        public float CurrentSpeed { get; private set; }

        private PlayerController pilot;
        private Light bowLantern;
        private float currentYaw;
        private float paddleAudioCooldown;
        private readonly List<BoatDockPoint> dockPoints = new List<BoatDockPoint>();

        private readonly Vector3 initialPosition = new Vector3(0f, -0.24f, 13.3f);

        public void Initialize(Light lantern)
        {
            bowLantern = lantern;
            dockPoints.Clear();
            dockPoints.Add(new BoatDockPoint
            {
                dockName = "Bến tàu cũ",
                boatAnchor = new Vector3(0f, 0f, 13.3f),
                disembarkPos = new Vector3(0f, 0.2f, 11.4f),
                disembarkYaw = 180f,
                radius = 3.2f
            });
            dockPoints.Add(new BoatDockPoint
            {
                dockName = "Bến phụ Rạch Tràm",
                boatAnchor = new Vector3(0f, 0f, 20.5f),
                disembarkPos = new Vector3(-3.8f, 0.25f, 20.5f),
                disembarkYaw = 270f,
                radius = 3.2f
            });
            dockPoints.Add(new BoatDockPoint
            {
                dockName = "Nhà bỏ hoang Rạch Tràm",
                boatAnchor = new Vector3(0f, 0f, 34.5f),
                disembarkPos = new Vector3(4.1f, 0.25f, 34.5f),
                disembarkYaw = 90f,
                radius = 3.5f
            });
            dockPoints.Add(new BoatDockPoint
            {
                dockName = "Rìa rừng tràm ngập",
                boatAnchor = new Vector3(0f, 0f, 51.5f),
                disembarkPos = new Vector3(-4.0f, 0.25f, 51.5f),
                disembarkYaw = 270f,
                radius = 3.6f
            });
            dockPoints.Add(new BoatDockPoint
            {
                dockName = "Bến cuối",
                boatAnchor = new Vector3(0f, 0f, 61.8f),
                disembarkPos = new Vector3(0f, 0.2f, 64.2f),
                disembarkYaw = 0f,
                radius = 3.6f
            });
        }

        public void ResetBoatPosition()
        {
            currentYaw = 0f;
            float waterY = GameManager.Instance != null && GameManager.Instance.Water != null
                ? GameManager.Instance.Water.GetWaterHeight()
                : -0.24f;
            transform.position = new Vector3(initialPosition.x, waterY + 0.05f, initialPosition.z);
            transform.rotation = Quaternion.identity;
            CurrentSpeed = 0f;
        }

        public void SetBoatTransform(Vector3 pos, float yaw)
        {
            transform.position = pos;
            currentYaw = yaw;
            transform.rotation = Quaternion.Euler(0f, currentYaw, 0f);
            CurrentSpeed = 0f;
        }

        public void SnapToNearestSafeDock(Vector3 refPos)
        {
            BoatDockPoint best = dockPoints[0];
            float bestDist = float.MaxValue;
            foreach (var d in dockPoints)
            {
                float dist = Vector3.Distance(refPos, d.disembarkPos);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = d;
                }
            }
            float waterY = GameManager.Instance != null && GameManager.Instance.Water != null
                ? GameManager.Instance.Water.GetWaterHeight()
                : -0.24f;
            transform.position = new Vector3(best.boatAnchor.x, waterY + 0.05f, best.boatAnchor.z);
            currentYaw = 0f;
            transform.rotation = Quaternion.identity;
            CurrentSpeed = 0f;
        }

        public void SetPilot(PlayerController player)
        {
            pilot = player;
        }

        public void ClearPilot()
        {
            pilot = null;
            CurrentSpeed = 0f;
        }

        public Vector3 GetSeatWorldPosition()
        {
            return transform.position + transform.TransformDirection(new Vector3(0f, 0.45f, -0.35f));
        }

        public bool TryGetNearbyDockPrompt(out string prompt)
        {
            foreach (var d in dockPoints)
            {
                float dist = Vector2.Distance(
                    new Vector2(transform.position.x, transform.position.z),
                    new Vector2(d.boatAnchor.x, d.boatAnchor.z));
                if (dist <= d.radius)
                {
                    CurrentDockName = d.dockName;
                    prompt = "[E] Cập bến · " + d.dockName;
                    return true;
                }
            }
            prompt = "";
            return false;
        }

        public bool TryDisembark()
        {
            if (pilot == null) return false;
            foreach (var d in dockPoints)
            {
                float dist = Vector2.Distance(
                    new Vector2(transform.position.x, transform.position.z),
                    new Vector2(d.boatAnchor.x, d.boatAnchor.z));
                if (dist <= d.radius)
                {
                    CurrentSpeed = 0f;
                    pilot.ExitBoatTo(d.disembarkPos, d.disembarkYaw);
                    return true;
                }
            }
            return false;
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            float waterY = gm.Water != null ? gm.Water.GetWaterHeight() : -0.24f;
            float bob = Mathf.Sin(Time.time * 1.45f) * 0.028f;
            float roll = Mathf.Sin(Time.time * 1.1f) * 1.6f;

            if (pilot != null && gm.CurrentState == GameState.Playing)
            {
                var kb = Keyboard.current;
                if (kb != null)
                {
                    float throttle = 0f;
                    if (kb.wKey.isPressed) throttle += 1f;
                    if (kb.sKey.isPressed) throttle -= 0.65f;

                    float steer = 0f;
                    if (kb.aKey.isPressed) steer -= 1f;
                    if (kb.dKey.isPressed) steer += 1f;

                    float targetSpeed = throttle * 3.1f;
                    CurrentSpeed = Mathf.Lerp(CurrentSpeed, targetSpeed, Time.deltaTime * 2.2f);
                    currentYaw += steer * 52f * Time.deltaTime * (0.45f + 0.55f * Mathf.Clamp01(Mathf.Abs(CurrentSpeed)));

                    Vector3 nextPos = transform.position + transform.forward * (CurrentSpeed * Time.deltaTime);

                    // Keep skiff cleanly in the navigable canal corridor (between z=12.8 and z=62.5)
                    float maxHalfWidth = nextPos.z > 44f ? 4.4f : 3.25f;
                    nextPos.x = Mathf.Clamp(nextPos.x, -maxHalfWidth, maxHalfWidth);

                    // During Low water, the shallow sandbar into Vùng Ngập Sâu (z > 44) blocks passage until water rises!
                    float maxZ = (gm.Water != null && gm.Water.CurrentLevel == WaterLevelState.Low) ? 43.2f : 62.2f;
                    if (nextPos.z > 43.0f && gm.Water != null && gm.Water.CurrentLevel == WaterLevelState.Low)
                    {
                        GameEvents.RaiseNotification("CẠN NƯỚC", "Nước đang ròng, xuồng mắc cạn trước rừng tràm. Cần dâng mực nước ở van bến phụ!", 3.5f);
                    }
                    nextPos.z = Mathf.Clamp(nextPos.z, 12.9f, maxZ);
                    nextPos.y = waterY + 0.05f + bob;
                    transform.position = nextPos;

                    // Paddle splash SFX (silenced ominously when entity is in Warning/Pursuing!)
                    if (Mathf.Abs(CurrentSpeed) > 0.65f)
                    {
                        paddleAudioCooldown -= Time.deltaTime;
                        if (paddleAudioCooldown <= 0f)
                        {
                            paddleAudioCooldown = 1.05f;
                            bool entitySilenced = gm.Entity != null &&
                                (gm.Entity.CurrentState == EntityAIState.Warning || gm.Entity.CurrentState == EntityAIState.Pursuing);
                            if (!entitySilenced && gm.Audio != null)
                            {
                                gm.Audio.PlayPaddleCue();
                            }
                        }
                    }
                }
            }
            else
            {
                var p = transform.position;
                p.y = Mathf.Lerp(p.y, waterY + 0.05f + bob, Time.deltaTime * 4f);
                transform.position = p;
                CurrentSpeed = Mathf.Lerp(CurrentSpeed, 0f, Time.deltaTime * 3f);
            }

            if (bowLantern != null && pilot != null)
            {
                bowLantern.enabled = pilot.IsLanternOn;
            }

            transform.rotation = Quaternion.Euler(Mathf.Cos(Time.time * 0.9f) * 1.1f, currentYaw, roll);
        }
    }
}
