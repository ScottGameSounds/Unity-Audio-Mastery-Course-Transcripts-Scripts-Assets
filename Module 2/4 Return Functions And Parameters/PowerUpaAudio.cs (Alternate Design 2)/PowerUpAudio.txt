using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpAudio : MonoBehaviour
{
    [SerializeField] private AudioSource source;

    [Header("Randomised Modulation")]

    [SerializeField]
    private bool modulateVolume = false;
    [SerializeField]
    [Range(0f, 1f)]
    private float betweenSetVolumeAnd = 0.5f;

    [SerializeField]
    private bool modulatePitch = false;
    [SerializeField]
    [Range(-3f, 3f)]
    private float betweenSetPitchAnd = 0f;

    float Modulate(float startVal, float range)
    {
        if (startVal == range)
            return startVal;
        else if (startVal > range)
            return Random.Range(range, startVal);
        else
            return Random.Range(startVal, range);
    }

    void OnTriggerEnter()
    {
        if (modulateVolume)
        {
            float finalVol = Modulate(source.volume, betweenSetVolumeAnd);
            source.volume = finalVol;
            Debug.Log("Final Vol: " + finalVol);
        }

        if (modulatePitch)
        {
            float finalPit = Modulate(source.pitch, betweenSetPitchAnd);
            source.pitch = finalPit;
            Debug.Log("Final Pitch: " + finalPit);
        }

        source.Play();
    }
}