using BlowoutTeamSoft.Engine.Animator;
using BlowoutTeamSoft.Engine.Core;
using BlowoutTeamSoft.Engine.Enums;
using BlowoutTeamSoft.Engine.Interfaces;
using BlowoutTeamSoft.Engine.Interfaces.Animator;
using BlowoutTeamSoft.Engine.Interfaces.Animator.Layers;
using BlowoutTeamSoft.Engine.Interfaces.Physics;
using BlowoutTeamSoft.Engine.Math;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Numerics;
using System.Text;
using System.Threading;

#pragma warning disable CS0618

namespace Sandbox;

public partial class SkinnedModelRenderer : IAnimator, ISkeletonAnimator, IPhysicsAnimator, IBlowoutAnimatorTriggers, IBlowoutBonePoseReader
{
	public bool IsPhysicsMode { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

	public bool IsHumanoid { get; }

	public int MainLayerId { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

	public bool IsEnabled => Enabled;

	public System.Numerics.Vector3 RootMotionPosition => RootMotion.Position;

	public Quaternion RootMotionRotation => RootMotion.Rotation;

	public IAnimatorLayerSystem LayerSystem => throw new NotImplementedException();

	public IAnimatorAnimationInvoker Invoker => throw new NotImplementedException();

	public IAnimationSyncMaster SyncMaster => throw new NotImplementedException();

	public System.Numerics.Vector3 PivotPosition => throw new NotImplementedException();

	bool IsBlowoutGraph2 => UseAnimGraph && Animation.IsValid;

	public void ClearIkEffector( string name )
	{
		if ( IsBlowoutGraph2 )
		{
			Animation.Parameters.TryUnsetTarget( name );
			return;
		}

		ClearIk( name );
	}

	public bool TryGetBoneWorldPose( string boneName, out System.Numerics.Vector3 position, out System.Numerics.Quaternion rotation )
	{
		if ( TryGetBoneTransform( boneName, out var tx ) )
		{
			position = tx.Position;
			rotation = tx.Rotation;
			return true;
		}

		position = default;
		rotation = System.Numerics.Quaternion.Identity;
		return false;
	}

	public bool Trigger( string name )
	{
		if ( IsBlowoutGraph2 )
			return Animation.Parameters.TryTrigger( name );

		Set( name, true );
		return true;
	}

	public void Dispose()
	{
	}

	public IAnimation FindAnimation( string name )
	{
		throw new NotImplementedException();
	}

	public System.Numerics.Vector3 GetAngularBoneVelocity( int boneIndex ) =>
		GetBoneVelocity( boneIndex ).Angular;

	public BlowoutEngineGameObject GetBone( string name ) =>
		GetBoneObject( name );

	public BlowoutEngineGameObject GetBone( BlowoutBoneType type, BlowoutSide side ) =>
		default;
	//GetBoneObject(,)

	public BlowoutEngineGameObject GetBone( BlowoutBoneType type )
	{
		throw new NotImplementedException();
	}

	public BlowoutEngineGameObject GetBone( int index ) =>
		GetBoneObject( index );

	public BlowoutAnimationInfo GetCurrentAnimation( int layerIndex )
	{
		throw new NotImplementedException();
	}

	public float GetLinearBoneVelocity( int boneIndex )
	{
		throw new NotImplementedException();
	}

	public T GetValue<T>( Enum value ) where T : struct
	{
		throw new NotImplementedException();
	}

	public T GetValue<T>( string value ) where T : struct
	{
		object result = typeof( T ) switch
		{
			var t when t == typeof( bool ) => GetBool( value ),
			var t when t == typeof( int ) => GetInt( value ),
			var t when t == typeof( float ) => GetFloat( value ),
			_ => throw new NotSupportedException( $"Animator values of type {typeof( T ).Name} can't be read on Source 2" )
		};

		return (T)result;
	}

	public bool HasValue( Enum value )
	{
		throw new NotImplementedException();
	}

	public bool HasValue( string valueName )
	{
		if ( IsBlowoutGraph2 )
			return Animation.Parameters.TryGetKind( valueName, out var kind ) && kind != Sandbox.Animation.GraphValueKind.Unknown;

		if ( string.IsNullOrWhiteSpace( valueName ) || !SceneModel.IsValid() )
			return false;

		if ( UseAnimGraph )
		{
			if ( AnimationGraph is null )
				return false;

			var param = AnimationGraph.GetParameterFromList( valueName );
			return param.IsValid;
		}

		return SceneModel.CurrentSequence.SequenceNames.Contains( valueName );
	}

	public void Play( string stateName )
	{
		SceneModel.DirectPlayback.Play( stateName );
	}

	public void PlayState( string stateName, TimeSpan crossFade )
	{
		SceneModel.DirectPlayback.Play( stateName, Vector3.Zero, 0f, crossFade.Microseconds );
	}

	public void PlayState( string stateName, int layer, TimeSpan crossFade )
	{
		//if ( UseAnimGraph )
		//{
		//	SceneModel.SetAnimParameter(stateName, true);
		//	return;
		//}

		SceneModel.DirectPlayback.Play( stateName, Vector3.Zero, 1f, crossFade.Microseconds );
	}

	public IEnumerable<IAnimation> QueryAnimations( string name )
	{

		throw new NotImplementedException();
	}

	public void ReplaceAnimation( IAnimation animation )
	{
		throw new NotImplementedException();
	}

	public void ReplaceAnimation( string name, IAnimation animation )
	{
		throw new NotImplementedException();
	}

	public void SetIkEffector( string name, IBlowoutTransform target )
	{
		var world = new Transform( target.WorldPosition, target.WorldRotation, target.WorldScale );

		if ( IsBlowoutGraph2 )
		{
			Animation.Parameters.TrySet( name, WorldTransform.ToLocal( world ) );
			return;
		}

		SetIk( name, world );
	}

	public void SetLookDirection( string name, System.Numerics.Vector3 eyeDirectionWorld ) =>
		SetLookDirection( name, eyeDirectionWorld, 1f );

	public void SetLookDirection( string name, BlowoutWeight<System.Numerics.Vector3> eyeDirectionWorld ) =>
		SetLookDirection( name, eyeDirectionWorld.Value, eyeDirectionWorld.Weight );

	public void SetValue<T>( string valueName, T value )
	{
		if ( IsBlowoutGraph2 )
		{
			var parameters = Animation.Parameters;
			var isSet = value switch
			{
				bool b => parameters.TrySet( valueName, b ),
				int i => parameters.TrySet( valueName, i ),
				float f => parameters.TrySet( valueName, f ),
				string id => parameters.TrySet( valueName, id ),
				Enum e => parameters.TrySet( valueName, e.ToString() ),
				System.Numerics.Vector3 v => parameters.TrySet( valueName, (Vector3)v ),
				Vector3 v => parameters.TrySet( valueName, v ),
				Transform t => parameters.TrySet( valueName, t ),
				_ => throw new NotSupportedException( $"Animator values of type {typeof( T ).Name} can't be set on Source 2" )
			};

			if ( !isSet )
				Log.Warning( $"{GameObject?.Name}: animation graph has no parameter '{valueName}' of that type" );

			return;
		}

		switch ( value )
		{
			case bool b:
				Set( valueName, b );
				break;
			case int i:
				Set( valueName, i );
				break;
			case float f:
				Set( valueName, f );
				break;
			case string id:
				Set( valueName, id );
				break;
			case Enum e:
				Set( valueName, e.ToString() );
				break;
			case System.Numerics.Vector3 v:
				Set( valueName, (Vector3)v );
				break;
			case Vector3 v:
				Set( valueName, v );
				break;
			default: throw new NotSupportedException( $"Animator values of type {typeof( T ).Name} can't be set on Source 2" );
		}
	}

	public void Stop()
	{
		SceneModel.DirectPlayback.Cancel();
	}

	public ValueTask WaitForAnimationAsync( string name, CancellationToken token = default )
	{
		throw new NotImplementedException();
	}

	public ValueTask WaitForAnimationAsync( string name, int layerId, CancellationToken token = default )
	{
		throw new NotImplementedException();
	}

	public IEnumerable WaitForAnimationCoroutine( string name, CancellationToken token = default )
	{
		throw new NotImplementedException();
	}

	public IEnumerable WaitForAnimationCoroutine( string name, int layerId, CancellationToken token = default )
	{
		throw new NotImplementedException();
	}

	public ValueTask WaitForEndAnimationAsync( string name, CancellationToken token = default )
	{
		throw new NotImplementedException();
	}

	public ValueTask WaitForEndAnimationAsync( string name, int layerId, CancellationToken token = default )
	{
		throw new NotImplementedException();
	}

	public IEnumerable WaitForEndAnimationCoroutine( string name, CancellationToken token = default )
	{
		throw new NotImplementedException();
	}

	public IEnumerable WaitForEndAnimationCoroutine( string name, int layerId, CancellationToken token = default )
	{
		throw new NotImplementedException();
	}

	ImmutableArray<IBlowoutTransform> IPhysicsAnimator.GetBoneTransforms( bool isWorld )
	{
		throw new NotImplementedException();
	}
}
