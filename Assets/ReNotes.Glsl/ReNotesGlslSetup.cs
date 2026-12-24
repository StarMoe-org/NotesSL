using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using UnityEditor;
#endif

#if UNITY_EDITOR
[InitializeOnLoad]
#endif
public static class ReNotesGlslSetup
{
#if UNITY_EDITOR
	static ReNotesGlslSetup()
	{
		Use(BuildTarget.Android, GraphicsDeviceType.OpenGLES3);
		Use(BuildTarget.StandaloneWindows64, GraphicsDeviceType.OpenGLCore);
		Use(BuildTarget.StandaloneLinux64, GraphicsDeviceType.OpenGLCore);
		Use(BuildTarget.WebGL, GraphicsDeviceType.OpenGLES3);
		GraphicsSettings.useScriptableRenderPipelineBatching = false;
	}

	static void Use(BuildTarget target, GraphicsDeviceType api)
	{
		GraphicsDeviceType[] current = PlayerSettings.GetGraphicsAPIs(target);
		if (!PlayerSettings.GetUseDefaultGraphicsAPIs(target) && current.Length == 1 && current[0] == api)
		{
			return;
		}
		PlayerSettings.SetUseDefaultGraphicsAPIs(target, false);
		PlayerSettings.SetGraphicsAPIs(target, new[] { api });
	}
#endif

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	static void Startup()
	{
		GraphicsSettings.useScriptableRenderPipelineBatching = false;
	}
}
