using System;
using UnityEngine;

namespace Fwk.Sound
{
	public class SplitAcbData : ScriptableObject
	{
		[SerializeField]
		private string _cueSheetName = "";

		[SerializeField]
		private TextAsset[] _chunks = Array.Empty<TextAsset>();

		public string CueSheetName => _cueSheetName;

		public TextAsset[] Chunks => _chunks;
	}
}
