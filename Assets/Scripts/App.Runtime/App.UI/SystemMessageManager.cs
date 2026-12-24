using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.UI;
using Fwk.Utility;
using UnityEngine;
using ZLinq;

namespace App.UI
{
	public class SystemMessageManager : SingletonBase<SystemMessageManager>
	{
		public enum DuplicateMessagePolicy
		{
			DropCurrent,
			KeepCurrent
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProcessQueue_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public SystemMessageManager _003C_003E4__this;

			public float timeScale;

			internal string _003CpreviousMessage_003E5__2;

			internal IDisposable _003C__003E5__3;

			internal CancellationTokenSource _003CskipLinked_003E5__4;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num3;
				try
				{
					int num = _003C_003E1__state;
					SystemMessageManager systemMessageManager = _003C_003E4__this;
					if (num != 0)
					{
						_003CpreviousMessage_003E5__2 = null;
					}
					bool flag = default;
					bool flag2;
					Exception ex8;
					try
					{
						if (num != 0)
						{
							flag = (uint)num >> 31 != 0;
							UsingFlag processing = systemMessageManager._processing;
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							_003C__003E5__3 = processing.Use();
							flag = (uint)num >> 31 != 0;
						}
						bool flag4 = default;
						Exception ex6;
						try
						{
							int num2;
							string text;
							if (num != 0)
							{
								flag2 = (uint)num >> 31 != 0;
							}
							else
							{
								bool flag3 = (uint)num >> 31 != 0;
								num2 = num;
								flag2 = flag3;
								text = null;
								goto IL_03f2;
							}
							IL_01ab:
							while (true)
							{
								flag4 = flag2;
								Queue<string> messageQueue = systemMessageManager._messageQueue;
								flag4 = flag2;
								if (messageQueue.Count <= 0)
								{
									break;
								}
								flag4 = flag2;
								text = messageQueue.Dequeue();
								string text2 = _003CpreviousMessage_003E5__2;
								flag4 = flag2;
								if (text == text2)
								{
									continue;
								}
								_003CpreviousMessage_003E5__2 = text;
								flag4 = flag2;
								flag4 = flag2;
								systemMessageManager._displayingMessage = text;
								flag4 = flag2;
								flag4 = flag2;
								CancellationTokenSource skipCts = systemMessageManager._skipCts;
								if (skipCts != null)
								{
									flag4 = flag2;
									skipCts.Dispose();
								}
								flag4 = flag2;
								CancellationTokenSource skipCts2 = new CancellationTokenSource();
								flag4 = flag2;
								flag4 = flag2;
								systemMessageManager._skipCts = skipCts2;
								flag4 = flag2;
								flag4 = flag2;
								CancellationTokenSource skipCts3 = systemMessageManager._skipCts;
								flag4 = flag2;
								CancellationToken linkedToken = systemMessageManager._linkedToken;
								flag4 = flag2;
								CancellationToken token = skipCts3.Token;
								flag4 = flag2;
								_003CskipLinked_003E5__4 = CancellationTokenSource.CreateLinkedTokenSource(linkedToken, token);
								flag4 = flag2;
								num2 = num;
								goto IL_03f2;
							}
							goto IL_0841;
							IL_03f2:
							Exception ex;
							try
							{
								UniTask.Awaiter awaiter;
								if (num == 0)
								{
									awaiter = _003C_003Eu__1;
									_003C_003Eu__1 = default;
									_003C_003E1__state = -1;
									flag2 = true;
									num2 = -1;
								}
								else
								{
									CancellationTokenSource cancellationTokenSource = _003CskipLinked_003E5__4;
									UniTask task = systemMessageManager._view.ShowMessage(text, cancellationTokenSource.Token, timeScale);
									if (task.Status != UniTaskStatus.Pending)
									{
										awaiter = new UniTask.Awaiter(in task);
										goto IL_05a5;
									}
									_003C_003E1__state = 0;
									_003C_003Eu__1 = new UniTask.Awaiter(in task);
									flag2 = false;
									num2 = 0;
									UniTask.Awaiter awaiter2 = new UniTask.Awaiter(in task);
									flag2 = false;
									num2 = 0;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
									flag2 = false;
									ex = null;
									num3 = 11;
									num2 = 0;
									goto end_IL_03f2;
								}
								IL_05a5:
								awaiter.GetResult();
								ex = null;
								num3 = 18;
								end_IL_03f2:;
							}
							catch (Exception ex2)
							{
								bool isCancellationRequested;
								try
								{
									if (ex2 != null && ex2 is OperationCanceledException)
									{
										OperationCanceledException ex3 = ex2 as OperationCanceledException;
										CancellationTokenSource skipCts4 = systemMessageManager._skipCts;
										if (skipCts4 == null)
										{
											goto IL_06ac;
										}
										isCancellationRequested = skipCts4.IsCancellationRequested;
										goto IL_0688;
									}
								}
								catch (Exception)
								{
								}
								goto IL_06cc;
								IL_0688:
								if (!isCancellationRequested)
								{
									goto IL_06cc;
								}
								IL_06ac:
								ex = null;
								num3 = 18;
								goto end_IL_05c2;
								IL_06cc:
								try
								{
									throw ex2;
								}
								catch (Exception ex5)
								{
									ex = ex5;
									num3 = 0;
								}
								end_IL_05c2:;
							}
							if (flag2)
							{
								CancellationTokenSource cancellationTokenSource2 = _003CskipLinked_003E5__4;
								if (cancellationTokenSource2 != null)
								{
									flag4 = flag2;
									((IDisposable)cancellationTokenSource2).Dispose();
								}
							}
							if (ex != null)
							{
								flag4 = flag2;
								throw ex;
							}
							if (num3 == 18 || num3 == 0)
							{
								_003CskipLinked_003E5__4 = null;
								flag4 = flag2;
								num = num2;
								goto IL_01ab;
							}
							ex6 = null;
						}
						catch (Exception ex7)
						{
							ex6 = ex7;
							flag2 = flag4;
							num3 = 0;
						}
						IL_0855:
						if (flag2)
						{
							IDisposable disposable = _003C__003E5__3;
							if (disposable != null)
							{
								flag = flag2;
								disposable.Dispose();
							}
						}
						if (ex6 != null)
						{
							flag = flag2;
							throw ex6;
						}
						if (num3 == 19 || num3 == 0)
						{
							_003C__003E5__3 = null;
							flag = flag2;
							goto IL_0a47;
						}
						ex8 = null;
						goto end_IL_004f;
						IL_0841:
						ex6 = null;
						num3 = 19;
						goto IL_0855;
						end_IL_004f:;
					}
					catch (Exception ex9)
					{
						try
						{
							if (!(ex9 is OperationCanceledException))
							{
								throw ex9;
							}
							if (!systemMessageManager._linkedToken.IsCancellationRequested)
							{
								throw;
							}
							flag2 = flag;
						}
						catch (Exception ex10)
						{
							ex8 = ex10;
							flag2 = flag;
							num3 = 0;
							goto end_IL_094c;
						}
						goto IL_0a47;
						end_IL_094c:;
					}
					IL_0a61:
					if (flag2)
					{
						systemMessageManager._skipCts?.Dispose();
						systemMessageManager._skipCts = null;
						if (systemMessageManager._displayingMessage == _003CpreviousMessage_003E5__2)
						{
							systemMessageManager._displayingMessage = null;
						}
					}
					if (ex8 != null)
					{
						throw ex8;
					}
					goto end_IL_0006;
					IL_0a47:
					ex8 = null;
					num3 = 25;
					goto IL_0a61;
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003CpreviousMessage_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if (num3 == 0 || num3 == 25)
				{
					_003C_003E1__state = -2;
					_003CpreviousMessage_003E5__2 = null;
					_003C_003Et__builder.SetResult();
				}
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private UISystemMessageWidget _view;

		private readonly Queue<string> _messageQueue = new Queue<string>();

		private string _displayingMessage;

		private readonly UsingFlag _processing = new UsingFlag();

		private CancellationTokenSource _cts;

		private CancellationTokenSource _linkedTokenSource;

		private CancellationTokenSource _skipCts;

		private CancellationToken _setupToken;

		private CancellationToken _linkedToken;

		private RenderMode _originalRenderMode;

		public async UniTask SetupAsync(CancellationToken token)
		{
			_setupToken = token;
			_cts = new CancellationTokenSource();
			_linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(_setupToken, _cts.Token);
			_linkedToken = _linkedTokenSource.Token;
			try
			{
				_view = await SingletonBehaviour<UIManager>.Instance.CreateRequiredUIWidgetAsync<UISystemMessageWidget>(_linkedToken);
				_view.Init();
				await _view.Open(_linkedToken);
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException)
				{
					if (_cts.IsCancellationRequested)
					{
						return;
					}
					throw;
				}
				throw ex;
			}
		}

