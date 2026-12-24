using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace Fwk.UI
{
	public class UIScreenSizeWatcher : MonoBehaviour
	{
		private int _screenWidth = -1;

		private int _screenHeight = -1;

		public event Action OnChanged;

		private void Update()
		{
			DetectChanges();
		}

		private void DetectChanges()
		{
			int width = Screen.width;
			int height = Screen.height;
			if (_screenWidth != width || _screenHeight != height)
			{
				Action action = this.OnChanged;
				_screenWidth = width;
				_screenHeight = height;
				action?.Invoke();
			}
		}
	}
}
