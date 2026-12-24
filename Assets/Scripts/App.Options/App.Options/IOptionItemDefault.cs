namespace App.Options
{
	public interface IOptionItemDefault
	{
		int PresetId { get; }

		OptionItemType OptionItemType { get; }

		string ValueString { get; }

		int AddedOptionVersion { get; }
	}
}
