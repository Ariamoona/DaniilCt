using System.Threading;
using System.Threading.Tasks;

public interface IAssetProvider
{
    bool CanProvide(AssetKey key);

    Task<object> LoadAsync(AssetKey key, CancellationToken ct);
}
