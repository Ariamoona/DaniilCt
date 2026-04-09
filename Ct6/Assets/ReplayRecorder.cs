public class ReplayRecorder
{
    private ReplayData _data;
    private TickSystem _tick;

    public bool IsRecording { get; private set; }

    public ReplayData Data => _data;

    public void StartRecording(int seed, int tickRate, TickSystem tick)
    {
        _tick = tick;

        _data = new ReplayData
        {
            Seed = seed,
            TickRate = tickRate
        };

        IsRecording = true;
    }

    public void StopRecording()
    {
        IsRecording = false;
    }

    public void Record(ReplayCommand cmd)
    {
        if (!IsRecording) return;

        cmd.Tick = _tick.CurrentTick;
        _data.Commands.Add(cmd);
    }
}
