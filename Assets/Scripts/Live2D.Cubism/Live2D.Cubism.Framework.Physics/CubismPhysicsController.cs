using System;
using Live2D.Cubism.Core;
using Live2D.Cubism.Rendering;
using Live2D.Cubism.Rendering.Masking;
using UnityEngine;

namespace Live2D.Cubism.Framework.Physics
{
	[CubismMoveOnReimportCopyComponentsOnly]
	public class CubismPhysicsController : MonoBehaviour, ICubismUpdatable
	{
		[SerializeField]
		private CubismPhysicsRig _rig;

		public CubismPhysicsRig Rig
		{
			get
			{
				return _rig;
			}
			set
			{
				_rig = value;
			}
		}

		public CubismParameter[] Parameters { get; private set; }

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismPhysicsController;

		public bool AllowPhysics { get; set; } = true;

		public void OnLateUpdate()
		{
			if (AllowPhysics && enabled)
			{
				float deltaTime = Time.deltaTime;
				if (CubismPhysics.UseFixedDeltaTime)
				{
					deltaTime = Time.fixedDeltaTime;
				}
				_rig.Evaluate(deltaTime);
			}
		}

		public void Stabilization()
		{
			_rig.Stabilization();
			CubismRenderController component = gameObject.GetComponent<CubismRenderController>();
			CubismMaskController component2 = gameObject.GetComponent<CubismMaskController>();
			component.OnLateUpdate();
			if ((bool)component2)
			{
				component2.OnLateUpdate();
			}
		}

		public void Awake()
		{
			CubismPhysicsRig rig = _rig;
			if (rig == null)
			{
				return;
			}
			rig.Controller = this;
			CubismPhysicsRig rig2 = _rig;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				CubismPhysicsSubRig[] subRigs = rig2.SubRigs;
				if (num >= subRigs.Length)
				{
					break;
				}
				subRigs[(nint)num2].Rig = rig2;
				rig2 = _rig;
				num++;
				num2++;
			}
			Parameters = this.FindCubismModel().Parameters;
			_rig.Initialize();
		}

		public void Start()
		{
			HasUpdateController = GetComponent<CubismUpdateController>() != null;
		}
	}
}
