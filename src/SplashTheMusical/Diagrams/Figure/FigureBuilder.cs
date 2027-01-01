using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// A short fluent way to build a figure, STM's own type that <c>docs/figure.md</c> designs: its first lines, its roles,
/// kinds and marks, and then each part with its blocks and edges. A call stands for one line of the source, in the
/// order the source has them.
/// </summary>
/// <remarks>
/// A name is the source's without its double quotes, which a write adds where a line needs them. So
/// <c>packed + labelled</c> is a block with two names, and a name in backticks is drawn in the monospaced face. An end of
/// an edge is a block's name, a point's in round brackets, or <c>any</c>. Whether each end names a block or a point, and
/// each name stands once, is checked when the written text is parsed.
/// </remarks>
/// <example>
/// <code>
/// var figure = new FigureBuilder("How a lost key is replaced")
///     .Role("office", "ask", "waits on a person")
///     .Path()
///     .Block("reported", "The tenant says which key is gone.")
///     .Hop("the caretaker reads it", "tenant check")
///     .Block("handed over", "The old key no longer opens the door.", "end")
///     .Right()
///     .Block("questioned", "The name is not on the lease.", "office")
///     .Edge("(tenant check)", "questioned", "no such tenant", "fail")
///     .Build();
/// var source = Mermaid.Default.Write(figure);
/// </code>
/// </example>
public sealed class FigureBuilder
{
	private readonly FigureDocument _document = new();

	// The part that the next block goes to, and what the next row of a block or a join belongs to.
	private List<FigureBlock>? _blocks;
	private FigureSide? _side;
	private FigureBlock? _block;
	private FigureJoin? _join;

	/// <param name="title">The title on the keyword line, or <c>null</c> for none.</param>
	public FigureBuilder(string? title = null) => _document.FigureTitle = title;

	public FigureBuilder Subtitle(string text)
	{
		_document.Subtitle = text;
		return this;
	}

	/// <summary>Adds a <c>source:</c> line, which says what the figure was made from.</summary>
	public FigureBuilder Source(string text)
	{
		_document.Sources.Add(text);
		return this;
	}

	/// <summary>Adds a <c>leftout:</c> line, which says what the figure does not show.</summary>
	public FigureBuilder LeftOut(string text)
	{
		_document.LeftOut.Add(text);
		return this;
	}

	/// <param name="direction">The way the path runs, <c>down</c> or <c>right</c>.</param>
	public FigureBuilder Direction(string direction)
	{
		_document.Direction = direction switch
		{
			"down" => FigureDirection.Down,
			"right" => FigureDirection.Right,
			_ => throw new ArgumentException($"A figure's path runs down or right, not '{direction}'.", nameof(direction)),
		};
		return this;
	}

	/// <summary>Defines a role, which the blocks after it may have.</summary>
	/// <param name="tone"><c>plain</c>, <c>active</c>, <c>ask</c>, <c>good</c>, <c>muted</c>, <c>other</c> or <c>fail</c>. Only <c>end</c> and <c>wait</c> need none.</param>
	/// <param name="words">What the legend says of it.</param>
	public FigureBuilder Role(string name, string? tone = null, string? words = null)
	{
		_document.Roles.Add(new FigureDefinition(name, ToneOf(name, tone, FigureSyntax.KnownRoles), words));
		return this;
	}

	/// <summary>Defines a kind of edge.</summary>
	/// <param name="tone">A tone, as <see cref="Role"/> takes. Only <c>flow</c>, <c>fail</c> and <c>act</c> need none.</param>
	/// <param name="words">What the legend says of it.</param>
	public FigureBuilder Kind(string name, string? tone = null, string? words = null)
	{
		_document.Kinds.Add(new FigureDefinition(name, ToneOf(name, tone, FigureSyntax.KnownKinds), words));
		return this;
	}

	/// <summary>Defines a mark, which the blocks after it may have.</summary>
	public FigureBuilder Mark(string name, string words)
	{
		ArgumentNullException.ThrowIfNull(words);
		if (Array.IndexOf(FigureSyntax.KnownRoles, name) >= 0)
		{
			throw new ArgumentException($"'{name}' is a role that every figure has.", nameof(name));
		}

		_document.Marks.Add(new FigureDefinition(name, null, words));
		return this;
	}

