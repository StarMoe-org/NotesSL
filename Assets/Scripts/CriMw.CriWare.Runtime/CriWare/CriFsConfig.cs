using System;

namespace CriWare
{
	[Serializable]
	public class CriFsConfig
	{
		public int numberOfLoaders = 16;

		public int numberOfBinders = 8;

		public int numberOfInstallers = 2;

		public int installBufferSize;

		public int maxPath;

		public string userAgentString;

		public bool minimizeFileDescriptorUsage;

		public bool enableCrcCheck;

		public int androidDeviceReadBitrate;

		public CriFsConfig()
		{
			int defaultInstallBufferSize = CriFsPlugin.defaultInstallBufferSize;
			userAgentString = "";
			installBufferSize = (int)((uint)((defaultInstallBufferSize >= 0) ? defaultInstallBufferSize : (defaultInstallBufferSize + 1023)) >> 10 << 10) >> 10;
			maxPath = 256;
			androidDeviceReadBitrate = 50000000;
		}
	}
}
