using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Common.Master;
using CriWare;
using CriWare.Assets;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Resource;
using UnityEngine;

namespace Fwk.Sound
{
	public class SoundCueSheetLoader
	{
		[CompilerGenerated]
		internal sealed class _003C_003Ec__DisplayClass24_0
		{
			public SoundCueSheetLoader _003C_003E4__this;

			public string cueSheetName;

			public Func<bool> _003C_003E9__1;

			public Func<bool> _003C_003E9__2;
		}

		[CompilerGenerated]
		internal sealed class _003C_003Ec__DisplayClass24_1
		{
			public CriAtomAcbAsset asset;
		}

		[CompilerGenerated]
		internal sealed class _003C_003Ec__DisplayClass29_0
		{
			public SoundCueSheetLoader _003C_003E4__this;

			public string cueSheetName;

			public Func<bool> _003C_003E9__1;

			public Func<bool> _003C_003E9__2;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadCueSheetCoreAsync_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public SoundCueSheetLoader _003C_003E4__this;

			public string cueSheetName;

			public CancellationToken token;

			internal _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

			internal _003C_003Ec__DisplayClass24_1 _003C_003E8__2;

			internal CancellationTokenSource _003ClinkedCts_003E5__2;

			internal bool _003CkeepReferenceCount_003E5__3;

			internal string _003Caddress_003E5__4;

			internal ResourceHandle<CriAtomAcbAsset> _003Chandle_003E5__5;

			internal bool _003CkeepHandle_003E5__6;

			internal CriAtomAcbAsset _003CaddedAsset_003E5__7;

			internal UniTask.Awaiter _003C_003Eu__1;

