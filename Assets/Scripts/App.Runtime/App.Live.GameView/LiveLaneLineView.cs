using System;
using System.Collections.Generic;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveLaneLineView : MonoBehaviour
	{
		public enum LineType
		{
			Normal,
			OutSide,
			Space
		}

		[Serializable]
		public class Settings
		{
			public LineType LineType;

			public float LineWidthFrom;

			public float LineWidthTo;

			public Gradient LineColor;
		}

		private static readonly int MainTex = Shader.PropertyToID("_MainTex");

		[SerializeField]
		private Settings[] _settings;

		[SerializeField]
		private LiveLineRendererAlphaController _lineAlphaController;

		[SerializeField]
		private LiveLaneLine _linePrefab;

		[SerializeField]
		private LiveLaneLine _leftSideLine;

		[SerializeField]
		private LiveLaneLine _rightSideLine;

		[SerializeField]
		private Transform _lineRoot;

		[SerializeField]
		private int _laneCount = 24;

		[SerializeField]
		private float _laneWidth = 19.12f;

		[SerializeField]
		private float _lineLength = 217.6f;

		[SerializeField]
		private float _spaceLineLength = 1.3f;

		[SerializeField]
		private float _judgementPositionZ;

		[SerializeField]
		private LiveLaneLine[] _laneLines;

		[SerializeField]
		private Material _outSideLineMaterial;

		[SerializeField]
		private Texture _outSideLineTexture;

		[SerializeField]
		private LiveLaneSplitCountType _splitCountType = LiveLaneSplitCountType.Lane6;

		[SerializeField]
		private int _splitBorderMainCount = 6;

		[SerializeField]
		private int _splitBorderSubCount = 12;

		private Dictionary<LineType, Settings> _settingDictionary;

		private float _outSideTextureWidth;

		public void Initialize(int laneCount, float laneWidth, float lineLength, float judgementPositionZ, LiveLaneSplitCountType splitCountType, float lineAlpha, Texture outSideLineTexture)
		{
			LiveLaneLine leftSideLine = _leftSideLine;
			_laneCount = laneCount;
			_lineAlphaController.RemoveRenderer(leftSideLine.LineRenderer);
			LiveLaneLine rightSideLine = _rightSideLine;
			_lineAlphaController.RemoveRenderer(rightSideLine.LineRenderer);
			_lineAlphaController.SetBaseAlpha(lineAlpha);
			Material outSideLineMaterial;
			Texture texture;
			if (outSideLineTexture is not null)
			{
				_outSideLineTexture = outSideLineTexture;
				int height = outSideLineTexture.height;
				outSideLineMaterial = _outSideLineMaterial;
				_outSideTextureWidth = (float)height / 100f;
				texture = outSideLineTexture;
			}
			else
			{
				texture = _outSideLineTexture;
				int height2 = texture.height;
				outSideLineMaterial = _outSideLineMaterial;
				_outSideTextureWidth = (float)height2 / 100f;
			}
			outSideLineMaterial.SetTexture(MainTex, texture);
			TrySetupSettingDictionary();
			if ((uint)splitCountType < 5u)
			{
				_splitBorderMainCount = splitCountType switch
				{
					LiveLaneSplitCountType.None => 0, 
					LiveLaneSplitCountType.Lane4 => 4, 
					LiveLaneSplitCountType.Lane6 => 6, 
					LiveLaneSplitCountType.Lane8 => 8, 
					_ => 12, 
				};
				_splitBorderSubCount = splitCountType switch
				{
					LiveLaneSplitCountType.None => 12, 
					LiveLaneSplitCountType.Lane4 => 12, 
					LiveLaneSplitCountType.Lane6 => 12, 
					_ => 0, 
				};
				InstantiateObjects(laneCount);
				UpdateProperties(laneWidth, lineLength, judgementPositionZ);
				return;
			}
			throw new ArgumentOutOfRangeException("splitCountType", splitCountType, null);
		}

		public void ClearObjects()
		{
			LiveLaneLine[] laneLines = _laneLines;
			if (laneLines == null)
			{
				return;
			}
			if (laneLines.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					LiveLaneLine liveLaneLine = laneLines[(nint)num];
					if (!(liveLaneLine == _leftSideLine) && !(liveLaneLine == _rightSideLine))
					{
						_lineAlphaController.RemoveRenderer(liveLaneLine.LineRenderer);
						LiveViewUtility.DestroyObj(liveLaneLine.gameObject);
					}
					if (num + 1L >= laneLines.Length)
					{
						break;
					}
					num++;
				}
				_laneLines = Array.Empty<LiveLaneLine>();
			}
			else
			{
				_laneLines = Array.Empty<LiveLaneLine>();
			}
		}

		private void InstantiateObjects(int laneCount)
		{
			if (laneCount + 1 == _laneLines.Length)
			{
				return;
			}
			ClearObjects();
			int laneCount2 = _laneCount;
			_laneLines = new LiveLaneLine[laneCount2 + 1];
			LiveLaneLine[] laneLines = _laneLines;
			if (laneLines == null)
			{
				throw new NullReferenceException();
			}
			LiveLaneLine leftSideLine = _leftSideLine;
			if (leftSideLine is not null)
			{
				object obj = leftSideLine;
				if (((!laneLines.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new ArrayTypeMismatchException();
				}
			}
			laneLines[0] = leftSideLine;
			if (laneCount2 >= 2)
			{
				long num = 1L;
				long num2 = 0L;
				while (true)
				{
					LiveLaneLine liveLaneLine = UnityEngine.Object.Instantiate(_linePrefab, _lineRoot);
					LiveLaneLine[] laneLines2 = _laneLines;
					if (laneLines2 == null)
					{
						throw new NullReferenceException();
					}
					if (liveLaneLine is not null)
					{
						object obj2 = liveLaneLine;
						if (((!laneLines2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					if ((uint)num >= (uint)laneLines2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					laneLines2[(nint)(num2 + 1L)] = liveLaneLine;
					if ((uint)laneCount2 == num + 1L)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			LiveLaneLine[] laneLines3 = _laneLines;
			if (laneLines3 == null)
			{
				throw new NullReferenceException();
			}
			LiveLaneLine rightSideLine = _rightSideLine;
			if (rightSideLine is not null)
			{
				object obj3 = rightSideLine;
				if (((!laneLines3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
				{
					throw new ArrayTypeMismatchException();
				}
				laneLines3[laneCount2] = rightSideLine;
			}
			else
			{
				laneLines3[laneCount2] = rightSideLine;
			}
		}

		public void UpdateProperties(float laneWidth, float lineLength, float judgementPositionZ)
		{
			LiveLaneLine[] laneLines = _laneLines;
			_laneWidth = laneWidth;
			_lineLength = lineLength;
			_judgementPositionZ = judgementPositionZ;
			if (laneLines == null)
			{
				return;
			}
			int laneCount = _laneCount;
			if (laneCount + 1 > laneLines.Length)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			int num3 = 0;
			float num4 = laneWidth * -0.5f;
			while (true)
			{
				int num5 = laneLines.Length;
				if (num >= num5)
				{
					break;
				}
				if ((uint)num >= (uint)num5)
				{
					throw new IndexOutOfRangeException();
				}
				int laneCount2 = _laneCount;
				LiveLaneLine liveLaneLine = laneLines[(nint)num];
				if (laneCount2 < num2)
				{
					if (liveLaneLine.GetInstanceID() != _rightSideLine.GetInstanceID())
					{
						liveLaneLine.gameObject.SetActive(value: false);
					}
				}
				else
				{
					if (laneCount2 + -1 == num2)
					{
						liveLaneLine.gameObject.SetActive(value: false);
						liveLaneLine = _rightSideLine;
					}
					Settings settings = GetSettings(num3);
					if (settings != null)
					{
						LineType lineType = settings.LineType;
						float z;
						float num6;
						if (lineType != LineType.Space)
						{
							z = 0f;
							num6 = lineLength;
						}
						else
						{
							num6 = _spaceLineLength;
							z = judgementPositionZ + num6 * -0.5f;
						}
						liveLaneLine.gameObject.SetActive(value: true);
						float lineWidthFrom = settings.LineWidthFrom;
						float lineWidthTo = settings.LineWidthTo;
						int laneCount3 = _laneCount;
						Gradient lineColor = settings.LineColor;
						liveLaneLine.SetWidth(lineWidthFrom, (num2 != (int)((uint)((laneCount3 < 0) ? (laneCount3 + 1) : laneCount3) >> 1 << 1) >> 1 || lineType == LineType.Space) ? lineWidthTo : (lineWidthTo + lineWidthTo));
						liveLaneLine.SetLine(new Vector3
						{
							x = num4,
							z = z
						}, num6);
						liveLaneLine.SetColor(lineColor);
						if (lineType != LineType.OutSide)
						{
							_lineAlphaController.AddRenderer(liveLaneLine.LineRenderer);
						}
					}
					else
					{
						liveLaneLine.gameObject.SetActive(value: false);
					}
					num2++;
					num4 = laneWidth / (float)laneCount + num4;
				}
				laneLines = _laneLines;
				num++;
				num3++;
			}
			_lineAlphaController.Update();
		}

		private Settings GetSettings(int lineIndex)
		{
			TrySetupSettingDictionary();
			Dictionary<LineType, Settings> settingDictionary;
			LineType key;
			if (lineIndex != 0)
			{
				int laneCount = _laneCount;
				if (laneCount == lineIndex)
				{
					settingDictionary = _settingDictionary;
					key = LineType.OutSide;
				}
				else
				{
					int splitBorderMainCount = _splitBorderMainCount;
					if (splitBorderMainCount == 0)
					{
						return null;
					}
					int num = lineIndex;
					int num2 = lineIndex;
					int num3 = laneCount;
					int num4 = splitBorderMainCount;
					int num5 = num3;
					int num6 = num4 switch
					{
						0 => 0, 
						-1 => -num5, 
						_ => num5 / num4, 
					};
					int num7 = num2;
					uint num8 = num6 switch
					{
						0 => 0u, 
						-1 => (uint)(-num7), 
						_ => (uint)(num7 / num6), 
					};
					int num9 = laneCount;
					int num10 = splitBorderMainCount;
					int num11 = num9;
					if (num - (int)num8 * num10 switch
					{
						0 => 0, 
						-1 => -num11, 
						_ => num11 / num10, 
					} != 0)
					{
						int splitBorderSubCount = _splitBorderSubCount;
						if (splitBorderSubCount == 0)
						{
							return null;
						}
						int num12 = lineIndex;
						int num13 = lineIndex;
						int num14 = laneCount;
						int num15 = splitBorderSubCount;
						int num16 = num14;
						int num17 = num15 switch
						{
							0 => 0, 
							-1 => -num16, 
							_ => num16 / num15, 
						};
						int num18 = num13;
						uint num19 = num17 switch
						{
							0 => 0u, 
							-1 => (uint)(-num18), 
							_ => (uint)(num18 / num17), 
						};
						int num20 = laneCount;
						int num21 = splitBorderSubCount;
						int num22 = num20;
						if (num12 - (int)num19 * num21 switch
						{
							0 => 0, 
							-1 => -num22, 
							_ => num22 / num21, 
						} != 0)
						{
							return null;
						}
						settingDictionary = _settingDictionary;
						key = LineType.Space;
					}
					else
					{
						settingDictionary = _settingDictionary;
						key = LineType.Normal;
					}
				}
			}
			else
			{
				settingDictionary = _settingDictionary;
				key = LineType.OutSide;
			}
			return settingDictionary[key];
		}

		private void TrySetupSettingDictionary()
		{
			if (_settingDictionary != null)
			{
				return;
			}
			_settingDictionary = new Dictionary<LineType, Settings>();
			Settings[] settings = _settings;
			if (settings.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				Settings settings2 = settings[(nint)num];
				LineType lineType = settings2.LineType;
				if (lineType == LineType.OutSide)
				{
					settings2.LineWidthTo = (settings2.LineWidthFrom = _outSideTextureWidth);
				}
				_settingDictionary[lineType] = settings2;
				if (num2 + 1 >= settings.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
