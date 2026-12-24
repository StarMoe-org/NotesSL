using Unity.Mathematics;

namespace App.Live.Background
{
	public interface IPenlightSwingFunc
	{
		float4x4 GetPenlightMatrix(float scale, float posX, float posZ, float4x4 xform, float time, float swingAmplitudeScale, uint seed);
	}
}
