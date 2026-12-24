// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Hidden/CompositeRectBlit"
{
	Properties
	{
		_MainTex("Texture", 2D) = "white" {}
		_Tint("Tint Color", Color) = (1, 1, 1, 1)
		_RectMin("Rect Min", Vector) = (0, 0, 0, 0)
		_RectMax("Rect Max", Vector) = (1, 1, 0, 0)
	}
	SubShader
	{
		Tags { "QUEUE"="Overlay" "RenderType"="Transparent" }
		Pass
		{
			Name "CompositeRect"
			Tags { "QUEUE"="Overlay" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
			ZTest Always
			ZWrite Off
			Cull Off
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
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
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
uniform 	vec4 _Tint;
uniform 	vec4 _RectMin;
uniform 	vec4 _RectMax;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
bvec2 u_xlatb0;
vec2 u_xlat2;
bvec2 u_xlatb2;
void main()
{
    u_xlatb0.xy = lessThan(vs_TEXCOORD0.xyxx, _RectMin.xyxx).xy;
    u_xlatb2.xy = lessThan(_RectMax.xyxy, vs_TEXCOORD0.xyxy).xy;
    u_xlatb0.x = u_xlatb2.x || u_xlatb0.x;
    u_xlatb0.x = u_xlatb0.y || u_xlatb0.x;
    u_xlatb0.x = u_xlatb2.y || u_xlatb0.x;
    if(u_xlatb0.x){discard;}
    u_xlat0.xy = (-_RectMin.xy) + _RectMax.xy;
    u_xlat0.xy = max(u_xlat0.xy, vec2(9.99999975e-06, 9.99999975e-06));
    u_xlat2.xy = vs_TEXCOORD0.xy + (-_RectMin.xy);
    u_xlat0.xy = u_xlat2.xy / u_xlat0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 * _Tint;
    SV_Target0 = u_xlat0;
    return;
}
#endif
			ENDGLSL
		}
	}
}
