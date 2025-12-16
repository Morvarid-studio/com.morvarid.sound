using UnityEngine;
using UnityEngine.Audio;

namespace MorvaridEssential
{
    public class MorvaridSoundSetting : ScriptableObject
    {
        private static MorvaridSoundSetting _instance;

        public static MorvaridSoundSetting Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Resources.Load<MorvaridSoundSetting>(
                        "MorvaridEssentialSetting"
                    );

#if UNITY_EDITOR
                    if (_instance == null)
                    {
                        Debug.LogError(
                            "MorvaridEssentialSetting not found in Resources.\n" +
                            "Please create it via Tools > Morvarid Essentials > Settings"
                        );
                    }
#endif
                }

                return _instance;
            }
        }

        [Header("Audio Mixers")]
        public AudioMixerGroup soundEffectMixerGroup;
        public AudioMixerGroup musicBackgroundMixerGroup;
        
        
        
        
        
        
    }
}