	/// <summary>Gives the words that the legend has for the points of the path.</summary>
	public FigureBuilder Point(string words)
	{
		ArgumentNullException.ThrowIfNull(words);
		_document.PointWords = new FigureDefinition("point", null, words);
		return this;
	}

	/// <summary>Starts the row above the path. The blocks after it are the row's.</summary>
	public FigureBuilder Row(string? heading = null)
	{
		_document.Row ??= new FigureRow();
		_document.Row.Heading = heading;
		return Start(_document.Row.Blocks, null);
	}

	/// <summary>Adds a note beside the row above the path.</summary>
	/// <exception cref="InvalidOperationException">The figure has no row yet.</exception>
	public FigureBuilder RowNote(string text)
	{
		var row = _document.Row ?? throw new InvalidOperationException("A note of the row follows the row.");
		row.Notes.Add(text);
		return this;
	}

	/// <summary>Starts the main path. The blocks after it are the path's, in the order it runs.</summary>
	public FigureBuilder Path(string? heading = null)
	{
		_document.Path ??= new FigurePath();
		_document.Path.Heading = heading;
		return Start(_document.Path.Blocks, null);
	}

	/// <summary>Starts the left side. The blocks and edges after it are drawn there.</summary>
	public FigureBuilder Left(string? heading = null)
	{
		_document.Left ??= new FigureSide();
		_document.Left.Heading = heading;
		return Start(_document.Left.Blocks, _document.Left);
	}

	/// <summary>Starts the right side. The blocks and edges after it are drawn there.</summary>
	public FigureBuilder Right(string? heading = null)
	{
		_document.Right ??= new FigureSide();
		_document.Right.Heading = heading;
		return Start(_document.Right.Blocks, _document.Right);
	}

	/// <summary>Adds a block to the part started last.</summary>
	/// <param name="sentence">What happens there, or <c>null</c>.</param>
	/// <param name="tags"><c>end</c>, <c>wait</c>, and roles and marks defined before it.</param>
	/// <exception cref="InvalidOperationException">No part has started.</exception>
	/// <exception cref="ArgumentException">A tag is not defined or stands twice, or the block has two roles.</exception>
	public FigureBuilder Block(string name, string? sentence, params string[] tags)
	{
		ArgumentNullException.ThrowIfNull(tags);
		var blocks = _blocks ?? throw new InvalidOperationException("A block follows Row, Path, Left or Right.");
		var block = new FigureBlock { Sentence = sentence };
		foreach (var part in NamesOf(name))
		{
			block.Names.Add(FigureReader.Code(part) is { } code ? new FigureName(code, true) : new FigureName(part));
		}

		foreach (var tag in tags)
		{
			AddTag(block, tag);
		}

		if (_document.Path is { } path && ReferenceEquals(blocks, path.Blocks) && path.Hops.Count < path.Blocks.Count)
		{
			path.Hops.Add(new FigureHop());
		}

		blocks.Add(block);
		_block = block;
		_join = null;
		return this;
	}

	/// <summary>Adds a row under the sentence of the last block.</summary>
	/// <exception cref="InvalidOperationException">No block stands before it.</exception>
	public FigureBuilder BlockRow(string text, string? heading = null)
	{
		LastBlock().Rows.Add(new FigureText(heading, text));
		return this;
	}

	/// <summary>Adds a note about the last block.</summary>
	/// <exception cref="InvalidOperationException">No block stands before it.</exception>
	public FigureBuilder BlockNote(string text)
	{
		LastBlock().Notes.Add(text);
		return this;
	}

