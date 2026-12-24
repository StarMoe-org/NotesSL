using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveAllSkillLineView : MonoBehaviour
	{
		[SerializeField]
		private LiveSkillLineViewContainer _container;

		private IReadOnlyList<SkillEvent> _skillEventList;

		private int _eventCount;

		private float _beforePlayingTimeMs;

		private readonly List<LiveSkillLineView> _activeSkillLineViewList = new List<LiveSkillLineView>();

		private bool _enabled;

		private int _passedEventCount;

		private int _lastTimeMs;

		public void Initialize(float noteOneUnitWidth, Vector3 liveNoteSpawnRoot, IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot, IReadOnlyNoteSettings noteSettings, IReadOnlyLiveMusicScore musicScore)
		{
			_enabled = true;
			_skillEventList = musicScore.SkillEventList;
			_eventCount = _skillEventList.Count;
			UpdateNoteSpeed(noteSettings);
			_container.BeforeInitialize(noteOneUnitWidth, liveNoteSpawnRoot, liveNoteJudgementRoot);
			_container.Initialize();
			_activeSkillLineViewList.Clear();
			_passedEventCount = 0;
			_lastTimeMs = int.MinValue;
		}

		public void UpdateNoteSpeed(IReadOnlyNoteSettings noteSettings)
		{
			_beforePlayingTimeMs = NoteBeforePlayingTimeGetter.GetNoteDisplayOffsetTimeMs(noteSettings);
		}

		public void UpdateFrame(IReadOnlyLiveFrameResult liveFrameResult)
		{
			if (!_enabled)
			{
				return;
			}
			int timeMs = liveFrameResult.ExecutorFrameResult.GetSimulatePosition().TimeMs;
			if (timeMs < _lastTimeMs)
			{
				_passedEventCount = 0;
			}
			List<LiveSkillLineView> activeSkillLineViewList = _activeSkillLineViewList;
			_lastTimeMs = timeMs;
			int num = _passedEventCount;
			int eventCount = _eventCount;
			int count = activeSkillLineViewList.Count;
			int num2;
			if (num < eventCount)
			{
				num2 = 0;
				while (true)
				{
					int timeMs2 = ((IReadOnlyMusicScorePosition)(MusicScorePosition)_skillEventList[num].MusicScorePosition).TimeMs;
					if (timeMs2 < timeMs)
					{
						if (num == _passedEventCount)
						{
							_passedEventCount = num + 1;
						}
					}
					else
					{
						if (_beforePlayingTimeMs + (float)timeMs < (float)timeMs2)
						{
							break;
						}
						LiveSkillLineView liveSkillLineView;
						if (num2 < count)
						{
							liveSkillLineView = _activeSkillLineViewList[num2];
							num2++;
						}
						else
						{
							liveSkillLineView = _container.Rent();
							_activeSkillLineViewList.Add(liveSkillLineView);
							liveSkillLineView.SetActive(isActive: true);
						}
						float beforePlayingTimeMs = _beforePlayingTimeMs;
						float num3 = (beforePlayingTimeMs + (float)timeMs - (float)timeMs2) / beforePlayingTimeMs;
						float num4 = 0f;
						float num5 = num3;
						uint num6 = (uint)BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)BitConverter.SingleToInt32Bits(num4);
						liveSkillLineView.SetViewProgress(LiveGameCurveUtility.ConvertNoteViewProgress((num5 == num4) ? BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))))));
						liveSkillLineView.UpdateView();
					}
					if (num + 1 >= _eventCount)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0;
			}
			if (count + -1 < num2)
			{
				return;
			}
			int num8 = count + -1;
			while (true)
			{
				LiveSkillLineView liveSkillLineView2 = _activeSkillLineViewList[num8];
				liveSkillLineView2.SetActive(isActive: false);
				_container.Return(liveSkillLineView2);
				_activeSkillLineViewList.RemoveAt(num8);
				if (num8 + -1 < num2)
				{
					break;
				}
				num8 += -1;
			}
		}
	}
}
