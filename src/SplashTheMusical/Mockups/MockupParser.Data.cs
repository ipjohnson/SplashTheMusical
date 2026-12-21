using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The data of a mockup, as docs/mockup.md's Data gives it: the sets of <c>data</c>, and the drawn tree, where an element
/// with <c>each</c> is drawn once for each row of its set and <c>$field</c> is the row's value.
/// </summary>
internal ref partial struct MockupParser
{
	private void ReadData(MermaidValue entry, YamlSpan span, MockupDocument document)
	{
		if (entry.Kind == MermaidValueKind.Null)
		{
			return;
		}

		if (entry.Kind != MermaidValueKind.Mapping)
		{
			Fail(MockupProblems.InvalidValue, "'data' holds named sets, each a list of rows, such as 'data:' with '  plans:' and '    - { name: Ship the editor, status: ok }' under it.", span.Line, span.Column);
			return;
		}

		for (var i = 0; i < entry.Entries.Count; i++)
		{
			var pair = entry.EntryAt(i);
			var name = pair.Key;
			var rows = pair.Value;
			var valueSpan = _spans.Value(entry, i);
			var set = new MockupDataSet(name);
			switch (rows.Kind)
			{
				case MermaidValueKind.Null:
					document.Data.Add(set);
					continue;
				case MermaidValueKind.Sequence:
					break;
				case MermaidValueKind.Mapping:
					Fail(MockupProblems.NotBuilt, $"The set '{name}' is a mapping, one record, which is not built yet. Write it as a list of one row, such as '- {{ name: Alex Morgan }}' under '{name}:'.", valueSpan.Line, valueSpan.Column);
					continue;
				default:
					Fail(
						rows.String.AsSpan().IndexOfAnyExceptInRange('0', '9') < 0 ? MockupProblems.NotBuilt : MockupProblems.InvalidValue,
						rows.String.AsSpan().IndexOfAnyExceptInRange('0', '9') < 0
							? $"The set '{name}' is a number of rows for STM to make up, which is not built yet. Write its rows, such as '- {{ name: Alex Morgan }}' under '{name}:'."
							: $"The set '{name}' is a list of rows, such as '- {{ name: Ship the editor, status: ok }}' under '{name}:'.",
						valueSpan.Line,
						valueSpan.Column);
					continue;
			}

			for (var r = 0; r < rows.Items.Count; r++)
			{
				var item = rows.Items[r];
				var itemSpan = _spans.Item(rows, r);
				if (item.Kind != MermaidValueKind.Mapping)
				{
					Fail(MockupProblems.InvalidValue, $"A row of the set '{name}' is a mapping of fields, such as '- {{ name: Ship the editor, status: ok }}'.", itemSpan.Line, itemSpan.Column);
					continue;
				}

				set.Rows.Add(ReadRow(item));
			}

			document.Data.Add(set);
		}
	}

	private MockupRow ReadRow(MermaidValue item)
	{
		var row = new MockupRow();
		for (var f = 0; f < item.Entries.Count; f++)
		{
			var field = item.EntryAt(f);
			var keySpan = _spans.Key(item, f);
			if (!IsField(field.Key))
			{
				Fail(MockupProblems.InvalidValue, $"The field '{field.Key}' cannot be read as $field. A field's name is letters, digits and '_', and starts with a letter or '_', such as 'due_date'.", keySpan.Line, keySpan.Column);
				continue;
			}

			if (field.Value.Kind is not (MermaidValueKind.String or MermaidValueKind.Null))
			{
				var valueSpan = _spans.Value(item, f);
				Fail(MockupProblems.InvalidValue, $"A row's values are texts, and the field '{field.Key}' holds a {(field.Value.Kind == MermaidValueKind.Sequence ? "list" : "mapping")}. Write it as a text, such as '{field.Key}: 12 of 14'.", valueSpan.Line, valueSpan.Column);
				continue;
			}

			row.Fields.Add(field.Key);
			row.Values.Add(field.Value.Kind == MermaidValueKind.String ? field.Value.String : null);
		}

		return row;
	}

	/// <summary>Whether a name is one <c>$</c> reads: a letter or <c>_</c>, then letters, digits and <c>_</c>.</summary>
	private static bool IsField(ReadOnlySpan<char> name)
	{
		if (name.IsEmpty || !IsFieldStart(name[0]))
		{
			return false;
		}

		foreach (var c in name)
		{
			if (!IsFieldPart(c))
			{
				return false;
			}
		}

		return true;
	}

	private static bool IsFieldStart(char c) => char.IsLetter(c) || c == '_';

	private static bool IsFieldPart(char c) => char.IsLetterOrDigit(c) || c == '_';

	/// <summary>Refuses an id on an element with <c>each</c> or under one, because each copy would carry it.</summary>
	private void CheckRepeatIds(List<MockupElement> elements, bool repeated)
	{
		foreach (var element in elements)
		{
			var under = repeated || element.Each is not null;
			if (under && element.Id is { } id)
			{
				Fail(MockupProblems.InvalidElement, $"The id '{id}' is on an element that a repeat draws for each row, and an id names one element. Write a class, such as '{element.Tag}.{id}'.", element.Line, element.Column);
			}

			CheckRepeatIds(element.Children, under);
		}
	}

	/// <summary>
	/// Sets <see cref="MockupDocument.Drawn"/> when the source has a repeat, a condition or a <c>$</c>: each element with
	/// <c>each</c> once for each row of its set, each with <c>if</c> only when its field has a value, and each text and
	/// attribute with its fields replaced.
	/// </summary>
	private void Draw(MockupDocument document)
	{
		if (!NeedsDrawing(document.Body))
		{
			return;
		}

		var drawn = new List<MockupElement>();
		DrawAll(document, document.Body, drawn);
		document.Drawn = drawn;
	}

	private static bool NeedsDrawing(List<MockupElement> elements)
	{
		foreach (var element in elements)
		{
			if (element.Each is not null
				|| element.If is not null
				|| element.Raw is not null
				|| HasDollar(element.Text)
				|| HasDollar(element.Value)
				|| HasDollar(element.Placeholder)
				|| HasDollar(element.Name)
				|| HasDollar(element.Alt)
				|| HasDollar(element.Href)
				|| (element.Runs is { } runs && RunsHaveDollar(runs))
				|| NeedsDrawing(element.Children))
			{
				return true;
			}
		}

		return false;
	}

	private static bool HasDollar(string? text) => text is not null && text.Contains('$', StringComparison.Ordinal);

	private static bool RunsHaveDollar(List<MockupRun> runs)
	{
		foreach (var run in runs)
		{
			if (HasDollar(run.Text)
				|| (run.Element is { } element && (HasDollar(element.Text) || HasDollar(element.Href) || (element.Runs is { } inner && RunsHaveDollar(inner)))))
			{
				return true;
			}
		}

		return false;
	}

	private void DrawAll(MockupDocument document, List<MockupElement> elements, List<MockupElement> into)
	{
		foreach (var element in elements)
		{
			if (element.Each is not { } name)
			{
				if (Shown(element))
				{
					into.Add(CopyOf(document, element));
				}

				continue;
			}

			if (document.Data.Find(set => set.Name == name) is not { } set)
			{
				var sets = document.Data.ConvertAll(static set => set.Name);
				Fail(MockupProblems.UnknownSet, sets.Count == 0
					? $"'{name}' is not a set, and the source has no 'data'. Write its rows under 'data', such as 'data:' with '  {name}:' and '    - {{ name: Ship the editor }}' under it."
					: $"'{name}' is not a set of 'data'. The sets are {MockupProblems.List([.. sets])}.", element.EachAt.Line, element.EachAt.Column);
				continue;
			}

			foreach (var row in set.Rows)
			{
				_rows.Add((set, row));
				if (Shown(element))
				{
					into.Add(CopyOf(document, element));
				}

				_rows.RemoveAt(_rows.Count - 1);
			}
		}
	}

	/// <summary>Whether the element's <c>if</c>, if it has one, holds for the row: the field has a value other than nothing, <c>false</c> or <c>""</c>, or none with <c>!</c>.</summary>
	private bool Shown(MockupElement element)
	{
		if (element.If is not { } written)
		{
			return true;
		}

		var negated = written.StartsWith('!');
		var field = negated ? written.AsSpan(1) : written.AsSpan();
		if (_rows.Count == 0)
		{
			Fail(MockupProblems.UnknownField, $"'if: {written}' reads a field of a row, and the element is under no repeat. Put it under an element with 'each', such as 'each: plans'.", element.IfAt.Line, element.IfAt.Column);
			return false;
		}

		if (!TryField(field, out var value))
		{
			Fail(MockupProblems.UnknownField, $"'if: {written}' names no field of the row. {RowFields()}", element.IfAt.Line, element.IfAt.Column);
			return false;
		}

		return (value is not (null or "" or "false")) != negated;
	}

	/// <summary>A copy of the element for the rows being drawn, with its fields replaced and its children drawn.</summary>
	private MockupElement CopyOf(MockupDocument document, MockupElement element)
	{
		_context.Checkpoint.Check();
		Count(element);
		var copy = new MockupElement
		{
			Tag = element.Tag,
			Id = element.Id,
			Classes = [.. element.Classes],
			Style = [.. element.Style],
			Line = element.Line,
			Column = element.Column,
			StyleText = element.StyleText,
			In = element.In,
			ColumnSpan = element.ColumnSpan,
			Value = Fill(element.Value, element.Line, element.Column),
			Type = element.Type,
			Checked = element.Checked,
			Selected = element.Selected,
			Max = element.Max,
			Open = element.Open,
			Text = Fill(element.Text, element.Line, element.Column),
			Placeholder = Fill(element.Placeholder, element.Line, element.Column),
			Name = Fill(element.Name, element.Line, element.Column),
			Alt = Fill(element.Alt, element.Line, element.Column),
			Href = Fill(element.Href, element.Line, element.Column),
		};
		if (element.Runs is { } runs)
		{
			copy.Runs = FillRuns(runs, element);
		}

		if (element.Raw is { } raw)
		{
			YamlSpan? shown = null;
			YamlSpan? toggled = null;
			foreach (var attribute in raw)
			{
				if (Fill(attribute.Text, attribute.ValueAt.Line, attribute.ValueAt.Column) is { } text)
				{
					var read = ReadAttribute(copy, element.Tag, attribute.Name, MermaidValue.FromString(text), attribute.KeyAt, attribute.ValueAt);
					if (read == AttributeRead.Shown)
					{
						shown ??= attribute.KeyAt;
					}
					else if (read == AttributeRead.Toggled)
					{
						toggled = attribute.KeyAt;
					}
				}
			}

			var place = new YamlSpan(copy.Line, copy.Column, 0);
			CheckToggle(copy, shown ?? (copy.Value is not null || copy.Placeholder is not null ? place : null), toggled ?? (copy.Checked ? place : null));
		}

		DrawAll(document, element.Children, copy.Children);
		return copy;
	}

	private void Count(MockupElement element)
	{
		if (++_drawn > _context.Limits.MaxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), _drawn, _context.Limits.MaxElements, element.Line, element.Column);
		}
	}

	private List<MockupRun> FillRuns(List<MockupRun> runs, MockupElement owner)
	{
		var filled = new List<MockupRun>(runs.Count);
		foreach (var run in runs)
		{
			if (run.Element is not { } element)
			{
				filled.Add(new MockupRun(Fill(run.Text, owner.Line, owner.Column), null));
				continue;
			}

			Count(element);
			var copy = new MockupElement
			{
				Tag = element.Tag,
				Classes = [.. element.Classes],
				Line = element.Line,
				Column = element.Column,
				Text = Fill(element.Text, element.Line, element.Column),
				Href = Fill(element.Href, element.Line, element.Column),
			};
			if (element.Runs is { } inner)
			{
				copy.Runs = FillRuns(inner, element);
			}

			filled.Add(new MockupRun(null, copy));
		}

		return filled;
	}

	/// <summary>
	/// The text with each <c>$field</c> and <c>${field}</c> replaced by the row's value, and <c>$$</c> by a dollar sign. A
	/// <c>$</c> that no letter, <c>_</c> or <c>{</c> follows is a dollar sign too. A field outside a repeat, or one the
	/// rows lack, is a problem at <paramref name="line"/> and <paramref name="column"/>.
	/// </summary>
	private string? Fill(string? text, int line, int column)
	{
		if (text is null || !text.Contains('$', StringComparison.Ordinal))
		{
			return text;
		}

		var filled = new StringBuilder(text.Length);
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			var next = i + 1 < text.Length ? text[i + 1] : '\0';
			if (c != '$' || !(next == '$' || next == '{' || IsFieldStart(next)))
			{
				filled.Append(c);
				continue;
			}

			if (next == '$')
			{
				filled.Append('$');
				i++;
				continue;
			}

			ReadOnlySpan<char> field;
			var end = i + 1;
			if (next == '{')
			{
				var close = text.IndexOf('}', i + 2);
				if (close < 0 || !IsField(text.AsSpan(i + 2, close - i - 2)))
				{
					Fail(MockupProblems.InvalidValue, $"The text '{text}' has '${{' with no field and '}}' after it. Write ${{field}}, such as '${{name}}', or '$$' for a dollar sign.", line, column);
					filled.Append(c);
					continue;
				}

				field = text.AsSpan(i + 2, close - i - 2);
				end = close + 1;
			}
			else
			{
				while (end < text.Length && IsFieldPart(text[end]))
				{
					end++;
				}

				field = text.AsSpan(i + 1, end - i - 1);
			}

			if (TryField(field, out var value))
			{
				filled.Append(value);
			}
			else
			{
				Unknown(field, text.AsSpan(end), line, column);
			}

			i = end - 1;
		}

		return filled.ToString();
	}

	/// <summary>The value of the field in the innermost row that has it.</summary>
	private readonly bool TryField(ReadOnlySpan<char> field, out string? value)
	{
		for (var i = _rows.Count - 1; i >= 0; i--)
		{
			if (_rows[i].Row.TryGet(field, out value))
			{
				return true;
			}
		}

		value = null;
		return false;
	}

	/// <summary>The problem of a field no row has, with <paramref name="after"/> the text that follows it.</summary>
	private void Unknown(ReadOnlySpan<char> field, ReadOnlySpan<char> after, int line, int column)
	{
		var name = field.ToString();
		var member = 0;
		if (after.Length > 1 && after[0] == '.' && IsFieldStart(after[1]))
		{
			member = 2;
			while (member < after.Length && IsFieldPart(after[member]))
			{
				member++;
			}
		}

		if (member > 0)
		{
			Fail(MockupProblems.NotBuilt, $"'${name}{after[..member].ToString()}' reads a field of the set '{name}', and a set that is one record is not built yet. Write the record as a row of a set, and read it under an element with 'each'.", line, column);
		}
		else if (_rows.Count == 0)
		{
			Fail(MockupProblems.UnknownField, $"'${name}' is outside a repeat, so it has no row to read. Put it under an element with 'each', such as 'each: plans', or write '$${name}' for a dollar sign and the word.", line, column);
		}
		else
		{
			Fail(MockupProblems.UnknownField, $"'${name}' is not a field of the row. {RowFields()}", line, column);
		}
	}

	/// <summary>The fields of the rows being drawn, the innermost first, such as <c>The row of 'plans' has name and status.</c></summary>
	private readonly string RowFields()
	{
		var text = new StringBuilder();
		for (var i = _rows.Count - 1; i >= 0; i--)
		{
			var (set, row) = _rows[i];
			text.Append(i == _rows.Count - 1 ? "The row of '" : i == 0 ? ", and the row of '" : ", the row of '").Append(set.Name).Append("' has ");
			text.Append(row.Fields.Count == 0 ? "no fields" : MockupProblems.List([.. row.Fields]));
		}

		return text.Append('.').ToString();
	}
}
