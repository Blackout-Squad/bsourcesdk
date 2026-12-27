HEADER
{
	DevShader = true;
	Description = "BlowoutTeamSoft point cloud";
}

FEATURES
{
	#include "common/features.hlsl"
}

MODES
{
	Forward();
}

COMMON
{
	#include "common/shared.hlsl"

	// Must match BlowoutTeamSoft.Engine.Render.BlowoutCloudPoint (20 bytes).
	struct BlowoutPoint
	{
		float3 Position;
		// RGBA8, red in the lowest byte.
		uint Color;		
		float Time;
	};

	StructuredBuffer<BlowoutPoint> BlowoutPoints < Attribute( "BlowoutPoints" ); >;
	float BlowoutPointSize < Attribute( "BlowoutPointSize" ); Default( 0.8 ); >;
	float BlowoutFadeTime < Attribute( "BlowoutFadeTime" ); Default( 0.0 ); >;
	float BlowoutNow < Attribute( "BlowoutNow" ); Default( 0.0 ); >;
	float BlowoutFarDistance < Attribute( "BlowoutFarDistance" ); Default( 0.0 ); >;
	float4 BlowoutFarColor < Attribute( "BlowoutFarColor" ); Default4( 0.0, 0.0, 0.0, 1.0 ); >;
}

struct PixelInput
{
	float4 vColor : TEXCOORD0;
	float2 vCorner : TEXCOORD1;
	float4 vPositionPs : SV_Position;
};

struct VS_INPUT
{
	float3 pos : POSITION < Semantic( None ); >;
};

VS
{
	float2 QuadCorner( uint vertexId )
	{
		uint i = vertexId % 6;
		uint corner = ( i < 3 ) ? i : ( i == 3 ? 2 : ( i == 4 ? 1 : 3 ) );
		return float2( ( corner & 1 ) ? 1.0 : -1.0, ( corner & 2 ) ? 1.0 : -1.0 );
	}

	float4 UnpackColor( uint packed )
	{
		return float4( packed & 0xFF, ( packed >> 8 ) & 0xFF, ( packed >> 16 ) & 0xFF, ( packed >> 24 ) & 0xFF ) / 255.0;
	}

	PixelInput MainVs( uint vertexId : SV_VertexID, uint instanceId : SV_InstanceID )
	{
		PixelInput o;

		BlowoutPoint p = BlowoutPoints[instanceId];
		float2 corner = QuadCorner( vertexId );

		float4 color = UnpackColor( p.Color );
		color.rgb = SrgbGammaToLinear( color.rgb );

		if ( BlowoutFarDistance > 0.0 )
		{
			float t = saturate( distance( g_vCameraPositionWs, p.Position ) / BlowoutFarDistance );
			color.rgb = lerp( color.rgb, SrgbGammaToLinear( BlowoutFarColor.rgb ), t );
		}

		float fade = 1.0;
		if ( BlowoutFadeTime > 0.0 )
			fade = saturate( ( p.Time + BlowoutFadeTime - BlowoutNow ) / BlowoutFadeTime );

		color.rgb *= fade;
		color.a = fade;

		if ( BlowoutPointSize > 0.0 )
		{
			float3 toCamera = normalize( g_vCameraPositionWs - p.Position );
			float3 right = normalize( cross( g_vCameraUpDirWs, toCamera ) );
			float3 up = cross( toCamera, right );
			float3 positionWs = p.Position + ( right * corner.x + up * corner.y ) * ( BlowoutPointSize * 0.5 );
			o.vPositionPs = Position3WsToPs( positionWs );
		}
		else
		{
			o.vPositionPs = Position3WsToPs( p.Position );
			o.vPositionPs.xy += corner * g_vInvViewportSize * o.vPositionPs.w;
		}

		if ( fade <= 0.0 )
			o.vPositionPs = float4( 0.0, 0.0, -1.0, 1.0 );

		o.vColor = color;
		o.vCorner = corner;
		return o;
	}
}

PS
{
	DynamicCombo( D_ADDITIVE, 0..1, Sys( ALL ) );

	RenderState( CullMode, NONE );

	#if ( D_ADDITIVE == 1 )
		RenderState( BlendEnable, true );
		RenderState( SrcBlend, SRC_ALPHA );
		RenderState( DstBlend, ONE );
		RenderState( DepthWriteEnable, false );
	#else
		RenderState( BlendEnable, false );
		RenderState( DepthWriteEnable, true );
	#endif

	float4 MainPs( PixelInput i ) : SV_Target0
	{
		// raveevn21: round points.
		if ( dot( i.vCorner, i.vCorner ) > 1.0 )
			discard;

		return float4( i.vColor.rgb, i.vColor.a );
	}
}
