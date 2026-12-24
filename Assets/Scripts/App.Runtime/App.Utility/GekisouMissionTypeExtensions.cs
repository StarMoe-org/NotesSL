using System;
using System.Collections.Generic;
using App.LiveBase;
using Fwk.Generic;
using Fwk.Localization;

namespace App.Utility
{
	public static class GekisouMissionTypeExtensions
	{
		public static bool IsCompatibleWith(this GekisouMissionType @this, GekisouMissionType other)
		{
			if (@this == GekisouMissionType.None)
			{
				return false;
			}
			if (other == GekisouMissionType.None)
			{
				return false;
			}
			return @this == GekisouMissionType.All || @this == other || other == GekisouMissionType.All;
		}
	}
}
