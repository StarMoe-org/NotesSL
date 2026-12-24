using System;
using System.Runtime.CompilerServices;
using Cpp2CS;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics
{
	[Serializable]
	public class CubismPhysicsSubRig
	{
		private struct SubRigPhysicsOutput
		{
			public float[] Output;
		}

		[SerializeField]
		public CubismPhysicsInput[] Input;

		[NonSerialized]
		public CubismPhysicsInput[] OriginalInput;

		[SerializeField]
		public CubismPhysicsOutput[] Output;

		[NonSerialized]
		public CubismPhysicsOutput[] OriginalOutput;

		[SerializeField]
		public CubismPhysicsParticle[] Particles;

		[SerializeField]
		public CubismPhysicsNormalization Normalization;

		[NonSerialized]
		private CubismPhysicsRig _rig;

		[NonSerialized]
		private SubRigPhysicsOutput _currentRigOutput;

		[NonSerialized]
		private SubRigPhysicsOutput _previousRigOutput;

		public CubismPhysicsRig Rig
		{
			get
			{
				return _rig;
			}
			set
			{
				_rig = value;
			}
		}

		public void Interpolate(float weight)
		{
			CubismPhysicsOutput[] output = Output;
			long num = 8L;
			long num2 = 0L;
			while (true)
			{
				int num3 = output.Length;
				if (num + -8L >= num3)
				{
					return;
				}
				if ((uint)(num + -8L) >= (uint)num3)
				{
					throw new IndexOutOfRangeException();
				}
				if (output[(nint)num2].Destination is null)
				{
					CubismParameter cubismParameter = _rig.Controller.Parameters.FindById(output[(nint)num2].DestinationId);
					if (cubismParameter == null)
					{
						goto IL_030b;
					}
					CubismPhysicsOutput[] output2 = Output;
					if ((uint)(num + -8L) >= (uint)output2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					output2[(nint)num2].Destination = cubismParameter;
					output = Output;
				}
				if ((uint)(num + -8L) >= (uint)output.Length)
				{
					throw new IndexOutOfRangeException();
				}
				CubismParameter destination = output[(nint)num2].Destination;
				if (destination is null)
				{
					throw new NullReferenceException();
				}
				SubRigPhysicsOutput previousRigOutput = _previousRigOutput;
				if ((uint)(num + -8L) >= (uint)previousRigOutput.Output.Length)
				{
					throw new IndexOutOfRangeException();
				}
				SubRigPhysicsOutput currentRigOutput = _currentRigOutput;
				if ((uint)(num + -8L) >= (uint)currentRigOutput.Output.Length)
				{
					break;
				}
				float num4 = previousRigOutput.Output[(nint)(num + -8L)];
				float num5 = currentRigOutput.Output[(nint)(num + -8L)];
				UpdateOutputParameterValue(output: output[(nint)num2], parameter: destination, parameterValue: ref destination.Value, translation: (1f - weight) * num4 + num5 * weight);
				IL_030b:
				output = Output;
				num++;
				num2++;
			}
			throw new IndexOutOfRangeException();
		}

		private void UpdateOutputParameterValue(CubismParameter parameter, ref float parameterValue, float translation, CubismPhysicsOutput output)
		{
			float num = output.GetScale();
			float num2;
			if (num * translation < parameter.MinimumValue)
			{
				if (num * translation < output.ValueBelowMinimum)
				{
				}
				num2 = parameter.MinimumValue;
			}
			else if (!(num * translation > parameter.MaximumValue))
			{
				num2 = num * translation;
			}
			else
			{
				if (num * translation > output.ValueExceededMaximum)
				{
				}
				num2 = parameter.MaximumValue;
			}
			float maximumWeight = CubismPhysics.MaximumWeight;
			if (!(output.Weight / maximumWeight >= 1f))
			{
				float num3 = parameterValue;
				num2 = num2 * (output.Weight / maximumWeight) + (1f - output.Weight / maximumWeight) * num3;
			}
			parameterValue = num2;
		}

		private void UpdateParticles(CubismPhysicsParticle[] strand, Vector2 totalTranslation, float totalAngle, Vector2 wind, float thresholdValue, float deltaTime)
		{
			strand[0].Position = totalTranslation;
			float sine = default;
			float cosine = default;
			NativeImports.sincosf(totalAngle / 180f * MathF.PI, ref sine, ref cosine);
			float num;
			float num2;
			if (!((float)Math.Sqrt(sine * sine + cosine * cosine) > 1E-05f))
			{
				num = 0f;
				num2 = 0f;
			}
			else
			{
				float num3 = cosine / (float)Math.Sqrt(sine * sine + cosine * cosine);
				num2 = sine / (float)Math.Sqrt(sine * sine + cosine * cosine);
				num = num3;
			}
			float num4 = NativeImports.atan2f(num, num2);
			if (strand.Length < 2)
			{
				return;
			}
			long num5 = 1L;
			float sine2 = default;
			float cosine2 = default;
			while (true)
			{
				long num6 = ((num5 & 0x3FFFFFFFFFFFFFFL) + 288230376151711743L) & 0x3FFFFFFFFFFFFFFL;
				float acceleration = strand[(nint)num5].Acceleration;
				float x = strand[(nint)num6].Position.x;
				float y = strand[(nint)num6].Position.y;
				strand[(nint)num5].Force = new Vector2
				{
					x = wind.x + num2 * acceleration,
					y = wind.y + num * acceleration
				};
				Vector2 position = strand[(nint)num5].Position;
				float y2 = strand[(nint)num5].LastGravity.y;
				float x2 = strand[(nint)num5].LastGravity.x;
				float delay = strand[(nint)num5].Delay;
				strand[(nint)num5].LastPosition = position;
				float num7;
				for (num7 = num4 - NativeImports.atan2f(y2, x2); num7 < -MathF.PI; num7 += MathF.PI * 2f)
				{
				}
				while (num7 > MathF.PI)
				{
					num7 += MathF.PI * -2f;
				}
				long num8 = ((num5 & 0x3FFFFFFFFFFFFFFL) + 288230376151711743L) & 0x3FFFFFFFFFFFFFFL;
				int num9 = strand.Length;
				if ((uint)(num5 + -1L) >= (uint)num9)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)num5 >= (uint)num9)
				{
					throw new IndexOutOfRangeException();
				}
				NativeImports.sincosf(num7 / CubismPhysics.AirResistance, ref sine2, ref cosine2);
				Vector2 position2 = strand[(nint)num8].Position;
				Vector2 force = strand[(nint)num5].Force;
				Vector2 velocity = strand[(nint)num5].Velocity;
				strand[(nint)num5].Position = new Vector2
				{
					x = position2.x + ((position.x - x) * cosine2 - (position.y - y) * sine2) + velocity.x * (delay * deltaTime * 30f) + force.x * (delay * deltaTime * 30f) * (delay * deltaTime * 30f),
					y = position2.y + ((position.y - y) * cosine2 + sine2 * ((position.x - x) * cosine2 - (position.y - y) * sine2)) + velocity.y * (delay * deltaTime * 30f) + force.y * (delay * deltaTime * 30f) * (delay * deltaTime * 30f)
				};
				float num10;
				float num11;
				if (!((float)Math.Sqrt((position2.x + ((position.x - x) * cosine2 - (position.y - y) * sine2) + velocity.x * (delay * deltaTime * 30f) + force.x * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.x) * (position2.x + ((position.x - x) * cosine2 - (position.y - y) * sine2) + velocity.x * (delay * deltaTime * 30f) + force.x * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.x) + (position2.y + ((position.y - y) * cosine2 + sine2 * ((position.x - x) * cosine2 - (position.y - y) * sine2)) + velocity.y * (delay * deltaTime * 30f) + force.y * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.y) * (position2.y + ((position.y - y) * cosine2 + sine2 * ((position.x - x) * cosine2 - (position.y - y) * sine2)) + velocity.y * (delay * deltaTime * 30f) + force.y * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.y)) > 1E-05f))
				{
					num10 = 0f;
					num11 = 0f;
				}
				else
				{
					float num12 = (position2.x + ((position.x - x) * cosine2 - (position.y - y) * sine2) + velocity.x * (delay * deltaTime * 30f) + force.x * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.x) / (float)Math.Sqrt((position2.x + ((position.x - x) * cosine2 - (position.y - y) * sine2) + velocity.x * (delay * deltaTime * 30f) + force.x * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.x) * (position2.x + ((position.x - x) * cosine2 - (position.y - y) * sine2) + velocity.x * (delay * deltaTime * 30f) + force.x * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.x) + (position2.y + ((position.y - y) * cosine2 + sine2 * ((position.x - x) * cosine2 - (position.y - y) * sine2)) + velocity.y * (delay * deltaTime * 30f) + force.y * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.y) * (position2.y + ((position.y - y) * cosine2 + sine2 * ((position.x - x) * cosine2 - (position.y - y) * sine2)) + velocity.y * (delay * deltaTime * 30f) + force.y * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.y));
					num11 = (position2.y + ((position.y - y) * cosine2 + sine2 * ((position.x - x) * cosine2 - (position.y - y) * sine2)) + velocity.y * (delay * deltaTime * 30f) + force.y * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.y) / (float)Math.Sqrt((position2.x + ((position.x - x) * cosine2 - (position.y - y) * sine2) + velocity.x * (delay * deltaTime * 30f) + force.x * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.x) * (position2.x + ((position.x - x) * cosine2 - (position.y - y) * sine2) + velocity.x * (delay * deltaTime * 30f) + force.x * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.x) + (position2.y + ((position.y - y) * cosine2 + sine2 * ((position.x - x) * cosine2 - (position.y - y) * sine2)) + velocity.y * (delay * deltaTime * 30f) + force.y * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.y) * (position2.y + ((position.y - y) * cosine2 + sine2 * ((position.x - x) * cosine2 - (position.y - y) * sine2)) + velocity.y * (delay * deltaTime * 30f) + force.y * (delay * deltaTime * 30f) * (delay * deltaTime * 30f) - position2.y));
					num10 = num12;
				}
				long num13 = ((num5 & 0x3FFFFFFFFFFFFFFL) + 288230376151711743L) & 0x3FFFFFFFFFFFFFFL;
				if ((uint)(num5 + -1L) >= (uint)strand.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float radius = strand[(nint)num5].Radius;
				Vector2 position3 = strand[(nint)num13].Position;
				strand[(nint)num5].Position = new Vector2
				{
					x = position3.x + num10 * radius,
					y = position3.y + num11 * radius
				};
				if (Math.Abs(position3.x + num10 * radius) < thresholdValue)
				{
					strand[(nint)num5].Position.x = 0f;
				}
				if (delay * deltaTime * 30f != 0f)
				{
					float x3 = strand[(nint)num5].Position.x;
					Vector2 lastPosition = strand[(nint)num5].LastPosition;
					float mobility = strand[(nint)num5].Mobility;
					strand[(nint)num5].Velocity = new Vector2
					{
						x = (x3 - lastPosition.x) / (delay * deltaTime * 30f) * mobility,
						y = (position3.y + num11 * radius - lastPosition.y) / (delay * deltaTime * 30f) * mobility
					};
				}
				int num14 = strand.Length;
				Vector2 zero = Vector2.zero;
				strand[(nint)num5].LastGravity = new Vector2
				{
					x = num2,
					y = num
				};
				strand[(nint)num5].Force = zero;
				if (num5 + 1L >= num14)
				{
					break;
				}
				num5++;
			}
		}

		private void UpdateParticlesForStabilization(CubismPhysicsParticle[] strand, Vector2 totalTranslation, float totalAngle, Vector2 wind, float thresholdValue)
		{
			strand[0].Position = totalTranslation;
			float sine = default;
			float cosine = default;
			NativeImports.sincosf(totalAngle / 180f * MathF.PI, ref sine, ref cosine);
			float num;
			float num2;
			if (!((float)Math.Sqrt(sine * sine + cosine * cosine) > 1E-05f))
			{
				num = 0f;
				num2 = 0f;
			}
			else
			{
				float num3 = sine / (float)Math.Sqrt(sine * sine + cosine * cosine);
				num2 = cosine / (float)Math.Sqrt(sine * sine + cosine * cosine);
				num = num3;
			}
			int num4 = strand.Length;
			if (num4 < 2)
			{
				return;
			}
			long num5 = 1L;
			uint num6 = (uint)num4;
			long num7 = 0L;
			while (true)
			{
				if ((uint)num5 >= num6)
				{
					throw new IndexOutOfRangeException();
				}
				float acceleration = strand[(nint)(num7 + 1L)].Acceleration;
				Vector2 position = strand[(nint)(num7 + 1L)].Position;
				strand[(nint)(num7 + 1L)].LastPosition = position;
				strand[(nint)(num7 + 1L)].Force = new Vector2
				{
					x = wind.x + num * acceleration,
					y = wind.y + num2 * acceleration
				};
				if ((uint)num5 >= (uint)strand.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Vector2 zero = Vector2.zero;
				strand[(nint)(num7 + 1L)].Velocity = zero;
				if ((uint)num5 >= (uint)strand.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Vector2 force = strand[(nint)(num7 + 1L)].Force;
				float num8;
				float num9;
				if (!((float)Math.Sqrt(force.x * force.x + force.y * force.y) > 1E-05f))
				{
					num8 = 0f;
					num9 = 0f;
				}
				else
				{
					float num10 = force.x / (float)Math.Sqrt(force.x * force.x + force.y * force.y);
					num9 = force.y / (float)Math.Sqrt(force.x * force.x + force.y * force.y);
					num8 = num10;
				}
				int num11 = strand.Length;
				if ((uint)(num5 + -1L) >= (uint)num11)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)num5 >= (uint)num11)
				{
					throw new IndexOutOfRangeException();
				}
				float radius = strand[(nint)(num7 + 1L)].Radius;
				Vector2 position2 = strand[(nint)num7].Position;
				strand[(nint)(num7 + 1L)].Position = new Vector2
				{
					x = position2.x + num8 * radius,
					y = position2.y + num9 * radius
				};
				if (Math.Abs(position2.x + num8 * radius) < thresholdValue)
				{
					strand[(nint)(num7 + 1L)].Position.x = 0f;
				}
				if ((uint)num5 >= (uint)num11)
				{
					throw new IndexOutOfRangeException();
				}
				Vector2 zero2 = Vector2.zero;
				strand[(nint)(num7 + 1L)].LastGravity = new Vector2
				{
					x = num,
					y = num2
				};
				strand[(nint)(num7 + 1L)].Force = zero2;
				if (num5 + 1L >= num11)
				{
					break;
				}
				num5++;
				num6 = (uint)num11;
				num7++;
			}
		}

		public void Initialize()
		{
			CubismPhysicsParticle[] particles = Particles;
			int num = particles.Length;
			Vector2 vector = Vector2.zero;
			particles[0].InitialPosition = vector;
			particles[0].LastPosition = vector;
			Vector2 gravity = _rig.Gravity;
			particles[0].LastGravity = gravity;
			particles[0].LastGravity.y = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(gravity.y) ^ int.MinValue);
			if (num >= 2)
			{
				long num2 = 1L;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new IndexOutOfRangeException();
					}
					float radius = particles[(nint)(num3 + 1L)].Radius;
					float y = particles[(nint)num3].InitialPosition.y;
					float x = Vector2.zero.x;
					particles[(nint)(num3 + 1L)].InitialPosition = new Vector2
					{
						x = x + vector.x,
						y = radius + y
					};
					vector = particles[(nint)(num3 + 1L)].InitialPosition;
					particles[(nint)(num3 + 1L)].Position.x = vector.x;
					particles[(nint)(num3 + 1L)].Position.y = vector.y;
					particles[(nint)(num3 + 1L)].LastPosition.x = vector.x;
					particles[(nint)(num3 + 1L)].LastPosition.y = vector.y;
					Vector2 gravity2 = _rig.Gravity;
					particles[(nint)(num3 + 1L)].LastGravity = gravity2;
					float y2 = particles[(nint)(num3 + 1L)].LastGravity.y;
					particles[(nint)(num3 + 1L)].LastGravity.y = -y2;
					if ((ulong)(num2 + 1L) >= (ulong)(uint)num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			OriginalInput = new CubismPhysicsInput[Input.Length];
			CubismPhysicsInput[] input = Input;
			long num4 = 0L;
			while (true)
			{
				int num5 = input.Length;
				if (num4 >= num5)
				{
					break;
				}
				if ((uint)num4 >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				CubismPhysicsInput[] originalInput = OriginalInput;
				if ((uint)num4 >= (uint)originalInput.Length)
				{
					throw new IndexOutOfRangeException();
				}
				originalInput[(nint)num4] = input[(nint)num4];
				CubismPhysicsInput[] input2 = Input;
				if ((uint)num4 >= (uint)input2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				input2[(nint)num4].InitializeGetter();
				input = Input;
				num4++;
			}
			_currentRigOutput = default;
			CubismPhysicsOutput[] output = Output;
			_previousRigOutput = default;
			Array.Resize(newSize: output.Length, array: ref Unsafe.As<SubRigPhysicsOutput, float[]>(ref _previousRigOutput));
			Array.Resize(newSize: Output.Length, array: ref Unsafe.As<SubRigPhysicsOutput, float[]>(ref _currentRigOutput));
			OriginalOutput = new CubismPhysicsOutput[Output.Length];
			CubismPhysicsOutput[] output2 = Output;
			long num6 = 0L;
			while (true)
			{
				int num7 = output2.Length;
				if (num6 >= num7)
				{
					return;
				}
				if ((uint)num6 >= (uint)num7)
				{
					throw new IndexOutOfRangeException();
				}
				CubismPhysicsOutput[] originalOutput = OriginalOutput;
				if ((uint)num6 >= (uint)originalOutput.Length)
				{
					throw new IndexOutOfRangeException();
				}
				originalOutput[(nint)num6] = output2[(nint)num6];
				CubismPhysicsOutput[] output3 = Output;
				if ((uint)num6 >= (uint)output3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				output3[(nint)num6].InitializeGetter();
				CubismPhysicsController controller = _rig.Controller;
				CubismParameter cubismParameter = ArrayExtensionMethods.FindById(controller.Parameters, Output[(nint)num6].DestinationId);
				Output[(nint)num6].Destination = cubismParameter;
				CubismPhysicsOutput[] output4 = Output;
				if (output4 == null)
				{
					throw new NullReferenceException();
				}
				bool flag = cubismParameter != null;
				int num8 = output4.Length;
				int destinationIndex;
				if (flag)
				{
					if ((uint)num6 >= (uint)num8)
					{
						break;
					}
					destinationIndex = Array.IndexOf(_rig.Controller.Parameters, cubismParameter);
				}
				else
				{
					destinationIndex = -1;
				}
				output2 = Output;
				output4[(nint)num6].DestinationIndex = destinationIndex;
				num6++;
			}
			throw new IndexOutOfRangeException();
		}

		public void Evaluate(float deltaTime)
		{
			Vector2 targetTranslation = Vector2.zero;
			CubismPhysicsInput[] input = Input;
			int num = 0;
			long num2 = 0L;
			float targetAngle = 0f;
			while (num < input.Length)
			{
				float weight = input[(nint)num2].Weight;
				float maximumWeight = CubismPhysics.MaximumWeight;
				CubismParameter source = input[(nint)num2].Source;
				if (source is null)
				{
					CubismParameter source2 = _rig.Controller.Parameters.FindById(input[(nint)num2].SourceId);
					input[(nint)num2].Source = source2;
					int sourceIndex = Array.IndexOf(_rig.Controller.Parameters, input[(nint)num2].Source);
					source = input[(nint)num2].Source;
					input[(nint)num2].SourceIndex = sourceIndex;
				}
				float[] parametersCache = _rig.ParametersCache;
				if (parametersCache == null)
				{
					throw new NullReferenceException();
				}
				CubismPhysicsInput.NormalizedParameterValueGetter getNormalizedParameterValue = input[(nint)num2].GetNormalizedParameterValue;
				if (getNormalizedParameterValue == null)
				{
					throw new NullReferenceException();
				}
				int num3 = parametersCache.Length;
				int sourceIndex2 = input[(nint)num2].SourceIndex;
				getNormalizedParameterValue(normalization: Normalization, targetTranslation: ref targetTranslation, targetAngle: ref targetAngle, parameter: source, parameterValue: ref parametersCache[sourceIndex2], weight: weight / maximumWeight);
				input = Input;
				num2 = (uint)(num + 1);
				num++;
			}
			float sine = default;
			float cosine = default;
			NativeImports.sincosf(targetAngle / -180f * MathF.PI, ref sine, ref cosine);
			CubismPhysicsRig rig = _rig;
			float maximum = Normalization.Position.Maximum;
			UpdateParticles(Particles, wind: rig.Wind, totalTranslation: new Vector2
			{
				x = targetTranslation.x * cosine - targetTranslation.y * sine,
				y = targetTranslation.y * cosine + sine * (targetTranslation.x * cosine - targetTranslation.y * sine)
			}, totalAngle: targetAngle, thresholdValue: maximum * 0.001f, deltaTime: deltaTime);
			CubismPhysicsOutput[] output = Output;
			long num4 = 8L;
			long num5 = 0L;
			while (true)
			{
				int num6 = output.Length;
				if (num4 + -8L >= num6)
				{
					return;
				}
				SubRigPhysicsOutput currentRigOutput = _currentRigOutput;
				if ((uint)(num4 + -8L) >= (uint)currentRigOutput.Output.Length)
				{
					throw new IndexOutOfRangeException();
				}
				SubRigPhysicsOutput previousRigOutput = _previousRigOutput;
				if ((uint)(num4 + -8L) >= (uint)previousRigOutput.Output.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float num7 = currentRigOutput.Output[(nint)(num4 + -8L)];
				previousRigOutput.Output[(nint)(num4 + -8L)] = num7;
				if ((uint)(num4 + -8L) >= (uint)num6)
				{
					throw new IndexOutOfRangeException();
				}
				CubismParameter destination = output[(nint)num5].Destination;
				if (destination is not null && (uint)output[(nint)num5].DestinationIndex >> 31 << 31 == 0)
				{
					int particleIndex = output[(nint)num5].ParticleIndex;
					if (particleIndex >= 1)
					{
						CubismPhysicsParticle[] particles = Particles;
						int num8 = particles.Length;
						if (particleIndex < num8)
						{
							if ((uint)(particleIndex + -1) >= (uint)num8)
							{
								throw new IndexOutOfRangeException();
							}
							CubismPhysicsRig rig2 = _rig;
							if (rig2 == null)
							{
								throw new NullReferenceException();
							}
							CubismPhysicsOutput.ValueGetter getValue = output[(nint)num5].GetValue;
							Vector2 gravity = rig2.Gravity;
							Vector2 position = particles[particleIndex].Position;
							Vector2 position2 = particles[particleIndex + -1].Position;
							float num9 = getValue(new Vector2
							{
								x = position.x - position2.x,
								y = position.y - position2.y
							}, particles, particleIndex, gravity);
							CubismPhysicsRig rig3 = _rig;
							currentRigOutput.Output[(nint)(num4 + -8L)] = num9;
							float[] parametersCache2 = rig3.ParametersCache;
							if (parametersCache2 == null)
							{
								throw new NullReferenceException();
							}
							int destinationIndex = output[(nint)num5].DestinationIndex;
							if ((uint)destinationIndex >= (uint)parametersCache2.Length)
							{
								break;
							}
							UpdateOutputParameterValue(output: output[(nint)num5], parameter: destination, parameterValue: ref parametersCache2[destinationIndex], translation: num9);
							output = Output;
						}
					}
				}
				num4++;
				num5++;
			}
			throw new IndexOutOfRangeException();
		}

		public void Stabilization()
		{
			CubismPhysicsInput[] input = Input;
			Vector2 targetTranslation = Vector2.zero;
			int num = input.Length;
			float targetAngle;
			if (num < 1)
			{
				targetAngle = 0f;
			}
			else
			{
				int num2 = 0;
				long num3 = 0L;
				targetAngle = 0f;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new IndexOutOfRangeException();
					}
					float weight = input[(nint)num3].Weight;
					CubismPhysicsInput[] input2 = Input;
					float maximumWeight = CubismPhysics.MaximumWeight;
					CubismPhysicsRig rig = _rig;
					if (input2[(nint)num3].Source is null)
					{
						CubismParameter source = rig.Controller.Parameters.FindById(input2[(nint)num3].SourceId);
						input2[(nint)num3].Source = source;
						rig = _rig;
					}
					CubismPhysicsController controller = rig.Controller;
					int num4 = Array.IndexOf(controller.Parameters, Input[(nint)num3].Source);
					CubismPhysicsInput[] input3 = Input;
					CubismParameter source2 = input3[(nint)num3].Source;
					if (source2 is null)
					{
						throw new NullReferenceException();
					}
					CubismPhysicsInput.NormalizedParameterValueGetter getNormalizedParameterValue = input3[(nint)num3].GetNormalizedParameterValue;
					if (getNormalizedParameterValue == null)
					{
						throw new NullReferenceException();
					}
					getNormalizedParameterValue(normalization: Normalization, targetTranslation: ref targetTranslation, targetAngle: ref targetAngle, parameter: source2, parameterValue: ref source2.Value, weight: weight / maximumWeight);
					CubismPhysicsRig rig2 = _rig;
					if (rig2 == null)
					{
						throw new NullReferenceException();
					}
					input = Input;
					num = input.Length;
					CubismParameter source3 = input[(nint)num3].Source;
					rig2.ParametersCache[num4] = source3.Value;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			float sine = default;
			float cosine = default;
			NativeImports.sincosf(targetAngle / -180f * MathF.PI, ref sine, ref cosine);
			CubismPhysicsRig rig3 = _rig;
			float maximum = Normalization.Position.Maximum;
			UpdateParticlesForStabilization(Particles, wind: rig3.Wind, totalTranslation: new Vector2
			{
				x = targetTranslation.x * cosine - targetTranslation.y * sine,
				y = targetTranslation.y * cosine + sine * (targetTranslation.x * cosine - targetTranslation.y * sine)
			}, totalAngle: targetAngle, thresholdValue: maximum * 0.001f);
			CubismPhysicsOutput[] output = Output;
			long num5 = 8L;
			long num6 = 0L;
			while (true)
			{
				int num7 = output.Length;
				if (num5 + -8L >= num7)
				{
					return;
				}
				SubRigPhysicsOutput currentRigOutput = _currentRigOutput;
				if ((uint)(num5 + -8L) >= (uint)currentRigOutput.Output.Length)
				{
					throw new IndexOutOfRangeException();
				}
				SubRigPhysicsOutput previousRigOutput = _previousRigOutput;
				if ((uint)(num5 + -8L) >= (uint)previousRigOutput.Output.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float num8 = currentRigOutput.Output[(nint)(num5 + -8L)];
				previousRigOutput.Output[(nint)(num5 + -8L)] = num8;
				if ((uint)(num5 + -8L) >= (uint)num7)
				{
					throw new IndexOutOfRangeException();
				}
				if (output[(nint)num6].Destination is null)
				{
					CubismParameter cubismParameter = _rig.Controller.Parameters.FindById(output[(nint)num6].DestinationId);
					bool flag = cubismParameter == null;
					output = Output;
					if (flag)
					{
						goto IL_0a40;
					}
					if ((uint)(num5 + -8L) >= (uint)output.Length)
					{
						throw new IndexOutOfRangeException();
					}
					output[(nint)num6].Destination = cubismParameter;
					output = Output;
				}
				if ((uint)(num5 + -8L) >= (uint)output.Length)
				{
					throw new IndexOutOfRangeException();
				}
				int particleIndex = output[(nint)num6].ParticleIndex;
				if (particleIndex >= 1 && particleIndex < Particles.Length)
				{
					int num9 = Array.IndexOf(_rig.Controller.Parameters, output[(nint)num6].Destination);
					CubismPhysicsParticle[] particles = Particles;
					int num10 = particles.Length;
					if ((uint)particleIndex >= (uint)num10)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)(particleIndex + -1) >= (uint)num10)
					{
						throw new IndexOutOfRangeException();
					}
					CubismPhysicsOutput[] output2 = Output;
					if ((uint)(num5 + -8L) >= (uint)output2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					CubismPhysicsRig rig4 = _rig;
					if (rig4 == null)
					{
						throw new NullReferenceException();
					}
					CubismPhysicsOutput.ValueGetter getValue = output2[(nint)num6].GetValue;
					Vector2 gravity = rig4.Gravity;
					CubismParameter destination = output2[(nint)num6].Destination;
					Vector2 position = particles[particleIndex].Position;
					Vector2 position2 = particles[particleIndex + -1].Position;
					float num11 = getValue(new Vector2
					{
						x = position.x - position2.x,
						y = position.y - position2.y
					}, particles, particleIndex, gravity);
					SubRigPhysicsOutput currentRigOutput2 = _currentRigOutput;
					SubRigPhysicsOutput previousRigOutput2 = _previousRigOutput;
					currentRigOutput2.Output[(nint)(num5 + -8L)] = num11;
					CubismPhysicsOutput[] output3 = Output;
					previousRigOutput2.Output[(nint)(num5 + -8L)] = num11;
					if ((uint)(num5 + -8L) >= (uint)output3.Length)
					{
						throw new IndexOutOfRangeException();
					}
					CubismParameter destination2 = output3[(nint)num6].Destination;
					if (destination2 is null)
					{
						throw new NullReferenceException();
					}
					UpdateOutputParameterValue(output: output3[(nint)num6], parameter: destination, parameterValue: ref destination2.Value, translation: num11);
					CubismPhysicsRig rig5 = _rig;
					if (rig5 == null)
					{
						throw new NullReferenceException();
					}
					output = Output;
					if ((uint)(num5 + -8L) >= (uint)output.Length)
					{
						break;
					}
					CubismParameter destination3 = output[(nint)num6].Destination;
					rig5.ParametersCache[num9] = destination3.Value;
				}
				IL_0a40:
				num5++;
				num6++;
			}
			throw new IndexOutOfRangeException();
		}
	}
}
