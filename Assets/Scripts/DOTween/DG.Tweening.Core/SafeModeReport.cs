namespace DG.Tweening.Core
{
	internal struct SafeModeReport
	{
		internal enum SafeModeReportType
		{
			Unset,
			TargetOrFieldMissing,
			Callback,
			StartupFailure
		}

		public int totMissingTargetOrFieldErrors { get; private set; }

		public int totCallbackErrors { get; private set; }

		public int totStartupErrors { get; private set; }

		public int totUnsetErrors { get; private set; }

		public void Add(SafeModeReportType type)
		{
			int num = totMissingTargetOrFieldErrors;
			int num2 = totStartupErrors;
			int num3 = totUnsetErrors;
			int num4 = totCallbackErrors;
			switch (type)
			{
			case SafeModeReportType.Callback:
				totCallbackErrors = type switch
				{
					SafeModeReportType.TargetOrFieldMissing => num, 
					SafeModeReportType.StartupFailure => num2, 
					SafeModeReportType.Callback => num4, 
					_ => num3, 
				} + 1;
				break;
			default:
				totUnsetErrors = type switch
				{
					SafeModeReportType.TargetOrFieldMissing => num, 
					SafeModeReportType.StartupFailure => num2, 
					SafeModeReportType.Callback => num4, 
					_ => num3, 
				} + 1;
				break;
			case SafeModeReportType.StartupFailure:
				totStartupErrors = type switch
				{
					SafeModeReportType.TargetOrFieldMissing => num, 
					SafeModeReportType.StartupFailure => num2, 
					SafeModeReportType.Callback => num4, 
					_ => num3, 
				} + 1;
				break;
			case SafeModeReportType.TargetOrFieldMissing:
				totMissingTargetOrFieldErrors = type switch
				{
					SafeModeReportType.TargetOrFieldMissing => num, 
					SafeModeReportType.StartupFailure => num2, 
					SafeModeReportType.Callback => num4, 
					_ => num3, 
				} + 1;
				break;
			}
		}
	}
}
