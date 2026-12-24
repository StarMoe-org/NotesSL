using System;
using System.Threading.Tasks;

namespace ReNotes
{
	/// <summary>
	/// The browser build (WebGL). There are no threads, and "files" are the page's memory: settings and master data under
	/// persistentDataPath are kept between visits (IndexedDB), downloaded bundles only as long as the page is open
	/// (<see cref="SessionFolder"/>); after that the browser's own cache has them.
	/// </summary>
	public static class ReNotesWeb
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		public static bool Active => true;
#else
		public static bool Active => false;
#endif

		public const string SessionFolder = "/tmp/renotes";

		/// <summary>Task.Run; in the browser the work is done right here.</summary>
		public static Task Start(Action work)
		{
			if (!Active) return Task.Run(work);
			work();
			return Task.CompletedTask;
		}
	}
}
