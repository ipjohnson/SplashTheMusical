namespace SplashTheMusical.Viewer;

/// <summary>
/// The YAML of the front matter, of a mockup's body and of a document such as a JSON Schema, a line at a time: list dashes, keys, plain, quoted and block
/// scalars, flow collections over any number of lines, and <c>#</c> comments. In the front matter every key is
/// <see cref="SourceKind.FrontMatterKey"/> and every scalar <see cref="SourceKind.FrontMatterValue"/>. In a mockup a
/// key is a body key, a selector or a property, and a <c>style</c> block is CSS. In a document every key is a
/// <see cref="SourceKind.Property"/>. JSON is read as the flow collection of YAML it is.
/// </summary>
internal sealed partial class SourceScan
{
	// The depth of the flow collection a line of YAML starts in.
	private int _flow;

	// Whether the mockup's current body key holds elements, whose keys after a dash are selectors, and whether it is components.
	private bool _elements;

	private bool _components;

	// Whether the YAML is a mockup's, whose keys at the top, selectors and style blocks have a meaning.
	private bool _mockup;

	// Whether the front matter's line is inside its animation: block.
	private bool _animation;

	/// <summary>
	/// Reads the front matter, when the source starts with a <c>---</c> line, and gives the offset after it, or 0. As
	/// in <c>PreambleParser.MatchFrontMatter</c>, the opening <c>---</c> may follow spaces, and the closing <c>---</c> is
	/// the first line after it with the same indent. Without a closing line, the front matter runs to the end of the
	/// source, as it does while it is typed.
	/// </summary>
	public int FrontMatter()
	{
		var indent = 0;
		while (indent < _text.Length && _text[indent] is ' ' or '\t')
		{
			indent++;
		}

		var after = SkipSpaces(indent + 3, _text.Length);
		if (!Matches(indent, "---") || At(after) != '\n')
		{
			return 0;
		}

		Add(SourceKind.Punctuation, indent, indent + 3);
		var line = after + 1;
		while (line < _text.Length)
		{
			var lineEnd = LineEnd(line);
			var fence = line;
			while (fence < lineEnd && _text[fence] is ' ' or '\t')
			{
				fence++;
			}

			if (fence - line == indent && Matches(fence, "---") && SkipSpaces(fence + 3, lineEnd) == lineEnd)
			{
				Yaml(after + 1, line, true);
				Add(SourceKind.Punctuation, fence, fence + 3);
				return lineEnd;
			}

			line = lineEnd + 1;
		}

		Yaml(after + 1, _text.Length, true);
		return _text.Length;
	}

	/// <summary>A mockup after its type keyword: the rest of the type line, and the YAML of the body from the next line.</summary>
	public void Mockup(int at)
	{
		var lineEnd = LineEnd(at);
		Lines(at, lineEnd, SourceTables.Fallback);
		_mockup = true;
		Yaml(lineEnd + 1, _text.Length, false);
	}

	/// <summary>A data document or a schema after its type keyword: the rest of the type line, and the document from the next line.</summary>
	public void Data(int at)
	{
		var lineEnd = LineEnd(at);
		Lines(at, lineEnd, SourceTables.Fallback);
		Document(lineEnd + 1);
	}

	/// <summary>A YAML or JSON document from <paramref name="at"/> to the end of the source, with its marker <c>---</c> when it has one.</summary>
	public void Document(int at)
	{
		_mockup = false;
		if (IsMarker(at))
		{
			Add(SourceKind.Punctuation, at, at + 3);
			at += 3;
		}

		Yaml(at, _text.Length, false);
	}

	/// <summary>
	/// Whether the source starts a document at <paramref name="at"/>, where no type keyword stands: with a <c>{</c>, a
	/// <c>#</c> comment, the marker <c>---</c>, or a key of one word.
	/// </summary>
	public bool StartsDocument(int at)
	{
		if (at >= _text.Length)
		{
			return false;
		}

		if (_text[at] is '{' or '#' || IsMarker(at))
		{
			return true;
		}

		var colon = KeyColon(at, LineEnd(at));
		if (colon < 0 || _text[at] is '"' or '\'')
		{
			return colon >= 0;
		}

		for (var i = at; i < TrimEnd(at, colon); i++)
		{
			if (IsSpace(_text[i]))
			{
				return false;
			}
		}

		return true;
	}

