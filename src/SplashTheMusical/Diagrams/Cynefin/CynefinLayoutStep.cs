// Upstream: packages/mermaid/src/diagrams/cynefin/cynefinRenderer.ts
// Upstream: packages/mermaid/src/diagrams/cynefin/cynefinDb.ts
using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// The arithmetic of <c>draw</c> in <c>cynefinRenderer.ts</c>, with the config <c>getConfig</c> of
/// <c>cynefinDb.ts</c> gives and the colours of the theme variable <c>cynefin</c>.
/// </summary>
/// <remarks>
/// An item's badge is as wide as its text's <c>getBBox</c>, a float, and 20 pixels. mermaid.js measures the text before
/// <c>decodeEntities</c> puts the entity codes back, so a code is measured as <c>encodeEntities</c>' placeholder.
/// </remarks>
internal static class CynefinLayoutStep
{
	internal const double ItemHeight = 26;

	private const double ItemPaddingX = 10;

	internal const int MaxConfusionItems = 3;

	/// <summary>The quadrants in <c>draw</c>'s <c>quadrantDomains</c> order.</summary>
	private static readonly CynefinDomain[] QuadrantDomains = [CynefinDomain.Complex, CynefinDomain.Complicated, CynefinDomain.Chaotic, CynefinDomain.Clear];

	/// <summary><c>draw</c>'s <c>allDomains</c>, the order the items are drawn in.</summary>
	private static readonly CynefinDomain[] AllDomains = [.. QuadrantDomains, CynefinDomain.Confusion];

