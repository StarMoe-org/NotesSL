using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ZLinq;

namespace App.Local
{
	[Serializable]
	public class Deck : IReadOnlyDeck
	{
		[SerializeField]
		private int _id;

		[SerializeField]
		private string _name;

		[SerializeField]
		private List<int> _memberCardIDs;

		[SerializeField]
		private List<int> _supportCardIDs;

		[SerializeField]
		private List<int> _performanceOrderIndexes;

		public int ID => _id;

		public IReadOnlyList<int> MemberCardIDs => _memberCardIDs;

		public IReadOnlyList<int> SupportCardIDs => _supportCardIDs;

		public Deck(int id, string deckName, List<int> memberCardIDs, List<int> supportCardIDs, List<int>? performanceOrderIndexes = null)
		{
			_id = id;
			_name = deckName;
			_memberCardIDs = memberCardIDs;
			_supportCardIDs = supportCardIDs;
			SetPerformanceOrderIndex(performanceOrderIndexes);
		}

		public void SetDeck(List<int> memberCardIDs, List<int> supportCardIDs)
		{
			_memberCardIDs = memberCardIDs;
			_supportCardIDs = supportCardIDs;
		}

		public void SetPerformanceOrderIndex(List<int>? performanceOrderIndexes)
		{
			List<int> list;
			if (performanceOrderIndexes != null && performanceOrderIndexes.Any())
			{
				list = performanceOrderIndexes;
			}
			else
			{
				list = new List<int>();
				list.Add(0);
				list.Add(1);
				list.Add(2);
				list.Add(3);
				list.Add(4);
			}
			_performanceOrderIndexes = list;
		}
	}
}
