using System;
using UnityEngine;

namespace App.Utility
{
	public class CreateTrapeziumMesh : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _leftLowerOffset;

		[SerializeField]
		private Vector3 _leftUpperOffset;

		[SerializeField]
		private Vector3 _rightUpperOffset;

		[SerializeField]
		private Vector3 _rightLowerOffset;

		[SerializeField]
		private MeshFilter _meshFilter;

		private Mesh? _mesh;

		private void Awake()
		{
			if (_meshFilter.sharedMesh == null)
			{
				_mesh = CreateMesh();
				_meshFilter.sharedMesh = _mesh;
			}
			else
			{
				_mesh = _meshFilter.sharedMesh;
			}
		}

		private Mesh CreateMesh()
		{
			Mesh mesh = new Mesh();
			Vector3[] array = new Vector3[4];
			Vector2[] array2 = new Vector2[4];
			int[] array3 = new int[6];
			int num = array.Length;
			if (num == 0)
			{
				throw new IndexOutOfRangeException();
			}
			float x = _leftLowerOffset.x;
			float y = _leftLowerOffset.y;
			float z = _leftLowerOffset.z;
			array[0] = new Vector3
			{
				x = x + -1f,
				y = y + -1f,
				z = z + 0f
			};
			if (num == 1)
			{
				throw new IndexOutOfRangeException();
			}
			float x2 = _leftUpperOffset.x;
			float y2 = _leftUpperOffset.y;
			float z2 = _leftUpperOffset.z;
			array[1] = new Vector3
			{
				x = x2 + -1f,
				y = y2 + 1f,
				z = z2 + 0f
			};
			if (2u >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			float x3 = _rightUpperOffset.x;
			float y3 = _rightUpperOffset.y;
			float z3 = _rightUpperOffset.z;
			array[2] = new Vector3
			{
				x = x3 + 1f,
				y = y3 + 1f,
				z = z3 + 0f
			};
			if (num == 3)
			{
				throw new IndexOutOfRangeException();
			}
			float x4 = _rightLowerOffset.x;
			float y4 = _rightLowerOffset.y;
			float z4 = _rightLowerOffset.z;
			array[3] = new Vector3
			{
				x = x4 + 1f,
				y = y4 + -1f,
				z = z4 + 0f
			};
			int num2 = array2.Length;
			array2[0] = default;
			if (num2 == 1)
			{
				throw new IndexOutOfRangeException();
			}
			array2[1] = new Vector2
			{
				y = 1f
			};
			array2[2] = new Vector2
			{
				x = 1f,
				y = 1f
			};
			if (num2 == 3)
			{
				throw new IndexOutOfRangeException();
			}
			array2[3] = new Vector2
			{
				x = 1f
			};
			int num3 = array3.Length;
			array3[0] = 0;
			array3[1] = 1;
			array3[2] = 2;
			array3[3] = 2;
			array3[4] = 3;
			array3[5] = 0;
			mesh.vertices = array;
			mesh.uv = array2;
			mesh.triangles = array3;
			mesh.RecalculateNormals();
			mesh.RecalculateTangents();
			mesh.RecalculateBounds();
			mesh.name = "CreateedTrapeziumMesh";
			return mesh;
		}
	}
}
