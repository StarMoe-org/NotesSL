using App.Master;
using UnityEngine;
using ZLinq;

namespace App.Live.Data
{
	public sealed class LiveStageLightSetting
	{
		public LiveMusicLightMoveType NormalLazerLightMoveType { get; private set; }

		public LiveMusicLightMoveType ChorusLazerLightMoveType { get; private set; }

		public float NormalStageLightMoveType { get; private set; }

		public float ChorusStageLightMoveType { get; private set; }

		public Color[] NormalLightColors { get; private set; }

		public Color[] ChorusLightColors { get; private set; }

		public LiveStageLightSetting(LiveMusicLightMoveType normalLazerLightMoveType, LiveMusicLightMoveType chorusLazerLightMoveType, float normalStageLightMoveType, float chorusStageLightMoveType, Color[] normalLightColors, Color[] chorusLightColors)
		{
			NormalLazerLightMoveType = normalLazerLightMoveType;
			ChorusLazerLightMoveType = chorusLazerLightMoveType;
			NormalStageLightMoveType = normalStageLightMoveType;
			ChorusStageLightMoveType = chorusStageLightMoveType;
			NormalLightColors = normalLightColors;
			ChorusLightColors = chorusLightColors;
		}

		public static LiveStageLightSetting CreateDummy()
		{
			return new LiveStageLightSetting(LiveMusicLightMoveType.Mid, LiveMusicLightMoveType.Mid, 1f, 1f, ValueEnumerable.Repeat(count: MasterLiveMusicLightColor.AllBlinkLightColorCount, element: new Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}).ToArray(), ValueEnumerable.Repeat(count: MasterLiveMusicLightColor.AllBlinkLightColorCount, element: new Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}).ToArray());
		}
	}
}
