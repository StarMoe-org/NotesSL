using App.LiveLogic.Skill;
using App.Runtime.Color;
using Fwk.UI;
using UnityEngine;

namespace App.Live
{
	public static class BattleLiveViewDefine
	{
		private static readonly ColorName[] PlayerColorNames = new ColorName[5]
		{
			ColorName.BattleLivePLayerColor01,
			ColorName.BattleLivePLayerColor02,
			ColorName.BattleLivePLayerColor03,
			ColorName.BattleLivePLayerColor04,
			ColorName.BattleLivePLayerColor05
		};

		public static Color GetPlayerColor(int index)
		{
			if ((uint)index >> 31 << 31 == 0 && PlayerColorNames.Length > index)
			{
				return ResolveColor(PlayerColorNames[index]);
			}
			Debug.LogWarning($"引数が不正: {index}, {PlayerColorNames.Length}");
			return new Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
		}

		private static Color ResolveColor(ColorName name)
		{
			return name.ToColor(new Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			});
		}
	}
}
