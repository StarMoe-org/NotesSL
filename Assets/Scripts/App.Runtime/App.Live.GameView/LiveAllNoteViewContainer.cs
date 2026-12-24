using System.Collections.Generic;
using FTLiveSimulator;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveAllNoteViewContainer : MonoBehaviour
	{
		[Header("ノーツコンテナ配列")]
		[SerializeField]
		private LiveNoteViewContainer[] _containers;

		private Dictionary<LiveNoteViewType, LiveNoteViewContainer> _containerMap;

		public void Initialize(float noteOneUnitWidth, Vector3 liveNoteSpawnRoot, IReadOnlyLiveNoteJudgementRoot liveNoteJudgementRoot, LiveNoteSkinAsset noteSkinAsset, bool isShowEaseNote, int maxInitCapacity = -1)
		{
			_containerMap = new Dictionary<LiveNoteViewType, LiveNoteViewContainer>(_containers.Length);
			LiveNoteViewContainer[] containers = _containers;
			if (containers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				LiveNoteViewContainer liveNoteViewContainer = containers[(nint)num];
				liveNoteViewContainer.BeforeInitialize(noteOneUnitWidth, liveNoteSpawnRoot, liveNoteJudgementRoot, noteSkinAsset, isShowEaseNote);
				if (maxInitCapacity >= 1)
				{
					liveNoteViewContainer.InitializeWithCapacityCap(maxInitCapacity);
				}
				else
				{
					liveNoteViewContainer.Initialize();
				}
				_containerMap.Add(liveNoteViewContainer.NoteType, liveNoteViewContainer);
				if (num2 + 1 >= containers.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ReturnAll()
		{
			LiveNoteViewContainer[] containers = _containers;
			if (containers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				containers[(nint)num].ReturnAll();
				if (num2 + 1 >= containers.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public LiveNoteViewBase Rent(INote note)
		{
			return Rent(LiveNoteViewUtility.ConvertToLiveNoteViewType(note));
		}

		public LiveNoteViewBase Rent(LiveNoteViewType noteViewType)
		{
			LiveNoteViewContainer container = GetContainer(noteViewType);
			if (container == null)
			{
				Debug.LogError($"ノーツのViewが見つかりませんでした。type:{noteViewType}");
				return null;
			}
			return container.Rent();
		}

		public void Return(INote note, LiveNoteViewBase noteView)
		{
			Return(LiveNoteViewUtility.ConvertToLiveNoteViewType(note), noteView);
		}

		public void Return(LiveNoteViewType noteViewType, LiveNoteViewBase noteView)
		{
			GetContainer(noteViewType).Return(noteView);
		}

		private LiveNoteViewContainer GetContainer(LiveNoteViewType type)
		{
			return _containerMap.GetValueOrDefault(type);
		}
	}
}
