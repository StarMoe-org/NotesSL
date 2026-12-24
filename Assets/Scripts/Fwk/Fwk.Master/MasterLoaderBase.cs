using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Fwk.Generic;

namespace Fwk.Master
{
	public abstract class MasterLoaderBase<T> : SingletonBase<T>, IMasterLoader where T : MasterLoaderBase<T>, new()
	{
		protected readonly Dictionary<Type, object> Boxes = new Dictionary<Type, object>();

		protected abstract List<UniTask> FirstLoadTasks { get; }

		protected abstract List<UniTask> SecondLoadTasks { get; }

		protected abstract List<UniTask> ThirdLoadTasks { get; }

		protected abstract List<UniTask> FourthLoadTasks { get; }

		public virtual void Unload()
		{
			Boxes.Clear();
		}

		public TB Get<TB>()
		{
			if (Boxes.TryGetValue(typeof(TB), out var value))
			{
				TB val;
				if (value != null)
				{
					val = (TB)((value is TB) ? value : null);
					if (val == null)
					{
						throw new InvalidCastException();
					}
				}
				else
				{
					val = default;
				}
				return val;
			}
			throw new InvalidOperationException("No data found for type " + typeof(TB).Name);
		}

		public List<UniTask> GetLoadTasks(MasterLoadPhase phase)
		{
			return phase switch
			{
				MasterLoadPhase.Second => SecondLoadTasks, 
				MasterLoadPhase.First => FirstLoadTasks, 
				MasterLoadPhase.Fourth => FourthLoadTasks, 
				MasterLoadPhase.Third => ThirdLoadTasks, 
				_ => throw new ArgumentOutOfRangeException("phase", phase, null), 
			};
		}
	}
}
