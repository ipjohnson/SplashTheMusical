using System.Globalization;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Rendering;

/// <summary>
/// An XML document that <see cref="SvgMarkup"/>'s reader read, with the line and column of each element and attribute, for
/// a type whose source is XML. The first thing that makes the source malformed is an error at its place.
/// </summary>
/// <remarks>
/// It reads what <see cref="SvgMarkup.Parse"/> reads, and a declaration of any encoding, because the source is text
/// already. It stops at <see cref="ResourceLimits.MaxInputLength"/> and <see cref="ResourceLimits.MaxRecursionDepth"/>.
/// </remarks>
internal sealed class PlacedMarkup
{
	/// <summary>The most characters of the source that a problem repeats.</summary>
	private const int LongestQuoted = 40;

	private readonly string _source;

	// The offset of the first character of each line.
	private readonly List<int> _lines = [0];

	private PlacedMarkup(string source)
	{
		_source = source;
		for (var i = 0; i < source.Length; i++)
		{
			if (source[i] == '\n' || (source[i] == '\r' && (i + 1 >= source.Length || source[i + 1] != '\n')))
			{
				_lines.Add(i + 1);
			}
		}
	}

	public MarkupNode Root { get; private set; } = null!;

	/// <summary>Reads the document of <paramref name="source"/> from <paramref name="start"/> to its end, or gives <c>null</c> with an error.</summary>
	/// <exception cref="MermaidResourceLimitException">The source is over a limit.</exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static PlacedMarkup? Read(string source, int start, DiagramParseContext context)
	{
		ResourceGuard.Start(source, context);
		if (start < source.Length && source[start] == '\uFEFF')
		{
			start++;
		}

		var markup = new PlacedMarkup(source);
		var reader = new Reader(source, start, markup, context);
		if (reader.Read() is { } document)
		{
			markup.Root = document.Root;
			return markup;
		}

		var (message, place) = markup.Describe(reader);
		context.AddError(message, place.Line, place.Column, place.Length);
		return null;
	}

	/// <summary>The place of the start of an element's tag, which is as long as the <c>&lt;</c> and the name.</summary>
	public YamlSpan PlaceOf(MarkupNode element) => Place(element.Start, 1 + NameLength(element.Start + 1));

	/// <summary>An element's name as the source writes it, with its prefix.</summary>
	public string NameOf(MarkupNode element) => _source.Substring(element.Start + 1, NameLength(element.Start + 1));

	/// <summary>The place of an attribute's name.</summary>
	public YamlSpan NamePlaceOf(MarkupNode element, MarkupAttribute attribute)
	{
		var name = NameOfAttribute(element.Start, IndexOf(element, attribute));
		return Place(name, NameLength(name));
	}

	/// <summary>The place of an attribute's value without its quotes, or of the quotes of an empty one.</summary>
	public YamlSpan PlaceOf(MarkupNode element, MarkupAttribute attribute) => PlaceOf(element, attribute, 0, attribute.Value.Length);

	/// <summary>
	/// The place of <paramref name="length"/> characters of an attribute's value from <paramref name="offset"/> on. It is the
	/// whole value when the source writes a character of it as more than one.
	/// </summary>
	public YamlSpan PlaceOf(MarkupNode element, MarkupAttribute attribute, int offset, int length)
	{
		var quote = QuoteAfter(NameOfAttribute(element.Start, IndexOf(element, attribute)));
		var written = _source.IndexOf(_source[quote], quote + 1) - quote - 1;
		if (written == 0)
		{
			return Place(quote, 2);
		}

		return written == attribute.Value.Length ? Place(quote + 1 + offset, length) : Place(quote + 1, written);
	}

	private static int IndexOf(MarkupNode element, MarkupAttribute attribute)
	{
		var index = 0;
		while (!ReferenceEquals(element.Attributes[index], attribute))
		{
			index++;
		}

		return index;
	}

