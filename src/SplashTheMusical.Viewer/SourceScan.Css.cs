namespace SplashTheMusical.Viewer;

/// <summary>
/// The CSS of a mockup's <c>style</c> block. In a selector a tag and a pseudo-class are keywords, a <c>.class</c> a
/// class name, a <c>#id</c> an id and a combinator an operator. Inside a rule's braces each declaration is read by
/// <see cref="Declarations"/>.
/// </summary>
internal sealed partial class SourceScan
{
	public void Css(int at, int end)
	{
		var inRule = false;
		var inAttribute = false;
		var afterEquals = false;
		var parens = 0;
		while (at < end)
		{
			var c = _text[at];
			if (c == '\n' || IsSpace(c))
			{
				at++;
				continue;
			}

			if (c == '/' && At(at + 1) == '*')
			{
				at = CssComment(at, end);
				continue;
			}

			if (inRule)
			{
				if (c == '}')
				{
					Add(SourceKind.Punctuation, at, at + 1);
					inRule = false;
					at++;
				}
				else
				{
					at = Declarations(at, end, false);
				}

				continue;
			}

			if (c is '"' or '\'')
			{
				var close = StringEnd(at, end, true);
				Add(SourceKind.String, at, close);
				at = close;
				continue;
			}

			if (c is '.' or '#' && IsNameChar(At(at + 1)))
			{
				var nameEnd = NameEnd(at + 1, end);
				Add(c == '.' ? SourceKind.ClassName : SourceKind.Id, at, nameEnd);
				at = nameEnd;
				continue;
			}

			if (c is ':' or '@')
			{
				var nameStart = at + 1;
				while (c == ':' && At(nameStart) == ':')
				{
					nameStart++;
				}

				var nameEnd = NameEnd(nameStart, end);
				Add(SourceKind.Keyword, at, nameEnd);
				at = nameEnd > at + 1 ? nameEnd : at + 1;
				continue;
			}

			if (IsNameChar(c))
			{
				var nameEnd = NameEnd(at, end);
				Add(inAttribute ? (afterEquals ? SourceKind.Text : SourceKind.Property) : parens > 0 ? SourceKind.Text : SourceKind.Keyword, at, nameEnd);
				at = nameEnd;
				continue;
			}

			switch (c)
			{
				case '{':
					Add(SourceKind.Punctuation, at, at + 1);
					inRule = true;
					inAttribute = false;
					parens = 0;
					break;
				case '[':
					Add(SourceKind.Punctuation, at, at + 1);
					inAttribute = true;
					afterEquals = false;
					break;
				case ']':
					Add(SourceKind.Punctuation, at, at + 1);
					inAttribute = false;
					break;
				case '(':
					Add(SourceKind.Punctuation, at, at + 1);
					parens++;
					break;
				case ')':
					Add(SourceKind.Punctuation, at, at + 1);
					parens = parens > 0 ? parens - 1 : 0;
					break;
				case ',':
				case '}':
					Add(SourceKind.Punctuation, at, at + 1);
					break;
				case '=':
					Add(SourceKind.Operator, at, at + 1);
					afterEquals = true;
					break;
				case '>':
				case '+':
				case '~':
				case '*':
					Add(SourceKind.Operator, at, at + 1);
					break;
			}

			at++;
		}
	}
}
