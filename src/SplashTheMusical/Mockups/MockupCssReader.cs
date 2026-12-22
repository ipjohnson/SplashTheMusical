using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// Reads CSS text into rules: selectors of the mockup's subset, and declarations whose properties and values
/// <see cref="MockupProperties"/> knows. Everything else is a problem with its place, and nothing is dropped.
/// </summary>
internal ref struct MockupCssReader
{
	private readonly ReadOnlySpan<char> _text;
	private readonly MockupTextPlace _place;
	private readonly Action<MermaidDiagnostic> _report;
	private readonly string? _component;
	private int _at;

	private MockupCssReader(ReadOnlySpan<char> text, MockupTextPlace place, Action<MermaidDiagnostic> report, string? component = null)
	{
		_text = text;
		_place = place;
		_report = report;
		_component = component;
	}

	/// <summary>
	/// Adds the rules of a stylesheet's text to <paramref name="rules"/>, with <c>:scope</c> taken when
	/// <paramref name="component"/> names the component whose <c>style</c> the text is.
	/// </summary>
	public static void ReadRules(ReadOnlySpan<char> text, MockupTextPlace place, List<MockupRule> rules, Action<MermaidDiagnostic> report, string? component = null)
	{
		var reader = new MockupCssReader(text, place, report, component);
		reader.Rules(rules);
	}

	/// <summary>Adds the declarations of a <c>style</c> attribute's text to <paramref name="declarations"/>.</summary>
	public static void ReadDeclarations(ReadOnlySpan<char> text, MockupTextPlace place, List<MockupDeclaration> declarations, Action<MermaidDiagnostic> report)
	{
		var reader = new MockupCssReader(text, place, report);
		reader.Declarations(declarations, inRule: false);
	}

	private void Rules(List<MockupRule> rules)
	{
		while (true)
		{
			SkipSpace();
			if (_at >= _text.Length)
			{
				return;
			}

			var start = _at;
			if (_text[_at] == '@')
			{
				var word = _text[start..].IndexOfAny(" \t\n{;");
				Problem(MockupProblems.UnknownSelector, "At-rules such as @media and @import are not supported. A stylesheet holds only rules.", start, word < 0 ? _text.Length - start : word);
				return;
			}

			var open = _text[_at..].IndexOf('{');
			if (open < 0)
			{
				Problem(MockupProblems.UnknownSelector, "A rule is a selector and its declarations in braces, such as '.card { padding: 8px }'.", start);
				return;
			}

			var (line, column) = _place.At(_text, start);
			var rule = new MockupRule { Line = line, Column = column };
			ReadSelectors(_text.Slice(start, open), start, rule.Selectors);
			_at = start + open + 1;
			Declarations(rule.Declarations, inRule: true);
			rules.Add(rule);
		}
	}

	private void ReadSelectors(ReadOnlySpan<char> list, int offset, List<MockupSelector> into)
	{
		var start = 0;
		var depth = 0;
		for (var i = 0; i <= list.Length; i++)
		{
			if (i < list.Length && list[i] == '(')
			{
				depth++;
			}
			else if (i < list.Length && list[i] == ')')
			{
				depth--;
			}
			else if (i == list.Length || (list[i] == ',' && depth == 0))
			{
				var one = list[start..i];
				var lead = one.Length - one.TrimStart().Length;
				if (MockupSelector.TryParse(one.Trim(), out var selector, out var error, _component))
				{
					selector.Text = one.Trim().ToString();
					var (line, column) = _place.At(_text, offset + start + lead);
					selector.Line = line;
					selector.Column = column;
					into.Add(selector);
				}
				else
				{
					Problem(MockupProblems.UnknownSelector, error, offset + start + lead, one.Trim().Length);
				}

				start = i + 1;
			}
		}
	}

	private void Declarations(List<MockupDeclaration> into, bool inRule)
	{
		while (true)
		{
			SkipSpace();
			if (_at >= _text.Length)
			{
				if (inRule)
				{
					Problem(MockupProblems.UnknownSelector, "A rule ends with '}'.", _text.Length);
				}

				return;
			}

			if (_text[_at] == '}')
			{
				_at++;
				if (!inRule)
				{
					Problem(MockupProblems.InvalidValue, "A style attribute holds declarations only, such as 'padding: 8px; color: red'.", _at - 1, 1);
				}

				return;
			}

			if (_text[_at] == ';')
			{
				_at++;
				continue;
			}

			var start = _at;
			var end = _text[_at..].IndexOfAny(';', '}');
			var declaration = end < 0 ? _text[_at..] : _text.Slice(_at, end);
			_at = end < 0 ? _text.Length : _at + end;
			var colon = declaration.IndexOf(':');
			if (colon < 0)
			{
				Problem(MockupProblems.InvalidValue, $"'{declaration.Trim()}' is not a declaration. A declaration is a property, a colon and a value, such as 'padding: 8px'.", start, declaration.TrimEnd().Length);
				continue;
			}

			var property = declaration[..colon].Trim().ToString();
			var valueText = declaration[(colon + 1)..];
			var valueStart = start + colon + 1 + (valueText.Length - valueText.TrimStart().Length);
			var value = StripComments(valueText).Trim();
			if (value.EndsWith("!important", StringComparison.OrdinalIgnoreCase))
			{
				Problem(MockupProblems.InvalidValue, "'!important' is not supported. A rule wins by its selector's specificity or by coming later.", valueStart, valueText.Trim().Length);
				continue;
			}

			var (line, column) = _place.At(_text, start);
			var read = new MockupDeclaration(property, value, line, column, declaration.TrimEnd().Length);
			if (MockupProperties.Check(read) is { } problem)
			{
				_report(problem);
				continue;
			}

			into.Add(read);
		}
	}

	private static string StripComments(ReadOnlySpan<char> text)
	{
		var open = text.IndexOf("/*", StringComparison.Ordinal);
		if (open < 0)
		{
			return text.ToString();
		}

		var builder = new System.Text.StringBuilder();
		while (open >= 0)
		{
			builder.Append(text[..open]);
			var close = text[open..].IndexOf("*/", StringComparison.Ordinal);
			text = close < 0 ? [] : text[(open + close + 2)..];
			open = text.IndexOf("/*", StringComparison.Ordinal);
		}

		return builder.Append(text).ToString();
	}

	private void SkipSpace()
	{
		while (_at < _text.Length)
		{
			if (CssText.IsWhitespace(_text[_at]))
			{
				_at++;
			}
			else if (_text[_at..].StartsWith("/*", StringComparison.Ordinal))
			{
				var close = _text[_at..].IndexOf("*/", StringComparison.Ordinal);
				_at = close < 0 ? _text.Length : _at + close + 2;
			}
			else
			{
				return;
			}
		}
	}

	private readonly void Problem(string code, string message, int offset, int length = 0)
	{
		var (line, column) = _place.At(_text, offset);
		_report(MockupProblems.Error(code, message, line, column, length));
	}
}
