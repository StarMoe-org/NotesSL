using System;
using System.Collections.Generic;
using App.Master;
using Live2DAnimation;
using UnityEngine;

namespace App.Live.Background
{
	public class LiveBackgroundCharacter : MonoBehaviour, ILivePausable
	{
		[SerializeField]
		private LiveBackgroundCharacterAnchors _anchors;

		[SerializeField]
		private Vector3 _live2DCharacterPosition;

		[SerializeField]
		private float _live2DCharacterScale;

		[SerializeField]
		private int _live2DSortingOrder = 1;

		[SerializeField]
		private MeshRenderer _renderer;

		[SerializeField]
		private LiveBackgroundCharacterAnchorSettings _anchorSettings;

		[SerializeField]
		private Transform _cameraAnchor;

		private Live2DCharacterController _live2DCharacterController;

		private static readonly int _ColorID = Shader.PropertyToID("_BaseColor");

		private Color _currentColor;

		private MaterialPropertyBlock _materialPropertyBlock;

		public MeshRenderer Renderer => _renderer;

		public ICharacterCameraAnchors Anchors => _anchors;

		public Transform CameraAnchor => _cameraAnchor;

		public bool IsReady
		{
			get
			{
				Live2DCharacterController live2DCharacterController = _live2DCharacterController;
				if (live2DCharacterController != null)
				{
					return live2DCharacterController.IsInitialized;
				}
				return false;
			}
		}

		private MaterialPropertyBlock MaterialPropertyBlock
		{
			get
			{
				MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
				if (materialPropertyBlock == null)
				{
					materialPropertyBlock = (_materialPropertyBlock = new MaterialPropertyBlock());
				}
				return materialPropertyBlock;
			}
		}

		public void SetLive2D(Live2DCharacterController controller, bool usePhysics)
		{
			if (controller != null)
			{
				_live2DCharacterController = controller;
				controller.SetParent(transform);
				controller.SetLayer("LiveBackground");
				controller.SetLocalPosition(_live2DCharacterPosition);
				controller.SetLocalScale(_live2DCharacterScale);
				controller.SetSortingOrder(_live2DSortingOrder);
				controller.Show();
				controller.SetLoopMotion(flag: true);
				Transform headAnchor = controller.GetHeadAnchor();
				if (headAnchor != null)
				{
					headAnchor.SetParent(Renderer.transform, worldPositionStays: true);
					_anchors.SetFaceAnchor(headAnchor);
				}
				Transform stomachAnchor = controller.GetStomachAnchor();
				if (stomachAnchor != null)
				{
					stomachAnchor.SetParent(Renderer.transform, worldPositionStays: true);
					_anchors.SetBodyAnchor(stomachAnchor);
				}
				controller.SetPhysicsEnabled(usePhysics);
				MeshRenderer renderer = _renderer;
				int live2DSortingOrder = _live2DSortingOrder;
				renderer.sortingOrder = Live2DCharacterController.SortingOrderRate * live2DSortingOrder;
				_renderer.gameObject.SetActive(value: false);
				_currentColor = default;
			}
		}

		public void SetOption(MasterLiveCharacterOption option)
		{
			float scale;
			List<int> cameraPositionIndex;
			float y;
			float x2;
			if (option != null)
			{
				scale = option.Scale;
				Vector2 offset = option.Offset;
				cameraPositionIndex = option.CameraPositionIndex;
				float x = offset.x;
				y = offset.y;
				x2 = x;
			}
			else
			{
				x2 = _live2DCharacterPosition.x;
				y = _live2DCharacterPosition.y;
				scale = _live2DCharacterScale;
				cameraPositionIndex = null;
			}
			SetOption(scale, new Vector2
			{
				x = x2,
				y = y
			}, cameraPositionIndex);
		}

		public void SetOption(float scale, Vector2 offset, List<int> cameraPositionIndex)
		{
			Live2DCharacterController live2DCharacterController = _live2DCharacterController;
			_live2DCharacterScale = scale;
			_live2DCharacterPosition = new Vector3
			{
				x = offset.x,
				y = offset.y
			};
			live2DCharacterController.SetLocalPosition(new Vector3
			{
				x = offset.x,
				y = offset.y
			});
			_live2DCharacterController.SetLocalScale(_live2DCharacterScale);
			Transform[] array = new Transform[cameraPositionIndex.Count];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					int num3 = cameraPositionIndex[num];
					if (num3 < _anchorSettings.Anchors.Length)
					{
						LiveBackgroundCharacterAnchorSettings.TransformData transformData = _anchorSettings.Anchors[num3];
						if (transformData != null)
						{
							Transform transform = new GameObject("AdditionalAnchor").transform;
							transform.SetParent(base.transform, worldPositionStays: false);
							transform.SetLocalPositionAndRotation(transformData.Position, Quaternion.Euler(transformData.Rotation.x, transformData.Rotation.y, transformData.Rotation.z));
							transform.SetParent(Renderer.transform, worldPositionStays: true);
							transform.localScale = transformData.Scale;
							if (!(transform is Transform))
							{
								throw new ArrayTypeMismatchException();
							}
							array[(nint)num2] = transform;
						}
					}
					if (num2 + 1L >= array.Length)
					{
						break;
					}
					num++;
					num2++;
				}
				_anchors.SetAdditionalAnchor(array);
			}
			else
			{
				_anchors.SetAdditionalAnchor(array);
			}
		}

		public void SetAmbientColor(Color color)
		{
			float r = _currentColor.r;
			float g = _currentColor.g;
			float b = _currentColor.b;
			float a = _currentColor.a;
			if (!((a - color.a) * (a - color.a) + ((b - color.b) * (b - color.b) + ((r - color.r) * (r - color.r) + (g - color.g) * (g - color.g))) < 9.9999994E-11f))
			{
				MeshRenderer renderer = _renderer;
				_currentColor = color;
				renderer.GetPropertyBlock(MaterialPropertyBlock);
				_materialPropertyBlock.SetColor(_ColorID, color);
				_renderer.SetPropertyBlock(_materialPropertyBlock);
			}
		}

		public void ForceUpdateNow()
		{
			_live2DCharacterController?.ForceUpdateNow();
		}

		public void Pause()
		{
			_live2DCharacterController?.Pause();
		}

		public void Resume()
		{
			_live2DCharacterController?.Resume();
		}

		public void SetInScreen(bool isInScreen)
		{
			_live2DCharacterController.SetIgnoreAllUpdate(!isInScreen);
		}
	}
}
