using CriWare;

namespace Fwk.Sound
{
	public class SoundCriAtom : CriAtom
	{
		public void Init()
		{
			gameObject.SetActiveFast(active: true);
			Setup();
		}

		protected override void OnEnable()
		{
			CriMonoBehaviourManager.instance.Register(this);
		}
	}
}
