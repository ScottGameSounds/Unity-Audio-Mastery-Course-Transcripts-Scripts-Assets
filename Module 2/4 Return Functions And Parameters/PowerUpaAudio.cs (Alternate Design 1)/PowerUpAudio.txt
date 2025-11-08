using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpAudio : MonoBehaviour
{
    public AudioSource source;

    [SerializeField]
    [Range(0f, 0.5f)]
    public float volModRange = 0f;

    [SerializeField]
    [Range(0f, 3f)]
    public float pitModRange = 0f;

    float Modulate(float startVal, float range, float absoluteMin, float absoluteMax)
    {
        float low = startVal - range;
        float high = startVal + range;

        if (low < absoluteMin)
            min = absoluteMin;
        else
            min = low;

        if (high > absoluteMax)
            max = absoluteMax;
        else
            max = high;

        return Random.Range(min, max);
    }

    void OnTriggerEnter()
    {
        if (other.name == "CompleteTank(Clone)")
        {
            float finalVol = Modulate(source.volume, volModRange, 0f, 1f);
            source.volume = finalVol;

            float finalPit = Modulate(source.pitch, pitModRange, -3f, 3f);
            source.pitch = finalPit;

            source.Play();

            Debug.Log("Final Vol: " + finalVol + " | FinalPit: " + finalPit);
        }
    }
}