			internal UniTask<ResourceHandle<CriAtomAcbAsset>>.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				Exception ex3 = default;
				int num8;
				bool flag7;
				try
				{
					int num = _003C_003E1__state;
					SoundCueSheetLoader soundCueSheetLoader = _003C_003E4__this;
					int num2;
					if ((uint)num > 4u)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass24_0();
						_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
						_003C_003E8__1.cueSheetName = cueSheetName;
						_003ClinkedCts_003E5__2 = CreateResetLinkedTokenSource(token);
						num2 = (((uint)num > 4u) ? 1 : 0);
					}
					else
					{
						num2 = 0;
					}
					bool flag = default;
					bool flag2 = default;
					Exception ex = default;
					bool flag3;
					Exception ex14;
					try
					{
						switch (num2)
						{
						case 1:
						{
							CancellationTokenSource cancellationTokenSource = _003ClinkedCts_003E5__2;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							token = cancellationTokenSource.Token;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							_003C_003Ec__DisplayClass24_0 obj = _003C_003E8__1;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							string text = obj.cueSheetName;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							int num3 = soundCueSheetLoader.IncrementReferenceCount(text);
							_003CkeepReferenceCount_003E5__3 = false;
							break;
						}
						}
						bool flag4 = default;
						bool flag5 = default;
						Exception ex2 = default;
						Exception ex10;
						try
						{
							UniTask.Awaiter awaiter;
							UniTask.Awaiter awaiter2;
							UniTask.Awaiter awaiter3;
							if (num <= 2)
							{
								if (num == 0)
								{
									awaiter = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									num = -1;
									flag3 = true;
									goto IL_07af;
								}
								if (num == 1)
								{
									awaiter2 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag3 = true;
									num = -1;
									goto IL_0aba;
								}
								if (num == 2)
								{
									awaiter3 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									num = -1;
									flag3 = true;
									goto IL_0daf;
								}
							}
							else if ((uint)(num + -3) < 2u)
							{
								flag3 = (uint)num >> 31 != 0;
								goto IL_0feb;
							}
							_003C_003Ec__DisplayClass24_0 obj2 = _003C_003E8__1;
							flag4 = (uint)num >> 31 != 0;
							flag5 = false;
							ex2 = null;
							flag4 = (uint)num >> 31 != 0;
							flag5 = false;
							ex2 = null;
							if (soundCueSheetLoader == null)
							{
								throw new NullReferenceException();
							}
							string text2 = obj2.cueSheetName;
							flag4 = (uint)num >> 31 != 0;
							flag5 = false;
							ex2 = null;
							if (!soundCueSheetLoader.IsCueSheetLoaded(text2))
							{
								_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals9 = _003C_003E8__1;
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								ex2 = null;
								Func<bool> predicate = () => CS_0024_003C_003E8__locals9._003C_003E4__this._loadingCueSheetNames.Count < 5;
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								ex2 = null;
								CancellationToken cancellationToken = token;
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								ex2 = null;
								UniTask task = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, cancellationToken);
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								ex2 = null;
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								ex2 = null;
								if (task.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task);
									flag3 = flag4;
									awaiter = awaiter4;
									goto IL_07af;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								flag4 = false;
								flag5 = false;
								ex2 = null;
								UniTask.Awaiter awaiter5 = new UniTask.Awaiter(in task);
								flag4 = false;
								flag5 = false;
								ex2 = null;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
								goto IL_23b7;
							}
							flag3 = (uint)num >> 31 != 0;
							goto end_IL_02ff;
							IL_0aba:
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							awaiter2.GetResult();
							_003C_003Ec__DisplayClass24_0 obj3 = _003C_003E8__1;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							if (soundCueSheetLoader == null)
							{
								throw new NullReferenceException();
							}
							string text3 = obj3.cueSheetName;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							if (!soundCueSheetLoader.IsCueSheetLoaded(text3))
							{
								_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals10 = _003C_003E8__1;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								Func<bool> func = CS_0024_003C_003E8__locals10._003C_003E9__2;
								if (func == null)
								{
									flag4 = flag3;
									flag5 = false;
									ex2 = null;
									func = () => CS_0024_003C_003E8__locals10._003C_003E4__this._loadingCueSheetNames.Count < 5;
									flag4 = flag3;
									flag5 = false;
									ex2 = null;
									CS_0024_003C_003E8__locals10._003C_003E9__2 = func;
									flag4 = flag3;
									flag5 = false;
									ex2 = null;
								}
								CancellationToken cancellationToken2 = token;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								UniTask task2 = UniTask.WaitUntil(func, PlayerLoopTiming.Update, cancellationToken2);
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								if (task2.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter6 = new UniTask.Awaiter(in task2);
									flag3 = flag4;
									awaiter3 = awaiter6;
									goto IL_0daf;
								}
								_003C_003E1__state = 2;
								_003C_003Eu__1 = new UniTask.Awaiter(in task2);
								flag4 = false;
								flag5 = false;
								ex2 = null;
								UniTask.Awaiter awaiter7 = new UniTask.Awaiter(in task2);
								flag4 = false;
								flag5 = false;
								ex2 = null;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
								goto IL_23b7;
							}
							goto end_IL_02ff;
							IL_0daf:
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							awaiter3.GetResult();
							goto IL_07d4;
							IL_0feb:
							Exception ex9;
							try
							{
								UniTask<ResourceHandle<CriAtomAcbAsset>>.Awaiter awaiter8;
								if (num == 3)
								{
									awaiter8 = _003C_003Eu__2;
									_003C_003Eu__2 = default;
									_003C_003E1__state = -1;
									flag3 = true;
									goto IL_11a9;
								}
								UniTask.Awaiter awaiter9;
								if (num == 4)
								{
									awaiter9 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag3 = true;
								}
								else
								{
									ex3 = null;
									ex3 = null;
									_003C_003E8__2 = new _003C_003Ec__DisplayClass24_1();
									ex3 = null;
									string filepath = _003Caddress_003E5__4;
									CancellationToken cancellationToken3 = token;
									ex3 = null;
									UniTask<ResourceHandle<CriAtomAcbAsset>> task3 = ResourceManager.LoadAsync<CriAtomAcbAsset>(filepath, cancellationToken3);
									ex3 = null;
									awaiter8 = new UniTask<ResourceHandle<CriAtomAcbAsset>>.Awaiter(in task3);
									ex3 = null;
									if (awaiter8.IsCompleted)
									{
										goto IL_11a9;
									}
									_003C_003E1__state = 3;
									_003C_003Eu__2 = awaiter8;
									flag3 = false;
									ex3 = null;
									flag3 = false;
									ex3 = null;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter8, ref this);
									goto end_IL_0feb;
								}
								IL_1a19:
								ex3 = null;
								awaiter9.GetResult();
								_003C_003Ec__DisplayClass24_1 obj4 = _003C_003E8__2;
								ex3 = null;
								CriAtomAcbAsset criAtomAcbAsset = obj4.asset;
								ex3 = null;
								ex3 = null;
								if (criAtomAcbAsset.Loaded)
								{
									_003C_003Ec__DisplayClass24_0 obj5 = _003C_003E8__1;
									ex3 = null;
									List<string> s_cueSheetNames = SoundCueSheetLoader.s_cueSheetNames;
									ex3 = null;
									ex3 = null;
									s_cueSheetNames.Add(obj5.cueSheetName);
									_003C_003Ec__DisplayClass24_0 obj6 = _003C_003E8__1;
									ex3 = null;
									Dictionary<string, ResourceHandle<CriAtomAcbAsset>> cueSheetHandles = _cueSheetHandles;
									ex3 = null;
									string key = obj6.cueSheetName;
									ResourceHandle<CriAtomAcbAsset> value = _003Chandle_003E5__5;
									ex3 = null;
									cueSheetHandles[key] = value;
									_003C_003E8__2 = null;
									_003CkeepHandle_003E5__6 = true;
									_003CkeepReferenceCount_003E5__3 = true;
									ex3 = null;
									goto IL_1eaf;
								}
								string[] array = new string[6];
								ex3 = null;
								ex3 = null;
								ex3 = null;
								array[0] = "Failed to load sound cue sheet data: ";
								ex3 = null;
								_003C_003Ec__DisplayClass24_0 obj7 = _003C_003E8__1;
								ex3 = null;
								int num4 = array.Length;
								ex3 = null;
								if ((uint)num4 >> 1 << 1 == 0)
								{
									throw new IndexOutOfRangeException();
								}
								array[1] = obj7.cueSheetName;
								ex3 = null;
								ex3 = null;
								array[2] = " (address: ";
								ex3 = null;
								int num5 = array.Length;
								ex3 = null;
								if ((uint)num5 >> 2 << 2 == 0)
								{
									throw new IndexOutOfRangeException();
								}
								array[3] = _003Caddress_003E5__4;
								ex3 = null;
								ex3 = null;
								array[4] = ")";
								ex3 = null;
								ex3 = null;
								object arg = Time.frameCount;
								ex3 = null;
								_003C_003Ec__DisplayClass24_1 obj8 = _003C_003E8__2;
								ex3 = null;
								CriAtomAcbAsset criAtomAcbAsset2 = obj8.asset;
								ex3 = null;
								ex3 = null;
								object arg2 = criAtomAcbAsset2.Status;
								ex3 = null;
								ex3 = null;
								string text4 = $" f:{arg} status:{arg2}";
								ex3 = null;
								array[5] = text4;
								ex3 = null;
								ex3 = null;
								string message = string.Concat(array);
								ex3 = null;
								Debug.LogError(message);
								goto IL_1ed7;
								IL_11a9:
								ex3 = null;
								_003Chandle_003E5__5 = awaiter8.GetResult();
								ex3 = null;
								ResourceHandle<CriAtomAcbAsset> resourceHandle = _003Chandle_003E5__5;
								ex3 = null;
								_003C_003Ec__DisplayClass24_1 obj9 = _003C_003E8__2;
								ex3 = null;
								CriAtomAcbAsset asset = resourceHandle.GetAsset();
								ex3 = null;
								obj9.asset = asset;
								ex3 = null;
								_003C_003Ec__DisplayClass24_1 obj10 = _003C_003E8__2;
								ex3 = null;
								CriAtomAcbAsset criAtomAcbAsset3 = obj10.asset;
								ex3 = null;
								if (criAtomAcbAsset3 == null)
								{
									string[] array2 = new string[6];
									ex3 = null;
									ex3 = null;
									ex3 = null;
									array2[0] = "Failed to load sound cue sheet: ";
									ex3 = null;
									_003C_003Ec__DisplayClass24_0 obj11 = _003C_003E8__1;
									ex3 = null;
									int num6 = array2.Length;
									ex3 = null;
									if ((uint)num6 >> 1 << 1 == 0)
									{
										throw new IndexOutOfRangeException();
									}
									array2[1] = obj11.cueSheetName;
									ex3 = null;
									ex3 = null;
									array2[2] = " (address: ";
									ex3 = null;
									int num7 = array2.Length;
									ex3 = null;
									if ((uint)num7 >> 2 << 2 == 0)
									{
										throw new IndexOutOfRangeException();
									}
									array2[3] = _003Caddress_003E5__4;
									ex3 = null;
									ex3 = null;
									array2[4] = ")";
									ex3 = null;
									ex3 = null;
									object arg3 = Time.frameCount;
									ex3 = null;
									ex3 = null;
									object arg4 = Application.internetReachability;
									ex3 = null;
									ex3 = null;
									string text5 = $" f:{arg3} reachability:{arg4}";
									ex3 = null;
									array2[5] = text5;
									ex3 = null;
									ex3 = null;
									string message2 = string.Concat(array2);
									ex3 = null;
									Debug.LogError(message2);
									goto IL_1ed7;
								}
								_003C_003Ec__DisplayClass24_1 obj12 = _003C_003E8__2;
								ex3 = null;
								_003CaddedAsset_003E5__7 = obj12.asset;
								ex3 = null;
								try
								{
									CriAtomAssetsLoader.AddCueSheet(_003C_003E8__2.asset);
								}
								catch (Exception ex4)
								{
									ex3 = ex4;
									Exception ex5;
									try
									{
										if (ex3 != null && ex3 is Exception)
										{
											ex5 = ex3 as Exception;
											goto IL_164b;
										}
									}
									catch (Exception)
									{
									}
									goto IL_18c2;
									IL_164b:
									bool flag6 = ex3 is OperationCanceledException;
									if (!(flag6 && flag6))
									{
										Debug.LogError("Failed to add sound cue sheet: " + _003C_003E8__1.cueSheetName + " (address: " + _003Caddress_003E5__4 + ")" + $" f:{Time.frameCount} {ex5.Message}");
										goto IL_1ed7;
									}
									IL_18c2:
									Exception ex7 = ex3;
									ex3 = null;
									throw ex7;
								}
								_003C_003Ec__DisplayClass24_1 CS_0024_003C_003E8__locals12 = _003C_003E8__2;
								ex3 = null;
								Func<bool> predicate2 = () => CS_0024_003C_003E8__locals12.asset.Loaded || CS_0024_003C_003E8__locals12.asset.Status == CriAtomExAcbLoader.Status.Error;
								ex3 = null;
								CancellationToken cancellationToken4 = token;
								ex3 = null;
								UniTask task4 = UniTask.WaitUntil(predicate2, PlayerLoopTiming.Update, cancellationToken4);
								ex3 = null;
								ex3 = null;
								if (task4.Status != UniTaskStatus.Pending)
								{
									awaiter9 = new UniTask.Awaiter(in task4);
									goto IL_1a19;
								}
								_003C_003E1__state = 4;
								_003C_003Eu__1 = new UniTask.Awaiter(in task4);
								flag3 = false;
								ex3 = null;
								UniTask.Awaiter awaiter10 = new UniTask.Awaiter(in task4);
								flag3 = false;
								ex3 = null;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter10, ref this);
								end_IL_0feb:;
							}
							catch (Exception ex8)
							{
								ex9 = ex8;
								num8 = 0;
								flag7 = false;
								goto IL_1f14;
							}
							flag3 = false;
							ex9 = null;
							num8 = 12;
							flag7 = false;
							ex3 = null;
							goto IL_1f14;
							IL_07af:
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							awaiter.GetResult();
							goto IL_07d4;
							IL_1ed7:
							bool flag8 = _003CkeepReferenceCount_003E5__3;
							bool flag9 = flag8;
							ex3 = null;
							flag7 = flag9;
							num8 = 10;
							ex9 = null;
							goto IL_1f14;
							IL_07d4:
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							_003C_003Ec__DisplayClass24_0 obj13 = _003C_003E8__1;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							HashSet<string> loadingCueSheetNames = soundCueSheetLoader._loadingCueSheetNames;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							string item = obj13.cueSheetName;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							bool flag10 = loadingCueSheetNames.Add(item);
							_003C_003Ec__DisplayClass24_0 CS_0024_003C_003E8__locals14 = _003C_003E8__1;
							if (!flag10)
							{
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								Func<bool> func2 = CS_0024_003C_003E8__locals14._003C_003E9__1;
								if (func2 == null)
								{
									flag4 = flag3;
									flag5 = false;
									ex2 = null;
									func2 = () => !CS_0024_003C_003E8__locals14._003C_003E4__this._loadingCueSheetNames.Contains(CS_0024_003C_003E8__locals14.cueSheetName);
									flag4 = flag3;
									flag5 = false;
									ex2 = null;
									CS_0024_003C_003E8__locals14._003C_003E9__1 = func2;
									flag4 = flag3;
									flag5 = false;
									ex2 = null;
								}
								CancellationToken cancellationToken5 = token;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								UniTask task5 = UniTask.WaitUntil(func2, PlayerLoopTiming.Update, cancellationToken5);
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								if (task5.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter11 = new UniTask.Awaiter(in task5);
									flag3 = flag4;
									awaiter2 = awaiter11;
									goto IL_0aba;
								}
								_003C_003E1__state = 1;
								_003C_003Eu__1 = new UniTask.Awaiter(in task5);
								flag4 = false;
								flag5 = false;
								ex2 = null;
								UniTask.Awaiter awaiter12 = new UniTask.Awaiter(in task5);
								flag4 = false;
								flag5 = false;
								ex2 = null;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter12, ref this);
								goto IL_23b7;
							}
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							string text6 = CS_0024_003C_003E8__locals14.cueSheetName;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							if (!soundCueSheetLoader.IsCueSheetLoaded(text6))
							{
								_003C_003Ec__DisplayClass24_0 obj14 = _003C_003E8__1;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								string text7 = obj14.cueSheetName;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								_003Caddress_003E5__4 = SoundAssetHelper.GetAcbAddressablePath(text7);
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								_003Chandle_003E5__5 = null;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								_003CaddedAsset_003E5__7 = null;
								_003CkeepHandle_003E5__6 = false;
								flag4 = flag3;
								flag5 = false;
								ex2 = null;
								goto IL_0feb;
							}
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							_003C_003Ec__DisplayClass24_0 obj15 = _003C_003E8__1;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							HashSet<string> loadingCueSheetNames2 = soundCueSheetLoader._loadingCueSheetNames;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							string item2 = obj15.cueSheetName;
							flag4 = flag3;
							flag5 = false;
							ex2 = null;
							bool flag11 = loadingCueSheetNames2.Remove(item2);
							goto end_IL_02ff;
							IL_1eaf:
							ex9 = null;
							num8 = 31;
							flag7 = false;
							ex3 = null;
							IL_1f14:
							if (flag3)
							{
								if (!_003CkeepHandle_003E5__6)
								{
									CriAtomAcbAsset criAtomAcbAsset4 = _003CaddedAsset_003E5__7;
									flag4 = flag3;
									flag5 = flag7;
									ex2 = ex3;
									if (criAtomAcbAsset4 != null)
									{
										CriAtomAcbAsset acbAsset = _003CaddedAsset_003E5__7;
										flag4 = flag3;
										flag5 = flag7;
										ex2 = ex3;
										CriAtomAssetsLoader.ReleaseCueSheet(acbAsset);
									}
									ResourceHandle<CriAtomAcbAsset> resourceHandle2 = _003Chandle_003E5__5;
									if (resourceHandle2 != null)
									{
										flag4 = flag3;
										flag5 = flag7;
										ex2 = ex3;
										flag4 = flag3;
										flag5 = flag7;
										ex2 = ex3;
										resourceHandle2.Dispose();
									}
								}
								flag4 = flag3;
								flag5 = flag7;
								ex2 = ex3;
								_003C_003Ec__DisplayClass24_0 obj16 = _003C_003E8__1;
								flag4 = flag3;
								flag5 = flag7;
								ex2 = ex3;
								HashSet<string> loadingCueSheetNames3 = soundCueSheetLoader._loadingCueSheetNames;
								flag4 = flag3;
								flag5 = flag7;
								ex2 = ex3;
								string item3 = obj16.cueSheetName;
								flag4 = flag3;
								flag5 = flag7;
								ex2 = ex3;
								bool flag12 = loadingCueSheetNames3.Remove(item3);
							}
							if (ex9 == null)
							{
								if (num8 != 31 && num8 != 0)
								{
									ex10 = null;
									goto IL_2429;
								}
								_003Caddress_003E5__4 = null;
								flag4 = flag3;
								flag5 = flag7;
								ex2 = ex3;
								_003Chandle_003E5__5 = null;
								flag4 = flag3;
								flag5 = flag7;
								ex2 = ex3;
								_003CaddedAsset_003E5__7 = null;
								flag4 = flag3;
								flag5 = flag7;
								ex2 = ex3;
								goto IL_2415;
							}
							flag4 = flag3;
							flag5 = flag7;
							ex2 = ex3;
							throw ex9;
							end_IL_02ff:;
						}
						catch (Exception ex11)
						{
							try
							{
								ex3 = ex2;
								bool flag13 = ex11 is OperationCanceledException;
								ex3 = ex2;
								if (!flag13)
								{
									ex3 = ex2;
									ex3 = ex2;
								}
								if (flag13)
								{
									ex3 = ex2;
									throw;
								}
								_003C_003Ec__DisplayClass24_0 obj17 = _003C_003E8__1;
								ex3 = ex11;
								string text8 = obj17.cueSheetName;
								ex3 = ex11;
								ex3 = ex11;
								string message3 = "Failed to load sound cue sheet: " + text8;
								ex3 = ex11;
								Debug.LogError(message3);
								ex3 = ex11;
								Debug.LogException(ex11);
							}
							catch (Exception ex12)
							{
								ex10 = ex12;
								flag3 = flag4;
								num8 = 0;
								flag7 = flag5;
								goto IL_2429;
							}
							flag3 = flag4;
							flag7 = flag5;
							ex3 = ex2;
							goto IL_2415;
						}
						_003CkeepReferenceCount_003E5__3 = true;
						ex10 = null;
						num8 = 10;
						flag7 = true;
						ex3 = null;
						IL_2429:
						if (flag3 && !_003CkeepReferenceCount_003E5__3)
						{
							_003C_003Ec__DisplayClass24_0 obj18 = _003C_003E8__1;
							flag = flag3;
							flag2 = flag7;
							ex = ex3;
							flag = flag3;
							flag2 = flag7;
							ex = ex3;
							string text9 = obj18.cueSheetName;
							flag = flag3;
							flag2 = flag7;
							ex = ex3;
							int num9 = soundCueSheetLoader.DecrementReferenceCount(text9);
						}
						if (ex10 != null)
						{
							flag = flag3;
							flag2 = flag7;
							ex = ex3;
							throw ex10;
						}
						goto end_IL_0132;
						IL_23b7:
						flag3 = false;
						ex10 = null;
						num8 = 12;
						flag7 = false;
						ex3 = null;
						goto IL_2429;
						IL_2415:
						ex10 = null;
						num8 = 37;
						goto IL_2429;
						end_IL_0132:;
					}
					catch (Exception ex13)
					{
						ex14 = ex13;
						flag3 = flag;
						num8 = 0;
						flag7 = flag2;
						ex3 = ex;
						goto IL_2607;
					}
					if (num8 != 37 && num8 != 0)
					{
						ex14 = null;
					}
					else
					{
						bool flag14 = _003CkeepReferenceCount_003E5__3;
						flag7 = flag14;
						num8 = 10;
						ex14 = null;
					}
					IL_2607:
					if (flag3)
					{
						((IDisposable)_003ClinkedCts_003E5__2)?.Dispose();
					}
					if (ex14 != null)
					{
						throw ex14;
					}
				}
				catch (Exception ex15)
				{
					ex3 = ex15;
					goto IL_273e;
				}
				switch (num8)
				{
				default:
					return;
				case 10:
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003ClinkedCts_003E5__2 = null;
					_003C_003Et__builder.SetResult(flag7);
					return;
				case 0:
					break;
				}
				IL_273e:
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003ClinkedCts_003E5__2 = null;
				_003C_003Et__builder.SetException(ex3);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadSplitCueSheetCoreAsync_003Ed__29 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public SoundCueSheetLoader _003C_003E4__this;

			public string cueSheetName;

			public CancellationToken token;

			internal _003C_003Ec__DisplayClass29_0 _003C_003E8__1;

			public string address;

			internal CancellationTokenSource _003ClinkedCts_003E5__2;

			internal bool _003CkeepReferenceCount_003E5__3;

			internal ResourceHandle<SplitAcbData> _003Chandle_003E5__4;

			internal UniTask.Awaiter _003C_003Eu__1;

			internal UniTask<ResourceHandle<SplitAcbData>>.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				int num4;
				bool flag6;
				Exception ex4 = default;
				try
				{
					int num = _003C_003E1__state;
					SoundCueSheetLoader soundCueSheetLoader = _003C_003E4__this;
					int num2;
					if ((uint)num > 3u)
					{
						_003C_003E8__1 = new _003C_003Ec__DisplayClass29_0();
						_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
						_003C_003E8__1.cueSheetName = cueSheetName;
						_003ClinkedCts_003E5__2 = CreateResetLinkedTokenSource(token);
						num2 = (((uint)num > 3u) ? 1 : 0);
					}
					else
					{
						num2 = 0;
					}
					bool flag = default;
					bool flag2 = default;
					Exception ex = default;
					bool flag3;
					Exception ex9;
					try
					{
						switch (num2)
						{
						case 1:
						{
							CancellationTokenSource cancellationTokenSource = _003ClinkedCts_003E5__2;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							token = cancellationTokenSource.Token;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							_003C_003Ec__DisplayClass29_0 obj = _003C_003E8__1;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							string text = obj.cueSheetName;
							flag = (uint)num >> 31 != 0;
							flag2 = false;
							ex = null;
							int num3 = soundCueSheetLoader.IncrementReferenceCount(text);
							_003CkeepReferenceCount_003E5__3 = false;
							break;
						}
						}
						bool flag4 = default;
						bool flag5 = default;
						Exception ex3;
						try
						{
							UniTask.Awaiter awaiter;
							UniTask.Awaiter awaiter2;
							UniTask.Awaiter awaiter3;
							if (num <= 1)
							{
								if (num == 0)
								{
									awaiter = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									num = -1;
									flag3 = true;
									goto IL_0739;
								}
								if (num == 1)
								{
									awaiter2 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag3 = true;
									num = -1;
									goto IL_0a60;
								}
							}
							else
							{
								if (num == 2)
								{
									awaiter3 = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									num = -1;
									flag3 = true;
									goto IL_0798;
								}
								if (num == 3)
								{
									flag3 = (uint)num >> 31 != 0;
									goto IL_0d35;
								}
							}
							_003C_003Ec__DisplayClass29_0 obj2 = _003C_003E8__1;
							flag4 = (uint)num >> 31 != 0;
							flag5 = false;
							flag4 = (uint)num >> 31 != 0;
							flag5 = false;
							if (soundCueSheetLoader == null)
							{
								throw new NullReferenceException();
							}
							string text2 = obj2.cueSheetName;
							flag4 = (uint)num >> 31 != 0;
							flag5 = false;
							if (!soundCueSheetLoader.IsCueSheetLoaded(text2))
							{
								_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals7 = _003C_003E8__1;
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								Func<bool> predicate = () => CS_0024_003C_003E8__locals7._003C_003E4__this._loadingCueSheetNames.Count < 5;
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								CancellationToken cancellationToken = token;
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								UniTask task = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, cancellationToken);
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								flag4 = (uint)num >> 31 != 0;
								flag5 = false;
								if (task.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task);
									flag3 = flag4;
									awaiter = awaiter4;
									goto IL_0739;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								flag4 = false;
								flag5 = false;
								UniTask.Awaiter awaiter5 = new UniTask.Awaiter(in task);
								flag4 = false;
								flag5 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
								goto IL_17a1;
							}
							flag3 = (uint)num >> 31 != 0;
							goto end_IL_02ff;
							IL_125f:
							_003CkeepReferenceCount_003E5__3 = true;
							Exception ex2 = null;
							num4 = 23;
							flag6 = false;
							goto IL_12b3;
							IL_07b8:
							flag4 = flag3;
							flag5 = false;
							_003C_003Ec__DisplayClass29_0 obj3 = _003C_003E8__1;
							flag4 = flag3;
							flag5 = false;
							HashSet<string> loadingCueSheetNames = soundCueSheetLoader._loadingCueSheetNames;
							flag4 = flag3;
							flag5 = false;
							string item = obj3.cueSheetName;
							flag4 = flag3;
							flag5 = false;
							if (!loadingCueSheetNames.Add(item))
							{
								_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals9 = _003C_003E8__1;
								flag4 = flag3;
								flag5 = false;
								Func<bool> func = CS_0024_003C_003E8__locals9._003C_003E9__1;
								if (func == null)
								{
									flag4 = flag3;
									flag5 = false;
									func = () => !CS_0024_003C_003E8__locals9._003C_003E4__this._loadingCueSheetNames.Contains(CS_0024_003C_003E8__locals9.cueSheetName);
									flag4 = flag3;
									flag5 = false;
									CS_0024_003C_003E8__locals9._003C_003E9__1 = func;
									flag4 = flag3;
									flag5 = false;
								}
								CancellationToken cancellationToken2 = token;
								flag4 = flag3;
								flag5 = false;
								UniTask task2 = UniTask.WaitUntil(func, PlayerLoopTiming.Update, cancellationToken2);
								flag4 = flag3;
								flag5 = false;
								flag4 = flag3;
								flag5 = false;
								if (task2.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter6 = new UniTask.Awaiter(in task2);
									flag3 = flag4;
									awaiter2 = awaiter6;
									goto IL_0a60;
								}
								_003C_003E1__state = 1;
								_003C_003Eu__1 = new UniTask.Awaiter(in task2);
								flag4 = false;
								flag5 = false;
								UniTask.Awaiter awaiter7 = new UniTask.Awaiter(in task2);
								flag4 = false;
								flag5 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter7, ref this);
								goto IL_17a1;
							}
							_003Chandle_003E5__4 = null;
							flag4 = flag3;
							flag5 = false;
							goto IL_0d35;
							IL_12b3:
							if (flag3)
							{
								ResourceHandle<SplitAcbData> resourceHandle = _003Chandle_003E5__4;
								if (resourceHandle != null)
								{
									flag4 = flag3;
									flag5 = flag6;
									flag4 = flag3;
									flag5 = flag6;
									resourceHandle.Dispose();
								}
								flag4 = flag3;
								flag5 = flag6;
								_003C_003Ec__DisplayClass29_0 obj4 = _003C_003E8__1;
								flag4 = flag3;
								flag5 = flag6;
								HashSet<string> loadingCueSheetNames2 = soundCueSheetLoader._loadingCueSheetNames;
								flag4 = flag3;
								flag5 = flag6;
								string item2 = obj4.cueSheetName;
								flag4 = flag3;
								flag5 = flag6;
								bool flag7 = loadingCueSheetNames2.Remove(item2);
							}
							if (ex2 == null)
							{
								if (num4 != 23 && num4 != 0)
								{
									ex3 = null;
									ex4 = null;
									goto IL_1812;
								}
								_003Chandle_003E5__4 = null;
								flag4 = flag3;
								flag5 = flag6;
								goto IL_17f9;
							}
							flag4 = flag3;
							flag5 = flag6;
							throw ex2;
							IL_0a60:
							flag4 = flag3;
							flag5 = false;
							awaiter2.GetResult();
							_003C_003Ec__DisplayClass29_0 obj5 = _003C_003E8__1;
							flag4 = flag3;
							flag5 = false;
							flag4 = flag3;
							flag5 = false;
							if (soundCueSheetLoader == null)
							{
								throw new NullReferenceException();
							}
							string text3 = obj5.cueSheetName;
							flag4 = flag3;
							flag5 = false;
							if (!soundCueSheetLoader.IsCueSheetLoaded(text3))
							{
								_003C_003Ec__DisplayClass29_0 CS_0024_003C_003E8__locals10 = _003C_003E8__1;
								flag4 = flag3;
								flag5 = false;
								Func<bool> func2 = CS_0024_003C_003E8__locals10._003C_003E9__2;
								if (func2 == null)
								{
									flag4 = flag3;
									flag5 = false;
									func2 = () => CS_0024_003C_003E8__locals10._003C_003E4__this._loadingCueSheetNames.Count < 5;
									flag4 = flag3;
									flag5 = false;
									CS_0024_003C_003E8__locals10._003C_003E9__2 = func2;
									flag4 = flag3;
									flag5 = false;
								}
								CancellationToken cancellationToken3 = token;
								flag4 = flag3;
								flag5 = false;
								UniTask task3 = UniTask.WaitUntil(func2, PlayerLoopTiming.Update, cancellationToken3);
								flag4 = flag3;
								flag5 = false;
								flag4 = flag3;
								flag5 = false;
								if (task3.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter8 = new UniTask.Awaiter(in task3);
									flag3 = flag4;
									awaiter3 = awaiter8;
									goto IL_0798;
								}
								_003C_003E1__state = 2;
								_003C_003Eu__1 = new UniTask.Awaiter(in task3);
								flag4 = false;
								flag5 = false;
								UniTask.Awaiter awaiter9 = new UniTask.Awaiter(in task3);
								flag4 = false;
								flag5 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter9, ref this);
								goto IL_17a1;
							}
							goto end_IL_02ff;
							IL_0798:
							flag4 = flag3;
							flag5 = false;
							awaiter3.GetResult();
							goto IL_07b8;
							IL_0739:
							flag4 = flag3;
							flag5 = false;
							awaiter.GetResult();
							goto IL_07b8;
							IL_0d35:
							try
							{
								UniTask<ResourceHandle<SplitAcbData>>.Awaiter awaiter10;
								if (num == 3)
								{
									awaiter10 = _003C_003Eu__2;
									_003C_003Eu__2 = default;
									_003C_003E1__state = -1;
									flag3 = true;
								}
								else
								{
									awaiter10 = new UniTask<ResourceHandle<SplitAcbData>>.Awaiter(ResourceManager.LoadAsync<SplitAcbData>(address, token));
									if (awaiter10.IsCompleted)
									{
										goto IL_0e05;
									}
									_003C_003E1__state = 3;
									_003C_003Eu__2 = awaiter10;
									flag3 = false;
									flag3 = false;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter10, ref this);
									goto end_IL_0d35;
								}
								IL_0e05:
								_003Chandle_003E5__4 = awaiter10.GetResult();
								SplitAcbData asset = _003Chandle_003E5__4.GetAsset();
								if (asset == null)
								{
									string[] array = new string[6] { "Failed to load SplitAcbData: ", null, null, null, null, null };
									_003C_003Ec__DisplayClass29_0 obj6 = _003C_003E8__1;
									if ((uint)array.Length >> 1 << 1 == 0)
									{
										throw new IndexOutOfRangeException();
									}
									array[1] = obj6.cueSheetName;
									array[2] = " (address: ";
									if ((uint)array.Length >> 2 << 2 == 0)
									{
										throw new IndexOutOfRangeException();
									}
									array[3] = address;
									array[4] = ")";
									array[5] = $" f:{Time.frameCount} reachability:{Application.internetReachability}";
									Debug.LogError(string.Concat(array));
									goto IL_122d;
								}
								(CriAtomExAcb, AcbMemoryContainer) tuple = SplitAcbLoader.Load(asset);
								_003C_003Ec__DisplayClass29_0 obj7 = _003C_003E8__1;
								Dictionary<string, (CriAtomExAcb, AcbMemoryContainer)> splitAcbs = soundCueSheetLoader._splitAcbs;
								string key = obj7.cueSheetName;
								(CriAtomExAcb, AcbMemoryContainer) tuple2 = default;
								splitAcbs[key] = (tuple.Item1, tuple.Item2);
								_003C_003Ec__DisplayClass29_0 obj8 = _003C_003E8__1;
								s_cueSheetNames.Add(obj8.cueSheetName);
								goto IL_125f;
								end_IL_0d35:;
							}
							catch (Exception ex5)
							{
								ex2 = ex5;
								num4 = 0;
								flag6 = false;
								goto IL_12b3;
							}
							flag3 = false;
							ex2 = null;
							num4 = 12;
							flag6 = false;
							goto IL_12b3;
							IL_122d:
							bool flag8 = _003CkeepReferenceCount_003E5__3;
							flag6 = flag8;
							num4 = 10;
							ex2 = null;
							goto IL_12b3;
							end_IL_02ff:;
						}
						catch (Exception ex6)
						{
							try
							{
								ex4 = null;
								bool flag9 = ex6 is OperationCanceledException;
								ex4 = null;
								if (!flag9)
								{
									ex4 = null;
									ex4 = null;
								}
								if (flag9)
								{
									ex4 = null;
									throw;
								}
								ex4 = ex6;
								string[] array2 = new string[5];
								ex4 = ex6;
								ex4 = ex6;
								ex4 = ex6;
								ex4 = ex6;
								array2[0] = "Failed to load split sound cue sheet: ";
								ex4 = ex6;
								_003C_003Ec__DisplayClass29_0 obj9 = _003C_003E8__1;
								ex4 = ex6;
								string text4 = obj9.cueSheetName;
								ex4 = ex6;
								array2[1] = text4;
								ex4 = ex6;
								ex4 = ex6;
								ex4 = ex6;
								array2[2] = " (address: ";
								ex4 = ex6;
								string text5 = address;
								ex4 = ex6;
								array2[3] = text5;
								ex4 = ex6;
								ex4 = ex6;
								ex4 = ex6;
								array2[4] = ")";
								ex4 = ex6;
								ex4 = ex6;
								string message = string.Concat(array2);
								ex4 = ex6;
								Debug.LogError(message);
								ex4 = ex6;
								Debug.LogException(ex6);
							}
							catch (Exception ex7)
							{
								ex3 = ex7;
								flag3 = flag4;
								num4 = 0;
								flag6 = flag5;
								goto IL_1812;
							}
							flag3 = flag4;
							flag6 = flag5;
							goto IL_17f9;
						}
						_003CkeepReferenceCount_003E5__3 = true;
						ex3 = null;
						num4 = 10;
						flag6 = true;
						ex4 = null;
						IL_1812:
						if (flag3 && !_003CkeepReferenceCount_003E5__3)
						{
							_003C_003Ec__DisplayClass29_0 obj10 = _003C_003E8__1;
							flag = flag3;
							flag2 = flag6;
							ex = ex4;
							flag = flag3;
							flag2 = flag6;
							ex = ex4;
							string text6 = obj10.cueSheetName;
							flag = flag3;
							flag2 = flag6;
							ex = ex4;
							int num5 = soundCueSheetLoader.DecrementReferenceCount(text6);
						}
						if (ex3 != null)
						{
							flag = flag3;
							flag2 = flag6;
							ex = ex4;
							throw ex3;
						}
						goto end_IL_0132;
						IL_17a1:
						flag3 = false;
						ex3 = null;
						num4 = 12;
						flag6 = false;
						ex4 = null;
						goto IL_1812;
						IL_17f9:
						ex3 = null;
						num4 = 29;
						ex4 = null;
						goto IL_1812;
						end_IL_0132:;
					}
					catch (Exception ex8)
					{
						ex9 = ex8;
						flag3 = flag;
						num4 = 0;
						flag6 = flag2;
						ex4 = ex;
						goto IL_19f0;
					}
					if (num4 != 29 && num4 != 0)
					{
						ex9 = null;
					}
					else
					{
						bool flag10 = _003CkeepReferenceCount_003E5__3;
						flag6 = flag10;
						num4 = 10;
						ex9 = null;
					}
					IL_19f0:
					if (flag3)
					{
						((IDisposable)_003ClinkedCts_003E5__2)?.Dispose();
					}
					if (ex9 != null)
					{
						throw ex9;
					}
				}
				catch (Exception ex10)
				{
					ex4 = ex10;
					goto IL_1b27;
				}
				switch (num4)
				{
				default:
					return;
				case 10:
					_003C_003E1__state = -2;
					_003C_003E8__1 = null;
					_003ClinkedCts_003E5__2 = null;
					_003C_003Et__builder.SetResult(flag6);
					return;
				case 0:
					break;
				}
				IL_1b27:
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003ClinkedCts_003E5__2 = null;
				_003C_003Et__builder.SetException(ex4);
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private static readonly List<string> s_cueSheetNames = new List<string>();

		private static readonly Dictionary<string, ResourceHandle<CriAtomAcbAsset>> _cueSheetHandles = new Dictionary<string, ResourceHandle<CriAtomAcbAsset>>();

		private readonly HashSet<string> _loadingCueSheetNames = new HashSet<string>();

		private readonly Dictionary<string, int> _referenceCount = new Dictionary<string, int>();

		private readonly Dictionary<string, (CriAtomExAcb acb, AcbMemoryContainer memory)> _splitAcbs = new Dictionary<string, (CriAtomExAcb, AcbMemoryContainer)>();

		private readonly Action<CriAtomExAcb> _onAcbUnloading;

		public static bool HasCueSheetHandles => _cueSheetHandles.Count > 0;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			UnloadCueSheetsAllInternal(reportDeadHandles: false);
		}

		public SoundCueSheetLoader(Action<CriAtomExAcb> onAcbUnloading = null)
		{
			_onAcbUnloading = onAcbUnloading;
		}

		private static CancellationTokenSource CreateResetLinkedTokenSource(CancellationToken token)
		{
			return CancellationTokenSource.CreateLinkedTokenSource(token, SoftwareReset.Token);
		}

		public void UnloadCueSheetsAll()
		{
			_referenceCount.Clear();
			UnloadSplitCueSheetsAll();
			UnloadCueSheetsAllInternal(reportDeadHandles: true);
		}

		public static void UnloadCueSheetHandlesAll()
		{
			UnloadCueSheetsAllInternal(reportDeadHandles: true);
		}

		private static void UnloadCueSheetsAllInternal(bool reportDeadHandles)
		{
			CriAtomAssetsLoader instance = CriAtomAssetsLoader.Instance;
			foreach (CriAtomAssetsLoader.CueSheet item in (IEnumerable<CriAtomAssetsLoader.CueSheet>)(List<CriAtomAssetsLoader.CueSheet>)instance.CueSheets)
			{
				while (item.ReferenceCount > 0)
				{
					instance.ReleaseCueSheet(item, unloadImmediate: false);
				}
			}
			CriAtomAssetsLoader.UnloadUnusedCueSheets();
			s_cueSheetNames.Clear();
			Dictionary<string, ResourceHandle<CriAtomAcbAsset>>.ValueCollection.Enumerator enumerator2 = _cueSheetHandles.Values.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator2.MoveNext())
				{
					ResourceHandle<CriAtomAcbAsset> current2 = enumerator2.Current;
					if (current2 != null)
					{
						if (!current2.IsDisposed)
						{
							num += ((!current2.IsAvailable) ? 1 : 0) & 1;
						}
						current2.Dispose();
					}
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
			if (reportDeadHandles)
			{
				if (num <= 0)
				{
					_cueSheetHandles.Clear();
					return;
				}
				if (GameMain.IsQuit)
				{
					_cueSheetHandles.Clear();
					return;
				}
				Debug.LogException(new InvalidOperationException($"[SoundCueSheetLoader] 実体が先に破棄された ACB ハンドルを解放しました: {num}件。" + "キューシート解放より前に ResourceManager の強制解放が走っています（破棄順の前提が崩れている）"));
			}
			_cueSheetHandles.Clear();
		}

		public void UnloadCueSheets(List<long> masterCueSheetIds)
		{
			foreach (long masterCueSheetId in masterCueSheetIds)
			{
				UnloadCueSheet(masterCueSheetId);
			}
		}

		public void UnloadCueSheet(long masterCueSheetID)
		{
			MasterSoundCueSheet soundCueSheet = SingletonBase<MasterLoader>.Instance.GetSoundCueSheet(masterCueSheetID);
			if (soundCueSheet != null)
			{
				UnloadCueSheet(soundCueSheet.CueSheetName);
			}
		}

		public void UnloadCueSheet(string cueSheetName)
		{
			if (DecrementReferenceCount(cueSheetName) > 0)
			{
				return;
			}
			if (_splitAcbs.Remove(cueSheetName, out (CriAtomExAcb, AcbMemoryContainer) value))
			{
				_onAcbUnloading?.Invoke(value.Item1);
				SplitAcbLoader.Unload(value.Item1, value.Item2);
				bool flag = s_cueSheetNames.Remove(cueSheetName);
			}
			else if (s_cueSheetNames.Contains(cueSheetName))
			{
				_onAcbUnloading?.Invoke(GetLoadedAcb(cueSheetName));
				CriAtomAssetsLoader.ReleaseCueSheet(cueSheetName);
				if (_cueSheetHandles.Remove(cueSheetName, out var value2))
				{
					value2?.Dispose();
				}
				bool flag = s_cueSheetNames.Remove(cueSheetName);
			}
		}

		public async UniTask LoadCueSheetsAsync(IEnumerable<long> cueSheetIds, CancellationToken token)
		{
			List<UniTask> list = new List<UniTask>();
			foreach (long cueSheetId in cueSheetIds)
			{
				list.Add(LoadCueSheetAsync(cueSheetId, token));
			}
			await UniTask.WhenAll(list);
		}

		public async UniTask LoadCueSheetAsync(long masterCueSheetId, CancellationToken token)
		{
			await LoadCueSheetAsync(SingletonBase<MasterLoader>.Instance.GetSoundCueSheet(masterCueSheetId).CueSheetName, token);
		}

		public async UniTask LoadCueSheetAsync(string cueSheetName, CancellationToken token)
		{
			await LoadCueSheetCoreAsync(cueSheetName, token);
		}

		public async UniTask<bool> TryLoadCueSheetAsync(long masterCueSheetId, CancellationToken token)
		{
			return await LoadCueSheetCoreAsync(SingletonBase<MasterLoader>.Instance.GetSoundCueSheet(masterCueSheetId).CueSheetName, token);
		}

		[AsyncStateMachine(typeof(_003CLoadCueSheetCoreAsync_003Ed__24))]
		private UniTask<bool> LoadCueSheetCoreAsync(string cueSheetName, CancellationToken token)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return LoadPageCueSheet(cueSheetName);
