using System;
using System.Collections.Generic;
using UnityEngine;

namespace CriWare
{
	public class CriFsServer : CriMonoBehaviour
	{
		private static CriFsServer _instance;

		private List<CriFsRequest> requestList;

		public static void DestroyInstance()
		{
			if (_instance != null)
			{
				UnityEngine.Object.Destroy(_instance);
			}
		}

		public override void CriInternalUpdate()
		{
			if (CriFsWebInstaller.isInitialized)
			{
				CriFsWebInstaller.ExecuteMain();
			}
			List<CriFsRequest> list = requestList;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].Update();
				list = requestList;
			}
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				if (list[num2].isDone || requestList[num2].isDisposed)
				{
					List<CriFsRequest> list2 = requestList;
					bool flag = list2.Remove(list2[num2]);
				}
				list = requestList;
			}
		}

		public override void CriInternalLateUpdate()
		{
		}
	}
}
