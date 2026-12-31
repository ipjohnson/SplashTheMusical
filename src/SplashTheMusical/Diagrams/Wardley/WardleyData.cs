namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// What <c>getWardleyData</c> of <c>wardleyDb.ts</c> returns for a document: <c>populateDb</c> of
/// <c>wardleyParser.ts</c> fills a <c>WardleyBuilder</c> of <c>wardleyBuilder.ts</c>, and <c>build</c> reads it. Positions
/// are percentages, <c>x</c> the evolution and <c>y</c> the visibility. Texts are the model's, with entity codes as
/// the source wrote them where the db holds mermaid.js's placeholders.
/// </summary>
/// <remarks>The document is one the parser gives, which <see cref="WardleyParser.PopulateError"/> accepts.</remarks>
internal sealed class WardleyData
{
	public List<Node> Nodes { get; } = [];

	public List<Link> Links { get; } = [];

	public List<Trend> Trends { get; } = [];

	public List<Pipeline> Pipelines { get; } = [];

	public List<Annotation> Annotations { get; } = [];

	public List<Mark> Notes { get; } = [];

	public List<Mark> Accelerators { get; } = [];

	public List<Mark> Deaccelerators { get; } = [];

	/// <summary>The position of <c>setAnnotationsBox</c>, or <c>null</c>.</summary>
	public (double X, double Y)? AnnotationsBox { get; private set; }

	/// <summary><c>axes.stages</c>: each stage's name trimmed, or <c>name / second</c>. Empty without <c>evolution</c>.</summary>
	public List<string> Stages { get; } = [];

	/// <summary><c>axes.stageBoundaries</c>: the boundaries of the stages that have one.</summary>
	public List<double> StageBoundaries { get; } = [];

	public WardleySize? Size { get; private set; }

	/// <summary>A node of the builder's map, in the order its id was first added.</summary>
	internal sealed class Node(string id, string label)
	{
		public string Id { get; } = id;

		public string Label { get; set; } = label;

		public double X { get; set; }

		public double Y { get; set; }

		/// <summary><c>anchor</c>, <c>component</c> or <c>pipeline-component</c>.</summary>
		public string ClassName { get; set; } = "";

		public double? LabelOffsetX { get; set; }

		public double? LabelOffsetY { get; set; }

		/// <summary><c>null</c> where the db's value is <c>undefined</c>: for an anchor and a pipeline component.</summary>
		public bool? Inertia { get; set; }

		public WardleyStrategy? SourceStrategy { get; set; }

		public bool InPipeline { get; set; }

		public bool IsPipelineParent { get; set; }
	}

	internal sealed class Link(string source, string target, bool dashed, string? label, WardleyFlow? flow)
	{
		public string Source { get; } = source;

		public string Target { get; } = target;

		public bool Dashed { get; } = dashed;

		public string? Label { get; } = label;

		public WardleyFlow? Flow { get; } = flow;
	}

	internal sealed class Trend(string nodeId, double targetX, double targetY)
	{
		public string NodeId { get; } = nodeId;

		public double TargetX { get; } = targetX;

		public double TargetY { get; } = targetY;
	}

	internal sealed class Pipeline(string nodeId, List<string> componentIds)
	{
		public string NodeId { get; } = nodeId;

		public List<string> ComponentIds { get; } = componentIds;
	}

	internal sealed class Annotation(double number, double x, double y, string text)
	{
		public double Number { get; } = number;

		public double X { get; } = x;

		public double Y { get; } = y;

		public string Text { get; } = text;
	}

	/// <summary>A note's text or an accelerator's name, at its position.</summary>
	internal sealed class Mark(string text, double x, double y)
	{
		public string Text { get; } = text;

		public double X { get; } = x;

		public double Y { get; } = y;
	}

