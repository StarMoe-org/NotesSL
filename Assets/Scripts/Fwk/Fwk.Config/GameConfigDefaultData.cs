using UnityEngine;

namespace Fwk.Config
{
	[CreateAssetMenu(fileName = "GameConfigDefaultData", menuName = "GameConfigData/ConfigDefaultData")]
	public class GameConfigDefaultData : ScriptableObject
	{
		[SerializeField]
		private GameConfigDataModel _defaultData;

		public GameConfigDataModel DefaultData => _defaultData;
	}
}
