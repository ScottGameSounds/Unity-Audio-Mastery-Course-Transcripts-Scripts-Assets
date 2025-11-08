using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpAudio : MonoBehaviour
{
    private AudioSource source;

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "CompleteTank(Clone)")
        {
            source.volume = Random.Range(0.5f, 0.1f);
            Debug.Log(source.volume);
            source.Play();
        }
    }
}