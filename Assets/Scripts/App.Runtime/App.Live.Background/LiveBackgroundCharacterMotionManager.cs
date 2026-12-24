using System;
using System.Collections.Generic;
using System.Threading;
using App.Master;
using Cysharp.Threading.Tasks;
using Live2DAnimation;
using UnityEngine;

namespace App.Live.Background
{
	public sealed class LiveBackgroundCharacterMotionManager : IDisposable
	{
		private struct MotionPlaybackRecord
		{
			public string MotionName;

			public bool Loop;

			public bool IsDefault;

			public string BaseLoopMotionName;

			public bool BaseLoopIsDefault;

			internal float _posBase;

			internal float _lastEventWallTime;

			internal float _speed;

			public static MotionPlaybackRecord CreateDefault()
			{
				float time = Time.time;
				return new MotionPlaybackRecord
				{
					MotionName = "mtn_idle01",
					Loop = true,
					IsDefault = true,
					BaseLoopMotionName = "mtn_idle01",
					BaseLoopIsDefault = true,
					_lastEventWallTime = time,
					_speed = 1f
				};
			}

			public readonly float GetVirtualPosition(float now, bool isPausing)
			{
				float num = _posBase;
				if (!isPausing)
				{
					num += (now - _lastEventWallTime) * _speed;
				}
				return num;
			}

			public void OnPlayMotion(string motionName, bool loop, bool isDefault, float now)
			{
				MotionName = motionName;
				Loop = loop;
				IsDefault = isDefault;
				_posBase = 0f;
				_lastEventWallTime = now;
				if (loop)
				{
					BaseLoopMotionName = motionName;
					BaseLoopIsDefault = isDefault;
				}
			}

			public void AccumulateAndFreeze(float now)
			{
				float lastEventWallTime = _lastEventWallTime;
				float speed = _speed;
				_posBase += (now - lastEventWallTime) * speed;
				_lastEventWallTime = now;
			}

			public void RebaseWallTime(float now)
			{
				_lastEventWallTime = now;
			}

			public void ApplySnapResult(string motionName, bool loop, bool isDefault, float phase, float now)
			{
				MotionName = motionName;
				Loop = loop;
				IsDefault = isDefault;
				_posBase = phase;
				_lastEventWallTime = now;
			}
		}

		private readonly List<Live2DCharacterController> _controllers = new List<Live2DCharacterController>();

		private readonly List<LiveBackgroundCharacterResourceInfo> _characterInfos = new List<LiveBackgroundCharacterResourceInfo>();

		private readonly List<MotionPlaybackRecord> _motionRecords = new List<MotionPlaybackRecord>();

		private bool _isPausing;

		private CancellationTokenSource _defaultMotionCts;

		private bool _isDisposed;

		private float _motionSpeedBaseBpm;

		private float _motionSpeedDeltaPerBpm;

		public void Initialize()
		{
			ClearDefaultMotionCts();
			_controllers.Clear();
			_characterInfos.Clear();
			_motionRecords.Clear();
			_isPausing = false;
			_isDisposed = false;
			_defaultMotionCts = new CancellationTokenSource();
		}

		public void Setup(float motionSpeedBaseBpm, float motionSpeedDeltaPerBpm)
		{
			_motionSpeedBaseBpm = motionSpeedBaseBpm;
			_motionSpeedDeltaPerBpm = motionSpeedDeltaPerBpm;
		}

		public void RegisterCharacterInfo(LiveBackgroundCharacterResourceInfo info)
		{
			if (info != null && !_controllers.Contains(info.Controller))
			{
				_characterInfos.Add(info);
				_controllers.Add(info.Controller);
				_motionRecords.Add(MotionPlaybackRecord.CreateDefault());
				PlayDefaultMotion(_controllers.Count + -1, info.Controller).Forget();
				bool flag = info.InstrumentTypes.Contains(LiveCharacterInstrumentType.Vocal);
				Live2DCharacterController controller = info.Controller;
				bool enable;
				if (flag)
				{
					controller.EnsureMouthParameter();
					controller = info.Controller;
					enable = false;
				}
				else
				{
					enable = true;
				}
				controller.EnableMouthOpening(enable);
			}
		}

