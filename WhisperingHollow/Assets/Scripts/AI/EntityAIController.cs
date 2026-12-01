using System.Collections.Generic;
using UnityEngine;
using BenVang.Core;

namespace BenVang.AI
{
    public sealed class EntityAIController : MonoBehaviour
    {
        public EntityAIState CurrentState { get; private set; } = EntityAIState.Dormant;
        public float WarningIntensity { get; private set; }

        private readonly List<Vector3> patrolWaypoints = new List<Vector3>();
        private int waypointIndex;
        private float stateTimer;
        private Vector3 lastKnownPlayerPos;
        private Light entityAuraLight;
        private float droneCooldown;

        private readonly Vector3 dormantPos = new Vector3(0f, -0.15f, 39f);

        public void Initialize(Light auraLight)
        {
            entityAuraLight = auraLight;
            patrolWaypoints.Clear();
            patrolWaypoints.Add(new Vector3(-1.4f, -0.1f, 27f));
            patrolWaypoints.Add(new Vector3(1.5f, -0.1f, 34f));
            patrolWaypoints.Add(new Vector3(-1.2f, -0.1f, 42f));
            patrolWaypoints.Add(new Vector3(1.6f, -0.1f, 52f));
            patrolWaypoints.Add(new Vector3(-1.5f, -0.1f, 46f));
            ForceReset();
        }

        public void ActivatePatrol()
        {
            if (CurrentState == EntityAIState.Dormant)
            {
                gameObject.SetActive(true);
                transform.position = patrolWaypoints.Count > 0 ? patrolWaypoints[0] : dormantPos;
                TransitionTo(EntityAIState.Searching);
            }
        }

        public void ForceReset()
        {
            WarningIntensity = 0f;
            waypointIndex = 0;
            transform.position = dormantPos;
            TransitionTo(EntityAIState.Dormant);
            SetVisible(false);
        }

        private void SetVisible(bool visible)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = visible;
            }
            if (entityAuraLight != null)
            {
                entityAuraLight.enabled = visible;
            }
        }

        private void TransitionTo(EntityAIState next)
        {
            if (CurrentState == next) return;
            CurrentState = next;
            stateTimer = 0f;
            GameEvents.RaiseEntityStateChanged(next);
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.CurrentState != GameState.Playing || gm.Player == null) return;

            var player = gm.Player;
            float waterY = gm.Water != null ? gm.Water.GetWaterHeight() : -0.24f;
            Vector3 p = transform.position;
            p.y = waterY + 0.05f + Mathf.Sin(Time.time * 1.3f) * 0.03f;
            transform.position = p;

            // Keep entity inactive in Chapters 1-2 or safe zones (Station, Ba Sau stall, Final Pier altar)
            bool inPatrolCorridor = player.transform.position.z >= 21f && player.transform.position.z <= 59.5f;
            if (gm.CurrentChapter < ChapterId.Chapter3_ConRachCu)
            {
                WarningIntensity = 0f;
                player.SetEntityFlicker(0f);
                return;
            }

            // Activate automatically once player reaches Rạch Tràm
            if (CurrentState == EntityAIState.Dormant && inPatrolCorridor)
            {
                ActivatePatrol();
                GameEvents.RaiseNotification("RẠCH TRÀM", "Một bóng áo bà ba lặng lẽ đứng trên mặt nước phía trước...", 4.5f);
            }

            if (CurrentState == EntityAIState.Dormant)
            {
                WarningIntensity = 0f;
                player.SetEntityFlicker(0f);
                return;
            }

            SetVisible(true);
            float dist = Vector3.Distance(transform.position, player.transform.position);
            bool playerSafe = !inPatrolCorridor || (player.IsHiddenInCover && !player.IsLanternOn);

            float detectRadius = playerSafe ? 0f
                : (player.IsLanternOn ? 14.5f : (player.IsCrouching ? 4.8f : 8.5f));
            if (player.IsSprinting) detectRadius += 3.5f;

            // Warning intensity scales smoothly for lantern flicker & audio cues
            float warn = Mathf.Clamp01(1f - (dist - 4f) / 15f);
            if (!inPatrolCorridor) warn *= 0.2f;
            WarningIntensity = warn;
            player.SetEntityFlicker(warn);

            if (warn > 0.35f && droneCooldown <= 0f && gm.Audio != null)
            {
                droneCooldown = 3.6f;
                gm.Audio.PlayEntityWarningCue(warn);
            }
            if (droneCooldown > 0f) droneCooldown -= Time.deltaTime;

            switch (CurrentState)
            {
                case EntityAIState.Searching:
                    PatrolTick(1.45f);
                    if (!playerSafe && dist < detectRadius)
                    {
                        lastKnownPlayerPos = player.transform.position;
                        TransitionTo(EntityAIState.Warning);
                        GameEvents.RaiseNotification("DẤU HIỆU", "Đèn dầu chao mạnh. Đừng rọi sáng — tắt đèn (F) và cúi thấp (C)!", 3.8f);
                    }
                    break;

                case EntityAIState.Warning:
                    stateTimer += Time.deltaTime;
                    LookAtFlat(player.transform.position);
                    if (playerSafe || dist > detectRadius + 3f)
                    {
                        TransitionTo(EntityAIState.LostTarget);
                    }
                    else if (stateTimer >= 2.1f)
                    {
                        TransitionTo(EntityAIState.Pursuing);
                    }
                    break;

                case EntityAIState.Pursuing:
                    if (!playerSafe) lastKnownPlayerPos = player.transform.position;
                    MoveToward(lastKnownPlayerPos, 2.30f);

                    if (playerSafe)
                    {
                        stateTimer += Time.deltaTime;
                        if (stateTimer >= 1.8f)
                        {
                            TransitionTo(EntityAIState.LostTarget);
                        }
                    }
                    else
                    {
                        stateTimer = 0f;
                        if (dist < 1.55f)
                        {
                            TransitionTo(EntityAIState.Reset);
                            gm.OnPlayerCaughtByEntity();
                        }
                        else if (dist > 19f)
                        {
                            TransitionTo(EntityAIState.LostTarget);
                        }
                    }
                    break;

                case EntityAIState.LostTarget:
                    stateTimer += Time.deltaTime;
                    if (!playerSafe && dist < detectRadius * 0.85f)
                    {
                        lastKnownPlayerPos = player.transform.position;
                        TransitionTo(EntityAIState.Pursuing);
                    }
                    else if (stateTimer >= 3.2f)
                    {
                        TransitionTo(EntityAIState.Searching);
                    }
                    break;

                case EntityAIState.Reset:
                    stateTimer += Time.deltaTime;
                    if (stateTimer >= 1.5f)
                    {
                        transform.position = patrolWaypoints.Count > 0 ? patrolWaypoints[0] : dormantPos;
                        TransitionTo(EntityAIState.Searching);
                    }
                    break;
            }
        }

        private void PatrolTick(float speed)
        {
            if (patrolWaypoints.Count == 0) return;
            Vector3 target = patrolWaypoints[waypointIndex];
            target.y = transform.position.y;
            MoveToward(target, speed);
            if (Vector3.Distance(transform.position, target) < 0.75f)
            {
                waypointIndex = (waypointIndex + 1) % patrolWaypoints.Count;
            }
        }

        private void MoveToward(Vector3 target, float speed)
        {
            Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);
            transform.position = Vector3.MoveTowards(transform.position, flatTarget, speed * Time.deltaTime);
            LookAtFlat(flatTarget);
        }

        private void LookAtFlat(Vector3 target)
        {
            Vector3 dir = target - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 4f);
            }
        }
    }
}
