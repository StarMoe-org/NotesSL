using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Live.GameView
{
	public abstract class LiveViewElementContainerBase<TElement> : MonoBehaviour where TElement : LiveViewElementBase
	{
		[Header("初期キャパシティ")]
		[SerializeField]
		private int _initCapacity = 20;

		[Header("足りない時に確保するキャパシティ")]
		[SerializeField]
		private int _insufficientCapacity = 10;

		[Header("不足扱いとするキャパシティ")]
		[SerializeField]
		private int _shortageCapacity = 2;

		[Header("要素のプレハブ")]
		[SerializeField]
		protected TElement _elementPrefab;

		[Header("生成ルート")]
		[SerializeField]
		private Transform _elementRoot;

		[SerializeField]
		[Header("現在確保中の要素配列")]
		private TElement[] _elementArray;

		private Stack<TElement> _elementStack;

		private HashSet<TElement> _pooledElementSet;

		private int _createdCount;

		private bool _isInstantiating;

		public void Initialize(int initCapacity)
		{
			_initCapacity = initCapacity;
			Initialize();
		}

		public void InitializeWithCapacityCap(int maxInitCapacity)
		{
			int initCapacity = _initCapacity;
			_initCapacity = ((initCapacity >= maxInitCapacity) ? maxInitCapacity : initCapacity);
			Initialize();
		}

		public void Initialize()
		{
			ClearObjects();
			_elementArray = Array.Empty<TElement>();
			_elementStack = new Stack<TElement>(_initCapacity);
			_pooledElementSet = new HashSet<TElement>(_initCapacity);
			AddCapacity(_initCapacity);
			OnInitialize();
		}

		protected virtual void OnInitialize()
		{
		}

		public void ReturnAll()
		{
			Stack<TElement> elementStack = _elementStack;
			if (elementStack == null)
			{
				return;
			}
			elementStack.Clear();
			_pooledElementSet?.Clear();
			TElement[] elementArray = _elementArray;
			if (elementArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				TElement item = elementArray[(nint)num];
				item.SetActive(isActive: false);
				_elementStack.Push(item);
				HashSet<TElement> pooledElementSet = _pooledElementSet;
				if (pooledElementSet != null)
				{
					bool flag = pooledElementSet.Add(item);
				}
				if (num2 + 1 >= elementArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void ClearObjects()
		{
			TElement[] elementArray = _elementArray;
			if (elementArray != null)
			{
				if (elementArray.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						TElement val = elementArray[(nint)num];
						if (val != null)
						{
							UnityEngine.Object.Destroy(val.gameObject);
						}
						if (num + 1L >= elementArray.Length)
						{
							break;
						}
						num++;
					}
					_elementArray = Array.Empty<TElement>();
				}
				else
				{
					_elementArray = Array.Empty<TElement>();
				}
			}
			LiveViewUtility.DestroyAllChild(_elementRoot);
			_elementStack?.Clear();
			_pooledElementSet?.Clear();
			_createdCount = 0;
		}

		public TElement Rent()
		{
			Stack<TElement> stack = _elementStack;
			while (true)
			{
				if (stack != null)
				{
					if (stack.Count == 0)
					{
						stack = null;
						continue;
					}
					break;
				}
				AddCapacity(_insufficientCapacity);
				stack = _elementStack;
				break;
			}
			TElement val;
			bool flag;
			if (stack.Count < _shortageCapacity)
			{
				if (_isInstantiating)
				{
					val = stack.Pop();
					flag = _pooledElementSet.Remove(val);
					return val;
				}
				NotEnoughStacksLog(_createdCount, _insufficientCapacity);
				AddCapacityAsync(_insufficientCapacity, CancellationToken.None).Forget();
				stack = _elementStack;
			}
			val = stack.Pop();
			flag = _pooledElementSet.Remove(val);
			return val;
		}

		public void Return(TElement element)
		{
			if (_pooledElementSet.Add(element))
			{
				_elementStack.Push(element);
			}
		}

		protected virtual void NotEnoughStacksLog(int currentStackCount, int addStackCount)
		{
			Debug.LogError($"{GetType().Name} : キャパシティが不足しそうなので初期キャパシティを増やしてください {currentStackCount}->{addStackCount + currentStackCount}");
		}

		private void AddCapacity(int addCapacity)
		{
			int num = _elementArray.Length;
			if (_elementStack == null)
			{
				_elementStack = new Stack<TElement>(num);
				_pooledElementSet = new HashSet<TElement>(num);
				TElement[] elementArray = _elementArray;
				int num2 = elementArray.Length;
				if (num2 >= 1)
				{
					long num3 = 0L;
					uint num4 = (uint)num2;
					while (true)
					{
						if ((uint)num3 >= num4)
						{
							throw new IndexOutOfRangeException();
						}
						Stack<TElement> elementStack = _elementStack;
						if (elementStack == null)
						{
							throw new NullReferenceException();
						}
						TElement item = elementArray[(nint)num3];
						elementStack.Push(item);
						bool flag = _pooledElementSet.Add(item);
						int num5 = elementArray.Length;
						if (num3 + 1L >= num5)
						{
							break;
						}
						num3++;
						num4 = (uint)num5;
					}
				}
			}
			TElement[] array = new TElement[num + addCapacity];
			_elementArray.CopyTo(array, 0);
			if (addCapacity >= 1)
			{
				long num6 = (uint)num;
				uint num7 = (uint)num;
				uint num8 = (uint)num;
				long num9 = (uint)addCapacity;
				while (true)
				{
					TElement val = UnityEngine.Object.Instantiate(_elementPrefab, _elementRoot);
					InitializeElementView(val);
					if ((uint)num6 >= (uint)array.Length)
					{
						throw new IndexOutOfRangeException();
					}
					array[num7] = val;
					GameObject gameObject = val.gameObject;
					TElement elementPrefab = _elementPrefab;
					gameObject.name = $"{elementPrefab.name}_{(int)num8}";
					_elementStack.Push(val);
					bool flag2 = _pooledElementSet.Add(val);
					if (num9 == 1L)
					{
						break;
					}
					num6++;
					num7++;
					num8++;
					num9 += -1L;
				}
				_elementArray = array;
				_createdCount += addCapacity;
			}
			else
			{
				_elementArray = array;
				_createdCount += addCapacity;
			}
		}

		private void InitializeElementView(TElement view)
		{
			view.SetActive(isActive: false);
			OnInitializeElementView(view);
		}

		protected virtual void OnInitializeElementView(TElement view)
		{
		}

		private async UniTask AddCapacityAsync(int addCapacity, CancellationToken ct)
		{
			if (_isInstantiating)
			{
				return;
			}
			TElement elementPrefab = _elementPrefab;
			Transform elementRoot = _elementRoot;
			_isInstantiating = true;
			TElement[] array = await UnityEngine.Object.InstantiateAsync(original: elementPrefab, count: addCapacity, parent: elementRoot, position: Vector3.zero, rotation: Quaternion.identity, cancellationToken: ct);
			if (ct.IsCancellationRequested)
			{
				return;
			}
			int num = _elementArray.Length;
			TElement[] array2 = new TElement[addCapacity + num];
			_elementArray.CopyTo(array2, 0);
			int num2 = addCapacity;
			if (num2 >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					TElement val = array[(nint)num3];
					InitializeElementView(val);
					array2[num + num4] = val;
					GameObject gameObject = val.gameObject;
					TElement elementPrefab2 = _elementPrefab;
					gameObject.name = $"{elementPrefab2.name}_{num + num4}";
					_elementStack.Push(val);
					_pooledElementSet.Add(val);
					num2 = addCapacity;
					if (num4 + 1 >= num2)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			int createdCount = _createdCount;
			_elementArray = array2;
			_createdCount = createdCount + num2;
			_isInstantiating = false;
		}
	}
}
