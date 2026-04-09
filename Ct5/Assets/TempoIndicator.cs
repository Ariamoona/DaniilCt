using UnityEngine;
using UnityEngine.UI;

public class TempoIndicator : MonoBehaviour
{
    public BeatSystem beatSystem;
    public Image image;

    void Update()
    {
        if (beatSystem.IsOnBeat())
            image.color = Color.green;
        else
            image.color = Color.white;
    }
}
