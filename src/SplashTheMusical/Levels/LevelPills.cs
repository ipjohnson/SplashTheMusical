namespace SplashTheMusical.Levels;

/// <summary>The pills of a row whose name is a template, such as an OpenAPI path or the address of an AsyncAPI channel.</summary>
internal static class LevelPills
{
	/// <summary>Each <c>{param}</c> of <paramref name="template"/>, once.</summary>
	public static List<string> Of(string template)
	{
		var pills = new List<string>();
		var at = 0;
		while (at < template.Length)
		{
			var open = template.IndexOf('{', at);
			var close = open < 0 ? -1 : template.IndexOf('}', open);
			if (close < 0)
			{
				break;
			}

			var pill = template[open..(close + 1)];
			if (!pills.Contains(pill))
			{
				pills.Add(pill);
			}

			at = close + 1;
		}

		return pills;
	}
}
