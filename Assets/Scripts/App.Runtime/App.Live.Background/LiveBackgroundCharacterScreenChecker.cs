using System;
using UnityEngine;

namespace App.Live.Background
{
	public sealed class LiveBackgroundCharacterScreenChecker
	{
		private static readonly int HeadAnchorIndex = 0;

		private static readonly int BodyAnchorIndex = 1;

		private readonly Rect[] _rectArray = new Rect[5];

		private readonly Transform[][] _anchorsArray = new Transform[5][];

		private Camera _camera;

		private float _margin = 1f;

		private float _threshold = 0.01f;

		public int SubCamera01MemberIndex { get; set; } = -1;

		public int SubCamera02MemberIndex { get; set; } = -1;

		public Rect GetRect(int index)
		{
			return _rectArray[index];
		}

		public bool IsInScreen(int index)
		{
			if (SubCamera01MemberIndex != index)
			{
				if (SubCamera02MemberIndex == index)
				{
					return true;
				}
				Rect[] rectArray = _rectArray;
				int num = rectArray.Length;
				float width = ((Rect)rectArray[index]).width;
				float height = ((Rect)rectArray[index]).height;
				Vector2 zero = Vector2.zero;
				return !((width - zero.x) * (width - zero.x) + (height - zero.y) * (height - zero.y) < 9.9999994E-11f);
			}
			return true;
		}

		public LiveBackgroundCharacterScreenChecker(Camera camera)
		{
			_camera = camera;
		}

		public void ManualUpdate()
		{
			CalculateRects(_rectArray);
		}

		public void CalculateRects(Rect[] results)
		{
			int num = _anchorsArray.Length;
			int num2 = results.Length;
			if (((num >= num2) ? num2 : num) < 1)
			{
				return;
			}
			long num3 = 0L;
			while (true)
			{
				Transform[] array = _anchorsArray[(nint)num3];
				Rect rect;
				if (array != null)
				{
					int num4 = array.Length;
					int headAnchorIndex = HeadAnchorIndex;
					if ((uint)headAnchorIndex >= (uint)num4)
					{
						throw new IndexOutOfRangeException();
					}
					int bodyAnchorIndex = BodyAnchorIndex;
					if ((uint)bodyAnchorIndex >= (uint)num4)
					{
						throw new IndexOutOfRangeException();
					}
					rect = GetScreenBoundsWithMargin(worldMargin: _margin, threshold: _threshold, anchorA: array[headAnchorIndex], anchorB: array[bodyAnchorIndex], camera: _camera);
					if ((uint)num3 >= (uint)results.Length)
					{
						throw new IndexOutOfRangeException();
					}
				}
				else
				{
					rect = Rect.zero;
				}
				results[(nint)num3] = rect;
				if ((uint)((num >= num2) ? num2 : num) == num3 + 1L)
				{
					break;
				}
				num3++;
			}
		}

		public bool IsFarAllCharacter()
		{
			Transform[][] anchorsArray = _anchorsArray;
			int num = 0;
			int num2;
			while (true)
			{
				num2 = anchorsArray.Length;
				if (num >= num2)
				{
					break;
				}
				if (!IsInScreen(num))
				{
					return num >= num2;
				}
				anchorsArray = _anchorsArray;
				num++;
			}
			return num >= num2;
		}

