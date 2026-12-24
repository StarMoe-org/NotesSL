using System;
using System.Collections;
using UnityEngine;

namespace CriWare
{
	public class CriFsRequest : CriDisposable
	{
		public bool isDone { get; private set; }

		public bool isDisposed { get; protected set; }

		public override void Dispose()
		{
			if (!isDisposed)
			{
				Dispose(disposing: true);
				isDisposed = true;
				GC.SuppressFinalize(this);
			}
		}

		protected virtual void Dispose(bool disposing)
		{
		}

		public virtual void Update()
		{
		}

		~CriFsRequest()
		{
			if (!isDisposed)
			{
				try
				{
					Dispose(disposing: false);
					isDisposed = true;
					return;
				}
				finally
				{
				}
			}
		}
	}
}
