// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Sirius/Live/LiveSofdecPrimeYuv_Android"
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
		[HideInInspector] _SrcBlendMode("SrcBlendMode", Float) = 0
		[HideInInspector] _DstBlendMode("DstBlendMode", Float) = 0
		[HideInInspector] _CullMode("CullMode", Float) = 2
		[HideInInspector] _ZWriteMode("ZWriteMode", Float) = 1
		_BloomThreshold("Bloom Threshold", Float) = 2
		_BloomPower("Bloom Power", Float) = 1
	}
	SubShader
	{
		Tags { "PreviewType"="Plane" "QUEUE"="Transparent" }
		Pass
		{
			Tags { "PreviewType"="Plane" "QUEUE"="Transparent" }
			Blend [_SrcBlendMode] [_DstBlendMode], [_SrcBlendMode] [_DstBlendMode]
			ZTest [unity_GUIZTestMode]
			ZWrite [_ZWriteMode]
			Cull [_CullMode]
			GLSLPROGRAM
#pragma multi_compile _ CRI_ALPHA_MOVIE
#pragma multi_compile _ CRI_APPLY_TARGET_ALPHA
#pragma multi_compile _ CRI_LINEAR_COLORSPACE
#pragma multi_compile _ CRI_UV_FORMAT
#pragma multi_compile _ UNITY_UI_CLIP_RECT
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
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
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
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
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
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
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
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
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
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
uniform 	float _BloomThreshold;
uniform 	float _BloomPower;
uniform 	mediump float _Transparency;
UNITY_LOCATION(0) uniform mediump sampler2D _TextureY;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureA;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
UNITY_LOCATION(3) uniform mediump sampler2D _TextureA;
#endif
#else
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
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
#if defined(UNITY_UI_CLIP_RECT)
in mediump  vec4 vs_TEXCOORD3;
#endif
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec3 u_xlat16_0;
bool u_xlatb0;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#if defined(CRI_LINEAR_COLORSPACE)
mediump float u_xlat16_10;
#endif
void main()
{
    u_xlat16_0.x = texture(_TextureY, vs_TEXCOORD0.xy).x;
#if defined(CRI_UV_FORMAT)
    u_xlat16_0.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xw;
#else
    u_xlat16_0.y = texture(_TextureU, vs_TEXCOORD1.xy).x;
    u_xlat16_0.z = texture(_TextureV, vs_TEXCOORD1.xy).x;
#endif
    u_xlat16_1.xyz = u_xlat16_0.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_2.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
#if !defined(CRI_LINEAR_COLORSPACE)
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
#endif
    u_xlat16_2.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
#if !defined(CRI_LINEAR_COLORSPACE)
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
#endif
    u_xlat16_2.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
#if defined(CRI_LINEAR_COLORSPACE)
    u_xlat16_1.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    u_xlat16_1.xyz = exp2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = clamp(u_xlat16_1.xyz, 0.0, 1.0);
    u_xlat16_10 = dot(u_xlat16_1.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlatb0 = u_xlat16_10>=_BloomThreshold;
#else
    u_xlat16_2.z = clamp(u_xlat16_2.z, 0.0, 1.0);
    u_xlat16_1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlatb0 = u_xlat16_1.x>=_BloomThreshold;
#endif
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
#if defined(CRI_LINEAR_COLORSPACE)
    u_xlat3.xyz = u_xlat16_1.xyz * vec3(vec3(_BloomPower, _BloomPower, _BloomPower)) + (-u_xlat16_1.xyz);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat3.xyz + u_xlat16_1.xyz;
#else
    u_xlat3.xyz = u_xlat16_2.xyz * vec3(vec3(_BloomPower, _BloomPower, _BloomPower)) + (-u_xlat16_2.xyz);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat3.xyz + u_xlat16_2.xyz;
#endif
    SV_Target0.xyz = u_xlat0.xyz;
#if defined(CRI_ALPHA_MOVIE)
#if !defined(CRI_APPLY_TARGET_ALPHA)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
#endif
#endif
    u_xlat16_0.x = texture(_TextureA, vs_TEXCOORD2.xy).x;
#if defined(CRI_APPLY_TARGET_ALPHA)
    u_xlat0.x = u_xlat16_0.x * vs_COLOR0.w;
    u_xlat16_1.x = (-_Transparency) + 1.0;
    u_xlat16_1.x = u_xlat0.x * u_xlat16_1.x;
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_4 = u_xlat0.y * u_xlat0.x;
    u_xlat16_1.x = u_xlat16_4 * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_0.x * u_xlat16_4;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    u_xlat16_1.x = u_xlat16_0.x * u_xlat16_1.x;
#endif
#endif
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    SV_Target0.w = u_xlat16_1.x;
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_4 * vs_COLOR0.w;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    u_xlat16_1.x = u_xlat16_1.x * vs_COLOR0.w;
#endif
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    SV_Target0.w = u_xlat16_1.x;
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_4;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    SV_Target0.w = u_xlat16_1.x;
#else
    SV_Target0.w = (-_Transparency) + 1.0;
    SV_Target0.w = clamp(SV_Target0.w, 0.0, 1.0);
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
