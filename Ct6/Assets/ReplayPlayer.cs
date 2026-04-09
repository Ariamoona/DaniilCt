public class ReplayPlayer
{
    private ReplayData _data;
    private TickSystem _tick;
    private IRng _rng;

    private int _currentIndex;

    public bool IsPlaying { get; private set; }

    public void Play(ReplayData data, TickSystem tick)
    {
        _data = data;
        _tick = tick;

        _rng = new SeededRng(data.Seed);

        _currentIndex = 0;
        IsPlaying = true;

        _tick.OnTick += OnTick;
    }

    void OnTick(int tick)
    {
        if (!IsPlaying) return;

        while (_currentIndex < _data.Commands.Count &&
               _data.Commands[_currentIndex].Tick == tick)
        {
            Execute(_data.Commands[_currentIndex]);
            _currentIndex++;
        }
    }

    void Execute(ReplayCommand cmd)
    {
        switch (cmd.Type)
        {
            case CommandType.Move:
                GameSimulation.Instance.Move(cmd.MoveDir);
                break;

            case CommandType.Attack:
                GameSimulation.Instance.Attack();
                break;

            case CommandType.Select:
                GameSimulation.Instance.Select(cmd.TargetId);
                break;
        }
    }

    public void Stop()
    {
        IsPlaying = false;
        _tick.OnTick -= OnTick;
    }
}
