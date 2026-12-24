using System;
using System.IO;
using System.Linq;
using ReNotes;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 出包入口。加 -release 出正式包，-skipAddressables 跳过资源构建。
/// Windows x64（Mono）：-executeMethod FullBuild.Windows -out &lt;exe 路径&gt;；
/// 安卓 arm64（IL2CPP）：-buildTarget Android -executeMethod FullBuild.Android -out &lt;apk 路径&gt;；
/// 网页（WebGL 2）：-buildTarget WebGL -executeMethod FullBuild.Web -out &lt;文件夹&gt;，见 FullBuild.Web.cs。
/// </summary>
public static partial class FullBuild
{
	public static void Windows()
	{
		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
		PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Standalone, ManagedStrippingLevel.Disabled);
		PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
		PlayerSettings.defaultScreenWidth = 1600;
		PlayerSettings.defaultScreenHeight = 900;
		PlayerSettings.resizableWindow = true;
		PlayerSettings.runInBackground = true;
		// 还原出的着色器只有 GLSL；固定用 OpenGL Core，双击就能运行
		PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
		PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.OpenGLCore });
		Build(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, Arg("-out") ?? "Build/Windows/NotesSL.exe");
	}

	public static void Android()
	{
		ReNotesApp.Info app = ReNotesApp.Find(PlayerSettings.productName);
		PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, app.AndroidId);
		PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
		PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Minimal);
		PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSpeed);
		PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
		// 每次发布都要变大，否则装不上去：0.2.0 是 200（0.1.0 是 1）
		Version version = Version.Parse(PlayerSettings.bundleVersion);
		PlayerSettings.Android.bundleVersionCode = version.Major * 10000 + version.Minor * 100 + version.Build;
		// 与原包一致
		PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)26;
		PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
		// 原生库和 Java 代码都通过 UnityPlayer.currentActivity 工作
		PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
		PlayerSettings.Android.forceInternetPermission = true;
		PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
		PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
		EditorUserBuildSettings.buildAppBundle = false;
		EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

		// 正式签名只从环境变量取，不进仓库；没有时用调试签名
		string keystore = Environment.GetEnvironmentVariable("RENOTES_ANDROID_KEYSTORE");
		bool signed = !string.IsNullOrEmpty(keystore);
		PlayerSettings.Android.useCustomKeystore = signed;
		if (signed)
		{
			PlayerSettings.Android.keystoreName = keystore;
			PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("RENOTES_ANDROID_KEYSTORE_PASS");
			PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("RENOTES_ANDROID_KEY_ALIAS");
			PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("RENOTES_ANDROID_KEY_PASS");
		}
		Debug.Log("[FullBuild] 签名：" + (signed ? "正式" : "调试"));
		Build(BuildTarget.Android, BuildTargetGroup.Android, Arg("-out") ?? "Build/Android/NotesSL.apk");
	}

	private const string IconFolder = "Assets/ReNotes.Common/Editor/Icons/";

	/// <summary>程序图标，和 ReSekai 系列同一种画法（Icons/make-icons.py）：代号、深色底、下面一行 RENOTES。安卓的自适应图标分底和字两层。</summary>
	private static void SetIcons()
	{
		string code = ReNotesApp.Find(PlayerSettings.productName).Code;
		Texture2D icon = Icon(code);
		PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
		int sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Any).Length;
		PlayerSettings.SetIcons(NamedBuildTarget.Standalone, Enumerable.Repeat(icon, sizes).ToArray(), IconKind.Any);
#if UNITY_ANDROID
		SetIcons(UnityEditor.Android.AndroidPlatformIconKind.Adaptive, Icon(code + "-back"), Icon(code + "-front"));
		SetIcons(UnityEditor.Android.AndroidPlatformIconKind.Round, icon);
		SetIcons(UnityEditor.Android.AndroidPlatformIconKind.Legacy, icon);
#endif
	}

#if UNITY_ANDROID
	private static void SetIcons(PlatformIconKind kind, params Texture2D[] layers)
	{
		PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
		foreach (PlatformIcon icon in icons) icon.SetTextures(layers);
		PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
	}
#endif

	private static Texture2D Icon(string name)
	{
		return AssetDatabase.LoadAssetAtPath<Texture2D>(IconFolder + name + ".png") ?? throw new BuildFailedException("没有图标 " + IconFolder + name + ".png");
	}

	private static string Arg(string name)
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, name);
		return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
	}

	private static void Build(BuildTarget target, BuildTargetGroup group, string output, Action<string> finish = null)
	{
		string[] args = Environment.GetCommandLineArgs();
		// 下载的资源包会用到工程里没有直接引用的引擎组件
		PlayerSettings.stripEngineCode = false;
		// 只有 NotesSL 是内置场景，其余场景走 Addressables
		SetIcons();
		EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/NotesSL/NotesSL.unity", true) };
		if (!args.Contains("-skipAddressables"))
		{
			FullAddressables.Populate();
			if (!FullAddressables.Build())
			{
				EditorApplication.Exit(2);
				return;
			}
		}
		output = Path.GetFullPath(output);
		Directory.CreateDirectory(Path.GetDirectoryName(output));
		BuildPlayerOptions options = new BuildPlayerOptions
		{
			scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
			locationPathName = output,
			target = target,
			targetGroup = group,
			options = (args.Contains("-release") ? BuildOptions.None : BuildOptions.Development)
				| (args.Contains("-scriptsOnly") ? BuildOptions.BuildScriptsOnly : BuildOptions.None)
		};
		BuildReport report = BuildPipeline.BuildPlayer(options);
		Debug.Log($"[FullBuild] {report.summary.result} errors={report.summary.totalErrors} size={report.summary.totalSize} time={report.summary.totalTime} -> {output}");
		if (report.summary.result == BuildResult.Succeeded) finish?.Invoke(output);
		EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
	}
}

#if UNITY_ANDROID
/// <summary>打击震动（HapticFeedbacker.java）要的权限；Unity 只给它自己用到的功能加权限。</summary>
public sealed class FullBuildAndroidManifest : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
	public int callbackOrder => 0;

	public void OnPostGenerateGradleAndroidProject(string path)
	{
		const string permission = "android.permission.VIBRATE";
		string file = Path.Combine(path, "src", "main", "AndroidManifest.xml");
		string xml = File.ReadAllText(file);
		if (xml.Contains(permission)) return;
		int end = xml.LastIndexOf("</manifest>", StringComparison.Ordinal);
		if (end < 0) throw new BuildFailedException("AndroidManifest.xml 里没有 </manifest>");
		File.WriteAllText(file, xml.Insert(end, $"  <uses-permission android:name=\"{permission}\" />\n"));
	}
}
#endif