	/// <summary>The offset of the name of an attribute of the tag at <paramref name="tag"/>, whose attributes before it are well-formed.</summary>
	private int NameOfAttribute(int tag, int index)
	{
		var at = AfterSpace(tag + 1 + NameLength(tag + 1));
		for (var i = 0; i < index; i++)
		{
			var quote = QuoteAfter(at);
			at = AfterSpace(_source.IndexOf(_source[quote], quote + 1) + 1);
		}

		return at;
	}

	/// <summary>The offset of the first quote of the value of the attribute whose name is at <paramref name="name"/>.</summary>
	private int QuoteAfter(int name) => AfterSpace(AfterSpace(name + NameLength(name)) + 1);

	private int AfterSpace(int at)
	{
		while (at < _source.Length && _source[at] is ' ' or '\t' or '\r' or '\n')
		{
			at++;
		}

		return at;
	}

	/// <summary>The length of the name, number or word with its prefix at <paramref name="at"/>, or 0.</summary>
	private int NameLength(int at)
	{
		var end = at;
		while (end < _source.Length && (char.IsLetterOrDigit(_source[end]) || _source[end] is '_' or '-' or '.' or ':'))
		{
			end++;
		}

		return end - at;
	}

	private YamlSpan Place(int at, int length)
	{
		var (line, column) = PositionOf(at);
		return new YamlSpan(line, column, length);
	}

	private (int Line, int Column) PositionOf(int at)
	{
		var low = 0;
		var high = _lines.Count - 1;
		while (low < high)
		{
			var middle = (low + high + 1) / 2;
			if (_lines[middle] <= at)
			{
				low = middle;
			}
			else
			{
				high = middle - 1;
			}
		}

		return (low + 1, at - _lines[low] + 1);
	}

	private bool StartsAt(int at, string text) => _source.AsSpan(at).StartsWith(text, StringComparison.Ordinal);

