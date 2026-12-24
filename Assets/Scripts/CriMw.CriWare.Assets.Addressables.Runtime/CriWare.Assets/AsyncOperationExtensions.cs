using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement;

namespace CriWare.Assets
{
	internal static class AsyncOperationExtensions
	{
		public static Task<UnityWebRequestAsyncOperation> ToTask(this WebRequestQueueOperation operation)
		{
			TaskCompletionSource<UnityWebRequestAsyncOperation> source = new TaskCompletionSource<UnityWebRequestAsyncOperation>();
			if (operation.IsDone)
			{
				source.SetResult(operation.Result);
			}
			else
			{
				Delegate obj = Delegate.Combine(operation.OnComplete, (Action<UnityWebRequestAsyncOperation>)((UnityWebRequestAsyncOperation op) =>
				{
					source.SetResult(op);
				}));
				if (obj is not null)
				{
					if (!(obj is Action<UnityWebRequestAsyncOperation> onComplete))
					{
						throw new InvalidCastException();
					}
					operation.OnComplete = onComplete;
					if (!(obj is Action<UnityWebRequestAsyncOperation>))
					{
						throw new InvalidCastException();
					}
				}
				else
				{
					operation.OnComplete = null;
				}
			}
			return source.Task;
		}

		public static Task<bool> ToTask(this AsyncOperation operation)
		{
			TaskCompletionSource<bool> source = new TaskCompletionSource<bool>();
			if (operation.isDone)
			{
				source.SetResult(result: true);
			}
			else
			{
				operation.completed += (AsyncOperation op) =>
				{
					source.SetResult(result: true);
				};
			}
			return source.Task;
		}
	}
}
