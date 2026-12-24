using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using Live2D.Cubism.Framework.Tasking;
using UnityEngine;

namespace Live2DAnimation
{
	public sealed class Live2DCharacterPool : SingletonBehaviour<Live2DCharacterPool>
	{
		private struct ManagedCharacter
		{
			public ResourceHandle Handle;

			public Live2DCharacter Character;
		}

		private readonly Dictionary<Live2DCharacterLoadRequest, Queue<Live2DCharacter>> _characterPool = new Dictionary<Live2DCharacterLoadRequest, Queue<Live2DCharacter>>();

		private readonly HashSet<Live2DCharacterLoadRequest> _preloadingRequests = new HashSet<Live2DCharacterLoadRequest>();

		private readonly HashSet<int> _preloadedInstanceIds = new HashSet<int>();

		private readonly List<Live2DCharacter> _waitingCharacters = new List<Live2DCharacter>();

		private readonly Dictionary<int, ManagedCharacter> _managedCharacterMap = new Dictionary<int, ManagedCharacter>();

		private readonly Dictionary<int, Live2DCharacterLoadRequest> _instanceIdRequestMap = new Dictionary<int, Live2DCharacterLoadRequest>();

		protected override UniTask OnKillAsync(CancellationToken cancellationToken)
		{
			CubismBuiltinAsyncTaskHandler.Deactivate();
			UnloadAll();
			return UniTask.CompletedTask;
		}

		public void UnloadAll()
		{
			foreach (ManagedCharacter value in _managedCharacterMap.Values)
			{
				TryKill(value.Character);
				TryDispose(value.Handle);
			}
			_managedCharacterMap.Clear();
			_instanceIdRequestMap.Clear();
			_characterPool.Clear();
			_preloadingRequests.Clear();
			_preloadedInstanceIds.Clear();
			_waitingCharacters.Clear();
		}

		private void ReleaseManagedCharacter(int instanceId, Live2DCharacter character)
		{
			bool flag = _instanceIdRequestMap.Remove(instanceId);
			bool flag2 = _preloadedInstanceIds.Remove(instanceId);
			bool flag3 = _waitingCharacters.Remove(character);
			if (_managedCharacterMap.Remove(instanceId, out var value))
			{
				TryKill(value.Character);
				TryDispose(value.Handle);
			}
			else
			{
				TryKill(character);
			}
		}

		private static void TryKill(Live2DCharacter character)
		{
			try
			{
				character.Kill();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		private static void TryDispose(ResourceHandle handle)
		{
			try
			{
				handle.Dispose();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		private async UniTask<Live2DCharacter> LoadLive2DCharacter(Live2DCharacterLoadRequest request, CancellationToken token)
		{
			string assetName = request.AssetName;
			string assetAddress = ((!string.IsNullOrWhiteSpace(assetName)) ? Live2DCharacterHelper.Live2DCharacterAssetNameToAssetAddress(assetName) : null);
			ResourceHandle<GameObject> resourceHandle = await ResourceManager.LoadGameObjectAsync(assetAddress, token, autoUnload: false);
			if (resourceHandle.IsAvailable)
			{
				Live2DCharacter character;
				try
				{
					character = resourceHandle.GetLoadedGameObject().GetComponent<Live2DCharacter>();
					character.Init(request.MaterialType);
					character.SetParent(transform);
				}
				catch (Exception ex)
				{
					if (ex is object)
					{
						resourceHandle.Dispose();
						throw;
					}
					throw ex;
				}
				int instanceId = character.InstanceId;
				int instanceId2 = instanceId;
				Live2DCharacter character2 = character;
				_managedCharacterMap.Add(instanceId, new ManagedCharacter
				{
					Handle = resourceHandle,
					Character = character2
				});
				_instanceIdRequestMap.Add(instanceId2, request);
				_waitingCharacters.Add(character);
				try
				{
					await character.Warmup(standby: false, token);
					if (!_managedCharacterMap.ContainsKey(instanceId2))
					{
						throw new InvalidOperationException("UnloadAll によりロード中のキャラクターが破棄されました assetName=" + request.AssetName);
					}
				}
				catch (Exception ex2)
				{
					if (ex2 is object)
					{
						ReleaseManagedCharacter(instanceId2, character);
						throw;
					}
					throw ex2;
				}
				if (!_characterPool.ContainsKey(request))
				{
					_characterPool.Add(request, new Queue<Live2DCharacter>());
				}
				_characterPool[request].Enqueue(character);
				return character;
			}
			resourceHandle.Dispose();
			throw new InvalidOperationException("Live2D モデルのロードに失敗しました assetAddress=" + assetAddress);
		}

		public async UniTask<Live2DCharacter> ReleaseLive2DCharacter(Live2DCharacterLoadRequest request, CancellationToken token)
		{
			Live2DCharacter character;
			if (_characterPool.TryGetValue(request, out var value))
			{
				character = value.Dequeue();
				await character.WaitWarmup(token);
			}
			else
			{
				character = await LoadLive2DCharacter(request, token);
			}
			_preloadedInstanceIds.Remove(character.InstanceId);
			_characterPool.Remove(request);
			_waitingCharacters.Remove(character);
			return character;
		}

		public void OnUpdate()
		{
			foreach (Live2DCharacter waitingCharacter in _waitingCharacters)
			{
				bool flag = waitingCharacter.OnUpdate();
			}
		}

		public void OnLateUpdate()
		{
			foreach (Live2DCharacter waitingCharacter in _waitingCharacters)
			{
				waitingCharacter.OnLateUpdate();
			}
		}
	}
}
