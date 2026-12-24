using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CriWare
{
	public struct CriAtomExPlayback
	{
		public enum Status
		{
			Prep = 1,
			Playing,
			Removed
		}

		[CompilerGenerated]
		private uint id__BackingField;

		public uint id
		{
			[CompilerGenerated]
			readonly get
			{
				CriAtomExPlayback criAtomExPlayback = this;
				return criAtomExPlayback.id__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				id__BackingField = value;
			}
		}

		public CriAtomExPlayback(uint id)
		{
			this = default;
			this.id = id;
		}

		public void Stop(bool ignoresReleaseTime)
		{
			if (CriAtomPlugin.IsLibraryInitialized())
			{
				CriAtomExPlayback criAtomExPlayback = this;
				if (ignoresReleaseTime)
				{
					criAtomExPlayback_StopWithoutReleaseTime(criAtomExPlayback.id);
				}
				else
				{
					criAtomExPlayback_Stop(criAtomExPlayback.id);
				}
			}
		}

		public Status GetStatus()
		{
			CriAtomExPlayback criAtomExPlayback = this;
			return criAtomExPlayback_GetStatus(criAtomExPlayback.id);
		}

		public long GetTimeSyncedWithAudio()
		{
			CriAtomExPlayback criAtomExPlayback = this;
			return criAtomExPlayback_GetTimeSyncedWithAudio(criAtomExPlayback.id);
		}

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayback_Stop(uint id);

		[DllImport("cri_ware_unity")]
		private static extern void criAtomExPlayback_StopWithoutReleaseTime(uint id);

		[DllImport("cri_ware_unity")]
		private static extern Status criAtomExPlayback_GetStatus(uint id);

		[DllImport("cri_ware_unity")]
		private static extern long criAtomExPlayback_GetTimeSyncedWithAudio(uint id);
	}
}
