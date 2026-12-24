using System;
using App.LiveBase;
using App.Master;

namespace App.Live
{
	public static class GekisouVoiceUtility
	{
		public static GekisouMissionType ToMissionType(GekisouVoiceType voiceType)
		{
			if ((uint)voiceType < 3u)
			{
				return voiceType switch
				{
					GekisouVoiceType.StartCombo => GekisouMissionType.Combo, 
					GekisouVoiceType.StartJustCount => GekisouMissionType.JustCount, 
					_ => GekisouMissionType.Luck, 
				};
			}
			throw new ArgumentOutOfRangeException("voiceType", voiceType, null);
		}
	}
}
