using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public ReplayManager replayManager;
    public bool InputEnabled = true;


    void Update()
    {
        if (!InputEnabled) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            var cmd = new ReplayCommand
            {
                Type = CommandType.Attack
            };

            Execute(cmd);
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            var cmd = new ReplayCommand
            {
                Type = CommandType.Select,
                TargetId = 1
            };

            Execute(cmd);
        }

        Vector2 move = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        if (move != Vector2.zero)
        {
            var cmd = new ReplayCommand
            {
                Type = CommandType.Move,
                MoveDir = move
            };

            Execute(cmd);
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

        replayManager.Recorder.Record(cmd);
    }
}