	public static CynefinLayout Run(CynefinDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var cynefin = config.Cynefin;
		var width = cynefin.Width ?? 800;
		var height = cynefin.Height ?? 600;
		var padding = cynefin.Padding ?? 40;
		var show = cynefin.ShowDomainDescriptions ?? true;
		var amplitude = cynefin.BoundaryAmplitude ?? 8;
		var totalWidth = width + (padding * 2);
		var totalHeight = height + (padding * 2);
		var theme = CynefinStyles.Variables(config);
		var family = FontFamily(config);
		var itemFontSize = CynefinStyles.FontSize(CynefinStyles.Text(theme?["itemFontSize"]));
		var seed = CynefinBoundaries.ResolveSeed(cynefin.Seed, context.SvgId);

		var quadrants = new CynefinRect[QuadrantDomains.Length];
		var labels = new List<CynefinText>(5);
		var subtitles = new List<CynefinText>(show ? 9 : 0);
		for (var i = 0; i < QuadrantDomains.Length; i++)
		{
			var domain = QuadrantDomains[i];
			var box = Place(domain, width, height);
			quadrants[i] = new CynefinRect(box.X, box.Y, box.W, box.H, Background(theme, domain));
			labels.Add(new CynefinText(DomainLabel(domain), box.Cx, show ? box.Cy - 30 : box.Cy, CynefinAnimation.DomainId(domain)));
		}

		labels.Add(new CynefinText("Confusion", width / 2, show ? (height / 2) - 10 : height / 2, CynefinAnimation.DomainId(CynefinDomain.Confusion)));
		if (show)
		{
			foreach (var domain in QuadrantDomains)
			{
				var box = Place(domain, width, height);
				var (model, practice) = Meta(domain);
				subtitles.Add(new CynefinText(model, box.Cx, box.Cy - 10, CynefinAnimation.DomainId(domain)));
				subtitles.Add(new CynefinText(practice, box.Cx, box.Cy + 5, CynefinAnimation.DomainId(domain)));
			}

			subtitles.Add(new CynefinText("Disorder", width / 2, (height / 2) + 8, CynefinAnimation.DomainId(CynefinDomain.Confusion)));
		}

		var domains = Domains(document);
		var owners = new Dictionary<CynefinDomain, List<(string Id, string Text)>>();
		foreach (var (domain, blockItems, _) in CynefinAnimation.Items(document))
		{
			owners.Add(domain, blockItems);
		}

		var items = new List<CynefinItemDrawing>();
		var font = new FontSpec(family, itemFontSize);
		foreach (var domain in AllDomains)
		{
			context.Checkpoint.Check();
			var block = domains.Find(d => d.Domain == domain);
			if (block is null || block.Items.Count == 0)
			{
				continue;
			}

			var box = Place(domain, width, height);
			var isConfusion = domain == CynefinDomain.Confusion;
			var shown = isConfusion ? Math.Min(block.Items.Count, MaxConfusionItems) : block.Items.Count;
			var overflowCount = block.Items.Count - shown;
			var startY = isConfusion ? box.Cy + (show ? 22 : 14) : box.Cy + (show ? 25 : 15);
			var fill = Background(theme, domain);
			for (var i = 0; i < shown; i++)
			{
				var label = block.Items[i];
				items.Add(Badge(context.TextMeasurer, font, domain, Encoded(label), EntityCodes.Decode(label), box.Cx, startY + (i * (ItemHeight + 4)), fill, false, owners[domain][i].Id));
			}

			if (overflowCount > 0)
			{
				var overflow = OverflowText(overflowCount);
				items.Add(Badge(context.TextMeasurer, font, domain, overflow, overflow, box.Cx, startY + (shown * (ItemHeight + 4)), fill, true, CynefinAnimation.OverflowId));
			}
		}

		var arrows = new List<CynefinArrow>();
		foreach (var transition in document.Transitions)
		{
			if (transition.From == transition.To)
			{
				continue;
			}

			var from = Place(transition.From, width, height);
			var to = Place(transition.To, width, height);
			var (x1, y1, x2, y2) = (from.Cx, from.Cy, to.Cx, to.Cy);
			var mx = (x1 + x2) / 2;
			var my = (y1 + y2) / 2;
			var dx = x2 - x1;
			var dy = y2 - y1;
			var len = Math.Sqrt((dx * dx) + (dy * dy));
			var offsetAmount = len * 0.15;
			var nx = -dy / len;
			var ny = dx / len;
			var label = string.IsNullOrEmpty(transition.Label) ? null : EntityCodes.Decode(transition.Label);
			arrows.Add(new CynefinArrow(transition.From, transition.To, x1, y1, mx + (nx * offsetAmount), my + (ny * offsetAmount), x2, y2, label)
			{
				Owner = CynefinAnimation.TransitionId(arrows.Count + 1),
			});
		}

		var title = context.OwnTitle(Title(document)) ?? "";
		var domainFontSize = CynefinStyles.FontSize(CynefinStyles.Text(theme?["domainFontSize"]));
		var labelFontSize = CynefinStyles.FontSize(CynefinStyles.Minus(theme?["itemFontSize"], 1));

		// The title stands in the padding above the domains, which goes when the frame has the title. What is drawn above the
		// domains stays.
		var labelFont = new FontSpec(family, domainFontSize, 700);
		var subtitleFont = new FontSpec(family, labelFontSize, 400, FontStyle.Italic);
		var top = context.TitleInFrame ? Math.Max(0, padding + Top(context, labels, labelFont, subtitles, subtitleFont, arrows)) : 0;
		return new CynefinLayout(totalWidth, cynefin.UseMaxWidth ?? true ? null : totalHeight - top, new(0, top, totalWidth, totalHeight - top))
		{
			Padding = padding,
			AccessibilityTitle = document.AccessibilityTitle is { Length: > 0 } accTitle ? accTitle : null,
			AccessibilityDescription = document.AccessibilityDescription is { Length: > 0 } accDescription ? accDescription : null,
			Quadrants = quadrants,
			Boundaries =
			[
				CynefinBoundaries.FoldPath(width, height, seed, amplitude),
				CynefinBoundaries.HorizontalBoundary(width, height, seed + 100, amplitude),
			],
			Cliff = CynefinBoundaries.CliffPath(width, height),
			Confusion = new CynefinEllipse(width / 2, height / 2, width * 0.15, height * 0.15, Background(theme, CynefinDomain.Confusion)),
			DomainLabels = labels,
			Subtitles = subtitles,
			Items = items,
			Arrows = arrows,
			MarkerId = "cynefin-arrow-" + context.SvgId,
			Title = title.Length > 0 ? new CynefinText(title, width / 2, -padding / 2) : null,
			DomainFontSize = domainFontSize,
			ItemFontSize = itemFontSize,
			LabelFontSize = labelFontSize,
			TitleFontSize = CynefinStyles.FontSize(CynefinStyles.Plus(theme?["domainFontSize"], 2)),
			FontFamily = family,
			DomainExtents = Extents(context.TextMeasurer, labels, labelFont, subtitles, subtitleFont),
		};
	}

