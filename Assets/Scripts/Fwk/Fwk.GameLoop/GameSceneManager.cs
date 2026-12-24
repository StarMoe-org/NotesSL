using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2CS;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Generic;
using Fwk.Input;
using Fwk.UI;

namespace Fwk.GameLoop
{
	public sealed class GameSceneManager : SingletonBehaviour<GameSceneManager>
	{
		private GameScene _currentGameScene;

		private Action _onChanged;

		private CancellationToken _cancellationToken;

		private bool _sceneEntered;

		private IGameSceneFactory _gameSceneFactory;

		public string NextSceneName { get; private set; } = string.Empty;

		public bool IsChangingScene { get; private set; }

		public void Boot(IGameSceneFactory gameSceneFactory)
		{
			_gameSceneFactory = gameSceneFactory;
		}

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			_currentGameScene = null;
			_onChanged = null;
			NextSceneName = string.Empty;
			IsChangingScene = false;
			_sceneEntered = false;
			return UniTask.CompletedTask;
		}

		public void ChangeScene(string nextSceneName)
		{
			ChangeSceneInternal(nextSceneName, _cancellationToken).Forget();
		}

		public void ChangeSceneWithToken(string nextSceneName, CancellationToken cancellationToken)
		{
			_cancellationToken = cancellationToken;
			ChangeSceneInternal(nextSceneName, cancellationToken).Forget();
		}

		private async UniTask ChangeSceneInternal(string nextSceneName, CancellationToken token)
		{
			if (IsChangingScene)
			{
				Debug.LogWarning("cannot change scene. changing scene just now.");
				return;
			}
			IsChangingScene = true;
			try
			{
				if (SingletonBehaviour<UIManager>.ExistsInstance())
				{
					SingletonBehaviour<UIManager>.Instance.StopBlur();
					SingletonBehaviour<UIManager>.Instance.StopGlassMorphism();
				}
				await DoChangeScene(_gameSceneFactory.CreateGameScene(nextSceneName), token);
				if (SingletonBehaviour<UIManager>.ExistsInstance())
				{
					SingletonBehaviour<UIManager>.Instance.RefreshMainWidget();
				}
				await UniTask.Yield(token);
			}
			finally
			{
				IsChangingScene = false;
			}
		}

		private async UniTask DoChangeScene(GameScene nextGameScene, CancellationToken token)
		{
			using IDisposable inputLock = SingletonBase<InputManager>.Instance?.UseLock();
			NextSceneName = ((nextGameScene != null) ? nextGameScene.SceneName : string.Empty);
			try
			{
				if (_currentGameScene != null)
				{
					await _currentGameScene.OnExit(token);
				}
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				UnityEngine.Debug.LogError("[Scene] " + _currentGameScene?.SceneName + " → " + NextSceneName + " の終了処理が失敗しました");
				UnityEngine.Debug.LogException(ex);
			}
			catch (OperationCanceledException)
			{
			}
			try
			{
				if (_currentGameScene != null)
				{
					await _currentGameScene.OnAfterExit(token);
				}
			}
			catch (Exception ex) when (!(ex is OperationCanceledException))
			{
				UnityEngine.Debug.LogError("[Scene] " + _currentGameScene?.SceneName + " の終了後処理が失敗しました");
				UnityEngine.Debug.LogException(ex);
			}
			catch (OperationCanceledException)
			{
			}
			finally
			{
				GameScene exitedGameScene = _currentGameScene;
				_currentGameScene = null;
				try
				{
					exitedGameScene?.Kill();
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("[Scene] " + exitedGameScene?.SceneName + " の破棄が失敗しました");
					UnityEngine.Debug.LogException(ex);
				}
			}
			_currentGameScene = nextGameScene;
			_sceneEntered = false;
			try
			{
				if (_currentGameScene != null)
				{
					await _currentGameScene.OnBeforeEnter(token);
					_onChanged?.Invoke();
					await _currentGameScene.OnEnter(token);
				}
				_sceneEntered = true;
			}
			catch (OperationCanceledException)
			{
			}
		}

		public void OnUpdate()
		{
			if (!IsChangingScene && _sceneEntered)
			{
				GameScene currentGameScene = _currentGameScene;
				if (currentGameScene != null && !GameMain.IsQuit)
				{
					currentGameScene.OnUpdate();
				}
			}
		}

		public void OnLateUpdate()
		{
			if (!IsChangingScene && _sceneEntered)
			{
				GameScene currentGameScene = _currentGameScene;
				if (currentGameScene != null && !GameMain.IsQuit)
				{
					currentGameScene.OnLateUpdate();
				}
			}
		}
	}
}
