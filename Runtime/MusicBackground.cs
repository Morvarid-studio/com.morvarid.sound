using System;
using UnityEngine;

namespace MorvaridEssential
{
    public class MusicBackground : MonoBehaviour
    {
        [SerializeField] AudioClip backgroundMusic;
        [SerializeField] int musicChannel = 0;
        [SerializeField] float volume = 1f;
        private void Start()
        {
            SoundManager.Instance.PlayMusic(backgroundMusic, musicChannel, volume);
        }
    }
}