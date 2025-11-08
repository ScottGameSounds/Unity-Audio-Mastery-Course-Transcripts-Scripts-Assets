using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpAudio : MonoBehaviour
{
    private AudioSource source;

    [Range(0f, 1f)]
    [SerializeField] private float volModulationSize = 0f;

    [Range(-3f, 3f)]
    [SerializeField] private float pitchModulationSize = 0f;


    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "CompleteTank(Clone)")
        {
            float volMin = source.volume - volModulationSize / 2;
            float volMax = source.volume + volModulationSize / 2;

            float pitchMin = source.pitch - pitchModulationSize / 2;
            float pitchMax = source.pitch + pitchModulationSize / 2;

            source.volume = Random.Range(volMin, volMax);
            source.pitch = Random.Range(pitchMin, pitchMax);
            source.Play();

            Debug.Log(volMin + " " + volMax + " " + source.volume);
            Debug.Log(pitchMin + " " + pitchMax + " " + source.volume);

        }
    }
}