using CriWare;
using Fwk.Generic;
using UnityEngine;

namespace Fwk.Cri
{
	public sealed class CriWareConfig : SingletonBehaviour<CriWareConfig>
	{
		[SerializeField]
		private CriWareInitializer _initializer;

		public void Boot()
		{
			_initializer.Initialize();
		}
	}
}
