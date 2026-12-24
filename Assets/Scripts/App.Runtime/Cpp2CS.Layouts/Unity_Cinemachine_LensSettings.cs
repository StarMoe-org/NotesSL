using Unity.Cinemachine;

namespace Cpp2CS.Layouts
{
	internal struct Unity_Cinemachine_LensSettings
	{
		public float FieldOfView;

		public float OrthographicSize;

		public float NearClipPlane;

		public float FarClipPlane;

		public float Dutch;

		public LensSettings.OverrideModes ModeOverride;

		public LensSettings.PhysicalSettings PhysicalProperties;

		public bool m_OrthoFromCamera;

		public bool m_PhysicalFromCamera;

		public float m_AspectFromCamera;
	}
}
