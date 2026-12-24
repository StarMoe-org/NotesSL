using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

/// <summary>按 addressables.tsv（路径、地址、标签、原 GUID，取自原 APK 的 catalog）重建本地 Addressables 分组并构建。</summary>
public static class FullAddressables
{
	private const string Table = "Assets/Editor/addressables.tsv";

	public static void Populate()
	{
		AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
		settings.EnableJsonCatalog = false;
		settings.BuildRemoteCatalog = false;
		settings.UniqueBundleIds = false;
		Dictionary<string, AddressableAssetGroup> groups = new Dictionary<string, AddressableAssetGroup>();
		HashSet<string> labels = new HashSet<string>(settings.GetLabels());
		int count = 0, missing = 0;
		foreach (string line in File.ReadLines(Table))
		{
			string[] c = line.Split('\t');
			if (c.Length < 4)
			{
				continue;
			}
			string guid = AssetDatabase.AssetPathToGUID(c[0]);
			if (string.IsNullOrEmpty(guid) || AssetDatabase.GetMainAssetTypeAtPath(c[0]) == null)
			{
				Debug.LogWarning("[FullAddressables] 资源未导入: " + c[0]);
				missing++;
				continue;
			}
			string name = c[0].EndsWith(".unity", StringComparison.Ordinal) ? "Scenes" : GroupOf(c[1]);
			if (!groups.TryGetValue(name, out AddressableAssetGroup group))
			{
				groups[name] = group = settings.FindGroup(name) ?? settings.CreateGroup(name, false, false, false, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
				BundledAssetGroupSchema schema = group.GetSchema<BundledAssetGroupSchema>();
				schema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
				schema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
				schema.BundleMode = name == "Scenes" ? BundledAssetGroupSchema.BundlePackingMode.PackSeparately : BundledAssetGroupSchema.BundlePackingMode.PackTogether;
				schema.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
				schema.IncludeInBuild = true;
				schema.IncludeGUIDInCatalog = true;
				schema.IncludeLabelsInCatalog = true;
			}
			AddressableAssetEntry entry = settings.CreateOrMoveEntry(guid, group, false, false);
			entry.SetAddress(c[1], false);
			foreach (string label in c[2].Split(',').Append(c[3]))
			{
				if (label.Length == 0)
				{
					continue;
				}
				if (labels.Add(label))
				{
					settings.AddLabel(label, false);
				}
				entry.SetLabel(label, true, false, false);
			}
			count++;
		}
		settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
		AssetDatabase.SaveAssets();
		Debug.Log($"[FullAddressables] 条目 {count}，缺失 {missing}，分组 {groups.Count}");
	}

	public static bool Build()
	{
		AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult result);
		Debug.Log($"[FullAddressables] 构建 {(string.IsNullOrEmpty(result.Error) ? "成功" : "失败: " + result.Error)}，用时 {result.Duration:F0}s");
		return string.IsNullOrEmpty(result.Error);
	}

	private static string GroupOf(string address)
	{
		string head = address.Split('/')[0];
		return head.StartsWith("Emb", StringComparison.Ordinal) ? head : "Localization";
	}
}
