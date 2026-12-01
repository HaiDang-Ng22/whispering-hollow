using UnityEngine;
using BenVang.Save;

namespace BenVang.Audio
{
    public sealed class ProceduralAudioManager : MonoBehaviour
    {
        private AudioSource ambienceSource;
        private AudioSource sfxSource;
        private AudioSource radioLoopSource;
        private AudioSource voiceCueSource;

        private AudioClip nightAmbienceClip;
        private AudioClip doorClip;
        private AudioClip switchClip;
        private AudioClip paperClip;
        private AudioClip woodStepClip;
        private AudioClip waterStepClip;
        private AudioClip paddleClip;
        private AudioClip radioStaticClip;
        private AudioClip radioToneClip;
        private AudioClip radioDistressClip;
        private AudioClip entityWarningClip;
        private AudioClip entityCatchClip;

        private float masterVol = 0.85f;
        private float ambienceVol = 0.75f;
        private float sfxVol = 0.85f;
        private float voiceVol = 0.90f;

        public void Initialize()
        {
            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.loop = true;
            ambienceSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.spatialBlend = 0f;

            radioLoopSource = gameObject.AddComponent<AudioSource>();
            radioLoopSource.loop = true;
            radioLoopSource.spatialBlend = 0f;

            voiceCueSource = gameObject.AddComponent<AudioSource>();
            voiceCueSource.spatialBlend = 0f;

            BuildAllClips();

            ambienceSource.clip = nightAmbienceClip;
            ambienceSource.Play();

            radioLoopSource.clip = radioStaticClip;
            radioLoopSource.volume = 0f;
            radioLoopSource.Play();

            RefreshVolumes();
        }

        public void ApplyVolumeSettings(GameSettingsData settings)
        {
            if (settings == null) return;
            masterVol = Mathf.Clamp01(settings.masterVolume);
            ambienceVol = Mathf.Clamp01(settings.ambienceVolume);
            sfxVol = Mathf.Clamp01(settings.sfxVolume);
            voiceVol = Mathf.Clamp01(settings.voiceVolume);
            RefreshVolumes();
        }

        private void RefreshVolumes()
        {
            if (ambienceSource != null) ambienceSource.volume = masterVol * ambienceVol * 0.28f;
            if (sfxSource != null) sfxSource.volume = masterVol * sfxVol * 0.65f;
            if (voiceCueSource != null) voiceCueSource.volume = masterVol * voiceVol * 0.55f;
        }

        public void PlayDoorCue() => PlaySfx(doorClip, 0.75f);
        public void PlaySwitchCue() => PlaySfx(switchClip, 0.65f);
        public void PlayPaperCue() => PlaySfx(paperClip, 0.7f);
        public void PlayFootstepCue(bool inWater) => PlaySfx(inWater ? waterStepClip : woodStepClip, inWater ? 0.55f : 0.35f);
        public void PlayPaddleCue() => PlaySfx(paddleClip, 0.6f);
        public void PlayEntityCatchCue() => PlaySfx(entityCatchClip, 0.85f);

        public void PlayEntityWarningCue(float strength)
        {
            PlaySfx(entityWarningClip, Mathf.Clamp(strength, 0.2f, 0.75f));
        }

        public void PlayRadioTransmissionCue(bool distress)
        {
            if (voiceCueSource != null)
            {
                voiceCueSource.PlayOneShot(distress ? radioDistressClip : radioToneClip, 0.75f);
            }
        }

        public void UpdateRadioLoop(bool powered, float signalStrength, bool distress)
        {
            if (radioLoopSource == null) return;
            if (!powered)
            {
                radioLoopSource.volume = 0f;
                return;
            }
            float noiseAmount = Mathf.Lerp(0.28f, 0.05f, signalStrength);
            radioLoopSource.volume = masterVol * voiceVol * noiseAmount;
            radioLoopSource.pitch = distress ? 0.92f : 1.0f;
        }

        public void StopRadioLoop()
        {
            if (radioLoopSource != null) radioLoopSource.volume = 0f;
        }

        private void PlaySfx(AudioClip clip, float scale)
        {
            if (sfxSource != null && clip != null)
            {
                sfxSource.PlayOneShot(clip, scale);
            }
        }

        private void BuildAllClips()
        {
            nightAmbienceClip = CreateNightAmbience();
            doorClip = CreateTone("DoorCreak", 0.42f, 165f, 0.68f, 0.14f);
            switchClip = CreateTone("BrassSwitch", 0.07f, 920f, 0.15f, 0.16f);
            paperClip = CreateNoiseBurst("PaperRustle", 0.22f, 0.12f);
            woodStepClip = CreateTone("WoodStep", 0.09f, 130f, 0.45f, 0.14f);
            waterStepClip = CreateNoiseBurst("WaterStep", 0.24f, 0.16f);
            paddleClip = CreatePaddleSplash();
            radioStaticClip = CreateRadioStatic();
            radioToneClip = CreateMorseTone(620f, 0.55f);
            radioDistressClip = CreateMorseTone(440f, 0.85f);
            entityWarningClip = CreateLowDrone(58f, 1.4f);
            entityCatchClip = CreateLowDrone(42f, 1.1f);
        }

