// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Live/Unlit/SlideLine"
{
	Properties
	{
		_MainTex("Texture", 2D) = "white" {}
		_GradientTex("Gradient Texture", 2D) = "white" {}
		_Color("Main Color", Color) = (1, 1, 1, 1)
		_ZMin("Z Mask Min", Float) = 0
		_ZMax("Z Mask Max", Float) = 1
		_GradientState("Gradient State", Float) = 1
		_GlowIntensity("サイド発光の強さ", Range(0, 1)) = 0
		_GlowFalloff("サイド発光のボケ足", Range(0.1, 5)) = 1
		_GlowWidth("サイド発光の幅", Range(0.05, 1)) = 1
		[HDR] _GlowColor("サイド発光の色", Color) = (1, 1, 1, 1)
		_GlowDisabledScale("Disable時の発光倍率", Range(0, 1)) = 1
		_GlowEnabledScale("通常時の発光倍率", Range(0, 1)) = 1
		_GlowPressedScale("タップ中の発光倍率", Range(0, 1)) = 1
	}
	SubShader
	{
		Tags { "IGNOREPROJECTOR"="true" "QUEUE"="Transparent" "RenderType"="Transparent" }
		LOD 100
		Pass
		{
			Tags { "IGNOREPROJECTOR"="true" "QUEUE"="Transparent" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
			ZWrite Off
			Stencil
			{
				Ref 1
				Comp NotEqual
			}
			GLSLPROGRAM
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
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
in highp vec2 in_TEXCOORD2;
in highp vec2 in_TEXCOORD3;
in highp vec2 in_TEXCOORD4;
highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD1;
out highp vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD2;
out highp vec2 vs_TEXCOORD3;
out highp vec2 vs_TEXCOORD4;
out highp vec2 vs_TEXCOORD5;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1.xy = in_TEXCOORD1.xy;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_TEXCOORD2.xy = in_TEXCOORD2.xy;
    vs_TEXCOORD3.xy = in_TEXCOORD3.xy;
    vs_TEXCOORD4.xy = in_TEXCOORD4.xy;
    vs_TEXCOORD5.xy = in_POSITION0.xz;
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
uniform 	mediump vec4 _Color;
uniform 	float _ZMin;
uniform 	float _ZMax;
uniform 	float _GradientState;
uniform 	float _GlowIntensity;
uniform 	float _GlowFalloff;
uniform 	float _GlowWidth;
uniform 	mediump vec4 _GlowColor;
uniform 	float _GlowDisabledScale;
uniform 	float _GlowEnabledScale;
uniform 	float _GlowPressedScale;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _GradientTex;
in highp  vec2 vs_TEXCOORD1;
in highp  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD2;
in highp  vec2 vs_TEXCOORD3;
in highp  vec2 vs_TEXCOORD4;
in highp  vec2 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec3 u_xlat16_0;
bool u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
float u_xlat7;
bool u_xlatb7;
vec2 u_xlat8;
bvec2 u_xlatb8;
float u_xlat14;
float u_xlat15;
vec2 u_xlat16;
float u_xlat21;
bool u_xlatb21;
float u_xlat22;
bool u_xlatb22;
mediump float u_xlat16_24;
void main()
{
    u_xlatb0 = vs_TEXCOORD5.y<_ZMin;
    u_xlatb7 = _ZMax<vs_TEXCOORD5.y;
    u_xlatb0 = u_xlatb7 || u_xlatb0;
    if(u_xlatb0){discard;}
    u_xlat0.x = (-vs_TEXCOORD1.x) + vs_TEXCOORD5.x;
    u_xlat7 = vs_TEXCOORD2.x + (-vs_TEXCOORD5.x);
    u_xlat14 = (-vs_TEXCOORD3.x) + vs_TEXCOORD4.x;
    u_xlat7 = u_xlat7 + u_xlat0.x;
    u_xlatb21 = 9.99999975e-06<u_xlat7;
    u_xlat0.x = u_xlat0.x / u_xlat7;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (u_xlatb21) ? u_xlat0.x : 0.5;
    u_xlat0.x = u_xlat14 * u_xlat0.x + vs_TEXCOORD3.x;
    u_xlat0.y = vs_TEXCOORD4.y;
    u_xlat16_1 = texture(_MainTex, u_xlat0.xy);
    u_xlat0.xy = u_xlat0.xy + vec2(0.0, 0.166666001);
    u_xlat16_0.xyz = texture(_MainTex, u_xlat0.xy).xyz;
    u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_0.xyz;
    u_xlat0.xyz = vs_TEXCOORD3.yyy * u_xlat0.xyz + u_xlat16_1.xyz;
    u_xlat1.x = vs_COLOR0.x;
    u_xlat1.y = _GradientState * 0.333333343 + 0.166666672;
    u_xlat16_2 = texture(_GradientTex, u_xlat1.xy);
    u_xlat16_3.xyz = u_xlat16_2.xyz * _Color.xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
    u_xlat16_24 = u_xlat16_1.w * _Color.w;
    u_xlat21 = u_xlat16_24 * vs_COLOR0.w;
    u_xlat21 = u_xlat16_2.w * u_xlat21;
    u_xlat1.x = max(_GlowWidth, 0.00100000005);
    u_xlat1.x = vs_COLOR0.y / u_xlat1.x;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.x = log2(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * _GlowFalloff;
    u_xlat1.x = exp2(u_xlat1.x);
    u_xlatb8.xy = greaterThanEqual(vec4(vec4(_GradientState, _GradientState, _GradientState, _GradientState)), vec4(0.5, 1.5, 0.0, 0.0)).xy;
    u_xlat8.x = u_xlatb8.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb8.y ? float(1.0) : 0.0;
;
    u_xlat22 = (-_GlowDisabledScale) + _GlowEnabledScale;
    u_xlat8.x = u_xlat8.x * u_xlat22 + _GlowDisabledScale;
    u_xlat22 = (-u_xlat8.x) + _GlowPressedScale;
    u_xlat8.x = u_xlat8.y * u_xlat22 + u_xlat8.x;
    u_xlat1.x = u_xlat1.x * _GlowIntensity;
    u_xlat15 = u_xlat8.x * u_xlat1.x;
    u_xlatb22 = u_xlat16_4.y>=u_xlat16_4.z;
    u_xlat22 = u_xlatb22 ? 1.0 : float(0.0);
    u_xlat2.xy = u_xlat0.yz * u_xlat16_3.yz + (-u_xlat16_4.zy);
    u_xlat16.x = float(1.0);
    u_xlat16.y = float(-1.0);
    u_xlat2.xy = vec2(u_xlat22) * u_xlat2.xy;
    u_xlat5.xy = u_xlat0.zy * u_xlat16_3.zy + u_xlat2.xy;
    u_xlat5.zw = vec2(u_xlat22) * u_xlat16.xy + vec2(-1.0, 0.666666687);
    u_xlatb7 = u_xlat16_4.x>=u_xlat5.x;
    u_xlat7 = u_xlatb7 ? 1.0 : float(0.0);
    u_xlat2.xyz = (-u_xlat5.xyw);
    u_xlat2.w = (-u_xlat16_4.x);
    u_xlat6.x = u_xlat0.x * u_xlat16_3.x + u_xlat2.x;
    u_xlat6.yzw = u_xlat2.yzw + u_xlat5.yzx;
    u_xlat2.xyz = vec3(u_xlat7) * u_xlat6.xyz + u_xlat5.xyw;
    u_xlat0.x = u_xlat7 * u_xlat6.w + u_xlat16_4.x;
    u_xlat7 = min(u_xlat2.y, u_xlat0.x);
    u_xlat7 = (-u_xlat7) + u_xlat2.x;
    u_xlat0.x = (-u_xlat2.y) + u_xlat0.x;
    u_xlat14 = u_xlat7 * 6.0 + 1.00000001e-10;
    u_xlat0.x = u_xlat0.x / u_xlat14;
    u_xlat0.x = u_xlat0.x + u_xlat2.z;
    u_xlat14 = u_xlat2.x + 1.00000001e-10;
    u_xlat7 = u_xlat7 / u_xlat14;
    u_xlat7 = (-u_xlat1.x) * u_xlat8.x + u_xlat7;
    u_xlat7 = clamp(u_xlat7, 0.0, 1.0);
    u_xlat14 = u_xlat1.x * u_xlat8.x + u_xlat2.x;
    u_xlat14 = clamp(u_xlat14, 0.0, 1.0);
    u_xlat1.xyw = abs(u_xlat0.xxx) + vec3(1.0, 0.666666687, 0.333333343);
    u_xlat1.xyw = fract(u_xlat1.xyw);
    u_xlat1.xyw = u_xlat1.xyw * vec3(6.0, 6.0, 6.0) + vec3(-3.0, -3.0, -3.0);
    u_xlat1.xyw = abs(u_xlat1.xyw) + vec3(-1.0, -1.0, -1.0);
    u_xlat1.xyw = clamp(u_xlat1.xyw, 0.0, 1.0);
    u_xlat1.xyw = u_xlat1.xyw + vec3(-1.0, -1.0, -1.0);
    u_xlat1.xyw = vec3(u_xlat7) * u_xlat1.xyw + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat14) * u_xlat1.xyw;
    u_xlat0.xyz = (-vec3(u_xlat14)) * u_xlat1.xyw + _GlowColor.xyz;
    u_xlat2.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat2.xyz;
    u_xlat0.x = u_xlat16_24 * vs_COLOR0.w + (-u_xlat21);
    u_xlat0.x = u_xlat15 * u_xlat0.x + u_xlat21;
    u_xlat7 = (-vs_TEXCOORD1.x) + vs_TEXCOORD2.x;
    u_xlat14 = (-vs_COLOR0.y) + 1.0;
    u_xlat14 = u_xlat7 * u_xlat14;
    u_xlat21 = dFdx(u_xlat14);
    u_xlat1.x = dFdy(u_xlat14);
    u_xlat21 = abs(u_xlat21) + abs(u_xlat1.x);
    u_xlat21 = max(u_xlat21, 9.99999975e-06);
    u_xlat14 = u_xlat14 / u_xlat21;
    u_xlat14 = clamp(u_xlat14, 0.0, 1.0);
    u_xlatb7 = 9.99999975e-06<u_xlat7;
    u_xlat7 = (u_xlatb7) ? u_xlat14 : 1.0;
    u_xlat2.w = u_xlat7 * u_xlat0.x;
    SV_Target0 = u_xlat2;
    return;
}
#endif
			ENDGLSL
		}
	}
	Fallback "Legacy Shaders/VertexLit"
}
