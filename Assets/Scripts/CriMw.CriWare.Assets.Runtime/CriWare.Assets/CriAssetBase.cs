using System;
using UnityEngine;

namespace CriWare.Assets
{
	public abstract class CriAssetBase : ScriptableObject
	{
		[SerializeReference]
		internal ICriAssetImpl implementation;

		public virtual ICriAssetImpl Implementation => implementation;

		public string FilePath
		{
			get
			{
				if (Implementation is ICriFileAssetImpl)
				{
					ICriAssetImpl criAssetImpl = Implementation;
					if (!(criAssetImpl is ICriFileAssetImpl))
					{
						throw new NullReferenceException();
					}
					return (criAssetImpl as ICriFileAssetImpl).Path;
				}
				return null;
			}
		}

		public byte[] Data
		{
			get
			{
				if (Implementation is ICriMemoryAssetImpl)
				{
					ICriAssetImpl criAssetImpl = Implementation;
					if (!(criAssetImpl is ICriMemoryAssetImpl))
					{
						throw new NullReferenceException();
					}
					return (criAssetImpl as ICriMemoryAssetImpl).Data;
				}
				return null;
			}
		}

		private void OnEnable()
		{
			Implementation?.OnEnable();
		}

		private void OnDisable()
		{
			Implementation?.OnDisable();
		}
	}
}
