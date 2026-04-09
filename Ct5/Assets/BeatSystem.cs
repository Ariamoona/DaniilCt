using UnityEngine;

public class BeatSystem : MonoBehaviour
{
    public AudioManager audioManager;

    private float secPerBeat;

    void Start()
    {
        secPerBeat = 60f / audioManager.bpm;
    }

    public int GetBeat()
    {
        return Mathf.FloorToInt(audioManager.SongPosition / secPerBeat);
    }

    public float GetBeatProgress()
    {
        return (audioManager.SongPosition % secPerBeat) / secPerBeat;
    }

    public bool IsOnBeat(float tolerance = 0.15f)
    {
        float progress = GetBeatProgress();
        return progress < tolerance || progress > 1f - tolerance;
    }
}
