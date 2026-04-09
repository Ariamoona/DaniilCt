using System.Collections.Generic;

public class GameHistory
{
    private Stack<GameState> _history = new();

    public void Push(GameState state)
    {
        _history.Push(Clone(state));
    }

    public GameState Undo()
    {
        if (_history.Count == 0) return null;
        return _history.Pop();
    }

    private GameState Clone(GameState state)
    {
        return new GameState
        {
            Stats = state.Stats,
            CurrentCardId = state.CurrentCardId
        };
    }
}
