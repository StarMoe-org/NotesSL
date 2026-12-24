using System.Collections.Generic;
using Fwk.Generic;
using UnityEngine;

namespace Live2DAnimation
{
	public class Live2DMaterialProvider : SingletonBehaviour<Live2DMaterialProvider>
	{
		public List<Material> Materials = new List<Material>();

		public List<Material> LiveMaterials = new List<Material>();

		private readonly Dictionary<string, Material> _defaultMaterialMap = new Dictionary<string, Material>();

		private readonly Dictionary<string, Material> _liveMaterialMap = new Dictionary<string, Material>();

		protected override void OnDestroySingleton()
		{
			foreach (Material value in _defaultMaterialMap.Values)
			{
				if (!(value == null))
				{
					Object.Destroy(value);
				}
			}
			_defaultMaterialMap.Clear();
			foreach (Material value2 in _liveMaterialMap.Values)
			{
				if (!(value2 == null))
				{
					Object.Destroy(value2);
				}
			}
			_liveMaterialMap.Clear();
		}

		protected override void OnCreateSingleton()
		{
			foreach (Material material in Materials)
			{
				Material value = new Material(material);
				string key = material.name;
				bool flag = _defaultMaterialMap.TryAdd(key, value);
			}
			foreach (Material liveMaterial in LiveMaterials)
			{
				Material value2 = new Material(liveMaterial);
				string key2 = liveMaterial.name;
				bool flag2 = _liveMaterialMap.TryAdd(key2, value2);
			}
		}

		public bool TryGetMaterial(string materialName, Live2DMaterialType materialType, out Material material)
		{
			return ((materialType != Live2DMaterialType.LiveUnlit) ? _defaultMaterialMap : _liveMaterialMap).TryGetValue(materialName, out material);
		}
	}
}
