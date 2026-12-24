using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;

namespace Common.Master
{
	public sealed class MasterLoader : MasterLoaderBase<MasterLoader>, IMasterLocalizationLoader
	{
		private MasterSoundBox _allMasterSound;

		private MasterSoundCueSheetBox _allMasterSoundCueSheet;

		private MasterTextBox _allMasterText;

		private MasterVideoBox _allMasterVideo;

		protected override List<UniTask> FirstLoadTasks
		{
			get
			{
				List<UniTask> list = new List<UniTask>();
				list.Add(LoadAsyncText());
				return list;
			}
		}

		protected override List<UniTask> SecondLoadTasks
		{
			get
			{
				List<UniTask> list = new List<UniTask>();
				list.Add(LoadAsyncSound());
				list.Add(LoadAsyncSoundCueSheet());
				return list;
			}
		}

		protected override List<UniTask> ThirdLoadTasks => new List<UniTask>();

		protected override List<UniTask> FourthLoadTasks
		{
			get
			{
				List<UniTask> list = new List<UniTask>();
				list.Add(LoadAsyncVideo());
				return list;
			}
		}

		public override void Unload()
		{
			UnloadSound();
			UnloadSoundCueSheet();
			UnloadText();
			UnloadVideo();
		}

		public MasterSound GetSound(long id)
		{
			MasterSoundBox allMasterSound = _allMasterSound;
			if (allMasterSound != null)
			{
				if (allMasterSound.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSound : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSound : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSound()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSoundInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSoundBox)] = _allMasterSound;
		}

		private void LoadSyncSoundInternal()
		{
			_allMasterSound = MasterSoundBox.Load();
		}

		private void LoadSyncSound()
		{
			_allMasterSound = MasterSoundBox.Load();
			Boxes[typeof(MasterSoundBox)] = _allMasterSound;
		}

		private void UnloadSound()
		{
			_allMasterSound?.Unload();
			_allMasterSound = null;
			if (Boxes.ContainsKey(typeof(MasterSoundBox)))
			{
				Boxes.Remove(typeof(MasterSoundBox));
			}
		}

		public MasterSoundCueSheet GetSoundCueSheet(long id)
		{
			MasterSoundCueSheetBox allMasterSoundCueSheet = _allMasterSoundCueSheet;
			if (allMasterSoundCueSheet != null)
			{
				if (allMasterSoundCueSheet.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterSoundCueSheet : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterSoundCueSheet : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncSoundCueSheet()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncSoundCueSheetInternal, true, default(CancellationToken));
			Boxes[typeof(MasterSoundCueSheetBox)] = _allMasterSoundCueSheet;
		}

		private void LoadSyncSoundCueSheetInternal()
		{
			_allMasterSoundCueSheet = MasterSoundCueSheetBox.Load();
		}

		private void LoadSyncSoundCueSheet()
		{
			_allMasterSoundCueSheet = MasterSoundCueSheetBox.Load();
			Boxes[typeof(MasterSoundCueSheetBox)] = _allMasterSoundCueSheet;
		}

		private void UnloadSoundCueSheet()
		{
			_allMasterSoundCueSheet?.Unload();
			_allMasterSoundCueSheet = null;
			if (Boxes.ContainsKey(typeof(MasterSoundCueSheetBox)))
			{
				Boxes.Remove(typeof(MasterSoundCueSheetBox));
			}
		}

		public MasterText GetText(string id)
		{
			MasterTextBox allMasterText = _allMasterText;
			if (allMasterText != null)
			{
				if (allMasterText.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError("MasterText : Not found id. : " + id);
				return null;
			}
			Debug.LogError("MasterText : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncText()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncTextInternal, true, default(CancellationToken));
			Boxes[typeof(MasterTextBox)] = _allMasterText;
		}

		private void LoadSyncTextInternal()
		{
			_allMasterText = MasterTextBox.Load();
		}

		private void LoadSyncText()
		{
			_allMasterText = MasterTextBox.Load();
			Boxes[typeof(MasterTextBox)] = _allMasterText;
		}

		private void UnloadText()
		{
			_allMasterText?.Unload();
			_allMasterText = null;
			if (Boxes.ContainsKey(typeof(MasterTextBox)))
			{
				Boxes.Remove(typeof(MasterTextBox));
			}
		}

		public MasterVideo GetVideo(long id)
		{
			MasterVideoBox allMasterVideo = _allMasterVideo;
			if (allMasterVideo != null)
			{
				if (allMasterVideo.TryGet(id, out var data))
				{
					return data;
				}
				Debug.LogError($"MasterVideo : Not found id. : {id}");
				return null;
			}
			Debug.LogError("MasterVideo : Not loaded.");
			return null;
		}

		private async UniTask LoadAsyncVideo()
		{
			await UniTask.RunOnThreadPool((Action)LoadSyncVideoInternal, true, default(CancellationToken));
			Boxes[typeof(MasterVideoBox)] = _allMasterVideo;
		}

		private void LoadSyncVideoInternal()
		{
			_allMasterVideo = MasterVideoBox.Load();
		}

		private void LoadSyncVideo()
		{
			_allMasterVideo = MasterVideoBox.Load();
			Boxes[typeof(MasterVideoBox)] = _allMasterVideo;
		}

		private void UnloadVideo()
		{
			_allMasterVideo?.Unload();
			_allMasterVideo = null;
			if (Boxes.ContainsKey(typeof(MasterVideoBox)))
			{
				Boxes.Remove(typeof(MasterVideoBox));
			}
		}

		string IMasterLocalizationLoader.GetLocalizedText(string id, LanguageMode mode)
		{
			MasterText text = SingletonBase<MasterLoader>.Instance.GetText(id);
			string text3;
			string text4;
			if (text != null)
			{
				string text2;
				if (mode > LanguageMode.English)
				{
					if (mode != LanguageMode.TraditionalChinese)
					{
						if (mode != LanguageMode.SimplifiedChinese)
						{
							if (mode != LanguageMode.Korean)
							{
								text3 = mode.ToString();
								text4 = "Not found LanguageMode. mode = ";
								goto IL_0199;
							}
							text2 = text.Korean;
						}
						else
						{
							text2 = text.SimplifiedChinese;
						}
					}
					else
					{
						text2 = text.TraditionalChinese;
					}
				}
				else if (mode != LanguageMode.Japanese)
				{
					if (mode != LanguageMode.English)
					{
						text3 = mode.ToString();
						text4 = "Not found LanguageMode. mode = ";
						goto IL_0199;
					}
					text2 = text.English;
				}
				else
				{
					text2 = text.Japanese;
				}
				return LocalizedTextTokenResolver.Resolve(text2, mode);
			}
			text3 = id;
			text4 = "Not found master in MasterText. id = ";
			IL_0199:
			Debug.LogWarning(text4 + text3);
			return "";
		}
	}
}
