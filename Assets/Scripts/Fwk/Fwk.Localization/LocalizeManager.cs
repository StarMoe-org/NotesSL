using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Master;
using Fwk.Resource;
using Fwk.UI;
using Fwk.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Fwk.Localization
{
	public class LocalizeManager : SingletonBehaviour<LocalizeManager>
	{
		[Serializable]
		internal class LanguageData
		{
			[Header("言語モード")]
			[SerializeField]
			private LanguageMode _languageMode;

			[Header("フォント名リスト")]
			[SerializeField]
			private string[] _fontNames;

			[Header("リモートに存在するフォント名リスト")]
			[SerializeField]
			private string[] _additionalFontNames;

			public LanguageMode LanguageMode => _languageMode;

			public string[] FontNames => _fontNames;

			public string[] AdditionalFontNames => _additionalFontNames;
		}

		[CompilerGenerated]
		internal sealed class _003C_003Ec__DisplayClass41_0
		{
			public LocalizeManager _003C_003E4__this;

			public int index;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadAsset_003Ed__41 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public LocalizeManager _003C_003E4__this;

			public int index;

			public string fontName;

			public CancellationToken token;

			internal _003C_003Ec__DisplayClass41_0 _003C_003E8__1;

			internal string _003CfontAssetName_003E5__2;

			internal string _003CfontAddress_003E5__3;

			internal ResourceHandle _003CfontHandle_003E5__4;

			internal TMP_FontAsset _003CfontAsset_003E5__5;

			internal List<(string key, string path)> _003CmaterialPaths_003E5__6;

			internal Dictionary<string, ResourceHandle> _003CmaterialHandleLookup_003E5__7;

			internal UniTask<ResourceHandle>.Awaiter _003C_003Eu__1;

			internal UniTask<ResourceHandle[]>.Awaiter _003C_003Eu__2;

			internal UniTask.Awaiter _003C_003Eu__3;

			public void MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					LocalizeManager localizeManager = _003C_003E4__this;
					Dictionary<string, ResourceHandle>.Enumerator enumerator = default;
					UniTask<ResourceHandle>.Awaiter awaiter;
					bool flag;
					UniTask<ResourceHandle>[] array;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						flag = true;
						num = -1;
					}
					else
					{
						if ((uint)(num + -3) > 4294967293u)
						{
							flag = (uint)num >> 31 != 0;
							array = null;
							goto IL_09dc;
						}
						_003C_003E8__1 = new _003C_003Ec__DisplayClass41_0();
						_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
						_003C_003E8__1.index = index;
						_003CfontAssetName_003E5__2 = ZString.Concat(fontName, " SDF");
						if (!localizeManager._loadedFontAssetNames.Contains(_003CfontAssetName_003E5__2))
						{
							_003CfontAddress_003E5__3 = ZString.Concat("Font/", fontName, "/", _003CfontAssetName_003E5__2);
							if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(_003CfontAddress_003E5__3))
							{
								awaiter = new UniTask<ResourceHandle>.Awaiter(SingletonBehaviour<ResourceManager>.Instance.LoadAsync<TMP_FontAsset>(_003CfontAddress_003E5__3, token, null, null, autoUnload: false));
								if (awaiter.IsCompleted)
								{
									flag = (uint)num >> 31 != 0;
									goto IL_045d;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							if (!IsAdditionalFontAssetName(_003CfontAssetName_003E5__2, localizeManager._languageDataLookup[(int)localizeManager.CurrentLocalizeMode].AdditionalFontNames))
							{
								Debug.LogError("[LocalizeManager] " + _003CfontAddress_003E5__3 + " がカタログに存在しません");
							}
						}
						goto end_IL_0006;
					}
					IL_045d:
					_003CfontHandle_003E5__4 = awaiter.GetResult();
					if (_003CfontHandle_003E5__4.IsAvailable)
					{
						UnityEngine.Object loadedAsset = _003CfontHandle_003E5__4.GetLoadedAsset();
						if (loadedAsset is not null)
						{
							_003CfontAsset_003E5__5 = loadedAsset as TMP_FontAsset;
							if (loadedAsset is TMP_FontAsset)
							{
								TMP_FontAsset tMP_FontAsset = loadedAsset as TMP_FontAsset;
							}
						}
						else
						{
							_003CfontAsset_003E5__5 = null;
						}
						if (_003CfontAsset_003E5__5 is not null)
						{
							_003CmaterialPaths_003E5__6 = new List<(string, string)>(localizeManager._materialTypeList.Count);
							List<string>.Enumerator enumerator2 = localizeManager._materialTypeList.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									string current = enumerator2.Current;
									string text = fontName;
									string text2 = ZString.Concat("Font/", text, "/", text, " - ", current);
									if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(text2))
									{
										string materialHandleLookupKey = localizeManager.GetMaterialHandleLookupKey(_003C_003E8__1.index, current);
										List<(string, string)> list = _003CmaterialPaths_003E5__6;
										(string, string) tuple = default;
										list.Add((materialHandleLookupKey, text2));
									}
								}
							}
							finally
							{
								if (flag)
								{
									enumerator2.Dispose();
								}
							}
							array = new UniTask<ResourceHandle>[_003CmaterialPaths_003E5__6.Count];
							List<(string, string)> list2 = _003CmaterialPaths_003E5__6;
							long num2 = 0L;
							int num3 = 0;
							while (num2 < list2.Count)
							{
								List<(string, string)> list3 = _003CmaterialPaths_003E5__6;
								ResourceManager instance = SingletonBehaviour<ResourceManager>.Instance;
								(string, string) tuple2 = list3[num3];
								UniTask<ResourceHandle> uniTask = instance.LoadAsync<Material>(filepath: tuple2.Item2, token: token, parent: null, unloadBindTarget: null, autoUnload: true);
								if ((uint)num2 >= (uint)array.Length)
								{
									throw new IndexOutOfRangeException();
								}
								array[(nint)num2] = uniTask;
								list2 = _003CmaterialPaths_003E5__6;
								num2++;
								num3++;
							}
							_003CmaterialHandleLookup_003E5__7 = new Dictionary<string, ResourceHandle>();
							goto IL_09dc;
						}
					}
					Debug.LogError("[LocalizeManager] " + _003CfontAddress_003E5__3 + " のロードに失敗したためフォント登録をスキップしました");
					_003CfontHandle_003E5__4.Dispose();
					goto end_IL_0006;
					IL_09dc:
					try
					{
						UniTask.Awaiter awaiter2;
						UniTask<ResourceHandle[]>.Awaiter awaiter3;
						if (num != 1)
						{
							if (num == 2)
							{
								awaiter2 = _003C_003Eu__3;
								_003C_003Eu__3 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0dda;
							}
							awaiter3 = new UniTask<ResourceHandle[]>.Awaiter(UniTask.WhenAll(array));
							if (!awaiter3.IsCompleted)
							{
								_003C_003E1__state = 1;
								_003C_003Eu__2 = awaiter3;
								flag = false;
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
						}
						else
						{
							awaiter3 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						ResourceHandle[] result = awaiter3.GetResult();
						List<(string, string)> list4 = _003CmaterialPaths_003E5__6;
						long num4 = 0L;
						int num5 = 0;
						while (num4 < list4.Count)
						{
							(string, string) tuple3 = list4[num5];
							bool flag2 = _003CmaterialHandleLookup_003E5__7.ContainsKey(tuple3.Item1);
							if ((uint)num4 >= (uint)result.Length)
							{
								throw new IndexOutOfRangeException();
							}
							Dictionary<string, ResourceHandle> dictionary = _003CmaterialHandleLookup_003E5__7;
							if (dictionary == null)
							{
								throw new NullReferenceException();
							}
							dictionary.Add(value: result[(nint)num4], key: tuple3.Item1);
							list4 = _003CmaterialPaths_003E5__6;
							num4++;
							num5++;
						}
						Fwk.Localization.LocalizeManager._003C_003Ec__DisplayClass41_0 _003C_003E8__1Capture = _003C_003E8__1;
						UniTask task = UniTask.WaitUntil(() => _003C_003E8__1Capture._003C_003E4__this._loadedFontAssets.Count == _003C_003E8__1Capture.index, PlayerLoopTiming.Update, token);
						if (task.Status != UniTaskStatus.Pending)
						{
							awaiter2 = new UniTask.Awaiter(in task);
						}
						else
						{
							_003C_003E1__state = 2;
							_003C_003Eu__3 = new UniTask.Awaiter(in task);
							flag = false;
							UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							return;
						}
						IL_0dda:
						awaiter2.GetResult();
					}
					catch (Exception ex)
					{
						if (ex is object)
						{
							if (SingletonBehaviour<ResourceManager>.ExistsInstance())
							{
								enumerator = _003CmaterialHandleLookup_003E5__7.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										enumerator.Current.Value.Dispose();
									}
								}
								finally
								{
									if (flag)
									{
										enumerator.Dispose();
									}
								}
								_003CfontHandle_003E5__4.Dispose();
							}
							throw;
						}
						throw ex;
					}
					enumerator = _003CmaterialHandleLookup_003E5__7.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, ResourceHandle> current2 = enumerator.Current;
							localizeManager._fontMaterialHandleLookup.Add(current2.Key, current2.Value);
						}
					}
					finally
					{
						if (flag)
						{
							enumerator.Dispose();
						}
					}
					localizeManager._loadedFontAssetHandles.Add(_003CfontHandle_003E5__4);
					localizeManager._loadedFontAssetNames.Add(_003CfontAssetName_003E5__2);
					localizeManager._loadedFontAssets.Add(_003CfontAsset_003E5__5);
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003CfontAssetName_003E5__2 = null;
					_003CfontAddress_003E5__3 = null;
					_003CfontHandle_003E5__4 = null;
					_003CfontAsset_003E5__5 = null;
					_003CmaterialPaths_003E5__6 = null;
					_003CmaterialHandleLookup_003E5__7 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CfontAssetName_003E5__2 = null;
				_003CfontAddress_003E5__3 = null;
				_003CfontHandle_003E5__4 = null;
				_003CfontAsset_003E5__5 = null;
				_003CmaterialPaths_003E5__6 = null;
				_003CmaterialHandleLookup_003E5__7 = null;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[Header("言語ごとのフォントデータリスト")]
		[SerializeField]
		private List<LanguageData> _languageDataList = new List<LanguageData>();

		[Header("フォントのマテリアル名リスト")]
		[SerializeField]
		private List<string> _materialTypeList = new List<string>();

		private readonly Dictionary<int, LanguageData> _languageDataLookup = new Dictionary<int, LanguageData>();

		private readonly List<TMP_FontAsset> _loadedFontAssets = new List<TMP_FontAsset>();

		private readonly List<string> _loadedFontAssetNames = new List<string>();

		private readonly List<ResourceHandle> _loadedFontAssetHandles = new List<ResourceHandle>();

		private readonly Dictionary<string, ResourceHandle> _fontMaterialHandleLookup = new Dictionary<string, ResourceHandle>();

		private readonly List<ResourceHandle> _prevFontAssetHandles = new List<ResourceHandle>();

		private readonly Dictionary<string, ResourceHandle> _prevFontMaterialHandleLookup = new Dictionary<string, ResourceHandle>();

		private readonly HashSet<string> _additionalFontAddressListToDownload = new HashSet<string>();

		private ResourceHandle _emojiSpriteAssetHandle;

		private Action<List<TMP_FontAsset>> _onFontChanged;

		private Action<TMP_SpriteAsset> _onEmojiSpriteAssetLoaded;

		private bool _isSetupCompleted;

		private List<string> _japaneseFontNameLookupTable = new List<string>();

		public LanguageMode CurrentLocalizeMode { get; private set; }

		public TMP_SpriteAsset EmojiSpriteAsset { get; private set; }

		public IMasterLocalizationLoader MasterLocalizationLoader { get; private set; }

		protected override void OnDestroySingleton()
		{
			PrepareUnloadAsset();
			UnloadAsset();
			UnloadEmojiSpriteAsset();
			_onFontChanged = null;
			_onEmojiSpriteAssetLoaded = null;
			MasterLocalizationLoader = null;
			_additionalFontAddressListToDownload.Clear();
		}

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			PrepareUnloadAsset();
			UnloadAsset();
			UnloadEmojiSpriteAsset();
			MasterLocalizationLoader = null;
			_additionalFontAddressListToDownload.Clear();
			_onFontChanged = null;
			_isSetupCompleted = false;
			return UniTask.CompletedTask;
		}

		public void Boot()
		{
			foreach (LanguageData languageData in _languageDataList)
			{
				_languageDataLookup.Add((int)languageData.LanguageMode, languageData);
			}
		}

		public async UniTask SetupAsync(IMasterLocalizationLoader master, LanguageMode languageMode, CancellationToken token = default(CancellationToken))
		{
			if (!_isSetupCompleted)
			{
				await LocalizationSettings.InitializationOperation.ToUniTask(null, PlayerLoopTiming.Update, token);
				MasterLocalizationLoader = master;
				ChangeLanguageMode(languageMode);
				InitJapaneseFontLookUpTable();
				await LoadAsset(CurrentLocalizeMode, token);
				ChangeFont();
				_isSetupCompleted = true;
			}
		}

		private void ChangeLanguageMode(LanguageMode languageMode)
		{
			CurrentLocalizeMode = languageMode;
			CultureInfo.CurrentCulture = languageMode.ToCultureInfo();
			LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(CurrentLocalizeMode.ToLocaleIdentifier());
		}

		private async UniTask LoadAsset(LanguageMode languageMode, CancellationToken token = default(CancellationToken))
		{
			List<UniTask> list = new List<UniTask>();
			string[] fontNames = _languageDataLookup[(int)languageMode].FontNames;
			if (fontNames.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					list.Add(LoadAsset(num2, fontNames[(nint)num], token));
					if (num + 1L >= fontNames.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			list.Add(CollectAdditionalFontDownloadTargets(token));
			await UniTask.WhenAll(list);
		}

		[AsyncStateMachine(typeof(_003CLoadAsset_003Ed__41))]
		private UniTask LoadAsset(int index, string fontName, CancellationToken token = default(CancellationToken))
		{
			_003CLoadAsset_003Ed__41 obj = new _003CLoadAsset_003Ed__41
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				index = index,
				fontName = fontName,
				token = token
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private static bool IsAdditionalFontAssetName(string fontAssetName, string[] additionalFontNames)
		{
			int num = additionalFontNames.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				if (fontAssetName == ZString.Concat(additionalFontNames[(nint)num2], " SDF"))
				{
					return result;
				}
				num3 = additionalFontNames.Length;
				if (num2 + 1L >= num3)
				{
					break;
				}
				long num4 = num2 + 1L;
				result = num2 + 1L < num3;
				num2 = num4;
			}
			return num2 + 1L < num3;
		}

		public void RegisterEmojiSpriteAssetLoadedFunction(Action<TMP_SpriteAsset> func)
		{
			Delegate obj = Delegate.Combine(_onEmojiSpriteAssetLoaded, func);
			if (obj is not null)
			{
				if (!(obj is Action<TMP_SpriteAsset> onEmojiSpriteAssetLoaded))
				{
					throw new InvalidCastException();
				}
				_onEmojiSpriteAssetLoaded = onEmojiSpriteAssetLoaded;
				if (!(obj is Action<TMP_SpriteAsset>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onEmojiSpriteAssetLoaded = null;
			}
			bool flag = EmojiSpriteAsset != null;
			if (func != null && flag)
			{
				func(EmojiSpriteAsset);
			}
		}

		public void UnregisterEmojiSpriteAssetLoadedFunction(Action<TMP_SpriteAsset> func)
		{
			Delegate obj = Delegate.Remove(_onEmojiSpriteAssetLoaded, func);
			if (obj is not null)
			{
				if (!(obj is Action<TMP_SpriteAsset> onEmojiSpriteAssetLoaded))
				{
					throw new InvalidCastException();
				}
				_onEmojiSpriteAssetLoaded = onEmojiSpriteAssetLoaded;
				if (!(obj is Action<TMP_SpriteAsset>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onEmojiSpriteAssetLoaded = null;
			}
		}

		private void UnloadEmojiSpriteAsset()
		{
			if (_emojiSpriteAssetHandle != null)
			{
				if (!SingletonBehaviour<ResourceManager>.ExistsInstance())
				{
					_emojiSpriteAssetHandle = null;
					EmojiSpriteAsset = null;
					return;
				}
				_emojiSpriteAssetHandle.Dispose();
			}
			_emojiSpriteAssetHandle = null;
			EmojiSpriteAsset = null;
		}

		private async UniTask CollectAdditionalFontDownloadTargets(CancellationToken token)
		{
			_additionalFontAddressListToDownload.Clear();
			List<LanguageData>.Enumerator enumerator = _languageDataList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string[] additionalFontNames = ((List<LanguageData>.Enumerator)enumerator).Current.AdditionalFontNames;
					int num = 0;
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						string[] array = additionalFontNames;
						if (num2 >= array.Length)
						{
							break;
						}
						string text = array[(nint)num3];
						string fontAddress = "Font/" + text + "/" + ZString.Concat(text, " SDF");
						if (SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(fontAddress))
						{
							if (await AssetDownloadHelper.GetDownloadSize(fontAddress, token) >= 1L)
							{
								_additionalFontAddressListToDownload.Add(fontAddress);
							}
						}
						else
						{
							_additionalFontAddressListToDownload.Add(fontAddress);
						}
						int num4 = num;
						num = num4 + 1;
						num2 = num4 + 1;
						num3 = (uint)(num4 + 1);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void PrepareUnloadAsset()
		{
			foreach (ResourceHandle loadedFontAssetHandle in _loadedFontAssetHandles)
			{
				_prevFontAssetHandles.Add(loadedFontAssetHandle);
			}
			_loadedFontAssetHandles.Clear();
			_loadedFontAssets.Clear();
			_loadedFontAssetNames.Clear();
			foreach (KeyValuePair<string, ResourceHandle> item in _fontMaterialHandleLookup)
			{
				_prevFontMaterialHandleLookup.Add(item.Key, item.Value);
			}
			_fontMaterialHandleLookup.Clear();
		}

		private void UnloadAsset()
		{
			if (SingletonBehaviour<ResourceManager>.ExistsInstance())
			{
				foreach (ResourceHandle prevFontAssetHandle in _prevFontAssetHandles)
				{
					prevFontAssetHandle.Dispose();
				}
				foreach (KeyValuePair<string, ResourceHandle> item in _prevFontMaterialHandleLookup)
				{
					item.Value.Dispose();
				}
			}
			_prevFontAssetHandles.Clear();
			_prevFontMaterialHandleLookup.Clear();
		}

		private void ChangeFont()
		{
			List<TMP_FontAsset> assets = _loadedFontAssets;
			DelegateSubscriptionUtility.Broadcast(invoke: (Action<List<TMP_FontAsset>> callback) =>
			{
				callback(assets);
			}, broadcaster: ref _onFontChanged, label: "Font changed");
		}

		public void RefreshAllText()
		{
			ChangeFont();
		}

		public void RegisterFontChangedFunction(Action<List<TMP_FontAsset>> func)
		{
			Delegate obj = Delegate.Combine(_onFontChanged, func);
			if (obj is not null)
			{
				if (!(obj is Action<List<TMP_FontAsset>> onFontChanged))
				{
					throw new InvalidCastException();
				}
				_onFontChanged = onFontChanged;
				if (!(obj is Action<List<TMP_FontAsset>>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onFontChanged = null;
			}
		}

		public void UnregisterFontChangedFunction(Action<List<TMP_FontAsset>> func)
		{
			Delegate obj = Delegate.Remove(_onFontChanged, func);
			if (obj is not null)
			{
				if (!(obj is Action<List<TMP_FontAsset>> onFontChanged))
				{
					throw new InvalidCastException();
				}
				_onFontChanged = onFontChanged;
				if (!(obj is Action<List<TMP_FontAsset>>))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_onFontChanged = null;
			}
		}

		public List<TMP_FontAsset> GetCurrentFonts()
		{
			return _loadedFontAssets;
		}

		private string GetMaterialHandleLookupKey(int fontIndex, string materialType)
		{
			return ZString.Concat(fontIndex, "-", materialType);
		}

		public bool ExistsFontMaterial(int fontIndex, string materialType)
		{
			string materialHandleLookupKey = GetMaterialHandleLookupKey(fontIndex, materialType);
			return _fontMaterialHandleLookup.ContainsKey(materialHandleLookupKey);
		}

		public Material GetFontMaterial(int fontIndex, string materialType)
		{
			string materialHandleLookupKey = GetMaterialHandleLookupKey(fontIndex, materialType);
			UnityEngine.Object loadedAsset = _fontMaterialHandleLookup[materialHandleLookupKey].GetLoadedAsset();
			if (loadedAsset is null)
			{
				return null;
			}
			if (!(loadedAsset is Material))
			{
				return null;
			}
			return loadedAsset as Material;
		}

		public Material GetDefaultFontMaterial(int fontIndex)
		{
			return GetFontMaterial(fontIndex, "Default");
		}

		public string GetMaterialType(string materialName)
		{
			string result;
			if (!materialName.Contains(".mat"))
			{
				result = "Default";
			}
			else
			{
				if (false)
				{
					throw new NullReferenceException();
				}
				result = "Default".Replace(".mat", "");
			}
			if (materialName.Contains(" - "))
			{
				return materialName.Substring(materialName.IndexOf(" - ", StringComparison.CurrentCulture)).Replace(" - ", "").Replace(" (Instance)", "");
			}
			return result;
		}

		public void ApplyLanguageLineSpacing(TMP_Text tmpText)
		{
			if (!(tmpText == null))
			{
				switch (CurrentLocalizeMode)
				{
				case LanguageMode.English:
					tmpText.lineSpacing = -100f;
					break;
				default:
					tmpText.lineSpacing = 0f;
					break;
				case LanguageMode.TraditionalChinese:
				case LanguageMode.SimplifiedChinese:
				case LanguageMode.Korean:
					tmpText.lineSpacing = 5f;
					break;
				}
			}
		}

		public bool TryGetFontIndex(string fontAssetName, out int index)
		{
			List<LanguageData> languageDataList = _languageDataList;
			index = -1;
			if (languageDataList.Count != 0)
			{
				int num = _japaneseFontNameLookupTable.IndexOf(fontAssetName);
				if ((uint)num >> 31 << 31 != 0)
				{
					string[] array = _loadedFontAssetNames.ToArray();
					if (array.Length < 1)
					{
						return false;
					}
					long num2 = 0L;
					num = 0;
					while (true)
					{
						if (array[(nint)num2] == fontAssetName)
						{
							index = num;
							return true;
						}
						if (num2 + 1L >= array.Length)
						{
							break;
						}
						num2++;
						num++;
					}
					return false;
				}
				index = num;
				return true;
			}
			return false;
		}

		public string GetLocalizedText(string textId)
		{
			if (string.IsNullOrEmpty(textId))
			{
				Debug.LogError("[LocalizeManager] GetLocalizedText: null または空文字が渡されました。");
				return textId;
			}
			IMasterLocalizationLoader masterLocalizationLoader = MasterLocalizationLoader;
			if (masterLocalizationLoader != null)
			{
				return masterLocalizationLoader.GetLocalizedText(textId, CurrentLocalizeMode);
			}
			return string.Empty;
		}

		private void InitJapaneseFontLookUpTable()
		{
			_japaneseFontNameLookupTable.Clear();
			string[] fontNames = _languageDataLookup[0].FontNames;
			if (fontNames.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					string text = fontNames[(nint)num];
					_japaneseFontNameLookupTable.Add(text + " SDF");
					if (num + 1L >= fontNames.Length)
					{
						break;
					}
					num++;
				}
			}
			string[] additionalFontNames = _languageDataLookup[0].AdditionalFontNames;
			if (additionalFontNames.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				string text2 = additionalFontNames[(nint)num2];
				_japaneseFontNameLookupTable.Add(text2 + " SDF");
				if (num2 + 1L >= additionalFontNames.Length)
				{
					break;
				}
				num2++;
			}
		}
	}
}
