using UnityEngine;

namespace MorvaridEssential
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }

        private AudioSource _musicSource;
        private AudioSource _sfxSource;

        private MorvaridSoundSetting _settings;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _settings = MorvaridEssential.MorvaridSoundSetting.Instance;

            CreateAudioSources();
        }

        private void CreateAudioSources()
        {
            // Music Source
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.outputAudioMixerGroup =
                _settings.musicBackgroundMixerGroup;

            // SFX Source
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.outputAudioMixerGroup =
                _settings.soundEffectMixerGroup;
        }

        // ======================
        // Public API
        // ======================

        public void PlaySFX(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;

            _sfxSource.PlayOneShot(clip, volume);
        }

        public void PlayMusic(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;

            if (_musicSource.clip == clip && _musicSource.isPlaying)
                return;

            _musicSource.clip = clip;
            _musicSource.volume = volume;
            _musicSource.Play();
        }

        public void StopMusic()
        {
            _musicSource.Stop();
        }
    }
}