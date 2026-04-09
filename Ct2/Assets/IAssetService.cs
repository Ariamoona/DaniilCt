using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public interface IAssetService
{
    AssetHandle<T> Load<T>(AssetKey key);
    Task<AssetHandle<T>> LoadAsync<T>(AssetKey key, CancellationToken ct = default);

    Task PreloadAsync(AssetGroup group, CancellationToken ct = default);

    void Release(AssetHandle handle);
    void Release(AssetKey key);

    void Warmup();
    void ClearCache();
}
