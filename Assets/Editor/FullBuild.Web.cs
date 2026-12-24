using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 网页版（WebGL 2），做法照 ReSekai 的 ReSekaiWebBuild。页面模板是 WebGLTemplates/NotesSL；产物不压缩，由服务器压。
/// -codeOptimization &lt;名称&gt; 改 wasm 的优化方式（默认正式包 RuntimeSpeed、开发包 BuildTimes），
/// -fastGenerics 每种泛型各生成一份代码（包大得多，换一点速度），-wasm2022 不用新的 wasm 特性（给老浏览器），-astc 贴图按手机打（默认 DXT，给电脑）。
/// </summary>
public static partial class FullBuild
{
	/// <summary>这些原生库在网页里由 NotesWebNative.c 顶替：让 IL2CPP 直接链接同名函数，不去找动态库。</summary>
	private static readonly string[] WebNativeLibraries = { "cri_ware_unity", "cri_lips_unity", "cri_mana_vpx", "Live2DCubismCore", "Live2DCubismMotionSyncEngine_CRI", "vltex" };

	public static void Web()
	{
		string[] args = Environment.GetCommandLineArgs();
		bool release = args.Contains("-release");
		PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
		PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });
		PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Minimal);
		// 泛型共用一份代码：包小很多，出包也快（NotesGacha 实测 wasm 63 → 41 MB、53 → 13 分钟）
		PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, args.Contains("-fastGenerics") ? Il2CppCodeGeneration.OptimizeSpeed : Il2CppCodeGeneration.OptimizeSize);
		PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
		PlayerSettings.WebGL.decompressionFallback = false;
		PlayerSettings.WebGL.dataCaching = true;
		// 游戏代码里有靠捕获空引用异常往下走的地方
		PlayerSettings.WebGL.exceptionSupport = release ? WebGLExceptionSupport.FullWithoutStacktrace : WebGLExceptionSupport.FullWithStacktrace;
		PlayerSettings.WebGL.initialMemorySize = 512;
		PlayerSettings.WebGL.maximumMemorySize = 2048;
		PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;
		PlayerSettings.WebGL.nameFilesAsHashes = false;
		PlayerSettings.WebGL.showDiagnostics = false;
		PlayerSettings.WebGL.threadsSupport = false;
		PlayerSettings.WebGL.template = "PROJECT:NotesSL";
		PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.External;
		SetWasm2023(!args.Contains("-wasm2022"));
		SetCodeOptimization(Arg("-codeOptimization") ?? (release ? "RuntimeSpeed" : "BuildTimes"));
		EditorUserBuildSettings.webGLBuildSubtarget = args.Contains("-astc") ? WebGLTextureSubtarget.ASTC : WebGLTextureSubtarget.DXT;
		PlayerSettings.runInBackground = true;
		// 网页不向 Unity 的服务发送任何东西
		UnityEditor.Analytics.AnalyticsSettings.enabled = false;
		UnityEditor.CrashReporting.CrashReportingSettings.enabled = false;

		string il2cpp = PlayerSettings.GetAdditionalIl2CppArgs();
		PlayerSettings.SetAdditionalIl2CppArgs("--compiler-flags=\"" + string.Join(" ", WebNativeLibraries.Select(l => $"-DFORCE_PINVOKE_{l}_INTERNAL=1")) + "\"");
		try
		{
			Build(BuildTarget.WebGL, BuildTargetGroup.WebGL, Arg("-out") ?? "Build/Web/NotesSL", PatchFramework);
		}
		finally
		{
			// 这项设置不分平台，留着会带进别的包
			PlayerSettings.SetAdditionalIl2CppArgs(il2cpp);
		}
	}

	/// <summary>UnityEditor.WebGL.UserBuildSettings.codeOptimization，按名字找：装了 WebGL 模块才有这个类型。</summary>
	private static void SetCodeOptimization(string value)
	{
		PropertyInfo property = Type.GetType("UnityEditor.WebGL.UserBuildSettings, UnityEditor.WebGL.Extensions")?.GetProperty("codeOptimization");
		if (property == null) throw new BuildFailedException("没有找到 WebGL 的优化设置，模块没装？");
		property.SetValue(null, Enum.Parse(property.PropertyType, value));
	}

	private static void SetWasm2023(bool on)
	{
		PropertyInfo property = typeof(PlayerSettings.WebGL).GetProperty("wasm2023");
		if (property == null) Debug.LogWarning("[FullBuild] 没有 wasm2023 设置");
		else property.SetValue(null, on);
	}

	/// <summary>
	/// Unity 2022 的 framework.js 里，GLSL 预处理器遇到嵌套的 #else 不看外层分支是否有效，也不认 #line（SekaiGacha、ReSekai 都要改）。
	/// 6000.3 里还在就照样改，结构对不上只提示：新版可能已经修好。
	/// </summary>
	private static void PatchFramework(string output)
	{
		foreach (string file in Directory.GetFiles(Path.Combine(output, "Build"), "*.framework.js"))
		{
			string source = File.ReadAllText(file);
			var elseToggle = new Regex(@"(\w+)\[\1\.length\s*-\s*1\]\s*=\s*1\s*-\s*\1\[\1\.length\s*-\s*1\]");
			var extensionOnly = new Regex(@"(\w+)\s*!=\s*(['""])extension\2\)");
			int toggles = elseToggle.Matches(source).Count, extensions = extensionOnly.Matches(source).Count;
			if (toggles == 1 && extensions == 1)
			{
				source = elseToggle.Replace(source, "$1[$1.length-1]=(1-$1[$1.length-1])*$1[$1.length-2]");
				source = extensionOnly.Replace(source, "$1!=$2extension$2&&$1!=$2line$2)");
				File.WriteAllText(file, source);
				Debug.Log("[FullBuild] framework.js 的 GLSL 预处理器已改");
			}
			else Debug.LogWarning($"[FullBuild] framework.js 的 GLSL 预处理器结构不同（{toggles}, {extensions}），没有改");
		}
	}
}
