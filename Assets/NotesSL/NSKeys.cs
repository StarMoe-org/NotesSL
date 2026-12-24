using System.Collections.Generic;
using App.Live;
using ReNotes;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using G = ReNotes.ReNotesGui;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace NotesSL
{
	/// <summary>
	/// Plays with the keyboard: each key is a finger on the judgement line, sent through a touch screen of its own, so the game
	/// judges it as any touch. The ten keys share the 24 lanes; the row above them flicks. The game reads five fingers.
	/// </summary>
	public sealed class NSKeys : MonoBehaviour
	{
		private const int Lanes = 24, Fingers = 5;
		/// <summary>How long a flick key's finger moves up, and how far, in heights of the screen.</summary>
		private const float FlickSeconds = 0.06f, FlickHeight = 0.12f;

		private static readonly Key[] Press = { Key.A, Key.S, Key.D, Key.F, Key.V, Key.N, Key.J, Key.K, Key.L, Key.Semicolon };
		private static readonly Key[] Flick = { Key.Q, Key.W, Key.E, Key.R, Key.T, Key.Y, Key.U, Key.I, Key.O, Key.P };
		private static readonly string[] PressNames = { "A", "S", "D", "F", "V", "N", "J", "K", "L", ";" };

		private sealed class Finger
		{
			public Key Key;
			public int Id;
			public bool Down, Flicks;
			public float At;
			public Vector2 From;
		}

		private readonly Finger[] fingers = new Finger[Fingers];
		private Touchscreen screen;
		private int nextId = 1000;

		/// <summary>Key presses sent by the remote control: held from one time to another, in seconds of the song or unscaled seconds.</summary>
		private readonly List<(Key key, float from, float to, bool song)> sent = new List<(Key, float, float, bool)>();
		private readonly HashSet<Key> wasDown = new HashSet<Key>();

		public static NSKeys Instance { get; private set; }

		public static bool IsPlayKey(Key key) => System.Array.IndexOf(Press, key) >= 0 || System.Array.IndexOf(Flick, key) >= 0;

		/// <summary>Holds a key for a while, <paramref name="at"/> seconds from now, or at that second of the song.</summary>
		public void Send(Key key, float at, float seconds, bool song)
		{
			if (!song) at += Time.unscaledTime;
			sent.Add((key, at, at + seconds, song));
		}

		private static float Now(bool song) => song ? ScreenTouchInputProvider.Active.MusicTimeMs / 1000f : Time.unscaledTime;

		private void Awake()
		{
			Instance = this;
		}

		private bool IsDown(Key key)
		{
			if (Keyboard.current != null && Keyboard.current[key].isPressed) return true;
			foreach ((Key k, float from, float to, bool song) in sent)
			{
				if (k == key && Now(song) >= from && Now(song) < to) return true;
			}
			return false;
		}

		public static bool Available => !Application.isMobilePlatform;

		/// <summary>A live runs that is not played by the game itself.</summary>
		public static bool CanPlay => NSLaunch.InLive && !NSLaunch.IsAuto && ScreenTouchInputProvider.Active != null;

		/// <summary>The keys play: always on a computer, on a phone once the remote control sends some.</summary>
		private bool Playing => CanPlay && (Available || sent.Count > 0 || screen != null);

		private void OnDisable()
		{
			Remove();
		}

		private void Remove()
		{
			if (screen != null && screen.added) InputSystem.RemoveDevice(screen);
			screen = null;
		}

		private void Update()
		{
			if (!Playing)
			{
				Remove();
				sent.Clear();
				wasDown.Clear();
				return;
			}
			if (screen == null)
			{
				screen = InputSystem.AddDevice<Touchscreen>("NotesSL Keys");
				for (int i = 0; i < Fingers; i++) fingers[i] = new Finger();
			}
			for (int i = 0; i < Fingers; i++) Move(i);
			for (int k = 0; k < Press.Length; k++)
			{
				if (Pressed(Press[k])) Begin(Press[k], k, false);
				if (Pressed(Flick[k])) Begin(Flick[k], k, true);
			}
			sent.RemoveAll(x => x.to <= Now(x.song));
		}

		/// <summary>The key went down since the last frame.</summary>
		private bool Pressed(Key key)
		{
			if (!IsDown(key))
			{
				wasDown.Remove(key);
				return false;
			}
			return wasDown.Add(key);
		}

		private void Begin(Key key, int column, bool flicks)
		{
			for (int i = 0; i < Fingers; i++)
			{
				Finger f = fingers[i];
				if (f.Down) continue;
				f.Key = key;
				f.Id = ++nextId;
				f.Down = true;
				f.Flicks = flicks;
				f.At = Time.unscaledTime;
				f.From = Place(column);
				Send(f, TouchPhase.Began, f.From);
				return;
			}
		}

		private void Move(int i)
		{
			Finger f = fingers[i];
			if (!f.Down) return;
			float t = Mathf.Clamp01((Time.unscaledTime - f.At) / FlickSeconds);
			Vector2 at = f.Flicks ? f.From + new Vector2(0f, Screen.height * FlickHeight * t) : f.From;
			// A tapped flick key still finishes its stroke; the finger stays down as long as the key does.
			if (!IsDown(f.Key) && (!f.Flicks || t >= 1f))
			{
				f.Down = false;
				Send(f, TouchPhase.Ended, at);
			}
			else if (f.Flicks && t < 1f)
			{
				Send(f, TouchPhase.Moved, at);
			}
		}

		private void Send(Finger f, TouchPhase phase, Vector2 at)
		{
			InputSystem.QueueStateEvent(screen, new TouchState { touchId = f.Id, position = at, phase = phase });
		}

		/// <summary>The middle of a key's share of the judgement line, on the screen.</summary>
		private static Vector2 Place(int column)
		{
			IReadOnlyList<Vector2> line = ScreenTouchInputProvider.Active.JudgementScreenPositions;
			float lane = (column + 0.5f) * Lanes / Press.Length - 0.5f;
			int left = Mathf.Clamp(Mathf.FloorToInt(lane), 0, line.Count - 1), right = Mathf.Min(left + 1, line.Count - 1);
			return Vector2.Lerp(line[left], line[right], lane - left);
		}

		/// <summary>The keys' names under the judgement line, lit while pressed.</summary>
		private void OnGUI()
		{
			if (Event.current.type != EventType.Repaint || !Available || !Playing || screen == null) return;
			G.Begin();
			for (int k = 0; k < Press.Length; k++)
			{
				Vector2 at = Place(k);
				Vector2 p = G.ScreenToGui(at);
				bool down = IsDown(Press[k]) || IsDown(Flick[k]);
				Rect r = new Rect(p.x - 13f, Mathf.Min(p.y + 26f, G.Full.yMax - 30f), 26f, 24f);
				G.Round(r, 8f, G.Alpha(down ? G.AccentFill : G.SlateDeep, down ? 0.95f : 0.55f));
				G.Text(r, PressNames[k], 12, G.Alpha(Color.white, down ? 1f : 0.8f), true, TextAnchor.MiddleCenter, false, ReNotesFont.Mono);
			}
			G.End();
		}
	}
}
