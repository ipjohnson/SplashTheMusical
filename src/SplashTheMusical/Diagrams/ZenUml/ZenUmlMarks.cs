using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// The notes above the participants, the groups and the statements of a ZenUML diagram, and where their marks stand:
/// half over the edge of a participant's box, of a group and of a fragment, and beside the label of a message and of a
/// divider.
/// </summary>
/// <remarks>
/// A participant and a message have the ids of <see cref="ZenUmlAnimation"/>. No animation names a group, a fragment or a
/// divider, so their ids are this class's own.
/// </remarks>
internal static class ZenUmlMarks
{
	private const string GroupPrefix = "group:";
	private const string StatementPrefix = "statement:";

	// How far an arrowhead reaches from its tip.
	private const double ArrowReach = 8;

	public static List<PartNote> Notes(ZenUmlDocument document)
	{
		var notes = new List<PartNote>();
		foreach (var declaration in document.Declarations)
		{
			if (declaration is ZenUmlGroup group)
			{
				PartNote.Add(notes, group.Annotations, new AnimationElement(GroupPrefix + group.Name, AnimationElementKind.Group), group.Name);
				foreach (var participant in group.Participants ?? [])
				{
					AddParticipant(participant);
				}
			}
			else
			{
				AddParticipant((ZenUmlParticipant)declaration);
			}
		}

		if (document.Starter is { } starter && starter.Annotations.Count > 0)
		{
			var name = string.IsNullOrEmpty(starter.Name) ? ZenUmlData.DefaultStarter : starter.Name;
			PartNote.Add(notes, starter.Annotations, new AnimationElement(name, AnimationElementKind.Participant), starter.Name);
		}

		if (!Annotated(document.Statements))
		{
			return notes;
		}

		var (statements, sent) = ZenUmlLayoutStep.Numbered(document, default);
		var drawn = new Dictionary<ZenUmlStatement, ZenUmlNumbered>(ReferenceEqualityComparer.Instance);
		foreach (var statement in statements)
		{
			_ = drawn.TryAdd(statement.Statement, statement);
		}

		AddStatements(document.Statements);
		return notes;

		void AddParticipant(ZenUmlParticipant participant)
		{
			var name = string.IsNullOrEmpty(participant.Name) ? ZenUmlData.MissingParticipant : participant.Name;
			PartNote.Add(notes, participant.Annotations, new AnimationElement(name, AnimationElementKind.Participant), participant.Label ?? name);
		}

		void AddStatements(List<ZenUmlStatement>? block)
		{
			foreach (var statement in block ?? [])
			{
				if (statement.Annotations.Count > 0)
				{
					AddStatement(statement);
				}

				foreach (var inner in ZenUmlLayoutStep.Blocks(statement))
				{
					AddStatements(inner);
				}
			}
		}

		void AddStatement(ZenUmlStatement statement)
		{
			if (!drawn.TryGetValue(statement, out var numbered))
			{
				// The diagram draws nothing of it, so the note stands under the picture without a number.
				PartNote.Add(notes, statement.Annotations, new AnimationElement(StatementPrefix, AnimationElementKind.Node), null);
				return;
			}

			var index = sent.FindIndex(message => message.Number == numbered.Number);
			var element = index >= 0
				? new AnimationElement(ZenUmlAnimation.MessageId(index), AnimationElementKind.Message)
				: new AnimationElement(StatementPrefix + numbered.Number, AnimationElementKind.Node);
			PartNote.Add(notes, statement.Annotations, element, NameOf(numbered));
		}
	}

