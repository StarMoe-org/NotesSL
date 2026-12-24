using System.Threading;
using Common.Master;
using CriWare;
using CriWare.Assets;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Fwk.Resource;
using Fwk.Sound;

namespace App.Video
{
	internal sealed class MemberCardVideoSound
	{
		private ResourceHandle<CriAtomAcbAsset> _acbHandle;

		private CriAtomAcbAsset _acbAsset;

		private SoundInfo _soundInfo;

		private string _cueName;

		private bool _disposed;

		public bool IsActive { get; private set; }

		public async UniTask LoadAsync(long memberCardId, CancellationToken cancellationToken)
		{
			string address = SoundAssetHelper.GetAcbAddressablePath("SSRSe");
			bool flag = SingletonBehaviour<ResourceManager>.Instance.ExistsAsset(address);
			string text = address;
			if (!flag)
			{
				Debug.LogWarning("[MemberCardVideoSound] 共通サウンドキューシートが見つからないためサウンド無しで続行します (address=" + text + ")");
				return;
			}
			ResourceHandle<CriAtomAcbAsset> resourceHandle = await ResourceManager.LoadAsync<CriAtomAcbAsset>(text, cancellationToken);
			if (_disposed)
			{
				resourceHandle.Dispose();
				return;
			}
			_acbHandle = resourceHandle;
			cancellationToken.ThrowIfCancellationRequested();
			CriAtomAcbAsset acbAsset = _acbHandle.GetAsset();
			if (acbAsset == null)
			{
				Debug.LogWarning("[MemberCardVideoSound] 共通サウンドキューシートが取得できないためサウンド無しで続行します (address=" + address + ")");
				ReleaseAcb();
				return;
			}
			CriAtomAssetsLoader.AddCueSheet(acbAsset);
			_acbAsset = acbAsset;
			await UniTask.WaitUntil(() => acbAsset.Loaded || acbAsset.Status == CriAtomExAcbLoader.Status.Error, PlayerLoopTiming.Update, cancellationToken);
			if (_disposed)
			{
				return;
			}
			if (acbAsset.Loaded)
			{
				string text2 = BuildCueName(memberCardId);
				if (acbAsset.Handle.GetCueInfo(text2, out var _))
				{
					_cueName = text2;
					IsActive = true;
				}
				else
				{
					Debug.LogWarning($"[MemberCardVideoSound] キューが収録されていないためサウンド無しで続行します (assetId={memberCardId}, cueName={text2})");
					ReleaseAcb();
				}
			}
			else
			{
				Debug.LogWarning($"[MemberCardVideoSound] サウンドACBのロードに失敗しました。サウンド無しで続行します (assetId={memberCardId})");
				ReleaseAcb();
			}
		}

		public ISoundInfo Play()
		{
			if (IsActive)
			{
				if (_acbAsset == null)
				{
					return null;
				}
				SoundSource soundSource = new SoundSource();
				soundSource.Init(_acbAsset.Handle, _cueName, SoundCacheType.NoCache, loop: false, audioSyncedTimerEnabled: true, SoundCategory.Bgm.GetVoicePriority());
				_soundInfo = new SoundInfo();
				_soundInfo.Setup(-1, 0L, SoundCategory.Bgm, soundSource);
				_soundInfo.Play(0f);
				return _soundInfo;
			}
			return null;
		}

		public void Dispose()
		{
			_disposed = true;
			DisposePlayback();
			ReleaseAcb();
		}

		private static string BuildCueName(long memberCardId)
		{
			return $"SSRSe_{memberCardId:D5}";
		}

		private void DisposePlayback()
		{
			SoundInfo soundInfo = _soundInfo;
			if (soundInfo != null)
			{
				SoundSource soundSource = (SoundSource)soundInfo.Source;
				if (soundSource == null)
				{
					_soundInfo = null;
					return;
				}
				((ISoundSource)soundSource).Stop();
				((ISoundSource)(SoundSource)_soundInfo.Source).Kill();
			}
			_soundInfo = null;
		}

		private void ReleaseAcb()
		{
			if (_acbAsset != null)
			{
				CriAtomAssetsLoader.ReleaseCueSheet(_acbAsset);
				_acbAsset = null;
			}
			ResourceHandle<CriAtomAcbAsset> acbHandle = _acbHandle;
			if (acbHandle != null)
			{
				acbHandle.Dispose();
				_acbHandle = null;
			}
			IsActive = false;
		}
	}
}
