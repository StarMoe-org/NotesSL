using System;
using System.Runtime.InteropServices;
using CriWare;

namespace App.Video
{
	public static class MemberCardVideoDecodePriority
	{
		public static void ApplyGlobalDefaults()
		{
			SetVp9DecoderConfig(4, 1);
		}

		public static void BeginElevatedWindow()
		{
			SetVp9DecoderConfig(4, -8);
		}

		public static void SetCurrentDecodeThreadsPriority(int priority)
		{
			try
			{
				CriManaPlugin.SetDecodeThreadPriorityAndroidExperimental(priority);
			}
			catch (Exception ex)
			{
				Debug.LogError("[MemberCardVideoDecodePriority] デコードスレッド優先度の変更に失敗: " + ex.Message);
			}
		}

		private static void SetVp9DecoderConfig(int numThreads, int priority)
		{
			if (UnityEngine.Application.platform != UnityEngine.RuntimePlatform.Android)
			{
				return;
			}
			try
			{
				criVvp9_SetNumDecodeThreads(numThreads);
				criVvp9_SetDecodeThreadPriority_ANDROID(priority);
			}
			catch (Exception ex)
			{
				Debug.LogError("[MemberCardVideoDecodePriority] VP9デコード設定に失敗: " + ex.Message);
			}
		}

		[DllImport("cri_mana_vpx")]
		private static extern void criVvp9_SetNumDecodeThreads(int numThreads);

		[DllImport("cri_mana_vpx")]
		private static extern void criVvp9_SetDecodeThreadPriority_ANDROID(int prio);
	}
}