	/// <summary>The message and the place of the mistake <paramref name="reader"/> stopped at.</summary>
	private (string Message, YamlSpan Place) Describe(Reader reader)
	{
		var at = reader.At;
		var other = reader.Other;
		switch (reader.Mistake)
		{
			case null:
				return ($"XML does not allow the character {Code(at)}.", Place(at, 1));
			case MarkupMistake.BeforeRoot or MarkupMistake.AfterRoot or MarkupMistake.Declaration when StartsAt(at, "<!DOCTYPE"):
				return ("STM does not read a document type declaration, '<!DOCTYPE'.", Place(at, "<!DOCTYPE".Length));
			case MarkupMistake.BeforeRoot or MarkupMistake.AfterRoot when StartsAt(at, "</"):
				return ($"The end tag {Quoted(at, TagLength(at))} has no start tag before it.", Place(at, TagLength(at)));
			case MarkupMistake.BeforeRoot:
				return ($"Expected an element, not {Found(at)}.", Found(at, out _));
			case MarkupMistake.AfterRoot:
				return ("The document ends with its first element, which holds every other one, and the text goes on here.", Found(at, out _));
			case MarkupMistake.NoRoot:
				return ("The text holds no element.", Place(at, 0));
			case MarkupMistake.Expected or MarkupMistake.Encoding or MarkupMistake.Standalone when HoldsTagEnd(at):
				return Unended("value", _source[at - 1].ToString(), at - 1);
			case MarkupMistake.Expected:
				return ($"Expected '{reader.Expected}', not {Found(at)}.", Found(at, out _));
			case MarkupMistake.Encoding:
				return ($"Expected the name of an encoding, such as UTF-8, not {Found(at)}.", Found(at, out _));
			case MarkupMistake.Standalone:
				return ($"Expected 'yes' or 'no', not {Found(at)}.", Found(at, out _));
			case MarkupMistake.Quote:
				return ($"Expected a value in quotes, not {Found(at)}.", Found(at, out _));
			case MarkupMistake.ValueEnd:
				return Unended("value", _source[at].ToString(), at);
			case MarkupMistake.LessThanInValue:
				return ($"The value of line {PositionOf(other).Line} has no {_source[other]} at its end before this '<'. Write '&lt;' for a '<' in a value.", Place(at, 1));
			case MarkupMistake.CommentEnd:
				return Unended("comment", "'-->'", at);
			case MarkupMistake.DashesInComment:
				return ("A comment holds no '--' before the '-->' at its end.", Place(at, 2));
			case MarkupMistake.DeclarationPlace:
				return ("The XML declaration, '<?xml', stands only at the start of the document.", Place(at, 5));
			case MarkupMistake.InstructionEnd:
				return Unended("processing instruction", "'?>'", at);
			case MarkupMistake.Name or MarkupMistake.Space when at < _source.Length && _source[at] > '~' && char.IsLetter(_source[at]):
				return ($"STM reads the names of elements and attributes only with the letters A to Z and a to z, not with '{_source[at]}'.", Place(at, 1));
			case MarkupMistake.Name when _source[at - 1] == '<':
				return ($"Expected the name of an element after '<', not {Found(at)}. Write '&lt;' for the character '<'.", Found(at, out _));
			case MarkupMistake.Name:
				return ($"Expected a name, not {Found(at)}.", Found(at, out _));
			case MarkupMistake.Space:
				return ($"Expected a space or the '>' of the tag, not {Found(at)}.", Found(at, out _));
			case MarkupMistake.Declaration:
				return ("Expected a comment, '<!--', or a CDATA section, '<![CDATA[', not '<!'.", Place(at, 2));
			case MarkupMistake.CDataEnd:
				return Unended("CDATA section", "']]>'", at);
			case MarkupMistake.BracketsInText:
				return ("Text holds no ']]>'. Write ']]&gt;'.", Place(at, 3));
			case MarkupMistake.Reference:
				return Reference(at);
			case MarkupMistake.Unclosed:
				return ($"The element {Quoted(other + 1, NameLength(other + 1))} of line {PositionOf(other).Line} has no end tag.", Place(at, 0));
			case MarkupMistake.EndTag:
				return (
					$"Expected '</{Cut(other + 1, NameLength(other + 1))}>', the end of the element of line {PositionOf(other).Line}, not {Quoted(at, TagLength(at))}.",
					Place(at, TagLength(at)));
			case MarkupMistake.ElementPrefix:
				return Prefix(at + 1);
			case MarkupMistake.AttributePrefix:
				return Prefix(at);
			case MarkupMistake.RepeatedAttribute:
				return ($"The element has the attribute {Quoted(at, NameLength(at))} twice.", Place(at, NameLength(at)));

			default:
				return ($"XML does not allow this namespace for {Quoted(at, NameLength(at))}.", Place(at, NameLength(at)));
		}
	}

	private (string Message, YamlSpan Place) Unended(string what, string end, int at) => ($"The {what} has no {end} at its end.", Place(at, 1));

	private (string Message, YamlSpan Place) Prefix(int name)
	{
		var prefix = _source.AsSpan(name, NameLength(name));
		prefix = prefix[..prefix.IndexOf(':')];
		return (
			prefix.SequenceEqual("xmlns")
				? "No element has the prefix 'xmlns', which declares a namespace."
				: $"The prefix {Quoted(name, prefix.Length)} is not declared. An element around its use declares it with 'xmlns:{Cut(name, prefix.Length)}'.",
			Place(name, prefix.Length));
	}

	private (string Message, YamlSpan Place) Reference(int at)
	{
		var end = at + 1;
		if (end < _source.Length && _source[end] == '#')
		{
			end++;
		}

		end += NameLength(end);
		if (end == at + 1 || end >= _source.Length || _source[end] != ';')
		{
			return ("An '&' starts a reference, such as '&lt;', which ends with ';'. Write '&amp;' for the character '&'.", Place(at, 1));
		}

		var length = end + 1 - at;
		return (
			_source[at + 1] == '#'
				? $"{Quoted(at, length)} gives no character that XML allows."
				: $"XML has no {Quoted(at, length)}. It has '&lt;', '&gt;', '&amp;', '&apos;' and '&quot;', and any character by its number, such as '&#160;'.",
			Place(at, length));
	}

