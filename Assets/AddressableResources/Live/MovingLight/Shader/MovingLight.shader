// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Noriben/noribenBeamLight"
{
	Properties
	{
		[Header(Texture)] _NoiseTex("NoiseTex", 2D) = "white" {}
		[Header(Color)] _Color("Color", Color) = (1, 1, 1, 1)
		_Intensity("Light Intensity", Range(0, 10)) = 1
		[Space] [Header(Size)] _ConeWidth("Width", Range(-0.07, 0.5)) = 1
		_ConeLength("Length", Range(0.01, 30)) = 1
		[Space] [Header(Noise)] _TexPower("Noise power", Range(0, 1)) = 1
		_NoieMoveSpeed("Noise move speed", Range(0, 4)) = 1
		_LightIndex("Noise seed", Float) = 0
		[Toggle] _WorldPosNoiseRandom("WorldPosition Noise Random", Float) = 0
		[Space] [Header(Soft)] _RimPower("Edge soft", Range(0.001, 20)) = 3
		[Space] [Header(Sampling Texture Color)] [Toggle(SampleTexToggle)] _SampleTexOn("Sampling Texure On", Float) = 0
		_SampleTex("SamplingTex Color", 2D) = "black" {}
		_SamplePosX("SamplingTex UV Position X", Float) = 0.5
		_SamplePosY("SamplingTex UV Position Y", Float) = 0.5
		_SampleScrollSpeed("SamplingTex Scroll Speed", Float) = 0.1
		_MultiSampling("Texture MultiSampling(5Pos Average)", Range(0, 1)) = 0
		[Space] [Header(Gradation Height)] [Toggle] _GradOn("Gradation Height ON", Float) = 0
		_GradHeight("Gradation Height", Float) = 1
		_GradPower("Gradation Power", Range(0, 5)) = 0.3
		[Header(DepthFade and FakeLight (Need RealTime DirectionalLight with Shadows))] [Toggle(DepthFadeToggle)] [HideInInspector] _DepthFadeOn("Depth Fade and Fake Light On", Float) = 0
		[HideInInspector] _FakeLightBrightness("Fake Light Brightness", Range(0, 2)) = 1
		[HideInInspector] _DepthFade("Depth Fade Power", Float) = 1
		[Space] [Header(Divide)] _Divide("Divide", Range(0, 30)) = 0
		_DivideScroll("Divide Scroll", Range(-10, 10)) = 0
		_DividePower("Divide Power", Range(0, 1)) = 0
		[Space(40)] [Header(AudioLink for VRChat)] [Toggle(AudioLinkOn)] [HideInInspector] _AudioLinkOn("AudioLink On", Float) = 0
		[HideInInspector] _AudioLinkIntensity("AudioLink Intensity", Range(0, 1)) = 1
		[Enum(Bass,0,Low mid,1,High mid,2,Treble,3)] [HideInInspector] _AudioLinkType("AudioLink BandType", Float) = 0
		[HideInInspector] _AudioLinkFiltering("AudioLink Smooth Filtering", Range(0, 1)) = 0
		[Space] [Header(Softening the polygon and the base of the cone inserted into the camera)] _cameraNearSoftRange("カメラからこの範囲のポリゴンをソフトにする", Float) = 0.1
		_bottomSoftRange("円錐の底辺部分からこの範囲のポリゴンをソフトにする", Float) = 0.5
	}
	SubShader
	{
		Tags { "DisableBatching"="true" "QUEUE"="Transparent" "RenderType"="Transparent" }
		LOD 100
		Pass
		{
			Tags { "DisableBatching"="true" "QUEUE"="Transparent" "RenderType"="Transparent" }
			Blend One One, Zero One
			ZTest Off
			ZWrite Off
			Cull Off
			GLSLPROGRAM
#pragma multi_compile _ INSTANCING_ON
#pragma multi_compile _ SampleTexToggle
#ifdef VERTEX
#version 300 es
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
#endif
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
uniform 	vec4 _ProjectionParams;
#if !defined(INSTANCING_ON)
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
#endif
uniform 	vec4 _NoiseTex_ST;
#if defined(INSTANCING_ON)
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
struct PropsArray_Type {
	vec4 _Color;
	float _Intensity;
	float _RimPower;
	float _TexPower;
	float _GradHeight;
	float _GradPower;
	float _ConeWidth;
	float _ConeLength;
	float _Divide;
	float _DivideScroll;
	float _DividePower;
	float _LightIndex;
	float _GradOn;
	float _WorldPosNoiseRandom;
	float _NoieMoveSpeed;
	float _AudioLinkIntensity;
	int _AudioLinkType;
	float _AudioLinkFiltering;
	float _SampleTexOn;
	float _SamplePosX;
	float _SamplePosY;
	float _SampleScrollSpeed;
	float _MultiSampling;
	float _DepthFade;
	float _FakeLightBrightness;
	float _cameraNearSoftRange;
	float _bottomSoftRange;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_Props {
#endif
	UNITY_UNIFORM PropsArray_Type                PropsArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
uniform 	float _ConeWidth;
uniform 	float _ConeLength;
#endif
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in highp vec2 in_TEXCOORD3;
in highp vec3 in_NORMAL0;
out highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD2;
out highp float vs_TEXCOORD7;
out highp vec3 vs_TEXCOORD3;
out highp float vs_TEXCOORD8;
out highp vec3 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD6;
#if defined(INSTANCING_ON)
flat out highp uint vs_SV_InstanceID0;
#endif
vec4 u_xlat0;
vec4 u_xlat1;
#if defined(INSTANCING_ON)
vec4 u_xlat2;
int u_xlati3;
float u_xlat9;
#else
float u_xlat4;
#endif
void main()
{
    vs_TEXCOORD4.xy = in_TEXCOORD3.xy * _NoiseTex_ST.xy + _NoiseTex_ST.zw;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat0.x = (-in_TEXCOORD0.y) + 1.0;
#if defined(INSTANCING_ON)
    u_xlati3 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati3 = int(u_xlati3 << (3 & int(0x1F)));
    u_xlat0.x = u_xlat0.x * PropsArray[u_xlati3 / 8]._ConeWidth;
#else
    u_xlat0.x = u_xlat0.x * _ConeWidth;
#endif
    u_xlat0.x = u_xlat0.x * 100.0;
#if defined(INSTANCING_ON)
    u_xlat0.xz = in_NORMAL0.xz * u_xlat0.xx + in_POSITION0.xz;
    u_xlat9 = in_POSITION0.y * PropsArray[u_xlati3 / 8]._ConeLength;
    u_xlat1 = vec4(u_xlat9) * unity_Builtins0Array[u_xlati3 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    vs_TEXCOORD7 = u_xlat9;
    u_xlat1 = unity_Builtins0Array[u_xlati3 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati3 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + unity_Builtins0Array[u_xlati3 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    vs_TEXCOORD3.xyz = unity_Builtins0Array[u_xlati3 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat1;
    gl_Position = u_xlat1;
#else
    u_xlat0.xy = in_NORMAL0.xz * u_xlat0.xx + in_POSITION0.xz;
    u_xlat4 = in_POSITION0.y * _ConeLength;
    u_xlat1 = vec4(u_xlat4) * hlslcc_mtx4x4unity_ObjectToWorld[1];
    vs_TEXCOORD7 = u_xlat4;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.yyyy + u_xlat1;
    u_xlat1 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat0 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    gl_Position = u_xlat0;
#endif
    vs_TEXCOORD2.xyz = in_NORMAL0.xyz;
#if defined(INSTANCING_ON)
    u_xlat0.x = -11.6992493 * PropsArray[u_xlati3 / 8]._ConeWidth;
    vs_TEXCOORD5.xyz = unity_Builtins0Array[u_xlati3 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz;
    vs_TEXCOORD8 = exp2(u_xlat0.x);
    u_xlat0.x = u_xlat2.y * hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[0].z * u_xlat2.x + u_xlat0.x;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[2].z * u_xlat2.z + u_xlat0.x;
    u_xlat0.x = hlslcc_mtx4x4unity_MatrixV[3].z * u_xlat2.w + u_xlat0.x;
    vs_TEXCOORD6.z = (-u_xlat0.x);
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD6.w = u_xlat1.w;
    vs_TEXCOORD6.xy = u_xlat0.zz + u_xlat0.xw;
    vs_SV_InstanceID0 =  uint(gl_InstanceID);
#else
    u_xlat4 = _ConeWidth * -11.6992493;
    vs_TEXCOORD8 = exp2(u_xlat4);
    vs_TEXCOORD5.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz;
    u_xlat4 = u_xlat1.y * hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixV[0].z * u_xlat1.x + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixV[2].z * u_xlat1.z + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixV[3].z * u_xlat1.w + u_xlat4;
    vs_TEXCOORD6.z = (-u_xlat4);
    u_xlat0.y = u_xlat0.y * _ProjectionParams.x;
    u_xlat1.xzw = u_xlat0.xwy * vec3(0.5, 0.5, 0.5);
    vs_TEXCOORD6.w = u_xlat0.w;
    vs_TEXCOORD6.xy = u_xlat1.zz + u_xlat1.xw;
#endif
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
#endif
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
uniform 	vec4 _Time;
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ProjectionParams;
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
struct PropsArray_Type {
	vec4 _Color;
	float _Intensity;
	float _RimPower;
	float _TexPower;
	float _GradHeight;
	float _GradPower;
	float _ConeWidth;
	float _ConeLength;
	float _Divide;
	float _DivideScroll;
	float _DividePower;
	float _LightIndex;
	float _GradOn;
	float _WorldPosNoiseRandom;
	float _NoieMoveSpeed;
	float _AudioLinkIntensity;
	int _AudioLinkType;
	float _AudioLinkFiltering;
	float _SampleTexOn;
	float _SamplePosX;
	float _SamplePosY;
	float _SampleScrollSpeed;
	float _MultiSampling;
	float _DepthFade;
	float _FakeLightBrightness;
	float _cameraNearSoftRange;
	float _bottomSoftRange;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_Props {
#endif
	UNITY_UNIFORM PropsArray_Type                PropsArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 _Color;
uniform 	float _Intensity;
uniform 	float _RimPower;
uniform 	float _TexPower;
uniform 	float _GradHeight;
uniform 	float _GradPower;
uniform 	float _ConeLength;
uniform 	float _Divide;
uniform 	float _DivideScroll;
uniform 	float _DividePower;
uniform 	float _LightIndex;
uniform 	float _GradOn;
uniform 	float _WorldPosNoiseRandom;
uniform 	float _NoieMoveSpeed;
#if defined(SampleTexToggle)
uniform 	float _SamplePosX;
uniform 	float _SamplePosY;
uniform 	float _SampleScrollSpeed;
#endif
uniform 	float _cameraNearSoftRange;
uniform 	float _bottomSoftRange;
#endif
#if defined(SampleTexToggle)
UNITY_LOCATION(0) uniform mediump sampler2D _SampleTex;
UNITY_LOCATION(1) uniform mediump sampler2D _NoiseTex;
#else
UNITY_LOCATION(0) uniform mediump sampler2D _NoiseTex;
#endif
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD4;
in highp  vec3 vs_TEXCOORD2;
in highp  float vs_TEXCOORD7;
in highp  vec3 vs_TEXCOORD3;
in highp  float vs_TEXCOORD8;
in highp  vec3 vs_TEXCOORD5;
in highp  vec4 vs_TEXCOORD6;
#if defined(INSTANCING_ON)
flat in highp  uint vs_SV_InstanceID0;
#endif
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
#if !defined(INSTANCING_ON)
bool u_xlatb0;
#endif
vec4 u_xlat1;
#if !defined(INSTANCING_ON)
bool u_xlatb1;
#endif
vec4 u_xlat2;
#if defined(INSTANCING_ON)
mediump vec4 u_xlat16_2;
#endif
vec4 u_xlat3;
#if defined(INSTANCING_ON)
#if defined(SampleTexToggle)
mediump vec4 u_xlat16_3;
#endif
float u_xlat4;
bool u_xlatb4;
vec2 u_xlat5;
vec3 u_xlat6;
vec2 u_xlat8;
float u_xlat9;
float u_xlat13;
int u_xlati13;
#else
#if !defined(SampleTexToggle)
mediump vec4 u_xlat16_3;
#endif
vec4 u_xlat4;
#if defined(SampleTexToggle)
mediump vec4 u_xlat16_4;
#endif
vec3 u_xlat5;
vec2 u_xlat6;
#if !defined(SampleTexToggle)
float u_xlat10;
#endif
vec2 u_xlat11;
float u_xlat15;
float u_xlat16;
#endif
void main()
{
#if defined(INSTANCING_ON)
    u_xlat0.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat0.xyz = u_xlat0.xxx * vs_TEXCOORD2.xyz;
#else
    u_xlatb0 = _Color.y>=_Color.z;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat1.xy = _Color.yz;
    u_xlat1.z = float(0.0);
    u_xlat1.w = float(-0.333333343);
    u_xlat2.xy = _Color.zy;
    u_xlat2.z = float(-1.0);
    u_xlat2.w = float(0.666666687);
    u_xlat1 = u_xlat1 + (-u_xlat2);
    u_xlat0 = u_xlat0.xxxx * u_xlat1.xywz + u_xlat2.xywz;
    u_xlatb1 = _Color.x>=u_xlat0.x;
    u_xlat1.x = u_xlatb1 ? 1.0 : float(0.0);
    u_xlat2.z = u_xlat0.w;
    u_xlat0.w = _Color.x;
    u_xlat2.xyw = u_xlat0.wyx;
    u_xlat2 = (-u_xlat0) + u_xlat2;
    u_xlat0 = u_xlat1.xxxx * u_xlat2 + u_xlat0;
    u_xlat1.x = min(u_xlat0.y, u_xlat0.w);
    u_xlat1.x = u_xlat0.x + (-u_xlat1.x);
    u_xlat6.x = u_xlat1.x * 6.0 + 1.00000001e-10;
    u_xlat5.x = (-u_xlat0.y) + u_xlat0.w;
    u_xlat5.x = u_xlat5.x / u_xlat6.x;
    u_xlat5.x = u_xlat5.x + u_xlat0.z;
    u_xlat5.xyz = abs(u_xlat5.xxx) + vec3(1.0, 0.666666687, 0.333333343);
    u_xlat5.xyz = fract(u_xlat5.xyz);
    u_xlat5.xyz = u_xlat5.xyz * vec3(6.0, 6.0, 6.0) + vec3(-3.0, -3.0, -3.0);
    u_xlat5.xyz = abs(u_xlat5.xyz) + vec3(-1.0, -1.0, -1.0);
    u_xlat5.xyz = clamp(u_xlat5.xyz, 0.0, 1.0);
    u_xlat5.xyz = u_xlat5.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat6.x = u_xlat0.x + 1.00000001e-10;
    u_xlat1.x = u_xlat1.x / u_xlat6.x;
    u_xlat1.x = u_xlat1.x * 0.959999979;
    u_xlat5.xyz = u_xlat1.xxx * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat5.xyz * u_xlat0.xxx;
#endif
    u_xlat1.xyz = (-vs_TEXCOORD3.xyz) + _WorldSpaceCameraPos.xyz;
#if defined(INSTANCING_ON)
    u_xlat8.y = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat13 = inversesqrt(u_xlat8.y);
    u_xlat1.xyz = vec3(u_xlat13) * u_xlat1.xyz;
    u_xlati13 = int(vs_SV_InstanceID0) + unity_BaseInstanceID;
    u_xlati13 = int(u_xlati13 << (3 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * unity_Builtins0Array[u_xlati13 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1];
    u_xlat2 = unity_Builtins0Array[u_xlati13 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = unity_Builtins0Array[u_xlati13 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1.x = dot(u_xlat2, u_xlat2);
    u_xlat1.x = inversesqrt(u_xlat1.x);
    u_xlat1.xyz = u_xlat1.xxx * u_xlat2.xyz;
    u_xlat0.x = dot(u_xlat0.xyz, (-u_xlat1.xyz));
    u_xlat0.x = max(u_xlat0.x, 0.0);
    u_xlat0.x = log2(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * PropsArray[u_xlati13 / 8]._RimPower;
    u_xlat0.x = exp2(u_xlat0.x);
    u_xlat4 = abs(vs_TEXCOORD0.y) + -0.100000001;
    u_xlat4 = u_xlat4 * 1.11111116;
    u_xlat4 = clamp(u_xlat4, 0.0, 1.0);
    u_xlat8.x = u_xlat4 * -2.0 + 3.0;
    u_xlat4 = u_xlat4 * u_xlat4;
    u_xlat4 = u_xlat4 * u_xlat8.x;
    u_xlat1.xy = vs_TEXCOORD0.yy + vec2(-1.0, -0.999899983);
    u_xlat8.x = dot(u_xlat1.xx, u_xlat1.xx);
    u_xlat1.x = u_xlat1.y * 11110.7393;
#else
    u_xlat15 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = inversesqrt(u_xlat15);
    u_xlat15 = sqrt(u_xlat15);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToObject[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToObject[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToObject[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat16 = dot(u_xlat1, u_xlat1);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat1.xyz = vec3(u_xlat16) * u_xlat1.xyz;
    u_xlat16 = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat16 = inversesqrt(u_xlat16);
    u_xlat2.xyz = vec3(u_xlat16) * vs_TEXCOORD2.xyz;
    u_xlat1.x = dot(u_xlat2.xyz, (-u_xlat1.xyz));
    u_xlat1.x = max(u_xlat1.x, 0.0);
    u_xlat1.x = log2(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * _RimPower;
    u_xlat1.x = exp2(u_xlat1.x);
    u_xlat6.x = abs(vs_TEXCOORD0.y) + -0.100000001;
    u_xlat6.x = u_xlat6.x * 1.11111116;
    u_xlat6.x = clamp(u_xlat6.x, 0.0, 1.0);
    u_xlat11.x = u_xlat6.x * -2.0 + 3.0;
    u_xlat6.x = u_xlat6.x * u_xlat6.x;
    u_xlat6.x = u_xlat6.x * u_xlat11.x;
    u_xlat11.xy = vs_TEXCOORD0.yy + vec2(-1.0, -0.999899983);
    u_xlat11.x = dot(u_xlat11.xx, u_xlat11.xx);
    u_xlat16 = u_xlat11.y * 11110.7393;
    u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
    u_xlat11.x = sqrt(u_xlat11.x);
    u_xlat11.x = 0.100000001 / u_xlat11.x;
    u_xlat11.x = min(u_xlat11.x, 100000.0);
    u_xlat11.x = u_xlat11.x * _Intensity;
    u_xlat6.x = u_xlat6.x * u_xlat11.x;
    u_xlat11.x = u_xlat11.x * vs_TEXCOORD8;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat1.x = u_xlat1.x * u_xlat6.x;
    u_xlat6.x = vs_TEXCOORD0.x * 3.14159274;
    u_xlat11.x = floor(_Divide);
    u_xlat6.x = dot(u_xlat6.xx, u_xlat11.xx);
    u_xlat6.x = _Time.w * _DivideScroll + u_xlat6.x;
    u_xlat6.x = sin(u_xlat6.x);
    u_xlat6.x = _DividePower * u_xlat6.x + 1.0;
    u_xlat1.x = u_xlat6.x * u_xlat1.x;
    u_xlat1.x = u_xlat1.x * vs_TEXCOORD8;
    u_xlat1.x = u_xlat1.x * 20.0;
#if defined(SampleTexToggle)
    u_xlat3.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat0.x = _LightIndex + 1.0;
    u_xlat0.x = u_xlat0.x * 0.754877687;
    u_xlat0.x = fract(u_xlat0.x);
    u_xlat5.x = vs_TEXCOORD5.y + vs_TEXCOORD5.x;
    u_xlat5.x = u_xlat5.x + vs_TEXCOORD5.z;
    u_xlat0.x = u_xlat0.x + u_xlat5.x;
    u_xlat0.x = fract(u_xlat0.x);
    u_xlat5.x = _Time.x * _NoieMoveSpeed;
    u_xlat5.xy = u_xlat5.xx * vec2(0.5, 0.100000001) + vs_TEXCOORD4.xy;
    u_xlat0.xy = vec2(_WorldPosNoiseRandom) * u_xlat0.xx + u_xlat5.xy;
    u_xlat16_4 = texture(_NoiseTex, u_xlat0.xy);
    u_xlat4 = u_xlat16_4 * u_xlat16_4 + vec4(-1.0, -1.0, -1.0, -1.0);
    u_xlat4 = vec4(vec4(_TexPower, _TexPower, _TexPower, _TexPower)) * u_xlat4 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3.w = 1.0;
    u_xlat3 = u_xlat3 * u_xlat4;
    u_xlat0.x = _SampleScrollSpeed * _Time.x + _SamplePosX;
    u_xlat0.y = _SamplePosY;
    u_xlat16_4 = texture(_SampleTex, u_xlat0.xy);
    u_xlat3 = u_xlat3 * u_xlat16_4;
    u_xlat0.xyz = u_xlat2.xyz * u_xlat16_4.xyz;
#else
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat1.x = _LightIndex + 1.0;
    u_xlat1.x = u_xlat1.x * 0.754877687;
    u_xlat1.x = fract(u_xlat1.x);
    u_xlat6.x = vs_TEXCOORD5.y + vs_TEXCOORD5.x;
    u_xlat6.x = u_xlat6.x + vs_TEXCOORD5.z;
    u_xlat1.x = u_xlat1.x + u_xlat6.x;
    u_xlat1.x = fract(u_xlat1.x);
    u_xlat6.x = _Time.x * _NoieMoveSpeed;
    u_xlat6.xy = u_xlat6.xx * vec2(0.5, 0.100000001) + vs_TEXCOORD4.xy;
    u_xlat1.xy = vec2(_WorldPosNoiseRandom) * u_xlat1.xx + u_xlat6.xy;
    u_xlat16_3 = texture(_NoiseTex, u_xlat1.xy);
    u_xlat3 = u_xlat16_3 * u_xlat16_3 + vec4(-1.0, -1.0, -1.0, -1.0);
    u_xlat3 = vec4(vec4(_TexPower, _TexPower, _TexPower, _TexPower)) * u_xlat3 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xyz;
#endif
    u_xlat1.x = vs_TEXCOORD3.y * _GradPower + (-_GradHeight);
#endif
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
#if defined(INSTANCING_ON)
    u_xlat8.xy = sqrt(u_xlat8.xy);
    u_xlat8.x = 0.100000001 / u_xlat8.x;
    u_xlat8.x = min(u_xlat8.x, 100000.0);
    u_xlat5.x = u_xlat8.x * 20.0;
    u_xlat0.z = u_xlat8.x * PropsArray[u_xlati13 / 8]._Intensity;
    u_xlat5.x = u_xlat5.x * PropsArray[u_xlati13 / 8]._Intensity;
    u_xlat4 = u_xlat4 * u_xlat5.x;
    u_xlat0.x = u_xlat0.x * u_xlat4;
    u_xlat4 = vs_TEXCOORD0.x * 3.14159274;
    u_xlat5.x = floor(PropsArray[u_xlati13 / 8]._Divide);
    u_xlat4 = dot(vec2(u_xlat4), u_xlat5.xx);
    u_xlat4 = _Time.w * PropsArray[u_xlati13 / 8]._DivideScroll + u_xlat4;
    u_xlat4 = sin(u_xlat4);
    u_xlat4 = PropsArray[u_xlati13 / 8]._DividePower * u_xlat4 + 1.0;
    u_xlat0.x = u_xlat4 * u_xlat0.x;
    u_xlat0.xz = u_xlat0.xz * vec2(vs_TEXCOORD8);
    u_xlat2.z = float(-1.0);
    u_xlat2.w = float(0.666666687);
    u_xlat3.z = float(0.0);
    u_xlat3.w = float(-0.333333343);
    u_xlat3.xy = PropsArray[u_xlati13 / 8]._Color.yz;
    u_xlat2.xy = PropsArray[u_xlati13 / 8]._Color.zy;
    u_xlat3 = (-u_xlat2) + u_xlat3;
    u_xlatb4 = PropsArray[u_xlati13 / 8]._Color.y>=PropsArray[u_xlati13 / 8]._Color.z;
    u_xlat4 = u_xlatb4 ? 1.0 : float(0.0);
    u_xlat2 = vec4(u_xlat4) * u_xlat3 + u_xlat2;
    u_xlat3.xyz = u_xlat2.xyw;
    u_xlat3.w = PropsArray[u_xlati13 / 8]._Color.x;
    u_xlat2.xyw = u_xlat3.wyx;
    u_xlatb4 = PropsArray[u_xlati13 / 8]._Color.x>=u_xlat3.x;
    u_xlat4 = u_xlatb4 ? 1.0 : float(0.0);
    u_xlat2 = (-u_xlat3) + u_xlat2;
    u_xlat2 = vec4(u_xlat4) * u_xlat2 + u_xlat3;
    u_xlat4 = min(u_xlat2.y, u_xlat2.w);
    u_xlat4 = (-u_xlat4) + u_xlat2.x;
    u_xlat5.x = u_xlat4 * 6.0 + 1.00000001e-10;
    u_xlat9 = (-u_xlat2.y) + u_xlat2.w;
    u_xlat5.x = u_xlat9 / u_xlat5.x;
    u_xlat5.x = u_xlat5.x + u_xlat2.z;
    u_xlat6.xyz = abs(u_xlat5.xxx) + vec3(1.0, 0.666666687, 0.333333343);
    u_xlat6.xyz = fract(u_xlat6.xyz);
    u_xlat6.xyz = u_xlat6.xyz * vec3(6.0, 6.0, 6.0) + vec3(-3.0, -3.0, -3.0);
    u_xlat6.xyz = abs(u_xlat6.xyz) + vec3(-1.0, -1.0, -1.0);
    u_xlat6.xyz = clamp(u_xlat6.xyz, 0.0, 1.0);
    u_xlat6.xyz = u_xlat6.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat5.x = u_xlat2.x + 1.00000001e-10;
    u_xlat4 = u_xlat4 / u_xlat5.x;
    u_xlat4 = u_xlat4 * 0.959999979;
    u_xlat6.xyz = vec3(u_xlat4) * u_xlat6.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat6.xyz * u_xlat2.xxx;
    u_xlat3.xyz = u_xlat0.xxx * u_xlat2.xyz;
    u_xlat0.xyz = u_xlat0.zzz * u_xlat2.xyz;
#if defined(SampleTexToggle)
    u_xlat3.w = 1.0;
#endif
    u_xlat5.x = vs_TEXCOORD5.y + vs_TEXCOORD5.x;
    u_xlat5.x = u_xlat5.x + vs_TEXCOORD5.z;
    u_xlat9 = 1.0 + PropsArray[u_xlati13 / 8]._LightIndex;
    u_xlat9 = u_xlat9 * 0.754877687;
    u_xlat9 = fract(u_xlat9);
    u_xlat5.x = u_xlat9 + u_xlat5.x;
    u_xlat5.x = fract(u_xlat5.x);
    u_xlat2.xy = _Time.xx * vec2(0.5, 0.100000001);
    u_xlat2.xy = u_xlat2.xy * vec2(vec2(PropsArray[u_xlati13 / 8]._NoieMoveSpeed, PropsArray[u_xlati13 / 8]._NoieMoveSpeed)) + vs_TEXCOORD4.xy;
    u_xlat5.xy = vec2(PropsArray[u_xlati13 / 8]._WorldPosNoiseRandom) * u_xlat5.xx + u_xlat2.xy;
    u_xlat16_2 = texture(_NoiseTex, u_xlat5.xy);
    u_xlat2 = u_xlat16_2 * u_xlat16_2 + vec4(-1.0, -1.0, -1.0, -1.0);
    u_xlat2 = vec4(vec4(PropsArray[u_xlati13 / 8]._TexPower, PropsArray[u_xlati13 / 8]._TexPower, PropsArray[u_xlati13 / 8]._TexPower, PropsArray[u_xlati13 / 8]._TexPower)) * u_xlat2 + vec4(1.0, 1.0, 1.0, 1.0);
#if defined(SampleTexToggle)
    u_xlat2 = u_xlat2 * u_xlat3;
    u_xlat3.x = PropsArray[u_xlati13 / 8]._SampleScrollSpeed * _Time.x + PropsArray[u_xlati13 / 8]._SamplePosX;
    u_xlat3.y = PropsArray[u_xlati13 / 8]._SamplePosY;
    u_xlat16_3 = texture(_SampleTex, u_xlat3.xy);
    u_xlat2 = u_xlat2 * u_xlat16_3;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
#else
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
#endif
    u_xlat5.x = vs_TEXCOORD3.y * PropsArray[u_xlati13 / 8]._GradPower + (-PropsArray[u_xlati13 / 8]._GradHeight);
    u_xlat5.x = clamp(u_xlat5.x, 0.0, 1.0);
    u_xlat5.x = u_xlat5.x + -1.0;
    u_xlat5.x = PropsArray[u_xlati13 / 8]._GradOn * u_xlat5.x + 1.0;
#if defined(SampleTexToggle)
    u_xlat2.xyz = u_xlat5.xxx * u_xlat2.xyz;
#else
    u_xlat2.xyz = u_xlat5.xxx * u_xlat3.xyz;
#endif
    u_xlat3.w = 1.0;
    u_xlat5.x = u_xlat8.y * 0.300000012;
    u_xlat0.w = u_xlat8.y + u_xlat8.y;
    u_xlat3.xyz = min(u_xlat5.xxx, vec3(1.0, 1.0, 1.0));
    u_xlat2 = u_xlat2 * u_xlat3;
    u_xlat5.x = u_xlat1.x * -2.0 + 3.0;
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
    u_xlat1.x = u_xlat1.x * u_xlat5.x;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat3.xyz = u_xlat0.xyz * vec3(0.000300000014, 0.000300000014, 0.000300000014);
    u_xlat3.w = 1.0;
    u_xlat0.xy = _WorldSpaceCameraPos.yy * unity_Builtins0Array[u_xlati13 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xz;
    u_xlat0.xy = unity_Builtins0Array[u_xlati13 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xz * _WorldSpaceCameraPos.xx + u_xlat0.xy;
    u_xlat0.xy = unity_Builtins0Array[u_xlati13 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xz * _WorldSpaceCameraPos.zz + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.xy + unity_Builtins0Array[u_xlati13 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[3].xz;
    u_xlat0.x = dot(u_xlat0.xy, u_xlat0.xy);
#else
    u_xlat1.x = u_xlat1.x + -1.0;
    u_xlat1.x = _GradOn * u_xlat1.x + 1.0;
#if defined(SampleTexToggle)
    u_xlat3.xyz = u_xlat1.xxx * u_xlat3.xyz;
    u_xlat2.w = 1.0;
    u_xlat1.x = u_xlat15 * 0.300000012;
    u_xlat0.w = u_xlat15 + u_xlat15;
    u_xlat2.xyz = min(u_xlat1.xxx, vec3(1.0, 1.0, 1.0));
    u_xlat2 = u_xlat2 * u_xlat3;
    u_xlat1.x = u_xlat16 * -2.0 + 3.0;
    u_xlat6.x = u_xlat16 * u_xlat16;
    u_xlat1.x = u_xlat6.x * u_xlat1.x;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat1.xyz = u_xlat0.xyz * vec3(0.000300000014, 0.000300000014, 0.000300000014);
    u_xlat0.xy = _WorldSpaceCameraPos.yy * hlslcc_mtx4x4unity_WorldToObject[1].xz;
    u_xlat0.xy = hlslcc_mtx4x4unity_WorldToObject[0].xz * _WorldSpaceCameraPos.xx + u_xlat0.xy;
    u_xlat0.xy = hlslcc_mtx4x4unity_WorldToObject[2].xz * _WorldSpaceCameraPos.zz + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.xy + hlslcc_mtx4x4unity_WorldToObject[3].xz;
    u_xlat0.x = dot(u_xlat0.xy, u_xlat0.xy);
#else
    u_xlat3.xyz = u_xlat0.xyz * u_xlat1.xxx;
    u_xlat4.w = 1.0;
    u_xlat0.x = u_xlat15 * 0.300000012;
    u_xlat0.y = u_xlat15 + u_xlat15;
    u_xlat4.xyz = min(u_xlat0.xxx, vec3(1.0, 1.0, 1.0));
    u_xlat3 = u_xlat3 * u_xlat4;
    u_xlat0.x = u_xlat16 * -2.0 + 3.0;
    u_xlat10 = u_xlat16 * u_xlat16;
    u_xlat0.x = u_xlat10 * u_xlat0.x;
    u_xlat0.xzw = u_xlat0.xxx * u_xlat2.xyz;
    u_xlat1.xyz = u_xlat0.xzw * vec3(0.000300000014, 0.000300000014, 0.000300000014);
    u_xlat0.xz = _WorldSpaceCameraPos.yy * hlslcc_mtx4x4unity_WorldToObject[1].xz;
    u_xlat0.xz = hlslcc_mtx4x4unity_WorldToObject[0].xz * _WorldSpaceCameraPos.xx + u_xlat0.xz;
    u_xlat0.xz = hlslcc_mtx4x4unity_WorldToObject[2].xz * _WorldSpaceCameraPos.zz + u_xlat0.xz;
    u_xlat0.xz = u_xlat0.xz + hlslcc_mtx4x4unity_WorldToObject[3].xz;
    u_xlat0.x = dot(u_xlat0.xz, u_xlat0.xz);
#endif
#endif
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = 0.600000024 / u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, 1.0);
#if defined(INSTANCING_ON)
    u_xlat0.xw = min(u_xlat0.xw, vec2(3.0, 1.0));
    u_xlat2 = u_xlat2 * u_xlat0.xxxx + u_xlat3;
    u_xlat0.x = u_xlat0.w * -2.0 + 3.0;
    u_xlat4 = u_xlat0.w * u_xlat0.w;
    u_xlat0.x = u_xlat4 * u_xlat0.x;
#else
#if defined(SampleTexToggle)
    u_xlat0.xw = min(u_xlat0.xw, vec2(3.0, 1.0));
#else
    u_xlat0.xy = min(u_xlat0.xy, vec2(3.0, 1.0));
#endif
    u_xlat1.w = 1.0;
#if defined(SampleTexToggle)
    u_xlat1 = u_xlat2 * u_xlat0.xxxx + u_xlat1;
    u_xlat0.x = u_xlat0.w * -2.0 + 3.0;
    u_xlat5.x = u_xlat0.w * u_xlat0.w;
#else
    u_xlat1 = u_xlat3 * u_xlat0.xxxx + u_xlat1;
    u_xlat0.x = u_xlat0.y * -2.0 + 3.0;
    u_xlat5.x = u_xlat0.y * u_xlat0.y;
#endif
    u_xlat0.x = u_xlat5.x * u_xlat0.x;
#endif
    u_xlat0.xyz = min(u_xlat0.xxx, vec3(1.0, 1.0, 1.0));
    u_xlat0.w = 1.0;
#if defined(INSTANCING_ON)
    u_xlat0 = u_xlat0 * u_xlat2;
#else
    u_xlat0 = u_xlat0 * u_xlat1;
#endif
    u_xlat0 = max(u_xlat0, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = min(u_xlat0, vec4(3.0, 3.0, 3.0, 3.0));
    u_xlat1.x = vs_TEXCOORD6.z + (-_ProjectionParams.y);
#if defined(INSTANCING_ON)
    u_xlat5.xy = vec2(1.0, 1.0) / vec2(PropsArray[u_xlati13 / 8]._cameraNearSoftRange, PropsArray[u_xlati13 / 8]._bottomSoftRange);
    u_xlat1.w = (-PropsArray[u_xlati13 / 8]._ConeLength) * -5.0 + vs_TEXCOORD7;
    u_xlat1.xz = u_xlat5.xy * u_xlat1.xw;
    u_xlat1.xz = clamp(u_xlat1.xz, 0.0, 1.0);
    u_xlat5.x = u_xlat1.x * -2.0 + 3.0;
#else
    u_xlat6.xy = vec2(1.0, 1.0) / vec2(_cameraNearSoftRange, _bottomSoftRange);
    u_xlat1.x = u_xlat6.x * u_xlat1.x;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat6.x = u_xlat1.x * -2.0 + 3.0;
#endif
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
#if defined(INSTANCING_ON)
    u_xlat1.x = u_xlat1.x * u_xlat5.x;
#else
    u_xlat1.x = u_xlat1.x * u_xlat6.x;
#endif
    u_xlat0 = u_xlat0 * u_xlat1.xxxx;
#if defined(INSTANCING_ON)
    u_xlat1.x = u_xlat1.z * -2.0 + 3.0;
    u_xlat5.x = u_xlat1.z * u_xlat1.z;
    u_xlat1.x = u_xlat5.x * u_xlat1.x;
#else
    u_xlat1.x = (-_ConeLength) * -5.0 + vs_TEXCOORD7;
    u_xlat1.x = u_xlat6.y * u_xlat1.x;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat6.x = u_xlat1.x * -2.0 + 3.0;
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
    u_xlat1.x = u_xlat1.x * u_xlat6.x;
#endif
    u_xlat0 = u_xlat0 * u_xlat1.xxxx;
    u_xlat0 = (uint((gl_FrontFacing ? 0xffffffffu : uint(0))) != uint(0)) ? vec4(0.0, 0.0, 0.0, 0.0) : u_xlat0;
    SV_Target0 = u_xlat0;
    return;
}
#endif
			ENDGLSL
		}
	}
}
