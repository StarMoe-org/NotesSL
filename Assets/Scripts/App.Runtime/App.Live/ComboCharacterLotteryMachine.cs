using System;
using System.Collections.Generic;
using App.Master;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class ComboCharacterLotteryMachine
	{
		private readonly IReadOnlyList<MasterLiveDialogueCommon> _comboCommonVoices;

		private readonly IReadOnlyList<MasterLiveDialogueFixedPair> _comboFixedVoices;

		private readonly Queue<MasterLiveDialogueCommon> _commonVoiceQueue;

		private readonly Queue<MasterLiveDialogueFixedPair> _fixedVoiceQueue;

		private readonly List<MasterLiveDialogueCommon> _tmpList = new List<MasterLiveDialogueCommon>();

		private readonly List<MasterLiveDialogueFixedPair> _tmpFixedList = new List<MasterLiveDialogueFixedPair>();

		public ComboCharacterLotteryMachine(IReadOnlyList<MasterLiveDialogueCommon> comboCommonVoices, IReadOnlyList<MasterLiveDialogueFixedPair> comboFixedVoices)
		{
			_comboCommonVoices = comboCommonVoices;
			_comboFixedVoices = comboFixedVoices;
			_commonVoiceQueue = new Queue<MasterLiveDialogueCommon>();
			_fixedVoiceQueue = new Queue<MasterLiveDialogueFixedPair>();
			if (comboCommonVoices != null && comboFixedVoices != null)
			{
				Refresh();
			}
		}

		public bool TryPopCommonVoice(out MasterLiveDialogueCommon voice, LiveDialogueCallType callType, long ignoreCharacterId = -1L, bool shortageRefresh = false)
		{
			Queue<MasterLiveDialogueCommon>.Enumerator enumerator = default;
			foreach (MasterLiveDialogueCommon item in _commonVoiceQueue)
			{
				if (item.CharacterID == ignoreCharacterId || item.DialogueCallType != callType)
				{
					continue;
				}
				goto IL_0159;
			}
			if (shortageRefresh)
			{
				Refresh();
				if (_commonVoiceQueue.Count > 0)
				{
					goto IL_0159;
				}
				voice = null;
				return false;
			}
			voice = null;
			return false;
			IL_0159:
			_tmpList.Clear();
			voice = null;
			MasterLiveDialogueCommon masterLiveDialogueCommon = _commonVoiceQueue.Dequeue();
			Queue<MasterLiveDialogueCommon> commonVoiceQueue = _commonVoiceQueue;
			long characterID;
			while (true)
			{
				if (commonVoiceQueue.Count >= 1)
				{
					characterID = masterLiveDialogueCommon.CharacterID;
					if (characterID != ignoreCharacterId && masterLiveDialogueCommon.DialogueCallType == callType)
					{
						break;
					}
					_tmpList.Add(masterLiveDialogueCommon);
					masterLiveDialogueCommon = _commonVoiceQueue.Dequeue();
					commonVoiceQueue = _commonVoiceQueue;
					continue;
				}
				characterID = masterLiveDialogueCommon.CharacterID;
				break;
			}
			List<MasterLiveDialogueCommon>.Enumerator enumerator3;
			if (characterID != ignoreCharacterId)
			{
				if (masterLiveDialogueCommon.DialogueCallType != callType)
				{
					enumerator3 = _tmpList.GetEnumerator();
				}
				else
				{
					voice = masterLiveDialogueCommon;
					enumerator3 = _tmpList.GetEnumerator();
				}
			}
			else
			{
				enumerator3 = _tmpList.GetEnumerator();
			}
			try
			{
				while (enumerator3.MoveNext())
				{
					MasterLiveDialogueCommon current2 = enumerator3.Current;
					_commonVoiceQueue.Enqueue(current2);
				}
				return true;
			}
			finally
			{
				enumerator3.Dispose();
			}
		}

		public bool TryPopFixedVoice(out MasterLiveDialogueFixedPair pair)
		{
			Queue<MasterLiveDialogueFixedPair> fixedVoiceQueue = _fixedVoiceQueue;
			if (fixedVoiceQueue.Count > 0)
			{
				pair = fixedVoiceQueue.Dequeue();
				return true;
			}
			pair = null;
			return false;
		}

		public void Refresh()
		{
			RefreshCommonVoices();
			RefreshFixedVoices();
		}

		private void RefreshCommonVoices()
		{
			_commonVoiceQueue.Clear();
			AddStackNonAlloc(_commonVoiceQueue, _comboCommonVoices);
			ShuffleStackNonAlloc(_commonVoiceQueue, _tmpList);
		}

		private void RefreshFixedVoices()
		{
			_fixedVoiceQueue.Clear();
			AddStackNonAlloc(_fixedVoiceQueue, _comboFixedVoices);
			ShuffleStackNonAlloc(_fixedVoiceQueue, _tmpFixedList);
		}

		private static void AddStackNonAlloc<T>(Queue<T> queue, IReadOnlyList<T> list)
		{
			using ValueEnumerator<FromEnumerable<T>, T> valueEnumerator = list.AsValueEnumerable().GetEnumerator<FromEnumerable<T>, T>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				T current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				queue.Enqueue(current);
			}
		}

		private static void ShuffleStackNonAlloc<T>(Queue<T> queue, List<T> tmpList)
		{
			tmpList.Clear();
			if (queue.Count >= 1)
			{
				do
				{
					tmpList.Add(queue.Dequeue());
				}
				while (queue.Count > 0);
			}
			queue.Clear();
			int num = tmpList.Count;
			List<T>.Enumerator enumerator;
			if (num + -1 >= 1)
			{
				while (true)
				{
					int index = UnityEngine.Random.Range(0, num);
					T value = tmpList[index];
					T value2 = tmpList[num + -1];
					tmpList[num + -1] = value;
					tmpList[index] = value2;
					if ((uint)(num + -1) <= 1u)
					{
						break;
					}
					num += -1;
				}
				enumerator = tmpList.GetEnumerator();
			}
			else
			{
				enumerator = tmpList.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					queue.Enqueue(enumerator.Current);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
