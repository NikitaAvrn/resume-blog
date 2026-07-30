using System;
using System.Text.Json;

namespace Resunet.Service
{
	public class Localization
	{
		public static Dictionary<string, Localization> Languages = new Dictionary<string, Localization>()
		{
			{ "ru", new Localization("ru") },
            { "en", new Localization("en") },
        };

		private Dictionary<string, string> labels = new Dictionary<string, string>();

		public Localization(string language)
		{
			using (StreamReader r = new StreamReader("./Localizations/label-" + language + ".json"))
			{
				string json = r.ReadToEnd();
				this.labels = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new Dictionary<string, string>();
			}
		}

		public string GetLabel(string label, string def = "")
		{
			if (this.labels.ContainsKey(label))
				return this.labels[label];
			return def;
		}
	}
}

