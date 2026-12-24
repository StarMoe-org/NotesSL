using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.UI;
using UnityEngine;

namespace App.UI
{
	public class UISystemMessageWidget : UIWidget
	{
		[SerializeField]
		private UISystemMessage _message;

		public void Init()
		{
			_message.Init();
		}

		public async UniTask ShowMessage(string message, CancellationToken token, float timeScale = 1f)
		{
			await _message.ShowMessage(message, token, timeScale);
		}
	}
}
