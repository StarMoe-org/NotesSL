using System;
using App.Network;
using Fwk.UI;
using UnityEngine;

namespace App.Live
{
	public class UIBattleLiveHeaderPlayerIcons : UIPart
	{
		[SerializeField]
		private RectTransform _iconsRootTrans;

		[SerializeField]
		private UIBattleLiveHeaderPlayerIcon[] _icons;

		private float _totalWidth;

		private float _iconOneUnitWidth;

		private float _iconOneUnitWidthHalf;

		private float _selfIconBaseDiffWidth;

		private float _selfIconBaseDiffWidthHalf;

		private int[] _scoreArray;

		private int[] _scoreOrderIndexes;

		public void Initialize(IReadOnlyMultiPlayNetworkState multiPlayNetworkState, ILiveResourceContainer resourceContainer)
		{
			int playerCount = multiPlayNetworkState.PlayerCount;
			Rect rect = _iconsRootTrans.rect;
			UIBattleLiveHeaderPlayerIcon[] icons = _icons;
			_totalWidth = Math.Abs(rect.width);
			float baseSize = icons[0].BaseSize;
			UIBattleLiveHeaderPlayerIcon[] icons2 = _icons;
			_iconOneUnitWidth = baseSize;
			_iconOneUnitWidthHalf = baseSize * 0.5f;
			float selfSize = icons2[0].SelfSize;
			float baseSize2 = _icons[0].BaseSize;
			_selfIconBaseDiffWidth = selfSize - baseSize2;
			_selfIconBaseDiffWidthHalf = (selfSize - baseSize2) * 0.5f;
			_scoreOrderIndexes = new int[playerCount];
			_scoreArray = new int[playerCount];
			int myIndex = multiPlayNetworkState.GetMyIndex();
			int num = _icons.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				UIBattleLiveHeaderPlayerIcon uIBattleLiveHeaderPlayerIcon = _icons[(nint)num2];
				uIBattleLiveHeaderPlayerIcon.SetActive(num3 < playerCount);
				if (num3 < playerCount)
				{
					uIBattleLiveHeaderPlayerIcon.Initialize(BattleLiveViewDefine.GetPlayerColor(multiPlayNetworkState.GetPlayerColorIndex(num3)), resourceContainer.PlayerLeaderMemberThumbnailSpriteAssetArray[num3], num3 == myIndex);
				}
				if (num3 + 1 == num)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}
	}
}
