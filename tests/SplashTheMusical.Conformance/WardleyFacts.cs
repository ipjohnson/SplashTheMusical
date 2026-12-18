using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Wardley;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s Wardley extractor over <see cref="WardleyData"/>: the title, the size, the stages and their
/// boundaries, then each node, link, trend, pipeline, note, annotation, the annotations position, accelerators and
/// deaccelerators. The title is what the extractor's <c>decode</c> makes of the db's. The extractor reads a db that
/// <c>getDiagramFromText</c> fills without the front matter, so only a <c>title</c> statement gives one. The other texts
/// are the db's as they are, so an entity code such as <c>#quot;</c> is mermaid.js's placeholder for it.
/// </summary>
internal static class WardleyFacts
{
	public static void Add(List<string> facts, WardleyDocument document, string svg)
	{
		var data = WardleyData.Build(document);
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			var decoded = FlowchartLabels.HtmlTextOf(FlowchartLabels.Sanitized(title));
			facts.Add(ConfigLines.Line("title", decoded));
			shown.Add(decoded);
		}

		if (data.Size is { } size)
		{
			facts.Add(ConfigLines.Line("size", Number(size.Width), Number(size.Height)));
		}

		for (var i = 0; i < data.Stages.Count; i++)
		{
			facts.Add(ConfigLines.Line("stage", i.ToString(System.Globalization.CultureInfo.InvariantCulture), Db(data.Stages[i])));
			shown.Add(Db(data.Stages[i]));
		}

		if (data.StageBoundaries.Count > 0)
		{
			facts.Add(ConfigLines.Line("boundaries", string.Join(',', data.StageBoundaries.Select(Number))));
		}

		foreach (var node in data.Nodes)
		{
			facts.Add(ConfigLines.Line(
				"node",
				Db(node.Id),
				Db(node.Label),
				node.ClassName,
				Number(node.X),
				Number(node.Y),
				node.LabelOffsetX is { } x ? Number(x) : "",
				node.LabelOffsetY is { } y ? Number(y) : "",
				node.Inertia == true ? "yes" : "",
				node.SourceStrategy is { } strategy ? strategy.ToString().ToLowerInvariant() : "",
				node.IsPipelineParent ? "yes" : ""));
			shown.Add(Db(node.Label));
		}

		foreach (var link in data.Links)
		{
			var flow = link.Flow switch
			{
				WardleyFlow.Forward => "forward",
				WardleyFlow.Backward => "backward",
				WardleyFlow.Both => "bidirectional",
				_ => "none",
			};
			facts.Add(ConfigLines.Line("link", Db(link.Source), Db(link.Target), link.Dashed ? "yes" : "", flow, link.Label is { } label ? Db(label) : ""));
			if (link.Label is { } shownLabel)
			{
				shown.Add(Db(shownLabel));
			}
		}

		foreach (var trend in data.Trends)
		{
			facts.Add(ConfigLines.Line("trend", Db(trend.NodeId), Number(trend.TargetX), Number(trend.TargetY)));
		}

		foreach (var pipeline in data.Pipelines)
		{
			facts.Add(ConfigLines.Line("pipeline", Db(pipeline.NodeId), string.Join(',', pipeline.ComponentIds.Select(Db))));
		}

		foreach (var note in data.Notes)
		{
			facts.Add(ConfigLines.Line("note", Db(note.Text), Number(note.X), Number(note.Y)));
			shown.Add(Db(note.Text));
		}

		foreach (var annotation in data.Annotations)
		{
			facts.Add(ConfigLines.Line("annotation", JsNumber.ToString(annotation.Number), Number(annotation.X), Number(annotation.Y), Db(annotation.Text)));
			shown.Add(Db(annotation.Text));
		}

		if (data.AnnotationsBox is { } box)
		{
			facts.Add(ConfigLines.Line("annotations", Number(box.X), Number(box.Y)));
		}

		foreach (var accelerator in data.Accelerators)
		{
			facts.Add(ConfigLines.Line("accelerator", Db(accelerator.Text), Number(accelerator.X), Number(accelerator.Y)));
			shown.Add(Db(accelerator.Text));
		}

