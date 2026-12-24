using UnityEngine;

namespace App.Live
{
	internal class CellLayOuter
	{
		private readonly RectTransform _cellViewRoot;

		public CellLayOuter(RectTransform root)
		{
			_cellViewRoot = root;
		}

		public void InsertCellToTop(UISkillEffectCell cell)
		{
			cell.gameObject.SetActiveFast(active: true);
			cell.transform.SetAsFirstSibling();
		}

		public void DisableCell(UISkillEffectCell cell)
		{
			cell.gameObject.SetActiveFast(active: false);
		}
	}
}
