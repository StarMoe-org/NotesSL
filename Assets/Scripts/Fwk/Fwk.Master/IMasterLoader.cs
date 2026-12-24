using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Fwk.Master
{
	public interface IMasterLoader
	{
		List<UniTask> GetLoadTasks(MasterLoadPhase phase);

		void Unload();
	}
}
