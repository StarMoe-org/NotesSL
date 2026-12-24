// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Adv/GaussianBlur"
{
	Properties
	{
		_MainTex("Texture", 2D) = "white" {}
		_BlurSize("Blur Size", Range(0, 10)) = 1
	}
	SubShader
	{
		Tags { "QUEUE"="Transparent" "RenderType"="Opaque" }
		Pass
		{
			Name "Horizontal"
			Tags { "QUEUE"="Transparent" "RenderType"="Opaque" }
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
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
uniform 	vec4 _MainTex_TexelSize;
uniform 	float _BlurSize;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out highp vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
vec2 u_xlat9;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = _MainTex_TexelSize.x * _BlurSize;
    u_xlat1.y = float(0.0);
    u_xlat9.y = float(0.0);
    u_xlat2.xy = u_xlat1.xy + vs_TEXCOORD0.xy;
    u_xlat16_2 = texture(_MainTex, u_xlat2.xy);
    u_xlat2 = u_xlat16_2 * vec4(0.194594607, 0.194594607, 0.194594607, 0.194594607);
    u_xlat0 = u_xlat16_0 * vec4(0.227026999, 0.227026999, 0.227026999, 0.227026999) + u_xlat2;
    u_xlat2.xy = (-u_xlat1.xy) + vs_TEXCOORD0.xy;
    u_xlat16_2 = texture(_MainTex, u_xlat2.xy);
    u_xlat0 = u_xlat16_2 * vec4(0.194594607, 0.194594607, 0.194594607, 0.194594607) + u_xlat0;
    u_xlat9.x = u_xlat1.x * 2.0;
    u_xlat2.xz = u_xlat1.xx * vec2(3.0, 4.0);
    u_xlat1.xy = u_xlat9.xy + vs_TEXCOORD0.xy;
    u_xlat9.xy = (-u_xlat9.xy) + vs_TEXCOORD0.xy;
    u_xlat16_3 = texture(_MainTex, u_xlat9.xy);
    u_xlat16_1 = texture(_MainTex, u_xlat1.xy);
    u_xlat0 = u_xlat16_1 * vec4(0.121621601, 0.121621601, 0.121621601, 0.121621601) + u_xlat0;
    u_xlat0 = u_xlat16_3 * vec4(0.121621601, 0.121621601, 0.121621601, 0.121621601) + u_xlat0;
    u_xlat2.y = float(0.0);
    u_xlat2.w = float(0.0);
    u_xlat1 = u_xlat2 + vs_TEXCOORD0.xyxy;
    u_xlat2 = (-u_xlat2) + vs_TEXCOORD0.xyxy;
    u_xlat16_3 = texture(_MainTex, u_xlat1.xy);
    u_xlat16_1 = texture(_MainTex, u_xlat1.zw);
    u_xlat0 = u_xlat16_3 * vec4(0.0540539995, 0.0540539995, 0.0540539995, 0.0540539995) + u_xlat0;
    u_xlat16_3 = texture(_MainTex, u_xlat2.xy);
    u_xlat16_2 = texture(_MainTex, u_xlat2.zw);
    u_xlat0 = u_xlat16_3 * vec4(0.0540539995, 0.0540539995, 0.0540539995, 0.0540539995) + u_xlat0;
    u_xlat0 = u_xlat16_1 * vec4(0.0162160005, 0.0162160005, 0.0162160005, 0.0162160005) + u_xlat0;
    SV_Target0 = u_xlat16_2 * vec4(0.0162160005, 0.0162160005, 0.0162160005, 0.0162160005) + u_xlat0;
    return;
}
#endif
			ENDGLSL
		}
		Pass
		{
			Name "Vertical"
			Tags { "QUEUE"="Transparent" "RenderType"="Opaque" }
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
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
uniform 	vec4 _MainTex_TexelSize;
uniform 	float _BlurSize;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out highp vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec4 u_xlat16_4;
vec2 u_xlat6;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.x = 0.0;
    u_xlat1.y = _MainTex_TexelSize.y * _BlurSize;
    u_xlat2.xy = u_xlat1.xy + vs_TEXCOORD0.xy;
    u_xlat1.xw = (-u_xlat1.xy) + vs_TEXCOORD0.xy;
    u_xlat16_3 = texture(_MainTex, u_xlat1.xw);
    u_xlat16_2 = texture(_MainTex, u_xlat2.xy);
    u_xlat2 = u_xlat16_2 * vec4(0.194594607, 0.194594607, 0.194594607, 0.194594607);
    u_xlat0 = u_xlat16_0 * vec4(0.227026999, 0.227026999, 0.227026999, 0.227026999) + u_xlat2;
    u_xlat0 = u_xlat16_3 * vec4(0.194594607, 0.194594607, 0.194594607, 0.194594607) + u_xlat0;
    u_xlat1.z = _BlurSize;
    u_xlat2 = u_xlat1.zyzy * vec4(0.0, 2.0, 0.0, 3.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3 = texture(_MainTex, u_xlat2.xy);
    u_xlat16_2 = texture(_MainTex, u_xlat2.zw);
    u_xlat0 = u_xlat16_3 * vec4(0.121621601, 0.121621601, 0.121621601, 0.121621601) + u_xlat0;
    u_xlat3 = (-u_xlat1.zyzy) * vec4(0.0, 2.0, 0.0, 3.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_4 = texture(_MainTex, u_xlat3.xy);
    u_xlat16_3 = texture(_MainTex, u_xlat3.zw);
    u_xlat0 = u_xlat16_4 * vec4(0.121621601, 0.121621601, 0.121621601, 0.121621601) + u_xlat0;
    u_xlat0 = u_xlat16_2 * vec4(0.0540539995, 0.0540539995, 0.0540539995, 0.0540539995) + u_xlat0;
    u_xlat0 = u_xlat16_3 * vec4(0.0540539995, 0.0540539995, 0.0540539995, 0.0540539995) + u_xlat0;
    u_xlat1.xw = u_xlat1.zy * vec2(0.0, 4.0) + vs_TEXCOORD0.xy;
    u_xlat6.xy = (-u_xlat1.zy) * vec2(0.0, 4.0) + vs_TEXCOORD0.xy;
    u_xlat16_2 = texture(_MainTex, u_xlat6.xy);
    u_xlat16_1 = texture(_MainTex, u_xlat1.xw);
    u_xlat0 = u_xlat16_1 * vec4(0.0162160005, 0.0162160005, 0.0162160005, 0.0162160005) + u_xlat0;
    SV_Target0 = u_xlat16_2 * vec4(0.0162160005, 0.0162160005, 0.0162160005, 0.0162160005) + u_xlat0;
    return;
}
#endif
			ENDGLSL
		}
	}
}
