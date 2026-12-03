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
	public static void Add(List<string> facts, UsecaseDocument document)
	{
		var db = UsecaseModelBuilder.Build(document) ?? throw new InvalidOperationException("STM accepted a use case diagram its db refuses.");
		facts.Add(ConfigLines.Line("direction", db.Direction == "TB" ? "TD" : db.Direction));
		foreach (var actor in db.Actors)
		{
			facts.Add(ConfigLines.Line("actor", actor.Id, Plain(actor.Label), actor.Type, Yes(actor.Business), Decode(actor.Stereotype), actor.ParentId ?? ""));
			if (actor.Icon is { } icon)
			{
				facts.Add(ConfigLines.Line("icon", actor.Id, icon));
			}
		}

		foreach (var useCase in db.UseCases)
		{
			facts.Add(ConfigLines.Line("usecase", useCase.Id, Plain(useCase.Label), useCase.Shape, Yes(useCase.Business), Decode(useCase.Stereotype), useCase.ParentId ?? ""));
		}

		foreach (var boundary in db.Boundaries)
		{
			facts.Add(ConfigLines.Line("boundary", boundary.Id, Plain(boundary.Label), boundary.Type, string.Join(',', boundary.Members.Order(StringComparer.Ordinal))));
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
		}

		foreach (var note in db.Notes)
		{
			facts.Add(ConfigLines.Line("note", note.Target, Plain(note.Label)));
		}

		foreach (var json in db.JsonNodes)
		{
			facts.Add(ConfigLines.Line("json", json.Id));
			for (var i = 0; i < json.Rows.Count; i++)
			{
				facts.Add(ConfigLines.Line("row", json.Id, i.ToString(System.Globalization.CultureInfo.InvariantCulture), Decode(json.Rows[i].Key), Decode(json.Rows[i].Value)));
			}
		}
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
