using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ButtonSound : MonoBehaviour
{
    [System.Serializable]
    public class SoundPack
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private List<AudioClip> randomClip;

        public void Play()
        {
            if (randomClip.Count == 0)
            {
                audioSource.Play();
            }
            else
            {
                audioSource.clip = randomClip[Random.Range(0, randomClip.Count)];
                audioSource.Play();
            }
        }
    }


    public static ButtonSound instance;

    [FormerlySerializedAs("audioSources")]
    [Header("If the component has audio,\n the audio become main audio for buttons sound")]
    [SerializeField]
    List<SoundPack> soundPacks = new List<SoundPack>();

    [SerializeField] bool dontDestroyOnLoad;
    [SerializeField] int index = 0;

    private void Start()
    {
        if (soundPacks.Count != 0 && instance == null)
        {
            instance = this;
            if (dontDestroyOnLoad)
            {
                transform.parent = null;
                DontDestroyOnLoad(gameObject);
            }
        }

        if (GetComponent<Button>())
        {
            GetComponent<Button>().onClick.AddListener(Play);
        }
    }

    public void Play()
    {
        Play(index);
    }

    public void Play(int index)
    {
        if (instance == this)
        {
            soundPacks[index].Play();
        }
        else
        {
            instance.Play(index);
        }
    }
}