		private async UniTaskVoid PlayDefaultMotion(int index, Live2DCharacterController controller)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(UnityEngine.Random.Range(0f, 3f)), ignoreTimeScale: false, PlayerLoopTiming.Update, _defaultMotionCts.Token);
			controller.ClearNextMotion();
			controller.PlayDefaultMotion();
			RecordPlayMotion(index, "mtn_idle01", loop: true, isDefault: true);
		}

		public void PlayOneShotMotion(int index)
		{
			if ((uint)index >> 31 << 31 != 0)
			{
				return;
			}
			List<Live2DCharacterController> controllers = _controllers;
			if (controllers.Count > index)
			{
				Live2DCharacterController live2DCharacterController = controllers[index];
				if (live2DCharacterController != null)
				{
					(string, bool) tuple = MotionLabelToMotionData(LiveBackgroundMotionCommand.MotionLabel.OneShot);
					string motionName = ResolveBaseLoopMotionName(index, live2DCharacterController);
					bool? flag = null;
					live2DCharacterController.SetNextMotion(motionName, -1f, true);
					live2DCharacterController.PlayMotion(tuple.Item1);
					live2DCharacterController.SetLoopMotion(tuple.Item2);
				}
			}
		}

		public bool IsPlayingOneShotMotion(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				List<Live2DCharacterController> controllers = _controllers;
				if (controllers.Count <= index)
				{
					return false;
				}
				Live2DCharacterController live2DCharacterController = controllers[index];
				if (live2DCharacterController == null)
				{
					return false;
				}
				if (!(live2DCharacterController.CurrentMotionName == "mtn_action_01"))
				{
					return false;
				}
				return live2DCharacterController.IsPlayingMotion();
			}
			return false;
		}

		public void ManualUpdate()
		{
			List<Live2DCharacterController> controllers = _controllers;
			for (int num = 0; num < controllers.Count; num++)
			{
				Live2DCharacterController live2DCharacterController = controllers[num];
				if (live2DCharacterController != null)
				{
					live2DCharacterController.OnUpdate();
					SyncRecordWithPlayingMotion(num, live2DCharacterController);
				}
				controllers = _controllers;
			}
		}

		private void SyncRecordWithPlayingMotion(int index, Live2DCharacterController controller)
		{
			if ((uint)index >> 31 << 31 != 0 || _isPausing || _motionRecords.Count <= index)
			{
				return;
			}
			string currentMotionName = controller.CurrentMotionName;
			if (!string.IsNullOrEmpty(currentMotionName))
			{
				MotionPlaybackRecord motionPlaybackRecord = _motionRecords[index];
				if ((!motionPlaybackRecord.IsDefault || !controller.IsDefaultMotion(currentMotionName)) && !(currentMotionName == motionPlaybackRecord.MotionName))
				{
					RecordPlayMotion(index, currentMotionName, controller.LoopMotion, controller.IsDefaultMotion(currentMotionName));
				}
			}
		}

		public void ManualLateUpdate()
		{
			foreach (Live2DCharacterController controller in _controllers)
			{
				controller?.OnLateUpdate();
			}
		}

		private (string, bool) MotionLabelToMotionData(LiveBackgroundMotionCommand.MotionLabel motionLabel, bool isHighRarity = false)
		{
			string item;
			bool item2;
			if (motionLabel > LiveBackgroundMotionCommand.MotionLabel.Mid)
			{
				if (motionLabel <= LiveBackgroundMotionCommand.MotionLabel.OneShot)
				{
					if (motionLabel != LiveBackgroundMotionCommand.MotionLabel.High)
					{
						if (motionLabel != LiveBackgroundMotionCommand.MotionLabel.OneShot)
						{
							goto IL_01ec;
						}
						item = "mtn_action_01";
						item2 = false;
					}
					else
					{
						item = ((!isHighRarity) ? "mtn_play01_03" : "mtn_play02_03");
						item2 = true;
					}
				}
				else if (motionLabel != LiveBackgroundMotionCommand.MotionLabel.OneShotFillIn)
				{
					if (motionLabel != LiveBackgroundMotionCommand.MotionLabel.Fin)
					{
						goto IL_01ec;
					}
					item = "mtn_finish_01";
					item2 = false;
				}
				else
				{
					item = "mtn_action_02";
					item2 = false;
				}
			}
			else
			{
				if (motionLabel == LiveBackgroundMotionCommand.MotionLabel.Idle)
				{
					goto IL_01ec;
				}
				if (motionLabel != LiveBackgroundMotionCommand.MotionLabel.Low)
				{
					if (motionLabel != LiveBackgroundMotionCommand.MotionLabel.Mid)
					{
						goto IL_01ec;
					}
					item = ((!isHighRarity) ? "mtn_play01_02" : "mtn_play02_02");
					item2 = true;
				}
				else
				{
					item = ((!isHighRarity) ? "mtn_play01_01" : "mtn_play02_01");
					item2 = true;
				}
			}
			(string, bool) tuple = default;
			return (item, item2);
			IL_01ec:
			item = "mtn_idle01";
			item2 = true;
			tuple = default;
			return (item, item2);
		}

		private static bool IsOneShotSeriesLabel(LiveBackgroundMotionCommand.MotionLabel motionLabel)
		{
			return (uint)motionLabel >> 1 << 1 == 4;
		}

		private static bool IsPlayingOneShotSeriesMotion(Live2DCharacterController controller)
		{
			if (!(controller.CurrentMotionName == "mtn_action_01"))
			{
				if (controller.CurrentMotionName == "mtn_action_02")
				{
					return controller.IsPlayingMotion();
				}
				return false;
			}
			return controller.IsPlayingMotion();
		}

		private static bool CanOverridePlayingOneShotMotion(Live2DCharacterController controller, LiveBackgroundMotionCommand.MotionLabel motionLabel)
		{
			if (controller.IsIgnoringAllUpdate)
			{
				return true;
			}
			if (controller.CurrentMotionName == "mtn_action_02")
			{
				return ((int)(motionLabel & LiveBackgroundMotionCommand.MotionLabel.Low) | (int)((uint)motionLabel >> 2 << 2)) == 4;
			}
			return false;
		}

		private string ResolveBaseLoopMotionName(int index, Live2DCharacterController controller)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				List<MotionPlaybackRecord> motionRecords = _motionRecords;
				if (motionRecords.Count <= index)
				{
					return controller.DefaultMotionName;
				}
				MotionPlaybackRecord motionPlaybackRecord = motionRecords[index];
				if (!motionPlaybackRecord.BaseLoopIsDefault)
				{
					if (!string.IsNullOrEmpty(motionPlaybackRecord.BaseLoopMotionName))
					{
						return motionPlaybackRecord.BaseLoopMotionName;
					}
					return controller.DefaultMotionName;
				}
				return controller.DefaultMotionName;
			}
			return controller.DefaultMotionName;
		}

		public void PlayMotionAll(LiveCharacterInstrumentType instrumentType, LiveBackgroundMotionCommand.MotionLabel motionLabel, float fadeInTime = -1f)
		{
			List<LiveBackgroundCharacterResourceInfo> characterInfos = _characterInfos;
			for (int num = 0; num < characterInfos.Count; num++)
			{
				LiveBackgroundCharacterResourceInfo liveBackgroundCharacterResourceInfo = characterInfos[num];
				if (liveBackgroundCharacterResourceInfo.InstrumentTypes.Contains(instrumentType))
				{
					(string, bool) tuple = MotionLabelToMotionData(motionLabel, liveBackgroundCharacterResourceInfo.IsHighRarity);
					Live2DCharacterController controller = liveBackgroundCharacterResourceInfo.Controller;
					if (controller.HasMotion(tuple.Item1))
					{
						if (instrumentType == LiveCharacterInstrumentType.Vocal)
						{
							liveBackgroundCharacterResourceInfo.Controller.EnableMouthOpening(enable: true);
						}
						if (IsPlayingOneShotSeriesMotion(controller) && !CanOverridePlayingOneShotMotion(controller, motionLabel))
						{
							if (!IsOneShotSeriesLabel(motionLabel))
							{
								bool? flag = null;
								controller.SetNextMotion(tuple.Item1, fadeInTime, tuple.Item2);
								if (tuple.Item2)
								{
									RecordBaseLoopMotion(num, tuple.Item1, isDefault: false);
								}
							}
						}
						else
						{
							if (IsOneShotSeriesLabel(motionLabel))
							{
								string motionName = ResolveBaseLoopMotionName(num, controller);
								bool? flag2 = null;
								controller.SetNextMotion(motionName, fadeInTime, true);
							}
							else
							{
								controller.ClearNextMotion();
							}
							controller.PlayMotion(tuple.Item1, fadeInTime);
							controller.SetLoopMotion(tuple.Item2);
							RecordPlayMotion(num, tuple.Item1, tuple.Item2, isDefault: false);
						}
					}
				}
				characterInfos = _characterInfos;
			}
		}

		public void SetVocalSectionActive(bool active)
		{
			foreach (LiveBackgroundCharacterResourceInfo characterInfo in _characterInfos)
			{
				if (characterInfo.InstrumentTypes.Contains(LiveCharacterInstrumentType.Vocal))
				{
					characterInfo.Controller.EnableMouthOpening(active);
				}
			}
		}

		public void PlayDefaultMotionAll(bool immediate = false)
		{
			ClearDefaultMotionCts();
			_defaultMotionCts = new CancellationTokenSource();
			List<Live2DCharacterController> controllers = _controllers;
			for (int num = 0; num < controllers.Count; num++)
			{
				Live2DCharacterController controller = controllers[num];
				if (immediate)
				{
					PlayDefaultMotionImmediately(num, controller);
				}
				else
				{
					PlayDefaultMotion(num, controller).Forget();
				}
				controllers = _controllers;
			}
		}

		private void PlayDefaultMotionImmediately(int index, Live2DCharacterController controller)
		{
			if (controller != null)
			{
				controller.ClearNextMotion();
				controller.PlayDefaultMotionWithoutFade();
				controller.ApplyCurrentStateImmediately();
				RecordPlayMotion(index, "mtn_idle01", loop: true, isDefault: true);
			}
		}

		public void ChangeMotionSpeedFromCurrentBpm(float bpm)
		{
			if (!_isDisposed && _controllers.Count != 0)
			{
				float num = Math.Max(0.01f, (bpm - _motionSpeedBaseBpm) * _motionSpeedDeltaPerBpm + 1f);
				List<Live2DCharacterController> controllers = _controllers;
				for (int num2 = 0; num2 < controllers.Count; num2++)
				{
					controllers[num2]?.SetMotionSpeed(num);
					RecordSpeedChange(num2, num);
					controllers = _controllers;
				}
			}
		}

		public void SnapToCurrentTime(int characterIndex)
		{
			if ((uint)characterIndex >> 31 << 31 != 0 || _isPausing)
			{
				return;
			}
			List<Live2DCharacterController> controllers = _controllers;
			if (controllers.Count <= characterIndex)
			{
				return;
			}
			Live2DCharacterController live2DCharacterController = controllers[characterIndex];
			if (live2DCharacterController != null)
			{
				MotionPlaybackRecord value = _motionRecords[characterIndex];
				LiveBackgroundCharacterFrameInSnapper.SnapResult snapResult = LiveBackgroundCharacterFrameInSnapper.TrySnap(live2DCharacterController, value.GetVirtualPosition(Time.time, _isPausing), value.Loop, value.MotionName, value.IsDefault);
				if (snapResult.Snapped)
				{
					float time = Time.time;
					List<MotionPlaybackRecord> motionRecords = _motionRecords;
					value.ApplySnapResult(snapResult.MotionName, snapResult.Loop, snapResult.IsDefault, snapResult.Phase, time);
					motionRecords[characterIndex] = value;
				}
			}
		}

		public void NotifyPause()
		{
			if (_isPausing)
			{
				return;
			}
			float time = Time.time;
			List<MotionPlaybackRecord> motionRecords = _motionRecords;
			for (int num = 0; num < motionRecords.Count; num++)
			{
				MotionPlaybackRecord value = motionRecords[num];
				List<MotionPlaybackRecord> motionRecords2 = _motionRecords;
				if (motionRecords2 == null)
				{
					throw new NullReferenceException();
				}
				value.AccumulateAndFreeze(time);
				motionRecords2[num] = value;
				motionRecords = _motionRecords;
			}
			_isPausing = true;
		}

		public void NotifyResume()
		{
			if (_isPausing)
			{
				_isPausing = false;
				float time = Time.time;
				List<MotionPlaybackRecord> motionRecords = _motionRecords;
				for (int num = 0; num < motionRecords.Count; num++)
				{
					MotionPlaybackRecord motionPlaybackRecord = motionRecords[num];
					List<MotionPlaybackRecord> motionRecords2 = _motionRecords;
					MotionPlaybackRecord value = motionPlaybackRecord;
					value.RebaseWallTime(time);
					motionRecords2[num] = value;
					motionRecords = _motionRecords;
				}
			}
		}

		private void RecordPlayMotion(int index, string motionName, bool loop, bool isDefault)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				List<MotionPlaybackRecord> motionRecords = _motionRecords;
				if (motionRecords.Count > index)
				{
					MotionPlaybackRecord value = motionRecords[index];
					value.OnPlayMotion(motionName, loop, isDefault, Time.time);
					_motionRecords[index] = value;
				}
			}
		}

		private void RecordBaseLoopMotion(int index, string motionName, bool isDefault)
		{
			if ((uint)index >> 31 << 31 != 0)
			{
				return;
			}
			List<MotionPlaybackRecord> motionRecords = _motionRecords;
			if (motionRecords.Count > index)
			{
				MotionPlaybackRecord motionPlaybackRecord = motionRecords[index];
				List<MotionPlaybackRecord> motionRecords2 = _motionRecords;
				if (motionRecords2 == null)
				{
					throw new NullReferenceException();
				}
				MotionPlaybackRecord value = motionPlaybackRecord;
				value.BaseLoopMotionName = motionName;
				value.BaseLoopIsDefault = isDefault;
				motionRecords2[index] = value;
			}
		}

		private void RecordSpeedChange(int index, float speed)
		{
			if ((uint)index >> 31 << 31 != 0)
			{
				return;
			}
			List<MotionPlaybackRecord> motionRecords = _motionRecords;
			if (motionRecords.Count > index)
			{
				MotionPlaybackRecord motionPlaybackRecord = motionRecords[index];
				float time = Time.time;
				List<MotionPlaybackRecord> motionRecords2 = _motionRecords;
				if (motionRecords2 == null)
				{
					throw new NullReferenceException();
				}
				bool isPausing = _isPausing;
				MotionPlaybackRecord value = motionPlaybackRecord;
				value._posBase = motionPlaybackRecord._posBase + (isPausing ? -0f : (motionPlaybackRecord._speed * (time - motionPlaybackRecord._lastEventWallTime)));
				value.RebaseWallTime(isPausing ? motionPlaybackRecord._lastEventWallTime : time);
				value._speed = speed;
				motionRecords2[index] = value;
			}
		}

		private void ClearDefaultMotionCts()
		{
			CancellationTokenSource defaultMotionCts = _defaultMotionCts;
			if (defaultMotionCts != null)
			{
				defaultMotionCts.Cancel();
				CancellationTokenSource defaultMotionCts2 = _defaultMotionCts;
				if (defaultMotionCts2 == null)
				{
					_defaultMotionCts = null;
					return;
				}
				defaultMotionCts2.Dispose();
			}
			_defaultMotionCts = null;
		}

		public void Dispose()
		{
			if (!_isDisposed)
			{
				_isDisposed = true;
				ClearDefaultMotionCts();
				_controllers.Clear();
				_characterInfos.Clear();
				_motionRecords.Clear();
			}
		}
	}
}
