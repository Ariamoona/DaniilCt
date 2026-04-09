public class AssetHandle<T> : AssetHandle
{
    public T Asset { get; internal set; }
}

public class AssetHandle
{
    public AssetKey Key { get; internal set; }
    internal int RefCount;
}
