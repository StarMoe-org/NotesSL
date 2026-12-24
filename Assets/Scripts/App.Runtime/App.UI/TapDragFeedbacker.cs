using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Utilities;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace App.UI
{
	public class TapDragFeedbacker : MonoBehaviour
	{
		private class DisableDisposer : IDisposable
		{
			private Action? _onDisposed;

			public DisableDisposer(Action onDisposed)
			{
				_onDisposed = onDisposed;
			}

			public void Dispose()
			{
				_onDisposed?.Invoke();
				_onDisposed = null;
			}
		}

		private static bool _disabled;

		private static TapDragFeedbacker? _current;

		[SerializeField]
		private RectTransform[] _dragEffectRts;

		[Header("タップエフェクトの雛形プレハブ")]
		[SerializeField]
		private UserInteractionTapEffect _tapEffectPrefab;

		[SerializeField]
		[Header("事前に用意するタップエフェクトのインスタンス数")]
		private int _tapEffectPreparedInstanceCount = 10;

		[SerializeField]
		[Header("タップエフェクトのインスタンスの最大数")]
		private int _tapEffectInstanceMaxCount = 30;

		private int _tapEffectInstancedCount;

		private readonly Queue<UserInteractionTapEffect> _reusableTapEffects = new Queue<UserInteractionTapEffect>();

		private readonly CancellationTokenSource _cts = new CancellationTokenSource();

		private RectTransform? _currentDragEffect;

		private int _dragEffectSpawnCount;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void InitializeOnLoad()
		{
			_disabled = false;
			_current = null;
		}

		public static IDisposable Disable()
		{
			_disabled = true;
			return new DisableDisposer(() =>
			{
				_disabled = false;
			});
		}

		private void Awake()
		{
			_disabled = false;
			_current = this;
			if (_tapEffectPreparedInstanceCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				UserInteractionTapEffect userInteractionTapEffect = UnityEngine.Object.Instantiate(_tapEffectPrefab, transform);
				userInteractionTapEffect.Display = false;
				_reusableTapEffects.Enqueue(userInteractionTapEffect);
				int tapEffectInstancedCount = _tapEffectInstancedCount;
				int tapEffectPreparedInstanceCount = _tapEffectPreparedInstanceCount;
				_tapEffectInstancedCount = tapEffectInstancedCount + 1;
				if (num + 1 >= tapEffectPreparedInstanceCount)
				{
					break;
				}
				num++;
			}
		}

		private void OnDestroy()
		{
			if (_current == this)
			{
				_current = null;
			}
			_cts.Cancel();
			_cts.Dispose();
		}

		private void OnTap(Vector2 screenPosition)
		{
			SpawnTapEffectAsync(screenPosition).Forget();
			int dragEffectSpawnCount = _dragEffectSpawnCount;
			RectTransform[] dragEffectRts = _dragEffectRts;
			_dragEffectSpawnCount = dragEffectSpawnCount + 1;
			_currentDragEffect = dragEffectRts[(dragEffectSpawnCount < 0) ? (-(dragEffectSpawnCount & 1)) : (dragEffectSpawnCount & 1)];
			_currentDragEffect?.gameObject.SetActive(value: false);
		}

		private void OnMove(Vector2 screenPosition)
		{
			_currentDragEffect?.gameObject.SetActiveFast(active: true);
			MoveDragEffect(screenPosition);
		}

		private async UniTask SpawnTapEffectAsync(Vector2 screenPosition)
		{
			if (!_reusableTapEffects.TryDequeue(out UserInteractionTapEffect eff))
			{
				int tapEffectInstanceMaxCount = _tapEffectInstanceMaxCount;
				if (_tapEffectInstancedCount >= tapEffectInstanceMaxCount)
				{
					return;
				}
				eff = UnityEngine.Object.Instantiate(_tapEffectPrefab, this.transform);
				_tapEffectInstancedCount++;
			}
			try
			{
				Transform transform = this.transform;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: screenPosition, rect: (transform is null) ? null : (transform as RectTransform), cam: null, localPoint: out var localPoint);
				eff.Position = localPoint;
				eff.Display = true;
				CancellationTokenSource cts = _cts;
				await eff.SpawnAsync(cts.Token);
			}
			finally
			{
				if (eff != null)
				{
					eff.Display = false;
					_reusableTapEffects.Enqueue(eff);
				}
			}
		}

		private void MoveDragEffect(Vector2 screenPosition)
		{
			Transform transform = base.transform;
			bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle((transform is null) ? null : (transform as RectTransform), screenPosition, null, out var localPoint);
			if ((bool)_currentDragEffect)
			{
				_currentDragEffect.anchoredPosition = localPoint;
			}
		}

		private void Update()
		{
			ReadOnlyArray<Touch>.Enumerator enumerator = default;
			Touch? touch = null;
			if (_disabled || InputFieldHelper.IsInputFieldSelected())
			{
				return;
			}
			touch = null;
			foreach (Touch activeTouch in Touch.activeTouches)
			{
				if (activeTouch.phase == TouchPhase.Began)
				{
					OnTap(activeTouch.screenPosition);
				}
				if (activeTouch.finger.index == 0 && activeTouch.phase == TouchPhase.Moved && (!touch.HasValue || touch.Value.time < activeTouch.time))
				{
					touch = null;
					touch = activeTouch;
				}
			}
			if (touch.HasValue)
			{
				OnMove(touch.Value.screenPosition);
			}
		}
	}
}
