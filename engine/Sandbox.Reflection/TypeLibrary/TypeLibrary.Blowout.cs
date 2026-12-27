using BlowoutTeamSoft.Engine.Attributes;
using BlowoutTeamSoft.Engine.Core;

namespace Sandbox.Internal;

public partial class TypeLibrary
{
	private bool _isWatchingBlowoutAssemblies;
	private bool _isBlowoutLibraryDisposed;
	private readonly object _blowoutLock = new();

	internal void AddBlowoutGameSystems()
	{
		BlowoutGameSystemRegistry.LoadEngineAssemblies();

		_AddBlowoutTypes();

		if ( !_isWatchingBlowoutAssemblies )
		{
			_isWatchingBlowoutAssemblies = true;
			BlowoutGameSystemRegistry.AssemblyRegistered += _OnBlowoutAssemblyRegistered;
		}
	}

	internal void StopWatchingBlowoutAssemblies()
	{
		_isBlowoutLibraryDisposed = true;

		if ( _isWatchingBlowoutAssemblies )
		{
			_isWatchingBlowoutAssemblies = false;
			BlowoutGameSystemRegistry.AssemblyRegistered -= _OnBlowoutAssemblyRegistered;
		}
	}

	private void _OnBlowoutAssemblyRegistered( Assembly assembly )
	{
		if ( _isBlowoutLibraryDisposed )
			return;

		try
		{
			_AddBlowoutTypes();
		}
		catch ( Exception e )
		{
			log.Warning( $"Couldn't add game systems from {assembly.GetName().Name}: {e.Message}" );
		}
	}

	private void _AddBlowoutTypes()
	{
		lock ( _blowoutLock )
		{
			// raveenv21: Types are also looked up by their short name.
			var existingNames = typedata.Keys.Select( x => x.Name ).ToHashSet();

			var types = BlowoutGameSystemRegistry.GetInspectableTypes()
				.Where( x => !typedata.ContainsKey( x ) && !x.IsAssignableTo( typeof( Delegate ) ) )
				.Where( x => BlowoutGameSystemRegistry.IsGameSystem( x ) || !existingNames.Contains( x.Name ) )
				.ToArray();

			if ( types.Length > 0 )
				AddTypes( types, false, true );
		}
	}

	internal static bool IsBlowoutEngineAssembly( Assembly assembly ) =>
		BlowoutGameSystemRegistry.IsEngineAssembly( assembly );

	internal static bool IsBlowoutExposedMember( MemberInfo member ) =>
		BlowoutGameSystemRegistry.IsExposedMember( member );

	internal static List<Attribute> GetBlowoutMemberAttributes( MemberInfo member, List<Attribute> attributes )
	{
		if ( !IsBlowoutExposedMember( member ) )
			return attributes;

		var all = BlowoutGameSystemRegistry.GetExposedAttributes( member ).ToList();

		var result = attributes ?? new List<Attribute>();

		foreach ( var attribute in all )
		{
			if ( !result.Contains( attribute ) )
				result.Add( attribute );
		}

		if ( !result.Any( x => x is PropertyAttribute ) )
			result.Add( new PropertyAttribute() );

		if ( !result.Any( x => x is RangeAttribute ) && result.OfType<BlowoutRangeAttribute>().FirstOrDefault() is { } range )
			result.Add( new RangeAttribute( range.Min, range.Max ) );

		if ( !result.Any( x => x is ReadOnlyAttribute ) && result.Any( x => x is BlowoutTeamSoft.Engine.Attributes.ReadOnlyAttribute ) )
			result.Add( new ReadOnlyAttribute() );

		return result;
	}

	internal static IEnumerable<Attribute> GetBlowoutTypeAttributes( Type type, IReadOnlyList<Attribute> attributes )
	{
		if ( !IsBlowoutEngineAssembly( type.Assembly ) || !BlowoutGameSystemRegistry.IsGameSystem( type ) )
			yield break;

		if ( !attributes.Any( x => x is ICategoryProvider ) )
			yield return new CategoryAttribute( BlowoutGameSystemRegistry.GetCategory( type ) );
	}
}
