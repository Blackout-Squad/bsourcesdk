using Sandbox.DataModel;
using System.Threading;

namespace Sandbox;

public interface IProjectLanguageBackend
{
	ProjectBackendLanguages Language { get; }

	Task<bool> BuildAsync( Project project, CancellationToken token = default );

	void LoadGame( Project project );

	void UnloadGame();
}

public sealed partial class Project
{
	static readonly List<IProjectLanguageBackend> languageBackends = new();
	static readonly HashSet<ProjectBackendLanguages> warnedMissingBackends = new();

	public static IReadOnlyList<IProjectLanguageBackend> LanguageBackends => languageBackends;

	public static void RegisterLanguageBackend( IProjectLanguageBackend backend )
	{
		ArgumentNullException.ThrowIfNull( backend );

		languageBackends.RemoveAll( x => x.Language == backend.Language );
		languageBackends.Add( backend );
	}

	static IEnumerable<Project> ProjectsUsing( ProjectBackendLanguages language ) =>
		All.Where( x => x.Active && x.Config is not null && x.Config.Backend.Uses( language ) );

	internal static void LoadLanguageBackends()
	{
		foreach ( var backend in languageBackends )
		{
			foreach ( var project in ProjectsUsing( backend.Language ) )
			{
				try
				{
					backend.LoadGame( project );
				}
				catch ( Exception e )
				{
					Log.Error( e, $"Loading the {backend.Language} code of '{project.Config.FullIdent}' failed: {e.Message}" );
				}
			}
		}
	}

	internal static void UnloadLanguageBackends()
	{
		for ( var i = languageBackends.Count - 1; i >= 0; i-- )
		{
			try
			{
				languageBackends[i].UnloadGame();
			}
			catch ( Exception e )
			{
				Log.Error( e, $"Unloading {languageBackends[i].Language} code failed: {e.Message}" );
			}
		}
	}

	static async Task<bool> BuildLanguageBackendsAsync()
	{
		var success = true;

		foreach ( var language in Enum.GetValues<ProjectBackendLanguages>() )
		{
			if ( language is ProjectBackendLanguages.None or ProjectBackendLanguages.CSharp )
				continue;

			var backend = languageBackends.FirstOrDefault( x => x.Language == language );

			foreach ( var project in ProjectsUsing( language ) )
			{
				if ( backend is null )
				{
					if ( warnedMissingBackends.Add( language ) )
						Log.Warning( $"'{project.Config.FullIdent}' uses {language}, but no {language} backend is installed. Its {language} code won't be built." );

					continue;
				}

				try
				{
					success &= await backend.BuildAsync( project );
				}
				catch ( Exception e )
				{
					Log.Error( e, $"Building the {language} code of '{project.Config.FullIdent}' failed: {e.Message}" );
					success = false;
				}
			}
		}

		return success;
	}
}