	/// <summary>The text of confusion's badge of the <paramref name="count"/> items past its third.</summary>
	internal static string OverflowText(int count) => "+" + JsNumber.ToString(count) + " more";

	/// <summary>The top of the domains, or of a label, a description or an arrow that is drawn above them in a low diagram.</summary>
	private static double Top(DiagramRenderContext context, List<CynefinText> labels, FontSpec labelFont, List<CynefinText> subtitles, FontSpec subtitleFont, List<CynefinArrow> arrows)
	{
		double Ascent(string text, FontSpec font) => Math.Ceiling(context.TextMeasurer.Measure(text, font).Ascent);
		var top = 0.0;
		foreach (var label in labels)
		{
			top = Math.Min(top, label.Y - Ascent(label.Text, labelFont));
		}

		foreach (var subtitle in subtitles)
		{
			top = Math.Min(top, subtitle.Y - Ascent(subtitle.Text, subtitleFont));
		}

		// An arrow's head is six strokes wide.
		var head = 3 * CynefinAnimation.ArrowWidth(context.Config);
		foreach (var arrow in arrows)
		{
			top = Math.Min(top, PathBounds.Measure(CynefinAnimation.PathData(arrow)).MinY - head);
			if (arrow.Label is { } text)
			{
				top = Math.Min(top, arrow.ControlY - 6 - Ascent(text, subtitleFont));
			}
		}

		return top;
	}

	/// <summary>The box of each domain's label and descriptions, each centred on its point and as high as its font.</summary>
	private static Dictionary<string, Rendering.Shapes.ShapeBounds> Extents(ITextMeasurer measurer, List<CynefinText> labels, FontSpec labelFont, List<CynefinText> subtitles, FontSpec subtitleFont)
	{
		var extents = new Dictionary<string, Rendering.Shapes.ShapeBounds>(StringComparer.Ordinal);
		AddExtents(extents, measurer, labels, labelFont);
		AddExtents(extents, measurer, subtitles, subtitleFont);
		return extents;
	}

	private static void AddExtents(Dictionary<string, Rendering.Shapes.ShapeBounds> extents, ITextMeasurer measurer, List<CynefinText> texts, FontSpec font)
	{
		foreach (var text in texts)
		{
			var width = measurer.Measure(text.Text, font).Width;
			var box = new Rendering.Shapes.ShapeBounds(text.X - (width / 2), text.Y - (font.Size / 2), text.X + (width / 2), text.Y + (font.Size / 2));
			extents[text.Owner!] = extents.TryGetValue(text.Owner!, out var known) ? known.Union(box) : box;
		}
	}

	/// <summary>
	/// The domains as <c>setDomains</c> keeps them: one entry per domain in the order of its first block, with the items
	/// of its last block.
	/// </summary>
	internal static List<CynefinDomainBlock> Domains(CynefinDocument document)
	{
		var domains = new List<CynefinDomainBlock>();
		foreach (var block in document.Domains)
		{
			var at = domains.FindIndex(d => d.Domain == block.Domain);
			if (at < 0)
			{
				domains.Add(block);
			}
			else
			{
				domains[at] = block;
			}
		}

		return domains;
	}

	/// <summary>
	/// The title the SVG shows: the <c>title</c> statement's text when it is not empty, else the front matter's
	/// <c>title</c>, which mermaid.js gives the db before it parses, each after <c>setDiagramTitle</c>'s
	/// <c>sanitizeText</c>, with mermaid.js's entity codes as the characters they name.
	/// </summary>
	internal static string Title(CynefinDocument document)
	{
		var title = !string.IsNullOrEmpty(document.DiagramTitle) ? document.DiagramTitle : document.Title;
		return string.IsNullOrEmpty(title) ? "" : EntityCodes.Decode(FlowchartLabels.Sanitized(title));
	}

	/// <summary>The label <c>draw</c> writes for a quadrant: its name with the first letter upper-cased.</summary>
	internal static string DomainLabel(CynefinDomain domain) => domain switch
	{
		CynefinDomain.Complex => "Complex",
		CynefinDomain.Complicated => "Complicated",
		CynefinDomain.Clear => "Clear",
		CynefinDomain.Chaotic => "Chaotic",
		_ => "Confusion",
	};

