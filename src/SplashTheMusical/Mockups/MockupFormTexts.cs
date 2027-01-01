using System.Text;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

/// <summary>The texts of the form that <see cref="MockupFromSchema"/> writes: a field's name in words, and a text cut to its box.</summary>
internal static class MockupFormTexts
{
	/// <summary>The family the presets draw a form's text in.</summary>
	private const string Family = "sans-serif";

	/// <summary>A name in capitals of at most this many letters is an abbreviation, such as <c>ISBN</c>.</summary>
	private const int Abbreviation = 5;

	/// <summary>
	/// The name of a field or a schema in words, such as <c>Shipping address</c> for <c>shippingAddress</c>,
	/// <c>Postal code</c> for <c>postal_code</c> and <c>Customer ID</c> for <c>customerId</c>. An abbreviation in
	/// capitals stays as it is written.
	/// </summary>
	public static string Words(string name)
	{
		var (anyLower, separated) = (false, false);
		foreach (var c in name)
		{
			anyLower |= char.IsLower(c);
			separated |= IsSeparator(c);
		}

		var shouted = !anyLower && (separated || name.Length > Abbreviation);
		var words = new StringBuilder(name.Length + 4);
		var start = 0;
		for (var i = 0; i <= name.Length; i++)
		{
			if (i < name.Length && !IsSeparator(name[i]) && (i == start || !StartsWord(name, i)))
			{
				continue;
			}

			AddWord(words, name.Substring(start, i - start), shouted);
			start = i < name.Length && IsSeparator(name[i]) ? i + 1 : i;
		}

		return words.Length > 0 ? words.ToString() : name;
	}

	private static bool IsSeparator(char c) => c is '_' or '-' or '.' or '/' or ':' or '$' or '@' or '#' || char.IsWhiteSpace(c);

	// InauguralSwim has no lowering of char.IsUpper.
	private static bool IsCapital(char c) => !char.IsLower(c) && char.ToLowerInvariant(c) != c;

	// A capital starts a word after a small letter or a digit, and as the last of several capitals when a word of small
	// letters follows it, as the P of URLPath does. The s of IDs is no such word.
	private static bool StartsWord(string name, int at)
	{
		if (!IsCapital(name[at]))
		{
			return false;
		}

		if (!IsCapital(name[at - 1]))
		{
			return true;
		}

		return at + 1 < name.Length && char.IsLower(name[at + 1])
			&& !(name[at + 1] == 's' && (at + 2 == name.Length || !char.IsLower(name[at + 2])));
	}

	private static void AddWord(StringBuilder words, string word, bool shouted)
	{
		if (word.Length == 0)
		{
			return;
		}

		var small = word.ToLowerInvariant();
		var written = small is "id" or "url" or "uri" ? small.ToUpperInvariant()
			: !shouted && word.Length > 1 && IsCapital(word[0]) && IsCapital(word[1]) ? word
			: small;
		if (words.Length == 0)
		{
			words.Append(written.Substring(0, 1).ToUpperInvariant()).Append(written, 1, written.Length - 1);
			return;
		}

		words.Append(' ').Append(written);
	}

	/// <summary>Words that go on a sentence, with the first letter small unless it starts an abbreviation.</summary>
	public static string Continued(string words) =>
		words.Length == 0 || (words.Length > 1 && IsCapital(words[1]))
			? words
			: words.Substring(0, 1).ToLowerInvariant() + words.Substring(1);

	/// <summary>The first paragraph of a text on one line, or <c>null</c> when it has none.</summary>
	public static string? Paragraph(string? text)
	{
		if (text is null)
		{
			return null;
		}

		var paragraph = new StringBuilder();
		var breaks = 0;
		var space = false;
		foreach (var c in text)
		{
			if (char.IsWhiteSpace(c))
			{
				breaks += c == '\n' ? 1 : 0;
				space = true;
				continue;
			}

			if (paragraph.Length > 0)
			{
				if (breaks > 1)
				{
					break;
				}

				if (space)
				{
					paragraph.Append(' ');
				}
			}

			paragraph.Append(c);
			breaks = 0;
			space = false;
		}

		return paragraph.Length == 0 ? null : paragraph.ToString();
	}

	/// <summary>
	/// <paramref name="text"/> with each run of white space as one space, cut with an ellipsis where a box of
	/// <paramref name="width"/> pixels would cut it: a word wider than the box, and what follows the last of
	/// <paramref name="lines"/> lines.
	/// </summary>
	public static string Fit(string text, double size, double width, int lines = int.MaxValue, bool bold = false)
	{
		var font = new FontSpec(Family, size, bold ? 700 : 400);
		var fitted = new StringBuilder(text.Length);
		var line = "";
		var count = 1;
		foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
		{
			var joined = line.Length == 0 ? word : $"{line} {word}";
			if (Width(joined, font) <= width)
			{
				line = joined;
				continue;
			}

			if (count == lines)
			{
				return fitted.Append(Cut(joined, font, width)).ToString();
			}

			if (line.Length > 0)
			{
				fitted.Append(line).Append(' ');
				count++;
			}

			line = Width(word, font) <= width ? word : Cut(word, font, width);
		}

		return fitted.Append(line).ToString();
	}

	/// <summary>A password cut to the dots that a box of <paramref name="width"/> pixels has room for, one for each character.</summary>
	public static string FitDots(string text, double size, double width)
	{
		var most = Math.Max(1, (int)(width / Width("•", size)));
		if (text.Length <= most)
		{
			return text;
		}

		var end = char.IsHighSurrogate(text[most - 1]) ? most - 1 : most;
		return text.Substring(0, end);
	}

	/// <summary>The width of <paramref name="text"/> on one line.</summary>
	public static double Width(string text, double size) => Width(text, new FontSpec(Family, size));

	private static double Width(string text, FontSpec font) => TextMeasurer.Default.Measure(text, font).Width;

	/// <summary>The most of the start of <paramref name="text"/> that fits with an ellipsis after it.</summary>
	private static string Cut(string text, FontSpec font, double width)
	{
		var (least, most) = (0, text.Length);
		while (least < most)
		{
			var middle = (least + most + 1) / 2;
			if (Width(text.Substring(0, middle) + MockupTexts.Ellipsis, font) <= width)
			{
				least = middle;
			}
			else
			{
				most = middle - 1;
			}
		}

		if (least > 0 && char.IsHighSurrogate(text[least - 1]))
		{
			least--;
		}

		return text.Substring(0, least).TrimEnd() + MockupTexts.Ellipsis;
	}
}
