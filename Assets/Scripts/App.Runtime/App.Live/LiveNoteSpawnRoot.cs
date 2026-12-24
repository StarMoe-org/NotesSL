using System;
using FTLiveSimulator;
using UnityEngine;

namespace App.Live
{
	public class LiveNoteSpawnRoot : MonoBehaviour, IReadOnlyLiveNoteSpawnRoot
	{
		[SerializeField]
		private Transform _noteSpawnRootRoot;

		[SerializeField]
		private Transform[] _noteSpawnRootArray;

		[SerializeField]
		private int _laneCount;

		[SerializeField]
		private float _laneWidth;

		[SerializeField]
		private float _lineLength;

		public void Initialize(int laneCount, float laneWidth, float lineLength)
		{
			_laneCount = laneCount;
			InstantiateObjects(laneCount);
			UpdateProperties(laneWidth, lineLength);
		}

		private void InstantiateObjects(int laneCount)
		{
			Transform[] noteSpawnRootArray = _noteSpawnRootArray;
			if (noteSpawnRootArray != null && noteSpawnRootArray.Length == laneCount)
			{
				return;
			}
			LiveViewUtility.DestroyAllChild(_noteSpawnRootRoot);
			_noteSpawnRootArray = new Transform[laneCount];
			if (laneCount < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				Transform transform = new GameObject($"NoteSpawnRoot{num}").transform;
				transform.SetParent(_noteSpawnRootRoot);
				Transform[] noteSpawnRootArray2 = _noteSpawnRootArray;
				object obj = transform;
				if (((!noteSpawnRootArray2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					break;
				}
				noteSpawnRootArray2[(nint)num2] = transform;
				if ((uint)laneCount == num2 + 1L)
				{
					return;
				}
				num++;
				num2++;
			}
			throw new ArrayTypeMismatchException();
		}

		public void UpdateProperties(float laneWidth, float lineLength)
		{
			Transform[] noteSpawnRootArray = _noteSpawnRootArray;
			_laneWidth = laneWidth;
			_lineLength = lineLength;
			if (noteSpawnRootArray == null)
			{
				return;
			}
			int laneCount = _laneCount;
			if (laneCount > noteSpawnRootArray.Length)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			float num3 = laneWidth / (float)laneCount * 0.5f - laneWidth * 0.5f;
			while (true)
			{
				if (num >= noteSpawnRootArray.Length)
				{
					return;
				}
				noteSpawnRootArray[(nint)num2].localPosition = new Vector3
				{
					x = num3,
					z = lineLength
				};
				noteSpawnRootArray = _noteSpawnRootArray;
				if (noteSpawnRootArray == null)
				{
					break;
				}
				num++;
				num2++;
				num3 = laneWidth / (float)laneCount + num3;
			}
			throw new NullReferenceException();
		}
	}
}
