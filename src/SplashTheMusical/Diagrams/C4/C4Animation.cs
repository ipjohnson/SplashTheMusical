using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.C4;

/// <summary>
/// What the animation names on a C4 diagram: its persons, systems, containers and components as nodes, its boundaries
/// and deployment nodes as groups, each by its alias or its label, and its relations in the order the db keeps them,
/// each <c>rel:&lt;n&gt;</c> from 1 and named by its ends, with its label as its <c>|text|</c>. A <c>C4Dynamic</c>
/// diagram's relations are also named by the number it draws before each label, alone or in a range such as
/// <c>1..3</c>.
/// </summary>
internal static class C4Animation
{
	private static readonly ScopeWords Words = new("element", "relation", "element, boundary or relation");

	public static AnimationScope Scope(C4Document document)
	{
		var db = C4Db.From(document);
		var elements = new List<ScopeElement>();
		var members = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		var aliases = new HashSet<string>(StringComparer.Ordinal);
		foreach (var shape in db.Shapes)
		{
			var alias = shape.StringOf("alias") ?? "";
			aliases.Add(alias);
			elements.Add(new ScopeElement(new AnimationElement(alias, AnimationElementKind.Node), alias, Label(shape, alias), null, null, []));
			Member(shape.StringOf("parentBoundary"), alias);
		}

		// The first boundary is the db's global one, which is not drawn.
		for (var b = 1; b < db.Boundaries.Count; b++)
		{
			var boundary = db.Boundaries[b];
			var alias = boundary.StringOf("alias") ?? "";
			aliases.Add(alias);
			elements.Add(new ScopeElement(new AnimationElement(alias, AnimationElementKind.Group), alias, Label(boundary, alias), null, null, []));
			Member(boundary.StringOf("parentBoundary"), alias);
		}

		var dynamic = document.Kind == C4DiagramKind.Dynamic;
		for (var i = 0; i < db.Rels.Count; i++)
		{
			var rel = db.Rels[i];
			var number = (i + 1).ToString(CultureInfo.InvariantCulture);
			var sourceId = dynamic && !aliases.Contains(number) ? number : null;
			elements.Add(new ScopeElement(new AnimationElement(RelId(i), AnimationElementKind.Edge), sourceId, rel.TextOf("label") ?? "", rel.StringOf("from"), rel.StringOf("to"), []));
		}

		var children = new Dictionary<string, IReadOnlyList<string>>(members.Count, StringComparer.Ordinal);
		foreach (var (key, value) in members)
		{
			children.Add(key, value);
		}

		return AnimationScope.Graph("C4 diagram", elements, children, Words, numbered: dynamic);

		void Member(string? parent, string alias)
		{
			if (parent is null or "" or "global")
			{
				return;
			}

			if (!members.TryGetValue(parent, out var list))
			{
				members[parent] = list = [];
			}

			list.Add(alias);
		}
	}

	/// <summary>The id of the relation at <paramref name="index"/> of the db's, from 0.</summary>
	public static string RelId(int index) => "rel:" + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The paint and path of an element: a shape's and a boundary's inline fill and stroke, and a relation's line.</summary>
	public static AnimationTarget Target(C4Layout layout, AnimationElement element)
	{
		switch (element.Kind)
		{
			case AnimationElementKind.Edge:
				return Rel(layout, element.Id) is { } rel ? new(null, rel.Stroke, PathData(rel)) : default;
			default:
				foreach (var drawing in layout.Drawings)
				{
					switch (drawing)
					{
						case C4ShapeDrawing shape when shape.Alias == element.Id && element.Kind == AnimationElementKind.Node:
							return new(shape.Fill, shape.Stroke, null);
						case C4BoundaryDrawing boundary when boundary.Alias == element.Id && element.Kind == AnimationElementKind.Group:
							return new(boundary.Fill, boundary.Stroke, null);
					}
				}

				return default;
		}
	}

	/// <summary>
	/// Where an element is drawn: a shape's outline, a boundary's frame, and a relation's line and texts, anchored at the
	/// middle of its label.
	/// </summary>
	public static AttentionPlace? Place(C4Layout layout, AnimationElement element)
	{
		if (element.Kind == AnimationElementKind.Edge)
		{
			if (Rel(layout, element.Id) is not { } rel)
			{
				return null;
			}

			var box = ShapeBounds.None.Add(rel.Start.X, rel.Start.Y).Add(rel.End.X, rel.End.Y);
			var (x, y) = ((rel.Start.X + rel.End.X) / 2, (rel.Start.Y + rel.End.Y) / 2);
			if (FirstText(rel.Texts) is { } label)
			{
				(x, y) = (label.X, label.Y + label.Dy);
				box = box.Add(x, y);
			}

			return new AttentionPlace(box, new ShapeBounds(x, y, x, y));
		}

		foreach (var drawing in layout.Drawings)
		{
			switch (drawing)
			{
				case C4ShapeDrawing shape when shape.Alias == element.Id && element.Kind == AnimationElementKind.Node:
					var outline = new ShapeBounds(shape.X, shape.Y, shape.X + shape.Width, shape.Y + shape.Height);
					return new AttentionPlace(outline, outline);
				case C4BoundaryDrawing boundary when boundary.Alias == element.Id && element.Kind == AnimationElementKind.Group:
					var frame = new ShapeBounds(boundary.X, boundary.Y, boundary.X + boundary.Width, boundary.Y + boundary.Height);
					return new AttentionPlace(frame, frame);
			}
		}

		return null;
	}

	/// <summary>The path of a relation's line as <see cref="C4Renderer"/> draws it: a straight line for the first, and its quadratic curve for the others.</summary>
	public static string PathData(C4RelDrawing rel) =>
		rel.IsLine ? $"M{N(rel.Start.X)},{N(rel.Start.Y)} L{N(rel.End.X)},{N(rel.End.Y)}" : rel.PathData;

	private static C4RelDrawing? Rel(C4Layout layout, string id)
	{
		var index = id.StartsWith("rel:", StringComparison.Ordinal) && int.TryParse(id.AsSpan(4), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n - 1 : -1;
		return index >= 0 && index < layout.Rels.Count ? layout.Rels[index] : null;
	}

	private static C4TextLine? FirstText(IReadOnlyList<C4TextLine> texts)
	{
		foreach (var text in texts)
		{
			if (text.Text.Length > 0)
			{
				return text;
			}
		}

		return null;
	}

	private static string Label(C4DbItem item, string alias) => item["label"] is { Argument: null } && item.TextOf("label") is { Length: > 0 } label ? label : alias;

	private static string N(double value) => JsNumber.ToString(value);
}
