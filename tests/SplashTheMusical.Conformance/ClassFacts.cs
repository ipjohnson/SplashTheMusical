using System.Xml.Linq;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s class extractor over <see cref="ClassData"/>, the port of <c>ClassDB</c>. A class's name,
/// annotation and members are read from the groups of its node in STM's SVG, a lollipop's interface is named
/// <c>()label</c>, and notes and cardinalities are the db's text decoded.
/// </summary>
internal static class ClassFacts
{
	private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

	public static void Add(List<string> facts, ClassDocument document, MermaidConfig config, string svg)
	{
		var data = ClassData.From(document);
		var html = config.HtmlLabels ?? true;
		var edgeHtml = config.HtmlLabels ?? config.Flowchart.HtmlLabels ?? true;
		var interfaces = data.Interfaces.ToDictionary(i => i.Id, i => "()" + Decode(i.Label), StringComparer.Ordinal);
		string Name(string id) => interfaces.GetValueOrDefault(id) ?? id;

		// getData: without hierarchical namespaces only the declared ones are groups, with no parent, and a class or
		// note is in its nearest declared namespace.
		var hierarchical = config.Class.HierarchicalNamespaces ?? true;
		string? ParentOf(string? parent)
		{
			if (hierarchical)
			{
				return parent;
			}

			while (parent is not null && data.Namespaces.TryGetValue(parent, out var space) && !space.Explicit)
			{
				parent = space.Parent;
			}

			return parent is not null && data.Namespaces.ContainsKey(parent) ? parent : null;
		}

		foreach (var space in data.Namespaces.Values)
		{
			if (!hierarchical && !space.Explicit)
			{
				continue;
			}

			var kids = new List<string>();
			if (hierarchical)
			{
				kids.AddRange(data.Namespaces.Values.Where(n => n.Parent == space.Id).Select(n => n.Id));
			}

			kids.AddRange(data.Classes.Values.Where(c => ParentOf(c.Parent) == space.Id).Select(c => c.Id));
			kids.AddRange(data.Notes.Where(n => ParentOf(n.Parent) == space.Id).Select(n => n.Id));
			kids.Sort(StringComparer.Ordinal);
			facts.Add(ConfigLines.Line("namespace", space.Id, string.Join(',', kids)));
		}

		var drawn = XDocument.Parse(svg, LoadOptions.PreserveWhitespace).Root!;
		foreach (var node in data.Classes.Values)
		{
			var box = drawn.Descendants(Svg + "g").FirstOrDefault(g => (string?)g.Attribute("data-id") == node.Id && (HasClass(g, "node") || HasClass(g, "rough-node")));
			facts.Add(ConfigLines.Line("class", node.Id, DrawnText(box?.Descendants().FirstOrDefault(e => HasClass(e, "label-group")), html)));
			foreach (var label in Labels(box, "annotation-group"))
			{
				facts.Add(ConfigLines.Line("annotation", node.Id, DrawnText(label, html)));
			}

			foreach (var label in Labels(box, "members-group"))
			{
				facts.Add(ConfigLines.Line("attribute", node.Id, DrawnText(label, html)));
			}

			foreach (var label in Labels(box, "methods-group"))
			{
				facts.Add(ConfigLines.Line("method", node.Id, DrawnText(label, html)));
			}
		}

		foreach (var note in data.Notes)
		{
			facts.Add(ConfigLines.Line("note", note.Class ?? "", Decode(note.Text)));
		}

		foreach (var relation in data.Relations)
		{
			facts.Add(ConfigLines.Line(
				"relation",
				Name(relation.Id1),
				Name(relation.Id2),
				End(relation.Type1),
				End(relation.Type2),
				relation.Line == ClassLineStyle.Dotted ? "dashed" : "solid",
				relation.Title is { } title ? FlowchartLabels.Text(title, FlowchartLabelType.Markdown, edgeHtml) : "",
				Cardinality(relation.Title1),
				Cardinality(relation.Title2)));
		}
	}

	/// <summary>
	/// The extractor's class boxes from the module's layout: each class by its id, a namespace as a group, a note by its
	/// text, leaving out the lollipops' interfaces, and each relation and its label by the names of its ends, leaving
	/// out a note's edge. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, ClassDocument document, MermaidConfig config, ClassLayout layout)
	{
		var data = ClassData.From(document);
		var html = config.HtmlLabels ?? true;
		var interfaces = data.Interfaces.ToDictionary(i => i.Id, i => "()" + Decode(i.Label), StringComparer.Ordinal);
		var notes = data.Notes.ToDictionary(n => n.Id, n => n.Text, StringComparer.Ordinal);
		string Name(string id) => interfaces.GetValueOrDefault(id) ?? id;
		var used = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string kind, string name, FlowchartBox box)
		{
			// The extractor's norm: runs of white space, such as a class name's line breaks, as one space.
			name = string.Join(' ', name.Split((char[])[' ', '\t', '\n', '\r', '\f', '\v'], StringSplitOptions.RemoveEmptyEntries));
			var count = used[kind + "\t" + name] = used.GetValueOrDefault(kind + "\t" + name) + 1;
			boxes.Add(StmFactsProvider.Box(kind, count > 1 ? $"{name} #{count}" : name, box.X, box.Y, box.Width, box.Height));
		}