#else
			_003CLoadCueSheetCoreAsync_003Ed__24 obj = new _003CLoadCueSheetCoreAsync_003Ed__24
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				cueSheetName = cueSheetName,
				token = token
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
#endif
		}

#if UNITY_WEBGL && !UNITY_EDITOR
		/// <summary>NotesSL: the page plays its own copies of the sounds, found by the cue's name (NotesWebAudio.jslib). The sheet is only a name here, nothing is downloaded.</summary>
		private UniTask<bool> LoadPageCueSheet(string cueSheetName)
		{
			IncrementReferenceCount(cueSheetName);
			if (!_splitAcbs.ContainsKey(cueSheetName))
			{
				_splitAcbs[cueSheetName] = (CriAtomExAcb.LoadAcbData(new byte[1], null, null), null);
			}
			return UniTask.FromResult(true);
		}
#endif

		public async UniTask<bool> TryLoadSplitCueSheetAsync(long masterCueSheetId, CancellationToken token)
		{
			string cueSheetName = SingletonBase<MasterLoader>.Instance.GetSoundCueSheet(masterCueSheetId).CueSheetName;
			return await LoadSplitCueSheetCoreAsync(cueSheetName, SoundAssetHelper.GetAcbAddressablePath(cueSheetName), token);
		}

		[AsyncStateMachine(typeof(_003CLoadSplitCueSheetCoreAsync_003Ed__29))]
		private UniTask<bool> LoadSplitCueSheetCoreAsync(string cueSheetName, string address, CancellationToken token)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return LoadPageCueSheet(cueSheetName);
