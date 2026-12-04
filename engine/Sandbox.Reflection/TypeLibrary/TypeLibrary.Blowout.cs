using BlowoutTeamSoft.Engine.Attributes;
using BlowoutTeamSoft.Engine.Core;

namespace Sandbox.Internal;

public partial class TypeLibrary
{
	internal void AddBlowoutGameSystems()
	{
		BlowoutGameSystemRegistry.LoadEngineAssemblies();

		// raveenv21: Types are also looked up by their short name.
		var existingNames = typedata.Keys.Select( x => x.Name ).ToHashSet();

		var types = BlowoutGameSystemRegistry.GetInspectableTypes()
			.Where( x => !typedata.ContainsKey( x ) && !x.IsAssignableTo( typeof( Delegate ) ) )
			.Where( x => BlowoutGameSystemRegistry.IsGameSystem( x ) || !existingNames.Contains( x.Name ) )
			.ToArray();

		AddTypes( types, false, true );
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
