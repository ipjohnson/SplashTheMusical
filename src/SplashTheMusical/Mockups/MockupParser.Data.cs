using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The data of a mockup, as docs/mockup.md's Data gives it: the sets of <c>data</c>, and the drawn tree, where an element
/// with <c>each</c> is drawn once for each row of its set and <c>$field</c> is the row's value.
/// </summary>
internal ref partial struct MockupParser
{
	/// <summary>The word of <c>value: auto</c>, a value STM makes up.</summary>
	internal const string Auto = "auto";

	/// <summary>The most a seed of <c>fill</c> is.</summary>
	internal const int MaxSeed = 1_000_000;

	private void ReadData(MermaidValue entry, YamlSpan span, MockupDocument document)
	{
		if (entry.Kind == MermaidValueKind.Null)
		{
			return;
		}

		if (entry.Kind != MermaidValueKind.Mapping)
		{
			Fail(MockupProblems.InvalidValue, "'data' holds named sets, each a list of rows, such as 'data:' with '  plans:' and '    - { name: Ship the editor, status: ok }' under it.", span);
			return;
		}

		for (var i = 0; i < entry.Entries.Count; i++)
		{
			var pair = entry.EntryAt(i);
			if (ReadSet(pair.Key, pair.Value, _spans.Value(entry, i)) is { } set)
			{
				document.Data.Add(set);
			}
		}
	}

	/// <summary>A set of <c>data</c>: a list of rows, a mapping that is one record, or a number of rows to make up.</summary>
	private MockupDataSet? ReadSet(string name, MermaidValue rows, YamlSpan valueSpan)
	{
		var set = new MockupDataSet(name);
		switch (rows.Kind)
		{
			case MermaidValueKind.Null:
				return set;
			case MermaidValueKind.Sequence:
				break;
			case MermaidValueKind.Mapping:
				set.Record = ReadRow(rows, 1);
				return set;
			default:
				var text = rows.String.AsSpan();
				if (text.IsEmpty || text.IndexOfAnyExceptInRange('0', '9') >= 0)
				{
					Fail(MockupProblems.InvalidValue, $"The set '{name}' is a list of rows, such as '- {{ name: Ship the editor, status: ok }}' under '{name}:', one record, such as '{name}: {{ name: Alex Morgan }}', or a number of rows to make up, such as '{name}: 5'.", valueSpan);
					return null;
				}

				if (!int.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var count) || count > _context.Limits.MaxElements)
				{
					Fail(MockupProblems.InvalidValue, $"The set '{name}' is {rows.String} rows to make up, and a mockup draws at most {_context.Limits.MaxElements} elements. Give it fewer rows.", valueSpan);
					return null;
				}

				set.Count = count;
				return set;
		}

		for (var r = 0; r < rows.Items.Count; r++)
		{
			var item = rows.Items[r];
			var itemSpan = _spans.Item(rows, r);
			if (item.Kind != MermaidValueKind.Mapping)
			{
				Fail(MockupProblems.InvalidValue, $"A row of the set '{name}' is a mapping of fields, such as '- {{ name: Ship the editor, status: ok }}'.", itemSpan);
				continue;
			}

			set.Rows.Add(ReadRow(item, set.Rows.Count + 1));
		}

		return set;
	}

	/// <summary>The body key <c>fill</c>: <c>auto</c>, or <c>{ seed: n }</c> for another set of made-up values.</summary>
	private void ReadFill(MermaidValue entry, YamlSpan span, MockupDocument document)
	{
		const string Form = "'fill' is 'auto', which gives every input, select and textarea with no value a made-up value, or '{ seed: 2 }', which does the same with other values.";
		if (entry.Kind == MermaidValueKind.String && entry.String == Auto)
		{
			document.FillSeed = 1;
			return;
		}

		if (entry.Kind != MermaidValueKind.Mapping || entry.Entries.Count == 0)
		{
			Fail(MockupProblems.InvalidValue, Form, span);
			return;
		}

		for (var i = 0; i < entry.Entries.Count; i++)
		{
			var pair = entry.EntryAt(i);
			if (pair.Key != "seed")
			{
				var keySpan = _spans.Key(entry, i);
				Fail(MockupProblems.UnknownKey, $"'{pair.Key}' is not a key of 'fill'. Its one key is seed, as 'fill: {{ seed: 2 }}'.", keySpan);
				continue;
			}

			var valueSpan = _spans.Value(entry, i);
			if (pair.Value.Kind != MermaidValueKind.String
				|| !int.TryParse(pair.Value.String, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var seed)
				|| seed is < 1 or > MaxSeed)
			{
				Fail(MockupProblems.InvalidValue, $"A seed is a whole number from 1 to {MaxSeed}, such as 'fill: {{ seed: 2 }}'.", valueSpan);
				continue;
			}

			document.FillSeed = seed;
		}
	}

	private MockupRow ReadRow(MermaidValue item, int number)
	{
		var row = new MockupRow { Number = number };
		for (var f = 0; f < item.Entries.Count; f++)
		{
			var field = item.EntryAt(f);
			var keySpan = _spans.Key(item, f);
			if (!IsField(field.Key))
			{
				Fail(MockupProblems.InvalidValue, $"The field '{field.Key}' cannot be read as $field. A field's name is letters, digits and '_', and starts with a letter or '_', such as 'due_date'.", keySpan);
				continue;
			}

			if (field.Value.Kind is not (MermaidValueKind.String or MermaidValueKind.Null))
			{
				var valueSpan = _spans.Value(item, f);
				Fail(MockupProblems.InvalidValue, $"A row's values are texts, and the field '{field.Key}' holds a {(field.Value.Kind == MermaidValueKind.Sequence ? "list" : "mapping")}. Write it as a text, such as '{field.Key}: 12 of 14'.", valueSpan);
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
	/// Sets <see cref="MockupDocument.Drawn"/> when the source has a repeat, a condition, a <c>$</c>, <c>value: auto</c>
	/// or <c>fill</c>: each element with <c>each</c> once for each row of its set, each with <c>if</c> only when its field
	/// has a value, each text and attribute with its fields replaced, and each control STM fills with a made-up value.
	/// </summary>
	private void Draw(MockupDocument document)
	{
		if (document.FillSeed is null && !NeedsDrawing(document.Body))
		{
			return;
		}

		_document = document;
		var drawn = new List<MockupElement>();
		DrawAll(document, document.Body, drawn);
		document.Drawn = drawn;
	}

	private static bool NeedsDrawing(List<MockupElement> elements)
	{
		foreach (var element in elements)
		{
			if (element.Each is not null
				|| element.IsUse
				|| element.If is not null
				|| element.Raw is not null
				|| HasDollar(element.Text)
				|| HasDollar(element.Value)
				|| element.Value == Auto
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
			DrawElement(document, element, into);
		}
	}

	/// <summary>Draws an element once, or once for each row of its <c>each</c>, where its <c>if</c> holds.</summary>
	private void DrawElement(MockupDocument document, MockupElement element, List<MockupElement> into)
	{
		if (element.Each is not { } name)
		{
			if (Shown(element))
			{
				DrawOne(document, element, into);
			}

			return;
		}

		if (_scope is not null)
		{
			// ReadAttribute refused an 'each' in a component's body, which sees no set.
			return;
		}

		if (document.Data.Find(set => set.Name == name) is not { } set)
		{
			var sets = document.Data.ConvertAll(static set => set.Name);
			Fail(MockupProblems.UnknownSet, sets.Count == 0
				? $"'{name}' is not a set, and the source has no 'data'. Write its rows under 'data', such as 'data:' with '  {name}:' and '    - {{ name: Ship the editor }}' under it."
				: $"'{name}' is not a set of 'data'. The sets are {MockupProblems.List([.. sets])}.", element.EachAt.Line, element.EachAt.Column);
			return;
		}

		if (set.Record is not null)
		{
			Fail(MockupProblems.InvalidValue, $"'{name}' is one record and not a list of rows, so 'each' has no rows to draw. Read its fields anywhere, such as '${name}.{(set.Record.Fields.Count > 0 ? set.Record.Fields[0] : "name")}', or write it as a list of rows.", element.EachAt.Line, element.EachAt.Column);
			return;
		}

		var count = set.Count ?? set.Rows.Count;
		for (var r = 0; r < count; r++)
		{
			var row = set.Count is null ? set.Rows[r] : new MockupRow { Number = r + 1, Seed = document.Seed };
			_rows.Add((set, row));
			if (Shown(element))
			{
				DrawOne(document, element, into);
			}

			_rows.RemoveAt(_rows.Count - 1);
		}
	}

	/// <summary>Draws one copy of an element: a use as its component's root, a slot as what the use sends it, or else the element.</summary>
	private void DrawOne(MockupDocument document, MockupElement element, List<MockupElement> into)
	{
		if (element.IsUse)
		{
			DrawUse(document, element, into);
		}
		else if (element.Tag == "slot")
		{
			DrawSlot(document, element, into);
		}
		else
		{
			Add(CopyOf(document, element), into);
		}
	}

	/// <summary>Adds a drawn copy to its siblings, with a made-up value when it is a control STM fills.</summary>
	private void Add(MockupElement copy, List<MockupElement> into)
	{
		if (copy.Tag is "input" or "select" or "textarea"
			&& !copy.IsToggle
			&& (copy.Value == Auto || (_document!.FillSeed is not null && copy.Value is null && !(copy.Tag == "select" && copy.Children.Count > 0))))
		{
			copy.Value = MadeUp(copy, into);
		}

		into.Add(copy);
	}

	/// <summary>
	/// The value STM makes up for a control, of the kind its type gives, then the words of its id and classes, then its
	/// label's text, then its placeholder. Its person is the innermost row's, or the first outside any repeat.
	/// </summary>
	private readonly string MadeUp(MockupElement control, List<MockupElement> siblings)
	{
		var person = _rows.Count == 0 ? 1 : _rows[^1].Row.Number;
		var seed = _document!.Seed;
		var label = LabelOf(siblings);
		var kind = MockupMadeUp.OfType(control.Tag == "input" ? control.Type : null);
		if (kind == MockupKind.None)
		{
			var words = new System.Text.StringBuilder(control.Id ?? "");
			foreach (var name in control.Classes)
			{
				words.Append(' ').Append(name);
			}

			kind = MockupMadeUp.OfWords(words.ToString());
		}

		if (kind == MockupKind.None && label is not null)
		{
			kind = MockupMadeUp.OfWords(label);
		}

		if (kind == MockupKind.None && control.Placeholder is { } placeholder)
		{
			kind = MockupMadeUp.OfWords(placeholder);
		}

		return kind == MockupKind.None
			? MockupMadeUp.Unknown((label ?? control.Placeholder ?? "").Trim(), person)
			: MockupMadeUp.Value(kind, person, seed);
	}

	/// <summary>
	/// The text of a control's label: the nearest <c>label</c> before it among its siblings, with no other control between
	/// them, or else the nearest <c>label</c> it is inside. <c>null</c> when it has none.
	/// </summary>
	private readonly string? LabelOf(List<MockupElement> siblings)
	{
		for (var i = siblings.Count - 1; i >= 0; i--)
		{
			var sibling = siblings[i];
			if (sibling.Tag == "label")
			{
				return TextOf(sibling);
			}

			if (sibling.Tag is "input" or "select" or "textarea")
			{
				break;
			}
		}

		for (var i = _ancestors.Count - 1; i >= 0; i--)
		{
			if (_ancestors[i].Tag == "label")
			{
				return TextOf(_ancestors[i]);
			}
		}

		return null;
	}

	/// <summary>The first text of an element: its own, its runs' joined, or its first child's that has one.</summary>
	private static string? TextOf(MockupElement element)
	{
		if (element.Text is { } text)
		{
			return text;
		}

		if (element.Runs is { } runs)
		{
			var joined = new System.Text.StringBuilder();
			AppendRuns(runs, joined);
			return joined.ToString();
		}

		foreach (var child in element.Children)
		{
			if (TextOf(child) is { } inner)
			{
				return inner;
			}
		}

		return null;
	}

	private static void AppendRuns(List<MockupRun> runs, System.Text.StringBuilder into)
	{
		foreach (var run in runs)
		{
			if (run.Text is { } text)
			{
				into.Append(into.Length == 0 ? "" : " ").Append(text);
			}
			else if (run.Element is { Text: { } inner })
			{
				into.Append(into.Length == 0 ? "" : " ").Append(inner);
			}
			else if (run.Element is { Runs: { } nested })
			{
				AppendRuns(nested, into);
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
		if (_scope is { } scope)
		{
			if (!scope.Props.TryGet(field, out var prop))
			{
				Fail(MockupProblems.UnknownProp, $"'if: {written}' names no prop of {scope.Component.Name}, and a component's 'if' reads its props. {PropsOf(scope.Component)}", element.IfAt.Line, element.IfAt.Column);
				return false;
			}

			return (prop is not (null or "" or "false")) != negated;
		}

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
			File = element.File,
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
					var read = AttributeRead.Other;
					if (attribute.Html && attribute.Name == "in")
					{
						ReadInWords(copy, text, attribute.ValueAt);
					}
					else
					{
						read = ReadAttribute(copy, element.Tag, attribute.Name, MermaidValue.FromString(text), attribute.KeyAt, attribute.ValueAt);
					}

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

		_ancestors.Add(copy);
		DrawAll(document, element.Children, copy.Children);
		_ancestors.RemoveAt(_ancestors.Count - 1);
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
				File = element.File,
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
				var inside = close < 0 ? default : text.AsSpan(i + 2, close - i - 2);
				var dot = inside.IndexOf('.');
				if (dot > 0 && IsField(inside[..dot]) && IsField(inside[(dot + 1)..]) && IsSet(inside[..dot]))
				{
					filled.Append(SetField(inside[..dot], inside[(dot + 1)..], line, column));
					i = close;
					continue;
				}

				if (dot > 0 && _scope is not null && IsField(inside[..dot]) && IsField(inside[(dot + 1)..]))
				{
					Unknown(inside[..dot], inside[dot..], line, column);
					i = close;
					continue;
				}

				if (close < 0 || !IsField(inside))
				{
					Fail(MockupProblems.InvalidValue, $"The text '{text}' has '${{' with no field and '}}' after it. Write ${{field}}, such as '${{name}}', or '$$' for a dollar sign.", line, column);
					filled.Append(c);
					continue;
				}

				field = inside;
				end = close + 1;
			}
			else
			{
				while (end < text.Length && IsFieldPart(text[end]))
				{
					end++;
				}

				field = text.AsSpan(i + 1, end - i - 1);
				if (end + 1 < text.Length && text[end] == '.' && IsFieldStart(text[end + 1]) && IsSet(field))
				{
					var memberEnd = end + 1;
					while (memberEnd < text.Length && IsFieldPart(text[memberEnd]))
					{
						memberEnd++;
					}

					filled.Append(SetField(field, text.AsSpan(end + 1, memberEnd - end - 1), line, column));
					i = memberEnd - 1;
					continue;
				}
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

	/// <summary>Whether <paramref name="name"/> names a set of <c>data</c>.</summary>
	private readonly bool IsSet(ReadOnlySpan<char> name)
	{
		if (_document is null || _scope is not null)
		{
			return false;
		}

		foreach (var set in _document.Data)
		{
			if (name.SequenceEqual(set.Name))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The value of <c>$set.field</c>, of a set that is one record, or a problem that lists the records or the fields.</summary>
	private string? SetField(ReadOnlySpan<char> name, ReadOnlySpan<char> field, int line, int column)
	{
		var written = $"${name.ToString()}.{field.ToString()}";
		MockupDataSet? set = null;
		var records = new List<string>();
		foreach (var each in _document!.Data)
		{
			if (name.SequenceEqual(each.Name))
			{
				set = each;
			}

			if (each.Record is not null)
			{
				records.Add(each.Name);
			}
		}

		if (set!.Record is not { } record)
		{
			Fail(MockupProblems.UnknownField, $"'{written}' reads a field of the set '{set.Name}', which is {(set.Count is null ? "a list of rows" : "a number of rows to make up")} and not one record. Read a row's field under an element with 'each: {set.Name}', as '${field.ToString()}'. {Records(records)}", line, column);
			return null;
		}

		if (record.TryGet(field, out var value))
		{
			return value;
		}

		Fail(MockupProblems.UnknownField, $"'{written}' is not a field of the set '{set.Name}'. {(record.Fields.Count == 0 ? "It has no fields." : $"Its fields are {MockupProblems.List([.. record.Fields])}.")}", line, column);
		return null;
	}

	private static string Records(List<string> records) =>
		records.Count == 0 ? "The source has no set that is one record." : $"The sets that are one record are {MockupProblems.List([.. records])}.";

	/// <summary>The value of the field in the innermost row that has it, or in a component's body, of the prop.</summary>
	private readonly bool TryField(ReadOnlySpan<char> field, out string? value)
	{
		if (_scope is { } scope)
		{
			return scope.Props.TryGet(field, out value);
		}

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

		if (_scope is { } scope)
		{
			var read = member > 0
				? $"'${name}{after[..member].ToString()}' reads a set, and a component sees its props and nothing else. Give the value to a prop on the use, as 'title: ${name}{after[..member].ToString()}'."
				: $"'${name}' is not a prop of {scope.Component.Name}, and a component sees its props and nothing else.";
			Fail(MockupProblems.UnknownProp, $"{read} {PropsOf(scope.Component)}", line, column);
		}
		else if (member > 0)
		{
			var records = new List<string>();
			foreach (var set in _document?.Data ?? [])
			{
				if (set.Record is not null)
				{
					records.Add(set.Name);
				}
			}

			Fail(MockupProblems.UnknownSet, $"'${name}{after[..member].ToString()}' reads a field of the set '{name}', and the source has no set of that name. {Records(records)}", line, column);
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
