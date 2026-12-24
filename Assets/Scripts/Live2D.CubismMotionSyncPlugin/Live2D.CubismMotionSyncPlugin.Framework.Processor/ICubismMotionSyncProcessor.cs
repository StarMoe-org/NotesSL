namespace Live2D.CubismMotionSyncPlugin.Framework.Processor
{
	public interface ICubismMotionSyncProcessor
	{
		int SettingIndex { set; }

		void UpdateCubismMotionSync(CubismMotionSyncData motionSyncData);
	}
}
