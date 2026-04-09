using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource source;
    public float bpm = 120f;

    public float SongPosition => source.time;

    public void Play()
    {
        source.Play();
    }
}
