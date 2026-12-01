using UnityEngine;
using UrbanClash.Models;

namespace UrbanClash.Managers
{
    public partial class SoundManager
    {
        private const string CharacterAudioPath = "BooBooHo/AttackAudio/";
        private readonly AudioClip[] characterAttackStarts = new AudioClip[3];
        private readonly AudioClip[] characterAttackImpacts = new AudioClip[3];

        private void LoadCharacterAttackAudio()
        {
            LoadAttackPair(CharacterType.Karboo, "Karboo");
            LoadAttackPair(CharacterType.Thorboo, "Thorboo");
            LoadAttackPair(CharacterType.Anuboo, "Anuboo");
        }

        private void LoadAttackPair(CharacterType character, string assetPrefix)
        {
            int index = (int)character;
            characterAttackStarts[index] = Resources.Load<AudioClip>(CharacterAudioPath + assetPrefix + "Start");
            characterAttackImpacts[index] = Resources.Load<AudioClip>(CharacterAudioPath + assetPrefix + "Impact");
        }

        public void PlayCharacterAttackStart(CharacterType character)
        {
            var clip = ResolveCharacterClip(characterAttackStarts, character);
            if (clip != null && sfxSource != null)
                sfxSource.PlayOneShot(clip, 0.72f);
        }

        public void PlayCharacterAttackImpact(CharacterType character, bool heavy)
        {
            var clip = ResolveCharacterClip(characterAttackImpacts, character);
            if (clip == null)
            {
                PlayHit(heavy);
                return;
            }

            if (sfxSource == null) return;
            sfxSource.PlayOneShot(clip, heavy ? 0.94f : 0.72f);
            if (heavy && heavyHitClip != null)
                sfxSource.PlayOneShot(heavyHitClip, 0.22f);
        }

        private static AudioClip ResolveCharacterClip(AudioClip[] clips, CharacterType character)
        {
            int index = (int)character;
            return index >= 0 && index < clips.Length ? clips[index] : null;
        }
    }
}