		foreach (var deaccelerator in data.Deaccelerators)
		{
			facts.Add(ConfigLines.Line("deaccelerator", Db(deaccelerator.Text), Number(deaccelerator.X), Number(deaccelerator.Y)));
			shown.Add(Db(deaccelerator.Text));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes, as Chromium gives them on the oracle's page: the title's text, each stage label of the
	/// document's stages, each node's <c>g.wardley-node</c> found by its label, and for the n-th link of the db the n-th
	/// drawn link line, which is another link's when an earlier one is not drawn.
	/// </summary>
	public static string Boxes(List<string> boxes, WardleyDocument document, WardleyLayout layout, MermaidConfig config, ITextMeasurer measurer)
	{
		var data = WardleyData.Build(document);
		var viewBox = layout.ViewBox!.Value;
		var scale = layout.Height is null ? Math.Min(PageWidth, viewBox.Width) / viewBox.Width : 1;
		var family = FontFamily(config);
		var texts = new List<WardleyText>();
		var groups = new List<WardleyGroup>();
		var links = new List<WardleyLine>();
		Walk(layout.Map, texts, groups, links);
		var taken = new HashSet<IWardleyShape>(ReferenceEqualityComparer.Instance);
		var names = new Dictionary<string, int>(StringComparer.Ordinal);

		void Add(string kind, string name, Rect? box)
		{
			if (box is not { } b)
			{
				return;
			}

			var key = kind + "\t" + Norm(name);
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{Norm(name)} #{n}" : name, b.X, b.Y, b.Width, b.Height));
		}

		T? ByText<T>(IEnumerable<T> candidates, Func<T, string> textOf, string label)
			where T : class, IWardleyShape
		{
			var want = Key(label);
			if (want.Length == 0)
			{
				return null;
			}

			foreach (var candidate in candidates)
			{
				if (!taken.Contains(candidate) && Key(textOf(candidate)) == want)
				{
					taken.Add(candidate);
					return candidate;
				}
			}

			return null;
		}

		Rect? Box(IWardleyShape shape) => ShapeBox(shape, measurer, family, scale);

		if (document.DiagramTitle is { Length: > 0 } title)
		{
			var decoded = FlowchartLabels.HtmlTextOf(FlowchartLabels.Sanitized(title));
			Add("title", decoded, ByText(texts, text => text.Text, decoded) is { } found ? Box(found) : null);
		}

		var stageLabels = texts.Where(text => text.Class == "wardley-stage-label").ToList();
		for (var i = 0; i < data.Stages.Count; i++)
		{
			Add("stage", i.ToString(System.Globalization.CultureInfo.InvariantCulture), ByText(stageLabels, text => text.Text, Db(data.Stages[i])) is { } found ? Box(found) : null);
		}

		var nodeGroups = groups.Where(group => group.NodeId is not null).ToList();
		foreach (var node in data.Nodes)
		{
			var found = ByText(nodeGroups, group => string.Concat(group.Children.OfType<WardleyText>().Select(text => text.Text)), Db(node.Label));
			Add("node", Db(node.Id), found is null ? null : Box(found));
		}

		for (var i = 0; i < data.Links.Count; i++)
		{
			var link = data.Links[i];
			Add("link", $"{Db(link.Source)} --> {Db(link.Target)}", i < links.Count ? Box(links[i]) : null);
		}

		return string.Join('\t', "canvas", Number(viewBox.X), Number(viewBox.Y), Number(viewBox.Width), Number(viewBox.Height));
	}

	/// <summary>
	/// The width of the oracle page's body: puppeteer's 800 pixel viewport less the body's 8 pixel margins. With
	/// <c>useMaxWidth</c> the SVG is as wide as the body, up to its own width.
	/// </summary>
	private const double PageWidth = 784;

	/// <summary>Liberation Sans's x-height of 1082 units in 2048.</summary>
	private const double XHeight = 1082.0 / 2048;

	private readonly record struct Rect(double X, double Y, double Width, double Height)
	{
		public Rect Union(Rect other)
		{
			var x = Math.Min(X, other.X);
			var y = Math.Min(Y, other.Y);
			return new Rect(x, y, Math.Max(X + Width, other.X + other.Width) - x, Math.Max(Y + Height, other.Y + other.Height) - y);
		}
	}

	/// <summary>The texts in document order, the groups, and the lines of <c>g.wardley-links</c>.</summary>
	private static void Walk(WardleyGroup group, List<WardleyText> texts, List<WardleyGroup> groups, List<WardleyLine> links)
	{
		foreach (var child in group.Children)
		{
			switch (child)
			{
				case WardleyGroup inner:
					groups.Add(inner);
					Walk(inner, texts, groups, links);
					break;
				case WardleyText text:
					texts.Add(text);
					break;
				case WardleyLine { Class: { } cls } line when cls.StartsWith("wardley-link", StringComparison.Ordinal):
					links.Add(line);
					break;
			}
		}
	}

	/// <summary>
	/// The client rect Chromium gives a shape, without its stroke, or <c>null</c> for a line of no length. A line of text is its advance and its font's ascent
	/// and descent, each rounded to whole pixels at the drawn <paramref name="scale"/>, on the alphabetic baseline at
	/// <c>y</c>, half an x-height below it for <c>middle</c> and half the rounded ascent less descent for
	/// <c>central</c>.
	/// </summary>
	private static Rect? ShapeBox(IWardleyShape shape, ITextMeasurer measurer, string family, double scale)
	{
		switch (shape)
		{
			case WardleyGroup group:
				Rect? union = null;
				foreach (var child in group.Children)
				{
					if (ShapeBox(child, measurer, family, scale) is { } box)
					{
						union = union is { } u ? u.Union(box) : box;
					}
				}

				return union;
			case WardleyLine line:
				var (x1, y1, x2, y2) = (Finite(line.X1), Finite(line.Y1), Finite(line.X2), Finite(line.Y2));
				return x1 == x2 && y1 == y2 ? null : new Rect(Math.Min(x1, x2), Math.Min(y1, y2), Math.Abs(x2 - x1), Math.Abs(y2 - y1));
			case WardleyCircle circle:
				return new Rect(circle.Cx - circle.R, circle.Cy - circle.R, circle.R * 2, circle.R * 2);
			case WardleyRect rect:
				return new Rect(rect.X ?? 0, rect.Y ?? 0, rect.Width, rect.Height);
			case WardleyText text:
				var shown = Norm(text.Text);
				if (shown.Length == 0)
				{
					return null;
				}

				var metrics = measurer.Measure(shown, new FontSpec(family, text.FontSize, text.FontWeight == "bold" ? 700 : 400));
				var ascent = Math.Round(metrics.Ascent * scale, MidpointRounding.AwayFromZero) / scale;
				var descent = Math.Round(metrics.Descent * scale, MidpointRounding.AwayFromZero) / scale;
				var baseline = text.Baseline switch
				{
					"middle" => text.FontSize * XHeight / 2,
					"central" => (ascent - descent) / 2,
					_ => 0,
				};
				var left = text.Anchor == "middle" ? -metrics.Width / 2 : 0;
				return new Rect(text.X + left, text.Y + baseline - ascent, metrics.Width, ascent + descent);
			default:
				return null;
		}
	}

	/// <summary>A coordinate as Chromium reads it: <c>NaN</c>, which it ignores, is 0.</summary>
	private static double Finite(double value) => double.IsFinite(value) ? value : 0;

	private static string FontFamily(MermaidConfig config)
	{
		var variables = config.ThemeVariables;
		var value = variables is { Kind: MermaidValueKind.Mapping } ? variables["fontFamily"] : null;
		return (value is { Kind: MermaidValueKind.String } font ? font.String : config.FontFamily ?? "").TrimEnd(';');
	}

	/// <summary>The extractor's <c>key</c>: the letters and digits of the text, in lower case.</summary>
	private static string Key(string text)
	{
		var builder = new StringBuilder(text.Length);
		foreach (var rune in Norm(text).ToLowerInvariant().EnumerateRunes())
		{
			if (Rune.IsLetter(rune) || Rune.IsNumber(rune))
			{
				builder.Append(rune.ToString());
			}
		}

		return builder.ToString();
	}

	/// <summary>The extractor's <c>norm</c>: each run of white space one space, and the ends trimmed.</summary>
	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	private static string Number(double value) => StmFactsProvider.Number(value);

	/// <summary>
	/// The text as the db holds it: each <c>#name;</c> and <c>#123;</c> of <paramref name="text"/> as <c>encodeEntities</c>
	/// writes it, <c>ﬂ°name¶ß</c> and <c>ﬂ°°123¶ß</c>.
	/// </summary>
	internal static string Db(string text)
	{
		if (!text.Contains('#', StringComparison.Ordinal))
		{
			return text;
		}

		var output = new StringBuilder(text.Length + 8);
		var at = 0;
		while (at < text.Length)
		{
			var end = at + 1;
			while (text[at] == '#' && end < text.Length && FlowchartText.IsWordChar(text[end]))
			{
				end++;
			}

			if (text[at] != '#' || end == at + 1 || end == text.Length || text[end] != ';')
			{
				output.Append(text[at]);
				at++;
				continue;
			}

			var inner = text.AsSpan(at + 1, end - at - 1);
			output.Append(inner.ContainsAnyExceptInRange('0', '9') ? "ﬂ°" : "ﬂ°°").Append(inner).Append("¶ß");
			at = end + 1;
		}

		return output.ToString();
	}
}
