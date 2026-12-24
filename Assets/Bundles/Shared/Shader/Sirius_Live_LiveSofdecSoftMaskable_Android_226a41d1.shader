// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Sirius/Live/LiveSofdecSoftMaskable_Android"
{
	Properties
	{
		_MainTex("Texture", 2D) = "white" {}
		[HideInInspector] _MovieTexture_ST("MovieTexture_ST", Vector) = (1, 1, 0, 0)
		[HideInInspector] _MovieChromaTexture_ST("MovieChromaTexture_ST", Vector) = (1, 1, 0, 0)
		[HideInInspector] _MovieAlphaTexture_ST("MovieAlphaTexture_ST", Vector) = (1, 1, 0, 0)
		[HideInInspector] _TextureY("TextureY", 2D) = "white" {}
		[HideInInspector] _TextureU("TextureU", 2D) = "white" {}
		[HideInInspector] _TextureV("TextureV", 2D) = "white" {}
		[HideInInspector] _TextureUV("TextureUV", 2D) = "white" {}
		[HideInInspector] _TextureA("TextureA", 2D) = "white" {}
		[HideInInspector] _CullMode("CullMode", Float) = 2
		[HideInInspector] _ZWriteMode("ZWriteMode", Float) = 1
		[PerRendererData] _SoftMask("Mask", 2D) = "white" {}
	}
	SubShader
	{
		Tags { "PreviewType"="Plane" "QUEUE"="Transparent" }
		Pass
		{
			Tags { "PreviewType"="Plane" "QUEUE"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZTest [unity_GUIZTestMode]
			ZWrite [_ZWriteMode]
			Cull [_CullMode]
			GLSLPROGRAM
#pragma multi_compile _ CRI_ALPHA_MOVIE
#pragma multi_compile _ CRI_APPLY_TARGET_ALPHA
#pragma multi_compile _ CRI_LINEAR_COLORSPACE
#pragma multi_compile _ CRI_UV_FORMAT
#pragma multi_compile _ SOFTMASK_SIMPLE SOFTMASK_SLICED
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
#if defined(SOFTMASK_SIMPLE)
uniform 	vec4 hlslcc_mtx4x4_SoftMask_WorldToMask[4];
#else
#if defined(SOFTMASK_SLICED)
uniform 	vec4 hlslcc_mtx4x4_SoftMask_WorldToMask[4];
#endif
#endif
uniform 	vec4 _MainTex_ST;
uniform 	vec4 _MovieTexture_ST;
uniform 	vec4 _MovieChromaTexture_ST;
#if defined(CRI_ALPHA_MOVIE)
uniform 	vec4 _MovieAlphaTexture_ST;
#endif
in highp vec4 in_POSITION0;
in mediump vec2 in_TEXCOORD0;
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 in_COLOR0;
#endif
out mediump vec2 vs_TEXCOORD0;
mediump  vec4 phase0_Output0_1;
out mediump vec2 vs_TEXCOORD1;
#if defined(CRI_ALPHA_MOVIE)
out mediump vec2 vs_TEXCOORD2;
#endif
#if defined(CRI_APPLY_TARGET_ALPHA)
out highp vec4 vs_COLOR0;
#endif
#if defined(SOFTMASK_SIMPLE)
out highp vec4 vs_TEXCOORD3;
#else
#if defined(SOFTMASK_SLICED)
out highp vec4 vs_TEXCOORD3;
#endif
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
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
#if defined(CRI_ALPHA_MOVIE)
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD2.xy = u_xlat0.xy;
#endif
    phase0_Output0_1 = u_xlat1;
#if defined(CRI_APPLY_TARGET_ALPHA)
    vs_COLOR0 = in_COLOR0;
#endif
#if defined(SOFTMASK_SIMPLE)
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4_SoftMask_WorldToMask[1];
    u_xlat0 = hlslcc_mtx4x4_SoftMask_WorldToMask[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4_SoftMask_WorldToMask[2] * in_POSITION0.zzzz + u_xlat0;
    vs_TEXCOORD3 = hlslcc_mtx4x4_SoftMask_WorldToMask[3] * in_POSITION0.wwww + u_xlat0;
#else
#if defined(SOFTMASK_SLICED)
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4_SoftMask_WorldToMask[1];
    u_xlat0 = hlslcc_mtx4x4_SoftMask_WorldToMask[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4_SoftMask_WorldToMask[2] * in_POSITION0.zzzz + u_xlat0;
    vs_TEXCOORD3 = hlslcc_mtx4x4_SoftMask_WorldToMask[3] * in_POSITION0.wwww + u_xlat0;
#endif
#endif
vs_TEXCOORD0 = phase0_Output0_1.xy;
vs_TEXCOORD1 = phase0_Output0_1.zw;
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
#if defined(SOFTMASK_SIMPLE)
uniform 	vec4 _SoftMask_Rect;
uniform 	vec4 _SoftMask_UVRect;
uniform 	vec4 _SoftMask_ChannelWeights;
uniform 	int _SoftMask_InvertMask;
uniform 	int _SoftMask_InvertOutsides;
#else
#if defined(SOFTMASK_SLICED)
uniform 	vec4 _SoftMask_Rect;
uniform 	vec4 _SoftMask_UVRect;
uniform 	vec4 _SoftMask_ChannelWeights;
uniform 	vec4 _SoftMask_BorderRect;
uniform 	vec4 _SoftMask_UVBorderRect;
uniform 	int _SoftMask_InvertMask;
uniform 	int _SoftMask_InvertOutsides;
#endif
#endif
uniform 	mediump float _Transparency;
UNITY_LOCATION(0) uniform mediump sampler2D _TextureY;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureA;
#if defined(SOFTMASK_SIMPLE)
UNITY_LOCATION(3) uniform mediump sampler2D _SoftMask;
#else
#if defined(SOFTMASK_SLICED)
UNITY_LOCATION(3) uniform mediump sampler2D _SoftMask;
#endif
#endif
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
UNITY_LOCATION(3) uniform mediump sampler2D _TextureA;
#if defined(SOFTMASK_SIMPLE)
UNITY_LOCATION(4) uniform mediump sampler2D _SoftMask;
#else
#if defined(SOFTMASK_SLICED)
UNITY_LOCATION(4) uniform mediump sampler2D _SoftMask;
#endif
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
#if defined(SOFTMASK_SIMPLE)
UNITY_LOCATION(2) uniform mediump sampler2D _SoftMask;
#else
#if defined(SOFTMASK_SLICED)
UNITY_LOCATION(2) uniform mediump sampler2D _SoftMask;
#endif
#endif
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
#if defined(SOFTMASK_SIMPLE)
UNITY_LOCATION(3) uniform mediump sampler2D _SoftMask;
#else
#if defined(SOFTMASK_SLICED)
UNITY_LOCATION(3) uniform mediump sampler2D _SoftMask;
#endif
#endif
#endif
#endif
in mediump  vec2 vs_TEXCOORD0;
in mediump  vec2 vs_TEXCOORD1;
#if defined(CRI_ALPHA_MOVIE)
in mediump  vec2 vs_TEXCOORD2;
#endif
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp  vec4 vs_COLOR0;
#endif
#if defined(SOFTMASK_SIMPLE)
in highp  vec4 vs_TEXCOORD3;
#else
#if defined(SOFTMASK_SLICED)
in highp  vec4 vs_TEXCOORD3;
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
bvec2 u_xlatb1;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
mediump float u_xlat16_4;
vec2 u_xlat8;
bvec2 u_xlatb8;
#else
#if defined(SOFTMASK_SLICED)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
bvec4 u_xlatb0;
vec4 u_xlat1;
bvec2 u_xlatb1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec2 u_xlat6;
mediump float u_xlat16_6;
vec2 u_xlat12;
bvec2 u_xlatb12;
vec2 u_xlat13;
#else
float u_xlat0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
bvec2 u_xlatb1;
mediump vec3 u_xlat16_2;
vec2 u_xlat3;
mediump float u_xlat16_3;
vec2 u_xlat6;
bvec2 u_xlatb6;
#else
#if defined(SOFTMASK_SLICED)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
bvec4 u_xlatb0;
vec4 u_xlat1;
bvec2 u_xlatb1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
mediump float u_xlat16_5;
vec2 u_xlat10;
bvec2 u_xlatb10;
vec2 u_xlat11;
#else
float u_xlat0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
bvec2 u_xlatb1;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
mediump float u_xlat16_4;
vec2 u_xlat8;
bvec2 u_xlatb8;
#else
#if defined(SOFTMASK_SLICED)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
bvec4 u_xlatb0;
vec4 u_xlat1;
bvec2 u_xlatb1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec2 u_xlat6;
mediump float u_xlat16_6;
vec2 u_xlat12;
bvec2 u_xlatb12;
vec2 u_xlat13;
#else
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
bvec2 u_xlatb1;
mediump vec3 u_xlat16_2;
vec2 u_xlat3;
mediump float u_xlat16_3;
vec2 u_xlat6;
bvec2 u_xlatb6;
#else
#if defined(SOFTMASK_SLICED)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
bvec4 u_xlatb0;
vec4 u_xlat1;
bvec2 u_xlatb1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
mediump float u_xlat16_5;
vec2 u_xlat10;
bvec2 u_xlatb10;
vec2 u_xlat11;
#else
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
bvec2 u_xlatb1;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
vec2 u_xlat8;
bvec2 u_xlatb8;
#else
#if defined(SOFTMASK_SLICED)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
bvec4 u_xlatb0;
vec4 u_xlat1;
bvec2 u_xlatb1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec2 u_xlat6;
vec2 u_xlat12;
bvec2 u_xlatb12;
vec2 u_xlat13;
#else
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
bvec2 u_xlatb1;
mediump vec3 u_xlat16_2;
vec2 u_xlat3;
vec2 u_xlat6;
bvec2 u_xlatb6;
#else
#if defined(SOFTMASK_SLICED)
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
bvec4 u_xlatb0;
vec4 u_xlat1;
bvec2 u_xlatb1;
vec4 u_xlat2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
vec2 u_xlat10;
bvec2 u_xlatb10;
vec2 u_xlat11;
#else
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
#endif
#endif
#endif
#endif
void main()
{
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat8.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat8.xy;
    u_xlatb8.xy = notEqual(u_xlat8.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb8.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb8.y ? u_xlat0.y : 0.0;
;
    u_xlat8.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat8.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat4.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat4.x : u_xlat0.x;
    u_xlat4.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat4.y + u_xlat0.x;
    u_xlatb8.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat8.x = u_xlatb8.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb8.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat8.xy = u_xlat8.xy * u_xlat1.xy;
    u_xlat8.x = u_xlat8.y * u_xlat8.x;
    u_xlat0.x = u_xlat8.x * u_xlat0.x + u_xlat4.x;
    u_xlat16_4 = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat4.x = u_xlat16_4 * vs_COLOR0.w;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat16_2.x = u_xlat4.x * u_xlat16_2.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat12.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat13.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat13.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat13.xy;
    u_xlat12.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat12.xy;
    u_xlat12.xy = (-u_xlat13.xy) + u_xlat12.xy;
    u_xlat13.xy = (-u_xlat13.xy) + vs_TEXCOORD3.xy;
    u_xlat13.xy = u_xlat13.xy / u_xlat12.xy;
    u_xlatb12.xy = notEqual(u_xlat12.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat12.x = u_xlatb12.x ? u_xlat13.x : 0.0;
    u_xlat12.y = u_xlatb12.y ? u_xlat13.y : 0.0;
;
    u_xlat13.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat13.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat12.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat6.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat6.x : u_xlat0.x;
    u_xlat6.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat6.y + u_xlat0.x;
    u_xlatb12.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat12.x = u_xlatb12.x ? float(1.0) : 0.0;
    u_xlat12.y = u_xlatb12.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat12.xy = u_xlat12.xy * u_xlat1.xy;
    u_xlat12.x = u_xlat12.y * u_xlat12.x;
    u_xlat0.x = u_xlat12.x * u_xlat0.x + u_xlat6.x;
    u_xlat16_6 = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat6.x = u_xlat16_6 * vs_COLOR0.w;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat16_4.x = u_xlat6.x * u_xlat16_4.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat6.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat6.xy;
    u_xlatb6.xy = notEqual(u_xlat6.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb6.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb6.y ? u_xlat0.y : 0.0;
;
    u_xlat6.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat6.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat3.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat3.x : u_xlat0.x;
    u_xlat3.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat3.y + u_xlat0.x;
    u_xlatb6.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat6.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat6.y = u_xlatb6.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat6.xy = u_xlat6.xy * u_xlat1.xy;
    u_xlat6.x = u_xlat6.y * u_xlat6.x;
    u_xlat0.x = u_xlat6.x * u_xlat0.x + u_xlat3.x;
    u_xlat16_3 = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat3.x = u_xlat16_3 * vs_COLOR0.w;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat16_2.x = u_xlat3.x * u_xlat16_2.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat10.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat11.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat11.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat10.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat10.xy;
    u_xlat10.xy = (-u_xlat11.xy) + u_xlat10.xy;
    u_xlat11.xy = (-u_xlat11.xy) + vs_TEXCOORD3.xy;
    u_xlat11.xy = u_xlat11.xy / u_xlat10.xy;
    u_xlatb10.xy = notEqual(u_xlat10.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat10.x = u_xlatb10.x ? u_xlat11.x : 0.0;
    u_xlat10.y = u_xlatb10.y ? u_xlat11.y : 0.0;
;
    u_xlat11.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat10.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat5.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat5.x : u_xlat0.x;
    u_xlat5.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat5.y + u_xlat0.x;
    u_xlatb10.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat10.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb10.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat10.xy = u_xlat10.xy * u_xlat1.xy;
    u_xlat10.x = u_xlat10.y * u_xlat10.x;
    u_xlat0.x = u_xlat10.x * u_xlat0.x + u_xlat5.x;
    u_xlat16_5 = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat5.x = u_xlat16_5 * vs_COLOR0.w;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat16_4.x = u_xlat5.x * u_xlat16_4.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
#else
    u_xlat16_0.x = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat0 = u_xlat16_0.x * vs_COLOR0.w;
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat0 * u_xlat16_1.x;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat8.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat8.xy;
    u_xlatb8.xy = notEqual(u_xlat8.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb8.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb8.y ? u_xlat0.y : 0.0;
;
    u_xlat8.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat8.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat4.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat4.x : u_xlat0.x;
    u_xlat4.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat4.y + u_xlat0.x;
    u_xlatb8.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat8.x = u_xlatb8.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb8.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat8.xy = u_xlat8.xy * u_xlat1.xy;
    u_xlat8.x = u_xlat8.y * u_xlat8.x;
    u_xlat0.x = u_xlat8.x * u_xlat0.x + u_xlat4.x;
    u_xlat16_4 = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat16_2.x = u_xlat16_4 * u_xlat16_2.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat12.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat13.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat13.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat13.xy;
    u_xlat12.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat12.xy;
    u_xlat12.xy = (-u_xlat13.xy) + u_xlat12.xy;
    u_xlat13.xy = (-u_xlat13.xy) + vs_TEXCOORD3.xy;
    u_xlat13.xy = u_xlat13.xy / u_xlat12.xy;
    u_xlatb12.xy = notEqual(u_xlat12.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat12.x = u_xlatb12.x ? u_xlat13.x : 0.0;
    u_xlat12.y = u_xlatb12.y ? u_xlat13.y : 0.0;
;
    u_xlat13.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat13.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat12.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat6.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat6.x : u_xlat0.x;
    u_xlat6.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat6.y + u_xlat0.x;
    u_xlatb12.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat12.x = u_xlatb12.x ? float(1.0) : 0.0;
    u_xlat12.y = u_xlatb12.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat12.xy = u_xlat12.xy * u_xlat1.xy;
    u_xlat12.x = u_xlat12.y * u_xlat12.x;
    u_xlat0.x = u_xlat12.x * u_xlat0.x + u_xlat6.x;
    u_xlat16_6 = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat16_4.x = u_xlat16_6 * u_xlat16_4.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat6.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat6.xy;
    u_xlatb6.xy = notEqual(u_xlat6.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb6.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb6.y ? u_xlat0.y : 0.0;
;
    u_xlat6.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat6.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat3.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat3.x : u_xlat0.x;
    u_xlat3.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat3.y + u_xlat0.x;
    u_xlatb6.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat6.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat6.y = u_xlatb6.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat6.xy = u_xlat6.xy * u_xlat1.xy;
    u_xlat6.x = u_xlat6.y * u_xlat6.x;
    u_xlat0.x = u_xlat6.x * u_xlat0.x + u_xlat3.x;
    u_xlat16_3 = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat16_2.x = u_xlat16_3 * u_xlat16_2.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat10.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat11.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat11.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat10.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat10.xy;
    u_xlat10.xy = (-u_xlat11.xy) + u_xlat10.xy;
    u_xlat11.xy = (-u_xlat11.xy) + vs_TEXCOORD3.xy;
    u_xlat11.xy = u_xlat11.xy / u_xlat10.xy;
    u_xlatb10.xy = notEqual(u_xlat10.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat10.x = u_xlatb10.x ? u_xlat11.x : 0.0;
    u_xlat10.y = u_xlatb10.y ? u_xlat11.y : 0.0;
;
    u_xlat11.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat10.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat5.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat5.x : u_xlat0.x;
    u_xlat5.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat5.y + u_xlat0.x;
    u_xlatb10.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat10.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb10.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat10.xy = u_xlat10.xy * u_xlat1.xy;
    u_xlat10.x = u_xlat10.y * u_xlat10.x;
    u_xlat0.x = u_xlat10.x * u_xlat0.x + u_xlat5.x;
    u_xlat16_5 = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat16_4.x = u_xlat16_5 * u_xlat16_4.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
#else
    u_xlat16_0.x = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0.x * u_xlat16_1.x;
#endif
#endif
#endif
#endif
    u_xlat16_0.x = texture(_TextureY, vs_TEXCOORD0.xy).x;
#if defined(CRI_UV_FORMAT)
    u_xlat16_0.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xw;
#else
    u_xlat16_0.y = texture(_TextureU, vs_TEXCOORD1.xy).x;
    u_xlat16_0.z = texture(_TextureV, vs_TEXCOORD1.xy).x;
#endif
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_3.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    u_xlat16_3.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    u_xlat16_3.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
    u_xlat16_2.xyz = max(u_xlat16_3.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_2.xyz = log2(u_xlat16_2.xyz);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_2.xyz);
#else
#if defined(SOFTMASK_SLICED)
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_5.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    u_xlat16_5.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    u_xlat16_5.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
    u_xlat16_4.xyz = max(u_xlat16_5.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_4.xyz = log2(u_xlat16_4.xyz);
    u_xlat16_4.xyz = u_xlat16_4.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_4.xyz);
#else
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_2.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    u_xlat16_2.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    u_xlat16_2.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
    u_xlat16_1.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
    u_xlat16_0.x = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat0 = u_xlat16_0.x * vs_COLOR0.w;
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat0 * u_xlat16_1.x;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
#else
#if defined(SOFTMASK_SLICED)
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
#else
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_3.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    u_xlat16_3.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    u_xlat16_3.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
    u_xlat16_2.xyz = max(u_xlat16_3.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_2.xyz = log2(u_xlat16_2.xyz);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_2.xyz);
#else
#if defined(SOFTMASK_SLICED)
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_5.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    u_xlat16_5.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    u_xlat16_5.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
    u_xlat16_4.xyz = max(u_xlat16_5.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_4.xyz = log2(u_xlat16_4.xyz);
    u_xlat16_4.xyz = u_xlat16_4.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_4.xyz);
#else
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_2.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    u_xlat16_2.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    u_xlat16_2.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
    u_xlat16_1.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
    u_xlat16_0.x = texture(_TextureA, vs_TEXCOORD2.xy).x;
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0.x * u_xlat16_1.x;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
#else
#if defined(SOFTMASK_SLICED)
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
#else
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat8.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat8.xy;
    u_xlatb8.xy = notEqual(u_xlat8.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb8.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb8.y ? u_xlat0.y : 0.0;
;
    u_xlat8.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat8.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat4.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat4.x : u_xlat0.x;
    u_xlat4.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat4.y + u_xlat0.x;
    u_xlatb8.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat8.x = u_xlatb8.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb8.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat8.xy = u_xlat8.xy * u_xlat1.xy;
    u_xlat8.x = u_xlat8.y * u_xlat8.x;
    u_xlat0.x = u_xlat8.x * u_xlat0.x + u_xlat4.x;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat16_2.x = u_xlat16_2.x * vs_COLOR0.w;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat12.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat13.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat13.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat13.xy;
    u_xlat12.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat12.xy;
    u_xlat12.xy = (-u_xlat13.xy) + u_xlat12.xy;
    u_xlat13.xy = (-u_xlat13.xy) + vs_TEXCOORD3.xy;
    u_xlat13.xy = u_xlat13.xy / u_xlat12.xy;
    u_xlatb12.xy = notEqual(u_xlat12.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat12.x = u_xlatb12.x ? u_xlat13.x : 0.0;
    u_xlat12.y = u_xlatb12.y ? u_xlat13.y : 0.0;
;
    u_xlat13.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat13.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat12.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat6.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat6.x : u_xlat0.x;
    u_xlat6.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat6.y + u_xlat0.x;
    u_xlatb12.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat12.x = u_xlatb12.x ? float(1.0) : 0.0;
    u_xlat12.y = u_xlatb12.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat12.xy = u_xlat12.xy * u_xlat1.xy;
    u_xlat12.x = u_xlat12.y * u_xlat12.x;
    u_xlat0.x = u_xlat12.x * u_xlat0.x + u_xlat6.x;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat16_4.x = u_xlat16_4.x * vs_COLOR0.w;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
#endif
#endif
    u_xlat16_0.x = texture(_TextureY, vs_TEXCOORD0.xy).x;
#if defined(CRI_UV_FORMAT)
    u_xlat16_0.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xw;
#else
    u_xlat16_0.y = texture(_TextureU, vs_TEXCOORD1.xy).x;
    u_xlat16_0.z = texture(_TextureV, vs_TEXCOORD1.xy).x;
#endif
#if defined(SOFTMASK_SIMPLE)
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_3.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    u_xlat16_3.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    u_xlat16_3.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
    u_xlat16_2.xyz = max(u_xlat16_3.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_2.xyz = log2(u_xlat16_2.xyz);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_2.xyz);
#else
#if defined(SOFTMASK_SLICED)
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_5.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    u_xlat16_5.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    u_xlat16_5.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
    u_xlat16_4.xyz = max(u_xlat16_5.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_4.xyz = log2(u_xlat16_4.xyz);
    u_xlat16_4.xyz = u_xlat16_4.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_4.xyz);
#else
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_2.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    u_xlat16_2.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    u_xlat16_2.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
    u_xlat16_1.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * vs_COLOR0.w;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat6.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat6.xy;
    u_xlatb6.xy = notEqual(u_xlat6.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb6.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb6.y ? u_xlat0.y : 0.0;
;
    u_xlat6.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat6.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat3.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat3.x : u_xlat0.x;
    u_xlat3.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat3.y + u_xlat0.x;
    u_xlatb6.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat6.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat6.y = u_xlatb6.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat6.xy = u_xlat6.xy * u_xlat1.xy;
    u_xlat6.x = u_xlat6.y * u_xlat6.x;
    u_xlat0.x = u_xlat6.x * u_xlat0.x + u_xlat3.x;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat16_2.x = u_xlat16_2.x * vs_COLOR0.w;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
    u_xlat16_0.x = texture(_TextureY, vs_TEXCOORD0.xy).x;
    u_xlat16_0.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xw;
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat10.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat11.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat11.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat10.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat10.xy;
    u_xlat10.xy = (-u_xlat11.xy) + u_xlat10.xy;
    u_xlat11.xy = (-u_xlat11.xy) + vs_TEXCOORD3.xy;
    u_xlat11.xy = u_xlat11.xy / u_xlat10.xy;
    u_xlatb10.xy = notEqual(u_xlat10.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat10.x = u_xlatb10.x ? u_xlat11.x : 0.0;
    u_xlat10.y = u_xlatb10.y ? u_xlat11.y : 0.0;
;
    u_xlat11.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat10.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat5.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat5.x : u_xlat0.x;
    u_xlat5.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat5.y + u_xlat0.x;
    u_xlatb10.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat10.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb10.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat10.xy = u_xlat10.xy * u_xlat1.xy;
    u_xlat10.x = u_xlat10.y * u_xlat10.x;
    u_xlat0.x = u_xlat10.x * u_xlat0.x + u_xlat5.x;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat16_4.x = u_xlat16_4.x * vs_COLOR0.w;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
    u_xlat16_0.x = texture(_TextureY, vs_TEXCOORD0.xy).x;
    u_xlat16_0.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xw;
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
#else
    u_xlat16_0.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0.x * vs_COLOR0.w;
    u_xlat16_1.x = texture(_TextureY, vs_TEXCOORD0.xy).x;
    u_xlat16_1.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xw;
    u_xlat16_0.xyz = u_xlat16_1.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_0.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_0.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_0.xy);
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat6.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat6.xy;
    u_xlatb6.xy = notEqual(u_xlat6.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb6.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb6.y ? u_xlat0.y : 0.0;
;
    u_xlat6.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat6.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat3.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat3.x : u_xlat0.x;
    u_xlat3.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat3.y + u_xlat0.x;
    u_xlatb6.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat6.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat6.y = u_xlatb6.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat6.xy = u_xlat6.xy * u_xlat1.xy;
    u_xlat6.x = u_xlat6.y * u_xlat6.x;
    u_xlat0.x = u_xlat6.x * u_xlat0.x + u_xlat3.x;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat16_2.x = u_xlat16_2.x * vs_COLOR0.w;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat10.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat11.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat11.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat10.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat10.xy;
    u_xlat10.xy = (-u_xlat11.xy) + u_xlat10.xy;
    u_xlat11.xy = (-u_xlat11.xy) + vs_TEXCOORD3.xy;
    u_xlat11.xy = u_xlat11.xy / u_xlat10.xy;
    u_xlatb10.xy = notEqual(u_xlat10.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat10.x = u_xlatb10.x ? u_xlat11.x : 0.0;
    u_xlat10.y = u_xlatb10.y ? u_xlat11.y : 0.0;
;
    u_xlat11.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat10.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat5.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat5.x : u_xlat0.x;
    u_xlat5.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat5.y + u_xlat0.x;
    u_xlatb10.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat10.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb10.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat10.xy = u_xlat10.xy * u_xlat1.xy;
    u_xlat10.x = u_xlat10.y * u_xlat10.x;
    u_xlat0.x = u_xlat10.x * u_xlat0.x + u_xlat5.x;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat16_4.x = u_xlat16_4.x * vs_COLOR0.w;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
#endif
#endif
    u_xlat16_0.x = texture(_TextureY, vs_TEXCOORD0.xy).x;
    u_xlat16_0.y = texture(_TextureU, vs_TEXCOORD1.xy).x;
    u_xlat16_0.z = texture(_TextureV, vs_TEXCOORD1.xy).x;
#if defined(SOFTMASK_SIMPLE)
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
#else
#if defined(SOFTMASK_SLICED)
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
#else
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * vs_COLOR0.w;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat8.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat8.xy;
    u_xlatb8.xy = notEqual(u_xlat8.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb8.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb8.y ? u_xlat0.y : 0.0;
;
    u_xlat8.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat8.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat4.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat4.x : u_xlat0.x;
    u_xlat4.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat4.y + u_xlat0.x;
    u_xlatb8.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat8.x = u_xlatb8.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb8.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat8.xy = u_xlat8.xy * u_xlat1.xy;
    u_xlat8.x = u_xlat8.y * u_xlat8.x;
    u_xlat0.x = u_xlat8.x * u_xlat0.x + u_xlat4.x;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat12.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat13.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat13.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat13.xy;
    u_xlat12.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat12.xy;
    u_xlat12.xy = (-u_xlat13.xy) + u_xlat12.xy;
    u_xlat13.xy = (-u_xlat13.xy) + vs_TEXCOORD3.xy;
    u_xlat13.xy = u_xlat13.xy / u_xlat12.xy;
    u_xlatb12.xy = notEqual(u_xlat12.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat12.x = u_xlatb12.x ? u_xlat13.x : 0.0;
    u_xlat12.y = u_xlatb12.y ? u_xlat13.y : 0.0;
;
    u_xlat13.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat13.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat12.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat6.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat6.x : u_xlat0.x;
    u_xlat6.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat6.y + u_xlat0.x;
    u_xlatb12.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat12.x = u_xlatb12.x ? float(1.0) : 0.0;
    u_xlat12.y = u_xlatb12.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat12.xy = u_xlat12.xy * u_xlat1.xy;
    u_xlat12.x = u_xlat12.y * u_xlat12.x;
    u_xlat0.x = u_xlat12.x * u_xlat0.x + u_xlat6.x;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
    u_xlat0.xy = vs_TEXCOORD3.xy + (-_SoftMask_Rect.xy);
    u_xlat6.xy = (-_SoftMask_Rect.xy) + _SoftMask_Rect.zw;
    u_xlat0.xy = u_xlat0.xy / u_xlat6.xy;
    u_xlatb6.xy = notEqual(u_xlat6.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat0.x = u_xlatb6.x ? u_xlat0.x : 0.0;
    u_xlat0.y = u_xlatb6.y ? u_xlat0.y : 0.0;
;
    u_xlat6.xy = (-_SoftMask_UVRect.xy) + _SoftMask_UVRect.zw;
    u_xlat0.xy = u_xlat0.xy * u_xlat6.xy + _SoftMask_UVRect.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat3.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat3.x : u_xlat0.x;
    u_xlat3.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat3.y + u_xlat0.x;
    u_xlatb6.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat6.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat6.y = u_xlatb6.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat6.xy = u_xlat6.xy * u_xlat1.xy;
    u_xlat6.x = u_xlat6.y * u_xlat6.x;
    u_xlat0.x = u_xlat6.x * u_xlat0.x + u_xlat3.x;
    u_xlat16_2.x = (-_Transparency) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat16_2.x;
    SV_Target0.w = u_xlat0.x;
#else
#if defined(SOFTMASK_SLICED)
    u_xlatb0 = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_BorderRect);
    u_xlat1.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat2.x = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.y = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat2.z = (u_xlatb0.z) ? float(0.0) : u_xlat1.x;
    u_xlat2.w = (u_xlatb0.w) ? float(0.0) : u_xlat1.y;
    u_xlat1.xy = u_xlat1.zw * u_xlat1.xy;
    u_xlati0.xy = ivec2(uvec2((uint(u_xlatb0.x) * 0xffffffffu) | (uint(u_xlatb0.z) * 0xffffffffu), (uint(u_xlatb0.y) * 0xffffffffu) | (uint(u_xlatb0.w) * 0xffffffffu)));
    u_xlat0.x = (u_xlati0.x != 0) ? float(0.0) : float(1.0);
    u_xlat0.y = (u_xlati0.y != 0) ? float(0.0) : float(1.0);
    u_xlat3 = u_xlat2.zwzw * _SoftMask_BorderRect;
    u_xlat2 = u_xlat2 * _SoftMask_UVBorderRect;
    u_xlat10.xy = _SoftMask_BorderRect.xy * u_xlat0.xy + u_xlat3.zw;
    u_xlat11.xy = _SoftMask_Rect.xy * u_xlat0.xy + u_xlat3.xy;
    u_xlat11.xy = _SoftMask_BorderRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat10.xy = _SoftMask_Rect.zw * u_xlat1.xy + u_xlat10.xy;
    u_xlat10.xy = (-u_xlat11.xy) + u_xlat10.xy;
    u_xlat11.xy = (-u_xlat11.xy) + vs_TEXCOORD3.xy;
    u_xlat11.xy = u_xlat11.xy / u_xlat10.xy;
    u_xlatb10.xy = notEqual(u_xlat10.xyxy, vec4(0.0, 0.0, 0.0, 0.0)).xy;
    u_xlat10.x = u_xlatb10.x ? u_xlat11.x : 0.0;
    u_xlat10.y = u_xlatb10.y ? u_xlat11.y : 0.0;
;
    u_xlat11.xy = _SoftMask_UVBorderRect.xy * u_xlat0.xy + u_xlat2.zw;
    u_xlat0.xy = _SoftMask_UVRect.xy * u_xlat0.xy + u_xlat2.xy;
    u_xlat0.xy = _SoftMask_UVBorderRect.zw * u_xlat1.xy + u_xlat0.xy;
    u_xlat1.xy = _SoftMask_UVRect.zw * u_xlat1.xy + u_xlat11.xy;
    u_xlat1.xy = (-u_xlat0.xy) + u_xlat1.xy;
    u_xlat0.xy = u_xlat10.xy * u_xlat1.xy + u_xlat0.xy;
    u_xlat16_0 = texture(_SoftMask, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _SoftMask_ChannelWeights;
    u_xlat0.x = dot(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat5.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = (_SoftMask_InvertMask != 0) ? u_xlat5.x : u_xlat0.x;
    u_xlat5.xy = (int(_SoftMask_InvertOutsides) != 0) ? vec2(1.0, -1.0) : vec2(0.0, -0.0);
    u_xlat0.x = u_xlat5.y + u_xlat0.x;
    u_xlatb10.xy = greaterThanEqual(vs_TEXCOORD3.xyxy, _SoftMask_Rect.xyxy).xy;
    u_xlat10.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb10.y ? float(1.0) : 0.0;
;
    u_xlatb1.xy = greaterThanEqual(_SoftMask_Rect.zwzz, vs_TEXCOORD3.xyxx).xy;
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
;
    u_xlat10.xy = u_xlat10.xy * u_xlat1.xy;
    u_xlat10.x = u_xlat10.y * u_xlat10.x;
    u_xlat0.x = u_xlat10.x * u_xlat0.x + u_xlat5.x;
    u_xlat16_4.x = (-_Transparency) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat16_4.x;
    SV_Target0.w = u_xlat0.x;
#endif
#endif
#endif
    u_xlat16_0.x = texture(_TextureY, vs_TEXCOORD0.xy).x;
#if defined(CRI_UV_FORMAT)
    u_xlat16_0.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xw;
#else
    u_xlat16_0.y = texture(_TextureU, vs_TEXCOORD1.xy).x;
    u_xlat16_0.z = texture(_TextureV, vs_TEXCOORD1.xy).x;
#endif
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(SOFTMASK_SIMPLE)
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_3.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    u_xlat16_3.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    u_xlat16_3.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
    u_xlat16_2.xyz = max(u_xlat16_3.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_2.xyz = log2(u_xlat16_2.xyz);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_2.xyz);
#else
#if defined(SOFTMASK_SLICED)
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_5.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    u_xlat16_5.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    u_xlat16_5.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
    u_xlat16_4.xyz = max(u_xlat16_5.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_4.xyz = log2(u_xlat16_4.xyz);
    u_xlat16_4.xyz = u_xlat16_4.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_4.xyz);
#else
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_2.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    u_xlat16_2.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    u_xlat16_2.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
    u_xlat16_1.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
    SV_Target0.w = (-_Transparency) + 1.0;
#endif
#endif
#else
#if defined(SOFTMASK_SIMPLE)
    u_xlat16_2.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_2.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_2.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_2.xy);
#else
#if defined(SOFTMASK_SLICED)
    u_xlat16_4.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_4.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_4.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_4.xy);
#else
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    SV_Target0.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    SV_Target0.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    SV_Target0.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
    SV_Target0.w = (-_Transparency) + 1.0;
#endif
#endif
#endif
#endif
#endif
    return;
}
#endif
			ENDGLSL
		}
	}
}
