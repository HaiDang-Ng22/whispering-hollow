using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using BenVang.Core;
using BenVang.Data;

namespace BenVang.Gameplay
{
    public sealed class RadioController : MonoBehaviour
    {
        public const float MinFreq = 4.80f;
        public const float MaxFreq = 7.20f;

        public float CurrentFrequency { get; private set; } = 5.40f;
        public bool IsRadioPowered { get; private set; } = true;
        public RadioSignalDefinition LockedSignal { get; private set; }
        public float SignalStrength { get; private set; }

        private readonly HashSet<string> heardSignalIds = new HashSet<string>();
        private float voicePlayCooldown;

        public IReadOnlyCollection<string> GetHeardSignalIds() => heardSignalIds;

        public void ResetAll()
        {
            heardSignalIds.Clear();
            CurrentFrequency = 5.40f;
            IsRadioPowered = true;
            LockedSignal = null;
            SignalStrength = 0f;
        }

        public void RestoreFromSave(string[] ids)
        {
            heardSignalIds.Clear();
            if (ids != null)
            {
                foreach (var id in ids)
                {
                    if (!string.IsNullOrEmpty(id)) heardSignalIds.Add(id);
                }
            }
        }

        public void OpenRadioTuner()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.SetState(GameState.RadioTuner);
            EvaluateFrequency();
        }

        public void CloseRadioTuner()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.RadioTuner)
            {
                if (GameManager.Instance.Audio != null) GameManager.Instance.Audio.StopRadioLoop();
                GameManager.Instance.SetState(GameState.Playing);
            }
        }

        public void TogglePower()
        {
            IsRadioPowered = !IsRadioPowered;
            if (GameManager.Instance != null && GameManager.Instance.Audio != null)
            {
                GameManager.Instance.Audio.PlaySwitchCue();
                if (!IsRadioPowered) GameManager.Instance.Audio.StopRadioLoop();
            }
            EvaluateFrequency();
        }

        public void SetFrequency(float mhz)
        {
            CurrentFrequency = Mathf.Clamp(mhz, MinFreq, MaxFreq);
            EvaluateFrequency();
        }

        public void TuneStep(float deltaMhz)
        {
            SetFrequency(CurrentFrequency + deltaMhz);
        }

        public void ListenToLockedSignal()
        {
            if (!IsRadioPowered || LockedSignal == null || SignalStrength < 0.72f) return;
            var gm = GameManager.Instance;
            if (gm == null) return;

            bool firstTime = heardSignalIds.Add(LockedSignal.id);
            if (!string.IsNullOrEmpty(LockedSignal.discoveredFlag))
            {
                gm.SetFlag(LockedSignal.discoveredFlag);
            }
            if (!string.IsNullOrEmpty(LockedSignal.grantClueId))
            {
                gm.Journal.AddClue(LockedSignal.grantClueId);
            }

            if (gm.Audio != null && voicePlayCooldown <= 0f)
            {
                voicePlayCooldown = 0.8f;
                gm.Audio.PlayRadioTransmissionCue(LockedSignal.isDistressSignal);
            }

            if (firstTime)
            {
                GameEvents.RaiseRadioSignalDiscovered(LockedSignal);
            }
            GameEvents.RaiseNotification(LockedSignal.speaker + " · " + LockedSignal.frequencyMHz.ToString("0.00") + " MHz", LockedSignal.transcript, 7f);
        }

        private void Update()
        {
            if (voicePlayCooldown > 0f) voicePlayCooldown -= Time.deltaTime;

            var gm = GameManager.Instance;
            if (gm == null || gm.CurrentState != GameState.RadioTuner) return;

            var kb = Keyboard.current;
            if (kb != null)
            {
                float tuneInput = 0f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) tuneInput -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) tuneInput += 1f;
                if (Mathf.Abs(tuneInput) > 0.01f)
                {
                    TuneStep(tuneInput * 0.45f * Time.deltaTime);
                }
                if (kb.spaceKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame)
                {
                    ListenToLockedSignal();
                }
            }

            if (gm.Audio != null)
            {
                gm.Audio.UpdateRadioLoop(IsRadioPowered, SignalStrength, LockedSignal != null && LockedSignal.isDistressSignal);
            }
        }

        private void EvaluateFrequency()
        {
            if (!IsRadioPowered)
            {
                LockedSignal = null;
                SignalStrength = 0f;
                return;
            }

            var gm = GameManager.Instance;
            ChapterId ch = gm != null ? gm.CurrentChapter : ChapterId.Chapter1_CaTruc;

            RadioSignalDefinition best = null;
            float bestStrength = 0f;

            foreach (var sig in BenVangCatalog.RadioSignals)
            {
                if (ch < sig.minChapter) continue;
                float diff = Mathf.Abs(CurrentFrequency - sig.frequencyMHz);
                if (diff < 0.28f)
                {
                    float s = Mathf.Clamp01(1f - diff / 0.28f);
                    if (s > bestStrength)
                    {
                        bestStrength = s;
                        best = sig;
                    }
                }
            }

            LockedSignal = bestStrength >= 0.35f ? best : null;
            SignalStrength = bestStrength;

            // Auto-record when finely tuned on a signal for the first time
            if (LockedSignal != null && SignalStrength >= 0.86f && !heardSignalIds.Contains(LockedSignal.id))
            {
                ListenToLockedSignal();
            }
        }
    }
}
