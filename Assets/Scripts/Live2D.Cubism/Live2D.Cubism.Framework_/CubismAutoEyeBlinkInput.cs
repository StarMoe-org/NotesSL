using UnityEngine;

namespace Live2D.Cubism.Framework
{
	public sealed class CubismAutoEyeBlinkInput : MonoBehaviour
	{
		private enum Phase
		{
			Idling,
			ClosingEyes,
			ClosedEyes,
			OpeningEyes
		}

		[SerializeField]
		[Range(1f, 10f)]
		public float Mean = 2.5f;

		[SerializeField]
		[Range(0.5f, 5f)]
		public float MaximumDeviation = 2f;

		[SerializeField]
		[Range(1f, 20f)]
		public float Timescale = 10f;

		private float _defaultTimescale;

		public bool IsBlinking { get; set; } = true;

		private CubismEyeBlinkController Controller { get; set; }

		private Phase CurrentPhase { get; set; }

		private float UserTimeSeconds { get; set; }

		private float StateStartTimeSeconds { get; set; }

		private float ClosingSeconds { get; set; }

		private float ClosedSeconds { get; set; }

		private float OpeningSeconds { get; set; }

		private float NextBlinkingTime { get; set; }

		private void Awake()
		{
			_defaultTimescale = Timescale;
		}

		public void Reset()
		{
			float mean = Mean;
			float maximumDeviation = MaximumDeviation;
			CurrentPhase = Phase.Idling;
			float num = Random.Range(-maximumDeviation, maximumDeviation);
			IsBlinking = true;
			NextBlinkingTime = mean + num;
		}

		private float UpdateEyeBlinkOpening()
		{
			float num = UserTimeSeconds;
			float num2 = StateStartTimeSeconds;
			float num3 = OpeningSeconds;
			if (!((num - num2) / num3 >= 1f))
			{
				return (num - num2) / num3;
			}
			float mean = Mean;
			float maximumDeviation = MaximumDeviation;
			CurrentPhase = Phase.Idling;
			NextBlinkingTime = mean + Random.Range(-maximumDeviation, maximumDeviation);
			return 1f;
		}

		private float UpdateEyeBlinkIdling()
		{
			if (IsBlinking)
			{
				float num = NextBlinkingTime;
				float deltaTime = Time.deltaTime;
				NextBlinkingTime = num - deltaTime;
				if (num - deltaTime < 0f)
				{
					float num2 = UserTimeSeconds;
					CurrentPhase = Phase.ClosingEyes;
					StateStartTimeSeconds = num2;
				}
			}
			return 1f;
		}

		private void UpdateEyeBlink()
		{
			float num = UserTimeSeconds;
			float deltaTime = Time.deltaTime;
			float timescale = Timescale;
			Phase phase = CurrentPhase;
			UserTimeSeconds = num + deltaTime * timescale;
			float eyeOpening;
			if (phase <= Phase.ClosingEyes)
			{
				switch (phase)
				{
				default:
					eyeOpening = 0f;
					break;
				case Phase.ClosingEyes:
				{
					float num3 = StateStartTimeSeconds;
					float num4 = ClosingSeconds;
					if ((num + deltaTime * timescale - num3) / num4 >= 1f)
					{
						StateStartTimeSeconds = num + deltaTime * timescale;
						CurrentPhase = Phase.ClosedEyes;
					}
					eyeOpening = 1f - (num + deltaTime * timescale - num3) / num4;
					break;
				}
				case Phase.Idling:
				{
					float num2 = UpdateEyeBlinkIdling();
					eyeOpening = 1f;
					break;
				}
				}
			}
			else
			{
				switch (phase)
				{
				default:
					eyeOpening = 0f;
					break;
				case Phase.OpeningEyes:
					eyeOpening = UpdateEyeBlinkOpening();
					break;
				case Phase.ClosedEyes:
					if (!((num + deltaTime * timescale - StateStartTimeSeconds) / ClosedSeconds >= 1f))
					{
						eyeOpening = 0f;
						break;
					}
					StateStartTimeSeconds = num + deltaTime * timescale;
					CurrentPhase = Phase.OpeningEyes;
					eyeOpening = 0f;
					break;
				}
			}
			Controller.EyeOpening = eyeOpening;
		}

		public void SetBlinkingSpeed(float speed)
		{
			Timescale = _defaultTimescale * speed;
		}

		private void Start()
		{
			Controller = GetComponent<CubismEyeBlinkController>();
			float mean = Mean;
			float maximumDeviation = MaximumDeviation;
			CurrentPhase = Phase.Idling;
			float num = Random.Range(-maximumDeviation, maximumDeviation);
			OpeningSeconds = 1.5f;
			ClosingSeconds = 1f;
			ClosedSeconds = 0.5f;
			NextBlinkingTime = mean + num;
		}

		public void OnLateUpdate()
		{
			if (!(Controller == null))
			{
				UpdateEyeBlink();
			}
		}
	}
}
