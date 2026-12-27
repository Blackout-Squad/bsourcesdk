using BlowoutTeamSoft.Engine.Interfaces.Rendering;

namespace Sandbox;

public partial class ModelRenderer : IBlowoutTintSource
{
	BlowoutTeamSoft.Engine.Render.BlowoutColor IBlowoutTintSource.Tint =>
		new BlowoutTeamSoft.Engine.Render.BlowoutColor( Tint.r, Tint.g, Tint.b, Tint.a );
}
