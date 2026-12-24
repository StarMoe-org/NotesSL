using System;

namespace ReNotes
{
	/// <summary>A server answered with an error status, or not at all (<see cref="Code"/> 0).</summary>
	public sealed class ReNotesHttpException : Exception
	{
		public readonly long Code;
		public readonly string Url;

		public ReNotesHttpException(string url, long code, string error) : base($"HTTP {code} {error}")
		{
			Url = url;
			Code = code;
		}
	}
}