	private bool IsMarker(int at) => Matches(at, "---") && (at + 3 >= _text.Length || _text[at + 3] == '\n' || IsSpace(_text[at + 3]));

	/// <summary>The YAML from <paramref name="start"/> to <paramref name="end"/>, as the front matter, a mockup's body or a document.</summary>
	public void Yaml(int start, int end, bool frontMatter)
	{
		_flow = 0;
		_elements = false;
		_components = false;
		_animation = false;
		var line = start;
		while (line < end)
		{
			var lineEnd = Math.Min(LineEnd(line), end);
			if (_flow > 0)
			{
				_flow = Flow(line, lineEnd, _flow, frontMatter);
				line = lineEnd + 1;
				continue;
			}

			var at = line;
			while (at < lineEnd && _text[at] == ' ')
			{
				at++;
			}

			var indent = at - line;
			at = SkipSpaces(at, lineEnd);
			if (at >= lineEnd)
			{
				line = lineEnd + 1;
				continue;
			}

			if (_mockup && !frontMatter && IsPercent(at))
			{
				var after = Percent(at);
				line = (after > lineEnd ? Math.Min(LineEnd(after), end) : lineEnd) + 1;
				continue;
			}

			var dashed = false;
			while (at < lineEnd && _text[at] == '-' && (at + 1 >= lineEnd || IsSpace(_text[at + 1])))
			{
				Add(SourceKind.Punctuation, at, at + 1);
				at = SkipSpaces(at + 1, lineEnd);
				dashed = true;
			}

			var style = false;
			var colon = at < lineEnd ? KeyColon(at, lineEnd) : -1;
			if (colon >= 0)
			{
				var keyEnd = TrimEnd(at, colon);
				Key(at, keyEnd, indent, dashed, frontMatter);
				style = _mockup && !frontMatter && keyEnd - at == 5 && Matches(at, "style");
				Add(SourceKind.Punctuation, colon, colon + 1);
				at = SkipSpaces(colon + 1, lineEnd);
			}

			line = Value(at, lineEnd, end, indent, frontMatter, style);
		}
	}

	/// <summary>The offset of the <c>:</c> that ends a key at <paramref name="at"/>, which a space or the end of the line follows, or -1.</summary>
	private int KeyColon(int at, int lineEnd)
	{
		var c = _text[at];
		if (c is '{' or '[' or '|' or '>' or '#')
		{
			return -1;
		}

		var i = at;
		if (c is '"' or '\'')
		{
			i = SkipSpaces(StringEnd(at, lineEnd, true), lineEnd);
			return At(i) == ':' && (i + 1 >= lineEnd || IsSpace(_text[i + 1])) ? i : -1;
		}

		for (; i < lineEnd; i++)
		{
			if (_text[i] == '#' && i > at && IsSpace(_text[i - 1]))
			{
				return -1;
			}

			if (_text[i] == ':' && (i + 1 >= lineEnd || IsSpace(_text[i + 1])))
			{
				return i;
			}
		}

		return -1;
	}

	/// <summary>
	/// Adds a key of a block mapping. In a mockup, a key at the top is a body key, and it says whether the keys after a
	/// dash below it are selectors. A key after a dash in <c>body</c> or <c>components</c> is a selector, and so is a
	/// component's name under <c>components</c>.
	/// </summary>
	private void Key(int at, int keyEnd, int indent, bool dashed, bool frontMatter)
	{
		if (frontMatter)
		{
			if (indent == 0 && !dashed)
			{
				_animation = keyEnd - at == 9 && Matches(at, "animation");
				Add(SourceKind.FrontMatterKey, at, keyEnd);
			}
			else
			{
				Add(FrontMatterKey(at, keyEnd), at, keyEnd);
			}
		}
		else if (!_mockup)
		{
			Add(SourceKind.Property, at, keyEnd);
		}
		else if (indent == 0 && !dashed)
		{
			var bodyKey = IsOneOf(at, keyEnd, SourceTables.MockupBodyKeys);
			Add(bodyKey ? SourceKind.Keyword : SourceKind.Property, at, keyEnd);
			_components = keyEnd - at == 10 && Matches(at, "components");
			_elements = _components || (keyEnd - at == 4 && Matches(at, "body"));
		}
		else if ((dashed && _elements) || (_components && !dashed && IsComponentName(at, keyEnd)))
		{
			Selector(at, keyEnd);
		}
		else
		{
			Add(SourceKind.Property, at, keyEnd);
		}
	}

