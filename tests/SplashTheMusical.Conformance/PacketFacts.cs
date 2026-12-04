using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Packet;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s packet extractor over the document: the title when it is not empty, and the words of
/// <see cref="PacketData.Words"/> joined back into fields, where a piece joins the field before it when it has the same
/// label and starts at the bit after the field's end. Text is what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class PacketFacts
{
	public static void Add(List<string> facts, PacketDocument document, MermaidConfig config, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		var fields = new List<(double Start, double End, string Label)>();
		foreach (var piece in PacketData.Words(document, config.Packet.BitsPerRow ?? 32).SelectMany(w => w))
		{
			if (fields.Count > 0 && fields[^1] is var last && last.Label == piece.Label && last.End + 1 == piece.Start)
			{
				fields[^1] = last with { End = piece.End };
			}
			else
			{
				fields.Add((piece.Start, piece.End, piece.Label));
			}
		}

		foreach (var (start, end, label) in fields)
		{
			facts.Add(ConfigLines.Line("field", JsNumber.ToString(start), JsNumber.ToString(end), Decode(label)));
			shown.Add(Decode(label));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="PacketLayout"/>: the title's, from the first text in document order whose
	/// letters and digits are the title's, and each block's rect, named by its first and last bit. The canvas is the
	/// viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, PacketDocument document, MermaidConfig config, PacketLayout layout, ITextMeasurer measurer)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		if (document.DiagramTitle is { Length: > 0 } title && Key(Decode(title)) is { Length: > 0 } want)
		{
			var family = (config.FontFamily ?? "").TrimEnd(';');
			foreach (var (text, size) in Texts(layout))
			{
				if (Key(text.Text) == want)
				{
					if (TextBox(measurer, new FontSpec(family, size), text) is { } box)
					{
						Add(boxes, names, "title", Decode(title), box);
					}

					break;
				}
			}
		}

		foreach (var block in layout.Words.SelectMany(w => w))
		{
			var name = JsNumber.ToString(block.Start) + "-" + JsNumber.ToString(block.End);
			if (block.Width > 0 || block.Height > 0)
			{
				Add(boxes, names, "field", name, (block.X, block.Y, Math.Max(0, block.Width), Math.Max(0, block.Height)));
			}
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>The texts of the SVG in document order, with their font sizes.</summary>
	private static IEnumerable<(PacketText Text, double Size)> Texts(PacketLayout layout)
	{
		foreach (var block in layout.Words.SelectMany(w => w))
		{
			yield return (block.Label, layout.LabelFontSize);
			if (block.LeadingBit is { } leading)
			{
				yield return (leading, layout.ByteFontSize);
			}

			if (block.TrailingBit is { } trailing)
			{
				yield return (trailing, layout.ByteFontSize);
			}
		}

		yield return (layout.Title, layout.TitleFontSize);
	}

	/// <summary>
	/// The client rect Chromium gives a line of text: its advance and its whole-pixel ascent and descent, on the
	/// alphabetic baseline at <c>y</c>, or half an x-height below it for <c>dominant-baseline: middle</c>.
	/// </summary>
	private static (double X, double Y, double Width, double Height)? TextBox(ITextMeasurer measurer, FontSpec font, PacketText text)
	{
		var shown = Norm(text.Text);
		if (shown.Length == 0)
		{
			return null;
		}

		var metrics = measurer.Measure(shown, font);
		var advance = Math.Ceiling(metrics.Width * 64) / 64;
		var ascent = Math.Floor(metrics.Ascent + 0.5);
		var descent = Math.Floor(metrics.Descent + 0.5);
		var baseline = text.Middle ? font.Size * XHeight / 2 : 0;
		var left = text.Anchor switch
		{
			"middle" => -advance / 2,
			"end" => -advance,
			_ => 0,
		};
		return (text.X + left, text.Y + baseline - ascent, advance, ascent + descent);
	}

	/// <summary>Liberation Sans's x-height of 1082 units in 2048.</summary>
	private const double XHeight = 1082.0 / 2048;

	private static void Add(List<string> boxes, Dictionary<string, int> names, string kind, string name, (double X, double Y, double Width, double Height) box)
	{
		var key = kind + "\t" + name;
		var n = names.GetValueOrDefault(key) + 1;
		names[key] = n;
		boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{name} #{n}" : name, box.X, box.Y, box.Width, box.Height));
	}

	/// <summary>The extractor's <c>key</c>: the letters and digits of the text, lower-cased.</summary>
	private static string Key(string text) => string.Concat(Norm(text).ToLowerInvariant().Where(char.IsLetterOrDigit));

	/// <summary>The extractor's <c>norm</c>: each run of white space one space, and the ends trimmed.</summary>
	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
