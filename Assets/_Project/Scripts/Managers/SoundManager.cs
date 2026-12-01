using System.Collections.Generic;
using UnityEngine;

namespace UrbanClash.Managers
{
    public partial class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Music Tracks")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip battleMusic;

        [Header("SFX Clips")]
        [SerializeField] private AudioClip rollClip;
        [SerializeField] private AudioClip landingClip;
        [SerializeField] private AudioClip selectClip;
        [SerializeField] private AudioClip passiveClip;
        [SerializeField] private AudioClip rerollClip;
        [SerializeField] private AudioClip hitClip;
        [SerializeField] private AudioClip heavyHitClip;
        [SerializeField] private AudioClip blockClip;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip confirmClip;

        private float masterVolume = 1f;
        private float musicVolume = 0.8f;
        private float sfxVolume = 1f;

        public float MasterVolume => masterVolume;
        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;

        private readonly Dictionary<string, AudioClip> proceduralFallbacks = new Dictionary<string, AudioClip>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            EnsureAudioSources();
            LoadCharacterAttackAudio();
            LoadVolumeSettings();
            GenerateProceduralFallbacks();
            ApplyVolumes();
        }

        private void EnsureAudioSources()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }
        }

        public void LoadVolumeSettings()
        {
            masterVolume = PlayerPrefs.GetFloat("BooBooHo_MasterVolume", 1.0f);
            musicVolume = PlayerPrefs.GetFloat("BooBooHo_MusicVolume", 0.8f);
            sfxVolume = PlayerPrefs.GetFloat("BooBooHo_SfxVolume", 1.0f);
        }

        public void SetMasterVolume(float value)
        {
            masterVolume = Mathf.Clamp01(value);
            ApplyVolumes();
            PlayerPrefs.SetFloat("BooBooHo_MasterVolume", masterVolume);
            PlayerPrefs.Save();
        }

        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            ApplyVolumes();
            PlayerPrefs.SetFloat("BooBooHo_MusicVolume", musicVolume);
            PlayerPrefs.Save();
        }

        public void SetSfxVolume(float value)
        {
            sfxVolume = Mathf.Clamp01(value);
            ApplyVolumes();
            PlayerPrefs.SetFloat("BooBooHo_SfxVolume", sfxVolume);
            PlayerPrefs.Save();
        }

        private void ApplyVolumes()
        {
            if (musicSource != null)
            {
                musicSource.volume = masterVolume * musicVolume;
            }
            if (sfxSource != null)
            {
                sfxSource.volume = masterVolume * sfxVolume;
            }
        }

        public void PlayMenuMusic()
        {
            PlayMusicTrack(menuMusic);
        }

        public void PlayBattleMusic()
        {
            PlayMusicTrack(battleMusic);
        }

        private void PlayMusicTrack(AudioClip clip)
        {
            if (clip == null || musicSource == null) return;
            if (musicSource.clip == clip && musicSource.isPlaying) return;

            musicSource.clip = clip;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }

        public void PlayRoll() => PlayClipOrFallback(rollClip, "Roll");
        public void PlayLanding() => PlayClipOrFallback(landingClip, "Select");
        public void PlaySelect() => PlayClipOrFallback(selectClip, "Select");
        public void PlayDeselect() => PlayClipOrFallback(selectClip, "Deselect");
        public void PlayBonus() => PlayClipOrFallback(passiveClip, "Select");
        public void PlayReroll() => PlayClipOrFallback(rerollClip, "Roll");
        public void PlayHit(bool heavy = false)
        {
            if (heavy && heavyHitClip != null)
            {
                PlayClipOrFallback(heavyHitClip, "Hit");
            }
            else
            {
                PlayClipOrFallback(hitClip, "Hit");
            }
        }
        public void PlayBlock() => PlayClipOrFallback(blockClip, "Block");
        public void PlayVictory() => PlayClipOrFallback(victoryClip, "Victory");
        public void PlayConfirm() => PlayClipOrFallback(confirmClip, "ButtonClick");
        public void PlayButtonClick() => PlayClipOrFallback(confirmClip, "ButtonClick");
        public void PlayReject() => PlayClipOrFallback(null, "Reject");

        private void PlayClipOrFallback(AudioClip clip, string fallbackKey)
        {
            if (sfxSource == null) return;

            if (clip != null)
            {
                sfxSource.PlayOneShot(clip, masterVolume * sfxVolume);
            }
            else if (proceduralFallbacks.TryGetValue(fallbackKey, out var fallback) && fallback != null)
            {
                sfxSource.PlayOneShot(fallback, masterVolume * sfxVolume);
            }
        }

        private void GenerateProceduralFallbacks()
        {
            proceduralFallbacks["Roll"] = CreateRollSound();
            proceduralFallbacks["Select"] = CreateToneSound(750f, 0.08f, 0.4f);
            proceduralFallbacks["Deselect"] = CreateToneSound(380f, 0.08f, 0.35f);
            proceduralFallbacks["Reject"] = CreateBuzzSound(160f, 0.15f);
            proceduralFallbacks["Hit"] = CreateImpactSound();
            proceduralFallbacks["Block"] = CreateToneSound(1200f, 0.12f, 0.5f);
            proceduralFallbacks["ButtonClick"] = CreateToneSound(600f, 0.05f, 0.3f);
            proceduralFallbacks["Victory"] = CreateFanfareSound();
        }

        private AudioClip CreateToneSound(float frequency, float duration, float volume)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = 1f - (float)i / sampleCount;
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * volume;
            }

            AudioClip clip = AudioClip.Create($"Tone_{frequency}", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip CreateRollSound()
        {
            int sampleRate = 44100;
            float duration = 0.35f;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            System.Random rand = new System.Random();
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Sin(Mathf.PI * (t / duration));
                float noise = (float)(rand.NextDouble() * 2.0 - 1.0);
                float click = (i % 800 < 80) ? 0.7f : 0.0f;
                samples[i] = (noise * 0.25f + click * 0.4f) * envelope * 0.5f;
            }

            AudioClip clip = AudioClip.Create("Roll", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip CreateBuzzSound(float frequency, float duration)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float wave = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * frequency * t));
                float envelope = 1f - (float)i / sampleCount;
                samples[i] = wave * envelope * 0.35f;
            }

            AudioClip clip = AudioClip.Create("Buzz", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip CreateImpactSound()
        {
            int sampleRate = 44100;
            float duration = 0.4f;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            System.Random rand = new System.Random();
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float decay = Mathf.Exp(-9f * t);
                float lowFreq = Mathf.Sin(2f * Mathf.PI * 85f * t);
                float noise = (float)(rand.NextDouble() * 2.0 - 1.0) * 0.4f;
                samples[i] = (lowFreq * 0.8f + noise) * decay * 0.7f;
            }

            AudioClip clip = AudioClip.Create("Impact", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private AudioClip CreateFanfareSound()
        {
            int sampleRate = 44100;
            float duration = 0.8f;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
            float noteDuration = duration / notes.Length;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                int noteIndex = Mathf.Clamp(Mathf.FloorToInt(t / noteDuration), 0, notes.Length - 1);
                float noteT = t - (noteIndex * noteDuration);
                float envelope = 1f - (noteT / noteDuration);

                samples[i] = Mathf.Sin(2f * Mathf.PI * notes[noteIndex] * t) * envelope * 0.45f;
            }

            AudioClip clip = AudioClip.Create("Fanfare", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
