using System;
using System.Collections.Generic;
using App.Options;
using MessagePack.Formatters;

namespace MessagePack
{
	internal class GeneratedMessagePackResolver : IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			internal static readonly IMessagePackFormatter<T> Formatter;

			static FormatterCache()
			{
				object formatter = GeneratedMessagePackResolverGetFormatterHelper.GetFormatter(typeof(T));
				if (formatter != null)
				{
					if (!(formatter is IMessagePackFormatter<T> formatter2))
					{
						throw new InvalidCastException();
					}
					Formatter = formatter2;
					if (!(formatter is IMessagePackFormatter<T>))
					{
						throw new InvalidCastException();
					}
				}
			}
		}

		private static class GeneratedMessagePackResolverGetFormatterHelper
		{
			private static readonly Dictionary<Type, int> closedTypeLookup = new Dictionary<Type, int>(3)
			{
				{
					typeof(Dictionary<int, string>),
					0
				},
				{
					typeof(OptionData),
					1
				},
				{
					typeof(OptionPresetData),
					2
				}
			};

			internal static object GetFormatter(Type t)
			{
				if (closedTypeLookup.TryGetValue(t, out var value))
				{
					switch (value)
					{
					case 0:
						return new DictionaryFormatter<int, string>();
					case 1:
						return new App.Options.OptionDataFormatter();
					case 2:
						return new App.Options.OptionPresetDataFormatter();
					}
				}
				return null;
			}
		}

		internal class App
		{
			internal class Options
			{
				internal sealed class OptionDataFormatter : IMessagePackFormatter<OptionData>, IMessagePackFormatter
				{
					public void Serialize(ref MessagePackWriter writer, OptionData value, MessagePackSerializerOptions options)
					{
						if (value != null)
						{
							IFormatterResolver resolver = options.Resolver;
							writer.WriteArrayHeader(6);
							writer.Write(value.CurrentPresetIndex);
							resolver.GetFormatterWithVerify<OptionPresetData>().Serialize(ref writer, value.Preset1, options);
							resolver.GetFormatterWithVerify<OptionPresetData>().Serialize(ref writer, value.Preset2, options);
							resolver.GetFormatterWithVerify<OptionPresetData>().Serialize(ref writer, value.Preset3, options);
							writer.Write(value.OptionVersion);
							writer.Write(value.IsQualitySettingSynced);
						}
						else
						{
							writer.WriteNil();
						}
					}

					public OptionData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
					{
						OptionData optionData;
						if (reader.TryReadNil())
						{
							optionData = null;
						}
						else
						{
							options.Security.DepthStep(ref reader);
							IFormatterResolver resolver = options.Resolver;
							int num = reader.ReadArrayHeader();
							optionData = new OptionData();
							if (num >= 1)
							{
								int num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 2:
										optionData.Preset2 = resolver.GetFormatterWithVerify<OptionPresetData>().Deserialize(ref reader, options);
										break;
									case 1:
										optionData.Preset1 = resolver.GetFormatterWithVerify<OptionPresetData>().Deserialize(ref reader, options);
										break;
									case 0:
										optionData.CurrentPresetIndex = reader.ReadInt32();
										break;
									case 5:
										optionData.IsQualitySettingSynced = reader.ReadBoolean();
										break;
									default:
										reader.Skip();
										break;
									case 4:
										optionData.OptionVersion = reader.ReadInt32();
										break;
									case 3:
										optionData.Preset3 = resolver.GetFormatterWithVerify<OptionPresetData>().Deserialize(ref reader, options);
										break;
									}
									if (num2 + 1 == num)
									{
										break;
									}
									num2++;
								}
								reader.Depth += -1;
							}
							else
							{
								reader.Depth += -1;
							}
						}
						return optionData;
					}
				}

				internal sealed class OptionPresetDataFormatter : IMessagePackFormatter<OptionPresetData>, IMessagePackFormatter
				{
					public void Serialize(ref MessagePackWriter writer, OptionPresetData value, MessagePackSerializerOptions options)
					{
						if (value != null)
						{
							IFormatterResolver resolver = options.Resolver;
							writer.WriteArrayHeader(2);
							resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.PresetName, options);
							resolver.GetFormatterWithVerify<Dictionary<int, string>>().Serialize(ref writer, value.Values, options);
						}
						else
						{
							writer.WriteNil();
						}
					}

					public OptionPresetData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
					{
						OptionPresetData optionPresetData;
						if (reader.TryReadNil())
						{
							optionPresetData = null;
						}
						else
						{
							options.Security.DepthStep(ref reader);
							IFormatterResolver resolver = options.Resolver;
							int num = reader.ReadArrayHeader();
							optionPresetData = new OptionPresetData();
							if (num >= 1)
							{
								int num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										optionPresetData.PresetName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
										break;
									default:
										reader.Skip();
										break;
									case 1:
										optionPresetData.Values = resolver.GetFormatterWithVerify<Dictionary<int, string>>().Deserialize(ref reader, options);
										break;
									}
									if (num2 + 1 == num)
									{
										break;
									}
									num2++;
								}
								reader.Depth += -1;
							}
							else
							{
								reader.Depth += -1;
							}
						}
						return optionPresetData;
					}
				}
			}
		}

		public static readonly IFormatterResolver Instance = new GeneratedMessagePackResolver();

		private GeneratedMessagePackResolver()
		{
		}

		public IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.Formatter;
		}
	}
}
