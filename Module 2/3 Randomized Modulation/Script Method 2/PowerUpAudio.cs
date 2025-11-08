using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpAudio : MonoBehaviour
{
    private AudioSource source;
    [SerializeField] private float modMin;
    [SerializeField] private float modMax;

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "CompleteTank(Clone)")
        {
            source.volume = Random.Range(modMin, modMax);
            Debug.Log(source.volume);
            source.Play();
        }
    }
}