	public static MarkPlace? Place(ZenUmlLayout layout, ITextMeasurer measurer, PartNote note)
	{
		var (dx, dy) = (layout.ContentX, layout.ContentY);
		var id = note.Element.Id;
		switch (note.Element.Kind)
		{
			case AnimationElementKind.Participant:
				return ZenUmlAnimation.Place(layout, note.Element) is { } participant ? MarkPlace.Around(participant.Anchor) : null;
			case AnimationElementKind.Group:
				return layout.Groups.Find(g => g.Name == id[GroupPrefix.Length..]) is { } group
					? MarkPlace.AroundArea(new ShapeBounds(group.X + dx, group.Y - 2 + dy, group.X + group.Width + dx, group.Y + group.Height + dy))
					: null;
			case AnimationElementKind.Message:
				if (ZenUmlAnimation.Place(layout, note.Element) is not { } message)
				{
					return null;
				}

				return LabelOf(layout, measurer, id) is { } label
					? MarkPlace.Beside(Bounds(label, dx, dy))
					: MarkPlace.On(message.Anchor.MinX, message.Anchor.MinY);
			default:
				var number = id[StatementPrefix.Length..];
				if (layout.Fragments.Find(f => f.Number == number) is { } fragment)
				{
					return MarkPlace.AroundArea(new ShapeBounds(fragment.X + dx, fragment.Y + dy, fragment.X + fragment.Width + dx, fragment.Y + fragment.Height + dy));
				}

				return layout.Dividers.Find(d => d.Number == number) is { } divider ? MarkPlace.Beside(Box(divider, dx, dy)) : null;
		}
	}

