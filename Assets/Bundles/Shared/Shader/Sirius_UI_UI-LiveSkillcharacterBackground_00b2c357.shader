// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Sirius/UI/UI-LiveSkillcharacterBackground"
{
	Properties
	{
		_characterScale("Character scale", Float) = 1
		_CharacterShadowTex("Character shadow Texture", 2D) = "white" {}
		_CharacterShadowColor("Character shadow Color", Color) = (0, 0.22, 0.35, 0.7)
		_CharacterShadowOffsetX("Character shadow Offset X", Float) = 0
		_CharacterShadowOffsetY("Character shadow Offset Y", Float) = 0
		[PerRendererData] _MainTex("Sprite Texture", 2D) = "white" {}
		_Color("Tint", Color) = (1, 1, 1, 1)
		_StencilComp("Stencil Comparison", Float) = 8
		_Stencil("Stencil ID", Float) = 0
		_StencilOp("Stencil Operation", Float) = 0
		_StencilWriteMask("Stencil Write Mask", Float) = 255
		_StencilReadMask("Stencil Read Mask", Float) = 255
		_ColorMask("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip("Use Alpha Clip", Float) = 0
	}
	SubShader
	{
		Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
		Pass
		{
			Name "Default"
			Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
			Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
			ColorMask [_ColorMask]
			ZTest [unity_GUIZTestMode]
			ZWrite Off
			Cull Off
			Stencil
			{
				Ref [_Stencil]
				ReadMask [_StencilReadMask]
				WriteMask [_StencilWriteMask]
				Comp [_StencilComp]
				Pass [_StencilOp]
			}
			GLSLPROGRAM
#pragma multi_compile _ UNITY_UI_ALPHACLIP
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
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _Color;
uniform 	vec4 _ClipRect;
uniform 	vec4 _MainTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
in highp vec4 in_POSITION0;
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
highp vec4 vs_TEXCOORD1;
#if defined(UNITY_UI_CLIP_RECT)
out highp vec4 vs_TEXCOORD2;
#else
highp vec4 vs_TEXCOORD2;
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
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
    u_xlat1 = in_COLOR0 * _Color;
    vs_COLOR0 = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1 = in_POSITION0;
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat0 = min(u_xlat0, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat0.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-u_xlat0.xy);
    vs_TEXCOORD2.xy = (-u_xlat0.zw) + u_xlat0.xy;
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
uniform 	float _characterScale;
uniform 	mediump vec4 _CharacterShadowColor;
uniform 	float _CharacterShadowOffsetX;
uniform 	float _CharacterShadowOffsetY;
uniform 	mediump vec4 _TextureSampleAdd;
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _CharacterShadowTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
#if defined(UNITY_UI_CLIP_RECT)
in highp  vec4 vs_TEXCOORD2;
#endif
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump float u_xlat16_5;
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat6;
#endif
bool u_xlatb6;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_9;
#endif
#endif
float u_xlat14;
void main()
{
    u_xlat0.xy = vs_TEXCOORD0.xy * vec2(-1.0, 1.0) + vec2(0.5, -0.5);
    u_xlat14 = float(1.0) / _characterScale;
    u_xlat0.xy = u_xlat0.xy * vec2(u_xlat14) + (-vec2(_CharacterShadowOffsetX, _CharacterShadowOffsetY));
    u_xlat0.xy = u_xlat0.xy + vec2(0.5, 0.5);
    u_xlat16_0 = texture(_CharacterShadowTex, u_xlat0.xy);
    u_xlat0 = u_xlat16_0 + _TextureSampleAdd;
    u_xlat16_1.x = vs_COLOR0.w * 255.0;
    u_xlat16_1.x = roundEven(u_xlat16_1.x);
    u_xlat16_1.w = u_xlat16_1.x * 0.00392156886;
    u_xlat16_1.xyz = vs_COLOR0.xyz;
    u_xlat0 = u_xlat0 * u_xlat16_1;
    u_xlat16_0 = u_xlat0.wwww * u_xlat0;
    u_xlat16_0 = u_xlat16_0 * _CharacterShadowColor;
    u_xlat16_0.xyz = u_xlat16_0.xyz * _CharacterShadowColor.www;
    u_xlat16_2 = (-u_xlat16_0) * vec4(2.0, 2.0, 2.0, 2.0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat16_3 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat3 = u_xlat16_3 + _TextureSampleAdd;
    u_xlat1 = u_xlat16_1 * u_xlat3;
    u_xlat16_3 = u_xlat1 * u_xlat1;
    u_xlat16_2 = u_xlat16_2 * u_xlat16_3;
    u_xlat16_3 = u_xlat1 + u_xlat1;
    u_xlat16_1 = sqrt(u_xlat1);
    u_xlat16_2 = u_xlat16_3 * u_xlat16_0 + u_xlat16_2;
    u_xlat16_4 = (-u_xlat16_0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat16_5 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlatb6 = u_xlat16_5>=0.5;
    u_xlat16_5 = (u_xlatb6) ? 1.0 : 0.0;
    u_xlat16_0 = u_xlat16_1 * u_xlat16_4;
    u_xlat16_0 = u_xlat16_3 * u_xlat16_4 + u_xlat16_0;
    u_xlat16_0 = (-u_xlat16_2) + u_xlat16_0;
    u_xlat16_0 = vec4(u_xlat16_5) * u_xlat16_0 + u_xlat16_2;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat6.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat6.xy = u_xlat6.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat6.xy = u_xlat6.xy * vs_TEXCOORD2.zw;
    u_xlat6.xy = clamp(u_xlat6.xy, 0.0, 1.0);
    u_xlat16_2.x = u_xlat6.y * u_xlat6.x;
    u_xlat16_9 = u_xlat16_0.w * u_xlat16_2.x + -0.00100000005;
    u_xlat16_2.x = u_xlat16_0.w * u_xlat16_2.x;
    SV_Target0.xyz = u_xlat16_0.xyz * u_xlat16_2.xxx;
    SV_Target0.w = u_xlat16_2.x;
    u_xlatb6 = u_xlat16_9<0.0;
#else
    u_xlat16_2.x = u_xlat16_0.w + -0.00100000005;
    u_xlatb6 = u_xlat16_2.x<0.0;
#endif
    if(u_xlatb6){discard;}
#if !defined(UNITY_UI_CLIP_RECT)
    SV_Target0.xyz = u_xlat16_0.www * u_xlat16_0.xyz;
    SV_Target0.w = u_xlat16_0.w;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat6.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat6.xy = u_xlat6.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat6.xy = u_xlat6.xy * vs_TEXCOORD2.zw;
    u_xlat6.xy = clamp(u_xlat6.xy, 0.0, 1.0);
    u_xlat16_2.x = u_xlat6.y * u_xlat6.x;
    u_xlat16_2.x = u_xlat16_0.w * u_xlat16_2.x;
    SV_Target0.xyz = u_xlat16_0.xyz * u_xlat16_2.xxx;
    SV_Target0.w = u_xlat16_2.x;
#else
    SV_Target0.xyz = u_xlat16_0.www * u_xlat16_0.xyz;
    SV_Target0.w = u_xlat16_0.w;
#endif
#endif
    return;
}
#endif
			ENDGLSL
		}
	}
}
