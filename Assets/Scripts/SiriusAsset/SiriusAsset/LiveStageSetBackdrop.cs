using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using UnityEngine;

namespace SiriusAsset
{
	[RequireComponent(typeof(MeshRenderer))]
	[RequireComponent(typeof(MeshFilter))]
	[ExecuteAlways]
	public class LiveStageSetBackdrop : LiveStageItemBase
	{
		private static readonly int COLOR_SHADER_PROPERTY_ID = Shader.PropertyToID("_Color");

		[SerializeField]
		private bool _isMirroring;

		[SerializeField]
		private int _sortingOrder;

		[SerializeField]
		private Sprite _sprite;

		[SerializeField]
		private Material _material;

		[SerializeField]
		private MeshRenderer _meshRenderer;

		[SerializeField]
		private MeshFilter _meshFilter;

		private Mesh? _instancedMesh;

		private void Awake()
		{
			GenerateMesh();
		}

		private void OnDestroy()
		{
			ReleaseMesh();
		}

		public override void SetAmbientColor(Color color)
		{
			bool isPlaying = Application.isPlaying;
			MeshRenderer meshRenderer = _meshRenderer;
			Material material;
			if (isPlaying)
			{
				if (!meshRenderer.sharedMaterial)
				{
					return;
				}
				material = _meshRenderer.sharedMaterial;
			}
			else
			{
				if (!(meshRenderer.material != null))
				{
					return;
				}
				material = _meshRenderer.material;
			}
			material.SetColor(COLOR_SHADER_PROPERTY_ID, color);
		}

