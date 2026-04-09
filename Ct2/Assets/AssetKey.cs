using System;

[Serializable]
public struct AssetKey : IEquatable<AssetKey>
{
    public string Id;
    public Type Type;

    public AssetKey(string id, Type type)
    {
        Id = id;
        Type = type;
    }

    public static AssetKey Create<T>(string id)
        => new AssetKey(id, typeof(T));

    public bool Equals(AssetKey other)
        => Id == other.Id && Type == other.Type;

    public override int GetHashCode()
        => HashCode.Combine(Id, Type);
}
