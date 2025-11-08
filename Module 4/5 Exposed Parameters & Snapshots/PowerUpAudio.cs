using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class PowerUpAudio : MonoBehaviour
{
    private AudioSource source;
    [Range(0f, 1f)] [SerializeField] private float volModSize;
    [Range(0f, 6f)] [SerializeField] private float pitchModSize;
    public AudioClip[] clips = new AudioClip[4];
    private static int lastIndex = -1;
    public bool randomizeClips;
    public AudioMixer mixer;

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

            if (randomizeClips)
            {
                int newIndex = Random.Range(0, clips.Length);
                while (newIndex == lastIndex)
                    newIndex = Random.Range(0, clips.Length);
                source.clip = clips[newIndex];
                source.Play();
                lastIndex = newIndex;
            }
            else
            {
                if (lastIndex == clips.Length - 1)
                    lastIndex = -1;
                lastIndex += 1;
                source.PlayOneShot(clips[lastIndex]);
                //Debug.Log(clips[lastIndex]);
            }

            StartCoroutine(SpeedUpMusic());
        }
    }

    IEnumerator SpeedUpMusic ()
    {
        mixer.SetFloat("Music Pitch", 1.3f);
        yield return new WaitForSeconds(10f);
        mixer.SetFloat("Music Pitch", 1f);
    }

    float Modulation (float startValue, float size)
    {
        float max = startValue + size / 2f;
        float min = startValue - size / 2f;
        float finalValue = Random.Range(min, max);
        return finalValue;
    }
}