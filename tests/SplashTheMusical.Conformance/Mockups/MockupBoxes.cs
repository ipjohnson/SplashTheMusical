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

			var (top, _, height) = texts.LineBox(child.Run);
			var lineHeight = texts.LineHeight(child.Run);
			var textLines = texts.Lines(child.Run, child.Box.BoxWidth);
			for (var i = 0; i < textLines.Count; i++)
			{
				// A line wider than its box starts at the box's start.
				var spare = Math.Max(0, child.Box.BoxWidth - textLines[i].Width);
				var offset = child.Style.TextAlign switch
				{
					MockupTextAlign.Center => spare / 2,
					MockupTextAlign.Right => spare,
					_ => 0,
				};
				var lineX = x + child.Box.X + offset;
				var lineY = y + child.Box.Y + (i * lineHeight) + top;
				lines.Add(Line(path, "#text", lineX, lineY, textLines[i].Width, height));

				// Chromium gives a text that an ellipsis cuts a second box, of the part it keeps.
				var line = texts.Text(child.Run).AsSpan(textLines[i].Start, textLines[i].Length);
				if (MockupLayoutStep.Cuts(child.Style) && texts.Kept(child.Run, line, child.Box.BoxWidth) is var kept and >= 0)
				{
					lines.Add(Line(path, "#text", lineX, lineY, texts.Width(child.Run, line[..kept]), height));
				}
			}
		}
	}

	private static string Line(string path, string tag, double x, double y, double width, double height) =>
		string.Create(CultureInfo.InvariantCulture, $"{path} {tag} {Round(x)} {Round(y)} {Round(width)} {Round(height)}");

	private static double Round(double value) => Math.Round(value, 2) + 0.0;
}
