// Upstream: packages/mermaid/src/diagrams/usecase/usecaseDb.ts
// Upstream: packages/mermaid/src/diagrams/usecase/usecaseRenderer.ts
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>What a use case diagram's node is, which picks its drawing in <see cref="UsecaseShapes"/>.</summary>
internal enum UsecaseNodeKind
{
	Actor,
	Ellipse,
	Business,
	Json,
	Boundary,
}

/// <summary>What <c>getData</c> gives a use case diagram's node besides the fields of every node.</summary>
internal sealed class UsecaseNodeContent(
	UsecaseNodeKind kind,
	string actorType = "normal",
	bool business = false,
	string? stereotype = null,
	IReadOnlyList<UsecaseJson.Row>? rows = null,
	string? boundaryType = null,
	string? icon = null)
{
	public UsecaseNodeKind Kind { get; } = kind;

	/// <summary>An actor's <c>actorType</c>: <c>normal</c>, <c>hollow</c>, <c>awesome</c> or <c>icon</c>.</summary>
	public string ActorType { get; } = actorType;

	public bool Business { get; } = business;

	/// <summary>The stereotype an actor or a business use case draws under or over its label, escaped, or <c>null</c>.</summary>
	public string? Stereotype { get; } = stereotype;

	/// <summary>A JSON table's rows, escaped.</summary>
	public IReadOnlyList<UsecaseJson.Row>? Rows { get; } = rows;

	/// <summary>A boundary's <c>boundaryType</c>: <c>rect</c> or <c>package</c>.</summary>
	public string? BoundaryType { get; } = boundaryType;

	public string? Icon { get; } = icon;

	/// <summary>The width <c>insertLabel</c> wraps a JSON table's cells at: <c>flowchart.wrappingWidth</c>, or <c>createText</c>'s 200.</summary>
	public double CellWrapWidth { get; init; } = 200;
}

