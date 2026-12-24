using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.Master;
using App.Video;
using Cysharp.Text;
using UnityEngine;

namespace App.Live
{
	public static class LiveAddressablePath
	{
		public static readonly IReadOnlyList<string> RankingNumberAssetPaths;

		private static Utf16ValueStringBuilder _builder;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ReloadDomain()
		{
			_builder = ZString.CreateStringBuilder();
		}

		public static string GetMusicScorePath(string musicScoreFileName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Live/MusicScore/"));
			int length = "Live/MusicScore/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			ReadOnlySpan<char> value = ((musicScoreFileName == null) ? default(ReadOnlySpan<char>) : global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(musicScoreFileName)), musicScoreFileName.Length));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(value);
			return _builder.ToString();
		}

		public static string GetMemberResultSpritePath(long memberAssetId)
		{
			return string.Format(MemberCardAssetPathFormat.MemberCharacterFaceCenterSpriteAddressFormat, memberAssetId);
		}

		public static string GetMemberThumbnailSpritePath(long memberAssetId)
		{
			return string.Format(MemberCardAssetPathFormat.MemberThumbnailSquareSpriteAddressFormat, memberAssetId);
		}

		public static string GetMemberSkillSpritePath(long memberAssetId)
		{
			return string.Format(MemberCardAssetPathFormat.MemberSkillSpriteAddressFormat, memberAssetId);
		}

		public static string GetMemberCardMoviePartPath(long memberAssetId, MemberCardVideoPart part)
		{
			return string.Format(MemberCardAssetPathFormat.MoviePartAddressFormat, memberAssetId, part.ToFileName());
		}

		public static string GetMemberCharacterSpriteMetaDataPath(long memberAssetId)
		{
			return string.Format(MemberCardAssetPathFormat.MemberCharacterSpriteMetaDataAddressFormat, memberAssetId);
		}

		public static string GetMemberSupportSkillSpritePath(long supportCardAssetId)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("SupportCard/"));
			int length = "SupportCard/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			_builder.Append(supportCardAssetId);
			ref char rawStringData2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("/skill_sprite"));
			int length2 = "/skill_sprite".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData2, length2));
			return _builder.ToString();
		}

		public static string GetLiveNoteSkinAssetPath(string assetName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Live/Note/"));
			int length = "Live/Note/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			ReadOnlySpan<char> value = ((assetName == null) ? default(ReadOnlySpan<char>) : global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(assetName)), assetName.Length));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(value);
			ref char rawStringData2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("/LiveNoteSkinAsset"));
			int length2 = "/LiveNoteSkinAsset".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData2, length2));
			return _builder.ToString();
		}

		public static string GetLiveUiSpriteAssetPath(string assetName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Live/UiSpriteAssets/"));
			int length = "Live/UiSpriteAssets/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			ReadOnlySpan<char> value = ((assetName == null) ? default(ReadOnlySpan<char>) : global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(assetName)), assetName.Length));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(value);
			return _builder.ToString();
		}

		public static string GetLiveNoteEffectSkinAssetPath(string assetName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Effect/Live/NoteEffect/"));
			int length = "Effect/Live/NoteEffect/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			ReadOnlySpan<char> value = ((assetName == null) ? default(ReadOnlySpan<char>) : global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(assetName)), assetName.Length));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(value);
			ref char rawStringData2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("/LiveNoteEffectAssetSettings"));
			int length2 = "/LiveNoteEffectAssetSettings".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData2, length2));
			return _builder.ToString();
		}

		public static string GetLiveLaneEffectSkinAssetPath(string assetName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Effect/Live/LaneEffect/"));
			int length = "Effect/Live/LaneEffect/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			ReadOnlySpan<char> value = ((assetName == null) ? default(ReadOnlySpan<char>) : global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(assetName)), assetName.Length));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(value);
			ref char rawStringData2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("/LiveLaneEffectAssetSettings"));
			int length2 = "/LiveLaneEffectAssetSettings".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData2, length2));
			return _builder.ToString();
		}

		public static string GetLaneBGAssetPath(string assetName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Live/Lane/"));
			int length = "Live/Lane/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			ReadOnlySpan<char> value = ((assetName == null) ? default(ReadOnlySpan<char>) : global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(assetName)), assetName.Length));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(value);
			ref char rawStringData2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("/lane_base"));
			int length2 = "/lane_base".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData2, length2));
			return _builder.ToString();
		}

		public static string GetLaneTapAreaAssetPath(string assetName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Live/Lane/"));
			int length = "Live/Lane/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			ReadOnlySpan<char> value = ((assetName == null) ? default(ReadOnlySpan<char>) : global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(assetName)), assetName.Length));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(value);
			ref char rawStringData2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("/lane_tap_area"));
			int length2 = "/lane_tap_area".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData2, length2));
			return _builder.ToString();
		}

		public static string GetOutSideLineTextureAssetPath(string assetName)
		{
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Clear();
			ref char rawStringData = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("Live/Lane/"));
			int length = "Live/Lane/".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData, length));
			ReadOnlySpan<char> value = ((assetName == null) ? default(ReadOnlySpan<char>) : global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(assetName)), assetName.Length));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(value);
			ref char rawStringData2 = ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan("/out_side_line"));
			int length2 = "/out_side_line".Length;
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			_builder.Append(global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref rawStringData2, length2));
			return _builder.ToString();
		}

		static LiveAddressablePath()
		{
			string[] array = new string[5] { "Effect/Live/RankingNumber/Rank1st", null, null, null, null };
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = "Effect/Live/RankingNumber/Rank2nd";
			array[2] = "Effect/Live/RankingNumber/Rank3rd";
			if ((uint)array.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[3] = "Effect/Live/RankingNumber/Rank4th";
			array[4] = "Effect/Live/RankingNumber/Rank5th";
			RankingNumberAssetPaths = array;
			_builder = ZString.CreateStringBuilder();
		}
	}
}
