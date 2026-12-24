using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace CriWare.CriMana.Detail
{
	public static class AutoResisterRendererResourceFactories
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		[Preserve]
		[RendererResourceFactoryPriority(7000)]
		public class RendererResourceFactoryAndroidH264Rgb : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				if (movieInfo.codecType == CodecType.H264)
				{
					bool flag = CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID();
					if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan)
					{
						return null;
					}
					if (flag)
					{
						return null;
					}
					return new RendererResourceAndroidH264Rgb(playerId, movieInfo, additive, userShader);
				}
				GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
				return null;
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[Preserve]
		[RendererResourceFactoryPriority(5050)]
		public class RendererResourceFactoryAndroidSofdecPrimeYuv : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				CodecType codecType = movieInfo.codecType;
				if ((uint)codecType > 10u || (((((uint)(1 << (int)codecType) >> 1) & 1) << 1) | ((((uint)(1 << (int)codecType) >> 9) & 3) << 9)) == 0)
				{
					bool flag = CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID();
				}
				return null;
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[Preserve]
		[RendererResourceFactoryPriority(5060)]
		public class RendererResourceFactoryAndroidSofdecPrimeYuvLegacyGles2 : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				if (!CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID())
				{
					return null;
				}
				if (movieInfo.codecType == CodecType.H264)
				{
					return new RendererResourceAndroidSofdecPrimeYuvLegacyGles2(playerId, movieInfo, additive, userShader);
				}
				return null;
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

#endif
		[Preserve]
		[RendererResourceFactoryPriority(10000)]
		public class RendererResourceFactorySofdecPrimeYuvRawData : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
			{
				CodecType codecType = movieInfo.codecType;
				if ((uint)codecType > 10u)
				{
					return null;
				}
				if ((((((uint)(1 << (int)codecType) >> 1) & 1) << 1) | ((((uint)(1 << (int)codecType) >> 9) & 3) << 9)) == 0)
				{
					return null;
				}
				return new RendererResourceSofdecPrimeYuvRawData(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		public static void InvokeAutoRegister()
		{
			Type[] nestedTypes = typeof(AutoResisterRendererResourceFactories).GetNestedTypes(BindingFlags.Public);
			if (nestedTypes.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				Type type = nestedTypes[(nint)num];
				string name;
				string text;
				string text2;
				if (type.IsSubclassOf(typeof(RendererResourceFactory)))
				{
					Attribute customAttribute = Attribute.GetCustomAttribute(type, typeof(RendererResourceFactoryPriorityAttribute));
					RendererResourceFactoryPriorityAttribute rendererResourceFactoryPriorityAttribute = customAttribute as RendererResourceFactoryPriorityAttribute;
					if (customAttribute != null)
					{
						if (!(customAttribute is RendererResourceFactoryPriorityAttribute))
						{
							throw new InvalidCastException();
						}
						object obj = Activator.CreateInstance(type);
						int priority = rendererResourceFactoryPriorityAttribute.priority;
						RendererResourceFactory factory = obj as RendererResourceFactory;
						if (obj != null)
						{
							bool flag = obj is RendererResourceFactory;
							if (!flag)
							{
								throw new InvalidCastException();
							}
							if (!flag)
							{
								throw new InvalidCastException();
							}
						}
						RendererResourceFactory.RegisterFactory(factory, priority);
						goto IL_022e;
					}
					name = type.Name;
					text = ")";
					text2 = "[CRIWARE] internal logic error. need priority attribute. (";
				}
				else
				{
					name = type.Name;
					text = " is required to be a subclass of RendererResourceFactory.";
					text2 = "[CRIWARE] internal logic error. ";
				}
				Debug.LogError(text2 + name + text);
				IL_022e:
				if (num2 + 1 >= nestedTypes.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