	/// <summary>Whether the value at <paramref name="at"/>, which a declaration has, goes on past the end of the declaration.</summary>
	private bool HoldsTagEnd(int at)
	{
		if (_source[at - 1] is not ('"' or '\''))
		{
			return false;
		}

		var end = _source.IndexOf('>', at);
		return end >= 0 && end < _source.IndexOf(_source[at - 1], at);
	}

	/// <summary>The length of the start or end tag at <paramref name="at"/> up to its name's end, or its <c>></c> when that comes next.</summary>
	private int TagLength(int at)
	{
		var end = at + 2;
		end += NameLength(end);
		return (end < _source.Length && _source[end] == '>' ? end + 1 : end) - at;
	}

	private string Found(int at)
	{
		Found(at, out var found);
		return found;
	}

	/// <summary>The place of the name or the one character at <paramref name="at"/>, with how a problem shows it.</summary>
	private YamlSpan Found(int at, out string found)
	{
		if (at >= _source.Length)
		{
			found = "the end of the text";
			return Place(at, 0);
		}

		var length = NameLength(at);
		if (length > 0)
		{
			found = Quoted(at, length);
			return Place(at, length);
		}

		length = char.IsHighSurrogate(_source[at]) ? 2 : 1;
		found = _source[at] is < ' ' or > '~' ? $"the character {Code(at)}" : $"'{_source[at]}'";
		return Place(at, length);
	}

	private string Code(int at)
	{
		var code = char.IsHighSurrogate(_source[at]) && at + 1 < _source.Length && char.IsLowSurrogate(_source[at + 1])
			? char.ConvertToUtf32(_source[at], _source[at + 1])
			: _source[at];
		return "U+" + code.ToString("X4", CultureInfo.InvariantCulture);
	}

	private string Quoted(int at, int length) => $"'{Cut(at, length)}'";

	private string Cut(int at, int length) => length > LongestQuoted ? string.Concat(_source.AsSpan(at, LongestQuoted), "…") : _source.Substring(at, length);

	/// <summary>The reader of a source that keeps the first mistake, and stops at the limits.</summary>
	private sealed class Reader(string source, int start, PlacedMarkup markup, DiagramParseContext context)
		: SvgMarkup.Reader(source, preserveWhitespace: true, start)
	{
		/// <summary>The mistake at <see cref="At"/>, or <c>null</c> for a character that XML does not allow.</summary>
		public MarkupMistake? Mistake { get; private set; }

		/// <summary>The offset of the mistake, which for an attribute's is the one of its name.</summary>
		public int At { get; private set; }

		public int Other { get; private set; }

		public string? Expected { get; private set; }

		/// <summary>The document, or <c>null</c> with the first mistake in the order of the source.</summary>
		public MarkupDocument? Read()
		{
			var wrong = WrongCharacter();
			try
			{
				var document = ReadNodes();
				if (wrong < 0)
				{
					return document;
				}
			}
			catch (SvgMarkup.MarkupException)
			{
				if (wrong < 0 || At < wrong)
				{
					return null;
				}
			}

			Mistake = null;
			At = wrong;
			return null;
		}

		protected override SvgMarkup.MarkupException Wrong(MarkupMistake mistake, int at, int other = 0, string? expected = null)
		{
			Mistake = mistake;
			At = mistake is MarkupMistake.AttributePrefix or MarkupMistake.RepeatedAttribute or MarkupMistake.NamespaceDeclaration
				? markup.NameOfAttribute(at, other)
				: at;
			Other = other;
			Expected = expected;
			return base.Wrong(mistake, at, other, expected);
		}

		protected override void Opens(int depth, int at)
		{
			var (line, column) = markup.PositionOf(at);
			if (depth > context.Limits.MaxRecursionDepth)
			{
				throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), depth, context.Limits.MaxRecursionDepth, line, column);
			}

			context.Checkpoint.Check(line, column);
		}

		protected override void Compares() => context.Checkpoint.Check();

		protected override bool Allows(string encoding)
		{
			foreach (var c in encoding)
			{
				if (!(char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-'))
				{
					return false;
				}
			}

			return encoding.Length > 0 && char.IsAsciiLetter(encoding[0]);
		}
	}
}
