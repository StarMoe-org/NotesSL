using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Skill;
using FTLiveSimulator;
using Fwk.Generic;
using Fwk.Master;
using UnityEngine;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSkillTarget : MasterDataModel<long>, IReadOnlySkillTarget
	{
		[Header("キャラクターID")]
		[SerializeField]
		private long _characterID;

		[Header("スキル対象タイプ")]
		[SerializeField]
		private SkillTargetType _skillTargetType;

		[Header("バンドID")]
		[SerializeField]
		private long _bandID;

		[Header("カードタイプ")]
		[SerializeField]
		private CardType _cardType;

		[Header("タグID")]
		[SerializeField]
		private long _tagID;

		[Header("判定")]
		[SerializeField]
		private NoteSimulateJudgement _judgement;

		[Header("曲種別")]
		[SerializeField]
		private LiveMusicType _liveMusicType;

		[Header("撃奏ミッションタイプ")]
		[SerializeField]
		private GekisouMissionType _gekisouMissionType;

		[Header("対象のライブスキル分類")]
		[SerializeField]
		private List<SkillCategory> _liveSkillCategories;

		[Header("対象の撃奏スキル分類")]
		[SerializeField]
		private List<SkillCategory> _gekisouSkillCategories;

		private SkillTargetMemberType _targetMemberType;

		private SkillTargetMusicType _targetMusicType;

		private string? _targetNameText;

		public long CharacterID => _characterID;

		public long BandID => _bandID;

		public CardType CardType => _cardType;

		public long TagID => _tagID;

		public NoteSimulateJudgement Judgement => _judgement;

		public LiveMusicType LiveMusicType => _liveMusicType;

		public GekisouMissionType GekisouMissionType => _gekisouMissionType;

		public List<SkillCategory> LiveSkillCategories => _liveSkillCategories;

		public List<SkillCategory> GekisouSkillCategories => _gekisouSkillCategories;

		public long ID => GetMasterID();

		public SkillTargetMemberType TargetMemberType
		{
			get
			{
				SkillTargetMemberType skillTargetMemberType = _targetMemberType;
				if (skillTargetMemberType == SkillTargetMemberType.None)
				{
					skillTargetMemberType = (_targetMemberType = _cardType.ToLiveLogicDefine());
				}
				return skillTargetMemberType;
			}
		}

		public SkillTargetMusicType TargetMusicType
		{
			get
			{
				SkillTargetMusicType skillTargetMusicType = _targetMusicType;
				if (skillTargetMusicType == SkillTargetMusicType.None)
				{
					skillTargetMusicType = (_targetMusicType = _liveMusicType.ToSkillTargetType());
				}
				return skillTargetMusicType;
			}
		}

		SkillTargetType IReadOnlySkillTarget.SkillTargetType => _skillTargetType;

		IReadOnlyList<SkillCategory> IReadOnlySkillTarget.LiveSkillCategories
		{
			get
			{
				List<SkillCategory> liveSkillCategories = _liveSkillCategories;
				if (liveSkillCategories != null)
				{
					return liveSkillCategories;
				}
				return Array.Empty<SkillCategory>();
			}
		}

		IReadOnlyList<SkillCategory> IReadOnlySkillTarget.GekisouSkillCategories
		{
			get
			{
				List<SkillCategory> gekisouSkillCategories = _gekisouSkillCategories;
				if (gekisouSkillCategories != null)
				{
					return gekisouSkillCategories;
				}
				return Array.Empty<SkillCategory>();
			}
		}

		public string TargetNameText
		{
			get
			{
				string text = _targetNameText;
				if (text == null)
				{
					text = (_targetNameText = GenerateNameText());
				}
				return text;
			}
		}

		public static MasterSkillTarget[] GetTargetsAlloc(IReadOnlyList<long> targetIds)
		{
			return targetIds.AsValueEnumerable().Select(SingletonBase<MasterLoader>.Instance.GetSkillTarget).ToArray();
		}

		public string GenerateNameText()
		{
			if (_characterID >= 1L)
			{
				return SingletonBase<MasterLoader>.Instance.GetCharacter(_characterID).ShortName;
			}
			if (_bandID >= 1L)
			{
				return SingletonBase<MasterLoader>.Instance.GetBand(_bandID).Name;
			}
			CardType cardType = _cardType;
			if (cardType >= CardType.Red)
			{
				return cardType.Name();
			}
			if (_tagID >= 1L)
			{
				return SingletonBase<MasterLoader>.Instance.GetTag(_tagID).Name;
			}
			NoteSimulateJudgement judgement = _judgement;
			if (judgement > NoteSimulateJudgement.Bad)
			{
				switch (judgement)
				{
				case NoteSimulateJudgement.Great:
					return "Great";
				case NoteSimulateJudgement.Good:
					return "Good";
				case NoteSimulateJudgement.Just:
					return "Just";
				case NoteSimulateJudgement.Perfect:
					return "Perfect";
				}
			}
			else
			{
				switch (judgement)
				{
				case NoteSimulateJudgement.Bad:
					return "Bad";
				case NoteSimulateJudgement.Miss:
					return "Miss";
				case NoteSimulateJudgement.None:
					Debug.LogError($"Target名が生成できませんでした: SkillTarget {GetMasterID()}");
					return "Unknown Target";
				}
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
