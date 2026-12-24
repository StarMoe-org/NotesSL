using System;
using System.Collections.Generic;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking
{
	[ExecuteInEditMode]
	[CubismDontMoveOnReimport]
	public sealed class CubismMaskController : MonoBehaviour, ICubismMaskTextureCommandSource, ICubismMaskCommandSource, ICubismUpdatable
	{
		private struct MasksMaskedsPair
		{
			public CubismRenderer[] Masks;

			public List<CubismRenderer> Maskeds;
		}

		private class MasksMaskedsPairs
		{
			public List<MasksMaskedsPair> Entries = new List<MasksMaskedsPair>();

			public void Add(CubismDrawable masked, CubismDrawable[] masks)
			{
				List<MasksMaskedsPair> entries = Entries;
				for (int num = 0; num < entries.Count; num++)
				{
					if (entries[num].Masks.Length == masks.Length)
					{
						List<MasksMaskedsPair> entries2 = Entries;
						int num2 = 0;
						long num3 = 0L;
						while (true)
						{
							int num4 = entries2[num].Masks.Length;
							List<MasksMaskedsPair> entries3 = Entries;
							if (num2 < num4)
							{
								MasksMaskedsPair masksMaskedsPair = entries3[num];
								if ((uint)num2 >= (uint)masksMaskedsPair.Masks.Length)
								{
									throw new IndexOutOfRangeException();
								}
								CubismDrawable cubismDrawable = masks[(nint)num3];
								if (cubismDrawable is null)
								{
									throw new NullReferenceException();
								}
								if (masksMaskedsPair.Masks[(nint)num3] != cubismDrawable.GetComponent<CubismRenderer>())
								{
									break;
								}
								entries2 = Entries;
								num3 = (uint)(num2 + 1);
								num2++;
								continue;
							}
							MasksMaskedsPair masksMaskedsPair2 = entries3[num];
							CubismRenderer component = masked.GetComponent<CubismRenderer>();
							masksMaskedsPair2.Maskeds.Add(component);
							return;
						}
					}
					entries = Entries;
				}
				CubismRenderer[] array = new CubismRenderer[masks.Length];
				int num5 = masks.Length;
				if (num5 >= 1)
				{
					int num6 = 0;
					long num7 = 0L;
					long num8 = 0L;
					while (true)
					{
						if ((uint)num6 >= (uint)num5)
						{
							throw new IndexOutOfRangeException();
						}
						CubismRenderer component2 = masks[(nint)num7].GetComponent<CubismRenderer>();
						if ((uint)num6 >= (uint)array.Length)
						{
							throw new IndexOutOfRangeException();
						}
						array[(nint)num8] = component2;
						num5 = masks.Length;
						if (num6 + 1 >= num5)
						{
							break;
						}
						num6++;
						num7++;
						num8++;
					}
				}
				List<MasksMaskedsPair> entries4 = Entries;
				List<CubismRenderer> list = new List<CubismRenderer>();
				list.Add(masked.GetComponent<CubismRenderer>());
				entries4.Add(new MasksMaskedsPair
				{
					Masks = array,
					Maskeds = list
				});
			}
		}

		[SerializeField]
		private int _maskTextureSize = 1024;

		private CubismMaskTexture _maskTexture;

		private bool _ownsMaskTexture;

		public CubismMaskTexture MaskTexture
		{
			get
			{
				if (_maskTexture == null)
				{
					if (Application.isPlaying)
					{
						_maskTexture = ScriptableObject.CreateInstance<CubismMaskTexture>();
						_maskTexture.Size = _maskTextureSize;
						_ownsMaskTexture = true;
					}
					else
					{
						_maskTexture = CubismMaskTexture.GlobalMaskTexture;
					}
				}
				return _maskTexture;
			}
			set
			{
				if (!(value == _maskTexture))
				{
					_maskTexture = value;
					CubismMaskTexture maskTexture = _maskTexture;
					_ownsMaskTexture = false;
					maskTexture.Size = _maskTextureSize;
					OnDisable();
					OnEnable();
				}
			}
		}

		private CubismMaskMaskedJunction[] Junctions { get; set; }

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismMaskController;

		public int CountOfCommandBuffers => MaskTexture.RenderTextureCount;

		public bool IsManualUpdate { get; set; }

		private void ForceRevive()
		{
			CubismDrawable[] drawables = this.FindCubismModel().Drawables;
			MasksMaskedsPairs masksMaskedsPairs = new MasksMaskedsPairs();
			if (drawables.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					if (drawables[(nint)num].IsMasked)
					{
						CubismDrawable[] array = Array.FindAll(drawables[(nint)num].Masks, (CubismDrawable mask) => mask != null);
						if (array.Length != 0)
						{
							if ((uint)num2 >= (uint)drawables.Length)
							{
								throw new IndexOutOfRangeException();
							}
							if (masksMaskedsPairs == null)
							{
								throw new NullReferenceException();
							}
							masksMaskedsPairs.Add(drawables[(nint)num], array);
						}
					}
					if (num2 + 1 >= drawables.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			Junctions = new CubismMaskMaskedJunction[masksMaskedsPairs.Entries.Count];
			CubismMaskMaskedJunction[] array2 = Junctions;
			long num3 = 0L;
			int num4 = 0;
			while (num3 < array2.Length)
			{
				CubismMaskRenderer[] array3 = new CubismMaskRenderer[masksMaskedsPairs.Entries[num4].Masks.Length];
				if (array3.Length >= 1)
				{
					int num5 = 0;
					long num6 = 0L;
					while (true)
					{
						CubismMaskRenderer cubismMaskRenderer = new CubismMaskRenderer();
						MasksMaskedsPair masksMaskedsPair = masksMaskedsPairs.Entries[num4];
						if ((uint)num5 >= (uint)masksMaskedsPair.Masks.Length)
						{
							throw new IndexOutOfRangeException();
						}
						CubismMaskRenderer cubismMaskRenderer2 = cubismMaskRenderer.SetMainRenderer(masksMaskedsPair.Masks[(nint)num6]);
						if ((uint)num5 >= (uint)array3.Length)
						{
							throw new IndexOutOfRangeException();
						}
						array3[(nint)num6] = cubismMaskRenderer;
						MasksMaskedsPair masksMaskedsPair2 = masksMaskedsPairs.Entries[num4];
						if ((uint)num5 >= (uint)masksMaskedsPair2.Masks.Length)
						{
							throw new IndexOutOfRangeException();
						}
						CubismRenderer cubismRenderer = masksMaskedsPair2.Masks[(nint)num6];
						int num7 = array3.Length;
						cubismRenderer.IsMaskSource = true;
						if (num5 + 1 >= num7)
						{
							break;
						}
						num5++;
						num6++;
					}
				}
				CubismMaskMaskedJunction[] array4 = Junctions;
				CubismMaskMaskedJunction cubismMaskMaskedJunction = new CubismMaskMaskedJunction();
				cubismMaskMaskedJunction.SetMasks(array3);
				cubismMaskMaskedJunction.SetMaskeds(masksMaskedsPairs.Entries[num4].Maskeds.ToArray());
				cubismMaskMaskedJunction.SetMaskTexture(MaskTexture);
				array4[(nint)num3] = cubismMaskMaskedJunction;
				array2 = Junctions;
				num3++;
				num4++;
			}
		}

		public void OnLateUpdate()
		{
			if (enabled && Junctions != null && !IsManualUpdate)
			{
				if (MaskTexture != null)
				{
					MaskTexture.ShouldUpdateThisFrame = true;
				}
				CubismMaskMaskedJunction[] array = Junctions;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].Update();
					array = Junctions;
					num++;
					num2++;
				}
			}
		}

		private void OnEnable()
		{
			if (!(MaskTexture == null))
			{
				MaskTexture.AddSource(this);
				HasUpdateController = GetComponent<CubismUpdateController>() != null;
			}
		}

		private void OnDisable()
		{
			if (!(MaskTexture == null))
			{
				MaskTexture.RemoveSource(this);
			}
		}

		private void OnDestroy()
		{
			if (Application.isPlaying && !(_maskTexture == null))
			{
				if (_ownsMaskTexture)
				{
					_maskTexture.DeleteRenderTexture();
					UnityEngine.Object.Destroy(_maskTexture);
					_ownsMaskTexture = false;
				}
				_maskTexture = null;
			}
		}

		int ICubismMaskTextureCommandSource.GetNecessaryTileCount()
		{
			CubismMaskMaskedJunction[] array = Junctions;
			if (array == null)
			{
				ForceRevive();
				array = Junctions;
			}
			return array.Length;
		}

		void ICubismMaskTextureCommandSource.SetTiles(CubismMaskTile[] value)
		{
			CubismMaskMaskedJunction[] array = Junctions;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new IndexOutOfRangeException();
				}
				if ((uint)num >= (uint)value.Length)
				{
					throw new IndexOutOfRangeException();
				}
				CubismMaskMaskedJunction cubismMaskMaskedJunction = array[(nint)num2];
				if (cubismMaskMaskedJunction == null)
				{
					break;
				}
				cubismMaskMaskedJunction.SetMaskTile(value[(nint)num2]);
				array = Junctions;
				num++;
				num2++;
			}
			throw new NullReferenceException();
		}

		void ICubismMaskCommandSource.AddToCommandBuffer(CommandBuffer buffer, bool isUsingMultipleBuffer, int bufferIndex)
		{
			CubismMaskMaskedJunction[] array = Junctions;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].AddToCommandBuffer(buffer, isUsingMultipleBuffer, bufferIndex);
				array = Junctions;
				num++;
				num2++;
			}
		}

		public void RegisterExternalMaskTexture(CubismMaskTexture maskTexture)
		{
			_maskTexture.RemoveSource(this);
			if (_ownsMaskTexture)
			{
				_maskTexture.DeleteRenderTexture();
				UnityEngine.Object.Destroy(_maskTexture);
			}
			_maskTexture = maskTexture;
			_ownsMaskTexture = false;
			maskTexture.AddSource(this);
			ForceRevive();
			maskTexture.SetTileManually(Junctions.Length);
		}

		public void RenderMaskManually(CommandBuffer commandBuffer)
		{
			CubismMaskTexture maskTexture = MaskTexture;
			if (!(maskTexture == null))
			{
				CubismMaskMaskedJunction[] array = Junctions;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].Update();
					array = Junctions;
					num++;
					num2++;
				}
				commandBuffer.Clear();
				maskTexture.RenderManually(commandBuffer, this, 0, Junctions.Length);
			}
		}
	}
}
