using System;
using System.Collections.Generic;
using CriWare;
using Cysharp.Text;

namespace Fwk.Sound
{
	public class SoundVolume
	{
		private readonly SoundVolumeSettings _soundVolumeSettings;

		public SoundVolume(SoundVolumeSettings soundVolumeSettings)
		{
			_soundVolumeSettings = soundVolumeSettings;
		}

		public void ChangeVolume(string category, float volume)
		{
			if (category == SoundCategoryNames.All)
			{
				ChangeVolumeAll(volume);
				return;
			}
			SoundVolumeData soundVolumeData = _soundVolumeSettings.Get(category);
			if (soundVolumeData != null)
			{
				CriAtomExCategory.SetVolume(category, soundVolumeData.DefaultVolume * volume);
			}
			else
			{
				Debug.LogWarning("Sound category '" + category + "' not found in settings.");
			}
		}

		public void ChangeConfigVolume(string category, float volume)
		{
			if (category == SoundCategoryNames.All)
			{
				ChangeConfigVolumeAll(volume);
			}
			else
			{
				CriAtomExCategory.SetVolume(ZString.Concat(category, "Config"), volume);
			}
		}

		private void ChangeVolumeAll(float volume)
		{
			foreach (SoundVolumeData item in _soundVolumeSettings.Collection)
			{
				CriAtomExCategory.SetVolume(item.CategoryName, item.DefaultVolume * volume);
			}
		}

		private void ChangeConfigVolumeAll(float volume)
		{
			foreach (SoundVolumeData item in _soundVolumeSettings.Collection)
			{
				CriAtomExCategory.SetVolume(item.CategoryName + "Config", item.DefaultVolume * volume);
			}
		}

		public void RestoreVolume(string category)
		{
			ChangeVolume(category, 1f);
		}
	}
}
