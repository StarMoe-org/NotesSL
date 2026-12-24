using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterCharacterBox : MasterDataModelBox<MasterCharacter, long>
	{
		private static readonly IReadOnlyList<MasterCharacter> Empty = Array.Empty<MasterCharacter>();

		private readonly Dictionary<long, IReadOnlyList<MasterCharacter>> _charactersByBandId = new Dictionary<long, IReadOnlyList<MasterCharacter>>();

		private IReadOnlyList<MasterCharacter>? _playableCharacters;

		public static MasterCharacterBox Load()
		{
			return MasterDataModelBox<MasterCharacter, long>.Load<MasterCharacterBox>("MasterCharacter");
		}

		protected override void OnChange()
		{
			_charactersByBandId.Clear();
			_playableCharacters = null;
		}

		public IReadOnlyList<MasterCharacter> GetPlayableCharacters()
		{
			IReadOnlyList<MasterCharacter> playableCharacters = _playableCharacters;
			if (playableCharacters == null)
			{
				List<MasterCharacter> list = (from x in this.AsValueEnumerable()
					where !x.IsNonPlayable
					select x).ToList();
				_playableCharacters = ((list.Count <= 0) ? Empty : list);
				playableCharacters = _playableCharacters;
			}
			return playableCharacters;
		}
	}
}
