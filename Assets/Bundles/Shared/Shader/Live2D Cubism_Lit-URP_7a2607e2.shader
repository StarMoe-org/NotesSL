// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Live2D Cubism/Lit-URP"
{
	Properties
	{
		[PerRendererData] _MainTex("Main Texture", 2D) = "white" {}
		[PerRendererData] _BumpMap("Normal Map", 2D) = "bump" {}
		[PerRendererData] cubism_ModelOpacity("Model Opacity", Float) = 1
		[PerRendererData] cubism_MultiplyColor("Multiply Color", Color) = (1, 1, 1, 1)
		[PerRendererData] cubism_ScreenColor("Screen Color", Color) = (0, 0, 0, 1)
		_SrcColor("Source Color", Float) = 0
		_DstColor("Destination Color", Float) = 0
		_SrcAlpha("Source Alpha", Float) = 0
		_DstAlpha("Destination Alpha", Float) = 0
		_Cull("Culling", Float) = 0
		_FogFactor("Fog Factor", Range(0, 1)) = 0.5
		[Toggle(CUBISM_MASK_ON)] cubism_MaskOn("Mask?", Float) = 0
		[Toggle(CUBISM_INVERT_ON)] cubism_InvertOn("Inverted?", Float) = 0
		[PerRendererData] cubism_MaskTexture("cubism_Internal", 2D) = "white" {}
		[PerRendererData] cubism_MaskTile("cubism_Internal", Vector) = (0, 0, 0, 0)
		[PerRendererData] cubism_MaskTransform("cubism_Internal", Vector) = (0, 0, 0, 0)
		[Toggle(UNITY_FOG_ON)] _unityFogOn("Unity Fog", Float) = 0
		[Toggle] _LightingEnabled("Enable Lighting", Float) = 1
		[Toggle] _RimLightingEnabled("Enable RimLighting", Float) = 0
		_RimColor("Rim Color", Color) = (1, 1, 1, 1)
		_RimIntensity("Rim Intensity", Range(0, 1)) = 0.2
		_RimThreshold("Rim Threshold", Range(0, 1)) = 0.9
		_RimSmooth("Rim Smooth", Range(0, 1)) = 0.05
		_ShadowIntensity("ShadowIntensity", Range(0, 1)) = 0
		[Toggle] _UseMultiplyTex("Use Multiply Texture", Float) = 0
		_MultiplyTex("Multiply Texture", 2D) = "white" {}
		_MultiplyTexUV("Multiply UV (scale.xy／offset.zw)", Vector) = (1, 1, 0, 0)
		_MultiplyTexIntensity("Multiply Texture Intensity", Range(0, 1)) = 0.3
		_MultiplyTexAmplitude("Multiply Texture Amplitude", Vector) = (0, 0, 0, 0)
		_MultiplyTexFrequency("Multiply Texture Frequency", Float) = 0.5
	}
	SubShader
	{
		Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
		Pass
		{
			Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
			Blend [_SrcColor] [_DstColor], [_SrcAlpha] [_DstAlpha]
			ZWrite Off
			Cull [_Cull]
			GLSLPROGRAM
#pragma multi_compile _ CUBISM_INVERT_ON
#pragma multi_compile _ CUBISM_MASK_ON
#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX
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
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
uniform 	mediump vec4 _AdditionalLightsCount;
uniform 	vec4 _AdditionalLightsPosition[16];
uniform 	mediump vec4 _AdditionalLightsColor[16];
uniform 	mediump vec4 _AdditionalLightsAttenuation[16];
uniform 	mediump vec4 _AdditionalLightsSpotDir[16];
#endif
uniform 	vec4 _ProjectionParams;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(CUBISM_INVERT_ON)
uniform 	vec4 cubism_MaskTile;
uniform 	vec4 cubism_MaskTransform;
#else
#if defined(CUBISM_MASK_ON)
uniform 	vec4 cubism_MaskTile;
uniform 	vec4 cubism_MaskTransform;
#endif
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_WorldToObject[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LODFade;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_WorldTransformParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RenderingLayer;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
	UNITY_UNIFORM mediump vec4                unity_LightData;
#else
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightData;
#endif
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightIndices[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_ProbesOcclusion;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube0_HDR;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube1_HDR;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_Rotation;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_Rotation;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LightmapST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DynamicLightmapST;
	UNITY_UNIFORM mediump vec4                unity_SHAr;
	UNITY_UNIFORM mediump vec4                unity_SHAg;
	UNITY_UNIFORM mediump vec4                unity_SHAb;
	UNITY_UNIFORM mediump vec4                unity_SHBr;
	UNITY_UNIFORM mediump vec4                unity_SHBg;
	UNITY_UNIFORM mediump vec4                unity_SHBb;
	UNITY_UNIFORM mediump vec4                unity_SHC;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Min;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Max;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousM[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousMI[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_MotionVectorsParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpriteColor;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpriteProps;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in mediump vec2 in_TEXCOORD0;
in mediump vec4 in_TANGENT0;
in mediump vec4 in_NORMAL0;
out mediump vec4 vs_COLOR0;
out mediump vec2 vs_TEXCOORD0;
#if defined(CUBISM_INVERT_ON)
out mediump vec2 vs_TEXCOORD5;
#else
#if defined(CUBISM_MASK_ON)
out mediump vec2 vs_TEXCOORD5;
#else
mediump vec2 vs_TEXCOORD5;
#endif
#endif
out mediump vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
highp vec4 vs_TEXCOORD4;
mediump vec4 vs_TEXCOORD6;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
out mediump vec3 vs_TEXCOORD7;
out mediump vec3 vs_TEXCOORD8;
#else
mediump vec3 vs_TEXCOORD7;
mediump vec3 vs_TEXCOORD8;
#endif
out highp vec4 vs_TEXCOORD9;
vec4 u_xlat0;
vec4 u_xlat1;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
vec4 u_xlat2;
#else
vec3 u_xlat2;
#endif
vec3 u_xlat3;
#if defined(CUBISM_INVERT_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
vec3 u_xlat4;
vec2 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
float u_xlat11;
vec2 u_xlat23;
bool u_xlatb23;
float u_xlat29;
uint u_xlatu29;
bool u_xlatb29;
float u_xlat30;
uint u_xlatu31;
float u_xlat32;
mediump float u_xlat16_33;
#else
float u_xlat9;
float u_xlat13;
#endif
#else
#if defined(CUBISM_MASK_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
vec3 u_xlat4;
vec2 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
float u_xlat11;
vec2 u_xlat23;
bool u_xlatb23;
float u_xlat29;
uint u_xlatu29;
bool u_xlatb29;
float u_xlat30;
uint u_xlatu31;
float u_xlat32;
mediump float u_xlat16_33;
#else
float u_xlat9;
float u_xlat13;
#endif
#else
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
vec3 u_xlat4;
vec3 u_xlat5;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
bool u_xlatb7;
float u_xlat8;
float u_xlat11;
float u_xlat29;
uint u_xlatu29;
bool u_xlatb29;
float u_xlat30;
uint u_xlatu31;
mediump float u_xlat16_32;
float u_xlat34;
#else
float u_xlat13;
#endif
#endif
#endif
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
#if defined(CUBISM_INVERT_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat11 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat11 * 0.5;
    vs_TEXCOORD9.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat2.xyz = in_NORMAL0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_NORMAL0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_NORMAL0.zzz + u_xlat2.xyz;
    u_xlat29 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat29 = inversesqrt(u_xlat29);
    u_xlat2.xyz = vec3(u_xlat29) * u_xlat2.xyz;
    u_xlat3.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat3.xyz;
    u_xlat29 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat29 = inversesqrt(u_xlat29);
    u_xlat3.xyz = vec3(u_xlat29) * u_xlat3.xyz;
    u_xlat4.xyz = u_xlat2.zxy * u_xlat3.yzx;
    u_xlat4.xyz = u_xlat2.yzx * u_xlat3.zxy + (-u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * in_TANGENT0.www;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat29 = cubism_MaskTile.w * cubism_MaskTransform.z;
    u_xlat5.xy = cubism_MaskTile.yz + vec2(0.5, 0.5);
    u_xlat5.xy = u_xlat5.xy * cubism_MaskTile.ww;
    u_xlat23.xy = in_POSITION0.xy + (-cubism_MaskTransform.xy);
    u_xlat5.xy = u_xlat23.xy * vec2(u_xlat29) + u_xlat5.xy;
    u_xlat16_6.x = min(_AdditionalLightsCount.x, unity_LightData.y);
    u_xlatu29 =  uint(int(u_xlat16_6.x));
    u_xlat16_6.x = float(0.0);
    u_xlat16_6.y = float(0.0);
    u_xlat16_6.z = float(0.0);
    u_xlat16_7.x = float(0.0);
    u_xlat16_7.y = float(0.0);
    u_xlat16_7.z = float(0.0);
    u_xlat30 = 0.0;
    u_xlatu31 = uint(0u);
    while(true){
        u_xlatb23 = u_xlatu31>=u_xlatu29;
        if(u_xlatb23){break;}
        u_xlat8.xyz = (-u_xlat0.xyz) * _AdditionalLightsPosition[int(u_xlatu31)].www + _AdditionalLightsPosition[int(u_xlatu31)].xyz;
        u_xlat23.x = dot(u_xlat8.xyz, u_xlat8.xyz);
        u_xlat23.x = max(u_xlat23.x, 6.10351562e-05);
        u_xlat32 = inversesqrt(u_xlat23.x);
        u_xlat8.xyz = vec3(u_xlat32) * u_xlat8.xyz;
        u_xlat32 = float(1.0) / float(u_xlat23.x);
        u_xlat23.x = u_xlat23.x * _AdditionalLightsAttenuation[int(u_xlatu31)].x;
        u_xlat16_33 = (-u_xlat23.x) * u_xlat23.x + 1.0;
        u_xlat16_33 = max(u_xlat16_33, 0.0);
        u_xlat16_33 = u_xlat16_33 * u_xlat16_33;
        u_xlat23.x = u_xlat32 * u_xlat16_33;
        u_xlat16_33 = dot(_AdditionalLightsSpotDir[int(u_xlatu31)].xyz, u_xlat8.xyz);
        u_xlat16_33 = u_xlat16_33 * _AdditionalLightsAttenuation[int(u_xlatu31)].z + _AdditionalLightsAttenuation[int(u_xlatu31)].w;
        u_xlat16_33 = clamp(u_xlat16_33, 0.0, 1.0);
        u_xlat16_33 = u_xlat16_33 * u_xlat16_33;
        u_xlat32 = u_xlat23.x * u_xlat16_33;
        u_xlat7.xyz = u_xlat8.xyz * vec3(u_xlat32) + u_xlat16_7.xyz;
        u_xlat6.xyz = _AdditionalLightsColor[int(u_xlatu31)].xyz * vec3(u_xlat32) + u_xlat16_6.xyz;
        u_xlat30 = u_xlat23.x * u_xlat16_33 + u_xlat30;
        u_xlatu31 = u_xlatu31 + 1u;
        u_xlat16_6.xyz = u_xlat6.xyz;
        u_xlat16_7.xyz = u_xlat7.xyz;
    }
    vs_TEXCOORD7.xyz = u_xlat16_6.xyz;
    u_xlatb29 = 0.0<u_xlat30;
    u_xlat8.xyz = u_xlat16_7.xyz / vec3(u_xlat30);
    u_xlat30 = dot(u_xlat8.xyz, u_xlat8.xyz);
    u_xlat30 = inversesqrt(u_xlat30);
    u_xlat8.xyz = vec3(u_xlat30) * u_xlat8.xyz;
    u_xlat8.xyz = (bool(u_xlatb29)) ? u_xlat8.xyz : vec3(0.0, 0.0, 1.0);
    gl_Position = u_xlat1;
#else
    vs_TEXCOORD4 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat0 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    gl_Position = u_xlat0;
#endif
#else
#if defined(CUBISM_MASK_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat11 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat11 * 0.5;
    vs_TEXCOORD9.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat2.xyz = in_NORMAL0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_NORMAL0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_NORMAL0.zzz + u_xlat2.xyz;
    u_xlat29 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat29 = inversesqrt(u_xlat29);
    u_xlat2.xyz = vec3(u_xlat29) * u_xlat2.xyz;
    u_xlat3.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat3.xyz;
    u_xlat29 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat29 = inversesqrt(u_xlat29);
    u_xlat3.xyz = vec3(u_xlat29) * u_xlat3.xyz;
    u_xlat4.xyz = u_xlat2.zxy * u_xlat3.yzx;
    u_xlat4.xyz = u_xlat2.yzx * u_xlat3.zxy + (-u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * in_TANGENT0.www;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat29 = cubism_MaskTile.w * cubism_MaskTransform.z;
    u_xlat5.xy = cubism_MaskTile.yz + vec2(0.5, 0.5);
    u_xlat5.xy = u_xlat5.xy * cubism_MaskTile.ww;
    u_xlat23.xy = in_POSITION0.xy + (-cubism_MaskTransform.xy);
    u_xlat5.xy = u_xlat23.xy * vec2(u_xlat29) + u_xlat5.xy;
    u_xlat16_6.x = min(_AdditionalLightsCount.x, unity_LightData.y);
    u_xlatu29 =  uint(int(u_xlat16_6.x));
    u_xlat16_6.x = float(0.0);
    u_xlat16_6.y = float(0.0);
    u_xlat16_6.z = float(0.0);
    u_xlat16_7.x = float(0.0);
    u_xlat16_7.y = float(0.0);
    u_xlat16_7.z = float(0.0);
    u_xlat30 = 0.0;
    u_xlatu31 = uint(0u);
    while(true){
        u_xlatb23 = u_xlatu31>=u_xlatu29;
        if(u_xlatb23){break;}
        u_xlat8.xyz = (-u_xlat0.xyz) * _AdditionalLightsPosition[int(u_xlatu31)].www + _AdditionalLightsPosition[int(u_xlatu31)].xyz;
        u_xlat23.x = dot(u_xlat8.xyz, u_xlat8.xyz);
        u_xlat23.x = max(u_xlat23.x, 6.10351562e-05);
        u_xlat32 = inversesqrt(u_xlat23.x);
        u_xlat8.xyz = vec3(u_xlat32) * u_xlat8.xyz;
        u_xlat32 = float(1.0) / float(u_xlat23.x);
        u_xlat23.x = u_xlat23.x * _AdditionalLightsAttenuation[int(u_xlatu31)].x;
        u_xlat16_33 = (-u_xlat23.x) * u_xlat23.x + 1.0;
        u_xlat16_33 = max(u_xlat16_33, 0.0);
        u_xlat16_33 = u_xlat16_33 * u_xlat16_33;
        u_xlat23.x = u_xlat32 * u_xlat16_33;
        u_xlat16_33 = dot(_AdditionalLightsSpotDir[int(u_xlatu31)].xyz, u_xlat8.xyz);
        u_xlat16_33 = u_xlat16_33 * _AdditionalLightsAttenuation[int(u_xlatu31)].z + _AdditionalLightsAttenuation[int(u_xlatu31)].w;
        u_xlat16_33 = clamp(u_xlat16_33, 0.0, 1.0);
        u_xlat16_33 = u_xlat16_33 * u_xlat16_33;
        u_xlat32 = u_xlat23.x * u_xlat16_33;
        u_xlat7.xyz = u_xlat8.xyz * vec3(u_xlat32) + u_xlat16_7.xyz;
        u_xlat6.xyz = _AdditionalLightsColor[int(u_xlatu31)].xyz * vec3(u_xlat32) + u_xlat16_6.xyz;
        u_xlat30 = u_xlat23.x * u_xlat16_33 + u_xlat30;
        u_xlatu31 = u_xlatu31 + 1u;
        u_xlat16_6.xyz = u_xlat6.xyz;
        u_xlat16_7.xyz = u_xlat7.xyz;
    }
    vs_TEXCOORD7.xyz = u_xlat16_6.xyz;
    u_xlatb29 = 0.0<u_xlat30;
    u_xlat8.xyz = u_xlat16_7.xyz / vec3(u_xlat30);
    u_xlat30 = dot(u_xlat8.xyz, u_xlat8.xyz);
    u_xlat30 = inversesqrt(u_xlat30);
    u_xlat8.xyz = vec3(u_xlat30) * u_xlat8.xyz;
    u_xlat8.xyz = (bool(u_xlatb29)) ? u_xlat8.xyz : vec3(0.0, 0.0, 1.0);
    gl_Position = u_xlat1;
#else
    vs_TEXCOORD4 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat0 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    gl_Position = u_xlat0;
#endif
#else
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat11 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat11 * 0.5;
    vs_TEXCOORD9.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat2.xyz = in_NORMAL0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_NORMAL0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_NORMAL0.zzz + u_xlat2.xyz;
    u_xlat29 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat29 = inversesqrt(u_xlat29);
    u_xlat2.xyz = vec3(u_xlat29) * u_xlat2.xyz;
    u_xlat3.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat3.xyz;
    u_xlat29 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat29 = inversesqrt(u_xlat29);
    u_xlat3.xyz = vec3(u_xlat29) * u_xlat3.xyz;
    u_xlat4.xyz = u_xlat2.zxy * u_xlat3.yzx;
    u_xlat4.xyz = u_xlat2.yzx * u_xlat3.zxy + (-u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * in_TANGENT0.www;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat16_5.x = min(_AdditionalLightsCount.x, unity_LightData.y);
    u_xlatu29 =  uint(int(u_xlat16_5.x));
    u_xlat16_5.x = float(0.0);
    u_xlat16_5.y = float(0.0);
    u_xlat16_5.z = float(0.0);
    u_xlat16_6.x = float(0.0);
    u_xlat16_6.y = float(0.0);
    u_xlat16_6.z = float(0.0);
    u_xlat30 = 0.0;
    u_xlatu31 = uint(0u);
    while(true){
        u_xlatb7 = u_xlatu31>=u_xlatu29;
        if(u_xlatb7){break;}
        u_xlat7.xyz = (-u_xlat0.xyz) * _AdditionalLightsPosition[int(u_xlatu31)].www + _AdditionalLightsPosition[int(u_xlatu31)].xyz;
        u_xlat34 = dot(u_xlat7.xyz, u_xlat7.xyz);
        u_xlat34 = max(u_xlat34, 6.10351562e-05);
        u_xlat8 = inversesqrt(u_xlat34);
        u_xlat7.xyz = u_xlat7.xyz * vec3(u_xlat8);
        u_xlat8 = float(1.0) / float(u_xlat34);
        u_xlat34 = u_xlat34 * _AdditionalLightsAttenuation[int(u_xlatu31)].x;
        u_xlat16_32 = (-u_xlat34) * u_xlat34 + 1.0;
        u_xlat16_32 = max(u_xlat16_32, 0.0);
        u_xlat16_32 = u_xlat16_32 * u_xlat16_32;
        u_xlat34 = u_xlat16_32 * u_xlat8;
        u_xlat16_32 = dot(_AdditionalLightsSpotDir[int(u_xlatu31)].xyz, u_xlat7.xyz);
        u_xlat16_32 = u_xlat16_32 * _AdditionalLightsAttenuation[int(u_xlatu31)].z + _AdditionalLightsAttenuation[int(u_xlatu31)].w;
        u_xlat16_32 = clamp(u_xlat16_32, 0.0, 1.0);
        u_xlat16_32 = u_xlat16_32 * u_xlat16_32;
        u_xlat8 = u_xlat16_32 * u_xlat34;
        u_xlat6.xyz = u_xlat7.xyz * vec3(u_xlat8) + u_xlat16_6.xyz;
        u_xlat5.xyz = _AdditionalLightsColor[int(u_xlatu31)].xyz * vec3(u_xlat8) + u_xlat16_5.xyz;
        u_xlat30 = u_xlat34 * u_xlat16_32 + u_xlat30;
        u_xlatu31 = u_xlatu31 + 1u;
        u_xlat16_5.xyz = u_xlat5.xyz;
        u_xlat16_6.xyz = u_xlat6.xyz;
    }
    vs_TEXCOORD7.xyz = u_xlat16_5.xyz;
    u_xlatb29 = 0.0<u_xlat30;
    u_xlat7.xyz = u_xlat16_6.xyz / vec3(u_xlat30);
    u_xlat30 = dot(u_xlat7.xyz, u_xlat7.xyz);
    u_xlat30 = inversesqrt(u_xlat30);
    u_xlat7.xyz = vec3(u_xlat30) * u_xlat7.xyz;
    u_xlat7.xyz = (bool(u_xlatb29)) ? u_xlat7.xyz : vec3(0.0, 0.0, 1.0);
    gl_Position = u_xlat1;
#else
    vs_TEXCOORD4 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat0 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    gl_Position = u_xlat0;
#endif
#endif
#endif
    vs_COLOR0 = in_COLOR0;
#if defined(CUBISM_INVERT_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz;
#else
    u_xlat1.xy = cubism_MaskTile.yz + vec2(0.5, 0.5);
    u_xlat1.xy = u_xlat1.xy * cubism_MaskTile.ww;
    u_xlat9 = cubism_MaskTile.w * cubism_MaskTransform.z;
    u_xlat2.xy = in_POSITION0.xy + (-cubism_MaskTransform.xy);
    u_xlat1.xy = u_xlat2.xy * vec2(u_xlat9) + u_xlat1.xy;
    vs_TEXCOORD5.xy = u_xlat1.xy;
#endif
#else
#if defined(CUBISM_MASK_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz;
#else
    u_xlat1.xy = cubism_MaskTile.yz + vec2(0.5, 0.5);
    u_xlat1.xy = u_xlat1.xy * cubism_MaskTile.ww;
    u_xlat9 = cubism_MaskTile.w * cubism_MaskTransform.z;
    u_xlat2.xy = in_POSITION0.xy + (-cubism_MaskTransform.xy);
    u_xlat1.xy = u_xlat2.xy * vec2(u_xlat9) + u_xlat1.xy;
    vs_TEXCOORD5.xy = u_xlat1.xy;
#endif
#else
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD1.xyz = u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz;
#endif
#endif
#endif
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
#if defined(CUBISM_INVERT_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat1.xyz = in_NORMAL0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_NORMAL0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_NORMAL0.zzz + u_xlat1.xyz;
    u_xlat13 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat13 = inversesqrt(u_xlat13);
    u_xlat1.xyz = vec3(u_xlat13) * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    u_xlat2.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat2.xyz;
    u_xlat13 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat13 = inversesqrt(u_xlat13);
    u_xlat2.xyz = vec3(u_xlat13) * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat3.xyz = u_xlat1.zxy * u_xlat2.yzx;
    u_xlat1.xyz = u_xlat1.yzx * u_xlat2.zxy + (-u_xlat3.xyz);
    u_xlat1.xyz = u_xlat1.xyz * in_TANGENT0.www;
    vs_TEXCOORD3.xyz = u_xlat1.xyz;
#endif
#else
#if defined(CUBISM_MASK_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat1.xyz = in_NORMAL0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_NORMAL0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_NORMAL0.zzz + u_xlat1.xyz;
    u_xlat13 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat13 = inversesqrt(u_xlat13);
    u_xlat1.xyz = vec3(u_xlat13) * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    u_xlat2.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat2.xyz;
    u_xlat13 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat13 = inversesqrt(u_xlat13);
    u_xlat2.xyz = vec3(u_xlat13) * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat3.xyz = u_xlat1.zxy * u_xlat2.yzx;
    u_xlat1.xyz = u_xlat1.yzx * u_xlat2.zxy + (-u_xlat3.xyz);
    u_xlat1.xyz = u_xlat1.xyz * in_TANGENT0.www;
    vs_TEXCOORD3.xyz = u_xlat1.xyz;
#endif
#else
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD4 = u_xlat0;
#else
    vs_TEXCOORD5.xy = vec2(0.0, 0.0);
    u_xlat1.xyz = in_NORMAL0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_NORMAL0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_NORMAL0.zzz + u_xlat1.xyz;
    u_xlat13 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat13 = inversesqrt(u_xlat13);
    u_xlat1.xyz = vec3(u_xlat13) * u_xlat1.xyz;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    u_xlat2.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_TANGENT0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_TANGENT0.zzz + u_xlat2.xyz;
    u_xlat13 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat13 = inversesqrt(u_xlat13);
    u_xlat2.xyz = vec3(u_xlat13) * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat3.xyz = u_xlat1.zxy * u_xlat2.yzx;
    u_xlat1.xyz = u_xlat1.yzx * u_xlat2.zxy + (-u_xlat3.xyz);
    u_xlat1.xyz = u_xlat1.xyz * in_TANGENT0.www;
    vs_TEXCOORD3.xyz = u_xlat1.xyz;
#endif
#endif
#endif
    vs_TEXCOORD6 = vec4(0.0, 0.0, 0.0, 0.0);
#if defined(CUBISM_INVERT_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD8.xyz = u_xlat8.xyz;
    vs_TEXCOORD5.xy = u_xlat5.xy;
    vs_TEXCOORD9.zw = u_xlat1.zw;
#else
    vs_TEXCOORD7.xyz = vec3(0.0, 0.0, 0.0);
    vs_TEXCOORD8.xyz = vec3(0.0, 0.0, 1.0);
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD9.zw = u_xlat0.zw;
    vs_TEXCOORD9.xy = u_xlat1.zz + u_xlat1.xw;
#endif
#else
#if defined(CUBISM_MASK_ON)
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD8.xyz = u_xlat8.xyz;
    vs_TEXCOORD5.xy = u_xlat5.xy;
    vs_TEXCOORD9.zw = u_xlat1.zw;
#else
    vs_TEXCOORD7.xyz = vec3(0.0, 0.0, 0.0);
    vs_TEXCOORD8.xyz = vec3(0.0, 0.0, 1.0);
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD9.zw = u_xlat0.zw;
    vs_TEXCOORD9.xy = u_xlat1.zz + u_xlat1.xw;
#endif
#else
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    vs_TEXCOORD8.xyz = u_xlat7.xyz;
    vs_TEXCOORD5.xy = vec2(0.0, 0.0);
    vs_TEXCOORD9.zw = u_xlat1.zw;
#else
    vs_TEXCOORD7.xyz = vec3(0.0, 0.0, 0.0);
    vs_TEXCOORD8.xyz = vec3(0.0, 0.0, 1.0);
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD9.zw = u_xlat0.zw;
    vs_TEXCOORD9.xy = u_xlat1.zz + u_xlat1.xw;
#endif
#endif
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
uniform 	vec2 _GlobalMipBias;
uniform 	vec4 _MainLightPosition;
uniform 	mediump vec4 _MainLightColor;
uniform 	vec4 _Time;
uniform 	mediump vec4 cubism_MultiplyColor;
uniform 	mediump vec4 cubism_ScreenColor;
uniform 	mediump float _LightingEnabled;
uniform 	mediump float _RimLightingEnabled;
uniform 	mediump vec4 _RimColor;
uniform 	mediump float _RimIntensity;
uniform 	mediump float _ShadowIntensity;
uniform 	mediump float _RimThreshold;
uniform 	mediump float _RimSmooth;
uniform 	mediump float _UseMultiplyTex;
uniform 	mediump vec4 _MultiplyUV;
uniform 	mediump float _MultiplyTexIntensity;
uniform 	mediump vec4 _MultiplyTexAmplitude;
uniform 	mediump float _MultiplyTexFrequency;
uniform 	float cubism_ModelOpacity;
#if defined(CUBISM_INVERT_ON)
uniform 	vec4 cubism_MaskTile;
#else
#if defined(CUBISM_MASK_ON)
uniform 	vec4 cubism_MaskTile;
#endif
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_WorldToObject[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LODFade;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_WorldTransformParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RenderingLayer;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
	UNITY_UNIFORM mediump vec4                unity_LightData;
#else
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightData;
#endif
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightIndices[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_ProbesOcclusion;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube0_HDR;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube1_HDR;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_Rotation;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_Rotation;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LightmapST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DynamicLightmapST;
	UNITY_UNIFORM mediump vec4                unity_SHAr;
	UNITY_UNIFORM mediump vec4                unity_SHAg;
	UNITY_UNIFORM mediump vec4                unity_SHAb;
	UNITY_UNIFORM mediump vec4                unity_SHBr;
	UNITY_UNIFORM mediump vec4                unity_SHBg;
	UNITY_UNIFORM mediump vec4                unity_SHBb;
	UNITY_UNIFORM mediump vec4                unity_SHC;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Min;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Max;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousM[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousMI[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_MotionVectorsParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpriteColor;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpriteProps;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if defined(CUBISM_INVERT_ON)
UNITY_LOCATION(0) uniform mediump sampler2D cubism_MaskTexture;
UNITY_LOCATION(1) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(2) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(3) uniform mediump sampler2D _MultiplyTex;
#else
#if defined(CUBISM_MASK_ON)
UNITY_LOCATION(0) uniform mediump sampler2D cubism_MaskTexture;
UNITY_LOCATION(1) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(2) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(3) uniform mediump sampler2D _MultiplyTex;
#else
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _BumpMap;
UNITY_LOCATION(2) uniform mediump sampler2D _MultiplyTex;
#endif
#endif
in mediump  vec4 vs_COLOR0;
in mediump  vec2 vs_TEXCOORD0;
#if defined(CUBISM_INVERT_ON)
in mediump  vec2 vs_TEXCOORD5;
#else
#if defined(CUBISM_MASK_ON)
in mediump  vec2 vs_TEXCOORD5;
#endif
#endif
in mediump  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
in mediump  vec3 vs_TEXCOORD7;
in mediump  vec3 vs_TEXCOORD8;
#endif
in highp  vec4 vs_TEXCOORD9;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
#if defined(CUBISM_INVERT_ON)
vec4 u_xlat1;
#else
#if defined(CUBISM_MASK_ON)
vec4 u_xlat1;
#endif
#endif
mediump vec4 u_xlat16_1;
#if defined(CUBISM_INVERT_ON)
bvec4 u_xlatb1;
#else
#if defined(CUBISM_MASK_ON)
bvec4 u_xlatb1;
#endif
#endif
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
#if defined(CUBISM_INVERT_ON)
bvec2 u_xlatb4;
#else
#if defined(CUBISM_MASK_ON)
bvec2 u_xlatb4;
#endif
#endif
bvec3 u_xlatb5;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
mediump vec3 u_xlat16_8;
#else
mediump float u_xlat16_7;
mediump vec2 u_xlat16_8;
#endif
#if defined(CUBISM_INVERT_ON)
vec2 u_xlat10;
bvec2 u_xlatb10;
#else
#if defined(CUBISM_MASK_ON)
vec2 u_xlat10;
bvec2 u_xlatb10;
#endif
#endif
mediump float u_xlat16_19;
#if !defined(_ADDITIONAL_LIGHTS_VERTEX)
mediump float u_xlat16_20;
#endif
mediump float u_xlat16_21;
void main()
{
    u_xlat16_0.xyz = texture(_BumpMap, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
    u_xlat16_2.xyz = u_xlat16_1.yyy * vs_TEXCOORD3.xyz;
    u_xlat16_1.xyw = u_xlat16_1.xxx * vs_TEXCOORD2.xyz + u_xlat16_2.xyz;
    u_xlat16_1.xyz = u_xlat16_1.zzz * vs_TEXCOORD1.xyz + u_xlat16_1.xyw;
    u_xlat16_19 = dot(u_xlat16_1.xyz, u_xlat16_1.xyz);
    u_xlat16_19 = inversesqrt(u_xlat16_19);
    u_xlat16_0.xyz = vec3(u_xlat16_19) * u_xlat16_1.zxy;
    u_xlat16_1.x = u_xlat16_0.z * u_xlat16_0.z;
    u_xlat16_1.x = u_xlat16_0.y * u_xlat16_0.y + (-u_xlat16_1.x);
    u_xlat16_2 = u_xlat16_0.zxxy * u_xlat16_0.yzxx;
    u_xlat16_3.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_3.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_3.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_1.xyz = unity_SHC.xyz * u_xlat16_1.xxx + u_xlat16_3.xyz;
    u_xlat16_0.w = 1.0;
    u_xlat16_2.x = dot(unity_SHAr.zxyw, u_xlat16_0);
    u_xlat16_2.y = dot(unity_SHAg.zxyw, u_xlat16_0);
    u_xlat16_2.z = dot(unity_SHAb.zxyw, u_xlat16_0);
    u_xlat16_1.xyz = u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb5.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat4;
        hlslcc_movcTemp.x = (u_xlatb5.x) ? u_xlat16_1.x : u_xlat4.x;
        hlslcc_movcTemp.y = (u_xlatb5.y) ? u_xlat16_1.y : u_xlat4.y;
        hlslcc_movcTemp.z = (u_xlatb5.z) ? u_xlat16_1.z : u_xlat4.z;
        u_xlat4 = hlslcc_movcTemp;
    }
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat16_1.x = dot(vs_TEXCOORD8.xyz, vs_TEXCOORD8.xyz);
#else
    u_xlat16_1.x = dot(_MainLightPosition.xyz, _MainLightPosition.xyz);
#endif
    u_xlat16_1.x = inversesqrt(u_xlat16_1.x);
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat16_1.xyz = u_xlat16_1.xxx * vs_TEXCOORD8.xyz;
    u_xlat16_1.x = dot(u_xlat16_0.yzx, u_xlat16_1.xyz);
    u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
    u_xlat16_1.xyz = u_xlat16_1.xxx * vs_TEXCOORD7.xyz;
    u_xlat16_19 = dot(_MainLightPosition.xyz, _MainLightPosition.xyz);
    u_xlat16_19 = inversesqrt(u_xlat16_19);
    u_xlat16_2.xyz = vec3(u_xlat16_19) * _MainLightPosition.xyz;
    u_xlat16_19 = dot(u_xlat16_0.yzx, (-u_xlat16_2.xyz));
#else
    u_xlat16_1.xyz = u_xlat16_1.xxx * _MainLightPosition.xyz;
    u_xlat16_1.x = dot(u_xlat16_0.yzx, (-u_xlat16_1.xyz));
#endif
    u_xlat16_0.x = u_xlat16_0.x;
    u_xlat16_0.x = clamp(u_xlat16_0.x, 0.0, 1.0);
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat16_2.x = u_xlat16_0.x + (-_RimThreshold);
    u_xlat16_19 = max(u_xlat16_19, 0.0);
    u_xlat16_1.xyz = _MainLightColor.xyz * vec3(u_xlat16_19) + u_xlat16_1.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat4.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat16_1.xyz = vec3(vec3(_LightingEnabled, _LightingEnabled, _LightingEnabled)) * u_xlat16_1.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_7 = u_xlat16_0.x + (-_RimThreshold);
    u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
    u_xlat16_1.xzw = u_xlat16_1.xxx * _MainLightColor.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xzw * u_xlat4.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat16_1.xzw = vec3(vec3(_LightingEnabled, _LightingEnabled, _LightingEnabled)) * u_xlat16_1.xzw + vec3(1.0, 1.0, 1.0);
#endif
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat16_8.xyz = u_xlat16_0.xyz * cubism_MultiplyColor.xyz;
#else
    u_xlat16_2.xyz = u_xlat16_0.xyz * cubism_MultiplyColor.xyz;
#endif
    u_xlat16_3.xyz = u_xlat16_0.xyz * cubism_MultiplyColor.xyz + cubism_ScreenColor.xyz;
    u_xlat16_0.w = u_xlat16_0.w * vs_COLOR0.w;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat16_8.xyz = (-u_xlat16_8.xyz) * cubism_ScreenColor.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = u_xlat16_8.xyz * vs_COLOR0.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * u_xlat16_8.xyz;
    u_xlat16_19 = _Time.y * _MultiplyTexFrequency;
    u_xlat16_19 = u_xlat16_19 * 6.28318548;
    u_xlat16_19 = sin(u_xlat16_19);
#else
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * cubism_ScreenColor.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * vs_COLOR0.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xzw * u_xlat16_2.xyz;
    u_xlat16_2.x = _Time.y * _MultiplyTexFrequency;
    u_xlat16_2.x = u_xlat16_2.x * 6.28318548;
    u_xlat16_2.x = sin(u_xlat16_2.x);
#endif
    u_xlat4.xy = vs_TEXCOORD9.xy / vs_TEXCOORD9.ww;
    u_xlat16_8.xy = u_xlat4.xy * _MultiplyUV.xy + _MultiplyUV.zw;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat16_8.xy = _MultiplyTexAmplitude.xy * vec2(u_xlat16_19) + u_xlat16_8.xy;
    u_xlat16_4.xyz = texture(_MultiplyTex, u_xlat16_8.xy, _GlobalMipBias.x).xyz;
    u_xlat16_8.xyz = u_xlat16_1.xyz * u_xlat16_4.xyz + (-u_xlat16_1.xyz);
    u_xlat16_8.xyz = u_xlat16_8.xyz * vec3(_MultiplyTexIntensity);
    u_xlat16_1.xyz = vec3(_UseMultiplyTex) * u_xlat16_8.xyz + u_xlat16_1.xyz;
    u_xlat16_19 = _RimIntensity * 5.0;
    u_xlat16_8.xyz = vec3(u_xlat16_19) * _RimColor.xyz;
    u_xlat16_19 = (-_ShadowIntensity) + 1.0;
    u_xlat16_3.xyz = u_xlat16_1.xyz * vec3(u_xlat16_19) + (-u_xlat16_8.xyz);
#else
    u_xlat16_2.xy = _MultiplyTexAmplitude.xy * u_xlat16_2.xx + u_xlat16_8.xy;
    u_xlat16_4.xyz = texture(_MultiplyTex, u_xlat16_2.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xzw * u_xlat16_4.xyz + (-u_xlat16_1.xzw);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(_MultiplyTexIntensity);
    u_xlat16_1.xzw = vec3(_UseMultiplyTex) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlat16_2.x = _RimIntensity * 5.0;
    u_xlat16_2.xyz = u_xlat16_2.xxx * _RimColor.xyz;
    u_xlat16_20 = (-_ShadowIntensity) + 1.0;
    u_xlat16_3.xyz = u_xlat16_1.xzw * vec3(u_xlat16_20) + (-u_xlat16_2.xyz);
#endif
    u_xlat16_21 = float(1.0) / _RimSmooth;
#if defined(_ADDITIONAL_LIGHTS_VERTEX)
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_21;
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_21 = u_xlat16_2.x * -2.0 + 3.0;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_21;
    u_xlat16_2.xyz = u_xlat16_2.xxx * u_xlat16_3.xyz + u_xlat16_8.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) * vec3(u_xlat16_19) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_19) * u_xlat16_1.xyz;
#else
    u_xlat16_7 = u_xlat16_7 * u_xlat16_21;
    u_xlat16_7 = clamp(u_xlat16_7, 0.0, 1.0);
    u_xlat16_21 = u_xlat16_7 * -2.0 + 3.0;
    u_xlat16_7 = u_xlat16_7 * u_xlat16_7;
    u_xlat16_7 = u_xlat16_7 * u_xlat16_21;
    u_xlat16_2.xyz = vec3(u_xlat16_7) * u_xlat16_3.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) * vec3(u_xlat16_20) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xzw * vec3(u_xlat16_20);
#endif
    u_xlat16_1.xyz = vec3(vec3(_RimLightingEnabled, _RimLightingEnabled, _RimLightingEnabled)) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_0.xyz = u_xlat16_0.www * u_xlat16_1.xyz;
#if defined(CUBISM_INVERT_ON)
    u_xlat4.xy = cubism_MaskTile.ww * cubism_MaskTile.yz;
    u_xlatb4.xy = greaterThanEqual(vs_TEXCOORD5.xyxx, u_xlat4.xyxx).xy;
    u_xlat4.x = u_xlatb4.x ? float(1.0) : 0.0;
    u_xlat4.y = u_xlatb4.y ? float(1.0) : 0.0;
;
    u_xlat4.x = u_xlat4.y * u_xlat4.x;
    u_xlat10.xy = cubism_MaskTile.yz * cubism_MaskTile.ww + cubism_MaskTile.ww;
    u_xlatb10.xy = greaterThanEqual(u_xlat10.xyxx, vs_TEXCOORD5.xyxx).xy;
    u_xlat10.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb10.y ? float(1.0) : 0.0;
;
    u_xlat4.x = u_xlat10.x * u_xlat4.x;
    u_xlat4.x = u_xlat10.y * u_xlat4.x;
    u_xlatb1 = equal(cubism_MaskTile.xxxx, vec4(0.0, 1.0, 2.0, 3.0));
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb1.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb1.w ? float(1.0) : 0.0;
;
    u_xlat1 = u_xlat4.xxxx * u_xlat1;
    u_xlat16_2 = texture(cubism_MaskTexture, vs_TEXCOORD5.xy);
    u_xlat4.xy = u_xlat1.xy * u_xlat16_2.xy;
    u_xlat4.x = u_xlat4.y + u_xlat4.x;
    u_xlat4.x = u_xlat16_2.z * u_xlat1.z + u_xlat4.x;
    u_xlat4.x = u_xlat16_2.w * u_xlat1.w + u_xlat4.x;
    u_xlat4.x = (-u_xlat4.x) + 1.0;
    u_xlat0 = u_xlat16_0 * u_xlat4.xxxx;
    u_xlat0 = u_xlat0 * vec4(cubism_ModelOpacity);
#else
#if defined(CUBISM_MASK_ON)
    u_xlat4.xy = cubism_MaskTile.ww * cubism_MaskTile.yz;
    u_xlatb4.xy = greaterThanEqual(vs_TEXCOORD5.xyxx, u_xlat4.xyxx).xy;
    u_xlat4.x = u_xlatb4.x ? float(1.0) : 0.0;
    u_xlat4.y = u_xlatb4.y ? float(1.0) : 0.0;
;
    u_xlat4.x = u_xlat4.y * u_xlat4.x;
    u_xlat10.xy = cubism_MaskTile.yz * cubism_MaskTile.ww + cubism_MaskTile.ww;
    u_xlatb10.xy = greaterThanEqual(u_xlat10.xyxx, vs_TEXCOORD5.xyxx).xy;
    u_xlat10.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb10.y ? float(1.0) : 0.0;
;
    u_xlat4.x = u_xlat10.x * u_xlat4.x;
    u_xlat4.x = u_xlat10.y * u_xlat4.x;
    u_xlatb1 = equal(cubism_MaskTile.xxxx, vec4(0.0, 1.0, 2.0, 3.0));
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb1.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb1.w ? float(1.0) : 0.0;
;
    u_xlat1 = u_xlat4.xxxx * u_xlat1;
    u_xlat16_2 = texture(cubism_MaskTexture, vs_TEXCOORD5.xy);
    u_xlat4.xy = u_xlat1.xy * u_xlat16_2.xy;
    u_xlat4.x = u_xlat4.y + u_xlat4.x;
    u_xlat4.x = u_xlat16_2.z * u_xlat1.z + u_xlat4.x;
    u_xlat4.x = u_xlat16_2.w * u_xlat1.w + u_xlat4.x;
    u_xlat0 = u_xlat16_0 * u_xlat4.xxxx;
    u_xlat0 = u_xlat0 * vec4(cubism_ModelOpacity);
#else
    u_xlat0 = u_xlat16_0 * vec4(cubism_ModelOpacity);
#endif
#endif
    SV_Target0 = u_xlat0;
    return;
}
#endif
			ENDGLSL
		}
	}
}
