using BlowoutTeamSoft.Engine.Interfaces.Geometry;
using BlowoutTeamSoft.Engine.Interfaces.Mesh;

namespace Sandbox;

public sealed partial class ModelBuilder : IBlowoutModelBuilder
{
	static Mesh ToSourceMesh( IBlowoutMesh mesh ) => mesh as Mesh
		?? throw new NotSupportedException( $"ModelBuilder can only build from {typeof( Mesh ).FullName}, got '{mesh?.GetType().FullName ?? "null"}'." );

	IBlowoutModelBuilder IBlowoutModelBuilder.AddWorldBone( string name, System.Numerics.Vector3 position, System.Numerics.Quaternion rotation, string parentName ) =>
		AddBone( name, position, new Rotation( rotation.X, rotation.Y, rotation.Z, rotation.W ), parentName );

	IBlowoutModelBuilder IBlowoutModelBuilder.AddMesh( IBlowoutMesh mesh, int lodLevel, string groupName, int meshIndex ) =>
		AddMesh( ToSourceMesh( mesh ), lodLevel, groupName, meshIndex );

	IBlowoutModelBuilder IBlowoutModelBuilder.AddMesh( IBlowoutMesh mesh, string groupName, int meshIndex ) =>
		AddMesh( ToSourceMesh( mesh ), groupName, meshIndex );

	IBlowoutModelBuilder IBlowoutModelBuilder.AddMesh( IBlowoutMesh mesh, int lodLevel ) =>
		AddMesh( ToSourceMesh( mesh ), lodLevel );

	IBlowoutModelBuilder IBlowoutModelBuilder.AddMeshes( IEnumerable<IBlowoutMesh> meshes, int lodLevel ) =>
		AddMeshes( meshes.Select( ToSourceMesh ).ToArray(), lodLevel );

	IBlowoutModelBuilder IBlowoutModelBuilder.WithPhysicsMass( float mass ) => WithMass( mass );

	IBlowoutModelBuilder IBlowoutModelBuilder.WithName( string name ) => WithName( name );

	IBlowoutModel IBlowoutModelBuilder.Build() => Create();
}
