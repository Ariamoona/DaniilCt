public class SeededRng : IRng
{
    private System.Random _random;

    public int Seed { get; }

    public SeededRng(int seed)
    {
        Seed = seed;
        _random = new System.Random(seed);
    }

    public int Range(int min, int max)
        => _random.Next(min, max);

    public float Value()
        => (float)_random.NextDouble();
}