	public static WardleyData Build(WardleyDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var data = new WardleyData();
		var nodes = new Dictionary<string, Node>(StringComparer.Ordinal);
		if (document.Size is { } size)
		{
			data.Size = size;
		}

		foreach (var stage in document.Stages)
		{
			data.Stages.Add(stage.SecondName is { } second ? $"{JsTrim(stage.Name)} / {JsTrim(second)}" : JsTrim(stage.Name));
			if (stage.Boundary is { } boundary)
			{
				data.StageBoundaries.Add(boundary);
			}
		}

		foreach (var anchor in document.Anchors)
		{
			AddNode(data, nodes, anchor.Name, anchor.Name, Percent(anchor.Evolution), Percent(anchor.Visibility), "anchor", null, null, null, null);
		}

		foreach (var component in document.Components)
		{
			var offset = component.Label;
			AddNode(
				data,
				nodes,
				component.Name,
				component.Name,
				Percent(component.Evolution),
				Percent(component.Visibility),
				"component",
				offset.HasValue ? offset.Value.X : null,
				offset.HasValue ? offset.Value.Y : null,
				component.Inertia,
				component.Strategy);
		}

		foreach (var note in document.Notes)
		{
			data.Notes.Add(new Mark(note.Text, Percent(note.Evolution), Percent(note.Visibility)));
		}

		var pipelines = new Dictionary<string, Pipeline>(StringComparer.Ordinal);
		foreach (var pipeline in document.Pipelines)
		{
			var parent = nodes[pipeline.Parent];
			var started = new Pipeline(pipeline.Parent, []);
			if (pipelines.TryGetValue(pipeline.Parent, out var replaced))
			{
				data.Pipelines[data.Pipelines.IndexOf(replaced)] = started;
			}
			else
			{
				data.Pipelines.Add(started);
			}

			pipelines[pipeline.Parent] = started;
			parent.IsPipelineParent = true;
			foreach (var component in pipeline.Components)
			{
				var id = pipeline.Parent + "_" + component.Name;
				var offset = component.Label;
				AddNode(data, nodes, id, component.Name, Percent(component.Evolution), parent.Y, "pipeline-component", offset.HasValue ? offset.Value.X : null, offset.HasValue ? offset.Value.Y : null, null, null);
				started.ComponentIds.Add(id);
				nodes[id].InPipeline = true;
			}
		}

		foreach (var link in document.Links)
		{
			var arrow = ArrowText(link);
			var dashed = arrow is not null && (arrow.Contains("-.->", StringComparison.Ordinal) || arrow.Contains(".-.", StringComparison.Ordinal));
			var flow = link.FromPort ?? link.ToPort;
			string? flowLabel = null;
			if (arrow is not null && arrow.StartsWith('+'))
			{
				flowLabel = link.ArrowLabel;
				flow ??= arrow.Contains("<>", StringComparison.Ordinal) ? WardleyFlow.Both
					: arrow.Contains('<') ? WardleyFlow.Backward
					: arrow.Contains('>') ? WardleyFlow.Forward
					: null;
			}

			data.Links.Add(new Link(ResolveNodeId(data, nodes, link.From), ResolveNodeId(data, nodes, link.To), dashed, flowLabel ?? link.Label, flow));
		}

		var trends = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var evolve in document.Evolves)
		{
			if (nodes.TryGetValue(evolve.Component, out var node))
			{
				var trend = new Trend(evolve.Component, Percent(evolve.Target), node.Y);
				if (trends.TryGetValue(evolve.Component, out var at))
				{
					data.Trends[at] = trend;
				}
				else
				{
					trends[evolve.Component] = data.Trends.Count;
					data.Trends.Add(trend);
				}
			}
		}

		if (document.AnnotationsBox is { } box)
		{
			data.AnnotationsBox = (Percent(box.Evolution), Percent(box.Visibility));
		}

		foreach (var annotation in document.Annotations)
		{
			data.Annotations.Add(new Annotation(annotation.Number, Percent(annotation.Evolution), Percent(annotation.Visibility), annotation.Text));
		}

		foreach (var accelerator in document.Accelerators)
		{
			data.Accelerators.Add(new Mark(accelerator.Name, Percent(accelerator.Evolution), Percent(accelerator.Visibility)));
		}

		foreach (var deaccelerator in document.Deaccelerators)
		{
			data.Deaccelerators.Add(new Mark(deaccelerator.Name, Percent(deaccelerator.Evolution), Percent(deaccelerator.Visibility)));
		}

		return data;
	}

	/// <summary>
	/// The arrow's text as the source wrote it, which <c>populateDb</c> searches for <c>-.-&gt;</c>, <c>&lt;&gt;</c>,
	/// <c>&lt;</c> and <c>&gt;</c>, or <c>null</c> without an arrow.
	/// </summary>
	internal static string? ArrowText(WardleyLink link) =>
		link.Arrow switch
		{
			null => null,
			WardleyArrow.Plain => "->",
			WardleyArrow.Solid => "-->",
			WardleyArrow.Dashed => "-.->",
			WardleyArrow.Head => ">",
			_ => "+'" + link.ArrowLabel + "'" + link.ArrowFlow switch
			{
				WardleyFlow.Both => "<>",
				WardleyFlow.Backward => "<",
				_ => ">",
			},
		};

	/// <summary>
	/// <c>addNode</c>: a new id goes at the end of the map, and a known one keeps its place, takes the new values, keeps its
	/// class and label offsets where the new ones are <c>undefined</c>, and keeps its pipeline marks.
	/// </summary>
	private static void AddNode(
		WardleyData data,
		Dictionary<string, Node> nodes,
		string id,
		string label,
		double x,
		double y,
		string className,
		double? labelOffsetX,
		double? labelOffsetY,
		bool? inertia,
		WardleyStrategy? strategy)
	{
		if (!nodes.TryGetValue(id, out var node))
		{
			node = new Node(id, label);
			nodes.Add(id, node);
			data.Nodes.Add(node);
		}

		node.Label = label;
		node.X = x;
		node.Y = y;
		node.ClassName = className;
		node.LabelOffsetX = labelOffsetX ?? node.LabelOffsetX;
		node.LabelOffsetY = labelOffsetY ?? node.LabelOffsetY;
		node.Inertia = inertia;
		node.SourceStrategy = strategy;
	}

	/// <summary><c>resolveNodeId</c>: the name when it is an id, else the id of the first node whose label it is, else the name.</summary>
	private static string ResolveNodeId(WardleyData data, Dictionary<string, Node> nodes, string name)
	{
		if (nodes.ContainsKey(name))
		{
			return name;
		}

		foreach (var node in data.Nodes)
		{
			if (node.Label == name)
			{
				return node.Id;
			}
		}

		return name;
	}

	/// <summary><c>toPercent</c> of a value the parser has checked.</summary>
	internal static double Percent(double value) => value <= 1 ? value * 100 : value;

	private static string JsTrim(string text)
	{
		var start = 0;
		var end = text.Length;
		while (start < end && Parsing.PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		while (end > start && Parsing.PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
	}
}
