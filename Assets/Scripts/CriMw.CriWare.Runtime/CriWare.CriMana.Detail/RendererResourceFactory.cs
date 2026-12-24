using System;
using System.Collections.Generic;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public abstract class RendererResourceFactory : IDisposable
	{
		private static SortedList<int, RendererResourceFactory> factoryList = new SortedList<int, RendererResourceFactory>();

		private bool disposed;

		public static void RegisterFactory(RendererResourceFactory factory, int priority)
		{
			factoryList.Add(priority, factory);
		}

		public static void DisposeAllFactories()
		{
			foreach (KeyValuePair<int, RendererResourceFactory> factory in factoryList)
			{
				factory.Value.Dispose();
			}
			factoryList.Clear();
		}

		public static RendererResource DispatchAndCreate(int playerId, MovieInfo movieInfo, bool additive, Shader userShader)
		{
			RendererResource rendererResource;
			using (IEnumerator<KeyValuePair<int, RendererResourceFactory>> enumerator = factoryList.GetEnumerator())
			{
				while (true)
				{
					if (enumerator.MoveNext())
					{
						rendererResource = enumerator.Current.Value.CreateRendererResource(playerId, movieInfo, additive, userShader);
						if (rendererResource != null)
						{
							break;
						}
						continue;
					}
					rendererResource = null;
					goto end_IL_001c;
				}
				goto IL_00cb;
				end_IL_001c:;
			}
			Debug.LogError("[CRIWARE] unsupported movie.");
			rendererResource = null;
			IL_00cb:
			return rendererResource;
		}

		~RendererResourceFactory()
		{
			if (!disposed)
			{
				try
				{
					OnDisposeUnmanaged();
					disposed = true;
					return;
				}
				finally
				{
				}
			}
		}

		public void Dispose()
		{
			if (!disposed)
			{
				OnDisposeManaged();
				OnDisposeUnmanaged();
				disposed = true;
			}
			GC.SuppressFinalize(this);
		}

		protected abstract void OnDisposeManaged();

		protected abstract void OnDisposeUnmanaged();

		public abstract RendererResource CreateRendererResource(int playerId, MovieInfo movieInfo, bool additive, Shader userShader);
	}
}
