using System.Reflection;

namespace Sandbox.DataModel;

internal static class SdkLibraryResolver
{
	const string Prefix = "BlowoutTeamSoft.";

	static readonly HashSet<string> Excluded = new( StringComparer.OrdinalIgnoreCase )
	{
		"BlowoutTeamSoft.Editor",
		"BlowoutTeamSoft.Editor.Drawers",
		"BlowoutTeamSoft.CodeGenerator",
		"BlowoutTeamSoft.Reflection.Compilers",
		"BlowoutTeamSoft.Reflection.Generators",
		"BlowoutTeamSoft.UI.Generators",
		"BlowoutTeamSoft.Tests",
	};

	static readonly Dictionary<string, string[]> _dependencyCache = new( StringComparer.OrdinalIgnoreCase );

	public static IReadOnlyList<string> Resolve( IEnumerable<string> libraries )
	{
		var result = new List<string>();

		if ( libraries is null )
			return result;

		var visited = new HashSet<string>( StringComparer.OrdinalIgnoreCase );
		var pending = new Stack<string>();

		foreach ( var entry in libraries )
		{
			var name = Normalize( entry );
			if ( name is null )
			{
				Log.Warning( $"SdkLibraries: ignoring invalid entry '{entry}'" );
				continue;
			}

			pending.Push( name );
		}

		while ( pending.Count > 0 )
		{
			var name = pending.Pop();

			if ( Excluded.Contains( name ) || !visited.Add( name ) )
				continue;

			var dependencies = GetDependencies( name );
			if ( dependencies is null )
			{
				Log.Warning( $"SdkLibraries: couldn't find {name}.dll" );
				continue;
			}

			result.Add( name );

			foreach ( var dependency in dependencies )
				pending.Push( dependency );
		}

		return result;
	}

	internal static string Normalize( string entry )
	{
		if ( string.IsNullOrWhiteSpace( entry ) )
			return null;

		var name = entry.Trim();

		if ( name.EndsWith( ".dll", StringComparison.OrdinalIgnoreCase ) )
			name = name[..^4];

		if ( !name.StartsWith( Prefix, StringComparison.OrdinalIgnoreCase ) )
			name = Prefix + name;

		if ( !name.All( c => char.IsAsciiLetterOrDigit( c ) || c is '.' or '_' or '-' ) )
			return null;

		return name;
	}

	internal static string[] GetDependencies( string name )
	{
		lock ( _dependencyCache )
		{
			if ( _dependencyCache.TryGetValue( name, out var cached ) )
				return cached;
		}

		string[] dependencies;

		try
		{
			var assembly = AppDomain.CurrentDomain.GetAssemblies()
				.FirstOrDefault( x => string.Equals( x.GetName().Name, name, StringComparison.OrdinalIgnoreCase ) )
				?? Assembly.Load( name );

			dependencies = assembly.GetReferencedAssemblies()
				.Select( x => x.Name )
				.Where( x => x is not null && x.StartsWith( Prefix, StringComparison.OrdinalIgnoreCase ) )
				.ToArray();
		}
		catch ( Exception )
		{
			dependencies = null;
		}

		lock ( _dependencyCache )
		{
			_dependencyCache[name] = dependencies;
		}

		return dependencies;
	}
}
