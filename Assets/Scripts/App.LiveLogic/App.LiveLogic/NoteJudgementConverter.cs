using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic
{
	public class NoteJudgementConverter : INoteJudgementConverter, INoteJudgementConvertHandle
	{
		private readonly Dictionary<int, Func<int, INoteSimulateJudgementResult, NoteSimulateJudgement>> _onJudgementFuncMap;

		private readonly List<int> _onJudgementFuncIdList;

		private readonly Dictionary<int, bool> _isGekisouSkillMap;

		private readonly HashSet<int> _gekisouConvertedNoteIdSet;

		private int _funcId;

		public NoteJudgementConverter()
		{
			_onJudgementFuncMap = new Dictionary<int, Func<int, INoteSimulateJudgementResult, NoteSimulateJudgement>>(2);
			_onJudgementFuncIdList = new List<int>(2);
			_isGekisouSkillMap = new Dictionary<int, bool>(2);
			_gekisouConvertedNoteIdSet = new HashSet<int>(8);
		}

		public bool IsConvertedByGekisou(int noteId)
		{
			return _gekisouConvertedNoteIdSet.Contains(noteId);
		}

		public void OnFrameFinish()
		{
			_gekisouConvertedNoteIdSet.Clear();
		}

		public NoteSimulateJudgement ConvertJudgement(INoteSimulateJudgementResult liveNoteJudgementResult)
		{
			List<int> onJudgementFuncIdList = _onJudgementFuncIdList;
			int num = 0;
			NoteSimulateJudgement noteSimulateJudgement;
			while (true)
			{
				if (num < onJudgementFuncIdList.Count)
				{
					int num2 = onJudgementFuncIdList[num];
					if (_onJudgementFuncMap.TryGetValue(num2, out var value))
					{
						bool flag = _isGekisouSkillMap.TryGetValue(num2, out var value2);
						noteSimulateJudgement = value(num2, liveNoteJudgementResult);
						if (noteSimulateJudgement != liveNoteJudgementResult.Judgement)
						{
							INote note = liveNoteJudgementResult.Note;
							if ((((note == null) ? 1 : (((flag ? 1 : 0) & ((value2 ? 1 : 0) & 1)) ^ 1)) & 1) == 0)
							{
								bool flag2 = _gekisouConvertedNoteIdSet.Add(note.Id);
							}
							break;
						}
						List<int> onJudgementFuncIdList2 = _onJudgementFuncIdList;
						if (num >= onJudgementFuncIdList2.Count || onJudgementFuncIdList2[num] != num2)
						{
							num += -1;
						}
					}
					onJudgementFuncIdList = _onJudgementFuncIdList;
					num++;
					continue;
				}
				noteSimulateJudgement = liveNoteJudgementResult.Judgement;
				break;
			}
			return noteSimulateJudgement;
		}

		public int RegisterConvertJudgementFunc(Func<int, INoteSimulateJudgementResult, NoteSimulateJudgement> onJudgementFunc, bool insertAtHead, bool isGekisouSkill = false)
		{
			if (onJudgementFunc != null)
			{
				int funcId = _funcId;
				Dictionary<int, Func<int, INoteSimulateJudgementResult, NoteSimulateJudgement>> onJudgementFuncMap = _onJudgementFuncMap;
				_funcId = funcId + 1;
				onJudgementFuncMap[funcId + 1] = onJudgementFunc;
				_isGekisouSkillMap[funcId + 1] = isGekisouSkill;
				List<int> onJudgementFuncIdList = _onJudgementFuncIdList;
				if (insertAtHead)
				{
					onJudgementFuncIdList.Insert(0, funcId + 1);
				}
				else
				{
					onJudgementFuncIdList.Add(funcId + 1);
				}
				return funcId + 1;
			}
			throw new ArgumentNullException("onJudgementFunc");
		}

		public void UnregisterConvertJudgementFunc(int funcId)
		{
			if (funcId >= 1)
			{
				if (!_onJudgementFuncMap.ContainsKey(funcId))
				{
					throw new ArgumentException($"Invalid function ID: {funcId}", "funcId");
				}
				bool flag = _onJudgementFuncMap.Remove(funcId);
				bool flag2 = _onJudgementFuncIdList.Remove(funcId);
				_isGekisouSkillMap.Remove(funcId);
				return;
			}
			throw new ArgumentException($"Invalid function ID: {funcId}", "funcId");
		}
	}
}
