#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using ReNotes;

namespace NotesSL
{
	/// <summary>
	/// The page's sounds (NotesWebAudio.jslib). A song's music and sound effects are the decoded copies moenotes-assets
	/// publishes with each chart for the 3D preview; its manifest lists them.
	/// </summary>
	public static class NSWebAudio
	{
		[DllImport("__Internal")] private static extern void NSA_Load(string files);
		[DllImport("__Internal")] private static extern double NSA_LoadProgress();
		[DllImport("__Internal")] private static extern string NSA_LoadError();
		[DllImport("__Internal")] private static extern void NSA_Hold(int on);
		[DllImport("__Internal")] private static extern void NSA_Mute(int on);
		[DllImport("__Internal")] private static extern int NSA_TakeHidden();
		[DllImport("__Internal")] private static extern double NSA_Latency();

		/// <summary>Milliseconds from starting a sound to hearing it, as the browser reports it.</summary>
		public static double Latency => NSA_Latency();

		public static void Hold(bool on) => NSA_Hold(on ? 1 : 0);

		public static void Mute(bool on) => NSA_Mute(on ? 1 : 0);

		/// <summary>True once after the page was in the background. Its sounds are held until <see cref="Hold"/>(false).</summary>
		public static bool TakeHidden() => NSA_TakeHidden() != 0;

		/// <param name="site">Where the charts are published, ending in "/".</param>
		public static async UniTask LoadAsync(string site, long song, string difficulty, Action<float> onProgress, CancellationToken ct)
		{
			JObject manifest = JObject.Parse(Encoding.UTF8.GetString(await ReNotesHttp.GetAsync($"{site}charts/{song}_{difficulty}.json", ct)));
			var files = new JObject();
			if (manifest["files"] is JObject all)
			{
				foreach (JProperty file in all.Properties())
				{
					if (file.Name.StartsWith("audio/", StringComparison.Ordinal)) files[file.Name] = site + (string)file.Value["asset"];
				}
			}
			if (files.Count == 0) throw new InvalidOperationException("这张谱面没有声音文件");
			NSA_Load(files.ToString(Newtonsoft.Json.Formatting.None));
			double progress;
			while ((progress = NSA_LoadProgress()) >= 0d && progress < 2d)
			{
				onProgress?.Invoke((float)progress);
				await UniTask.Yield(ct);
			}
			if (progress < 0d) throw new InvalidOperationException("声音载入失败：" + NSA_LoadError());
			onProgress?.Invoke(1f);
		}
	}
}
#endif
