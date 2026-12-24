using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;

namespace FTLiveSimulator
{
	public static class SsRootDeserializer
	{
		public static SsRoot Deserialize(byte[] jsonBytes)
		{
			if (jsonBytes != null)
			{
				return Deserialize(Encoding.UTF8.GetString(jsonBytes));
			}
			throw new ArgumentNullException("jsonBytes");
		}

		public static SsRoot Deserialize(string json)
		{
			if (json != null)
			{
				return ReadRoot(JObject.Parse(json));
			}
			throw new ArgumentNullException("json");
		}

		private static SsRoot ReadRoot(JObject root)
		{
			SsRoot ssRoot = new SsRoot();
			JToken jToken = root["score"];
			if (jToken != null)
			{
				if (!(jToken is JObject))
				{
					return ssRoot;
				}
				ssRoot.Score = ReadScore(jToken as JObject);
			}
			return ssRoot;
		}

		private static SsScore ReadScore(JObject score)
		{
			SsScore ssScore = new SsScore();
			JToken jToken = score["events"];
			if (jToken != null && jToken is JObject)
			{
				ssScore.Events = ReadEvents(jToken as JObject);
			}
			JToken jToken2 = score["notes"];
			if (jToken2 != null)
			{
				if (!(jToken2 is JArray))
				{
					return ssScore;
				}
				JArray jArray = jToken2 as JArray;
				ssScore.Notes = new List<SsNote>(jArray.Count);
				{
					foreach (JToken item in jArray)
					{
						List<SsNote> notes = ssScore.Notes;
						if (item != null)
						{
							bool flag = item is JObject;
							if (!flag)
							{
								throw new InvalidCastException();
							}
							JObject jObject = item as JObject;
							if (!flag)
							{
								throw new InvalidCastException();
							}
						}
						notes.Add(ReadNote(item as JObject));
					}
					return ssScore;
				}
			}
			return ssScore;
		}

