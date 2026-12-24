using System;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveNoteLineViewUnitParam : ILiveGameStackElement
	{
		public int BeginTimeMs { get; set; }

		public int EndTimeMs { get; set; }

		public float BeginProgress { get; set; }

		public float EndProgress { get; set; }

		public float BeginCenterLane { get; set; }

		public float EndCenterLane { get; set; }

		public float BeginLaneWidth { get; set; }

		public float EndLaneWidth { get; set; }

		public Vector3 BeginJudgementScreenPosition { get; set; }

		public Vector3 EndJudgementScreenPosition { get; set; }

		public NoteLineEaseType EaseType { get; set; }

		public NoteLineEaseType EaseTypeR { get; set; }

		public Func<float, float> ConvertNoteViewProgressFunc { get; set; }

		public bool IsHiddenEnd { get; set; }

		public void Initialize()
		{
		}

		public void OnRent()
		{
		}

		public void OnReturn()
		{
		}
	}
}