        private AudioClip CreateNightAmbience()
        {
            const int rate = 22050;
            int n = rate * 10;
            var data = new float[n];
            float p1 = 0f, p2 = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                p1 += 2f * Mathf.PI * 740f / rate;
                p2 += 2f * Mathf.PI * 925f / rate;
                float cricket = (Mathf.Sin(p1 + Mathf.Sin(t * 2.3f) * 2f) + Mathf.Sin(p2 + Mathf.Sin(t * 1.6f) * 2f)) * 0.5f;
                float waterLap = Mathf.Sin(2f * Mathf.PI * (68f + 9f * Mathf.Sin(t * 0.75f)) * t) * 0.24f;
                float frog = Mathf.Max(0f, Mathf.Sin(t * 1.1f)) * Mathf.Sin(2f * Mathf.PI * 210f * t) * 0.08f;
                float env = Mathf.Min(1f, Mathf.Min(i / (rate * 0.15f), (n - i) / (rate * 0.15f)));
                data[i] = (cricket * 0.18f + waterLap * 0.22f + frog + Random.Range(-1f, 1f) * 0.03f) * env;
            }
            var clip = AudioClip.Create("NightAmbience", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateTone(string name, float seconds, float freq, float noiseMix, float gain)
        {
            const int rate = 22050;
            int n = Mathf.CeilToInt(rate * seconds);
            var data = new float[n];
            float phase = 0f;
            for (int i = 0; i < n; i++)
            {
                phase += 2f * Mathf.PI * freq / rate;
                float env = Mathf.Min(1f, i / (rate * 0.015f)) * Mathf.Min(1f, (n - i) / (rate * 0.04f));
                float tone = Mathf.Sin(phase) + 0.35f * Mathf.Sin(phase * 1.52f);
                data[i] = env * (tone * (1f - noiseMix) + Random.Range(-1f, 1f) * noiseMix) * gain;
            }
            var clip = AudioClip.Create(name, n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateNoiseBurst(string name, float seconds, float gain)
        {
            const int rate = 22050;
            int n = Mathf.CeilToInt(rate * seconds);
            var data = new float[n];
            float prev = 0f;
            for (int i = 0; i < n; i++)
            {
                float env = Mathf.Sin(Mathf.PI * i / n);
                float raw = Random.Range(-1f, 1f);
                prev = prev * 0.65f + raw * 0.35f;
                data[i] = prev * env * gain;
            }
            var clip = AudioClip.Create(name, n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreatePaddleSplash()
        {
            const int rate = 22050;
            int n = Mathf.CeilToInt(rate * 0.45f);
            var data = new float[n];
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float progress = i / (float)n;
                float env = Mathf.Sin(Mathf.PI * progress) * (1f - progress * 0.3f);
                lp = lp * 0.82f + Random.Range(-1f, 1f) * 0.18f;
                float dip = Mathf.Sin(2f * Mathf.PI * 110f * (i / (float)rate)) * 0.05f;
                data[i] = (lp * 0.25f + dip) * env;
            }
            var clip = AudioClip.Create("PaddleSplash", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateRadioStatic()
        {
            const int rate = 22050;
            int n = rate * 3;
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float crackle = Random.value > 0.985f ? Random.Range(-0.45f, 0.45f) : 0f;
                data[i] = Random.Range(-0.14f, 0.14f) + crackle;
            }
            var clip = AudioClip.Create("RadioStatic", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateMorseTone(float freq, float seconds)
        {
            const int rate = 22050;
            int n = Mathf.CeilToInt(rate * seconds);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                float pulse = (Mathf.Sin(t * 14f) > -0.2f) ? 1f : 0.15f;
                float env = Mathf.Min(1f, i / (rate * 0.03f)) * Mathf.Min(1f, (n - i) / (rate * 0.08f));
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * pulse * env * 0.16f;
            }
            var clip = AudioClip.Create("RadioTone", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateLowDrone(float freq, float seconds)
        {
            const int rate = 22050;
            int n = Mathf.CeilToInt(rate * seconds);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                float env = Mathf.Sin(Mathf.PI * i / n);
                float sub = Mathf.Sin(2f * Mathf.PI * freq * t) + 0.4f * Mathf.Sin(2f * Mathf.PI * (freq * 1.48f) * t);
                data[i] = sub * env * 0.20f;
            }
            var clip = AudioClip.Create("EntityDrone", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