	/// <summary>Says how the path goes on from its last block to the next one. Blocks with no hop between them are joined too.</summary>
	/// <param name="happening">What makes it go on, or <c>null</c>.</param>
	/// <param name="point">The name of a point on the line, without round brackets, or <c>null</c>.</param>
	/// <exception cref="InvalidOperationException">No block of the path stands right before it.</exception>
	public FigureBuilder Hop(string? happening = null, string? point = null)
	{
		if (_document.Path is not { } path || !ReferenceEquals(_blocks, path.Blocks) || path.Hops.Count >= path.Blocks.Count)
		{
			throw new InvalidOperationException("A hop follows a block of the path, and a block follows a hop.");
		}

		path.Hops.Add(new FigureHop(happening, point));
		_block = null;
		return this;
	}

	/// <summary>Adds an edge to the side started last.</summary>
	/// <param name="text">What happens, or <c>null</c> for a line without a text.</param>
	/// <param name="kind"><c>flow</c>, <c>fail</c>, <c>act</c> or a kind of the figure's, or <c>null</c> for a <c>flow</c>.</param>
	/// <param name="both">Whether the line has an arrow at each end.</param>
	/// <exception cref="InvalidOperationException">No side has started, or another part started after it.</exception>
	public FigureBuilder Edge(string from, string to, string? text = null, string? kind = null, bool both = false) =>
		AddEdge(new FigureChain { Kind = kind, Text = text, Stops = [new FigureStop([EndOf(from)]), new FigureStop([EndOf(to)], both)] });

	/// <summary>Adds an edge that several sources join or that splits to several targets, with one text, to the side started last.</summary>
	/// <param name="text">What happens, or <c>null</c> for a line without a text.</param>
	/// <param name="kind">A kind, as <see cref="Edge"/> takes.</param>
	/// <exception cref="ArgumentException">It has no source or no target.</exception>
	/// <exception cref="InvalidOperationException">No side has started, or another part started after it.</exception>
	public FigureBuilder Edges(IReadOnlyList<string> from, IReadOnlyList<string> to, string? text = null, string? kind = null) =>
		AddEdge(new FigureChain { Kind = kind, Text = text, Stops = [new FigureStop(EndsOf(from)), new FigureStop(EndsOf(to))] });

	/// <summary>Adds a <c>join</c> to the side started last: one line into a target, whose sources follow as <see cref="From"/>.</summary>
	/// <param name="text">The text of the joined line, or <c>null</c>.</param>
	/// <param name="kind">A kind, as <see cref="Edge"/> takes.</param>
	/// <exception cref="InvalidOperationException">No side has started, or another part started after it.</exception>
	public FigureBuilder Join(string target, string? text = null, string? kind = null)
	{
		var join = new FigureJoin { Kind = kind, Text = text, Target = EndOf(target) };
		_ = AddEdge(join);
		_join = join;
		return this;
	}

	/// <summary>Adds a source to the last <see cref="Join"/>, with the text where its line starts.</summary>
	/// <exception cref="InvalidOperationException">No join stands right before it.</exception>
	public FigureBuilder From(string source, string? text = null)
	{
		LastJoin().Members.Add(new FigureBranch(EndOf(source), text));
		return this;
	}

	/// <summary>Adds an edge that leaves the line of the last <see cref="Join"/> for another target.</summary>
	/// <exception cref="InvalidOperationException">No join stands right before it.</exception>
	public FigureBuilder Leaving(string target, string? text = null)
	{
		LastJoin().Leaving.Add(new FigureBranch(EndOf(target), text));
		return this;
	}

	/// <summary>Adds a note of the figure.</summary>
	public FigureBuilder Note(string text, string? heading = null)
	{
		_document.Notes.Add(new FigureText(heading, text));
		return this;
	}

	/// <summary>The figure, for <see cref="IMermaidWriter.Write"/>. Later calls change it.</summary>
	/// <exception cref="InvalidOperationException">The path has no block or ends with a hop, or a join has no source.</exception>
	public MermaidDocument Build()
	{
		if (_document.Path is not { } path || path.Blocks.Count == 0)
		{
			throw new InvalidOperationException("A figure has a path with a block.");
		}

		if (path.Hops.Count >= path.Blocks.Count)
		{
			throw new InvalidOperationException("A block follows the last hop of the path.");
		}

		CheckJoins(_document.Left);
		CheckJoins(_document.Right);
		return _document;
	}

