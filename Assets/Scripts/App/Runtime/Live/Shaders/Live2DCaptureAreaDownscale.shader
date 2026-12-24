// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Hidden/App/Live2DCaptureAreaDownscale"
{
	Properties
	{
		_MainTex("Texture", 2D) = "white" {}
	}
	SubShader
	{
		Pass
		{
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
in mediump vec2 in_TEXCOORD0;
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
uniform 	vec4 _AreaDownscaleTaps;
uniform 	float _AreaDownscalePremultiply;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
ivec2 u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
ivec2 u_xlati1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_5;
vec3 u_xlat6;
bool u_xlatb14;
int u_xlati15;
int u_xlati17;
int u_xlati21;
int u_xlati22;
bool u_xlatb22;
bool u_xlatb24;
void main()
{
    u_xlati0.xy = ivec2(_AreaDownscaleTaps.xy);
    u_xlati0.xy = min(u_xlati0.xy, ivec2(8, 8));
    u_xlatb14 = _AreaDownscalePremultiply!=0.0;
    u_xlati1.xy = u_xlati0.xy + ivec2(int(0xFFFFFFFFu), int(0xFFFFFFFFu));
    u_xlat1.xy = vec2(u_xlati1.xy);
    u_xlat1.xy = u_xlat1.xy * _AreaDownscaleTaps.zw;
    u_xlat1.xy = (-u_xlat1.xy) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
    u_xlat2.x = float(0.0);
    u_xlat2.y = float(0.0);
    u_xlat2.z = float(0.0);
    u_xlat2.w = float(0.0);
    u_xlati21 = 0;
    for(int u_xlati_loop_1 = 0 ; u_xlati_loop_1<8 ; u_xlati_loop_1++)
    {
        u_xlatb22 = u_xlati_loop_1>=u_xlati0.y;
        if(u_xlatb22){
            break;
        }
        u_xlat3.y = float(u_xlati_loop_1);
        u_xlat4 = u_xlat2;
        u_xlati22 = u_xlati21;
        for(int u_xlati_loop_2 = 0 ; u_xlati_loop_2<8 ; u_xlati_loop_2++)
        {
            u_xlatb24 = u_xlati_loop_2>=u_xlati0.x;
            if(u_xlatb24){
                break;
            }
            u_xlat3.x = float(u_xlati_loop_2);
            u_xlat3.xw = _AreaDownscaleTaps.zw * u_xlat3.xy + u_xlat1.xy;
            u_xlat16_5 = texture(_MainTex, u_xlat3.xw);
            u_xlat6.xyz = u_xlat16_5.www * u_xlat16_5.xyz;
            u_xlat16_5.xyz = (bool(u_xlatb14)) ? u_xlat6.xyz : u_xlat16_5.xyz;
            u_xlat4 = u_xlat4 + u_xlat16_5;
            u_xlati22 = u_xlati22 + 1;
        }
        u_xlat2 = u_xlat4;
        u_xlati21 = u_xlati22;
    }
    u_xlati0.x = max(u_xlati21, 1);
    u_xlat0.x = float(u_xlati0.x);
    u_xlat1 = u_xlat2 / u_xlat0.xxxx;
    u_xlatb0 = 0.0<u_xlat1.w;
    u_xlat2.xyz = u_xlat1.xyz / u_xlat1.www;
    u_xlat0.xyw = bool(u_xlatb0) ? u_xlat2.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat1.xyz = (bool(u_xlatb14)) ? u_xlat0.xyw : u_xlat1.xyz;
    SV_Target0 = u_xlat1;
    return;
}
#endif
			ENDGLSL
		}
	}
}
