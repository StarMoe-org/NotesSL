using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Cpp2CS;
using Cpp2CS.Layouts;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Master;
using UnityEngine;

namespace Fwk.Local
{
	public abstract class LocalDataLoaderBase<T, TLocalData> : IDisposable, ILocalDataWriter, ILocalDataReader where T : LocalDataLoaderBase<T, TLocalData>, new() where TLocalData : new()
	{
		private readonly UTF8Encoding _enc = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);

		private string _localStoragePath;

		private string _legacyStoragePath;

		private bool _isMainFileIntact;

		private int _backupInvalidationRequested;

		private int _backupInvalidationApplied;

		private int _nextSaveBackupInvalidation;

		private ICryptProvider _cryptProvider;

		private TLocalData _data;

		private bool _hasLoadQueue;

		private UniTask<TLocalData> _loadTask;

		private bool _hasSaveQueue;

		private UniTask _saveTask;

		private string _nextSaveDataJson;

		private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

		protected abstract string SaveFileName { get; }

		private string LocalStorageMigratedPath => _localStoragePath + ".migrated";

		public TLocalData Data => _data;

		private bool IsSaving { get; set; }

		private bool IsLoading { get; set; }

		public void Boot(ICryptProvider cryptProvider)
		{
			string path = LocalStorageRoot.GetPath();
			Boot(cryptProvider, path, LocalStorageRoot.GetLegacyPath(path));
		}

		internal void Boot(ICryptProvider cryptProvider, string rootPath, string legacyRootPath)
		{
			_cryptProvider = cryptProvider;
			_localStoragePath = GetLocalStoragePath(rootPath, SaveFileName);
			_legacyStoragePath = ((legacyRootPath == null) ? null : GetLocalStoragePath(legacyRootPath, SaveFileName));
		}

		private string GetLocalStoragePath(string rootPath, string fileName)
		{
			return string.Concat(rootPath + "/", this.Obfuscation("LocalData"), "/", this.Obfuscation(fileName));
		}