#else
			_003CLoadSplitCueSheetCoreAsync_003Ed__29 obj = new _003CLoadSplitCueSheetCoreAsync_003Ed__29
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				cueSheetName = cueSheetName,
				token = token,
				address = address
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder<bool>)obj._003C_003Et__builder).Task;
#endif
		}

		public CriAtomExAcb GetLoadedAcb(string cueSheetName)
		{
			if (_splitAcbs.TryGetValue(cueSheetName, out (CriAtomExAcb, AcbMemoryContainer) value))
			{
				return value.Item1;
			}
			return CriAtomAssetsLoader.Instance.GetCueSheet(cueSheetName)?.AcbAsset?.Handle;
		}

		private void UnloadSplitCueSheetsAll()
		{
			foreach (var value in _splitAcbs.Values)
			{
				SplitAcbLoader.Unload(value.acb, value.memory);
			}
			_splitAcbs.Clear();
		}

		private bool IsCueSheetLoaded(string cueSheetName)
		{
			return s_cueSheetNames.Contains(cueSheetName);
		}

		private int IncrementReferenceCount(string cueSheetName)
		{
			bool flag = _referenceCount.TryAdd(cueSheetName, 0);
			Dictionary<string, int> referenceCount = _referenceCount;
			int num = referenceCount[cueSheetName];
			referenceCount[cueSheetName] = num + 1;
			return num + 1;
		}

		private int DecrementReferenceCount(string cueSheetName)
		{
			if (_referenceCount.ContainsKey(cueSheetName))
			{
				if (_referenceCount[cueSheetName] == 0)
				{
					Debug.LogWarning("Failed to unload " + cueSheetName + ". No reference count");
					return 0;
				}
				Dictionary<string, int> referenceCount = _referenceCount;
				int num = referenceCount[cueSheetName];
				referenceCount[cueSheetName] = num + -1;
				return num + -1;
			}
			Debug.LogWarning("Failed to unload " + cueSheetName + ". No reference count");
			return 0;
		}
	}
}