	/// <summary><c>DOMAIN_META</c>: the decision model and the practice of a quadrant.</summary>
	private static (string Model, string Practice) Meta(CynefinDomain domain) => domain switch
	{
		CynefinDomain.Complex => ("Probe → Sense → Respond", "Emergent Practices"),
		CynefinDomain.Complicated => ("Sense → Analyse → Respond", "Good Practices"),
		CynefinDomain.Clear => ("Sense → Categorise → Respond", "Best Practices"),
		CynefinDomain.Chaotic => ("Act → Sense → Respond", "Novel Practices"),
		_ => ("", "Disorder"),
	};

	/// <summary><c>getDomainLayouts</c>: the centre and the box of a domain.</summary>
	private static (double Cx, double Cy, double X, double Y, double W, double H) Place(CynefinDomain domain, double width, double height)
	{
		var hw = width / 2;
		var hh = height / 2;
		return domain switch
		{
			CynefinDomain.Complex => (hw / 2, hh / 2, 0, 0, hw, hh),
			CynefinDomain.Complicated => (hw + (hw / 2), hh / 2, hw, 0, hw, hh),
			CynefinDomain.Chaotic => (hw / 2, hh + (hh / 2), 0, hh, hw, hh),
			CynefinDomain.Clear => (hw + (hw / 2), hh + (hh / 2), hw, hh, hw, hh),
			_ => (hw, hh, hw * 0.7, hh * 0.7, hw * 0.6, hh * 0.6),
		};
	}

	/// <summary>The domain's background colour from the theme variable, as a paint the writer takes, or <c>null</c>.</summary>
	private static string? Background(MermaidValue? theme, CynefinDomain domain) => CynefinStyles.Paint(theme, CynefinLexer.Name(domain) + "Bg");

	/// <summary>
	/// A badge: its text's <c>getBBox</c> width, or 7 pixels a character when that is 0, and 20 pixels, centred on
	/// <paramref name="cx"/>.
	/// </summary>
	private static CynefinItemDrawing Badge(ITextMeasurer measurer, FontSpec font, CynefinDomain domain, string measured, string shown, double cx, double y, string? fill, bool overflow, string owner)
	{
		var collapsed = PieLayoutStep.Collapse(measured);
		var bboxWidth = collapsed.Length == 0 ? 0 : (double)(float)measurer.Measure(collapsed, font).Width;
		var measuredWidth = bboxWidth > 0 ? bboxWidth : measured.Length * 7;
		var badgeWidth = measuredWidth + (ItemPaddingX * 2);
		return new CynefinItemDrawing(domain, shown, cx - (badgeWidth / 2), y, badgeWidth, fill, overflow) { Owner = owner };
	}

	/// <summary>
	/// The text as the DOM holds it when <c>draw</c> measures it: each <c>#name;</c> or <c>#123;</c> as
	/// <c>encodeEntities</c>' placeholder, <c>ﬂ°name¶ß</c> or <c>ﬂ°°123¶ß</c>.
	/// </summary>
	private static string Encoded(string text)
	{
		if (!text.Contains('#'))
		{
			return text;
		}

		var builder = new StringBuilder(text.Length + 8);
		var i = 0;
		while (i < text.Length)
		{
			var end = i + 1;
			while (text[i] == '#' && end < text.Length && IsWord(text[end]))
			{
				end++;
			}

			if (text[i] != '#' || end == i + 1 || end >= text.Length || text[end] != ';')
			{
				builder.Append(text[i]);
				i++;
				continue;
			}

			var inner = text.AsSpan(i + 1, end - i - 1);
			builder.Append(IsInteger(inner) ? "ﬂ°°" : "ﬂ°").Append(inner).Append("¶ß");
			i = end + 1;
		}

		return builder.ToString();
	}

	private static bool IsWord(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

	private static bool IsInteger(ReadOnlySpan<char> text)
	{
		foreach (var c in text)
		{
			if (!char.IsAsciiDigit(c))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>The font family of the root rule: the theme's <c>fontFamily</c>, else the config's.</summary>
	private static string FontFamily(MermaidConfig config) =>
		(config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables["fontFamily"] is { Kind: MermaidValueKind.String } font
			? font.String
			: config.FontFamily ?? "").TrimEnd(';');
}
