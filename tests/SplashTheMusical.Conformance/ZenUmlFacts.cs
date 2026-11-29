using SplashTheMusical.Diagrams.ZenUml;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s ZenUML extractor, which reads @zenuml/core's drawing, over <see cref="ZenUmlData"/>: the
/// title, the participants left to right with their labels and whether an icon is drawn, the groups with their members,
/// each message by kind with its ends, the return each assignment draws, each fragment with its condition and the label
/// of each later section, the comments and the dividers. Text is read as the extractor reads an element's text, with
/// each run of space one space and the ends trimmed.
/// </summary>
internal static class ZenUmlFacts
{
	private static readonly HashSet<string> Icons = new(StringComparer.Ordinal)
	{
		"actor", "database", "ec2", "lambda", "azurefunction", "sqs", "sns", "iam", "boundary", "control", "entity",
	};

	public static void Add(List<string> facts, ZenUmlDocument document, string svg)
	{
		var data = ZenUmlData.From(document);
		var shown = new List<string>();
		if (data.Title is { } title && Norm(title) is { Length: > 0 } heading)
		{
			facts.Add(ConfigLines.Line("title", heading));
			shown.Add(heading);
		}

		for (var i = 0; i < data.Participants.Count; i++)
		{
			var participant = data.Participants[i];
			var starter = participant.Name == ZenUmlData.DefaultStarter && participant.IsStarter;
			var label = starter ? "" : Norm(participant.DisplayName);
			facts.Add(ConfigLines.Line("participant", i.ToString(System.Globalization.CultureInfo.InvariantCulture), participant.Name, label));
			if (starter || (participant.Type is { } type && Icons.Contains(type.ToLowerInvariant())))
			{
				facts.Add(ConfigLines.Line("icon", participant.Name));
			}

			shown.Add(label);
		}

		Groups(facts, data, shown);
		foreach (var statement in data.Statements)
		{
			var comment = statement.Comment is { } raw ? Norm(string.Concat(ZenUmlText.MarkdownLines(raw))) : "";
			if (comment.Length > 0)
			{
				facts.Add(ConfigLines.Line("comment", comment));
				shown.Add(comment);
			}

			switch (statement.Kind)
			{
				case ZenUmlDrawnKind.Sync:
					Message(facts, shown, "sync", statement.From, statement.To, statement.Label);
					if (statement.AssignmentReturn is { } assignee && statement.From != statement.To)
					{
						Message(facts, shown, "return", statement.To, statement.From, assignee);
					}

					break;
				case ZenUmlDrawnKind.Async:
					Message(facts, shown, "async", statement.From, statement.To, statement.Label);
					break;
				case ZenUmlDrawnKind.Creation:
					Message(facts, shown, "create", statement.From, statement.To, statement.Label);
					if (statement.AssignmentReturn is { } created)
					{
						Message(facts, shown, "return", statement.To, statement.From, created);
					}

					break;
				case ZenUmlDrawnKind.Return:
					Message(facts, shown, "return", statement.From, statement.To, statement.Label);
					break;
				case ZenUmlDrawnKind.Divider:
					facts.Add(ConfigLines.Line("divider", Norm(statement.Label)));
					shown.Add(Norm(statement.Label));
					break;
				case ZenUmlDrawnKind.Fragment:
					var kind = statement.FragmentKind == "tcf" ? "try" : statement.FragmentKind!;
					facts.Add(ConfigLines.Line("fragment", kind, Norm(statement.Label)));
					shown.Add(Norm(statement.Label));
					foreach (var section in statement.Sections)
					{
						facts.Add(ConfigLines.Line("section", kind, Norm(section)));
						shown.Add(Norm(section));
					}

					break;
			}
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="ZenUmlLayout.Boxes"/>: the title, the participants, the groups, the
	/// messages named by their ends and the fragments named by kind and condition, with " #2" and on for a name used
	/// again, and the viewBox as the canvas.
	/// </summary>
	public static string Boxes(List<string> boxes, ZenUmlLayout layout)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var box in layout.Boxes)
		{
			var key = box.Kind + "\t" + Norm(box.Name);
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(box.Kind, n > 1 ? $"{Norm(box.Name)} #{n}" : box.Name, box.Rect.X, box.Rect.Y, box.Rect.Width, box.Rect.Height));
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	private static void Message(List<string> facts, List<string> shown, string kind, string from, string to, string label)
	{
		facts.Add(ConfigLines.Line("message", kind, from, to, Norm(label)));
		shown.Add(Norm(label));
	}

	/// <summary>
	/// <c>buildGroups</c>: the participants that share a group id, in the order the first of each is drawn. The
	/// extractor's members are the participants whose middle is inside the outline, which runs from the first member to
	/// the last.
	/// </summary>
	private static void Groups(List<string> facts, ZenUmlData data, List<string> shown)
	{
		var seen = new List<string>();
		foreach (var participant in data.Participants)
		{
			if (participant.GroupId is { } id && !seen.Contains(id))
			{
				seen.Add(id);
			}
		}

		foreach (var id in seen)
		{
			var first = data.Participants.FindIndex(p => p.GroupId == id);
			var last = data.Participants.FindLastIndex(p => p.GroupId == id);
			var members = data.Participants.GetRange(first, last - first + 1).Select(p => p.Name);
			facts.Add(ConfigLines.Line("group", Norm(id), string.Join(',', members)));
			shown.Add(Norm(id));
		}
	}

	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
