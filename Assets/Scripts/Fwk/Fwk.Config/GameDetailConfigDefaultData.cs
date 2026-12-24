using UnityEngine;

namespace Fwk.Config
{
	[CreateAssetMenu(fileName = "GameDetailConfigDefaultData", menuName = "GameConfigData/DetailConfigDefaultData")]
	public class GameDetailConfigDefaultData : ScriptableObject
	{
		[SerializeField]
		private GameDetailConfigDataModel _bestQualityMode;

		[SerializeField]
		private GameDetailConfigDataModel _highQualityMode;

		[SerializeField]
		private GameDetailConfigDataModel _middleQualityMode;

		[SerializeField]
		private GameDetailConfigDataModel _lowQualityMode;

		[SerializeField]
		private GameDetailConfigDataModel _worstQualityMode;

		public GameDetailConfigDataModel GetGameDetailConfigDefaultData(BaseQualityMode mode)
		{
			return mode switch
			{
				BaseQualityMode.Best => _bestQualityMode, 
				BaseQualityMode.Middle => _middleQualityMode, 
				BaseQualityMode.Low => _lowQualityMode, 
				BaseQualityMode.Worst => _worstQualityMode, 
				_ => _highQualityMode, 
			};
		}
	}
}
