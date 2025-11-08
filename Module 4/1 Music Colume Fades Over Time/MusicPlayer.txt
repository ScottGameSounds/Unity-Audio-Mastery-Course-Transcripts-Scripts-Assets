using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    AudioSource source;
    [SerializeField] private float FadeInTime = 10f;
    [Range(0f, 1f)] [SerializeField] private float VolumeStart = 0f;
    [Range(0f, 1f)] [SerializeField] private float VolumeEnd = 1f;

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
        source.volume = VolumeStart;
        source.Play();
        StartCoroutine(FadeMusicIn());
    }

    IEnumerator FadeMusicIn()
    {
        float timer = 0f;
        float VolumeDifference = VolumeEnd - VolumeStart;
        while(timer < FadeInTime)
        {
            source.volume += (Time.deltaTime / FadeInTime) * VolumeDifference;
            timer += Time.deltaTime;
            Debug.Log(timer);
            yield return null;
        }
    }
