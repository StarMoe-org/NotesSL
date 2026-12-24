using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace LiveLogger
{
	public sealed class LivePerformanceLogger : IDisposable
	{
		private struct FrameData
		{
			public int Frame;

			public int TimeMs;

			public float DeltaTime;
		}

		private readonly string _deviceName;

		private readonly string _stage;

		private readonly string _date;

		private List<FrameData> _frames;

		private float _startTime;

		private readonly int _targetFps;

		private readonly float TargetDeltaTime;

		private readonly float DeltaTimeBoarder;

		private readonly float NGDeltaTime;

		public LivePerformanceLogger(string stage, int targetFps)
		{
			_deviceName = $"{SystemInfo.deviceModel}_{SystemInfo.graphicsDeviceType}";
			_stage = stage;
			_date = DateTime.Now.ToString("yyyy-MM-dd");
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			_targetFps = targetFps;
			_startTime = realtimeSinceStartup;
			TargetDeltaTime = 1f / (float)targetFps;
			DeltaTimeBoarder = 1f / ((float)targetFps * 0.9f);
			NGDeltaTime = 1f / ((float)targetFps * 0.6f);
		}

		public void Dispose()
		{
			_frames.Clear();
		}
	}
}
