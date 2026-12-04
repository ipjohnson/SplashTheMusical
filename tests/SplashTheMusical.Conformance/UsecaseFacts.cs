using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Usecase;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s usecase extractor over <see cref="UsecaseDb"/>, the port of <c>usecaseDb.ts</c>: the direction,
/// each actor with its type, business flag, stereotype and boundary, and its icon, each use case with its shape, business
/// flag, stereotype and boundary, each boundary with its type and sorted members, each relationship with its ends'
/// markers, its label when it is an association, and its minimum length, each note, and each JSON table with its rows.
/// Text is what the extractor's <c>decode</c> makes of the db's, and a Markdown label loses its <c>**</c>, <c>*</c> and
/// <c>~~</c>.
/// </summary>
internal static class UsecaseFacts
{
	public static void Add(List<string> facts, UsecaseDocument document, string svg)
	{
		var db = UsecaseModelBuilder.Build(document) ?? throw new InvalidOperationException("STM accepted a use case diagram its db refuses.");
		var shown = new List<string>();
		facts.Add(ConfigLines.Line("direction", db.Direction == "TB" ? "TD" : db.Direction));
		foreach (var actor in db.Actors)
		{
			facts.Add(ConfigLines.Line("actor", actor.Id, Plain(actor.Label), actor.Type, Yes(actor.Business), Decode(actor.Stereotype), actor.ParentId ?? ""));
			if (actor.Icon is { } icon)
			{
				facts.Add(ConfigLines.Line("icon", actor.Id, icon));
			}

			shown.Add(Plain(actor.Label));
			shown.Add(Decode(actor.Stereotype));
		}

		foreach (var useCase in db.UseCases)
		{
			facts.Add(ConfigLines.Line("usecase", useCase.Id, Plain(useCase.Label), useCase.Shape, Yes(useCase.Business), Decode(useCase.Stereotype), useCase.ParentId ?? ""));
			shown.Add(Plain(useCase.Label));
			shown.Add(Decode(useCase.Stereotype));
		}

		foreach (var boundary in db.Boundaries)
		{
			facts.Add(ConfigLines.Line("boundary", boundary.Id, Plain(boundary.Label), boundary.Type, string.Join(',', boundary.Members.Order(StringComparer.Ordinal))));
			shown.Add(Plain(boundary.Label));
		}

		foreach (var relationship in db.Relationships)
		{
			var (start, end) = relationship.Type switch
			{
				UsecaseRelationshipType.Association => Ends(relationship.Arrow),
				UsecaseRelationshipType.Generalization => ("none", "triangle"),
				_ => ("none", "arrow"),
			};
			var label = relationship.Type == UsecaseRelationshipType.Association && relationship.Label is { } text ? Plain(text) : "";
			facts.Add(ConfigLines.Line("relation", relationship.Source, relationship.Target, Type(relationship.Type), start, end, label, relationship.Minlen.ToString(System.Globalization.CultureInfo.InvariantCulture)));
			shown.Add(label);
		}

		foreach (var note in db.Notes)
		{
			facts.Add(ConfigLines.Line("note", note.Target, Plain(note.Label)));
			shown.Add(Plain(note.Label));
		}

		foreach (var json in db.JsonNodes)
		{
			facts.Add(ConfigLines.Line("json", json.Id));
			shown.Add(json.Id);
			for (var i = 0; i < json.Rows.Count; i++)
			{
				facts.Add(ConfigLines.Line("row", json.Id, i.ToString(System.Globalization.CultureInfo.InvariantCulture), Decode(json.Rows[i].Key), Decode(json.Rows[i].Value)));
				shown.Add(Decode(json.Rows[i].Key));
				shown.Add(Decode(json.Rows[i].Value));
			}
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's usecase boxes from the module's layout: each actor, use case and JSON table by its id, each note by
	/// its target, and each relationship's path and label by its ends, in the order of the relationships. A note's
	/// connector has no box, and neither has a boundary, whose frame the extractor's lookups do not find. The canvas is
	/// the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, UsecaseDocument document, UsecaseLayout layout)
	{
		var db = UsecaseModelBuilder.Build(document) ?? throw new InvalidOperationException("STM accepted a use case diagram its db refuses.");
		var kinds = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var json in db.JsonNodes)
		{
			kinds[json.Id] = "json";
		}

		foreach (var useCase in db.UseCases)
		{
			kinds[useCase.Id] = "usecase";
		}

		foreach (var actor in db.Actors)
		{
			kinds[actor.Id] = "actor";
		}

		var notes = db.Notes.ToDictionary(note => note.Id, note => note.Target, StringComparer.Ordinal);
		foreach (var box in FlowchartLayout.BoxesOf(layout.Root))
		{
			var (kind, name) = box.Kind switch
			{
				"node" when notes.TryGetValue(box.Name, out var target) => ("note", target),
				"node" when kinds.TryGetValue(box.Name, out var nodeKind) => (nodeKind, box.Name),
				"edge" when !IsNoteEdge(box.Name, notes) => ("relation", box.Name),
				"edge-label" when !IsNoteEdge(box.Name, notes) => ("relation-label", box.Name),
				_ => ((string?)null, box.Name),
			};
			if (kind is not null)
			{
				boxes.Add(StmFactsProvider.Box(kind, name, box.X, box.Y, box.Width, box.Height));
			}
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	private static bool IsNoteEdge(string name, Dictionary<string, string> notes)
	{
		var arrow = name.IndexOf(" --> ", StringComparison.Ordinal);
		return arrow > 0 && notes.ContainsKey(name[..arrow]);
	}

	private static (string Start, string End) Ends(UsecaseArrowType arrow) => arrow switch
	{
		UsecaseArrowType.SolidArrow => ("none", "arrow"),
		UsecaseArrowType.BackArrow => ("arrow", "none"),
		UsecaseArrowType.LineSolid => ("none", "none"),
		UsecaseArrowType.CircleArrow => ("none", "circle"),
		UsecaseArrowType.CrossArrow => ("none", "cross"),
		UsecaseArrowType.CircleArrowReversed => ("circle", "none"),
		_ => ("cross", "none"),
	};

	private static string Type(UsecaseRelationshipType type) => type switch
	{
		UsecaseRelationshipType.Include => "include",
		UsecaseRelationshipType.Extend => "extend",
		UsecaseRelationshipType.Generalization => "generalization",
		_ => "association",
	};

	private static string Yes(bool value) => value ? "yes" : "";

	/// <summary>The extractor's <c>plain</c>: the decoded text, without <c>**</c>, <c>*</c> and <c>~~</c> when it is Markdown.</summary>
	private static string Plain(UsecaseText text)
	{
		var decoded = Decode(text.Text);
		return text.Markdown ? decoded.Replace("**", "", StringComparison.Ordinal).Replace("*", "", StringComparison.Ordinal).Replace("~~", "", StringComparison.Ordinal) : decoded;
	}

	private static string Decode(string? text) => text is null ? "" : FlowchartLabels.HtmlTextOf(text);
}
