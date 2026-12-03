namespace SplashTheMusical.Layout.Swimlane;

/// <summary>
/// <c>String.prototype.localeCompare</c> without arguments, which V8 answers with ICU's collator for <c>en-US</c>: the
/// CLDR root order at tertiary strength with punctuation not ignored. For ASCII it compares the characters' primary
/// weights, in which a letter and its capital are equal, and then their case, lower before upper. A character outside
/// ASCII is weighed after every ASCII one by its code unit, which places it but does not reproduce ICU's order of
/// accented letters.
/// </summary>
internal static class JsCollation
{
	private const string AsciiOrder = " _-,;:!?.'\"()[]{}@*/\\&#%`^+<=>|~$0123456789abcdefghijklmnopqrstuvwxyz";

	private static readonly int[] AsciiPrimary = BuildPrimary();

	public static int Compare(string? a, string? b)
	{
		a ??= "undefined";
		b ??= "undefined";
		var shared = Math.Min(a.Length, b.Length);
		for (var i = 0; i < shared; i++)
		{
			var difference = Primary(a[i]) - Primary(b[i]);
			if (difference != 0)
			{
				return Math.Sign(difference);
			}
		}

		if (a.Length != b.Length)
		{
			return a.Length < b.Length ? -1 : 1;
		}

		for (var i = 0; i < a.Length; i++)
		{
			var difference = Tertiary(a[i]) - Tertiary(b[i]);
			if (difference != 0)
			{
				return Math.Sign(difference);
			}
		}

		return 0;
	}

	private static int Primary(char c) => c < 128 ? AsciiPrimary[c] : 1000 + c;

	private static int Tertiary(char c) => c is >= 'A' and <= 'Z' ? 1 : 0;

	private static int[] BuildPrimary()
	{
		var primary = new int[128];
		for (var c = 0; c < 128; c++)
		{
			primary[c] = c < ' ' ? c - 128 : AsciiOrder.IndexOf(char.ToLowerInvariant((char)c), StringComparison.Ordinal);
		}

		primary[127] = -1;
		return primary;
	}
}
