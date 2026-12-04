namespace Sandbox.DataModel;

[Flags]
[Expose]
public enum ProjectBackendLanguages
{
	[Hide]
	None = 0,

	[Title( "C#" )]
	[Icon( "code" )]
	CSharp = 1 << 0,

	[Title( "Rust" )]
	[Icon( "settings" )]
	Rust = 1 << 1,

	[Title( "Lua" )]
	[Icon( "description" )]
	Lua = 1 << 2,
}

public static class ProjectBackendLanguagesExtensions
{
	public static ProjectBackendLanguages Effective( this ProjectBackendLanguages languages ) =>
		languages == ProjectBackendLanguages.None ? ProjectBackendLanguages.CSharp : languages;

	public static bool UsesCSharp( this ProjectBackendLanguages languages ) =>
		languages.Effective().HasFlag( ProjectBackendLanguages.CSharp );

	public static bool UsesRust( this ProjectBackendLanguages languages ) =>
		languages.Effective().HasFlag( ProjectBackendLanguages.Rust );

	public static bool UsesLua( this ProjectBackendLanguages languages ) =>
		languages.Effective().HasFlag( ProjectBackendLanguages.Lua );

	public static bool Uses( this ProjectBackendLanguages languages, ProjectBackendLanguages language ) =>
		( languages.Effective() & language ) == language;
}
