using System;
using UnityEngine;

namespace Code
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager instance;
        
        AudioSource audioSource;
        public AudioClip hitSound;
        
        private void Awake()
        {
            instance = this;
        }

        void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }

        public void PlaySoundHit()
        {
            Debug.Log("Playing Hit Sound!");
            audioSource.PlayOneShot(hitSound);
        }
    }
}
