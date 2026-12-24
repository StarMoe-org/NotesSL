using System.Runtime.CompilerServices;

namespace FTLiveSimulator
{
	public class FeverSimulateResult : IFeverSimulateResult
	{
		[CompilerGenerated]
		private readonly int Index__BackingField;

		[CompilerGenerated]
		private readonly IFever Fever__BackingField;

		public FeverState FeverState { get; set; }

		public FeverSimulateResult(int index, FeverState feverState, IFever fever)
		{
			Fever__BackingField = fever;
			Index__BackingField = index;
			FeverState = feverState;
		}
	}
}
