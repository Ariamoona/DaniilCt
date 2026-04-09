using UnityEngine;

public class ReplayManager : MonoBehaviour
   
{
    public TickSystem tick;

    public ReplayRecorder Recorder { get; private set; }
    public ReplayPlayer Player { get; private set; }
    public PlayerInput playerInput;
    private ReplayData _lastReplay;

    void Awake()
    {
        Recorder = new ReplayRecorder();
        Player = new ReplayPlayer();
    }

    public void RecordStart()
    {
        int seed = UnityEngine.Random.Range(0, 999999);

        Recorder.StartRecording(seed, tick.TickRate, tick);

        GameSimulation.Instance.Init(new SeededRng(seed));

        Debug.Log("Recording started");
    }

    public void RecordStop()
    {
        Recorder.StopRecording();
        _lastReplay = Recorder.Data;

        Debug.Log("Recording stopped");
    }

    public void ReplayPlay()
    {
        if (_lastReplay == null) return;

        GameSimulation.Instance.Init(new SeededRng(_lastReplay.Seed));

        Player.Play(_lastReplay, tick);

        Debug.Log("Replay started");
    }
}
