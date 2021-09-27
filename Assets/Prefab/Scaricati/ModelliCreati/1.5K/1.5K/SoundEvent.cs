using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEvent : MonoBehaviour
{
    public AudioClip sound;
    public float volume;
    private AudioSource audioSource;
    public void Sound()
    {
        audioSource = this.GetComponent<AudioSource>();
        audioSource.PlayOneShot(sound, volume);
    }
}
