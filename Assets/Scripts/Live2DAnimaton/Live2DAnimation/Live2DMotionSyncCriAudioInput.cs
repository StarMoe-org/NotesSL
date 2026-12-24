using System;
using CriWare;
using Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI;
using UnityEngine;

namespace Live2DAnimation
{
	public class Live2DMotionSyncCriAudioInput : CubismMotionSyncCriAudioInput
	{
		[Header("CriAtomExOutputAnalyzer Config\nアナライザでPCMキャプチャを有効にする")]
		[SerializeField]
		private bool _enablePcmCapture = true;

		[Header("一度に取得するPCMサンプル数(※アナライザ作成時に必要)。\nCubismMotionSyncCriProcessorでの解析頻度に合わせて適宜設定")]
		[SerializeField]
		private int _numCapturedPcmSamples = 1024;

		[Header("レベルメータ機能が必要ならTrue")]
		[SerializeField]
		private bool _enableLevelMeter;

		[Header("スペクトラム解析が不要ならFalse(バンド数=0)")]
		[SerializeField]
		private bool _enableSpectrumAnalyzer;

		[Header("スペクトラムのバンド数(使わない場合は0)")]
		[SerializeField]
		private int _numSpectrumAnalyzerBands;

		[Header("新規PCM取り込みモード時、PCMがこの時間途絶えたら無音供給に切り替える(秒)")]
		[SerializeField]
		private float _silenceFallbackDelaySeconds = 0.04f;

		private CriAtomExOutputAnalyzer _outputAnalyzer;

		private CriAtomExPlayer _player;

		private float[] _pcmDataTemp;

		private bool _initialized;

		private bool _freshPcmCaptureEnabled;

		private int _callbackReceivedSampleCount;

		private bool _discardCallbackData;

		private float _timeSinceFreshPcm;

		private float _silenceFeedCarry;

		private float[] _polledPcmPrevious;

		private bool _hasPolledPcmPrevious;

		private double _lastPumpRealtime;

		public float Rms { get; private set; }

		public void Kill()
		{
			DisposeAnalyzer();
		}

		private void OnDestroy()
		{
			DisposeAnalyzer();
		}

		public void Init(int frequency)
		{
			if (!_initialized)
			{
				Frequency = frequency;
				AudioBuffer = new float[BufferCount];
				bool enableLevelMeter = _enableLevelMeter;
				bool enablePcmCapture = _enablePcmCapture;
				int numSpectrumAnalyzerBands = _numSpectrumAnalyzerBands;
				int numCapturedPcmSamples = _numCapturedPcmSamples;
				CurrentWritePosition = 0L;
				CurrentReadPosition = 0L;
				_outputAnalyzer = new CriAtomExOutputAnalyzer(new CriAtomExOutputAnalyzer.Config
				{
					enableLevelmeter = enableLevelMeter,
					enablePcmCapture = enablePcmCapture,
					enablePcmCaptureCallback = true,
					numSpectrumAnalyzerBands = numSpectrumAnalyzerBands,
					numCapturedPcmSamples = numCapturedPcmSamples
				});
				_outputAnalyzer.SetPcmCaptureCallback(OnPcmCaptured);
				_pcmDataTemp = new float[_numCapturedPcmSamples];
				_polledPcmPrevious = new float[_numCapturedPcmSamples];
				ResetAnalysisBuffer();
				_initialized = true;
			}
		}

		private void DisposeAnalyzer()
		{
			if (_outputAnalyzer != null)
			{
				CriAtomExPlayer player = _player;
				if (player != null)
				{
					if (!player.isAvailable)
					{
						_outputAnalyzer.Dispose();
						_outputAnalyzer = null;
					}
					else if (_player.GetStatus() == CriAtomExPlayer.Status.Stop)
					{
						_outputAnalyzer.Dispose();
						_outputAnalyzer = null;
					}
					else
					{
						_player.StopWithoutReleaseTime();
						_outputAnalyzer.Dispose();
						_outputAnalyzer = null;
					}
				}
				else
				{
					_outputAnalyzer.Dispose();
					_outputAnalyzer = null;
				}
			}
			ResetAnalysisBuffer();
		}