	public static MarkSurroundings Surroundings(ZenUmlLayout layout, ITextMeasurer measurer)
	{
		var around = new MarkSurroundings();
		var (dx, dy) = (layout.ContentX, layout.ContentY);
		if (layout.Title is { } title && ZenUmlBoxes.Text(measurer, title, 5, ZenUmlBoxes.TitleY, 16, 600, 0, ZenUmlBaseline.Central) is { } titleBox)
		{
			around.Texts.Add(Bounds(titleBox, 0, 0));
		}

		foreach (var p in layout.Participants)
		{
			around.Shapes.Add((p.Name, new ShapeBounds(p.X - (p.Width / 2) + dx, p.Y + dy, p.X + (p.Width / 2) + dx, p.Y + p.Height + dy)));
			if (!p.IsStarter)
			{
				var label = ZenUmlRenderer.ParticipantLabel(p);
				Add(ZenUmlBoxes.Text(measurer, p.Label, label.X, label.Y, 16, 400, label.Anchor, ZenUmlBaseline.Central));
				Add(p.Stereotype is { } stereotype ? ZenUmlBoxes.Text(measurer, "«" + stereotype + "»", label.StereotypeX, label.StereotypeY, 16, 400, 0.5, ZenUmlBaseline.Central) : null);
			}
		}

		foreach (var l in layout.Lifelines)
		{
			around.AddLine(l.X + 0.5 + dx, l.TopY + dy, l.X + 0.5 + dx, l.BottomY + dy);
		}

		foreach (var g in layout.Groups)
		{
			Add(ZenUmlBoxes.Text(measurer, g.Name, g.X + (g.Width / 2), g.Y + 10, 13, 400, 0.5, ZenUmlBaseline.Middle));
		}

		foreach (var o in layout.Occurrences)
		{
			around.Shapes.Add((null, new ShapeBounds(o.X + dx, o.Y + dy, o.X + o.Width + dx, o.Y + o.Height + dy)));
		}

		for (var i = 0; i < layout.Sent.Count; i++)
		{
			var id = ZenUmlAnimation.MessageId(i);
			Add(LabelOf(layout, measurer, id));
			Add(NumberOf(layout, measurer, layout.Sent[i].Number));
			if (ZenUmlAnimation.Place(layout, new AnimationElement(id, AnimationElementKind.Message)) is { } place)
			{
				// The line is at the bottom of the box, under the label. A self call's loop is the whole of it.
				var box = place.Box;
				around.AddLine(box.MinX, box.MaxY, box.MaxX, box.MaxY, id);
			}
		}

		foreach (var m in layout.Messages)
		{
			AddArrowhead(m.ToX, m.Y);
		}

		foreach (var c in layout.Creations)
		{
			AddArrowhead(ZenUmlRenderer.CreationDrawing(c).ToX, c.Message.Y);
		}

		foreach (var r in layout.Returns)
		{
			AddArrowhead(r.ToX, r.Y);
		}

		foreach (var s in layout.SelfCalls)
		{
			around.Shapes.Add((null, new ShapeBounds(s.X + 1 + dx, s.Y + 16 + dy, s.X + 29 + dx, s.Y + 36 + dy)));
		}

		foreach (var f in layout.Fragments)
		{
			AddFragment(f);
		}

		foreach (var d in layout.Dividers)
		{
			around.Texts.Add(Box(d, dx, dy));
			around.AddLine(dx, d.Y + dy, d.Width + dx, d.Y + dy, StatementPrefix + d.Number);
		}

		foreach (var c in layout.Comments)
		{
			for (var i = 0; i < c.Lines.Count; i++)
			{
				Add(ZenUmlBoxes.Text(measurer, c.Lines[i], c.X, c.Y + (i * 20), 14, 400, 0, ZenUmlBaseline.Alphabetic));
			}
		}

		return around;

		void Add(ZenUmlRect? text)
		{
			if (text is { } box)
			{
				around.Texts.Add(Bounds(box, dx, dy));
			}
		}

		void AddArrowhead(double x, double y) =>
			around.Shapes.Add((null, new ShapeBounds(x + dx - ArrowReach, y + dy - ArrowReach, x + dx + ArrowReach, y + dy + ArrowReach)));

		void AddFragment(ZenUmlFragmentGeometry f)
		{
			var id = StatementPrefix + f.Number;
			var (left, top, right, bottom) = (f.X + dx, f.Y + dy, f.X + f.Width + dx, f.Y + f.Height + dy);
			around.AddLine(left, top, right, top, id);
			around.AddLine(right, top, right, bottom, id);
			around.AddLine(left, bottom, right, bottom, id);
			around.AddLine(left, top, left, bottom, id);
			Add(ZenUmlBoxes.Text(measurer, ZenUmlRenderer.KindLabel(f.Kind), f.X + 27, f.HeaderY + 12, 14, 600, 0, ZenUmlBaseline.Central));
			Add(f.Number is null ? null : ZenUmlBoxes.Text(measurer, f.Number, f.X - 3, f.HeaderY + 8, 12, 100, 1, ZenUmlBaseline.Central));
			Add(ZenUmlBoxes.Text(measurer, f.Label, f.X + 5, f.HeaderY + 40, 14, 400, 0, ZenUmlBaseline.Alphabetic));
			for (var i = 1; i < f.Sections.Count; i++)
			{
				var section = f.Sections[i];
				around.AddLine(left + section.ContentInsetLeft, section.Y + dy, right, section.Y + dy);
				Add(ZenUmlBoxes.Text(measurer, section.Label, f.X + 5, section.Y + 16, 14, 400, 0, ZenUmlBaseline.Alphabetic));
			}
		}
	}

