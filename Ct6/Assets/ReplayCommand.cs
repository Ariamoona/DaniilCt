using System;
using UnityEngine;

[Serializable]
public class ReplayCommand
{
    public int Tick;
    public CommandType Type;

    public Vector2 MoveDir;
    public int TargetId;
}
