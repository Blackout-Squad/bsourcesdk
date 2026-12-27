using BlowoutTeamSoft.Engine;
using BlowoutTeamSoft.Engine.Core;
using BlowoutTeamSoft.Engine.Exceptions;
using BlowoutTeamSoft.Engine.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sandbox;
public partial class GameObject
{
	//public override T AddGameSystem<T>() =>
	//	Components.CreateFromAlias<T>(true);

	public override IBlowoutGameSystem AddGameSystem( Type type ) =>
		Components.Create( ResolveBlowoutImplementation( type ) ?? type );

	public override IEnumerable<IBlowoutGameSystem> GetChildGameSystems( Type type, bool isStrict )
	{
		var f = FindMode.InDescendants;
		if ( !isStrict ) f |= FindMode.Enabled;

		return Components.GetAll( type, f );
	}

	public override IBlowoutGameSystem GetGameSystem( Type type )
	{
		return Components.Get( type, FindMode.InSelf | FindMode.EverythingInSelf );
	}

	public override IEnumerable<IBlowoutGameSystem> GetParentGameSystems( Type type, bool isStrict )
	{
		var f = FindMode.InAncestors;
		if ( !isStrict ) f |= FindMode.Enabled;

		return Components.GetAll( type, f );
	}

	public override IEnumerable<IBlowoutGameSystem> GetGameSystems( Type type )
	{
		return Components.GetAll( type, FindMode.InSelf | FindMode.EverythingInSelf );
	}

	public override T GetGameSystem<T>() =>
		Components.Get<T>(true);

	public override IEnumerable<T> GetGameSystems<T>()
		=>
		Components.GetAll<T>(FindMode.InSelf);

	const FindMode SelfAndDescendants = FindMode.InSelf | FindMode.InDescendants;
	const FindMode SelfAndAncestors = FindMode.InSelf | FindMode.InAncestors;

	public override T GetGameSystemInChildren<T>() =>
		Components.Get<T>( SelfAndDescendants );

	public override T GetGameSystemInParent<T>() =>
		Components.Get<T>( SelfAndAncestors );

	public override IEnumerable<T> GetStrictGameSystemsInChildren<T>() =>
		Components.GetAll<T>( SelfAndDescendants | FindMode.Enabled | FindMode.Disabled );

	public override IEnumerable<T> GetGameSystemsInChildren<T>() =>
		Components.GetAll<T>( SelfAndDescendants );

	public override IEnumerable<T> GetGameSystemsInParent<T>() =>
		Components.GetAll<T>( SelfAndAncestors );

	public override BlowoutEngineObject ToEngineObject() =>
		this;

	public override bool TryAsGameObject(out BlowoutEngineGameObject gameObject)
	{
		//dehs: maybe only when created??
		gameObject = this;
		return true;
	}

	public override bool TryGetGameSystem<T>(out T gameSystem)
	{
		if(Components.TryGet(out gameSystem, FindMode.InSelf))
		{
			return true;
		}

		return false;
	}

	public override bool RemoveGameSystem(IBlowoutGameSystem gameSystem)
	{
		if (gameSystem is Sandbox.Component component)
		{
			component.Destroy();
			return true;
		}

		return Components.RemoveGameSystem(gameSystem);
	}
}