		private void ResetAnalysisBuffer()
		{
			Rms = 0f;
			_callbackReceivedSampleCount = 0;
			_timeSinceFreshPcm = 0f;
			_silenceFeedCarry = 0f;
			CurrentWritePosition = 0L;
			CurrentReadPosition = 0L;
			double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
			float[] audioBuffer = AudioBuffer;
			_lastPumpRealtime = realtimeSinceStartupAsDouble;
			if (audioBuffer != null)
			{
				Array.Clear(audioBuffer, 0, audioBuffer.Length);
			}
			float[] pcmDataTemp = _pcmDataTemp;
			if (pcmDataTemp != null)
			{
				Array.Clear(pcmDataTemp, 0, pcmDataTemp.Length);
			}
			float[] polledPcmPrevious = _polledPcmPrevious;
			_hasPolledPcmPrevious = false;
			if (polledPcmPrevious != null)
			{
				Array.Clear(polledPcmPrevious, 0, polledPcmPrevious.Length);
			}
		}

		public void SetFreshPcmCaptureEnabled(bool enabled)
		{
			if (_freshPcmCaptureEnabled != enabled)
			{
				_freshPcmCaptureEnabled = enabled;
				_timeSinceFreshPcm = 0f;
				_silenceFeedCarry = 0f;
				_lastPumpRealtime = Time.realtimeSinceStartupAsDouble;
				DrainPcmCaptureCallback();
			}
		}

		private void DrainPcmCaptureCallback()
		{
			CriAtomExOutputAnalyzer outputAnalyzer = _outputAnalyzer;
			if (outputAnalyzer == null)
			{
				return;
			}
			_discardCallbackData = true;
			try
			{
				outputAnalyzer.ExecutePcmCaptureCallback();
			}
			finally
			{
				_discardCallbackData = false;
			}
		}

		public void OnUpdate()
		{
			if (!_initialized || _outputAnalyzer == null || _player == null)
			{
				return;
			}
			if (_freshPcmCaptureEnabled)
			{
				UpdateFreshPcmCapture();
			}
			else if (_enablePcmCapture)
			{
				DrainPcmCaptureCallback();
				CriAtomExOutputAnalyzer outputAnalyzer = _outputAnalyzer;
				int listeningChannel = ListeningChannel;
				outputAnalyzer.GetPcmData(ref _pcmDataTemp, listeningChannel & ~((int)((uint)listeningChannel >> 31 << 31) >> 31));
				int num = _pcmDataTemp.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						WriteSample(_pcmDataTemp[(nint)num2]);
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
			}
			if (_enableLevelMeter)
			{
				Rms = _outputAnalyzer.GetRms(0);
			}
		}

