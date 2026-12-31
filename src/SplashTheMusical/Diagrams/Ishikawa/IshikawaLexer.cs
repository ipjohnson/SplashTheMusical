// Upstream grammar: packages/mermaid/src/diagrams/ishikawa/parser/ishikawa.jison
using System.Buffers;
using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>The terminals of <c>ishikawa.jison</c>, named as the grammar names them.</summary>
internal enum IshikawaTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, which the lexer returns after <see cref="Eof"/>.</summary>
	End,

	/// <summary><c>EOF</c>, which the <c>$</c> rule returns once at the end of the input.</summary>
	Eof,
	Ishikawa,

	/// <summary>A comment from space and <c>%%</c> to the end of the line, or space that ends in a line break.</summary>
	SpaceLine,
	Newline,

	/// <summary>Space before a line's text. Its length is the line's level.</summary>
	SpaceList,

	/// <summary>The rest of the line.</summary>
	Text,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct IshikawaToken(IshikawaTokenKind kind, int start, int length)
{
	public IshikawaTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);
}

/// <summary>
/// The lexer of <c>ishikawa.jison</c> at mermaid 12.3.0. jison tries the rules in the order the grammar lists them,
/// takes the first that matches, and adds <c>\b</c> after a rule that ends in a letter. The grammar is
/// <c>case-insensitive</c> and has one start condition:
/// <code>
/// \s*\%\%.*  "ishikawa-beta"  "ishikawa"  [\s]+[\n]  [\n]+  [\s]+  [^\n]+  $
/// </code>
/// <c>[^\n]+</c> matches whatever the rules before it do not, so no text is a lexical error. The keywords match at the
/// start of any token, so a line whose text starts with the word <c>ishikawa</c> lexes as the keyword.
/// </summary>
internal ref struct IshikawaLexer
{
	/// <summary>What <c>.</c> does not match.</summary>
	private static readonly SearchValues<char> LineEnds = SearchValues.Create(['\n', '\r', (char)0x2028, (char)0x2029]);

	private readonly ReadOnlySpan<char> _text;
	private int _at;
	private bool _done;

	private IshikawaLexer(ReadOnlySpan<char> text) => _text = text;

	/// <summary>Lexes <paramref name="text"/> into <paramref name="tokens"/>, ending with <see cref="IshikawaTokenKind.End"/>.</summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<IshikawaToken> tokens)
	{
		var lexer = new IshikawaLexer(text);
		while (true)
		{
			var token = lexer.Next();
			tokens.Add(token);
			if (token.Kind == IshikawaTokenKind.End)
			{
				return;
			}
		}
	}

	/// <summary>
	/// The length of <c>ishikawa-beta</c> or <c>ishikawa</c> at the start of <paramref name="text"/>, in any case and
	/// followed by a character that is not a word character, or 0 when neither keyword is there.
	/// </summary>
	public static int KeywordLength(ReadOnlySpan<char> text)
	{
		if (Keyword(text, "ishikawa-beta"))
		{
			return "ishikawa-beta".Length;
		}

		return Keyword(text, "ishikawa") ? "ishikawa".Length : 0;
	}

	/// <summary>The length of <c>\s*\%\%.*</c> at the start of <paramref name="text"/>, or 0 when it does not match.</summary>
	public static int CommentLength(ReadOnlySpan<char> text)
	{
		var at = SpaceLength(text);
		if (!text[at..].StartsWith("%%"))
		{
			return 0;
		}

		at += 2;
		var end = text[at..].IndexOfAny(LineEnds);
		return end < 0 ? text.Length : at + end;
	}

	/// <summary>The length of the run of JavaScript's <c>\s</c> at the start of <paramref name="text"/>.</summary>
	public static int SpaceLength(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && PreambleParser.IsSpace(text[at]))
		{
			at++;
		}

		return at;
	}

	private IshikawaToken Next()
	{
		if (_done)
		{
			return new IshikawaToken(IshikawaTokenKind.End, _text.Length, 0);
		}

		var rest = _text[_at..];
		if (rest.IsEmpty)
		{
			_done = true;
			return new IshikawaToken(IshikawaTokenKind.Eof, _at, 0);
		}

		if (CommentLength(rest) is > 0 and var comment)
		{
			return Token(IshikawaTokenKind.SpaceLine, comment);
		}

		if (KeywordLength(rest) is > 0 and var keyword)
		{
			return Token(IshikawaTokenKind.Ishikawa, keyword);
		}

		var space = SpaceLength(rest);

		// [\s]+[\n] backtracks from the whole run to its last line break after the first character.
		if (space > 1 && rest[1..space].LastIndexOf('\n') is >= 0 and var lineBreak)
		{
			return Token(IshikawaTokenKind.SpaceLine, lineBreak + 2);
		}

		if (rest[0] == '\n')
		{
			var newlines = rest.IndexOfAnyExcept('\n');
			return Token(IshikawaTokenKind.Newline, newlines < 0 ? rest.Length : newlines);
		}

		if (space > 0)
		{
			return Token(IshikawaTokenKind.SpaceList, space);
		}

		var lineEnd = rest.IndexOf('\n');
		return Token(IshikawaTokenKind.Text, lineEnd < 0 ? rest.Length : lineEnd);
	}

	private IshikawaToken Token(IshikawaTokenKind kind, int length)
	{
		var token = new IshikawaToken(kind, _at, length);
		_at += length;
		return token;
	}

	/// <summary>
	/// <paramref name="keyword"/> in ASCII case, as a JavaScript regular expression without the <c>u</c> flag compares
	/// it, with <c>\b</c> after it.
	/// </summary>
	private static bool Keyword(ReadOnlySpan<char> text, string keyword) =>
		text.Length >= keyword.Length
		&& Ascii.EqualsIgnoreCase(text[..keyword.Length], keyword)
		&& (text.Length == keyword.Length || !(char.IsAsciiLetterOrDigit(text[keyword.Length]) || text[keyword.Length] == '_'));
}