/// <summary>
/// <c>getData</c> of <c>usecaseDb.ts</c> with <c>prepareUsecaseLayoutData</c> of <c>usecaseRenderer.ts</c>: the actors,
/// the use cases, the notes, the JSON tables and the boundaries as nodes in that order, then the relationships and the
/// notes' connectors as edges. A plain label is escaped, and the stereotype of an ellipse or a rect use case that is not
/// a business one joins its label as Markdown.
/// </summary>
internal static class UsecaseData
{
	/// <param name="cellWrapWidth"><c>flowchart.wrappingWidth</c>, which a JSON table's cells wrap at.</param>
	public static (List<FlowNode> Nodes, List<FlowEdge> Edges) Get(UsecaseDb db, FlowchartFont actorFont, FlowchartFont usecaseFont, double? cellWrapWidth)
	{
		ArgumentNullException.ThrowIfNull(db);
		var nodes = new List<FlowNode>(db.Actors.Count + db.UseCases.Count + db.Notes.Count + db.JsonNodes.Count + db.Boundaries.Count);
		var colorIndex = 0;
		var boundaryColorIndex = 0;
		foreach (var actor in db.Actors)
		{
			nodes.Add(new FlowNode
			{
				Id = actor.Id,
				DomId = DomId(actor.Id),
				Label = Label(actor.Label),
				LabelType = Type(actor.Label),
				Shape = actor.Type switch
				{
					"hollow" => "usecaseActorHollow",
					"awesome" => "usecaseActorAwesome",
					"icon" => "usecaseActorIcon",
					_ => "usecaseActor",
				},
				Padding = 10,
				ColorIndex = colorIndex++,
				Classes = Classes(["default", "usecase-actor", "usecase-actor-" + actor.Type, actor.Business ? "usecase-business" : null], actor.Classes),
				CssStyles = [.. actor.Styles],
				CssCompiledStyles = CompiledStyles(db, actor.Classes),
				ParentId = actor.ParentId,
				LabelFont = actorFont,
				Usecase = new UsecaseNodeContent(
					UsecaseNodeKind.Actor,
					actor.Type,
					actor.Business,
					actor.Stereotype is { } stereotype ? Escape(stereotype) : null,
					icon: actor.Type == "icon" ? IconName(actor.Icon) : null),
			});
		}

		foreach (var useCase in db.UseCases)
		{
			var ellipse = useCase.Shape == "ellipse";
			var business = ellipse && useCase.Business;
			var label = Label(useCase.Label);
			var type = Type(useCase.Label);
			string? stereotype = useCase.Stereotype is { } text ? Escape(text) : null;
			if (stereotype is not null && !business)
			{
				label = $"«{EscapeMarkdown(stereotype)}»<br/>{(type == FlowchartLabelType.Markdown ? label : EscapeMarkdown(label))}";
				type = FlowchartLabelType.Markdown;
				stereotype = null;
			}

			nodes.Add(new FlowNode
			{
				Id = useCase.Id,
				DomId = DomId(useCase.Id),
				Label = label,
				LabelType = type,
				Shape = business ? "usecaseBusiness" : ellipse ? "usecaseEllipse" : useCase.Shape,
				Padding = ellipse ? 20 : 10,
				ColorIndex = colorIndex++,
				Classes = Classes(["default", "usecase-element", "usecase-" + useCase.Shape, useCase.Business ? "usecase-business" : null], useCase.Classes),
				CssStyles = [.. useCase.Styles],
				CssCompiledStyles = CompiledStyles(db, useCase.Classes),
				ParentId = useCase.ParentId,
				LabelFont = usecaseFont,
				SpreadPorts = ellipse,
				Usecase = ellipse ? new UsecaseNodeContent(business ? UsecaseNodeKind.Business : UsecaseNodeKind.Ellipse, business: business, stereotype: stereotype) : null,
			});
		}

		foreach (var note in db.Notes)
		{
			nodes.Add(new FlowNode
			{
				Id = note.Id,
				DomId = DomId(note.Id),
				Label = Label(note.Label),
				LabelType = Type(note.Label),
				Shape = "note",
				Padding = 10,
				Classes = "default usecase-note",
			});
		}

		foreach (var json in db.JsonNodes)
		{
			var content = new UsecaseNodeContent(UsecaseNodeKind.Json, rows: EscapedRows(json.Rows))
			{
				CellWrapWidth = cellWrapWidth is { } wrap && wrap != 0 && !double.IsNaN(wrap) ? wrap : 200,
			};
			nodes.Add(new FlowNode
			{
				Id = json.Id,
				DomId = DomId(json.Id),
				Label = Escape(json.Id),
				LabelType = FlowchartLabelType.String,
				Shape = "usecaseJsonTable",
				Padding = 10,
				Classes = Classes(["default", "usecase-json-table"], json.Classes),
				CssStyles = [.. json.Styles],
				CssCompiledStyles = CompiledStyles(db, json.Classes),
				Usecase = content,
			});
		}

		foreach (var boundary in db.Boundaries)
		{
			nodes.Add(new FlowNode
			{
				Id = boundary.Id,
				DomId = DomId(boundary.Id),
				IsGroup = true,
				Label = Label(boundary.Label),
				LabelType = Type(boundary.Label),
				Shape = "usecaseSystemBoundary",
				Padding = 20,
				ColorIndex = boundaryColorIndex++,
				Classes = Classes(["default", "system-boundary", "system-boundary-" + boundary.Type], boundary.Classes),
				CssStyles = [.. boundary.Styles],
				CssCompiledStyles = CompiledStyles(db, boundary.Classes),
				Usecase = new UsecaseNodeContent(UsecaseNodeKind.Boundary, boundaryType: boundary.Type),
			});
		}

		var edges = new List<FlowEdge>(db.Relationships.Count + db.Notes.Count);
		foreach (var relationship in db.Relationships)
		{
			var (start, end) = relationship.Type switch
			{
				UsecaseRelationshipType.Include or UsecaseRelationshipType.Extend => ("none", "arrow_point"),
				UsecaseRelationshipType.Generalization => ("none", "extension"),
				_ => Markers(relationship.Arrow),
			};
			var labelText = relationship.Type switch
			{
				UsecaseRelationshipType.Include => new UsecaseText("«include»"),
				UsecaseRelationshipType.Extend => new UsecaseText("«extend»"),
				UsecaseRelationshipType.Association => relationship.Label,
				_ => null,
			};
			var type = TypeName(relationship.Type);
			var animated = relationship.Animate || relationship.Animation is not null;
			var animation = animated ? "edge-animation-" + (relationship.Animation ?? "fast") : null;
			edges.Add(new FlowEdge
			{
				Id = relationship.Id,
				Index = edges.Count,
				Start = relationship.Source,
				End = relationship.Target,
				Label = labelText is null ? "" : Label(labelText),
				LabelType = labelText is null ? FlowchartLabelType.String : Type(labelText),
				MinLen = relationship.Minlen,
				ArrowTypeStart = start,
				ArrowTypeEnd = end,
				Pattern = relationship.Type is UsecaseRelationshipType.Include or UsecaseRelationshipType.Extend ? "dotted" : "solid",
				Classes = Classes(["default", "relationship", "relationship-" + type], [.. relationship.Classes, .. animation is null ? [] : new[] { animation }]),
				Styles = [.. relationship.Styles],
				CssCompiledStyles = CompiledStyles(db, relationship.Classes),
				Animated = animated,
				AnimationClass = animation,
			});
		}

		foreach (var note in db.Notes)
		{
			edges.Add(new FlowEdge
			{
				Id = note.Id + "-edge",
				Index = edges.Count,
				Start = note.Id,
				End = note.Target,
				ArrowTypeStart = "none",
				ArrowTypeEnd = "none",
				Pattern = "dotted",
				Classes = "default relationship relationship-note",
				CssCompiledStyles = CompiledStyles(db, []),
			});
		}

		return (nodes, edges);
	}