	private static bool Annotated(List<ZenUmlStatement>? statements)
	{
		foreach (var statement in statements ?? [])
		{
			if (statement.Annotations.Count > 0)
			{
				return true;
			}

			foreach (var block in ZenUmlLayoutStep.Blocks(statement))
			{
				if (Annotated(block))
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>A message's label, or its ends when it has none, and a fragment's kind and label.</summary>
	private static string? NameOf(ZenUmlNumbered statement)
	{
		var label = ZenUmlBoxes.Norm(statement.Label);
		if (statement.Fragment is { } kind)
		{
			return label.Length > 0 ? $"{ZenUmlRenderer.KindLabel(kind)}: {label}" : ZenUmlRenderer.KindLabel(kind);
		}

		if (label.Length > 0)
		{
			return label;
		}

		return statement.From.Length > 0 && statement.To.Length > 0 && statement.From != ZenUmlData.DefaultStarter && statement.To != ZenUmlData.DefaultStarter
			? $"{statement.From} to {statement.To}"
			: null;
	}

	/// <summary>The label of the message <paramref name="id"/> names, in the content group's coordinates, or <c>null</c> when it draws none.</summary>
	private static ZenUmlRect? LabelOf(ZenUmlLayout layout, ITextMeasurer measurer, string id)
	{
		var number = ZenUmlAnimation.NumberOf(layout, id);
		if (layout.Messages.Find(m => m.Number == number) is { } message)
		{
			var d = ZenUmlRenderer.MessageDrawing(message);
			return ZenUmlBoxes.Text(measurer, message.Label, d.LabelX, d.LabelY, 14, 400, 0.5, ZenUmlBaseline.Alphabetic);
		}

		if (layout.SelfCalls.Find(s => s.Number == number) is { } self)
		{
			return ZenUmlBoxes.Text(measurer, self.Label, self.X + 6, self.Y + (self.Open ? 15 : 12), 14, 400, 0, ZenUmlBaseline.Alphabetic);
		}

		if (layout.Creations.Find(c => c.Message.Number == number) is { } creation)
		{
			var d = ZenUmlRenderer.CreationDrawing(creation);
			return ZenUmlBoxes.Text(measurer, creation.Message.Label, d.LabelX, d.LabelY, 14, 400, 0.5, ZenUmlBaseline.Alphabetic);
		}

		if (layout.Returns.Find(r => r.Number == number) is not { } returned)
		{
			return null;
		}

		if (returned.IsSelf)
		{
			return ZenUmlBoxes.Text(measurer, returned.Label, returned.FromX + 20, returned.Y - 1, 14, 400, 0, ZenUmlBaseline.Alphabetic);
		}

		var ends = ZenUmlRenderer.ReturnDrawing(returned);
		return ZenUmlBoxes.Text(measurer, returned.Label, ends.LabelX, ends.LabelY, 14, 400, 0.5, ZenUmlBaseline.Alphabetic);
	}

	/// <summary>The number <see cref="ZenUmlRenderer"/> writes before the message, or <c>null</c> for a self return, which has none.</summary>
	private static ZenUmlRect? NumberOf(ZenUmlLayout layout, ITextMeasurer measurer, string number)
	{
		if (layout.Messages.Find(m => m.Number == number) is { } message)
		{
			var d = ZenUmlRenderer.MessageDrawing(message);
			return Number(Math.Min(d.X1, d.X2) - 4, d.LabelY);
		}

		if (layout.SelfCalls.Find(s => s.Number == number) is { } self)
		{
			return Number(self.X - 3, self.Y + 12);
		}

		if (layout.Creations.Find(c => c.Message.Number == number) is { } creation)
		{
			var d = ZenUmlRenderer.CreationDrawing(creation);
			return Number(Math.Min(d.FromX, d.ToX) - 4, d.LabelY);
		}

		return layout.Returns.Find(r => r.Number == number) is { IsSelf: false } returned
			? Number(Math.Min(returned.FromX, returned.ToX) - 4, ZenUmlRenderer.ReturnDrawing(returned).LabelY)
			: null;

		ZenUmlRect? Number(double x, double y) => ZenUmlBoxes.Text(measurer, number, x, y, 12, 100, 1, ZenUmlBaseline.Alphabetic);
	}

	/// <summary>The box <see cref="ZenUmlRenderer"/> draws around a divider's label.</summary>
	private static ShapeBounds Box(ZenUmlDividerGeometry divider, double dx, double dy)
	{
		const double Padding = 9;
		const double HalfHeight = 14;
		var (x, y) = ((divider.Width / 2) + dx, divider.Y + dy);
		var half = (divider.LabelWidth / 2) + Padding;
		return new ShapeBounds(x - half, y - HalfHeight, x + half, y + HalfHeight);
	}

	private static ShapeBounds Bounds(ZenUmlRect rect, double dx, double dy) => new(rect.X + dx, rect.Y + dy, rect.Right + dx, rect.Bottom + dy);
}
