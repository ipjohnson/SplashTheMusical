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
	public static List<string> Lines(MockupLayout layout)
	{
		var lines = new List<string>();
		Add(lines, layout, layout.Root, "/", 0, 0);
		return lines;
	}

	private static void Add(List<string> lines, MockupLayout layout, MockupNode node, string path, double originX, double originY)
	{
		var box = node.Box;
		var tag = node.Tag ?? "html";
		if (box.Hidden)
		{
			lines.Add($"{path} {tag} none");
			return;
		}

		var x = originX + box.X;
		var y = originY + box.Y;
		lines.Add(Line(path, tag, x, y, box.BoxWidth, box.BoxHeight));
		var index = 0;
		foreach (var child in node.Children)
		{
			if (child.Run < 0)
			{
				Add(lines, layout, child, $"{(path == "/" ? "" : path)}/{index++}", x, y);
				continue;
			}

			var texts = layout.Texts;
			var (top, _, height) = texts.LineBox(child.Run);
			var lineHeight = texts.LineHeight(child.Run);
			var textLines = texts.Lines(child.Run, child.Box.BoxWidth);
			for (var i = 0; i < textLines.Count; i++)
			{
				var spare = child.Box.BoxWidth - textLines[i].Width;
				var offset = child.Style.TextAlign switch
				{
					MockupTextAlign.Center => spare / 2,
					MockupTextAlign.Right => spare,
					_ => 0,
				};
				lines.Add(Line(path, "#text", x + child.Box.X + offset, y + child.Box.Y + (i * lineHeight) + top, textLines[i].Width, height));
			}
		}
	}

	private static string Line(string path, string tag, double x, double y, double width, double height) =>
		string.Create(CultureInfo.InvariantCulture, $"{path} {tag} {Round(x)} {Round(y)} {Round(width)} {Round(height)}");

	private static double Round(double value) => Math.Round(value, 2) + 0.0;
}
