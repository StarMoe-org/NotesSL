using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace DG.Tweening.Core
{
	[AddComponentMenu("")]
	public class DOTweenComponent : MonoBehaviour, IDOTweenInit
	{
		public int inspectorUpdater;

		private float _unscaledTime;

		private float _unscaledDeltaTime;

		private bool _paused;

		private float _pausedTime;

		private bool _isQuitting;

		private bool _duplicateToDestroy;

		private void Awake()
		{
			if (DOTween.instance == null)
			{
				DOTween.instance = this;
				inspectorUpdater = 0;
				_unscaledTime = Time.realtimeSinceStartup;
				Type looseScriptType = DOTweenUtils.GetLooseScriptType("DG.Tweening.DOTweenModuleUtils");
				if (looseScriptType is not null)
				{
					looseScriptType.GetMethod("Init", BindingFlags.Static | BindingFlags.Public).Invoke(null, null);
				}
				else
				{
					Debugger.LogError("Couldn't load Modules system");
				}
			}
			else
			{
				if (Debugger.logPriority >= 1)
				{
					Debugger.LogWarning("Duplicate DOTweenComponent instance found in scene: destroying it");
				}
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		private void Start()
		{
			if (DOTween.instance != this)
			{
				_duplicateToDestroy = true;
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		private void Update()
		{
			_unscaledDeltaTime = Time.realtimeSinceStartup - _unscaledTime;
			if (DOTween.useSmoothDeltaTime && _unscaledDeltaTime > DOTween.maxSmoothUnscaledTime)
			{
				_unscaledDeltaTime = DOTween.maxSmoothUnscaledTime;
			}
			if (TweenManager.hasActiveDefaultTweens)
			{
				float num = ((!DOTween.useSmoothDeltaTime) ? Time.deltaTime : Time.smoothDeltaTime);
				float unscaledDeltaTime = _unscaledDeltaTime;
				float timeScale = DOTween.timeScale;
				TweenManager.Update(UpdateType.Normal, num * timeScale, timeScale * (unscaledDeltaTime * DOTween.unscaledTimeScale));
			}
			_unscaledTime = Time.realtimeSinceStartup;
			if (!TweenManager.isUnityEditor)
			{
				return;
			}
			inspectorUpdater++;
			if (DOTween.showUnityEditorReport && TweenManager.hasActiveTweens)
			{
				if (TweenManager.totActiveTweeners > DOTween.maxActiveTweenersReached)
				{
					DOTween.maxActiveTweenersReached = TweenManager.totActiveTweeners;
				}
				if (TweenManager.totActiveSequences > DOTween.maxActiveSequencesReached)
				{
					DOTween.maxActiveSequencesReached = TweenManager.totActiveSequences;
				}
			}
		}

		private void LateUpdate()
		{
			if (TweenManager.hasActiveLateTweens)
			{
				float num = ((!DOTween.useSmoothDeltaTime) ? Time.deltaTime : Time.smoothDeltaTime);
				float unscaledDeltaTime = _unscaledDeltaTime;
				float timeScale = DOTween.timeScale;
				TweenManager.Update(UpdateType.Late, num * timeScale, timeScale * (unscaledDeltaTime * DOTween.unscaledTimeScale));
			}
		}

		private void FixedUpdate()
		{
			if (TweenManager.hasActiveFixedTweens && Time.timeScale > 0f)
			{
				float num = ((!DOTween.useSmoothDeltaTime) ? Time.deltaTime : Time.smoothDeltaTime);
				bool useSmoothDeltaTime = DOTween.useSmoothDeltaTime;
				float timeScale = DOTween.timeScale;
				float num2 = ((!useSmoothDeltaTime) ? Time.deltaTime : Time.smoothDeltaTime);
				float timeScale2 = Time.timeScale;
				float timeScale3 = DOTween.timeScale;
				float unscaledTimeScale = DOTween.unscaledTimeScale;
				TweenManager.Update(UpdateType.Fixed, num * timeScale, num2 / timeScale2 * unscaledTimeScale * timeScale3);
			}
		}

		private void OnDrawGizmos()
		{
			if (!DOTween.drawGizmos || !TweenManager.isUnityEditor)
			{
				return;
			}
			int count = DOTween.GizmosDelegates.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				DOTween.GizmosDelegates[num]();
				if (count == num + 1)
				{
					break;
				}
				num++;
			}
		}

		private void OnDestroy()
		{
			if (_duplicateToDestroy)
			{
				return;
			}
			if (DOTween.showUnityEditorReport)
			{
				Debugger.LogReport("Max overall simultaneous active Tweeners/Sequences: " + DOTween.maxActiveTweenersReached + "/" + DOTween.maxActiveSequencesReached);
			}
			if (DOTween.useSafeMode)
			{
				SafeModeReport safeModeReport = DOTween.safeModeReport;
				if (safeModeReport.totMissingTargetOrFieldErrors + safeModeReport.totCallbackErrors + safeModeReport.totStartupErrors + safeModeReport.totUnsetErrors >= 1)
				{
					string text = $"DOTween's safe mode captured {safeModeReport.totMissingTargetOrFieldErrors + safeModeReport.totCallbackErrors + safeModeReport.totStartupErrors + safeModeReport.totUnsetErrors} errors. This is usually ok (it's what safe mode is there for) but if your game is encountering issues you should set Log Behaviour to Default in DOTween Utility Panel in order to get detailed warnings when an error is captured (consider that these errors are always on the user side).";
					if (((SafeModeReport)DOTween.safeModeReport).totMissingTargetOrFieldErrors >= 1)
					{
						text = text + "\n- " + ((SafeModeReport)DOTween.safeModeReport).totMissingTargetOrFieldErrors + " missing target or field errors";
					}
					if (((SafeModeReport)DOTween.safeModeReport).totStartupErrors >= 1)
					{
						text = text + "\n- " + ((SafeModeReport)DOTween.safeModeReport).totStartupErrors + " startup errors";
					}
					if (((SafeModeReport)DOTween.safeModeReport).totCallbackErrors >= 1)
					{
						text = text + "\n- " + ((SafeModeReport)DOTween.safeModeReport).totCallbackErrors + " errors inside callbacks (these might be important)";
					}
					if (((SafeModeReport)DOTween.safeModeReport).totUnsetErrors >= 1)
					{
						text = text + "\n- " + ((SafeModeReport)DOTween.safeModeReport).totUnsetErrors + " undetermined errors (these might be important)";
					}
					Debugger.LogSafeModeReport(text);
				}
			}
			if (DOTween.instance == this)
			{
				DOTween.instance = null;
			}
			DOTween.Clear(destroy: true, _isQuitting);
		}

		public void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				_paused = true;
				_pausedTime = Time.realtimeSinceStartup;
			}
			else if (_paused)
			{
				float unscaledTime = _unscaledTime;
				_paused = false;
				_unscaledTime = unscaledTime + (Time.realtimeSinceStartup - _pausedTime);
			}
		}

		private void OnApplicationQuit()
		{
			_isQuitting = true;
			DOTween.isQuitting = true;
		}

		internal static void Create()
		{
			if (!(DOTween.instance != null))
			{
				GameObject gameObject = new GameObject("[DOTween]");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				DOTween.instance = gameObject.AddComponent<DOTweenComponent>();
			}
		}

		internal static void DestroyInstance()
		{
			if (DOTween.instance != null)
			{
				UnityEngine.Object.Destroy(DOTween.instance.gameObject);
			}
			DOTween.instance = null;
		}
	}
}
