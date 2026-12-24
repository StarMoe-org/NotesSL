using CriWare.CriMana;

namespace CriWare.Assets
{
	public static class CriManaPlayerExtentionForAsset
	{
		public static bool SetAsset(this Player player, CriManaUsmAsset asset, Player.SetMode setMode = Player.SetMode.New)
		{
			bool flag = asset.Implementation is ICriMemoryAssetImpl { PinnedAddress: var pinnedAddress, Size: var size } && player.SetData(pinnedAddress, size, setMode);
			if (asset.Implementation is ICriFileAssetImpl { Binder: var binder, Path: var path })
			{
				flag = player.SetFile(binder, path, setMode);
			}
			if (asset.Implementation is ICriFsAssetImpl { Binder: var binder2, ContentId: var contentId })
			{
				if (!player.SetContentId(binder2, contentId, setMode))
				{
					return false;
				}
			}
			else if (!flag)
			{
				return false;
			}
			player.Loop(asset.AssetInfo.loop);
			player.SetAudioBaseConcatenation(asset.AssetInfo.audioBaseConcatenation);
			bool additive = asset.AssetInfo.additive;
			CriAtomExPlayer atomExPlayer = player.atomExPlayer;
			player.additiveMode = additive;
			if (atomExPlayer != null)
			{
				atomExPlayer.SetPanType(asset.assetInfo.ambisonics ? CriAtomEx.PanType.Pos3d : CriAtomEx.PanType.Pan3d);
				CriAtomExPlayer atomExPlayer2 = player.atomExPlayer;
				if (atomExPlayer2 == null)
				{
					player.applyTargetAlpha = true;
					return true;
				}
				atomExPlayer2.UpdateAll();
				player.applyTargetAlpha = true;
				return true;
			}
			player.applyTargetAlpha = true;
			return true;
		}
	}
}
