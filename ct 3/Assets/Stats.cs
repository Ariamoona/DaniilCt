[System.Serializable]
public struct Stats
{
    public int People;
    public int Army;
    public int Gold;
    public int Faith;

    public void Apply(Stats delta)
    {
        People += delta.People;
        Army += delta.Army;
        Gold += delta.Gold;
        Faith += delta.Faith;
    }
}
