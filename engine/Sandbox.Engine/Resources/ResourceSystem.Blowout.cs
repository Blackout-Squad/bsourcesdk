using BlowoutTeamSoft.Engine.Interfaces.Assets;

namespace Sandbox;

/// <summary>
/// BlowoutTeamSoft: engine assets that aren't s&amp;box <see cref="Resource"/>s (asset instances created by the
/// Blowout engine) are indexed here, by <see cref="IBlowoutEngineAsset.AssetId"/>. s&amp;box resources keep using
/// the regular indexes, so their GUID/path/weak handling is untouched.
/// </summary>
public partial class ResourceSystem
{
	private Dictionary<ulong, IBlowoutEngineAsset> BlowoutAssetIndex { get; } = new();

	/// <summary>
	/// Register an engine asset. s&amp;box resources go through <see cref="Register(Resource)"/>.
	/// </summary>
	internal void Register( IBlowoutEngineAsset asset )
	{
		if ( asset is null ) return;

		if ( asset is Resource resource )
		{
			Register( resource );
			return;
		}

		ThreadSafe.AssertIsMainThread();

		BlowoutAssetIndex[asset.AssetId] = asset;
		_indexVersion++;
	}

	/// <summary>
	/// Unregister an engine asset. s&amp;box resources go through <see cref="Unregister(Resource)"/>.
	/// </summary>
	internal void Unregister( IBlowoutEngineAsset asset )
	{
		if ( asset is null ) return;

		if ( asset is Resource resource )
		{
			Unregister( resource );
			return;
		}

		ThreadSafe.AssertIsMainThread();

		// Only remove the entry if it's this exact asset, a replaced instance mustn't unregister the live one
		if ( BlowoutAssetIndex.TryGetValue( asset.AssetId, out var indexed ) && ReferenceEquals( indexed, asset ) )
		{
			BlowoutAssetIndex.Remove( asset.AssetId );
			_indexVersion++;
		}
	}

	/// <summary>
	/// Every strongly indexed asset: s&amp;box resources and Blowout engine assets.
	/// </summary>
	private IEnumerable<IBlowoutEngineAsset> AllStrongAssets()
	{
		if ( BlowoutAssetIndex.Count == 0 )
			return ResourceIndex.Values;

		return ResourceIndex.Values.Cast<IBlowoutEngineAsset>().Concat( BlowoutAssetIndex.Values );
	}

	private bool TryGetBlowoutAsset<T>( ulong assetId, out T asset )
	{
		if ( BlowoutAssetIndex.TryGetValue( assetId, out var found ) && found is T target )
		{
			asset = target;
			return true;
		}

		asset = default;
		return false;
	}

	private void ClearBlowoutAssets()
	{
		var toDispose = BlowoutAssetIndex.Values.ToArray();
		BlowoutAssetIndex.Clear();

		foreach ( var asset in toDispose )
		{
			asset?.Destroy();
		}
	}
}