		public void RegisterCharacter(LiveBackgroundCharacter character, int index)
		{
			Transform[][] anchorsArray = _anchorsArray;
			Transform[] array = new Transform[2]
			{
				character.Anchors.FaceAnchor,
				null
			};
			Transform bodyAnchor = character.Anchors.BodyAnchor;
			if (bodyAnchor is not null && !(bodyAnchor is Transform))
			{
				throw new ArrayTypeMismatchException();
			}
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = bodyAnchor;
			object obj = array;
			if (((!anchorsArray.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
			{
				throw new ArrayTypeMismatchException();
			}
			anchorsArray[index] = array;
		}

		public static Rect GetScreenBoundsWithMargin(Transform anchorA, Transform anchorB, float worldMargin, float threshold, Camera camera)
		{
			Vector3 position = anchorA.position;
			Vector3 position2 = anchorB.position;
			Vector3 vector = camera.WorldToViewportPoint(new Vector3
			{
				x = ((!(position.x < position2.x)) ? position2.x : position.x) - worldMargin,
				y = ((!(position.y < position2.y)) ? position2.y : position.y) - worldMargin,
				z = ((!(position.z < position2.z)) ? position2.z : position.z)
			});
			Vector3 vector2 = camera.WorldToViewportPoint(new Vector3
			{
				x = ((!(position.x > position2.x)) ? position2.x : position.x) + worldMargin,
				y = ((!(position.y > position2.y)) ? position2.y : position.y) + worldMargin,
				z = ((!(position.z > position2.z)) ? position2.z : position.z) + 0f
			});
			if (!(vector.z < 0f) && !(vector2.z < 0f))
			{
				Rect rect = camera.rect;
				Vector2 zero = Vector2.zero;
				Vector2 one = Vector2.one;
				if (!(BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.x) ^ ((BitConverter.SingleToInt32Bits(one.x) ^ (BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector.x * rect.width > rect.x + vector2.x * rect.width) ? (-1) : 0)))) & ~((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector.x * rect.width > rect.x + vector2.x * rect.width) ? (-1) : 0))) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.x))) ? (-1) : 0))) - BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.x)) & ((zero.x > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)))) ? (-1) : 0))) <= 0f) && !(BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.y) ^ ((BitConverter.SingleToInt32Bits(one.y) ^ (BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector.y * rect.height > rect.y + vector2.y * rect.height) ? (-1) : 0)))) & ~((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector.y * rect.height > rect.y + vector2.y * rect.height) ? (-1) : 0))) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.y))) ? (-1) : 0))) - BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.y)) & ((zero.y > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)))) ? (-1) : 0))) <= 0f) && !((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.x) ^ ((BitConverter.SingleToInt32Bits(one.x) ^ (BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector.x * rect.width > rect.x + vector2.x * rect.width) ? (-1) : 0)))) & ~((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector.x * rect.width > rect.x + vector2.x * rect.width) ? (-1) : 0))) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.x))) ? (-1) : 0))) - BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.x)) & ((zero.x > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)))) ? (-1) : 0)))) * (BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.x) ^ ((BitConverter.SingleToInt32Bits(one.x) ^ (BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector.x * rect.width > rect.x + vector2.x * rect.width) ? (-1) : 0)))) & ~((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector.x * rect.width > rect.x + vector2.x * rect.width) ? (-1) : 0))) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.x))) ? (-1) : 0))) - BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.x)) & ((zero.x > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)))) ? (-1) : 0)))) + (BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.y) ^ ((BitConverter.SingleToInt32Bits(one.y) ^ (BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector.y * rect.height > rect.y + vector2.y * rect.height) ? (-1) : 0)))) & ~((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector.y * rect.height > rect.y + vector2.y * rect.height) ? (-1) : 0))) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.y))) ? (-1) : 0))) - BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.y)) & ((zero.y > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)))) ? (-1) : 0)))) * (BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.y) ^ ((BitConverter.SingleToInt32Bits(one.y) ^ (BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector.y * rect.height > rect.y + vector2.y * rect.height) ? (-1) : 0)))) & ~((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector.y * rect.height > rect.y + vector2.y * rect.height) ? (-1) : 0))) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.y))) ? (-1) : 0))) - BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.y)) & ((zero.y > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)))) ? (-1) : 0)))) < threshold * threshold))
				{
					return new Rect(BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.x)) & ((zero.x > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)))) ? (-1) : 0))), BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.y)) & ((zero.y > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)))) ? (-1) : 0))), BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.x) ^ ((BitConverter.SingleToInt32Bits(one.x) ^ (BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector.x * rect.width > rect.x + vector2.x * rect.width) ? (-1) : 0)))) & ~((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector.x * rect.width > rect.x + vector2.x * rect.width) ? (-1) : 0))) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.x))) ? (-1) : 0))) - BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.x)) & ((zero.x > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ ((BitConverter.SingleToInt32Bits(rect.x + vector2.x * rect.width) ^ BitConverter.SingleToInt32Bits(rect.x + vector.x * rect.width)) & ((rect.x + vector2.x * rect.width > rect.x + vector.x * rect.width) ? (-1) : 0)))) ? (-1) : 0))), BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.y) ^ ((BitConverter.SingleToInt32Bits(one.y) ^ (BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector.y * rect.height > rect.y + vector2.y * rect.height) ? (-1) : 0)))) & ~((BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector.y * rect.height > rect.y + vector2.y * rect.height) ? (-1) : 0))) > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(one.y))) ? (-1) : 0))) - BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)) ^ BitConverter.SingleToInt32Bits(zero.y)) & ((zero.y > BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ ((BitConverter.SingleToInt32Bits(rect.y + vector2.y * rect.height) ^ BitConverter.SingleToInt32Bits(rect.y + vector.y * rect.height)) & ((rect.y + vector2.y * rect.height > rect.y + vector.y * rect.height) ? (-1) : 0)))) ? (-1) : 0))));
				}
			}
			float x = Rect.zero.x;
			float y = Rect.zero.y;
			float width = Rect.zero.width;
			float height = Rect.zero.height;
			return Rect.zero;
		}
	}
}
