using UnityEngine;

public class ReplayUI : MonoBehaviour
{
    public TickSystem tick;
    public ReplayRecorder recorder;
    public ReplayPlayer player;

    private ReplayData _lastReplay;

    public void RecordStart()
    {
        int seed = UnityEngine.Random.Range(0, 999999);

        recorder.StartRecording(seed, tick.TickRate, tick);

        GameSimulation.Instance.Init(new SeededRng(seed));
    }

    public void RecordStop()
    {
        recorder.StopRecording();
        _lastReplay = recorder.Data;
    }

    public void ReplayPlay()
    {
        if (_lastReplay == null) return;

        GameSimulation.Instance.Init(new SeededRng(_lastReplay.Seed));

        player.Play(_lastReplay, tick);
    }
}
