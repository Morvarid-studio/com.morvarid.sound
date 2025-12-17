using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace MorvaridEssential
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance { get; private set; }
        
        private const string MUSIC_ENABLED_KEY = "MusicEnabled";
        private const string SFX_ENABLED_KEY = "SFXEnabled";


        [Header("SFX Pool")]
        [SerializeField] private int sfxPoolSize = 10;

        private List<AudioSource> _sfxPool;
        private Dictionary<int, List<AudioSource>> _musicChannels;

        private MorvaridSoundSetting _settings;

        #region Unity Lifecycle

        private void Start()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _settings = MorvaridSoundSetting.Instance;

            _musicChannels = new Dictionary<int, List<AudioSource>>();
            CreateSFXPool();
            
            ApplyMusicMute(!IsMusicEnabled());
            ApplySFXMute(!IsSFXEnabled());
        }
        



        #endregion

        #region SFX Pool

        private void CreateSFXPool()
        {
            _sfxPool = new List<AudioSource>();

            for (int i = 0; i < sfxPoolSize; i++)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.outputAudioMixerGroup = _settings.soundEffectMixerGroup;
                _sfxPool.Add(source);
            }
        }

        private AudioSource GetFreeSFXSource()
        {
            foreach (var source in _sfxPool)
            {
                if (!source.isPlaying)
                    return source;
            }

            // اگر همه در حال استفاده بودند، یکی جدید بساز
            var extra = gameObject.AddComponent<AudioSource>();
            extra.playOnAwake = false;
            extra.loop = false;
            extra.outputAudioMixerGroup = _settings.soundEffectMixerGroup;
            _sfxPool.Add(extra);

            return extra;
        }

        public void PlaySFX(AudioClip clip, float volume = 1f)
        {
            if (clip == null) return;

            var source = GetFreeSFXSource();
            source.clip = clip;
            source.volume = volume;
            source.Play();
        }

        #endregion

        #region Music System (Channel Based)

        public void PlayMusic(
            AudioClip clip,
            int channel,
            float volume = 1f,
            float fadeInDuration = 0.5f,
            float fadeOutLowerChannelsDuration = 1f)
        {
            if (clip == null) return;

            FadeOutOtherChannels(channel, fadeOutLowerChannelsDuration);

            if (!_musicChannels.TryGetValue(channel, out var sources))
            {
                sources = new List<AudioSource>();
                _musicChannels[channel] = sources;
            }

            // جلوگیری از پخش مجدد همان موزیک
            foreach (var s in sources)
            {
                if (s.clip == clip && s.isPlaying)
                    return;
            }

            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.volume = 0f;
            source.outputAudioMixerGroup = _settings.musicBackgroundMixerGroup;

            sources.Add(source);

            source.Play();
            source.DOFade(volume, fadeInDuration);
        }

        private void FadeOutOtherChannels(int newChannel, float duration)
        {
            foreach (var kvp in _musicChannels)
            {
                int channel = kvp.Key;
                var sources = kvp.Value;

                if (channel != newChannel)
                {
                    foreach (var source in sources)
                    {
                        if (!source.isPlaying) continue;

                        source.DOKill();

                        source.DOFade(0f, duration)
                            .OnComplete(() =>
                            {
                                source.Stop();
                                Destroy(source);
                            });
                    }

                    sources.Clear();
                }
            }
        }

        public void StopMusicChannel(int channel, float fadeOutDuration = 1f)
        {
            if (!_musicChannels.TryGetValue(channel, out var sources))
                return;

            foreach (var source in sources)
            {
                if (!source.isPlaying) continue;

                source.DOKill();

                source.DOFade(0f, fadeOutDuration)
                    .OnComplete(() =>
                    {
                        source.Stop();
                        Destroy(source);
                    });
            }

            sources.Clear();
        }

        public void StopAllMusic(float fadeOutDuration = 1f)
        {
            foreach (var kvp in _musicChannels)
            {
                foreach (var source in kvp.Value)
                {
                    if (!source.isPlaying) continue;

                    source.DOKill();

                    source.DOFade(0f, fadeOutDuration)
                        .OnComplete(() =>
                        {
                            source.Stop();
                            Destroy(source);
                        });
                }

                kvp.Value.Clear();
            }
        }

        #endregion
        
        
        public void SetMusicEnabled(bool enabled)
        {
            PlayerPrefs.SetInt(MUSIC_ENABLED_KEY, enabled ? 1 : 0);
            PlayerPrefs.Save();

            ApplyMusicMute(!enabled);
        }

        public bool IsMusicEnabled()
        {
            return PlayerPrefs.GetInt(MUSIC_ENABLED_KEY, 1) == 1;
        }

        public void SetSFXEnabled(bool enabled)
        {
            PlayerPrefs.SetInt(SFX_ENABLED_KEY, enabled ? 1 : 0);
            PlayerPrefs.Save();

            ApplySFXMute(!enabled);
        }

        public bool IsSFXEnabled()
        {
            return PlayerPrefs.GetInt(SFX_ENABLED_KEY, 1) == 1;
        }
        
        private void ApplyMusicMute(bool mute)
        {
            // mute = -80dB | unmute = 0dB
            _settings.musicBackgroundMixerGroup.audioMixer.SetFloat(
                "BgVolume",
                mute ? -80f : 0f
            );
        }

        private void ApplySFXMute(bool mute)
        {
            _settings.soundEffectMixerGroup.audioMixer.SetFloat(
                "SeVolume",
                mute ? -80f : 0f
            );
        }


    }
}
