using System.Collections.Generic;

namespace App.Live.Background
{
	public static class StageLightSpotTypeExtensions
	{
		private static readonly Dictionary<StageLightSpotType, (int start, int length)> _typeRanges;

		public static (int start, int length) GetRange(this StageLightSpotType type)
		{
			return _typeRanges[type];
		}

		static StageLightSpotTypeExtensions()
		{
			Dictionary<StageLightSpotType, (int, int)> dictionary = new Dictionary<StageLightSpotType, (int, int)>();
			(int, int) tuple = default;
			dictionary.Add(StageLightSpotType.MainTrussTopSp, (0, 1));
			(int, int) tuple2 = default;
			dictionary.Add(StageLightSpotType.MainTrussHangSpot, (1, 7));
			(int, int) tuple3 = default;
			dictionary.Add(StageLightSpotType.MainTrussGridSpot, (8, 7));
			(int, int) tuple4 = default;
			dictionary.Add(StageLightSpotType.MainTrussMidSpot, (15, 8));
			(int, int) tuple5 = default;
			dictionary.Add(StageLightSpotType.MainPillarHighSpot, (23, 5));
			(int, int) tuple6 = default;
			dictionary.Add(StageLightSpotType.MainPillarLowSpot, (28, 1));
			(int, int) tuple7 = default;
			dictionary.Add(StageLightSpotType.MainFloorBackSpot, (29, 7));
			(int, int) tuple8 = default;
			dictionary.Add(StageLightSpotType.MainFloorFrontSpot, (36, 5));
			(int, int) tuple9 = default;
			dictionary.Add(StageLightSpotType.MainStageRimSpot, (41, 1));
			(int, int) tuple10 = default;
			dictionary.Add(StageLightSpotType.SubScreenTopLargeSpot, (42, 1));
			(int, int) tuple11 = default;
			dictionary.Add(StageLightSpotType.SubScreenTopSmallSpot, (43, 1));
			(int, int) tuple12 = default;
			dictionary.Add(StageLightSpotType.SubScreenBtmSpot, (44, 1));
			(int, int) tuple13 = default;
			dictionary.Add(StageLightSpotType.SubScreenWallSpot, (45, 1));
			(int, int) tuple14 = default;
			dictionary.Add(StageLightSpotType.SubFloorSideSpot, (46, 1));
			_typeRanges = dictionary;
		}
	}
}