		private void UpdateFreshPcmCapture()
		{
			double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
			double lastPumpRealtime = _lastPumpRealtime;
			_lastPumpRealtime = realtimeSinceStartupAsDouble;
			if ((float)(realtimeSinceStartupAsDouble - lastPumpRealtime) > 0.5f)
			{
				DrainPcmCaptureCallback();
				ResetAnalysisBuffer();
				return;
			}
			CriAtomExPlayer player = _player;
			if (player != null && player.isAvailable && _player.IsPaused())
			{
				DrainPcmCaptureCallback();
				_timeSinceFreshPcm = 0f;
				_silenceFeedCarry = 0f;
				return;
			}
			CriAtomExOutputAnalyzer outputAnalyzer = _outputAnalyzer;
			_callbackReceivedSampleCount = 0;
			outputAnalyzer.ExecutePcmCaptureCallback();
			if (_callbackReceivedSampleCount >= 1)
			{
				_timeSinceFreshPcm = 0f;
				_silenceFeedCarry = 0f;
				return;
			}
			if (TryFeedPolledPcm())
			{
				_timeSinceFreshPcm = 0f;
				_silenceFeedCarry = 0f;
				return;
			}
			float timeSinceFreshPcm = _timeSinceFreshPcm;
			float silenceFallbackDelaySeconds = _silenceFallbackDelaySeconds;
			_timeSinceFreshPcm = timeSinceFreshPcm + (float)(realtimeSinceStartupAsDouble - lastPumpRealtime);
			if (timeSinceFreshPcm + (float)(realtimeSinceStartupAsDouble - lastPumpRealtime) < silenceFallbackDelaySeconds)
			{
				return;
			}
			int frequency = Frequency;
			float num = _silenceFeedCarry + (float)(realtimeSinceStartupAsDouble - lastPumpRealtime) * (float)frequency;
			int num2;
			if (num == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = num;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			int num4 = num2;
			_silenceFeedCarry = num - (float)num4;
			if (num4 < 1)
			{
				return;
			}
			int num5 = num4;
			while (true)
			{
				WriteSample(0f);
				if (num5 == 1)
				{
					break;
				}
				num5 += -1;
			}
		}

		private bool TryFeedPolledPcm()
		{
			if (_enablePcmCapture)
			{
				if (_pcmDataTemp == null)
				{
					return false;
				}
				if (_polledPcmPrevious == null)
				{
					return false;
				}
				CriAtomExOutputAnalyzer outputAnalyzer = _outputAnalyzer;
				int listeningChannel = ListeningChannel;
				outputAnalyzer.GetPcmData(ref _pcmDataTemp, listeningChannel & ~((int)((uint)listeningChannel >> 31 << 31) >> 31));
				if (!TryUpdatePolledPcmSnapshot())
				{
					return false;
				}
				float[] pcmDataTemp = _pcmDataTemp;
				for (long num = 0L; num < pcmDataTemp.Length; num++)
				{
					WriteSample(pcmDataTemp[(nint)num]);
					pcmDataTemp = _pcmDataTemp;
				}
				return true;
			}
			return false;
		}

		private bool TryUpdatePolledPcmSnapshot()
		{
			bool hasPolledPcmPrevious = _hasPolledPcmPrevious;
			float[] pcmDataTemp = _pcmDataTemp;
			if (hasPolledPcmPrevious)
			{
				int num = pcmDataTemp.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					float[] polledPcmPrevious;
					while (true)
					{
						if ((uint)num == num2)
						{
							throw new IndexOutOfRangeException();
						}
						polledPcmPrevious = _polledPcmPrevious;
						if ((uint)num2 >= (uint)polledPcmPrevious.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if (pcmDataTemp[(nint)num2] != polledPcmPrevious[(nint)num2])
						{
							break;
						}
						if ((uint)(num & ~((int)((uint)num >> 31 << 31) >> 31)) != num2 + 1L)
						{
							num2++;
							continue;
						}
						return false;
					}
					Array.Copy(pcmDataTemp, polledPcmPrevious, num);
					return true;
				}
				return false;
			}
			Array.Copy(pcmDataTemp, _polledPcmPrevious, pcmDataTemp.Length);
			_hasPolledPcmPrevious = true;
			return false;
		}

		private void OnPcmCaptured(float[] dataL, float[] dataR, int numChannels, int numData)
		{
			if (_discardCallbackData)
			{
				return;
			}
			int listeningChannel = ListeningChannel;
			if (((listeningChannel != 1 || numChannels <= 1) ? dataL : dataR) == null)
			{
				return;
			}
			int num = dataR.Length;
			int num2 = dataL.Length;
			if (((numData < ((listeningChannel != 1 || numChannels <= 1) ? num2 : num)) ? numData : ((listeningChannel != 1 || numChannels <= 1) ? num2 : num)) >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					int num4 = dataR.Length;
					int num5 = dataL.Length;
					if ((uint)num3 >= (uint)((listeningChannel != 1 || numChannels <= 1) ? num5 : num4))
					{
						throw new IndexOutOfRangeException();
					}
					float num6 = dataR[(nint)num3];
					float num7 = dataL[(nint)num3];
					WriteSample((listeningChannel != 1 || numChannels <= 1) ? num7 : num6);
					if ((uint)((numData < ((listeningChannel != 1 || numChannels <= 1) ? num2 : num)) ? numData : ((listeningChannel != 1 || numChannels <= 1) ? num2 : num)) == num3 + 1L)
					{
						break;
					}
					num3++;
				}
				_callbackReceivedSampleCount += ((numData < ((listeningChannel != 1 || numChannels <= 1) ? num2 : num)) ? numData : ((listeningChannel != 1 || numChannels <= 1) ? num2 : num));
			}
			else
			{
				_callbackReceivedSampleCount += ((numData < ((listeningChannel != 1 || numChannels <= 1) ? num2 : num)) ? numData : ((listeningChannel != 1 || numChannels <= 1) ? num2 : num));
			}
		}
	}
}
