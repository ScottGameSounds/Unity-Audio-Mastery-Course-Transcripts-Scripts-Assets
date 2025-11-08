using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpAudio : MonoBehaviour
{
    private AudioSource source;
    [Range(0f, 1f)] [SerializeField] private float modSize;

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "CompleteTank(Clone)")
        {
            float min = source.volume - modSize / 2;
            float max = source.volume + modSize / 2;
            source.volume = Random.Range(min, max);
            Debug.Log(min + " " + max + " " + source.volume);
            source.Play();
        }
    }
