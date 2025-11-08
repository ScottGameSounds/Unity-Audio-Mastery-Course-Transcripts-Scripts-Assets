using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpAudio : MonoBehaviour
{
    private AudioSource source;
    [Range(0f, 1f)] [SerializeField] private float volModSize;
    [Range(0f, 6f)] [SerializeField] private float pitchModSize;

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "CompleteTank(Clone)")
        {
            source.volume = Modulation(source.volume, volModSize);
            source.pitch = Modulation(source.pitch, pitchModSize);
            source.Play();
        }
    }

    float Modulation (float startValue, float size)
    {
        float max = startValue + size / 2f;
        float min = startValue - size / 2f;
        float finalValue = Random.Range(min, max);
        return finalValue;
    }
}