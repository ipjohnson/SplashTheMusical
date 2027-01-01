using SplashTheMusical.Text;

namespace SplashTheMusical.Rendering;

/// <summary>Breaks a plain text into lines that fit a width, for the frame and the enhanced layouts.</summary>
internal static class WrappedText
{
	/// <summary>
	/// The lines of <paramref name="text"/>, each as wide as <paramref name="width"/> at most. A <c>br</c> tag starts a
	/// line, unless <paramref name="tags"/> is false, as in a text whose tags are characters to show. A word wider than the
	/// width is broken between two characters. A blank text has no lines.
	/// </summary>
	public static List<string> Lines(string? text, double width, in FontSpec font, ITextMeasurer measurer, Checkpoint checkpoint, bool tags = true)
	{
		var lines = new List<string>();
		if (string.IsNullOrWhiteSpace(text))
		{
			return lines;
		}

		if (!tags)
		{
			AddLines(lines, text, width, font, measurer, checkpoint);
			return lines;
		}

		foreach (var part in MermaidText.SplitBreaks(text))
		{
			AddLines(lines, part, width, font, measurer, checkpoint);
		}

		return lines;
	}

	private static void AddLines(List<string> lines, ReadOnlySpan<char> part, double width, in FontSpec font, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		var line = "";
		var at = 0;
		while (at < part.Length)
		{
			if (IsSpace(part[at]))
			{
				at++;
				continue;
			}

			checkpoint.Check();
			var start = at;
			while (at < part.Length && !IsSpace(part[at]))
			{
				at++;
			}

			var word = part[start..at];
			var whole = Fitting(word, width, font, measurer, checkpoint) == word.Length;
			if (line.Length > 0)
			{
				var longer = string.Concat(line, " ", word);
				if (whole && measurer.Measure(longer, font).Width <= width)
				{
					line = longer;
					continue;
				}

				lines.Add(line);
			}

			while (!whole)
			{
				var length = Fitting(word, width, font, measurer, checkpoint);
				if (length == word.Length)
				{
					break;
				}

				lines.Add(word[..length].ToString());
				word = word[length..];
			}

			line = word.ToString();
		}

		if (line.Length > 0)
		{
			lines.Add(line);
		}
	}

	/// <summary>The width of the widest of <paramref name="lines"/>.</summary>
	public static double Widest(List<string> lines, in FontSpec font, ITextMeasurer measurer)
	{
		var widest = 0.0;
		foreach (var line in lines)
		{
			widest = Math.Max(widest, measurer.Measure(line, font).Width);
		}

		return widest;
	}

	/// <summary>The length of the longest start of <paramref name="word"/> that fits, which is one character at least.</summary>
	private static int Fitting(ReadOnlySpan<char> word, double width, in FontSpec font, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		var end = 0;
		while (end < word.Length)
		{
			checkpoint.Check();
			var next = end + (char.IsHighSurrogate(word[end]) && end + 1 < word.Length ? 2 : 1);
			if (end > 0 && measurer.Measure(word[..next], font).Width > width)
			{
				return end;
			}

			end = next;
		}

		return end;
	}

	private static bool IsSpace(char c) => c is ' ' or '\t' or '\r' or '\n';
}
