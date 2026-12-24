using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Fwk.Generic;
using Fwk.Utility;
using UnityEngine;

namespace Fwk.Master
{
	public abstract class MasterDataModelBox<TModel, TId> : IEnumerable<TModel>, IEnumerable where TModel : MasterDataModel<TId>, new()
	{
		[SerializeField]
		private TModel[] _allData;

		private readonly Dictionary<TId, TModel> _idLookup = new Dictionary<TId, TModel>();

		protected virtual void OnChange()
		{
		}

		protected static TU Load<TU>(string fileName) where TU : MasterDataModelBox<TModel, TId>, new()
		{
			TU val;
			string tableText = MasterDataManager.TableText?.Invoke(fileName);
			if (tableText != null)
			{
				val = JsonUtility.FromJson<TU>(tableText);
				if (val._allData == null)
				{
					val._allData = Array.Empty<TModel>();
				}
				val.Cache();
				return val;
			}
			string loadBinFilePath = SingletonBase<MasterDataManager>.Instance.GetLoadBinFilePath(fileName);
			if (File.Exists(loadBinFilePath))
			{
				byte[] array = File.ReadAllBytes(loadBinFilePath);
				byte[] array2 = SingletonBase<MasterDataManager>.Instance.CryptProvider.Decrypt(array);
				if (array2 == null)
				{
					throw new Exception($"No data in {fileName}. size={array.Length}, fullPath={loadBinFilePath}");
				}
				try
				{
					array2 = Compression.Decompress(array2);
				}
				catch (Exception)
				{
				}
				val = JsonUtility.FromJson<TU>(MasterDataManager.EncodeSetting.GetString(array2));
				if (val._allData == null)
				{
					TModel[] allData = Array.Empty<TModel>();
					val._allData = allData;
				}
				val.Cache();
			}
			else
			{
				Debug.LogError("Not found " + loadBinFilePath);
				val = null;
			}
			return val;
		}

		private void Cache()
		{
			//IL_00bc: Expected Obj, but got VT
			TModel[] allData = _allData;
			if (allData.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					TModel val = allData[(nint)num];
					Dictionary<TId, TModel> idLookup = _idLookup;
					TId masterID = val.GetMasterID();
					if (!idLookup.TryAdd(masterID, val))
					{
						Debug.LogWarning($"{GetType()}: attempted to add master that exists. ID={masterID}");
					}
					if (num2 + 1 >= allData.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				OnChange();
			}
			else
			{
				OnChange();
			}
		}

		public void Unload()
		{
			_allData = null;
			_idLookup.Clear();
			OnChange();
		}

		public bool ContainsKey(TId id)
		{
			return _idLookup.ContainsKey(id);
		}

		public bool TryGet(TId id, out TModel data)
		{
			return _idLookup.TryGetValue(id, out data);
		}

		public IEnumerable<TId> GetAllIDs()
		{
			return _idLookup.Keys;
		}

		public IEnumerator<TModel> GetEnumerator()
		{
			TModel[] allData = _allData;
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				TModel[] array = allData;
				if (num2 >= array.Length)
				{
					break;
				}
				yield return array[(nint)num3];
				int num4 = num;
				num = num4 + 1;
				num2 = num4 + 1;
				num3 = (uint)(num4 + 1);
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
