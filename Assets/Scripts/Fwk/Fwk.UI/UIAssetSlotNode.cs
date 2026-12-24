using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Fwk.UI
{
	public abstract class UIAssetSlotNode : MonoBehaviour
	{
		[SerializeField]
		private SpawnPhase _spawnPhase;

		[SerializeField]
		private DespawnPhase _despawnPhase;

		[Tooltip("ロード完了までフェーズを待たせるか")]
		[SerializeField]
		private bool _waitForLoad = true;

		public bool IsAlive { get; private set; }

		internal abstract IReadOnlyList<UIAssetSlotNode> ChildNodes { get; }

		private protected abstract void DespawnSelf();

		internal void DespawnTree()
		{
			IReadOnlyList<UIAssetSlotNode> childNodes = ChildNodes;
			int count = childNodes.Count;
			if (count + -1 >= 0)
			{
				int num = count + -1;
				while (true)
				{
					if (childNodes[num] != null)
					{
						childNodes[num].DespawnTree();
					}
					if (num <= 0)
					{
						break;
					}
					num += -1;
				}
				IsAlive = false;
				DespawnSelf();
			}
			else
			{
				IsAlive = false;
				DespawnSelf();
			}
		}

		protected virtual void OnDestroy()
		{
			DespawnTree();
		}
	}
}