		var all = layout.Boxes();
		foreach (var box in all.Where(b => b.Kind is "group" or "node"))
		{
			if (box.Kind == "group")
			{
				Add("namespace", box.Name, box);
			}
			else if (notes.TryGetValue(box.Name, out var text))
			{
				var shown = FlowchartLabels.Text(text, FlowchartLabelType.Markdown, html);
				Add("note", shown.Length > 0 ? shown : Decode(text), box);
			}
			else if (!interfaces.ContainsKey(box.Name))
			{
				Add("class", box.Name, box);
			}
		}

		foreach (var box in all.Where(b => b.Kind is "edge" or "edge-label"))
		{
			var name = box.Name;
			var hash = name.LastIndexOf(" #", StringComparison.Ordinal);
			if (hash > 0 && int.TryParse(name.AsSpan(hash + 2), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out _))
			{
				name = name[..hash];
			}

			var arrow = name.IndexOf(" --> ", StringComparison.Ordinal);
			var start = name[..arrow];
			var end = name[(arrow + 5)..];
			if (notes.ContainsKey(start) || notes.ContainsKey(end))
			{
				continue;
			}

			Add(box.Kind == "edge" ? "relation" : "relation-label", Name(start) + " --> " + Name(end), box);
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	private static string End(ClassRelationEnd end) => end switch
	{
		ClassRelationEnd.Aggregation => "diamond",
		ClassRelationEnd.Extension => "triangle",
		ClassRelationEnd.Composition => "diamond-filled",
		ClassRelationEnd.Dependency => "arrow",
		ClassRelationEnd.Lollipop => "lollipop",
		_ => "none",
	};

	private static string Cardinality(string text)
	{
		var decoded = Decode(text);
		return decoded == "none" ? "" : decoded;
	}

	/// <summary>The extractor's <c>.&lt;group&gt; .label</c>: each <c>.label</c> inside the node's group of the class.</summary>
	private static IEnumerable<XElement> Labels(XElement? node, string group) =>
		node?.Descendants().Where(e => HasClass(e, group)).SelectMany(g => g.Descendants().Where(e => HasClass(e, "label"))) ?? [];

	private static bool HasClass(XElement element, string name) =>
		((string?)element.Attribute("class") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(name, StringComparer.Ordinal);

	/// <summary>
	/// The extractor's <c>text</c> of the element: its text with runs of white space as one space. A tspan with a
	/// <c>y</c> starts a line, which an HTML label's <c>br</c> parts from the one before with a space and an SVG label's
	/// lines do not.
	/// </summary>
	private static string DrawnText(XElement? element, bool html)
	{
		if (element is null)
		{
			return "";
		}

		var text = new System.Text.StringBuilder();
		foreach (var line in element.Descendants(Svg + "text"))
		{
			var first = true;
			foreach (var node in line.DescendantNodes())
			{
				if (node is XElement { Name.LocalName: "tspan" } tspan && tspan.Attribute("y") is not null)
				{
					if (!first && html)
					{
						text.Append(' ');
					}

					first = false;
				}
				else if (node is XText run)
				{
					text.Append(run.Value);
				}
			}
		}

		return string.Join(' ', text.ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
	}

	/// <summary>
	/// The oracle's <c>decode</c>: each <c>&lt;br&gt;</c>, <c>&lt;br/&gt;</c> or <c>&lt;br /&gt;</c> becomes a space, and
	/// the text is set as innerHTML and read back as textContent, so <c>\n</c> stays text.
	/// </summary>
	private static string Decode(string text)
	{
		var spaced = new System.Text.StringBuilder(text.Length);
		var span = text.AsSpan();
		for (var i = 0; i < span.Length; i++)
		{
			var length = BreakTagLength(span[i..]);
			if (length > 0)
			{
				spaced.Append(' ');
				i += length - 1;
			}
			else
			{
				spaced.Append(span[i]);
			}
		}

		return FlowchartLabels.HtmlTextOf(spaced.ToString());
	}

	/// <summary>The length of the match of <c>/&lt;br\s*\/?&gt;/i</c> at the start of <paramref name="text"/>, or 0.</summary>
	private static int BreakTagLength(ReadOnlySpan<char> text)
	{
		if (text.Length < 4 || text[0] != '<' || !text[1..3].Equals("br", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}

		var at = 3;
		while (at < text.Length && char.IsWhiteSpace(text[at]))
		{
			at++;
		}

		if (at < text.Length && text[at] == '/')
		{
			at++;
		}

		return at < text.Length && text[at] == '>' ? at + 1 : 0;
	}
}
