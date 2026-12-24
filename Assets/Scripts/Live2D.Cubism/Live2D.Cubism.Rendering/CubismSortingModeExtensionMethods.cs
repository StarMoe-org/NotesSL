namespace Live2D.Cubism.Rendering
{
	public static class CubismSortingModeExtensionMethods
	{
		public static bool SortByOrder(this CubismSortingMode self)
		{
			return (uint)self > 1u;
		}
	}
}
