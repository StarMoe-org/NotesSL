using System;
using System.Collections.Generic;
using App.Master;
using UnityEngine;
using ZLinq;

namespace App.Live
{
	public class LiveSkillMemberVoiceLotteryMachine
	{
		private readonly MasterLiveDialogueCommon[] _skillCommonDialogues;

		private readonly MasterLiveDialogueFixedPair[] _skillFixedDialogues;

		private readonly Queue<MasterLiveDialogueCommon> _commonDialogueQueue;

		private readonly Queue<MasterLiveDialogueFixedPair> _fixedDialogueQueue;

		private readonly List<MasterLiveDialogueCommon> _tmpList = new List<MasterLiveDialogueCommon>();

		private readonly List<MasterLiveDialogueFixedPair> _tmpFixedList = new List<MasterLiveDialogueFixedPair>();

		public LiveSkillMemberVoiceLotteryMachine(IReadOnlyList<MasterLiveDialogueCommon> skillCommonDialogues, IReadOnlyList<MasterLiveDialogueFixedPair> skillFixedDialogues)
		{
			_commonDialogueQueue = new Queue<MasterLiveDialogueCommon>();
			_fixedDialogueQueue = new Queue<MasterLiveDialogueFixedPair>();
			if (skillCommonDialogues != null && skillFixedDialogues != null)
			{
				_skillCommonDialogues = skillCommonDialogues.AsValueEnumerable().ToArray();
				_skillFixedDialogues = skillFixedDialogues.AsValueEnumerable().ToArray();
				Refresh();
			}
		}

		public bool TryPopCommonVoiceCharacter(long targetCharacter, LiveDialogueCallType callType, out MasterLiveDialogueCommon voice, bool shortageRefresh = false)
		{
			return TryPopCommonVoice(out voice, (MasterLiveDialogueCommon v) => targetCharacter == v.CharacterID && v.DialogueCallType == callType, shortageRefresh);
		}

		public bool TryPopCommonVoiceIgnoreCharacter(long ignoreCharacterId, LiveDialogueCallType callType, out MasterLiveDialogueCommon voice, bool shortageRefresh = false)
		{
			return TryPopCommonVoice(out voice, (MasterLiveDialogueCommon v) => ignoreCharacterId != v.CharacterID && v.DialogueCallType == callType, shortageRefresh);
		}

		private bool TryPopCommonVoice(out MasterLiveDialogueCommon voice, Func<MasterLiveDialogueCommon, bool> predicate, bool shortageRefresh = false)
		{
			Queue<MasterLiveDialogueCommon>.Enumerator enumerator = default;
			foreach (MasterLiveDialogueCommon item in _commonDialogueQueue)
			{
				if (!predicate(item))
				{
					continue;
				}
				goto IL_011a;
			}
			if (shortageRefresh)
			{
				Refresh();
				if (_commonDialogueQueue.Count > 0)
				{
					goto IL_011a;
				}
				voice = null;
				return false;
			}
			voice = null;
			return false;
			IL_011a:
			_tmpList.Clear();
			voice = null;
			MasterLiveDialogueCommon masterLiveDialogueCommon = _commonDialogueQueue.Dequeue();
			Queue<MasterLiveDialogueCommon> commonDialogueQueue = _commonDialogueQueue;
			while (commonDialogueQueue.Count >= 1 && !predicate(masterLiveDialogueCommon))
			{
				_tmpList.Add(masterLiveDialogueCommon);
				masterLiveDialogueCommon = _commonDialogueQueue.Dequeue();
				commonDialogueQueue = _commonDialogueQueue;
			}
			if (predicate(masterLiveDialogueCommon))
			{
				voice = masterLiveDialogueCommon;
			}
			foreach (MasterLiveDialogueCommon tmp in _tmpList)
			{
				_commonDialogueQueue.Enqueue(tmp);
			}
			return true;
		}

		public bool TryPopFixedVoice(long targetCharacter, out MasterLiveDialogueFixedPair pair)
		{
			if (_fixedDialogueQueue.Count > 0)
			{
				_tmpFixedList.Clear();
				pair = null;
				MasterLiveDialogueFixedPair masterLiveDialogueFixedPair = _fixedDialogueQueue.Dequeue();
				Queue<MasterLiveDialogueFixedPair> fixedDialogueQueue = _fixedDialogueQueue;
				while (true)
				{
					if (fixedDialogueQueue.Count >= 1)
					{
						if (masterLiveDialogueFixedPair.CharacterID02 != targetCharacter)
						{
							_tmpFixedList.Add(masterLiveDialogueFixedPair);
							masterLiveDialogueFixedPair = _fixedDialogueQueue.Dequeue();
							fixedDialogueQueue = _fixedDialogueQueue;
							continue;
						}
						pair = masterLiveDialogueFixedPair;
						break;
					}
					if (masterLiveDialogueFixedPair.CharacterID02 == targetCharacter)
					{
						pair = masterLiveDialogueFixedPair;
					}
					else
					{
						_tmpFixedList.Add(masterLiveDialogueFixedPair);
					}
					break;
				}
				foreach (MasterLiveDialogueFixedPair tmpFixed in _tmpFixedList)
				{
					_fixedDialogueQueue.Enqueue(tmpFixed);
				}
				return pair != null;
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
			_commonDialogueQueue.Clear();
			AddStackNonAlloc(_commonDialogueQueue, _skillCommonDialogues);
			ShuffleStackNonAlloc(_commonDialogueQueue, _tmpList);
		}

		private void RefreshFixedVoices()
		{
			_fixedDialogueQueue.Clear();
			AddStackNonAlloc(_fixedDialogueQueue, _skillFixedDialogues);
			ShuffleStackNonAlloc(_fixedDialogueQueue, _tmpFixedList);
		}

		private static void AddStackNonAlloc<T>(Queue<T> queue, T[] array)
		{
			Span<T> span = array.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			long num = (uint)span.Length;
			int num2 = 0;
			while (true)
			{
				if (queue == null)
				{
					throw new NullReferenceException();
				}
				queue.Enqueue(span[num2]);
				if (num == 1L)
				{
					break;
				}
				num2++;
				num += -1L;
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