		private string Obfuscation(string str)
		{
			using SHA256 sHA = SHA256.Create();
			byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(str));
			StringBuilder stringBuilder = new StringBuilder();
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = 0;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new IndexOutOfRangeException();
					}
					StringBuilder stringBuilder2 = stringBuilder.Append(((byte)array[num4]).ToString("x2"));
					int num5 = array.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4++;
				}
			}
			return stringBuilder.ToString();
		}

		public virtual void OnUpdate()
		{
			if (!CanFileAccess())
			{
				return;
			}
			bool hasLoadQueue = _hasLoadQueue;
			bool hasSaveQueue = _hasSaveQueue;
			UniTask task;
			if (hasLoadQueue)
			{
				if (!hasSaveQueue)
				{
					CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
					_hasLoadQueue = false;
					task = LoadAsync(cancellationTokenSource.Token);
					goto IL_0101;
				}
			}
			else if (!hasSaveQueue)
			{
				return;
			}
			CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
			_hasSaveQueue = false;
			task = SaveAsync(cancellationTokenSource2.Token);
			IL_0101:
			task.Forget();
		}

		public void Dispose()
		{
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					_cancellationTokenSource = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			_cancellationTokenSource = null;
		}

		private bool CanFileAccess()
		{
			if (IsLoading && (uint)(_loadTask.Status + -1) > 2u)
			{
				return false;
			}
			if (IsSaving)
			{
				IUniTaskSource source = Unsafe.As<UniTask, Cysharp_Threading_Tasks_UniTask>(ref _saveTask).source;
				if (source == null)
				{
					return true;
				}
				UniTaskStatus status = source.GetStatus(Unsafe.As<UniTask, Cysharp_Threading_Tasks_UniTask>(ref _saveTask).token);
				if (status == UniTaskStatus.Succeeded)
				{
					return (byte)(status & (UniTaskStatus)0xFF) != 0;
				}
				return (uint)status >> 1 << 1 == 2;
			}
			return true;
		}

		public async UniTask LoadAsync(CancellationToken token = default(CancellationToken))
		{
			using CancellationTokenSource linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, _cancellationTokenSource.Token);
			if (_data != null)
			{
				return;
			}
			if (!CanFileAccess())
			{
				_hasLoadQueue = true;
				return;
			}
			IsLoading = true;
			try
			{
				_loadTask = UniTask.RunOnThreadPool(LoadFromStorage, true, linkedTokenSource.Token);
				_data = await _loadTask;
			}
			catch (OperationCanceledException)
			{
				token.ThrowIfCancellationRequested();
			}
			catch (Exception ex)
			{
				_data = new TLocalData();
				throw new LocalDataException("Failed to load local data. " + ex.Message, ex);
			}
			finally
			{
				_loadTask = default;
				IsLoading = false;
			}
		}

		private TLocalData LoadFromStorage()
		{
			bool flag = IsMigrationPending();
			string text = ((!flag) ? _localStoragePath : _legacyStoragePath);
			string text2 = text + "_bk";
			if (File.Exists(text))
			{
				TLocalData result;
				try
				{
					result = Load(text);
					Thread.MemoryBarrier();
				}
				catch (Exception ex)
				{
					Thread.MemoryBarrier();
					_isMainFileIntact = false;
					if (!File.Exists(text2))
					{
						throw;
					}
					try
					{
						result = Load(text2);
						Debug.LogWarning("Player data restored from backup. " + SaveFileName + " " + ex.Message);
					}
					catch (Exception ex2)
					{
						Debug.LogError("Player data backup load error. " + SaveFileName + " " + ex2.Message);
						throw;
					}
					return result;
				}
				_isMainFileIntact = !flag;
				return result;
			}
			Thread.MemoryBarrier();
			_isMainFileIntact = false;
			return new TLocalData();
		}

		private bool IsMigrationPending()
		{
			if (_legacyStoragePath == null)
			{
				return false;
			}
			if (File.Exists(LocalStorageMigratedPath))
			{
				return false;
			}
			return !File.Exists(_localStoragePath);
		}

		private void CompleteMigration()
		{
			if (_legacyStoragePath == null || File.Exists(LocalStorageMigratedPath))
			{
				return;
			}
			try
			{
				string localStorageMigratedPath = LocalStorageMigratedPath;
				RuntimeHelpers.RunClassConstructor(typeof(Path).TypeHandle);
				string directoryName = Path.GetDirectoryName(localStorageMigratedPath);
				if (directoryName != null)
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(directoryName);
				}
				File.WriteAllBytes(LocalStorageMigratedPath, Array.Empty<byte>());
			}
			catch (Exception ex)
			{
				Debug.LogError("Player data migration error. Can not create marker file. " + SaveFileName + " " + ex.Message);
				return;
			}
			DeleteLegacyFile(_legacyStoragePath);
			DeleteLegacyFile(_legacyStoragePath + "_bk");
			DeleteLegacyFile(_legacyStoragePath + ".tmp");
		}

		private void DeleteLegacyFile(string legacyFilePath)
		{
			try
			{
				if (File.Exists(legacyFilePath))
				{
					File.Delete(legacyFilePath);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Player data migration. Legacy file delete failed. " + SaveFileName + " " + ex.Message);
			}
		}

		private TLocalData Load(string filePath)
		{
			if (File.Exists(filePath))
			{
				try
				{
					byte[] array = File.ReadAllBytes(filePath);
					if (array.Length == 0)
					{
						throw new Exception("Empty save data.");
					}
					byte[] array2 = _cryptProvider.Decrypt(array);
					if (array2 == null)
					{
						throw new Exception("Cannot decode save data.");
					}
					if (array2.Length == 0)
					{
						throw new Exception("Cannot decode save data.");
					}
					string text = _enc.GetString(array2);
					if (string.IsNullOrEmpty(text))
					{
						throw new Exception("Cannot convert byte to json.");
					}
					TLocalData val = JsonUtility.FromJson<TLocalData>(text);
					if (val == null)
					{
						throw new Exception("Cannot convert json to save data.");
					}
					return val;
				}
				catch (Exception ex)
				{
					throw new Exception("Player data load error.\n" + ex.Message, ex);
				}
			}
			return new TLocalData();
		}

		public void Save()
		{
			SaveAsync().Forget();
		}

		public async UniTask SaveAsync(CancellationToken token = default(CancellationToken))
		{
			if (_data == null)
			{
				return;
			}
			if (!CanFileAccess())
			{
				_hasSaveQueue = true;
				_nextSaveDataJson = JsonUtility.ToJson(_data);
				_nextSaveBackupInvalidation = _backupInvalidationRequested;
				return;
			}
			CancellationTokenSource linkedTokenSource = null;
			CancellationToken saveToken;
			if (token == CancellationToken.None)
			{
				saveToken = _cancellationTokenSource.Token;
			}
			else
			{
				linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, _cancellationTokenSource.Token);
				saveToken = linkedTokenSource.Token;
			}
			string currentSaveDataJson;
			int backupInvalidation;
			if (_nextSaveDataJson != null)
			{
				currentSaveDataJson = _nextSaveDataJson;
				backupInvalidation = _nextSaveBackupInvalidation;
			}
			else
			{
				backupInvalidation = _backupInvalidationRequested;
				currentSaveDataJson = JsonUtility.ToJson(_data);
			}
			_nextSaveDataJson = null;
			bool deleteBackup = backupInvalidation != _backupInvalidationApplied;
			IsSaving = true;
			_saveTask = UniTask.RunOnThreadPool(() => Save(_localStoragePath, currentSaveDataJson, deleteBackup), true, saveToken);
			try
			{
				await _saveTask;
				_backupInvalidationApplied = backupInvalidation;
			}
			catch (OperationCanceledException)
			{
				token.ThrowIfCancellationRequested();
			}
			catch (Exception ex)
			{
				throw new LocalDataException("Failed to save local data. " + ex.Message, ex);
			}
			finally
			{
				_saveTask = default;
				IsSaving = false;
				linkedTokenSource?.Dispose();
			}
		}

		private void Save(string filePath, string saveDataJson, bool deleteBackup)
		{
			string directoryName = Path.GetDirectoryName(filePath);
			if (!Directory.Exists(directoryName) && directoryName != null)
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(directoryName);
			}
			byte[] array;
			Exception ex2;
			string message;
			string text;
			try
			{
				if (string.IsNullOrWhiteSpace(saveDataJson))
				{
					throw new Exception("Empty save data.");
				}
				byte[] bytes = _enc.GetBytes(saveDataJson);
				if (bytes.Length == 0)
				{
					throw new Exception("Cannot convert json to byte.");
				}
				array = _cryptProvider.Encrypt(bytes);
				if (array == null)
				{
					throw new Exception("Cannot encode save data.");
				}
				if (array.Length == 0)
				{
					throw new Exception("Cannot encode save data.");
				}
			}
			catch (Exception ex)
			{
				ex2 = ex;
				message = ex2.Message;
				text = "Player data save Error.\n";
				throw new Exception(text + message, ex2);
			}
			string text2 = filePath + ".tmp";
			string text3 = filePath + "_bk";
			WriteTempFile(text2, array);
			bool flag = File.Exists(filePath);
			try
			{
				if (flag && !deleteBackup)
				{
					bool isMainFileIntact = _isMainFileIntact;
					Thread.MemoryBarrier();
					if (isMainFileIntact)
					{
						try
						{
							File.Copy(filePath, text3, overwrite: true);
						}
						catch (Exception ex3)
						{
							Debug.LogError("Player data save error. Backup file copy failed. " + ex3.Message);
							LocalDataLoaderBase<T, TLocalData>.DeleteBackupFile(text3);
							if (!flag)
							{
								goto IL_02b2;
							}
							goto IL_029e;
						}
					}
				}
				if (flag)
				{
					goto IL_029e;
				}
				IL_02b2:
				File.Move(text2, filePath);
				goto IL_0309;
				IL_029e:
				File.Replace(text2, filePath, null);
			}
			catch (Exception ex4)
			{
				ex2 = ex4;
				DeleteTempFile(text2);
				message = ex2.Message;
				text = "Player data save error. Can not replace save file.\n";
				throw new Exception(text + message, ex2);
			}
			if (!deleteBackup)
			{
				goto IL_0318;
			}
			LocalDataLoaderBase<T, TLocalData>.DeleteBackupFile(text3);
			goto IL_0318;
			IL_0309:
			LocalDataLoaderBase<T, TLocalData>.DeleteBackupFile(text3);
			IL_0318:
			Thread.MemoryBarrier();
			_isMainFileIntact = true;
			CompleteMigration();
		}

		private static void WriteTempFile(string tempFilePath, byte[] cryptoBytes)
		{
			try
			{
				using FileStream fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
				fileStream.Write(cryptoBytes, 0, cryptoBytes.Length);
				fileStream.Flush(flushToDisk: true);
			}
			catch (Exception ex)
			{
				try
				{
				}
				catch (Exception)
				{
					goto IL_0191;
				}
				string message;
				if (ex != null && ex is IOException)
				{
					IOException ex3 = ex as IOException;
					int hResult = ex3.HResult;
					if (hResult == -2147024857 || hResult == -2147024784)
					{
						DeleteTempFile(tempFilePath);
						message = $"Player data save error. Storage full.\nCan not write temp file.\n0x{ex3.HResult:X8}\n{ex3.Message}";
						ex = ex3;
						throw new Exception(message, ex);
					}
				}
				IL_0191:
				DeleteTempFile(tempFilePath);
				message = "Player data save error.\nCan not write temp file.\n" + ex.Message;
				throw new Exception(message, ex);
			}
		}

		private static void DeleteTempFile(string tempFilePath)
		{
			try
			{
				if (File.Exists(tempFilePath))
				{
					File.Delete(tempFilePath);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Player data save error. Temp file delete failed. " + ex.Message);
			}
		}

		private static void DeleteBackupFile(string backupFilePath)
		{
			try
			{
				if (File.Exists(backupFilePath))
				{
					File.Delete(backupFilePath);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Player data save error. Backup file delete failed. " + ex.Message);
			}
		}
	}
}
