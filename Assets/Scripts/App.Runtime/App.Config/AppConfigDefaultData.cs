using UnityEngine;

namespace App.Config
{
	[CreateAssetMenu(fileName = "AppConfigDefaultData", menuName = "AppConfigData/ConfigDefaultData")]
	public class AppConfigDefaultData : ScriptableObject
	{
		[SerializeField]
		private AppConfigDataModel _defaultData;

		public AppConfigDataModel DefaultData => _defaultData;
	}
}
