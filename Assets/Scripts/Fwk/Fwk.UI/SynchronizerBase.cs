using UnityEngine;

namespace Fwk.UI
{
	public abstract class SynchronizerBase<T> : MonoBehaviour
	{
		public abstract IdentifierBase Identifier { get; }

		protected internal abstract bool TryGetValue(out T value);

		public abstract bool SyncColor();
	}
}