		[ContextMenu("メッシュを作成")]
		private void GenerateMesh()
		{
			ReleaseMesh();
			List<Vector3> list = new List<Vector3>(6);
			bool isMirroring = _isMirroring;
			Sprite sprite = _sprite;
			float y;
			float y2;
			float x;
			if (isMirroring)
			{
				Rect textureRect = sprite.textureRect;
				float pixelsPerUnit = _sprite.pixelsPerUnit;
				Rect textureRect2 = _sprite.textureRect;
				float pixelsPerUnit2 = _sprite.pixelsPerUnit;
				list.Add(new Vector3
				{
					x = -(textureRect.width / pixelsPerUnit),
					y = -(textureRect2.height / pixelsPerUnit2 * 0.5f)
				});
				list.Add(new Vector3
				{
					x = -(textureRect.width / pixelsPerUnit),
					y = textureRect2.height / pixelsPerUnit2 * 0.5f
				});
				list.Add(new Vector3
				{
					y = textureRect2.height / pixelsPerUnit2 * 0.5f
				});
				int version = Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<Vector3>>(list)._version;
				Vector3[] items = Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<Vector3>>(list)._items;
				Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<Vector3>>(list)._version = version + 1;
				int count = list.Count;
				int capacity = list.Capacity;
				if ((uint)list.Count >= (uint)capacity)
				{
					float num = -(textureRect2.height / pixelsPerUnit2 * 0.5f);
					float num2 = textureRect.width / pixelsPerUnit;
					float num3 = textureRect2.height / pixelsPerUnit2 * 0.5f;
					y = -(textureRect2.height / pixelsPerUnit2 * 0.5f);
					y2 = num3;
					x = num2;
					float y3 = num;
					float x2 = 0f;
					list.Add(new Vector3
					{
						x = x2,
						y = y3
					});
				}
				else
				{
					Unsafe.As<Cpp2CS.Layouts.System_Collections_Generic_List_1<Vector3>>(list)._size = count + 1;
					items[count] = new Vector3
					{
						y = -(textureRect2.height / pixelsPerUnit2 * 0.5f)
					};
					float num4 = textureRect.width / pixelsPerUnit;
					float num5 = textureRect2.height / pixelsPerUnit2 * 0.5f;
					y = -(textureRect2.height / pixelsPerUnit2 * 0.5f);
					y2 = num5;
					x = num4;
				}
			}
			else
			{
				Rect textureRect3 = sprite.textureRect;
				float pixelsPerUnit3 = _sprite.pixelsPerUnit;
				Rect textureRect4 = _sprite.textureRect;
				float pixelsPerUnit4 = _sprite.pixelsPerUnit;
				list.Add(new Vector3
				{
					x = -(textureRect3.width / pixelsPerUnit3 * 0.5f),
					y = -(textureRect4.height / pixelsPerUnit4 * 0.5f)
				});
				list.Add(new Vector3
				{
					x = -(textureRect3.width / pixelsPerUnit3 * 0.5f),
					y = textureRect4.height / pixelsPerUnit4 * 0.5f
				});
				float num6 = textureRect3.width / pixelsPerUnit3 * 0.5f;
				float num7 = textureRect4.height / pixelsPerUnit4 * 0.5f;
				y = -(textureRect4.height / pixelsPerUnit4 * 0.5f);
				y2 = num7;
				x = num6;
			}
			list.Add(new Vector3
			{
				x = x,
				y = y2
			});
			list.Add(new Vector3
			{
				x = x,
				y = y
			});
			List<int> list2 = new List<int>(12);
			if (_isMirroring)
			{
				list2.Add(0);
				list2.Add(1);
				list2.Add(2);
				list2.Add(2);
				list2.Add(3);
				list2.Add(0);
				list2.Add(3);
				list2.Add(2);
				list2.Add(4);
				list2.Add(4);
				list2.Add(5);
				list2.Add(3);
			}
			else
			{
				list2.Add(0);
				list2.Add(1);
				list2.Add(2);
				list2.Add(2);
				list2.Add(3);
				list2.Add(0);
			}
			List<Vector2> list3 = new List<Vector2>(6);
			Rect textureRect5 = _sprite.textureRect;
			int width = _sprite.texture.width;
			Rect textureRect6 = _sprite.textureRect;
			int height = _sprite.texture.height;
			Rect textureRect7 = _sprite.textureRect;
			Rect textureRect8 = _sprite.textureRect;
			int width2 = _sprite.texture.width;
			Rect textureRect9 = _sprite.textureRect;
			Rect textureRect10 = _sprite.textureRect;
			int height2 = _sprite.texture.height;
			if (_isMirroring)
			{
				list3.Add(new Vector2
				{
					x = textureRect5.x / (float)width,
					y = textureRect6.y / (float)height
				});
				list3.Add(new Vector2
				{
					x = textureRect5.x / (float)width,
					y = (textureRect9.y + textureRect10.height) / (float)height2
				});
				list3.Add(new Vector2
				{
					x = (textureRect7.x + textureRect8.width) / (float)width2,
					y = (textureRect9.y + textureRect10.height) / (float)height2
				});
				list3.Add(new Vector2
				{
					x = (textureRect7.x + textureRect8.width) / (float)width2,
					y = textureRect6.y / (float)height
				});
				list3.Add(new Vector2
				{
					x = textureRect5.x / (float)width,
					y = (textureRect9.y + textureRect10.height) / (float)height2
				});
				list3.Add(new Vector2
				{
					x = textureRect5.x / (float)width,
					y = textureRect6.y / (float)height
				});
			}
			else
			{
				list3.Add(new Vector2
				{
					x = textureRect5.x / (float)width,
					y = textureRect6.y / (float)height
				});
				list3.Add(new Vector2
				{
					x = textureRect5.x / (float)width,
					y = (textureRect9.y + textureRect10.height) / (float)height2
				});
				list3.Add(new Vector2
				{
					x = (textureRect7.x + textureRect8.width) / (float)width2,
					y = (textureRect9.y + textureRect10.height) / (float)height2
				});
				list3.Add(new Vector2
				{
					x = (textureRect7.x + textureRect8.width) / (float)width2,
					y = textureRect6.y / (float)height
				});
			}
			Mesh mesh = new Mesh();
			mesh.SetVertices(list);
			mesh.SetTriangles(list2, 0);
			mesh.SetUVs(0, list3);
			mesh.RecalculateNormals();
			_instancedMesh = mesh;
			_meshFilter.mesh = _instancedMesh;
			if (Application.isPlaying)
			{
				Sprite sprite2 = _sprite;
				_material.mainTexture = sprite2.texture;
				MeshRenderer meshRenderer = _meshRenderer;
				List<Material> list4 = new List<Material>();
				list4.Add(_material);
				meshRenderer.SetSharedMaterials(list4);
			}
			else
			{
				_meshRenderer.material = _material;
				_meshRenderer.material.mainTexture = _sprite.texture;
			}
			_meshRenderer.sortingOrder = _sortingOrder;
		}

		private void ReleaseMesh()
		{
			if (_instancedMesh != null)
			{
				bool isPlaying = Application.isPlaying;
				Mesh instancedMesh = _instancedMesh;
				if (isPlaying)
				{
					Object.Destroy(instancedMesh);
				}
				else
				{
					Object.DestroyImmediate(instancedMesh);
				}
				_instancedMesh = null;
			}
			if (_meshFilter != null)
			{
				_meshFilter.mesh = null;
			}
		}
	}
}
