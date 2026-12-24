namespace Fwk.Config
{
	public interface IGameDetailConfigDataModel
	{
		int ResolutionBaseLengthMax { get; }

		DecorationMode DecorationMode { get; }

		EffectMode EffectMode { get; }

		CameraAntialiasingMode CameraAntialiasingMode { get; }
	}
}