		public void ShowMessage(string message, DuplicateMessagePolicy policy = DuplicateMessagePolicy.DropCurrent)
		{
			if (!_messageQueue.AsValueEnumerable().Any((string x) => x == message) && (policy != DuplicateMessagePolicy.KeepCurrent || !(message == _displayingMessage)))
			{
				_messageQueue.Enqueue(message);
				if ((bool)_processing)
				{
					SkipCurrentMessage();
				}
				else
				{
					ProcessQueue(1f).Forget();
				}
			}
		}

		public async UniTask ShowMessageByTextIdAsync(string textId, float timeScale = 1f)
		{
			ResetQueue();
			string localizedText = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(textId);
			_messageQueue.Enqueue(localizedText);
			await ProcessQueue(timeScale);
		}

		public void ShowMessageByTextId(string textId, DuplicateMessagePolicy policy = DuplicateMessagePolicy.DropCurrent)
		{
			ShowMessage(SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(textId), policy);
		}

		public void SetOverlay()
		{
			if (!(_view == null))
			{
				RenderMode renderMode = _view.GetRenderMode();
				UISystemMessageWidget view = _view;
				_originalRenderMode = renderMode;
				view.SetRenderMode(RenderMode.ScreenSpaceOverlay);
			}
		}

		public void RestoreOverlay()
		{
			_view?.SetRenderMode(_originalRenderMode);
		}

		public void ResetQueue()
		{
			_messageQueue.Clear();
		}

		private void SkipCurrentMessage()
		{
			CancellationTokenSource skipCts = _skipCts;
			if (skipCts != null)
			{
				skipCts.Cancel();
				CancellationTokenSource skipCts2 = _skipCts;
				if (skipCts2 == null)
				{
					_skipCts = null;
					return;
				}
				skipCts2.Dispose();
			}
			_skipCts = null;
		}

		[AsyncStateMachine(typeof(_003CProcessQueue_003Ed__23))]
		private UniTask ProcessQueue(float timeScale)
		{
			_003CProcessQueue_003Ed__23 obj = new _003CProcessQueue_003Ed__23
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				timeScale = timeScale
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}
	}
}
