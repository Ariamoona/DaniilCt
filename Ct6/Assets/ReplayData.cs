using System;
using System.Collections.Generic;

[Serializable]
public class ReplayData
{
    public int Seed;
    public int TickRate;

    public List<ReplayCommand> Commands = new();
}
