using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PumpJackAudio : MonoBehaviour
{
    private AudioSource source;
    [SerializeField] private bool playAudio;

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    void PlaySound (AudioClip clip)
    {
        if(playAudio)
            source.PlayOneShot(clip);
    }
}