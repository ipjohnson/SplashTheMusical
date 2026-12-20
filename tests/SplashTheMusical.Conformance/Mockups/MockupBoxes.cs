using System.Globalization;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Conformance.Mockups;

/// <summary>
/// The boxes of a laid out mockup as lines, in the format tools/oracle/mockup.mjs writes Chromium's in: for each
/// element in document order its path, its tag and its border box from the canvas's corner, and for each line of a text
/// <c>#text</c> with the line's box. A hidden element is <c>none</c>, and nothing under it is listed.
/// </summary>
internal static class MockupBoxes
{
	public static List<string> Lines(MockupFrame frame)
	{
		var lines = new List<string>();
		Add(lines, frame.Texts, frame.Root, "/", 0, 0);
		return lines;
	}

	private static void Add(List<string> lines, MockupTexts texts, MockupNode node, string path, double originX, double originY)
	{
		var box = node.Box;
		var tag = node.Tag ?? "html";
		if (box.Hidden)
		{
			lines.Add($"{path} {tag} none");
			return;
		}

		var x = originX + box.X + box.ShiftX;
		var y = originY + box.Y + box.ShiftY;
		lines.Add(Line(path, tag, x, y, box.BoxWidth, box.BoxHeight));
		var index = 0;
		foreach (var child in node.Children)
		{
			if (child.Run < 0)
			{
				Add(lines, texts, child, $"{(path == "/" ? "" : path)}/{index++}", x, y);
				continue;
			}

			if (texts.HasRuns(child.Run))
			{
				AddRuns(lines, texts, child, node, path, x, y);
				continue;
			}

			var (_, height) = texts.Glyphs(texts.Font(child.Run));
			var ascent = texts.LineBox(child.Run).Ascent;
			var textLines = texts.Lines(child.Run, child.Box.BoxWidth);
			for (var i = 0; i < textLines.Count; i++)
			{
				var lineX = x + child.Box.X + Offset(child, textLines[i]);
				var lineY = y + child.Box.Y + textLines[i].Top + textLines[i].Baseline - ascent;
				lines.Add(Line(path, "#text", lineX, lineY, textLines[i].Width, height));

				// Chromium gives a text that an ellipsis cuts a second box, of the part it keeps.
				var line = texts.Text(child.Run).AsSpan(textLines[i].Start, textLines[i].Length);
				if (MockupLayoutStep.Cuts(child.Style) && texts.Kept(child.Run, textLines[i].Start, textLines[i].Length, child.Box.BoxWidth) is var kept and >= 0)
				{
					lines.Add(Line(path, "#text", lineX, lineY, texts.Width(child.Run, line[..kept]), height));
				}
			}
		}
	}

	/// <summary>Where a line starts in its text's box, as its text-align places it. A line wider than its box starts at the box's start.</summary>
	private static double Offset(MockupNode text, MockupLine line)
	{
		var spare = Math.Max(0, text.Box.BoxWidth - line.Width);
		return text.Style.TextAlign switch
		{
			MockupTextAlign.Center => spare / 2,
			MockupTextAlign.Right => spare,
			_ => 0,
		};
	}

	/// <summary>
	/// A text of runs as Chromium's page has it, a text node for each part of the element's own text and an inline
	/// element for each run: first the box of each line of each text node of <paramref name="holder"/>, then for each
	/// of its runs that has text the run's box, which holds its parts on every line, and what the run holds.
	/// </summary>
	private static void AddRuns(List<string> lines, MockupTexts texts, MockupNode text, MockupNode holder, string path, double x, double y)
	{
		var placed = new List<(double X, double Baseline, MockupFragment Fragment)>();
		var fragments = new List<MockupFragment>();
		foreach (var line in texts.Lines(text.Run, text.Box.BoxWidth))
		{
			fragments.Clear();
			texts.Fragments(text.Run, line, fragments);
			foreach (var fragment in fragments)
			{
				placed.Add((x + text.Box.X + Offset(text, line) + fragment.X, y + text.Box.Y + line.Top + line.Baseline, fragment));
			}
		}

		AddHolder(lines, texts, text.Run, holder, path, placed);
	}

	private static void AddHolder(List<string> lines, MockupTexts texts, int text, MockupNode holder, string path, List<(double X, double Baseline, MockupFragment Fragment)> placed)
	{
		var owner = holder.IsRun ? holder : null;
		foreach (var (fragmentX, baseline, fragment) in placed)
		{
			// A text node of white space alone, such as the space between two runs, has no box in the oracle's list.
			var segment = fragment.Segment;
			if (!ReferenceEquals(segment.Owner, owner) || texts.Text(text).AsSpan(segment.Start, segment.Length).IsWhiteSpace())
			{
				continue;
			}

			var (ascent, height) = texts.Glyphs(segment.Font);
			lines.Add(Line(path, "#text", fragmentX, baseline - ascent, fragment.Width, height));
		}

		var index = 0;
		foreach (var run in holder.Inlines)
		{
			var (ascent, height) = texts.Glyphs(new Text.FontSpec(run.Style.FontFamily, run.Style.FontSize, run.Style.FontWeight, run.Style.Italic ? Text.FontStyle.Italic : Text.FontStyle.Normal));
			double left = double.MaxValue, top = double.MaxValue, right = double.MinValue, bottom = double.MinValue;
			foreach (var (fragmentX, baseline, fragment) in placed)
			{
				if (Holds(run, fragment.Segment.Owner))
				{
					left = Math.Min(left, fragmentX);
					right = Math.Max(right, fragmentX + fragment.Width);
					top = Math.Min(top, baseline - ascent);
					bottom = Math.Max(bottom, baseline - ascent + height);
				}
			}

			if (left == double.MaxValue)
			{
				continue;
			}

			var runPath = $"{(path == "/" ? "" : path)}/{index++}";
			lines.Add(Line(runPath, run.Tag!, left, top, right - left, bottom - top));
			AddHolder(lines, texts, text, run, runPath, placed);
		}
	}

	/// <summary>Whether <paramref name="owner"/> is <paramref name="run"/> or a run inside it.</summary>
	private static bool Holds(MockupNode run, MockupNode? owner)
	{
		for (var node = owner; node is { IsRun: true }; node = node.Parent)
		{
			if (ReferenceEquals(node, run))
			{
				return true;
			}
		}

		return false;
	}

	private static string Line(string path, string tag, double x, double y, double width, double height) =>
		string.Create(CultureInfo.InvariantCulture, $"{path} {tag} {Round(x)} {Round(y)} {Round(width)} {Round(height)}");

	private static double Round(double value) => Math.Round(value, 2) + 0.0;
}