	/// <summary><c>usecaseNodeDomId</c>: <c>usecase-</c> and the id with each run outside <c>[\w-]</c> as <c>_</c>, trimmed of <c>_</c>.</summary>
	public static string DomId(string id)
	{
		var text = new System.Text.StringBuilder(id.Length);
		var inRun = false;
		foreach (var c in id)
		{
			if (char.IsAsciiLetterOrDigit(c) || c is '_' or '-')
			{
				text.Append(c);
				inRun = false;
			}
			else if (!inRun)
			{
				text.Append('_');
				inRun = true;
			}
		}

		var trimmed = text.ToString().Trim('_');
		return "usecase-" + (trimmed.Length > 0 ? trimmed : "element");
	}

	/// <summary><c>getIconSVG</c>'s name of an icon actor's icon, with the <c>fa</c> prefix when it has none.</summary>
	private static string IconName(string? icon) => icon is null ? "fa:" : icon.Contains(':', StringComparison.Ordinal) ? icon : "fa:" + icon;

	/// <summary><c>escapePlainLabel</c>.</summary>
	public static string Escape(string text) =>
		text.IndexOfAny(['&', '<', '>']) < 0
			? text
			: text.Replace("&", "&amp;", StringComparison.Ordinal).Replace("<", "&lt;", StringComparison.Ordinal).Replace(">", "&gt;", StringComparison.Ordinal);

	/// <summary><c>escapeMarkdownMarkers</c>: a backslash before each <c>*</c>, <c>[</c>, <c>\</c>, <c>]</c>, <c>_</c> and backtick.</summary>
	private static string EscapeMarkdown(string text)
	{
		if (text.IndexOfAny(['*', '[', '\\', ']', '_', '`']) < 0)
		{
			return text;
		}

		var output = new System.Text.StringBuilder(text.Length + 4);
		foreach (var c in text)
		{
			if (c is '*' or '[' or '\\' or ']' or '_' or '`')
			{
				output.Append('\\');
			}

			output.Append(c);
		}

		return output.ToString();
	}

	/// <summary>The label as the renderer gets it: a plain label escaped, a Markdown one as it is.</summary>
	private static string Label(UsecaseText text) => text.Markdown ? text.Text : Escape(text.Text);

	private static FlowchartLabelType Type(UsecaseText text) => text.Markdown ? FlowchartLabelType.Markdown : FlowchartLabelType.String;

	private static (string Start, string End) Markers(UsecaseArrowType arrow) => arrow switch
	{
		UsecaseArrowType.SolidArrow => ("none", "arrow_point"),
		UsecaseArrowType.BackArrow => ("arrow_point", "none"),
		UsecaseArrowType.CircleArrow => ("none", "arrow_circle"),
		UsecaseArrowType.CrossArrow => ("none", "arrow_cross"),
		UsecaseArrowType.CircleArrowReversed => ("arrow_circle", "none"),
		UsecaseArrowType.CrossArrowReversed => ("arrow_cross", "none"),
		_ => ("none", "none"),
	};

	private static string TypeName(UsecaseRelationshipType type) => type switch
	{
		UsecaseRelationshipType.Include => "include",
		UsecaseRelationshipType.Extend => "extend",
		UsecaseRelationshipType.Generalization => "generalization",
		_ => "association",
	};

	/// <summary><c>classNames</c>: the names that are set, then the element's classes, joined by spaces.</summary>
	private static string Classes(string?[] names, IEnumerable<string> classes)
	{
		var joined = new List<string>();
		foreach (var name in names)
		{
			if (!string.IsNullOrEmpty(name))
			{
				joined.Add(name);
			}
		}

		foreach (var name in classes)
		{
			if (name.Length > 0)
			{
				joined.Add(name);
			}
		}

		return string.Join(' ', joined);
	}

	private static List<UsecaseJson.Row> EscapedRows(List<UsecaseJson.Row> rows)
	{
		var escaped = new List<UsecaseJson.Row>(rows.Count);
		foreach (var row in rows)
		{
			escaped.Add(new UsecaseJson.Row(Escape(row.Key), Escape(row.Value)));
		}

		return escaped;
	}

	/// <summary><c>getCompiledStyles</c>: the declarations of <c>default</c> and the classes, the last of each property in its first place.</summary>
	private static List<string> CompiledStyles(UsecaseDb db, IEnumerable<string> classes)
	{
		var compiled = new OrderedDictionary<string, string>(StringComparer.Ordinal);
		Compile(db, compiled, "default");
		foreach (var name in classes)
		{
			Compile(db, compiled, name);
		}

		return [.. compiled.Values];
	}

	private static void Compile(UsecaseDb db, OrderedDictionary<string, string> compiled, string name)
	{
		if (!db.ClassDefs.TryGetValue(name, out var styles))
		{
			return;
		}

		foreach (var raw in styles)
		{
			var style = raw.Trim();
			var separator = style.IndexOf(':', StringComparison.Ordinal);
			var property = (separator < 0 ? style : style[..separator]).Trim();
			if (property.Length > 0)
			{
				compiled[property] = style;
			}
		}
	}
}
