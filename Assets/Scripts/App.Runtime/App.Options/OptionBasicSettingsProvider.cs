using App.BluetoothAudio;
using App.Local;
using Fwk.Generic;

namespace App.Options
{
	public class OptionBasicSettingsProvider
	{
		public static OptionItemType ResolveNoteTimingType(bool isBluetoothConnected)
		{
			return (!isBluetoothConnected) ? OptionItemType.NoteTiming : OptionItemType.BluetoothNoteTiming;
		}

		public static OptionItemType ResolveChartPositionType(bool isBluetoothConnected)
		{
			return (!isBluetoothConnected) ? OptionItemType.ChartPosition : OptionItemType.BluetoothNoteChartPosition;
		}

		public int GetNoteTimingOffsetMs()
		{
			return SingletonBase<LocalData>.Instance.Cache.Player.GetOptionData().GetCurrentPreset().GetClampedNoteTimingOffsetMs(ResolveNoteTimingType(BluetoothAudioDetector.IsConnected()));
		}

		public int GetChartPositionOffsetMs()
		{
			return SingletonBase<LocalData>.Instance.Cache.Player.GetOptionData().GetCurrentPreset().GetClampedChartPositionOffsetMs(ResolveChartPositionType(BluetoothAudioDetector.IsConnected()));
		}
	}
}