	/// <summary>A key of the front matter: a keyword when the <c>animation:</c> block reads it, and otherwise a front matter key.</summary>
	private SourceKind FrontMatterKey(int at, int keyEnd) =>
		_animation && IsOneOf(at, keyEnd, SourceTables.AnimationKeys) ? SourceKind.Keyword : SourceKind.FrontMatterKey;

	/// <summary>A plain scalar of the front matter: a keyword when it is a word the <c>animation:</c> block gives a meaning, such as a preset.</summary>
	private SourceKind FrontMatterValue(int at, int valueEnd) =>
		_animation && IsOneOf(at, valueEnd, SourceTables.AnimationValues) ? SourceKind.Keyword : SourceKind.FrontMatterValue;

	/// <summary>A component's name starts with a capital letter or holds a hyphen, so it meets no tag and no prop.</summary>
	private bool IsComponentName(int at, int end)
	{
		if (_text[at] is >= 'A' and <= 'Z')
		{
			return true;
		}

		for (var i = at; i < end; i++)
		{
			if (_text[i] == '-')
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>A mockup element's key, <c>tag#id.class.class</c>: the tag is a keyword, the <c>#id</c> an id and each <c>.class</c> a class name.</summary>
	private void Selector(int at, int end)
	{
		if (_text[at] is not '.' and not '#')
		{
			var tagEnd = NameEnd(at, end);
			Add(SourceKind.Keyword, at, tagEnd);
			at = tagEnd;
		}

		while (at < end)
		{
			var c = _text[at];
			if (c is not '.' and not '#')
			{
				Add(SourceKind.Text, at, end);
				return;
			}

			var nameEnd = NameEnd(at + 1, end);
			Add(c == '.' ? SourceKind.ClassName : SourceKind.Id, at, nameEnd);
			at = nameEnd;
		}
	}

	/// <summary>
	/// Adds the value of a line from <paramref name="at"/> and gives the offset of the next line to read: after a block
	/// scalar's lines, or after a quoted scalar that runs over lines.
	/// </summary>
	private int Value(int at, int lineEnd, int end, int indent, bool frontMatter, bool style)
	{
		if (at >= lineEnd)
		{
			return lineEnd + 1;
		}

		var c = _text[at];
		if (c == '#')
		{
			Add(SourceKind.Comment, at, TrimEnd(at, lineEnd));
			return lineEnd + 1;
		}

		if (c is '|' or '>')
		{
			var indicatorEnd = at + 1;
			while (indicatorEnd < lineEnd && Contains("+-0123456789", _text[indicatorEnd]))
			{
				indicatorEnd++;
			}

			Add(SourceKind.Punctuation, at, indicatorEnd);
			Trailing(indicatorEnd, lineEnd);
			return BlockScalar(lineEnd + 1, end, indent, frontMatter, style);
		}

		if (c is '{' or '[')
		{
			_flow = Flow(at, lineEnd, 0, frontMatter);
			return lineEnd + 1;
		}

		if (c is '"' or '\'')
		{
			var close = StringEnd(at, end, true);
			Add(frontMatter ? SourceKind.FrontMatterValue : SourceKind.String, at, close);
			var closeLineEnd = Math.Min(LineEnd(close), end);
			Trailing(close, closeLineEnd);
			return closeLineEnd + 1;
		}

		var valueEnd = lineEnd;
		for (var i = at + 1; i < lineEnd; i++)
		{
			if (_text[i] == '#' && IsSpace(_text[i - 1]))
			{
				valueEnd = i;
				break;
			}
		}

		var trimmed = TrimEnd(at, valueEnd);
		Add(frontMatter ? FrontMatterValue(at, trimmed) : IsNumeric(at, trimmed) ? SourceKind.Number : SourceKind.Text, at, trimmed);
		Trailing(valueEnd, lineEnd);
		return lineEnd + 1;
	}

	/// <summary>The <c>#</c> comment after a value, if the rest of the line is one.</summary>
	private void Trailing(int at, int lineEnd)
	{
		at = SkipSpaces(at, lineEnd);
		if (At(at) == '#' && at < lineEnd)
		{
			Add(SourceKind.Comment, at, TrimEnd(at, lineEnd));
		}
	}

	/// <summary>
	/// The lines of a block scalar from <paramref name="line"/>: each blank line, and each line indented deeper than the
	/// key's line at <paramref name="indent"/>. A mockup's <c>style</c> block is CSS, and every other block is a value
	/// on each line. Gives the offset of the first line after it.
	/// </summary>
	private int BlockScalar(int line, int end, int indent, bool frontMatter, bool style)
	{
		var blockStart = line;
		var blockEnd = line;
		while (line < end)
		{
			var lineEnd = Math.Min(LineEnd(line), end);
			var at = line;
			while (at < lineEnd && _text[at] == ' ')
			{
				at++;
			}

			if (SkipSpaces(at, lineEnd) < lineEnd && at - line <= indent)
			{
				break;
			}

			if (!style)
			{
				AddTrimmed(frontMatter ? SourceKind.FrontMatterValue : SourceKind.Text, at, lineEnd);
			}

			blockEnd = lineEnd;
			line = lineEnd + 1;
		}

		if (style)
		{
			Css(blockStart, blockEnd);
		}

		return line;
	}

	/// <summary>
	/// The part of a flow collection on the line from <paramref name="at"/> to <paramref name="lineEnd"/>, starting at
	/// <paramref name="depth"/>, and gives the depth at the end of the line.
	/// </summary>
	private int Flow(int at, int lineEnd, int depth, bool frontMatter)
	{
		var p = at;
		while (p < lineEnd)
		{
			var c = _text[p];
			if (IsSpace(c))
			{
				p++;
				continue;
			}

			if (c == '#' && (p == at || IsSpace(_text[p - 1])))
			{
				Add(SourceKind.Comment, p, TrimEnd(p, lineEnd));
				return depth;
			}

			if (c is '{' or '[' or '}' or ']' or ',' or ':')
			{
				Add(SourceKind.Punctuation, p, p + 1);
				depth += c is '{' or '[' ? 1 : c is '}' or ']' ? -1 : 0;
				depth = depth < 0 ? 0 : depth;
				p++;
				continue;
			}

			if (c is '"' or '\'')
			{
				var close = StringEnd(p, lineEnd, true);
				var colon = SkipSpaces(close, lineEnd);
				var isKey = colon < lineEnd && _text[colon] == ':';
				Add(isKey ? (frontMatter ? SourceKind.FrontMatterKey : SourceKind.Property) : frontMatter ? SourceKind.FrontMatterValue : SourceKind.String, p, close);
				p = close;
				continue;
			}

			var runEnd = p + 1;
			while (runEnd < lineEnd)
			{
				var r = _text[runEnd];
				if (Contains(",{}[]", r)
					|| (r == ':' && (runEnd + 1 >= lineEnd || IsSpace(_text[runEnd + 1]) || Contains(",{}[]", _text[runEnd + 1])))
					|| (r == '#' && IsSpace(_text[runEnd - 1])))
				{
					break;
				}

				runEnd++;
			}

			var valueEnd = TrimEnd(p, runEnd);
			var key = runEnd < lineEnd && _text[runEnd] == ':';
			var kind = key
				? frontMatter ? FrontMatterKey(p, valueEnd) : SourceKind.Property
				: frontMatter ? FrontMatterValue(p, valueEnd) : IsNumeric(p, valueEnd) ? SourceKind.Number : SourceKind.Text;
			Add(kind, p, valueEnd);
			p = runEnd;
		}

		return depth;
	}
}
