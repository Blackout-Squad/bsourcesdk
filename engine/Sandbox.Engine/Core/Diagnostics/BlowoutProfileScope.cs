using BlowoutTeamSoft.Engine.Interfaces.GPU;
using System.Collections.Generic;
using System.Threading;

namespace Sandbox.Diagnostics;

/// <summary>
/// BlowoutTeamSoft: <see cref="IBlowoutProfiler"/> on top of a <see cref="ProfileScope"/>. Replaces the old
/// Superluminal profiler, which upstream removed in favour of profile scopes.
/// Begin/End pairs nest and must be balanced on the thread that started them.
/// </summary>
internal sealed class BlowoutProfileScope : IBlowoutProfiler
{
	readonly ProfileScope _scope;
	readonly ThreadLocal<Stack<ulong>> _open = new( () => new Stack<ulong>() );

	public BlowoutProfileScope( string name )
	{
		_scope = new ProfileScope( string.IsNullOrEmpty( name ) ? "Blowout" : name );
	}

	public void Begin() => _open.Value.Push( _scope.BeginRaw() );

	public void End()
	{
		var open = _open.Value;
		if ( open.Count == 0 ) return;

		ProfileScope.EndRaw( open.Pop() );
	}

	/// <summary>
	/// Ends the innermost open scope on this thread, so <c>using</c> works like it did with Superluminal.
	/// </summary>
	public void Dispose() => End();
}
