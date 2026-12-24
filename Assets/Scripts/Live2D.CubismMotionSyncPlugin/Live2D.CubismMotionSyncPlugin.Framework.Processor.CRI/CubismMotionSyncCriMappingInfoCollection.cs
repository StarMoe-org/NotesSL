using System;
using System.Runtime.InteropServices;
using System.Text;
using Live2D.Cubism.Core.Unmanaged;
using Live2D.CubismMotionSyncPlugin.Plugins;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public class CubismMotionSyncCriMappingInfoCollection
	{
		public IntPtr Address { get; private set; }

		public int Length => MappingInfoArray?.Length ?? 0;

		private CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] MappingInfoArray { get; set; }

		public unsafe void Create(CubismMotionSyncData.SerializableSetting setting)
		{
			MappingInfoArray = new CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[setting.Mappings.Length];
			CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array = MappingInfoArray;
			if (array == null)
			{
				throw new NullReferenceException();
			}
			int num = Marshal.SizeOf(typeof(CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo));
			int num2 = array.Length;
			Encoding encoding = Encoding.GetEncoding("UTF-8");
			CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array2 = MappingInfoArray;
			int num3 = 0;
			long num4 = 0L;
			while (true)
			{
				int num5 = array2.Length;
				if (num3 >= num5)
				{
					break;
				}
				if ((uint)num3 >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				array2[(nint)num4] = default;
				IntPtr intPtr = Marshal.StringToHGlobalAnsi(setting.Mappings[(nint)num4].AudioParameterId);
				CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array3 = MappingInfoArray;
				if (array3 == null)
				{
					throw new NullReferenceException();
				}
				void* audioParameterId = (void*)intPtr;
				array3[(nint)num4].AudioParameterId = (char*)audioParameterId;
				long num6 = 0L;
				int num7 = 0;
				int num11;
				while (true)
				{
					CubismMotionSyncData.SerializableTarget[] targets = setting.Mappings[(nint)num4].Targets;
					if (num6 >= targets.Length)
					{
						CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array4 = MappingInfoArray;
						if (array4 == null)
						{
							throw new NullReferenceException();
						}
						void* modelParameterIds = (void*)CubismUnmanagedMemory.Allocate(num7, 16);
						array4[(nint)num4].ModelParameterIds = (char**)modelParameterIds;
						long num8 = 0L;
						while (true)
						{
							CubismMotionSyncData.SerializableTarget[] targets2 = setting.Mappings[(nint)num4].Targets;
							if (num8 >= targets2.Length)
							{
								break;
							}
							IntPtr intPtr2 = ((targets2[(nint)num8].Parameter != null) ? Marshal.StringToHGlobalAnsi(setting.Mappings[(nint)num4].Targets[(nint)num8].Parameter.Id) : ((IntPtr)(nint)0));
							*(void**)((byte*)MappingInfoArray[(nint)num4].ModelParameterIds + num8 * 8L) = (void*)intPtr2;
							if ((uint)num3 >= (uint)setting.Mappings.Length)
							{
								throw new IndexOutOfRangeException();
							}
							num8++;
						}
						int num9 = Marshal.SizeOf(typeof(float));
						CubismMotionSyncData.SerializableTarget[] targets3 = setting.Mappings[(nint)num4].Targets;
						CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array5 = MappingInfoArray;
						if (array5 == null)
						{
							throw new NullReferenceException();
						}
						void* modelParameterValues = (void*)CubismUnmanagedMemory.Allocate(num9 * targets3.Length, 16);
						array5[(nint)num4].ModelParameterValues = (float*)modelParameterValues;
						long num10 = 0L;
						while (true)
						{
							CubismMotionSyncData.SerializableTarget[] targets4 = setting.Mappings[(nint)num4].Targets;
							num11 = targets4.Length;
							if (num10 >= num11)
							{
								break;
							}
							float num12 = ((targets4[(nint)num10].Parameter != null) ? setting.Mappings[(nint)num4].Targets[(nint)num10].Value : 0f);
							*(float*)((byte*)MappingInfoArray[(nint)num4].ModelParameterValues + num10 * 4L) = num12;
							if ((uint)num3 >= (uint)setting.Mappings.Length)
							{
								throw new IndexOutOfRangeException();
							}
							num10++;
						}
						break;
					}
					int num13 = ((targets[(nint)num6].Parameter != null) ? encoding.GetByteCount(setting.Mappings[(nint)num4].Targets[(nint)num6].Parameter.Id) : 0);
					if ((uint)num3 >= (uint)setting.Mappings.Length)
					{
						throw new IndexOutOfRangeException();
					}
					num6++;
					num7 = num13 + num7;
					continue;
				}
				CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array6 = MappingInfoArray;
				array6[(nint)num4].ModelParameterCount = (uint)num11;
				float scale = setting.AudioParameters[(nint)num4].Scale;
				array6[(nint)num4].Scale = scale;
				int enabled = Convert.ToInt32(setting.AudioParameters[(nint)num4].Enabled);
				array6[(nint)num4].Enabled = enabled;
				array2 = MappingInfoArray;
				num4 = (uint)(num3 + 1);
				num3++;
			}
			IntPtr intPtr3 = CubismUnmanagedMemory.Allocate(num * num2, 16);
			CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array7 = MappingInfoArray;
			long num14 = 0L;
			IntPtr intPtr4 = intPtr3;
			while (true)
			{
				int num15 = array7.Length;
				if (num14 >= num15)
				{
					break;
				}
				if ((uint)num14 >= (uint)num15)
				{
					throw new IndexOutOfRangeException();
				}
				Marshal.StructureToPtr(array7[(nint)num14], intPtr4, false);
				long num16 = (long)intPtr4;
				CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array8 = MappingInfoArray;
				if ((uint)num14 >= (uint)array8.Length)
				{
					throw new IndexOutOfRangeException();
				}
				intPtr4 = (IntPtr)(num16 + Marshal.SizeOf(array8[(nint)num14]));
				array7 = MappingInfoArray;
				num14++;
			}
			Address = intPtr3;
		}

		public unsafe void Delete()
		{
			CubismMotionSyncEngine_CRI.csmMotionSync_MappingInfo[] array = MappingInfoArray;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new IndexOutOfRangeException();
					}
					CubismUnmanagedMemory.Deallocate((IntPtr)array[(nint)num2].AudioParameterId);
					CubismUnmanagedMemory.Deallocate((IntPtr)MappingInfoArray[(nint)num2].ModelParameterIds);
					CubismUnmanagedMemory.Deallocate((IntPtr)MappingInfoArray[(nint)num2].ModelParameterValues);
					array = MappingInfoArray;
					int num4 = array.Length;
					array[(nint)num2].AudioParameterId = null;
					array[(nint)num2].ModelParameterIds = null;
					array[(nint)num2].ModelParameterValues = null;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			CubismUnmanagedMemory.Deallocate(Address);
			Address = (nint)0;
			MappingInfoArray = null;
		}
	}
}
