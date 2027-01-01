namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// What the annotations of an ER diagram say of its tables and its groups, which <c>docs/enhanced-diagrams.md</c> gives.
/// An annotation that the parse refused says nothing.
/// </summary>
/// <remarks>
/// A note above a <c>direction</c> is about the subgraph around it, and one above a <c>class</c> or a <c>style</c> about the
/// first table or group it names. A note about nothing that is drawn, such as one above a <c>classDef</c>, is in
/// <see cref="Stray"/>.
/// </remarks>
internal sealed class ErDetails
{
	private readonly ErDb _db;
	private readonly Dictionary<string, ErTableDetails> _tables = new(StringComparer.Ordinal);
	private readonly Dictionary<string, List<string>> _groups = new(StringComparer.Ordinal);

	private ErDetails(ErDb db) => _db = db;

	/// <summary>The notes that stand under the picture.</summary>
	public List<string> Stray { get; } = [];

	/// <summary>The words that an <c>@mark</c> above the keyword line gives a mark, by the mark's name.</summary>
	public Dictionary<string, string> MarkWords { get; } = new(StringComparer.Ordinal);

	public static ErDetails Of(ErDocument document, ErDb db)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(db);
		var details = new ErDetails(db);
		foreach (var annotation in document.DiagramAnnotations)
		{
			if (annotation is { Word: "mark", Ignored: false, Value: { } value } && ErAnnotations.Mark(value) is { } mark)
			{
				details.MarkWords[mark.Name] = mark.Text;
			}
		}

		details.Read(document.Statements, null);
		return details;
	}

	/// <summary>What is said of the table with this name in the source.</summary>
	public ErTableDetails Table(string name)
	{
		if (!_tables.TryGetValue(name, out var table))
		{
			table = new ErTableDetails();
			_tables.Add(name, table);
		}

		return table;
	}

	/// <summary>The notes about the subgraph with this id.</summary>
	public List<string> Group(string id)
	{
		if (!_groups.TryGetValue(id, out var notes))
		{
			notes = [];
			_groups.Add(id, notes);
		}

		return notes;
	}

	private void Read(List<ErStatement> statements, string? group)
	{
		foreach (var statement in statements)
		{
			switch (statement)
			{
				case ErEntity entity when !_db.IsSubgraph(entity.Name):
					Table(entity.Name).Read(entity.Annotations);
					break;
				case ErEntity entity:
					AddNotes(Group(entity.Name), entity.Annotations);
					break;
				case ErSubgraph subgraph:
					var id = subgraph.Id.Trim();
					AddNotes(Group(id), subgraph.Annotations);
					Read(subgraph.Statements, id);
					break;
				case ErDirection when group is not null:
					AddNotes(Group(group), statement.Annotations);
					break;
				case ErStyle style:
					AddNotes(Named(style.Ids), statement.Annotations);
					break;
				case ErClassAssignment assignment:
					AddNotes(Named(assignment.Ids), statement.Annotations);
					break;
				case ErRelationship:
					break;
				default:
					AddNotes(Stray, statement.Annotations);
					break;
			}
		}
	}

	private List<string> Named(List<string> ids)
	{
		foreach (var id in ids)
		{
			if (_db.IsSubgraph(id))
			{
				return Group(id);
			}

			if (_db.Entity(id) is not null)
			{
				return Table(id).Notes;
			}
		}

		return Stray;
	}

	/// <summary>Adds the value of each <c>@note</c> that the parse did not refuse.</summary>
	public static void AddNotes(List<string> notes, IReadOnlyList<MermaidAnnotation> annotations)
	{
		ArgumentNullException.ThrowIfNull(notes);
		ArgumentNullException.ThrowIfNull(annotations);
		foreach (var annotation in annotations)
		{
			if (annotation is { Word: "note", Ignored: false, Value: { } value })
			{
				notes.Add(value);
			}
		}
	}

	/// <summary>Adds the names of an <c>@mark</c> that are not in <paramref name="marks"/> yet.</summary>
	public static void AddMarks(List<string> marks, string value)
	{
		ArgumentNullException.ThrowIfNull(marks);
		foreach (var name in ErAnnotations.Names(value) ?? [])
		{
			if (!marks.Contains(name))
			{
				marks.Add(name);
			}
		}
	}
}

/// <summary>What the annotations above a table say, from every statement that gives the table.</summary>
internal sealed class ErTableDetails
{
	/// <summary>What one row of the table is.</summary>
	public string? About { get; private set; }

	/// <summary>How many rows the table holds, as the source writes it.</summary>
	public string? Rows { get; private set; }

	public List<string> Marks { get; } = [];

	public List<string> Notes { get; } = [];

	public void Read(IReadOnlyList<MermaidAnnotation> annotations)
	{
		ArgumentNullException.ThrowIfNull(annotations);
		ErDetails.AddNotes(Notes, annotations);
		foreach (var annotation in annotations)
		{
			if (annotation.Ignored || annotation.Value is not { } value)
			{
				continue;
			}

			switch (annotation.Word)
			{
				case "about":
					About = value;
					break;
				case "rows" when ErAnnotations.IsNumber(value):
					Rows = value;
					break;
				case "mark":
					ErDetails.AddMarks(Marks, value);
					break;
				default:
					break;
			}
		}
	}
}

/// <summary>What the annotations above a column say.</summary>
internal sealed class ErColumnDetails
{
	public ErColumnDetails(IReadOnlyList<MermaidAnnotation> annotations)
	{
		ArgumentNullException.ThrowIfNull(annotations);
		ErDetails.AddNotes(Notes, annotations);
		foreach (var annotation in annotations)
		{
			if (annotation.Ignored || annotation.Value is not { } value)
			{
				continue;
			}

			if (annotation.Word == "values")
			{
				Values = ErAnnotations.List(value) ?? [];
			}
			else if (annotation.Word == "mark")
			{
				ErDetails.AddMarks(Marks, value);
			}
		}
	}

	/// <summary>The values the column may have.</summary>
	public List<string> Values { get; private set; } = [];

	public List<string> Marks { get; } = [];

	public List<string> Notes { get; } = [];
}
