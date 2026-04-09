using System.Collections.Generic;
using System.Threading.Tasks;

public class AssetRepository
{
    private readonly Dictionary<AssetKey, object> _assets = new();
    private readonly Dictionary<AssetKey, Task<object>> _loadingTasks = new();
    private readonly Dictionary<AssetKey, int> _refCounts = new();

    public bool TryGet<T>(AssetKey key, out T asset)
    {
        if (_assets.TryGetValue(key, out var obj) && obj is T t)
        {
            asset = t;
            return true;
        }

        asset = default;
        return false;
    }

    public void Add(AssetKey key, object asset)
    {
        _assets[key] = asset;
        _refCounts[key] = 0;
    }

    public void Retain(AssetKey key)
    {
        _refCounts[key]++;
    }

    public void Release(AssetKey key)
    {
        if (!_refCounts.ContainsKey(key)) return;

        _refCounts[key]--;

        if (_refCounts[key] <= 0)
        {
            _assets.Remove(key);
            _refCounts.Remove(key);
        }
    }

    public bool IsLoading(AssetKey key, out Task<object> task)
        => _loadingTasks.TryGetValue(key, out task);

    public void RegisterLoading(AssetKey key, Task<object> task)
        => _loadingTasks[key] = task;

    public void CompleteLoading(AssetKey key)
        => _loadingTasks.Remove(key);
}
