using UnityEngine;
using UnityEngine.UI;

namespace MorvaridEssential
{
    public class SoundSettingToggle : MonoBehaviour
    {
        [Header("True = Music | False = SFX")] [SerializeField]
        private bool background;

        [SerializeField] private Toggle toggle;

        private void Awake()
        {
            if (toggle == null)
                return;

            if (background)
            {
                toggle.isOn = SoundManager.Instance.IsMusicEnabled();
            }
            else
            {
                toggle.isOn = SoundManager.Instance.IsSFXEnabled();
            }
        }

        private void OnEnable()
        {
            toggle.onValueChanged.AddListener(OnToggleChanged);
        }

        private void OnDisable()
        {
            toggle.onValueChanged.RemoveListener(OnToggleChanged);
        }

        private void OnToggleChanged(bool value)
        {
            if (background)
            {
                SoundManager.Instance.SetMusicEnabled(value);
            }
            else
            {
                SoundManager.Instance.SetSFXEnabled(value);
            }
        }
    }
}