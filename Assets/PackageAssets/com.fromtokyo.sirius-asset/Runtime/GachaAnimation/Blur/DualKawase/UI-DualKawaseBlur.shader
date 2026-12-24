// ReNotes：由 GLES3 程序生成，只能在 GL 系图形 API 上运行。
Shader "Hidden/UI/DualKawaseBlur"
{
	SubShader
	{
		Tags { "RenderPipeline"="UniversalPipeline" }
		Pass
		{
			Name "Downsample"
			Tags { "RenderPipeline"="UniversalPipeline" }
			ZTest Always
			ZWrite Off
			Cull Off
			GLSLPROGRAM
#pragma multi_compile _ _USE_DRAW_PROCEDURAL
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
uniform 	vec4 _BlitScaleBias;
out highp vec2 vs_TEXCOORD0;
vec2 u_xlat0;
uvec3 u_xlatu0;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}
void main()
{
    u_xlatu0.x =  uint(int(int_bitfieldInsert(0, gl_VertexID, 1 & int(0x1F), 1)));
    u_xlatu0.z = uint(uint(gl_VertexID) & 2u);
    u_xlat0.xy = vec2(u_xlatu0.xz);
    gl_Position.xy = u_xlat0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    vs_TEXCOORD0.xy = u_xlat0.xy * _BlitScaleBias.xy + _BlitScaleBias.zw;
    gl_Position.zw = vec2(-1.0, 1.0);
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
uniform 	vec4 _BlitTexture_TexelSize;
uniform 	mediump float _Offset;
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
void main()
{
    u_xlat0.xy = (-_BlitTexture_TexelSize.xy) * vec2(_Offset) + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_1 = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_0 = u_xlat16_1 * vec4(4.0, 4.0, 4.0, 4.0) + u_xlat16_0;
    u_xlat1.xy = _BlitTexture_TexelSize.xy * vec2(_Offset);
    u_xlat1.zw = (-u_xlat1.xy);
    u_xlat1 = u_xlat1.zyxw + vs_TEXCOORD0.xyxy;
    u_xlat16_2 = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x);
    u_xlat16_1 = texture(_BlitTexture, u_xlat1.zw, _GlobalMipBias.x);
    u_xlat16_0 = u_xlat16_0 + u_xlat16_2;
    u_xlat16_0 = u_xlat16_1 + u_xlat16_0;
    u_xlat1.xy = _BlitTexture_TexelSize.xy * vec2(_Offset) + vs_TEXCOORD0.xy;
    u_xlat16_1 = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x);
    u_xlat16_0 = u_xlat16_0 + u_xlat16_1;
    u_xlat0 = u_xlat16_0 * vec4(0.125, 0.125, 0.125, 0.125);
    SV_Target0 = u_xlat0;
    return;
}
#endif
			ENDGLSL
		}
		Pass
		{
			Name "Upsample"
			Tags { "RenderPipeline"="UniversalPipeline" }
			ZTest Always
			ZWrite Off
			Cull Off
			GLSLPROGRAM
#pragma multi_compile _ _USE_DRAW_PROCEDURAL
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
uniform 	vec4 _BlitScaleBias;
out highp vec2 vs_TEXCOORD0;
vec2 u_xlat0;
uvec3 u_xlatu0;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}
void main()
{
    u_xlatu0.x =  uint(int(int_bitfieldInsert(0, gl_VertexID, 1 & int(0x1F), 1)));
    u_xlatu0.z = uint(uint(gl_VertexID) & 2u);
    u_xlat0.xy = vec2(u_xlatu0.xz);
    gl_Position.xy = u_xlat0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    vs_TEXCOORD0.xy = u_xlat0.xy * _BlitScaleBias.xy + _BlitScaleBias.zw;
    gl_Position.zw = vec2(-1.0, 1.0);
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
uniform 	vec4 _BlitTexture_TexelSize;
uniform 	mediump float _Offset;
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
mediump vec4 u_xlat16_5;
vec2 u_xlat13;
void main()
{
    u_xlat0.z = 0.0;
    u_xlat1.xy = _BlitTexture_TexelSize.xy * vec2(_Offset);
    u_xlat0.xy = u_xlat1.xy * vec2(-2.0, -2.0);
    u_xlat0 = u_xlat0.xzzy + vs_TEXCOORD0.xyxy;
    u_xlat16_2 = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_BlitTexture, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat1.zw = (-u_xlat1.xy);
    u_xlat3 = u_xlat1.zyxy + vs_TEXCOORD0.xyxy;
    u_xlat13.xy = u_xlat1.xw + vs_TEXCOORD0.xy;
    u_xlat4.xy = u_xlat1.yx + u_xlat1.yx;
    u_xlat16_1 = texture(_BlitTexture, u_xlat13.xy, _GlobalMipBias.x);
    u_xlat16_5 = texture(_BlitTexture, u_xlat3.xy, _GlobalMipBias.x);
    u_xlat16_3 = texture(_BlitTexture, u_xlat3.zw, _GlobalMipBias.x);
    u_xlat2 = u_xlat16_5 * vec4(2.0, 2.0, 2.0, 2.0) + u_xlat16_2;
    u_xlat4.z = 0.0;
    u_xlat4 = u_xlat4.zxyz + vs_TEXCOORD0.xyxy;
    u_xlat16_5 = texture(_BlitTexture, u_xlat4.xy, _GlobalMipBias.x);
    u_xlat16_4 = texture(_BlitTexture, u_xlat4.zw, _GlobalMipBias.x);
    u_xlat16_2 = u_xlat2 + u_xlat16_5;
    u_xlat2 = u_xlat16_3 * vec4(2.0, 2.0, 2.0, 2.0) + u_xlat16_2;
    u_xlat16_2 = u_xlat16_4 + u_xlat2;
    u_xlat1 = u_xlat16_1 * vec4(2.0, 2.0, 2.0, 2.0) + u_xlat16_2;
    u_xlat16_0 = u_xlat16_0 + u_xlat1;
    u_xlat1.xy = (-_BlitTexture_TexelSize.xy) * vec2(_Offset) + vs_TEXCOORD0.xy;
    u_xlat16_1 = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x);
    u_xlat0 = u_xlat16_1 * vec4(2.0, 2.0, 2.0, 2.0) + u_xlat16_0;
    u_xlat0 = u_xlat0 * vec4(0.0833333358, 0.0833333358, 0.0833333358, 0.0833333358);
    SV_Target0 = u_xlat0;
    return;
}
#endif
			ENDGLSL
		}
		Pass
		{
			Name "Composite"
			Tags { "RenderPipeline"="UniversalPipeline" }
			ZTest Always
			ZWrite Off
			Cull Off
			GLSLPROGRAM
#pragma multi_compile _ _USE_DRAW_PROCEDURAL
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
uniform 	vec4 _BlitScaleBias;
out highp vec2 vs_TEXCOORD0;
vec2 u_xlat0;
uvec3 u_xlatu0;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}
void main()
{
    u_xlatu0.x =  uint(int(int_bitfieldInsert(0, gl_VertexID, 1 & int(0x1F), 1)));
    u_xlatu0.z = uint(uint(gl_VertexID) & 2u);
    u_xlat0.xy = vec2(u_xlatu0.xz);
    gl_Position.xy = u_xlat0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    vs_TEXCOORD0.xy = u_xlat0.xy * _BlitScaleBias.xy + _BlitScaleBias.zw;
    gl_Position.zw = vec2(-1.0, 1.0);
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
uniform 	mediump float _BlurBlendRate;
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
UNITY_LOCATION(1) uniform mediump sampler2D _SourceTex;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump float u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
void main()
{
    u_xlat16_0 = _BlurBlendRate;
    u_xlat16_0 = clamp(u_xlat16_0, 0.0, 1.0);
    u_xlat16_1 = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2 = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_1 = u_xlat16_1 + (-u_xlat16_2);
    SV_Target0 = vec4(u_xlat16_0) * u_xlat16_1 + u_xlat16_2;
    return;
}
#endif
			ENDGLSL
		}
		Pass
		{
			Name "CopySourceTexture"
			Tags { "RenderPipeline"="UniversalPipeline" }
			ZTest Always
			ZWrite Off
			Cull Off
			GLSLPROGRAM
#pragma multi_compile _ _USE_DRAW_PROCEDURAL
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
uniform 	vec4 _BlitScaleBias;
out highp vec2 vs_TEXCOORD0;
vec2 u_xlat0;
uvec3 u_xlatu0;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}
void main()
{
    u_xlatu0.x =  uint(int(int_bitfieldInsert(0, gl_VertexID, 1 & int(0x1F), 1)));
    u_xlatu0.z = uint(uint(gl_VertexID) & 2u);
    u_xlat0.xy = vec2(u_xlatu0.xz);
    gl_Position.xy = u_xlat0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    vs_TEXCOORD0.xy = u_xlat0.xy * _BlitScaleBias.xy + _BlitScaleBias.zw;
    gl_Position.zw = vec2(-1.0, 1.0);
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
UNITY_LOCATION(0) uniform mediump sampler2D _SourceTex;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
void main()
{
    u_xlat16_0 = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    SV_Target0 = u_xlat16_0;
    return;
}
#endif
			ENDGLSL
		}
		Pass
		{
			Name "CompositeBlend"
			Tags { "RenderPipeline"="UniversalPipeline" }
			Blend SrcAlpha OneMinusSrcAlpha, Zero One
			ZTest Always
			ZWrite Off
			Cull Off
			GLSLPROGRAM
#pragma multi_compile _ _USE_DRAW_PROCEDURAL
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
uniform 	vec4 _BlitScaleBias;
out highp vec2 vs_TEXCOORD0;
vec2 u_xlat0;
uvec3 u_xlatu0;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}
void main()
{
    u_xlatu0.x =  uint(int(int_bitfieldInsert(0, gl_VertexID, 1 & int(0x1F), 1)));
    u_xlatu0.z = uint(uint(gl_VertexID) & 2u);
    u_xlat0.xy = vec2(u_xlatu0.xz);
    gl_Position.xy = u_xlat0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    vs_TEXCOORD0.xy = u_xlat0.xy * _BlitScaleBias.xy + _BlitScaleBias.zw;
    gl_Position.zw = vec2(-1.0, 1.0);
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
uniform 	mediump float _BlurBlendRate;
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
void main()
{
    u_xlat16_0.xyz = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    SV_Target0.xyz = u_xlat16_0.xyz;
    SV_Target0.w = _BlurBlendRate;
    SV_Target0.w = clamp(SV_Target0.w, 0.0, 1.0);
    return;
}
#endif
			ENDGLSL
		}
	}
}