	private static void CheckJoins(FigureSide? side)
	{
		if (side is null)
		{
			return;
		}

		foreach (var edge in side.Edges)
		{
			if (edge is FigureJoin join && join.Members.Count == 0)
			{
				throw new InvalidOperationException("A join has a source, which From adds.");
			}
		}
	}

	private FigureBuilder Start(List<FigureBlock> blocks, FigureSide? side)
	{
		_blocks = blocks;
		_side = side;
		_block = null;
		_join = null;
		return this;
	}

	private FigureBuilder AddEdge(FigureEdge edge)
	{
		var side = _side ?? throw new InvalidOperationException("An edge follows Left or Right, the side it is drawn at.");
		side.Edges.Add(edge);
		_block = null;
		_join = null;
		return this;
	}

	private FigureBlock LastBlock() => _block ?? throw new InvalidOperationException("A row or a note of a block follows the block.");

	private FigureJoin LastJoin() => _join ?? throw new InvalidOperationException("From and Leaving follow Join.");

	private void AddTag(FigureBlock block, string tag)
	{
		if (tag is FigureSyntax.End or FigureSyntax.Wait)
		{
			if (block.End || block.Wait)
			{
				throw new ArgumentException("A block has one of end and wait, once.", nameof(tag));
			}

			block.End = tag == FigureSyntax.End;
			block.Wait = !block.End;
		}
		else if (IsDefined(_document.Roles, tag))
		{
			if (block.Role is not null)
			{
				throw new ArgumentException($"A block has one role besides end or wait, not '{block.Role}' and '{tag}'.", nameof(tag));
			}

			block.Role = tag;
		}
		else if (IsDefined(_document.Marks, tag) && !block.Marks.Contains(tag))
		{
			block.Marks.Add(tag);
		}
		else
		{
			throw new ArgumentException($"'{tag}' stands twice, or no Role or Mark before the block defines it.", nameof(tag));
		}
	}

	private static bool IsDefined(List<FigureDefinition> definitions, string name)
	{
		foreach (var definition in definitions)
		{
			if (definition.Name == name)
			{
				return true;
			}
		}

		return false;
	}

	private static DiagramTone? ToneOf(string name, string? tone, string[] known)
	{
		ArgumentNullException.ThrowIfNull(name);
		if (tone is null && Array.IndexOf(known, name) >= 0)
		{
			return null;
		}

		return (tone is null ? null : FigureSyntax.ToneOf(tone))
			?? throw new ArgumentException($"'{name}' needs one of the tones {string.Join(", ", FigureSyntax.Tones)}, not '{tone}'.", nameof(tone));
	}

	private static List<string> NamesOf(string name)
	{
		ArgumentNullException.ThrowIfNull(name);
		const string Plus = " + ";
		var names = new List<string>();
		var start = 0;
		for (var at = name.IndexOf(Plus, StringComparison.Ordinal); at >= 0; at = name.IndexOf(Plus, start, StringComparison.Ordinal))
		{
			names.Add(name[start..at]);
			start = at + Plus.Length;
		}

		names.Add(name[start..]);
		return names;
	}

	private static List<FigureEnd> EndsOf(IReadOnlyList<string> names)
	{
		ArgumentNullException.ThrowIfNull(names);
		if (names.Count == 0)
		{
			throw new ArgumentException("An edge has a source and a target.", nameof(names));
		}

		var ends = new List<FigureEnd>();
		foreach (var name in names)
		{
			ends.Add(EndOf(name));
		}

		return ends;
	}

	private static FigureEnd EndOf(string name)
	{
		ArgumentNullException.ThrowIfNull(name);
		if (name == FigureSyntax.Any)
		{
			return new FigureEnd(FigureEndKind.Any, []);
		}

		if (name.Length > 2 && name[0] == '(' && name[^1] == ')')
		{
			return new FigureEnd(FigureEndKind.Point, [name[1..^1]]);
		}

		var names = new List<string>();
		foreach (var part in NamesOf(name))
		{
			names.Add(FigureReader.Code(part) ?? part);
		}

		return new FigureEnd(FigureEndKind.Block, names);
	}
}
