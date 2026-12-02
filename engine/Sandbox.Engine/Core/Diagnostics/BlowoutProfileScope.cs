using BlowoutTeamSoft.Engine.Interfaces.GPU;
using System.Collections.Generic;
using System.Threading;

namespace Sandbox.Diagnostics;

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

	public void Dispose() => End();
}
