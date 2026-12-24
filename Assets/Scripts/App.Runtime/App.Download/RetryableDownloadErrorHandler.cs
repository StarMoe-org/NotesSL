using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.Generic;
using App.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Fwk.Download;
using Fwk.GameLoop;
using Fwk.Generic;
using Fwk.Input;
using Fwk.UI;
using Fwk.Utility;

namespace App.Download
{
	public class RetryableDownloadErrorHandler : IDownloadErrorHandler
	{
	}
}
