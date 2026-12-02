using BlowoutTeamSoft.Engine.Enums.AI;
using BlowoutTeamSoft.Engine.Interfaces.AI;
using System;

namespace Sandbox.Navigation;

/// <summary>
/// BlowoutTeamSoft: <see cref="IBlowoutAiNavigation"/> on top of the s&amp;box navmesh.
/// </summary>
public partial class NavMesh : IBlowoutAiNavigation
{
	public System.Numerics.Vector3[] CalculatePath( IBlowoutAiNavigationAgent agent, System.Numerics.Vector3 destination, out BlowoutNavigationPathStatus pathStatus )
	{
		var path = CalculateBlowoutPath( agent, destination, out pathStatus );
		if ( !path.IsValid )
			return Array.Empty<System.Numerics.Vector3>();

		var points = path.Points;
		var result = new System.Numerics.Vector3[points.Count];
		for ( int i = 0; i < result.Length; i++ )
			result[i] = points[i].Position.ToSystemNumerics();

		return result;
	}

	public int CalculatePathSpan( IBlowoutAiNavigationAgent agent, System.Numerics.Vector3 destination, Span<System.Numerics.Vector3> buffer, out BlowoutNavigationPathStatus pathStatus )
	{
		var path = CalculateBlowoutPath( agent, destination, out pathStatus );
		if ( !path.IsValid )
			return 0;

		var points = path.Points;
		var count = Math.Min( points.Count, buffer.Length );
		for ( int i = 0; i < count; i++ )
			buffer[i] = points[i].Position.ToSystemNumerics();

		return count;
	}

	NavMeshPath CalculateBlowoutPath( IBlowoutAiNavigationAgent agent, System.Numerics.Vector3 destination, out BlowoutNavigationPathStatus pathStatus )
	{
		ArgumentNullException.ThrowIfNull( agent );

		var path = CalculatePath( new CalculatePathRequest()
		{
			// Only s&box agents carry navmesh filters, anything else uses the navmesh defaults
			Agent = agent as NavMeshAgent,
			Start = agent.WorldPosition,
			Target = destination,
		} );

		pathStatus = ToBlowoutStatus( path.Status );
		return path;
	}

	static BlowoutNavigationPathStatus ToBlowoutStatus( NavMeshPathStatus status ) => status switch
	{
		NavMeshPathStatus.Complete => BlowoutNavigationPathStatus.Success,
		NavMeshPathStatus.Partial => BlowoutNavigationPathStatus.Partial,
		NavMeshPathStatus.StartNotFound or NavMeshPathStatus.TargetNotFound or NavMeshPathStatus.PathNotFound => BlowoutNavigationPathStatus.Invalid,
		_ => BlowoutNavigationPathStatus.Fail,
	};
}
