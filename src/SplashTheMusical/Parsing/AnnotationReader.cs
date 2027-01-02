using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Reads the annotations of a source, <c>%% @word value</c> on lines of their own, for a parser that reads the text
/// <see cref="Diagrams.Flowchart.FlowchartText.Prepare"/> makes, which holds no comment. The parser asks for the
/// annotations above each statement in turn. <c>docs/enhanced-diagrams.md</c> is the design.
/// </summary>
/// <remarks>
/// A statement's place in the source is found by counting the lines that hold more than space, comments and directives,
/// because <c>Prepare</c> keeps those lines and their order. A source with no annotation is searched once for one, and
/// nothing is allocated for it.
/// </remarks>
internal ref struct AnnotationReader
{
	/// <summary>The place of an annotation that no statement follows.</summary>
	private const int Nowhere = -1;

	/// <summary>The place of an annotation above a statement of a type whose model has no place for it.</summary>
	private const int Unkept = -2;

	/// <summary>The place of a comment line that is no annotation, whatever it says.</summary>
	private const int Unread = -3;

	private readonly ReadOnlySpan<char> _text;
	private readonly DiagramParseContext _context;
	private readonly AnnotationWords _words;
	private readonly bool _active;
	private SourceCursor _cursor;
	private PooledChars _scratch;
	private List<MermaidAnnotation>? _ofDiagram;
	private List<MermaidAnnotation>? _above;

	// The lines counted so far in the source, up to the cursor, and in the text, up to _textLineStart.
	private int _sourceLines;
	private int _textLines;
	private int _textLineStart;

	// The end of the text's line of the last statement. A second statement on it has nothing above it.
	private int _statementLineEnd;

	/// <param name="source">The whole source.</param>
	/// <param name="text">What <c>Prepare</c> made of the source from <see cref="DiagramParseContext.BodyStart"/> on.</param>
	/// <param name="context">The parse, which gets a warning for each problem.</param>
	/// <param name="words">The words of the diagram's type.</param>
	public AnnotationReader(ReadOnlySpan<char> source, ReadOnlySpan<char> text, DiagramParseContext context, AnnotationWords words)
	{
		_text = text;
		_context = context;
		_words = words;
		_cursor = new SourceCursor(source);
		_active = HoldsAnnotation(source);
	}

	public void Dispose() => _scratch.Dispose();

	/// <summary>Whether the source has an annotation. Every list is empty when it has none.</summary>
	public readonly bool Active => _active;

	/// <summary>Reads the annotations between the front matter and the keyword line. It comes before every <see cref="Above"/>.</summary>
	public void ReadPreamble()
	{
		if (_active)
		{
			_cursor.Advance(Math.Min(PreambleParser.FrontMatterLength(_cursor.Source), _context.BodyStart));
			ReadLines(_context.BodyStart, int.MaxValue, AnnotationWords.Diagram);
			_sourceLines = 0;
		}
	}

	/// <summary>
	/// Reads the annotations below the keyword line for a type whose parser asks for none with <see cref="Above"/>. The
	/// ones of the whole diagram are kept for <see cref="Finish"/>, and every other one gets a warning.
	/// </summary>
	public void ReadUnkept()
	{
		if (_active)
		{
			ReadLines(StatementsEnd(), int.MaxValue, Unkept);
		}
	}

	/// <summary>
	/// The annotations between the statement before and the one at <paramref name="offset"/> of the text, for its model
	/// element. An annotation about the whole diagram is kept for <see cref="Finish"/>, and so is every one above a
	/// <see cref="AnnotationWords.Setting"/>.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Above(int offset, int place)
	{
		if (!_active || offset < _statementLineEnd)
		{
			return [];
		}

		FindLine(offset);
		_above = null;
		ReadLines(_cursor.Source.Length, _textLines, place);
		return _above is { } above ? above : [];
	}

	/// <summary>
	/// <paramref name="above"/>, the annotations above the statement that was read last, and after them the ones on lines
	/// inside it, for a statement that goes on for more than one line. Without this the next statement would get those.
	/// </summary>
	/// <param name="last">The offset in the text of a character on the statement's last line.</param>
	public IReadOnlyList<MermaidAnnotation> Through(IReadOnlyList<MermaidAnnotation> above, int last, int place) => Join(above, Above(last, place));

	/// <summary>
	/// Passes the lines up to the one at <paramref name="offset"/> of the text and reads no comment of them, for a part of
	/// a statement whose lines are data even where they start with <c>%%</c>.
	/// </summary>
	public void Pass(int offset)
	{
		if (_active && offset >= _statementLineEnd)
		{
			FindLine(offset);
			ReadLines(_cursor.Source.Length, _textLines, Unread);
		}
	}

	/// <summary>Both lists in one.</summary>
	public static IReadOnlyList<MermaidAnnotation> Join(IReadOnlyList<MermaidAnnotation> first, IReadOnlyList<MermaidAnnotation> then)
	{
		if (first.Count == 0 || then.Count == 0)
		{
			return first.Count == 0 ? then : first;
		}

		var all = new List<MermaidAnnotation>(first.Count + then.Count);
		all.AddRange(first);
		all.AddRange(then);
		return all;
	}

	/// <summary>
	/// Reads the annotations above the line at <paramref name="offset"/> of the text that ends a block, such as <c>}</c>.
	/// No statement of the block is under them, so each one that is not about the whole diagram gets a warning.
	/// </summary>
	public void End(int offset) => _ = Above(offset, Nowhere);

	/// <summary>Reads the annotations after the last statement and gives <paramref name="document"/> its own.</summary>
	public void Finish(MermaidDocument document)
	{
		if (!_active)
		{
			return;
		}

		ReadLines(_cursor.Source.Length, int.MaxValue, Nowhere);
		if (_ofDiagram is { } annotations)
		{
			document.DiagramAnnotations = annotations;
		}
	}

	/// <summary>Adds a warning that the value of <paramref name="annotation"/> is not one its word takes.</summary>
	public static void RefuseValue(DiagramParseContext context, AnnotationWords words, MermaidAnnotation annotation)
	{
		if (words.Find(annotation.Word) is { } word && annotation.Value is { } value)
		{
			Refuse(context, annotation, AnnotationWords.Unreadable(word, value), annotation.ValueColumn, value.Length);
		}
	}

	/// <summary>Adds the warning <paramref name="message"/> about the value of <paramref name="annotation"/>, which nothing draws then.</summary>
	public static void RefuseValue(DiagramParseContext context, MermaidAnnotation annotation, string message) =>
		Refuse(context, annotation, message, annotation.ValueColumn, annotation.Value?.Length ?? 0);

	/// <summary>Adds the warning <paramref name="message"/> about a part of the value of <paramref name="annotation"/>. The rest is drawn.</summary>
	public static void WarnOfValue(DiagramParseContext context, MermaidAnnotation annotation, string message) =>
		Warn(context, annotation, message, annotation.ValueColumn, annotation.Value?.Length ?? 0);

	/// <summary>Adds a warning about the word of <paramref name="annotation"/>, which nothing draws then.</summary>
	public static void RefuseWord(DiagramParseContext context, MermaidAnnotation annotation, string message) =>
		Refuse(context, annotation, message, annotation.Column, annotation.Word.Length + 1);

	/// <summary>Whether <paramref name="source"/> has <c>%%</c>, space or none, and a word. It may stand inside a line.</summary>
	public static bool HoldsAnnotation(ReadOnlySpan<char> source)
	{
		int found;
		while ((found = source.IndexOf("%%", StringComparison.Ordinal)) >= 0)
		{
			source = source[(found + 2)..];
			var at = 0;
			while (at < source.Length && source[at] is not ('\n' or '\r') && PreambleParser.IsSpace(source[at]))
			{
				at++;
			}

			if (at + 1 < source.Length && source[at] == '@' && char.IsAsciiLetterLower(source[at + 1]))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Counts the lines of the text before the one at <paramref name="offset"/>, as <see cref="ReadLines"/> counts those of
	/// the source. A text that keeps its comments, as an event model's does, has lines that do not count.
	/// </summary>
	private void FindLine(int offset)
	{
		while (true)
		{
			var end = _text[_textLineStart..].IndexOf('\n');
			_statementLineEnd = end < 0 ? _text.Length : _textLineStart + end + 1;
			if (offset < _statementLineEnd || end < 0)
			{
				return;
			}

			var line = _text[_textLineStart..(_statementLineEnd - 1)];
			var start = SkipSpace(line, 0);
			if (start < line.Length && !IsCommentAt(line, start))
			{
				_textLines++;
			}

			_textLineStart = _statementLineEnd;
		}
	}

	/// <summary>Reads the comments up to <paramref name="end"/> or to the counted line number <paramref name="line"/>, which stays unread.</summary>
	private void ReadLines(int end, int line, int place)
	{
		while (_cursor.Position < end)
		{
			var rest = _cursor.Source[_cursor.Position..end];
			var length = LineLength(rest, out var hasDirective);
			var written = rest[..length];
			var kept = hasDirective ? WithoutDirectives(written) : written;
			var start = SkipSpace(kept, 0);
			var isComment = IsCommentAt(kept, start);
			if (!isComment && start < kept.Length)
			{
				if (_sourceLines == line)
				{
					return;
				}

				_sourceLines++;
			}

			var lineEnd = _cursor.Position + length;
			if (isComment && place != Unread && SkipSpace(kept, start + 2) is var at && AnnotationWords.IsWordAt(kept, at))
			{
				ReadAnnotations(written, kept, at, place);
			}

			_cursor.Advance(lineEnd - _cursor.Position);
			if (lineEnd < end)
			{
				_ = _cursor.SkipLineBreak();
			}
		}
	}

	/// <summary>The end of the last line from the cursor on that holds more than space, comments and directives, or the cursor.</summary>
	private int StatementsEnd()
	{
		var last = _cursor.Position;
		var at = last;
		while (at < _cursor.Source.Length)
		{
			var rest = _cursor.Source[at..];
			var length = LineLength(rest, out var hasDirective);
			var line = hasDirective ? WithoutDirectives(rest[..length]) : rest[..length];
			var start = SkipSpace(line, 0);
			at += length;
			if (start < line.Length && !IsCommentAt(line, start))
			{
				last = at;
			}

			at++;
		}

		return last;
	}

	private static bool IsCommentAt(ReadOnlySpan<char> line, int start) =>
		line[start..].StartsWith("%%", StringComparison.Ordinal) && start + 2 < line.Length && line[start + 2] != '{';

	/// <summary>Reads each annotation of the comment <paramref name="kept"/>, the first of them at <paramref name="at"/>.</summary>
	/// <param name="written">The line in the source, at the cursor, with the directives that <paramref name="kept"/> leaves out.</param>
	private void ReadAnnotations(ReadOnlySpan<char> written, ReadOnlySpan<char> kept, int at, int place)
	{
		var hasDirective = written.Length != kept.Length;
		var keptAt = 0;
		while (at < kept.Length)
		{
			var wordEnd = AnnotationWords.WordEnd(kept, at + 1);
			var name = kept[(at + 1)..wordEnd];
			var end = AnnotationWords.FormOf(name) == AnnotationForm.Text ? kept.Length : AnnotationWords.NextWord(kept, wordEnd);
			var valueStart = Math.Min(SkipSpace(kept, wordEnd), end);
			var valueEnd = end;
			while (valueEnd > valueStart && PreambleParser.IsSpace(kept[valueEnd - 1]))
			{
				valueEnd--;
			}

			var skipped = hasDirective ? WrittenLength(written, at - keptAt) : at - keptAt;
			_cursor.Advance(skipped);
			written = written[skipped..];
			keptAt = at;
			var word = _words.Find(name);
			var value = valueEnd > valueStart ? kept[valueStart..valueEnd].ToString() : null;
			var annotation = new MermaidAnnotation(word is null ? name.ToString() : word.Name, value, _cursor.Line, _cursor.Column)
			{
				ValueColumn = _cursor.Column + valueStart - at,
			};
			Add(annotation, word, place);
			at = end;
		}
	}

	private void Add(MermaidAnnotation annotation, AnnotationWord? word, int place)
	{
		if (word is null && _words.IgnoresOthers)
		{
			return;
		}

		var wordLength = annotation.Word.Length + 1;
		var ofDiagram = word is { OfDiagram: true };
		if (annotation.Value is { } text && text.Contains("%%{", StringComparison.Ordinal))
		{
			// A write of it could start a directive that takes in the lines after it.
			Refuse(_context, annotation, $"'@{annotation.Word}' holds '%%{{', which starts a directive, so a write leaves it out.", annotation.ValueColumn, text.Length);
			return;
		}

		if (word is null)
		{
			Refuse(_context, annotation, _words.Unknown(annotation.Word), annotation.Column, wordLength);
		}
		else if (!ofDiagram && place == Unkept)
		{
			Refuse(_context, annotation, _words.Unkept(word), annotation.Column, wordLength);
		}
		else if (!ofDiagram && place == Nowhere)
		{
			Refuse(_context, annotation, $"'@{word.Name}' has no statement under it.", annotation.Column, wordLength);
		}
		else if (!ofDiagram && !word.StandsAt(place))
		{
			Refuse(_context, annotation, _words.Misplaced(word, place), annotation.Column, wordLength);
		}
		else if (AnnotationWords.ValueProblem(word, annotation.Value) is { } problem)
		{
			if (annotation.Value is { } value)
			{
				Refuse(_context, annotation, problem, annotation.ValueColumn, value.Length);
			}
			else
			{
				Refuse(_context, annotation, problem, annotation.Column, wordLength);
			}
		}

		List<MermaidAnnotation> target;
		if (ofDiagram || place is AnnotationWords.Diagram or AnnotationWords.Setting)
		{
			target = _ofDiagram ??= [];
		}
		else if (place is not Nowhere and not Unkept)
		{
			target = _above ??= [];
		}
		else
		{
			return;
		}

		if (word is { Repeats: false } && !annotation.Ignored)
		{
			IgnoreEarlier(target, annotation);
		}

		target.Add(annotation);
	}

	/// <summary>Leaves out the annotation of the same word before <paramref name="annotation"/>, with a warning, because the last one counts.</summary>
	private readonly void IgnoreEarlier(List<MermaidAnnotation> annotations, MermaidAnnotation annotation)
	{
		for (var i = annotations.Count - 1; i >= 0; i--)
		{
			var earlier = annotations[i];
			if (!earlier.Ignored && earlier.Word == annotation.Word)
			{
				Refuse(_context, earlier, $"'@{earlier.Word}' is given again on line {annotation.Line}, and the last one counts.", earlier.Column, earlier.Word.Length + 1);
				return;
			}
		}
	}

	private static void Refuse(DiagramParseContext context, MermaidAnnotation annotation, string message, int column, int length)
	{
		annotation.Ignored = true;
		Warn(context, annotation, message, column, length);
	}

	private static void Warn(DiagramParseContext context, MermaidAnnotation annotation, string message, int column, int length) =>
		context.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, message, annotation.Line, column) { Length = length });

	/// <summary>The length of the line at the start of <paramref name="text"/>. A line break inside a directive does not end it.</summary>
	private static int LineLength(ReadOnlySpan<char> text, out bool hasDirective)
	{
		hasDirective = false;
		var at = 0;
		while (at < text.Length)
		{
			var found = text[at..].IndexOfAny('\n', '\r', '%');
			if (found < 0)
			{
				return text.Length;
			}

			at += found;
			if (text[at] != '%')
			{
				return at;
			}

			var directive = DirectiveReader.MatchLength(text[at..]);
			hasDirective |= directive > 0;
			at += Math.Max(directive, 1);
		}

		return text.Length;
	}

	/// <summary>The line without its directives, in the scratch buffer, as mermaid.js takes them out before the comments.</summary>
	private ReadOnlySpan<char> WithoutDirectives(ReadOnlySpan<char> line)
	{
		_scratch.Truncate(0);
		var at = 0;
		while (at < line.Length)
		{
			var directive = line[at] == '%' ? DirectiveReader.MatchLength(line[at..]) : 0;
			if (directive > 0)
			{
				at += directive;
			}
			else
			{
				_scratch.Add(line[at++]);
			}
		}

		return _scratch.AsSpan();
	}

	/// <summary>
	/// The length in <paramref name="written"/> of its first <paramref name="count"/> characters outside directives and of
	/// the directives before the character after them.
	/// </summary>
	private static int WrittenLength(ReadOnlySpan<char> written, int count)
	{
		var at = 0;
		while (at < written.Length)
		{
			var directive = written[at] == '%' ? DirectiveReader.MatchLength(written[at..]) : 0;
			if (directive > 0)
			{
				at += directive;
			}
			else if (count == 0)
			{
				return at;
			}
			else
			{
				at++;
				count--;
			}
		}

		return at;
	}

	private static int SkipSpace(ReadOnlySpan<char> line, int at)
	{
		while (at < line.Length && PreambleParser.IsSpace(line[at]))
		{
			at++;
		}

		return at;
	}
}
