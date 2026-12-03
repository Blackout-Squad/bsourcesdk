using Sandbox.DataModel;
using System.Threading;

namespace Sandbox;

/// <summary>
/// BlowoutTeamSoft: builds and runs a project's Rust game code. Cargo and the Rust SDK live in BlowoutTeamSoft, above
/// the engine, so the implementation is registered from there (see <see cref="Project.RustBackend"/>).
/// </summary>
public interface IProjectRustBackend
{
	/// <summary>
	/// Build every Cargo crate in the project. Errors are logged. True when everything built.
	/// </summary>
	Task<bool> BuildAsync( Project project, CancellationToken token = default );

	/// <summary>
	/// Load the project's built Rust libraries and initialize them, called when its game starts.
	/// </summary>
	void LoadGame( Project project );

	/// <summary>
	/// Deinitialize and free every loaded Rust library, called when the game closes.
	/// </summary>
	void UnloadGame();
}

public sealed partial class Project
{
	public static IProjectRustBackend RustBackend { get; set; }

	static bool warnedNoRustBackend;

	internal static void LoadRustGame()
	{
		if ( RustBackend is null )
			return;

		foreach ( var project in All.ToArray() )
		{
			if ( !project.Active || project.Config is null || !project.Config.Backend.UsesRust() )
				continue;

			try
			{
				RustBackend.LoadGame( project );
			}
			catch ( Exception e )
			{
				Log.Error( e, $"Loading the Rust code of '{project.Config.FullIdent}' failed: {e.Message}" );
			}
		}
	}

	internal static void UnloadRustGame()
	{
		try
		{
			RustBackend?.UnloadGame();
		}
		catch ( Exception e )
		{
			Log.Error( e, $"Unloading Rust code failed: {e.Message}" );
		}
	}

	static async Task<bool> BuildRustAsync()
	{
		var success = true;

		foreach ( var project in All.ToArray() )
		{
			if ( !project.Active || project.Config is null || !project.Config.Backend.UsesRust() )
				continue;

			if ( RustBackend is null )
			{
				if ( !warnedNoRustBackend )
					Log.Warning( $"'{project.Config.FullIdent}' uses the Rust backend, but no Rust backend is installed. Its Rust code won't be built." );

				warnedNoRustBackend = true;
				continue;
			}

			try
			{
				success &= await RustBackend.BuildAsync( project );
			}
			catch ( Exception e )
			{
				Log.Error( e, $"Building the Rust code of '{project.Config.FullIdent}' failed: {e.Message}" );
				success = false;
			}
		}

		return success;
	}
}
