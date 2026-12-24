using System.Collections;
using CriWare.CriMana;
using UnityEngine;

namespace CriWare
{
	public abstract class CriManaMovieMaterialBase : CriMonoBehaviour
	{
		public enum RenderMode
		{
			Always,
			OnVisibility,
			Never
		}

		public RenderMode renderMode;

		[SerializeField]
		private Material _material;

		public bool isMaterialAvailable { get; private set; }

		public Player player { get; private set; }

		protected virtual void OnMaterialAvailableChanged()
		{
		}

		protected virtual void OnMaterialUpdated()
		{
		}

		public void PlayerManualUpdate()
		{
			Player player = this.player;
			if (player == null)
			{
				return;
			}
			if (player.timerType == Player.TimerType.User)
			{
				player.UpdateWithUserTime(0uL, 1000uL);
			}
			else
			{
				player.Update();
			}
			Player player2 = this.player;
			bool flag;
			if (player2.isFrameAvailable && player2.UpdateMaterial(_material))
			{
				OnMaterialUpdated();
				if (isMaterialAvailable)
				{
					return;
				}
				flag = true;
			}
			else
			{
				if (!isMaterialAvailable)
				{
					return;
				}
				flag = false;
			}
			isMaterialAvailable = flag;
			OnMaterialAvailableChanged();
		}

		public override void CriInternalUpdate()
		{
			PlayerManualUpdate();
		}

		public override void CriInternalLateUpdate()
		{
			if (renderMode == RenderMode.Always)
			{
				player.OnWillRenderObject(this);
			}
		}
	}
}
