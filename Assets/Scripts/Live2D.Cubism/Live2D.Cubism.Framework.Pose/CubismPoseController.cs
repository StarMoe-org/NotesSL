using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Pose
{
	public sealed class CubismPoseController : MonoBehaviour, ICubismUpdatable
	{
		[SerializeField]
		public int defaultPoseIndex;

		private CubismModel _model;

		private CubismPoseData[][] _poseData;

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismPoseController;

		public void Refresh()
		{
			_model = this.FindCubismModel();
			if (_model == null)
			{
				return;
			}
			CubismPosePart[] componentsMany = _model.Parts.GetComponentsMany<CubismPosePart>();
			if (componentsMany.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CubismPosePart cubismPosePart = componentsMany[(nint)num];
					int groupIndex = cubismPosePart.GroupIndex;
					int partIndex = cubismPosePart.PartIndex;
					CubismPoseData[][] array = _poseData;
					while (true)
					{
						if (array != null)
						{
							if (groupIndex >= array.Length)
							{
								array = null;
								continue;
							}
							break;
						}
						Array.Resize(ref _poseData, groupIndex + 1);
						array = _poseData;
						break;
					}
					CubismPoseData[] array2 = array[groupIndex];
					if (array2 == null || partIndex >= array2.Length)
					{
						Array.Resize(ref array[groupIndex], partIndex + 1);
						array = _poseData;
					}
					CubismPoseData[] array3 = array[groupIndex];
					if (array3 == null)
					{
						throw new NullReferenceException();
					}
					if ((uint)num2 >= (uint)componentsMany.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if ((uint)partIndex >= (uint)array3.Length)
					{
						throw new IndexOutOfRangeException();
					}
					CubismPosePart posePart = componentsMany[(nint)num];
					array3[partIndex].PosePart = posePart;
					CubismPoseData[] array4 = _poseData[groupIndex];
					if (array4 == null)
					{
						throw new NullReferenceException();
					}
					CubismPart component = componentsMany[(nint)num].GetComponent<CubismPart>();
					array4[partIndex].Part = component;
					int num3 = defaultPoseIndex;
					int num4 = num3 & ~((int)((uint)num3 >> 31 << 31) >> 31);
					CubismPoseData[][] poseData = _poseData;
					defaultPoseIndex = num4;
					if (partIndex != num4)
					{
						poseData[groupIndex][partIndex].Part.Opacity = 0f;
					}
					CubismPoseData[] array5 = poseData[groupIndex];
					CubismPart part = array5[partIndex].Part;
					int num5 = componentsMany.Length;
					float opacity = part.Opacity;
					array5[partIndex].Opacity = opacity;
					string[] link = componentsMany[(nint)num].Link;
					if (link != null)
					{
						int num6 = link.Length;
						if (num6 != 0)
						{
							CubismPart[] linkParts = new CubismPart[num6];
							array5[partIndex].LinkParts = linkParts;
							num5 = componentsMany.Length;
							long num7 = 4L;
							while (true)
							{
								string[] link2 = componentsMany[(nint)num].Link;
								int num8 = link2.Length;
								if (num7 + -4L >= num8)
								{
									break;
								}
								if ((uint)(num7 + -4L) >= (uint)num8)
								{
									throw new IndexOutOfRangeException();
								}
								CubismPoseData[] array6 = _poseData[groupIndex];
								if ((uint)partIndex >= (uint)array6.Length)
								{
									throw new IndexOutOfRangeException();
								}
								CubismModel model = _model;
								if (model is null)
								{
									throw new NullReferenceException();
								}
								string id = link2[(nint)(num7 + -4L)];
								array6[partIndex].LinkParts[(nint)(num7 + -4L)] = model.Parts.FindById(id);
								num5 = componentsMany.Length;
								if ((uint)num2 < (uint)num5)
								{
									num7++;
									continue;
								}
								throw new IndexOutOfRangeException();
							}
						}
					}
					if (num2 + 1 >= num5)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				HasUpdateController = GetComponent<CubismUpdateController>() != null;
			}
			else
			{
				HasUpdateController = GetComponent<CubismUpdateController>() != null;
			}
		}

		private void DoFade()
		{
			CubismPoseData[][] poseData = _poseData;
			int num = poseData.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (num2 == num)
				{
					throw new IndexOutOfRangeException();
				}
				CubismPoseData[] array = poseData[(nint)num3];
				int num4 = array.Length;
				int num5 = 0;
				long num6 = 0L;
				float opacity;
				while (true)
				{
					if ((num4 & ~((int)((uint)num4 >> 31 << 31) >> 31)) == num5)
					{
						return;
					}
					if (num4 == num5)
					{
						throw new IndexOutOfRangeException();
					}
					opacity = array[(nint)num6].Part.Opacity;
					if (opacity > array[(nint)num6].Opacity)
					{
						break;
					}
					if ((uint)num2 < (uint)num)
					{
						num5++;
						num6++;
						continue;
					}
					throw new IndexOutOfRangeException();
				}
				if (num4 >= 1)
				{
					long num7 = 0L;
					while (true)
					{
						if (num6 != num7)
						{
							float num8 = -0.15f / (1f - opacity) + 1f;
							CubismPart part = array[(nint)num7].Part;
							float opacity2 = part.Opacity;
							if ((1f - opacity) * (1f - opacity2) > 0.15f && opacity2 > num8)
							{
								part.Opacity = num8;
							}
						}
						if ((uint)num4 == num7 + 1L)
						{
							break;
						}
						num7++;
					}
				}
				if (num2 + 1 == (num & ~((int)((uint)num >> 31 << 31) >> 31)))
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		private void CopyPartOpacities()
		{
			CubismPoseData[][] poseData = _poseData;
			if (poseData.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				long num3 = 0L;
				int num4;
				while (true)
				{
					num4 = poseData.Length;
					CubismPoseData[] array = poseData[(nint)num];
					if (num3 >= array.Length)
					{
						break;
					}
					CubismPart[] linkParts = array[(nint)num3].LinkParts;
					if (linkParts != null)
					{
						CubismPart part = array[(nint)num3].Part;
						if (part is null)
						{
							throw new NullReferenceException();
						}
						if (linkParts.Length >= 1)
						{
							float opacity = part.Opacity;
							long num5 = 0L;
							while (true)
							{
								CubismPart cubismPart = linkParts[(nint)num5];
								if (cubismPart != null)
								{
									cubismPart.Opacity = opacity;
								}
								if (num5 + 1L >= linkParts.Length)
								{
									break;
								}
								num5++;
							}
							poseData = _poseData;
						}
					}
					num3++;
				}
				if (num2 + 1 >= num4)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void SavePartOpacities()
		{
			CubismPoseData[][] poseData = _poseData;
			int num = poseData.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (num2 == num)
				{
					throw new IndexOutOfRangeException();
				}
				CubismPoseData[] array = poseData[(nint)num3];
				int num4 = array.Length;
				int num5 = 0;
				long num6 = 0L;
				while ((num4 & ~((int)((uint)num4 >> 31 << 31) >> 31)) != num5)
				{
					if (num4 == num5)
					{
						throw new IndexOutOfRangeException();
					}
					float opacity = array[(nint)num6].Part.Opacity;
					array[(nint)num6].Opacity = opacity;
					if ((uint)num2 < (uint)num)
					{
						num6 = (uint)(num5 + 1);
						num5++;
						continue;
					}
					throw new IndexOutOfRangeException();
				}
				if (num2 + 1 == (num & ~((int)((uint)num >> 31 << 31) >> 31)))
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public void OnLateUpdate()
		{
			if (enabled && !(_model == null) && _poseData != null)
			{
				DoFade();
				CopyPartOpacities();
				SavePartOpacities();
			}
		}

		private void OnEnable()
		{
			Refresh();
		}
	}
}
