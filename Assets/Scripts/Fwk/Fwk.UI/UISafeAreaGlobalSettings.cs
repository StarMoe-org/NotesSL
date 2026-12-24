using System;
using Fwk.Generic;
using Fwk.Utility;
using UnityEngine;

namespace Fwk.UI
{
	[CreateAssetMenu(fileName = "UISafeAreaGlobalSettings", menuName = "ScriptableObjects/UICatalog/UISafeAreaGlobalSettings")]
	public class UISafeAreaGlobalSettings : ScriptableObject
	{
		private static UISafeAreaGlobalSettings? _instance;

		[Header("Flexible margin : X:左, Y:上, Z:右, W:下\nKeyはDeviceModelにContains\n先頭から優先")]
		[SerializeField]
		private SerializedDictionary<string, Vector4> _overrideFlexibleMarginsByDeviceModel;

		[NonSerialized]
		private bool _overrideFlexibleMarginTryGetValueCompleted;

		[NonSerialized]
		private Vector4? _overrideFlexibleMargin;

		public static UISafeAreaGlobalSettings Instance
		{
			get
			{
				UISafeAreaGlobalSettings uISafeAreaGlobalSettings = _instance;
				if (uISafeAreaGlobalSettings is null)
				{
					uISafeAreaGlobalSettings = (_instance = Resources.Load<UISafeAreaGlobalSettings>("UISetting/UISafeAreaGlobalSettings"));
				}
				return uISafeAreaGlobalSettings;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void InitializeOnLoad()
		{
			if (_instance != null)
			{
				UISafeAreaGlobalSettings instance = _instance;
				instance._overrideFlexibleMarginTryGetValueCompleted = false;
				instance._overrideFlexibleMargin = null;
			}
			_instance = null;
		}

		public Vector4? RetrieveOverrideFlexibleMarginIfExists()
		{
			if (!_overrideFlexibleMarginTryGetValueCompleted)
			{
				_overrideFlexibleMarginTryGetValueCompleted = true;
				string deviceModel = SystemInfoUtil.GetDeviceModel();
				foreach (string key in _overrideFlexibleMarginsByDeviceModel.Keys)
				{
					if (!deviceModel.Contains(key, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					Vector4 value = _overrideFlexibleMarginsByDeviceModel[key];
					Vector4? vector = null;
					_overrideFlexibleMargin = value;
					break;
				}
			}
			return _overrideFlexibleMargin;
		}
	}
}
