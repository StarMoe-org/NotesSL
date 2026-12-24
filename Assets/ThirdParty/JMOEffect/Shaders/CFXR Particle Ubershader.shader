// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Cartoon FX/Remaster/Particle Ubershader"
{
	Properties
	{
		[Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend("Blend Source", Float) = 5
		[Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Blend Destination", Float) = 10
		[KeywordEnumNoPrefix(Alpha Blending, _ALPHABLEND_ON, Alpha Blending Premultiplied, _ALPHAPREMULTIPLY_ON, Multiplicative, _ALPHAMODULATE_ON, Additive, _CFXR_ADDITIVE)] _BlendingType("Blending Type", Float) = 0
		[ToggleNoKeyword] _ZWrite("Depth Write", Float) = 0
		[Toggle(_ALPHATEST_ON)] _UseAlphaClip("Alpha Clipping (Cutout)", Float) = 0
		_Cutoff("Cutoff Threshold", Range(0.001, 1)) = 0.1
		[Toggle(_FADING_ON)] _UseSP("Soft Particles", Float) = 0
		_SoftParticlesFadeDistanceNear("Near Fade", Float) = 0
		_SoftParticlesFadeDistanceFar("Far Fade", Float) = 1
		[Toggle(_CFXR_EDGE_FADING)] _UseEF("Edge Fade", Float) = 0
		_EdgeFadePow("Edge Fade Power", Float) = 1
		[Toggle(_CFXR_DISSOLVE)] _UseDissolve("Enable Dissolve", Float) = 0
		_DissolveTex("Dissolve Texture", 2D) = "gray" {}
		_DissolveSmooth("Dissolve Smoothing", Range(0.0001, 0.5)) = 0.1
		[ToggleNoKeyword] _InvertDissolveTex("Invert Dissolve Texture", Float) = 0
		[ToggleNoKeyword] _DoubleDissolve("Double Dissolve", Float) = 0
		[Toggle] _UseDissolveOffsetUV("Dissolve offset along X", Float) = 0
		_DissolveScroll("UV Scrolling", Vector) = (0, 0, 0, 0)
		[Toggle(_CFXR_UV_DISTORTION)] _UseUVDistortion("Enable UV Distortion", Float) = 0
		[NoScaleOffset] _DistortTex("Distortion Texture", 2D) = "gray" {}
		_DistortScrolling("Scroll (XY) Tile (ZW)", Vector) = (0, 0, 1, 1)
		[Toggle] _UseUV2Distortion("Use UV2", Float) = 0
		_Distort("Distortion Strength", Range(0, 2)) = 0.1
		[ToggleNoKeyword] _FadeAlongU("Fade along Y", Float) = 0
		[Toggle] _UVDistortionAdd("Add to base UV", Float) = 0
		[NoScaleOffset] _MainTex("Texture", 2D) = "white" {}
		[Toggle] _SingleChannel("Single Channel Texture", Float) = 0
		[KeywordEnum(Off,1x,2x)] _CFXR_OVERLAYTEX("Enable Overlay Texture", Float) = 0
		[Enum(RGBA,0,RGB,1,A,2)] _CFXR_OVERLAYBLEND("Overlay Blend Channels", Float) = 0
		[NoScaleOffset] _OverlayTex("Overlay Texture", 2D) = "white" {}
		_OverlayTex_Scroll("Overlay Scrolling / Scale", Vector) = (0.1, 0.1, 1, 1)
		[Toggle(_FLIPBOOK_BLENDING)] _UseFB("Flipbook Blending", Float) = 0
		[Toggle(_CFXR_SECONDCOLOR_LERP)] _UseSecondColor("Secondary Vertex Color (TEXCOORD2)", Float) = 0
		[NoScaleOffset] _SecondColorTex("Second Color Map", 2D) = "black" {}
		_SecondColorSmooth("Second Color Smoothing", Range(0.0001, 0.5)) = 0.2
		[Toggle(_CFXR_FONT_COLORS)] _UseFontColor("Use Font Colors", Float) = 0
		_HdrMultiply("HDR Multiplier", Float) = 1
		[KeywordEnumNoPrefix(Off, _, Direct, _CFXR_LIGHTING_DIRECT, Indirect, _CFXR_LIGHTING_INDIRECT, Both, _CFXR_LIGHTING_ALL)] _UseLighting("Mode", Float) = 0
		_DirectLightingRamp("Direct Lighting Ramp", Range(0, 1)) = 1
		[Toggle(_NORMALMAP)] _UseNormalMap("Enable Normal Map", Float) = 0
		[NoScaleOffset] _BumpMap("Normal Map", 2D) = "bump" {}
		_BumpScale("Normal Scale", Range(-1, 1)) = 1
		[Toggle(_EMISSION)] _UseEmission("Enable Emission (TEXCOORD2)", Float) = 0
		[Toggle(_CFXR_LIGHTING_WPOS_OFFSET)] _UseLightingWorldPosOffset("Enable World Pos. Offset", Float) = 0
		_LightingWorldPosStrength("Offset Strength", Range(0, 1)) = 0.2
		[Toggle(_CFXR_LIGHTING_BACK)] _UseBackLighting("Enable Backlighting", Float) = 0
		_DirLightScreenAtten("Dir. Light Screen Attenuation", Range(0, 5)) = 1
		_BacklightTransmittance("Backlight Transmittance", Range(0, 2)) = 1
		_IndirectLightingMix("Indirect Lighting Mix", Range(0, 1)) = 0.5
		_ShadowColor("Shadow Color", Color) = (0, 0, 0, 1)
		[KeywordEnum(Off,On,CustomTexture)] _CFXR_DITHERED_SHADOWS("Dithered Shadows", Float) = 0
		_ShadowStrength("Shadows Strength Max", Range(0, 1)) = 1
		_DitherCustom("Dithering 3D Texture", 3D) = "black" {}
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
		Pass
		{
			Name "BASE_URP"
			Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
			Blend [_SrcBlend] [_DstBlend], One One
			ZWrite [_ZWrite]
			Cull Off
			GLSLPROGRAM
#pragma multi_compile _ _CFXR_ADDITIVE
#pragma multi_compile _ _CFXR_DISSOLVE
#pragma multi_compile _ _FADING_ON
#ifdef VERTEX
#version 300 es
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
#if defined(_CFXR_ADDITIVE)
uniform 	vec4 _ProjectionParams;
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#if defined(_CFXR_ADDITIVE)
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec4 vs_TEXCOORD0;
#if defined(_CFXR_ADDITIVE)
out highp vec4 vs_TEXCOORD1;
out highp vec4 vs_TEXCOORD3;
#else
highp vec4 vs_TEXCOORD1;
#endif
vec4 u_xlat0;
vec4 u_xlat1;
#if defined(_CFXR_ADDITIVE)
float u_xlat2;
#endif
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
#if defined(_CFXR_ADDITIVE)
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat1;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
    vs_COLOR0 = in_COLOR0;
    vs_TEXCOORD0 = in_TEXCOORD0.xyxy;
    vs_TEXCOORD1 = in_TEXCOORD1;
#if defined(_CFXR_ADDITIVE)
    u_xlat2 = u_xlat0.y * hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[0].z * u_xlat0.x + u_xlat2;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[2].z * u_xlat0.z + u_xlat0.x;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[3].z * u_xlat0.w + u_xlat0.x;
    vs_TEXCOORD3.z = (-u_xlat0.x);
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD3.w = u_xlat1.w;
    vs_TEXCOORD3.xy = u_xlat0.zz + u_xlat0.xw;
#endif
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
#if defined(_CFXR_ADDITIVE)
uniform 	vec4 _Time;
uniform 	vec4 _ProjectionParams;
uniform 	vec4 _ZBufferParams;
uniform 	vec4 unity_OrthoParams;
#endif
uniform 	mediump float _SingleChannel;
#if defined(_CFXR_ADDITIVE)
uniform 	mediump float _UseDissolveOffsetUV;
uniform 	mediump float _InvertDissolveTex;
uniform 	mediump float _DoubleDissolve;
uniform 	mediump vec2 _DissolveScroll;
uniform 	mediump float _DissolveSmooth;
#endif
uniform 	mediump float _HdrMultiply;
#if defined(_CFXR_ADDITIVE)
uniform 	mediump float _SoftParticlesFadeDistanceNear;
uniform 	mediump float _SoftParticlesFadeDistanceFar;
uniform 	mediump vec4 _DissolveTex_ST;
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
#if defined(_CFXR_ADDITIVE)
UNITY_LOCATION(1) uniform mediump sampler2D _DissolveTex;
UNITY_LOCATION(2) uniform highp sampler2D _CameraDepthTexture;
#endif
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
#if defined(_CFXR_ADDITIVE)
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD3;
#endif
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(_CFXR_ADDITIVE)
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
#else
float u_xlat0;
#endif
bool u_xlatb0;
#if defined(_CFXR_ADDITIVE)
mediump vec3 u_xlat16_1;
#else
mediump vec4 u_xlat16_1;
#endif
mediump vec4 u_xlat16_2;
#if defined(_CFXR_ADDITIVE)
mediump vec4 u_xlat16_3;
vec2 u_xlat4;
bool u_xlatb4;
float u_xlat5;
mediump float u_xlat16_6;
float u_xlat9;
vec2 u_xlat10;
bvec2 u_xlatb10;
mediump float u_xlat16_11;
bool u_xlatb14;
mediump float u_xlat16_16;
#else
bool u_xlatb3;
#endif
void main()
{
#if defined(_CFXR_ADDITIVE)
    u_xlat0.xy = _Time.yy * vec2(_DissolveScroll.x, _DissolveScroll.y);
    u_xlat0.xy = fract(u_xlat0.xy);
    u_xlat10.xy = vs_TEXCOORD0.xy * _DissolveTex_ST.xy + _DissolveTex_ST.zw;
    u_xlat0.xy = u_xlat0.xy + u_xlat10.xy;
    u_xlatb10.xy = lessThan(vec4(0.0, 0.0, 0.0, 0.0), vec4(_SingleChannel, _UseDissolveOffsetUV, _SingleChannel, _UseDissolveOffsetUV)).xy;
    u_xlat0.xy = (u_xlatb10.y) ? u_xlat0.xy : vs_TEXCOORD0.xy;
    u_xlat16_0.x = texture(_DissolveTex, u_xlat0.xy).x;
    u_xlat16_1.x = u_xlat16_0.x * 2.0 + -1.0;
    u_xlat5 = u_xlat16_1.x * vs_TEXCOORD1.z + vs_TEXCOORD0.x;
    u_xlat16_1.x = (u_xlatb10.y) ? u_xlat5 : u_xlat16_0.x;
    u_xlat16_6 = (-u_xlat16_1.x) + 1.0;
    u_xlatb0 = 0.0>=_InvertDissolveTex;
    u_xlat16_1.x = (u_xlatb0) ? u_xlat16_6 : u_xlat16_1.x;
    u_xlat16_6 = u_xlat16_1.x + _DissolveSmooth;
    u_xlat16_1.x = u_xlat16_1.x + (-_DissolveSmooth);
    u_xlat16_6 = (-u_xlat16_1.x) + u_xlat16_6;
    u_xlat16_6 = float(1.0) / u_xlat16_6;
    u_xlat16_11 = _DissolveSmooth * 2.0 + 1.0;
    u_xlat16_11 = vs_TEXCOORD1.x * u_xlat16_11 + (-_DissolveSmooth);
    u_xlat16_16 = (-u_xlat16_1.x) + u_xlat16_11;
    u_xlat16_16 = u_xlat16_6 * u_xlat16_16;
    u_xlat16_16 = clamp(u_xlat16_16, 0.0, 1.0);
    u_xlat16_2.x = u_xlat16_16 * -2.0 + 3.0;
    u_xlat16_16 = u_xlat16_16 * u_xlat16_16;
    u_xlat16_16 = u_xlat16_16 * u_xlat16_2.x;
    u_xlat16_2 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat16_3.xyz = (u_xlatb10.x) ? vec3(1.0, 1.0, 1.0) : u_xlat16_2.xyz;
    u_xlat16_3.w = (u_xlatb10.x) ? u_xlat16_2.x : u_xlat16_2.w;
    u_xlat16_0 = u_xlat16_3 * vs_COLOR0;
    u_xlat16_16 = u_xlat16_16 * u_xlat16_0.w;
    u_xlatb4 = 0.0<_DoubleDissolve;
    u_xlat16_3.x = (u_xlatb4) ? vs_TEXCOORD1.y : 0.0;
    u_xlat16_11 = u_xlat16_11 + (-u_xlat16_3.x);
    u_xlatb4 = 0.0<u_xlat16_3.x;
    u_xlat16_1.x = (-u_xlat16_1.x) + u_xlat16_11;
    u_xlat16_1.x = u_xlat16_6 * u_xlat16_1.x;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_6 = u_xlat16_1.x * -2.0 + 3.0;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_1.x;
    u_xlat16_1.x = (-u_xlat16_6) * u_xlat16_1.x + u_xlat16_16;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_1.x = (u_xlatb4) ? u_xlat16_1.x : u_xlat16_16;
    u_xlat4.xy = vs_TEXCOORD3.xy / vs_TEXCOORD3.ww;
    u_xlat4.x = texture(_CameraDepthTexture, u_xlat4.xy).x;
    u_xlat9 = _ZBufferParams.z * u_xlat4.x + _ZBufferParams.w;
    u_xlat4.x = u_xlat4.x * _ProjectionParams.z + _ProjectionParams.y;
    u_xlat9 = float(1.0) / u_xlat9;
    u_xlatb14 = unity_OrthoParams.w==1.0;
    u_xlat4.x = (u_xlatb14) ? u_xlat4.x : u_xlat9;
    u_xlat4.x = u_xlat4.x + (-_SoftParticlesFadeDistanceNear);
    u_xlat4.x = u_xlat4.x + (-vs_TEXCOORD3.z);
    u_xlat4.x = u_xlat4.x * _SoftParticlesFadeDistanceFar;
    u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
    u_xlat4.x = u_xlat16_1.x * u_xlat4.x;
    SV_Target0.w = min(u_xlat4.x, 1.0);
    u_xlat4.x = log2(_HdrMultiply);
    u_xlat4.x = u_xlat4.x * 0.416666657;
    u_xlat4.x = exp2(u_xlat4.x);
    u_xlat4.x = u_xlat4.x * 1.05499995 + -0.0549999997;
    u_xlat4.x = max(u_xlat4.x, 0.0);
    u_xlat16_1.xyz = u_xlat16_0.xyz * u_xlat4.xxx;
    u_xlatb4 = 0.0<_HdrMultiply;
    SV_Target0.xyz = (bool(u_xlatb4)) ? u_xlat16_1.xyz : u_xlat16_0.xyz;
#else
    u_xlat0 = log2(_HdrMultiply);
    u_xlat0 = u_xlat0 * 0.416666657;
    u_xlat0 = exp2(u_xlat0);
    u_xlat0 = u_xlat0 * 1.05499995 + -0.0549999997;
    u_xlat0 = max(u_xlat0, 0.0);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlatb3 = 0.0<_SingleChannel;
    u_xlat16_2.xyz = (bool(u_xlatb3)) ? vec3(1.0, 1.0, 1.0) : u_xlat16_1.xyz;
    u_xlat16_2.w = (u_xlatb3) ? u_xlat16_1.x : u_xlat16_1.w;
    u_xlat16_1 = u_xlat16_2 * vs_COLOR0;
    u_xlat16_2.xyz = vec3(u_xlat0) * u_xlat16_1.xyz;
    u_xlatb0 = 0.0<_HdrMultiply;
    SV_Target0.xyz = (bool(u_xlatb0)) ? u_xlat16_2.xyz : u_xlat16_1.xyz;
    SV_Target0.w = min(u_xlat16_1.w, 1.0);
#endif
    return;
}
#endif
			ENDGLSL
		}
		Pass
		{
			Name "BASE_URP"
			Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="Universal2D" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
			Blend [_SrcBlend] [_DstBlend], One One
			ZWrite [_ZWrite]
			Cull Off
			GLSLPROGRAM
#pragma multi_compile _ _CFXR_ADDITIVE
#pragma multi_compile _ _CFXR_DISSOLVE
#pragma multi_compile _ _FADING_ON
#ifdef VERTEX
#version 300 es
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec4 vs_TEXCOORD0;
#if defined(_CFXR_ADDITIVE)
out highp vec4 vs_TEXCOORD1;
#else
highp vec4 vs_TEXCOORD1;
#endif
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_TEXCOORD0 = in_TEXCOORD0.xyxy;
    vs_TEXCOORD1 = in_TEXCOORD1;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
#if defined(_CFXR_ADDITIVE)
uniform 	vec4 _Time;
#endif
uniform 	mediump float _SingleChannel;
#if defined(_CFXR_ADDITIVE)
uniform 	mediump float _UseDissolveOffsetUV;
uniform 	mediump float _InvertDissolveTex;
uniform 	mediump float _DoubleDissolve;
uniform 	mediump vec2 _DissolveScroll;
uniform 	mediump float _DissolveSmooth;
#endif
uniform 	mediump float _HdrMultiply;
#if defined(_CFXR_ADDITIVE)
uniform 	mediump vec4 _DissolveTex_ST;
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
#if defined(_CFXR_ADDITIVE)
UNITY_LOCATION(1) uniform mediump sampler2D _DissolveTex;
#endif
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
#if defined(_CFXR_ADDITIVE)
in highp  vec4 vs_TEXCOORD1;
#endif
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(_CFXR_ADDITIVE)
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
#else
float u_xlat0;
#endif
bool u_xlatb0;
#if defined(_CFXR_ADDITIVE)
mediump vec3 u_xlat16_1;
#else
mediump vec4 u_xlat16_1;
#endif
mediump vec4 u_xlat16_2;
#if defined(_CFXR_ADDITIVE)
mediump vec4 u_xlat16_3;
float u_xlat4;
bool u_xlatb4;
float u_xlat5;
mediump float u_xlat16_6;
vec2 u_xlat10;
bvec2 u_xlatb10;
mediump float u_xlat16_11;
mediump float u_xlat16_16;
#else
bool u_xlatb3;
#endif
void main()
{
#if defined(_CFXR_ADDITIVE)
    u_xlat0.xy = _Time.yy * vec2(_DissolveScroll.x, _DissolveScroll.y);
    u_xlat0.xy = fract(u_xlat0.xy);
    u_xlat10.xy = vs_TEXCOORD0.xy * _DissolveTex_ST.xy + _DissolveTex_ST.zw;
    u_xlat0.xy = u_xlat0.xy + u_xlat10.xy;
    u_xlatb10.xy = lessThan(vec4(0.0, 0.0, 0.0, 0.0), vec4(_SingleChannel, _UseDissolveOffsetUV, _SingleChannel, _UseDissolveOffsetUV)).xy;
    u_xlat0.xy = (u_xlatb10.y) ? u_xlat0.xy : vs_TEXCOORD0.xy;
    u_xlat16_0.x = texture(_DissolveTex, u_xlat0.xy).x;
    u_xlat16_1.x = u_xlat16_0.x * 2.0 + -1.0;
    u_xlat5 = u_xlat16_1.x * vs_TEXCOORD1.z + vs_TEXCOORD0.x;
    u_xlat16_1.x = (u_xlatb10.y) ? u_xlat5 : u_xlat16_0.x;
    u_xlat16_6 = (-u_xlat16_1.x) + 1.0;
    u_xlatb0 = 0.0>=_InvertDissolveTex;
    u_xlat16_1.x = (u_xlatb0) ? u_xlat16_6 : u_xlat16_1.x;
    u_xlat16_6 = u_xlat16_1.x + _DissolveSmooth;
    u_xlat16_1.x = u_xlat16_1.x + (-_DissolveSmooth);
    u_xlat16_6 = (-u_xlat16_1.x) + u_xlat16_6;
    u_xlat16_6 = float(1.0) / u_xlat16_6;
    u_xlat16_11 = _DissolveSmooth * 2.0 + 1.0;
    u_xlat16_11 = vs_TEXCOORD1.x * u_xlat16_11 + (-_DissolveSmooth);
    u_xlat16_16 = (-u_xlat16_1.x) + u_xlat16_11;
    u_xlat16_16 = u_xlat16_6 * u_xlat16_16;
    u_xlat16_16 = clamp(u_xlat16_16, 0.0, 1.0);
    u_xlat16_2.x = u_xlat16_16 * -2.0 + 3.0;
    u_xlat16_16 = u_xlat16_16 * u_xlat16_16;
    u_xlat16_16 = u_xlat16_16 * u_xlat16_2.x;
    u_xlat16_2 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat16_3.xyz = (u_xlatb10.x) ? vec3(1.0, 1.0, 1.0) : u_xlat16_2.xyz;
    u_xlat16_3.w = (u_xlatb10.x) ? u_xlat16_2.x : u_xlat16_2.w;
    u_xlat16_0 = u_xlat16_3 * vs_COLOR0;
    u_xlat16_16 = u_xlat16_16 * u_xlat16_0.w;
    u_xlatb4 = 0.0<_DoubleDissolve;
    u_xlat16_3.x = (u_xlatb4) ? vs_TEXCOORD1.y : 0.0;
    u_xlat16_11 = u_xlat16_11 + (-u_xlat16_3.x);
    u_xlatb4 = 0.0<u_xlat16_3.x;
    u_xlat16_1.x = (-u_xlat16_1.x) + u_xlat16_11;
    u_xlat16_1.x = u_xlat16_6 * u_xlat16_1.x;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_6 = u_xlat16_1.x * -2.0 + 3.0;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_1.x;
    u_xlat16_1.x = (-u_xlat16_6) * u_xlat16_1.x + u_xlat16_16;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_1.x = (u_xlatb4) ? u_xlat16_1.x : u_xlat16_16;
    SV_Target0.w = min(u_xlat16_1.x, 1.0);
    u_xlat4 = log2(_HdrMultiply);
    u_xlat4 = u_xlat4 * 0.416666657;
    u_xlat4 = exp2(u_xlat4);
    u_xlat4 = u_xlat4 * 1.05499995 + -0.0549999997;
    u_xlat4 = max(u_xlat4, 0.0);
    u_xlat16_1.xyz = u_xlat16_0.xyz * vec3(u_xlat4);
    u_xlatb4 = 0.0<_HdrMultiply;
    SV_Target0.xyz = (bool(u_xlatb4)) ? u_xlat16_1.xyz : u_xlat16_0.xyz;
#else
    u_xlat0 = log2(_HdrMultiply);
    u_xlat0 = u_xlat0 * 0.416666657;
    u_xlat0 = exp2(u_xlat0);
    u_xlat0 = u_xlat0 * 1.05499995 + -0.0549999997;
    u_xlat0 = max(u_xlat0, 0.0);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlatb3 = 0.0<_SingleChannel;
    u_xlat16_2.xyz = (bool(u_xlatb3)) ? vec3(1.0, 1.0, 1.0) : u_xlat16_1.xyz;
    u_xlat16_2.w = (u_xlatb3) ? u_xlat16_1.x : u_xlat16_1.w;
    u_xlat16_1 = u_xlat16_2 * vs_COLOR0;
    u_xlat16_2.xyz = vec3(u_xlat0) * u_xlat16_1.xyz;
    u_xlatb0 = 0.0<_HdrMultiply;
    SV_Target0.xyz = (bool(u_xlatb0)) ? u_xlat16_2.xyz : u_xlat16_1.xyz;
    SV_Target0.w = min(u_xlat16_1.w, 1.0);
#endif
    return;
}
#endif
			ENDGLSL
		}
	}
}
