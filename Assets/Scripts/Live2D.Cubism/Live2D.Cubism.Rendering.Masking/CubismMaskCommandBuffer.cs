using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking
{
	[ExecuteInEditMode]
	public sealed class CubismMaskCommandBuffer : MonoBehaviour
	{
		private static List<ICubismMaskCommandSource> Sources { get; set; }

		private static CommandBuffer Buffer { get; set; }

		private static CommandBuffer[] Buffers { get; set; }

		private static bool ContainsSources
		{
			get
			{
				List<ICubismMaskCommandSource> list = Sources;
				if (list != null)
				{
					return list.Count > 0;
				}
				return false;
			}
		}

		private static void Initialize()
		{
			if (Sources == null)
			{
				Sources = new List<ICubismMaskCommandSource>();
			}
			if (Buffer == null)
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				commandBuffer.name = "cubism_MaskCommandBuffer";
				Buffer = commandBuffer;
			}
			if (Buffers == null)
			{
				Buffers = new CommandBuffer[0];
			}
			if (!(GameObject.Find("cubism_MaskCommandBuffer") == null))
			{
				return;
			}
			GameObject gameObject = new GameObject("cubism_MaskCommandBuffer");
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			if (Application.isEditor)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
			}
			else
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			gameObject.AddComponent<CubismMaskCommandBuffer>();
		}

		internal static void AddSource(ICubismMaskCommandSource source)
		{
			Initialize();
			if (Sources.Contains(source))
			{
				return;
			}
			Sources.Add(source);
			if (source.CountOfCommandBuffers <= Buffers.Length)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				CommandBuffer[] array = Buffers;
				if (num >= array.Length)
				{
					break;
				}
				array[(nint)num2].Clear();
				num2 = (uint)(num + 1);
				num++;
			}
			Buffers = new CommandBuffer[source.CountOfCommandBuffers];
			int num3 = 0;
			long num4 = 0L;
			while (true)
			{
				CommandBuffer[] array2 = Buffers;
				if (num3 >= array2.Length)
				{
					return;
				}
				CommandBuffer commandBuffer = new CommandBuffer();
				commandBuffer.name = "cubism_MaskCommandBuffer" + num3;
				object obj = commandBuffer;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					break;
				}
				array2[(nint)num4] = commandBuffer;
				num4 = (uint)(num3 + 1);
				num3++;
			}
			throw new ArrayTypeMismatchException();
		}

		internal static void RemoveSource(ICubismMaskCommandSource source)
		{
			Initialize();
			Sources.RemoveAll((ICubismMaskCommandSource s) => source == s);
		}

		private static void RefreshCommandBuffer()
		{
			Buffer.Clear();
			int num = 0;
			while (true)
			{
				List<ICubismMaskCommandSource> list = Sources;
				if (num >= list.Count)
				{
					break;
				}
				if (ShouldUpdateSource(list[num]))
				{
					Sources[num].AddToCommandBuffer(Buffer, isUsingMultipleBuffer: false, -1);
				}
				num++;
			}
		}

		private static bool ShouldUpdateSource(ICubismMaskCommandSource source)
		{
			if (source != null && source is CubismMaskTexture)
			{
				return (source as CubismMaskTexture).ShouldUpdateThisFrame;
			}
			return true;
		}

		private static void RefreshCommandBuffers()
		{
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				CommandBuffer[] array = Buffers;
				if (num >= array.Length)
				{
					break;
				}
				array[(nint)num2].Clear();
				int num3 = 0;
				while (true)
				{
					List<ICubismMaskCommandSource> list = Sources;
					if (num3 >= list.Count)
					{
						break;
					}
					if (ShouldUpdateSource(list[num3]))
					{
						ICubismMaskCommandSource cubismMaskCommandSource = Sources[num3];
						CommandBuffer[] array2 = Buffers;
						if ((uint)num >= (uint)array2.Length)
						{
							throw new IndexOutOfRangeException();
						}
						if (cubismMaskCommandSource == null)
						{
							throw new NullReferenceException();
						}
						cubismMaskCommandSource.AddToCommandBuffer(array2[(nint)num2], isUsingMultipleBuffer: true, num);
					}
					num3++;
				}
				Graphics.ExecuteCommandBuffer(Buffers[(nint)num2]);
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private void LateUpdate()
		{
			if (!ContainsSources)
			{
				return;
			}
			RefreshCommandBuffer();
			Graphics.ExecuteCommandBuffer(Buffer);
			RefreshCommandBuffers();
			int num = 0;
			while (true)
			{
				List<ICubismMaskCommandSource> list = Sources;
				if (num >= list.Count)
				{
					break;
				}
				ICubismMaskCommandSource cubismMaskCommandSource = list[num];
				if (cubismMaskCommandSource != null && cubismMaskCommandSource is CubismMaskTexture)
				{
					(cubismMaskCommandSource as CubismMaskTexture).ShouldUpdateThisFrame = false;
				}
				num++;
			}
		}
	}
}
