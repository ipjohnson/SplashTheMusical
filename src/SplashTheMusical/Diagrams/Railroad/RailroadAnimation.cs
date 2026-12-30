using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// What an animation names on a railroad diagram: each rule as a node, by its name, and each terminal, nonterminal and
/// special box as a node, by its text or as <c>&lt;rule&gt;/&lt;text&gt;</c>, such as <c>number/digit</c>. A rule's
/// boxes are its branches, which <c>expand</c> reveals and a <c>focus</c> on the rule lights. An id an earlier rule or
/// box has takes <c> (2)</c> and on. The lines are no target.
/// </summary>
internal static class RailroadAnimation
{
	private static ScopeWords Words => new("box", "link", "rule or box");

	/// <summary>A rule's id and the ids and texts of its boxes, in the order the renderer draws them.</summary>
	public sealed class RuleIds(string id, string name, IReadOnlyList<(string Id, string Text)> boxes)
	{
		public string Id { get; } = id;

		public string Name { get; } = name;

		public IReadOnlyList<(string Id, string Text)> Boxes { get; } = boxes;
	}

	/// <summary>The ids of the rules and their boxes, in the db's order.</summary>
	public static List<RuleIds> Ids(RailroadDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var taken = new HashSet<string>(StringComparer.Ordinal);
		var rules = new List<RuleIds>(document.Rules.Count);
		var texts = new List<string>();
		foreach (var rule in document.Rules)
		{
			var name = RailroadLayoutStep.Shown(rule.Name);
			var id = Take(name);
			texts.Clear();
			Texts(rule.Definition, texts);
			var boxes = new List<(string Id, string Text)>(texts.Count);
			foreach (var text in texts)
			{
				boxes.Add((Take(id + "/" + text), text));
			}

			rules.Add(new RuleIds(id, name, boxes));
		}

		return rules;

		string Take(string path)
		{
			var id = path;
			for (var n = 2; !taken.Add(id); n++)
			{
				id = $"{path} ({n})";
			}

			return id;
		}
	}

	/// <summary>The text of each box of <paramref name="expression"/>, depth first, as <see cref="RailroadLayoutStep"/> builds them.</summary>
	private static void Texts(RailroadExpression expression, List<string> texts)
	{
		switch (expression)
		{
			case RailroadTerminal terminal:
				texts.Add(RailroadLayoutStep.Shown(terminal.Value));
				break;
			case RailroadNonterminal nonterminal:
				texts.Add(RailroadLayoutStep.Shown(nonterminal.Name));
				break;
			case RailroadSpecial special:
				texts.Add("? " + RailroadLayoutStep.Shown(special.Text) + " ?");
				break;
			case RailroadSequence sequence:
				sequence.Elements.ForEach(e => Texts(e, texts));
				break;
			case RailroadChoice choice:
				choice.Alternatives.ForEach(e => Texts(e, texts));
				break;
			case RailroadOptional optional:
				Texts(optional.Element, texts);
				break;
			case RailroadRepetition repetition:
				Texts(repetition.Element, texts);
				break;
			case RailroadExclusion exclusion:
				Texts(exclusion.Element, texts);
				texts.Add("-");
				Texts(exclusion.Except, texts);
				break;
			case RailroadLookahead lookahead:
				texts.Add("? " + RailroadLayoutStep.Shown(RailroadText.LookaheadText(lookahead)) + " ?");
				break;
		}
	}

	/// <summary>Each rule followed by its boxes, all nodes, and each rule's boxes as its branches.</summary>
	public static AnimationScope Scope(RailroadDocument document)
	{
		var elements = new List<ScopeElement>();
		var branches = new Dictionary<string, IReadOnlyList<ScopeBranch>>(StringComparer.Ordinal);
		foreach (var rule in Ids(document))
		{
			elements.Add(new ScopeElement(new AnimationElement(rule.Id, AnimationElementKind.Node), rule.Id, rule.Name, null, null, []));
			var boxes = new List<ScopeBranch>(rule.Boxes.Count);
			foreach (var (id, text) in rule.Boxes)
			{
				var box = new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), id, text, null, null, []);
				elements.Add(box);
				boxes.Add(new ScopeBranch(null, box));
			}

			branches[rule.Id] = boxes;
		}

		return AnimationScope.Graph("railroad diagram", elements, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal), Words, branches: branches);
	}

	/// <summary>Each rule a position, in source order, with its boxes.</summary>
	public static AnimationOrder Order(AnimationScope scope)
	{
		var positions = new List<IReadOnlyList<ScopeElement>>();
		foreach (var rule in scope.Elements)
		{
			if (scope.Branches.TryGetValue(rule.Element.Id, out var boxes))
			{
				var position = new List<ScopeElement>(boxes.Count + 1) { rule };
				foreach (var box in boxes)
				{
					position.Add(box.Child);
				}

				positions.Add(position);
			}
		}

		return new AnimationOrder(positions, []);
	}

	/// <summary>
	/// Where an element is drawn: a rule's name, definition and markers, anchored at its name, and a box's rect.
	/// </summary>
	public static AttentionPlace? Place(RailroadLayout layout, AnimationElement element)
	{
		foreach (var rule in layout.Rules)
		{
			if (rule.Owner == element.Id)
			{
				return new AttentionPlace(Extent(rule, layout.Font.Size), NameBox(rule, layout.Font.Size));
			}
		}

		foreach (var box in Boxes(layout))
		{
			if (box.Id == element.Id)
			{
				return new AttentionPlace(box.Bounds, box.Bounds);
			}
		}

		return null;
	}

	/// <summary>Each box of the diagram with its rect in the root's coordinates.</summary>
	public static List<(string Id, ShapeBounds Bounds)> Boxes(RailroadLayout layout)
	{
		var boxes = new List<(string Id, ShapeBounds Bounds)>();
		foreach (var rule in layout.Rules)
		{
			AddBoxes(boxes, rule.Definition, rule.DefinitionX, rule.Y + rule.DefinitionY);
		}

		return boxes;
	}

	private static void AddBoxes(List<(string Id, ShapeBounds Bounds)> boxes, RailroadItem item, double x, double y)
	{
		if (item.Placed)
		{
			x += item.X;
			y += item.Y;
		}

		if (item.Children.Count == 0)
		{
			boxes.Add((item.Owner, new ShapeBounds(x, y, x + item.Width, y + item.Height)));
			return;
		}

		foreach (var child in item.Children)
		{
			AddBoxes(boxes, child, x, y);
		}
	}

	/// <summary>
	/// The box round a rule's name, its definition and its markers in the root's coordinates, the name taken as
	/// <paramref name="fontSize"/> high above its baseline and half that below.
	/// </summary>
	public static ShapeBounds Extent(RailroadRuleDrawing rule, double fontSize)
	{
		var top = Math.Min(rule.DefinitionY, rule.BaselineY - Math.Max(fontSize, rule.MarkerRadius));
		var bottom = Math.Max(rule.DefinitionY + rule.Definition.Height, rule.BaselineY + Math.Max(fontSize / 2, rule.MarkerRadius));
		return new ShapeBounds(0, rule.Y + top, rule.EndX + rule.MarkerRadius, rule.Y + bottom);
	}

	/// <summary>The box round a rule's name and <c>=</c>, which ends 20 before the start marker's centre.</summary>
	public static ShapeBounds NameBox(RailroadRuleDrawing rule, double fontSize) =>
		new(0, rule.Y + rule.BaselineY - fontSize, Math.Max(0, rule.StartX - 20), rule.Y + rule.BaselineY + (fontSize / 2));
}
