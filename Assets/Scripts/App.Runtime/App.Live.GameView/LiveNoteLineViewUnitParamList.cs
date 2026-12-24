using System.Collections.Generic;

namespace App.Live.GameView
{
	public class LiveNoteLineViewUnitParamList : ILiveGameStackElement
	{
		private static readonly int _initCapacity = 10;

		private List<LiveNoteLineViewUnitParam> _unitParamList;

		public IReadOnlyList<LiveNoteLineViewUnitParam> UnitParamList => _unitParamList;

		public void Initialize()
		{
			_unitParamList = new List<LiveNoteLineViewUnitParam>(_initCapacity);
		}

		public void OnRent()
		{
			_unitParamList.Clear();
		}

		public void OnReturn()
		{
			_unitParamList.Clear();
		}

		public void AddUnitParam(LiveNoteLineViewUnitParam unitParam)
		{
			if (unitParam != null)
			{
				_unitParamList.Add(unitParam);
			}
		}
	}
}
