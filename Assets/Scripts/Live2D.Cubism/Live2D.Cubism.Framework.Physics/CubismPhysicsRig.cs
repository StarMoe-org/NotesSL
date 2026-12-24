using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics
{
	[Serializable]
	public class CubismPhysicsRig
	{
		[SerializeField]
		public CubismPhysicsSubRig[] SubRigs;

		[SerializeField]
		public Vector2 Gravity = CubismPhysics.Gravity;

		[SerializeField]
		public Vector2 Wind = CubismPhysics.Wind;

		[SerializeField]
		public float Fps;

		private float _currentRemainTime;

		[NonSerialized]
		private float[] _parametersCache;

		[NonSerialized]
		private float[] _parametersInputCache;

		public float[] ParametersCache
		{
			get
			{
				return _parametersCache;
			}
			set
			{
				_parametersCache = value;
			}
		}

		public CubismPhysicsController Controller { get; set; }

		public void Initialize()
		{
			CubismPhysicsController cubismPhysicsController = Controller;
			_currentRemainTime = 0f;
			CubismModel cubismModel = cubismPhysicsController.gameObject.FindCubismModel();
			_parametersCache = new float[Controller.Parameters.Length];
			_parametersInputCache = new float[Controller.Parameters.Length];
			CubismPhysicsSubRig[] subRigs = SubRigs;
			int num = 0;
			long num2 = 0L;
			while (num < subRigs.Length)
			{
				subRigs[(nint)num2].Initialize();
				subRigs = SubRigs;
				num++;
				num2++;
			}
		}

		public void Stabilization()
		{
			if (Controller == null)
			{
				return;
			}
			float[] parametersCache = _parametersCache;
			if (parametersCache == null)
			{
				_parametersCache = new float[Controller.Parameters.Length];
				parametersCache = _parametersCache;
			}
			CubismPhysicsController cubismPhysicsController = Controller;
			CubismParameter[] parameters = cubismPhysicsController.Parameters;
			int num = parametersCache.Length;
			int num2 = parameters.Length;
			if (num < num2)
			{
				Array.Resize(ref _parametersCache, num2);
				cubismPhysicsController = Controller;
			}
			float[] parametersInputCache = _parametersInputCache;
			if (parametersInputCache == null)
			{
				_parametersInputCache = new float[cubismPhysicsController.Parameters.Length];
				parametersInputCache = _parametersInputCache;
				cubismPhysicsController = Controller;
			}
			CubismParameter[] parameters2 = cubismPhysicsController.Parameters;
			int num3 = parametersInputCache.Length;
			int num4 = parameters2.Length;
			if (num3 < num4)
			{
				Array.Resize(ref _parametersInputCache, num4);
				cubismPhysicsController = Controller;
			}
			Span<CubismParameter> span = cubismPhysicsController.Parameters.AsSpan();
			CubismPhysicsSubRig[] subRigs;
			int num7;
			long num8;
			if (span.Length >= 1)
			{
				float[] parametersCache2 = _parametersCache;
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					CubismParameter cubismParameter = span[(int)num5];
					if (cubismParameter is null)
					{
						throw new NullReferenceException();
					}
					if ((uint)num6 >= (uint)parametersCache2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					_parametersInputCache[(nint)num5] = (parametersCache2[(nint)num5] = cubismParameter.Value);
					if (span.Length == num6 + 1)
					{
						break;
					}
					num5++;
					num6++;
				}
				subRigs = SubRigs;
				num7 = 0;
				num8 = 0L;
			}
			else
			{
				subRigs = SubRigs;
				num7 = 0;
				num8 = 0L;
			}
			while (num7 < subRigs.Length)
			{
				subRigs[(nint)num8].Stabilization();
				subRigs = SubRigs;
				num7++;
				num8++;
			}
			Controller.gameObject.FindCubismModel().ForceUpdateNow();
		}

		public void Evaluate(float deltaTime)
		{
			if (deltaTime <= 0f)
			{
				return;
			}
			float[] parametersCache = _parametersCache;
			float fps = Fps;
			float currentRemainTime = _currentRemainTime;
			_currentRemainTime = ((!(currentRemainTime + deltaTime > 5f)) ? (currentRemainTime + deltaTime) : 0f);
			if (parametersCache == null)
			{
				_parametersCache = new float[Controller.Parameters.Length];
				parametersCache = _parametersCache;
			}
			CubismPhysicsController cubismPhysicsController = Controller;
			CubismParameter[] parameters = cubismPhysicsController.Parameters;
			int num = parametersCache.Length;
			int num2 = parameters.Length;
			if (num < num2)
			{
				Array.Resize(ref _parametersCache, num2);
				cubismPhysicsController = Controller;
			}
			float[] parametersInputCache = _parametersInputCache;
			if (parametersInputCache == null)
			{
				_parametersInputCache = new float[cubismPhysicsController.Parameters.Length];
				parametersInputCache = _parametersInputCache;
				cubismPhysicsController = Controller;
			}
			CubismParameter[] parameters2 = cubismPhysicsController.Parameters;
			int num3 = parametersInputCache.Length;
			int num4 = parameters2.Length;
			if (num3 < num4)
			{
				Array.Resize(ref _parametersInputCache, num4);
				float[] parametersInputCache2 = _parametersInputCache;
				int num5 = parametersInputCache2.Length;
				if (num5 >= 1)
				{
					float[] parametersCache2 = _parametersCache;
					long num6 = 0L;
					while (true)
					{
						if ((uint)num6 >= (uint)parametersCache2.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if ((uint)num5 == num6)
						{
							throw new IndexOutOfRangeException();
						}
						parametersInputCache2[(nint)num6] = parametersCache2[(nint)num6];
						if ((uint)(num5 & ~((int)((uint)num5 >> 31 << 31) >> 31)) == num6 + 1L)
						{
							break;
						}
						num6++;
					}
					cubismPhysicsController = Controller;
				}
				else
				{
					cubismPhysicsController = Controller;
				}
			}
			float num7 = ((!(fps > 0f)) ? deltaTime : (1f / fps));
			Span<CubismParameter> span = cubismPhysicsController.Parameters.AsSpan();
			float num8 = _currentRemainTime;
			CubismPhysicsSubRig[] subRigs;
			if (!(num8 >= num7))
			{
				subRigs = SubRigs;
			}
			else
			{
				float num16;
				while (true)
				{
					if (span.Length >= 1)
					{
						float[] parametersInputCache3 = _parametersInputCache;
						float[] parametersCache3 = _parametersCache;
						int num9 = parametersInputCache3.Length;
						int num10 = 0;
						long num11 = 0L;
						while (true)
						{
							float num12 = ((!(fps > 0f)) ? deltaTime : (1f / fps)) / num8;
							if (num9 == num10)
							{
								throw new IndexOutOfRangeException();
							}
							CubismParameter cubismParameter = span[(int)num11];
							if (cubismParameter is null)
							{
								throw new NullReferenceException();
							}
							if ((uint)num10 >= (uint)parametersCache3.Length)
							{
								throw new IndexOutOfRangeException();
							}
							parametersInputCache3[(nint)num11] = (parametersCache3[(nint)num11] = (1f - num12) * parametersInputCache3[(nint)num11] + num12 * cubismParameter.Value);
							if (span.Length == num10 + 1)
							{
								break;
							}
							num10++;
							num11++;
						}
					}
					subRigs = SubRigs;
					int num13 = 0;
					long num14 = 0L;
					while (num13 < subRigs.Length)
					{
						float deltaTime2 = ((!(fps > 0f)) ? deltaTime : (1f / fps));
						subRigs[(nint)num14].Evaluate(deltaTime2);
						subRigs = SubRigs;
						num13++;
						num14++;
					}
					float num15 = ((!(fps > 0f)) ? deltaTime : (1f / fps));
					num16 = (_currentRemainTime -= num15);
					if (!(num16 >= num15))
					{
						break;
					}
					num8 = num16;
				}
				num8 = num16;
			}
			int num17 = 0;
			long num18 = 0L;
			while (num17 < subRigs.Length)
			{
				float num19 = ((!(fps > 0f)) ? deltaTime : (1f / fps));
				subRigs[(nint)num18].Interpolate(num8 / num19);
				subRigs = SubRigs;
				num17++;
				num18++;
			}
		}
	}
}
