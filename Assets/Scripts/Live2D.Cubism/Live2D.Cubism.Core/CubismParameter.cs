using System;
using Live2D.Cubism.Core.Unmanaged;
using Live2D.Cubism.Framework;
using Live2D.Cubism.Framework.Utils;
using UnityEngine;

namespace Live2D.Cubism.Core
{
	[CubismDontMoveOnReimport]
	public sealed class CubismParameter : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		private int _unmanagedIndex = -1;

		[SerializeField]
		[HideInInspector]
		public float Value;

		private CubismModel _model;

		[SerializeField]
		private bool _isOverriddenUserParameterRepeat;

		[SerializeField]
		private bool _isParameterRepeated;

		private CubismUnmanagedParameters UnmanagedParameters { get; set; }

		internal int UnmanagedIndex
		{
			get
			{
				return _unmanagedIndex;
			}
			private set
			{
				_unmanagedIndex = value;
			}
		}

		public string Id => UnmanagedParameters.Ids[_unmanagedIndex];

		public float MinimumValue
		{
			get
			{
				CubismUnmanagedFloatArrayView minimumValues = UnmanagedParameters.MinimumValues;
				int unmanagedIndex = _unmanagedIndex;
				return minimumValues[_unmanagedIndex];
			}
		}

		public float MaximumValue
		{
			get
			{
				CubismUnmanagedFloatArrayView maximumValues = UnmanagedParameters.MaximumValues;
				int unmanagedIndex = _unmanagedIndex;
				return maximumValues[_unmanagedIndex];
			}
		}

		public float DefaultValue
		{
			get
			{
				CubismUnmanagedFloatArrayView defaultValues = UnmanagedParameters.DefaultValues;
				int unmanagedIndex = _unmanagedIndex;
				return defaultValues[_unmanagedIndex];
			}
		}

		internal static GameObject CreateParameters(CubismUnmanagedModel unmanagedModel)
		{
			GameObject gameObject = new GameObject("Parameters");
			CubismParameter[] array = new CubismParameter[unmanagedModel.Parameters.Count];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					CubismParameter cubismParameter = new GameObject().AddComponent<CubismParameter>();
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2] = cubismParameter;
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2].transform.SetParent(gameObject.transform);
					if ((uint)num >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[(nint)num2].Reset(unmanagedModel, num);
					if (num + 1 >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				return gameObject;
			}
			return gameObject;
		}

		public bool GetOverrideFlagForModelParameterRepeat()
		{
			if (_model == null)
			{
				_model = transform.FindCubismModel(includeParents: true);
				if (!(_model == null))
				{
					return _model.GetOverrideFlagForModelParameterRepeat();
				}
				return false;
			}
			return _model.GetOverrideFlagForModelParameterRepeat();
		}

		public bool IsRepeat()
		{
			if (!GetOverrideFlagForModelParameterRepeat())
			{
				if (_isOverriddenUserParameterRepeat)
				{
					return _isParameterRepeated;
				}
				return GetParameterRepeats();
			}
			return _isParameterRepeated;
		}

		public float GetParameterRepeatValue(float value)
		{
			float maximumValue = MaximumValue;
			float minimumValue = MinimumValue;
			float num;
			if (!(maximumValue < value))
			{
				num = value;
			}
			else
			{
				float num2 = CubismMath.ModF(value - maximumValue, maximumValue - minimumValue);
				num = (((uint)(BitConverter.SingleToInt32Bits(num2) & 0x7FFFFFFF) <= 2139095040u) ? (minimumValue + num2) : maximumValue);
			}
			if (num < minimumValue)
			{
				float num3 = CubismMath.ModF(minimumValue - num, maximumValue - minimumValue);
				num = (((uint)(BitConverter.SingleToInt32Bits(num3) & 0x7FFFFFFF) >= 2139095041u) ? minimumValue : (maximumValue - num3));
			}
			return num;
		}

		public float GetParameterClampValue(float value)
		{
			return CubismMath.ClampF(max: MaximumValue, val: value, min: MinimumValue);
		}

		public bool GetParameterRepeats()
		{
			CubismUnmanagedIntArrayView repeats = UnmanagedParameters.Repeats;
			int unmanagedIndex = _unmanagedIndex;
			return repeats.IsValid && Convert.ToBoolean(repeats[_unmanagedIndex]);
		}

		internal void Revive(CubismUnmanagedModel unmanagedModel)
		{
			UnmanagedParameters = unmanagedModel.Parameters;
		}

		private void Reset(CubismUnmanagedModel unmanagedModel, int unmanagedIndex)
		{
			UnmanagedParameters = unmanagedModel.Parameters;
			_unmanagedIndex = unmanagedIndex;
			name = Id;
			Value = DefaultValue;
		}
	}
}