		private static SsEvents ReadEvents(JObject events)
		{
			SsEvents ssEvents = new SsEvents();
			JToken jToken = events["bpm"];
			if (jToken != null && jToken is JArray)
			{
				foreach (JToken item in jToken as JArray)
				{
					List<SsBpm> bpm = ssEvents.Bpm;
					int t = (int)item["t"];
					float bpm2 = (float)item["bpm"];
					bpm.Add(new SsBpm
					{
						T = t,
						Bpm = bpm2
					});
				}
			}
			JToken jToken2 = events["sig"];
			if (jToken2 != null && jToken2 is JArray)
			{
				foreach (JToken item2 in jToken2 as JArray)
				{
					JToken jToken3 = item2["sig"];
					if (jToken3 != null)
					{
						bool flag = jToken3 is JArray;
						if (!flag)
						{
							throw new InvalidCastException();
						}
						JArray jArray = jToken3 as JArray;
						if (!flag)
						{
							throw new InvalidCastException();
						}
					}
					JArray jArray2 = jToken3 as JArray;
					List<SsSig> sig = ssEvents.Sig;
					int t2 = (int)item2["t"];
					int numerator = (int)jArray2[0];
					int denominator = (int)jArray2[1];
					sig.Add(new SsSig
					{
						T = t2,
						Numerator = numerator,
						Denominator = denominator
					});
				}
			}
			JToken jToken4 = events["skill"];
			if (jToken4 != null && jToken4 is JArray)
			{
				foreach (JToken item3 in jToken4 as JArray)
				{
					ssEvents.Skill.Add((int)item3);
				}
			}
			JToken jToken5 = events["fever"];
			if (jToken5 != null && jToken5 is JArray)
			{
				foreach (JToken item4 in jToken5 as JArray)
				{
					if (item4 != null)
					{
						bool flag2 = item4 is JArray;
						if (!flag2)
						{
							throw new InvalidCastException();
						}
						JArray jArray3 = item4 as JArray;
						if (!flag2)
						{
							throw new InvalidCastException();
						}
					}
					JArray jArray4 = item4 as JArray;
					List<int[]> fever = ssEvents.Fever;
					int[] array = new int[2]
					{
						(int)jArray4[0],
						0
					};
					int num = (int)jArray4[1];
					if ((uint)array.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					array[1] = num;
					fever.Add(array);
				}
			}
			JToken jToken6 = events["call"];
			if (jToken6 != null)
			{
				if (!(jToken6 is JArray))
				{
					return ssEvents;
				}
				{
					foreach (JToken item5 in jToken6 as JArray)
					{
						SsCall ssCall = new SsCall();
						ssCall.T = (int)item5["t"];
						JArray jArray5 = (JArray)item5["timing"];
						ssCall.Timing = new int[jArray5.Count];
						long num2 = 0L;
						int num3 = 0;
						while (num2 < jArray5.Count)
						{
							ssCall.Timing[(nint)num2] = (int)jArray5[num3];
							num2++;
							num3++;
						}
						ssEvents.Call.Add(ssCall);
					}
					return ssEvents;
				}
			}
			return ssEvents;
		}

		private static SsNote ReadNote(JObject n)
		{
			SsNote ssNote = new SsNote();
			JToken jToken = n["type"];
			if (jToken != null && jToken.Type == JTokenType.String)
			{
				ssNote.Type = ParseType((string?)jToken);
			}
			if (n["t"] != null)
			{
				ssNote.T = (int)n["t"];
			}
			JToken jToken2 = n["pos"];
			if (jToken2 != null)
			{
				if (jToken2.Type == JTokenType.String)
				{
					if (!((string?)jToken2 == "auto"))
					{
						ssNote.Pos = (float)jToken2;
					}
					else
					{
						ssNote.PosAuto = true;
					}
				}
				else
				{
					ssNote.Pos = (float)jToken2;
				}
			}
			if (n["size"] != null)
			{
				ssNote.Size = (float)n["size"];
			}
			if (n["crit"] != null)
			{
				ssNote.Crit = (bool)n["crit"];
			}
			JToken jToken3 = n["dir"];
			if (jToken3 != null && jToken3.Type == JTokenType.String)
			{
				ssNote.Dir = ParseFlickDir((string?)jToken3);
			}
			JToken jToken4 = n["ease"];
			if (jToken4 != null)
			{
				SsEase easeR;
				if (jToken4.Type != JTokenType.Array)
				{
					easeR = (ssNote.EaseL = ParseEase((string?)jToken4));
				}
				else
				{
					if (!(jToken4 is JArray))
					{
						throw new InvalidCastException();
					}
					JArray jArray = jToken4 as JArray;
					ssNote.EaseL = ParseEase((string?)jArray[0]);
					easeR = ParseEase((string?)jArray[1]);
				}
				ssNote.EaseR = easeR;
			}
			if (n["visible"] != null)
			{
				ssNote.Visible = (bool)n["visible"];
			}
			JToken jToken5 = n["alpha"];
			if (jToken5 != null && jToken5.Type == JTokenType.String)
			{
				ssNote.Alpha = ParseFade((string?)jToken5);
			}
			JToken jToken6 = n["node"];
			if (jToken6 != null)
			{
				if (!(jToken6 is JArray))
				{
					return ssNote;
				}
				JArray jArray2 = jToken6 as JArray;
				ssNote.Node = new List<SsNote>(jArray2.Count);
				{
					foreach (JToken item in jArray2)
					{
						List<SsNote> node = ssNote.Node;
						if (item != null)
						{
							bool flag = item is JObject;
							if (!flag)
							{
								throw new InvalidCastException();
							}
							JObject jObject = item as JObject;
							if (!flag)
							{
								throw new InvalidCastException();
							}
						}
						node.Add(ReadNote(item as JObject));
					}
					return ssNote;
				}
			}
			return ssNote;
		}

		private static SsNoteType ParseType(string s)
		{
			return s switch
			{
				"tap" => SsNoteType.Tap, 
				"flick" => SsNoteType.Flick, 
				"trace" => SsNoteType.Trace, 
				"long" => SsNoteType.Long, 
				"guide" => SsNoteType.Guide, 
				"node" => SsNoteType.Node, 
				_ => throw new InvalidOperationException(".ss: 未知のノーツ種別 \"" + s + "\""), 
			};
		}

		private static SsFlickDir ParseFlickDir(string s)
		{
			return s switch
			{
				"up" => SsFlickDir.Up, 
				"left" => SsFlickDir.Left, 
				"right" => SsFlickDir.Right, 
				"down" => SsFlickDir.Down, 
				_ => throw new InvalidOperationException(".ss: 未知のフリック方向 \"" + s + "\""), 
			};
		}

		private static SsEase ParseEase(string s)
		{
			return s switch
			{
				"linear" => SsEase.Linear, 
				"in" => SsEase.EaseIn, 
				"out" => SsEase.EaseOut, 
				_ => throw new InvalidOperationException(".ss: 未知のイーズ \"" + s + "\""), 
			};
		}

		private static SsFadeType ParseFade(string s)
		{
			int num;
			switch (s)
			{
			case "none":
				return SsFadeType.None;
			case "in":
				return SsFadeType.FadeIn;
			case "out":
				num = 2;
				break;
			default:
				num = 0;
				break;
			}
			return (SsFadeType)(num & 0xFF);
		}
	}
}
