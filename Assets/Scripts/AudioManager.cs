using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Match3
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioClip select;
        [SerializeField] private AudioClip deselect;

        [SerializeField] private AudioClip match;
        [SerializeField] private AudioClip noMatch;

        [SerializeField] private AudioClip whoosh;
        [SerializeField] private AudioClip pop;

        private AudioSource audioSource;

        public void PlaySelect() => audioSource.PlayOneShot(select);
        public void PlayDeselect() => audioSource.PlayOneShot(deselect);
        public void PlayMatch() => audioSource.PlayOneShot(match);
        public void PlayNoMatch() => audioSource.PlayOneShot(noMatch);
        public void PlayWhoosh() => PlayRandomPitch(whoosh);
        public void PlayPop() => PlayRandomPitch(pop);

        private void Awake()
        {
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
        }

        private void PlayRandomPitch(AudioClip audioClip)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(audioClip);
            audioSource.pitch = 1f;
        }
    }
}
