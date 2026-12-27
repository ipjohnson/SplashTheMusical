using System.Globalization;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The elements of one attribute-output document and the text of their attributes, in one buffer. An element's values
/// follow its parent's and its earlier siblings', so the values of an element's children are dropped when it ends. The
/// elements and the computed styles that ended are kept for the next ones, so a document reuses those of the one
/// before it.
/// </summary>
internal sealed class CssDocument
{
	private const int MaxRetainedChars = 1 << 16;

	private readonly Stack<CssElement> _freeElements = new();
	private readonly Stack<ComputedStyle> _freeStyles = new();
	private char[] _chars = new char[1024];
	private CssElement?[] _places = [];
	private int _made;

	/// <summary>The characters in use.</summary>
	public int Length { get; private set; }

	/// <summary>About how many bytes the document keeps between renders.</summary>
	public long RetainedBytes => ((long)_chars.Length * sizeof(char)) + (_freeElements.Count * 160L) + (_freeStyles.Count * 200L);

	/// <summary>Adds <paramref name="text"/> after the characters in use and returns where it starts.</summary>
	public int Append(ReadOnlySpan<char> text)
	{
		var start = Length;
		var room = Room(text.Length);
		if (!text.Overlaps(room, out var offset) || offset != 0)
		{
			text.CopyTo(room);
		}

		Length += text.Length;
		return start;
	}

	/// <summary>
	/// The characters after those in use, at least <paramref name="length"/> of them. A value formatted there is added
	/// by <see cref="Append"/> without a copy, until the next call grows the buffer.
	/// </summary>
	public Span<char> Room(int length)
	{
		if (Length + length > _chars.Length)
		{
			Array.Resize(ref _chars, Math.Max(_chars.Length * 2, Length + length));
		}

		return _chars.AsSpan(Length);
	}

	/// <summary>Adds <paramref name="value"/> as JavaScript's <c>String</c> writes it and returns where it starts.</summary>
	public int AppendNumber(double value)
	{
		Span<char> text = stackalloc char[JsNumber.MaxLength];
		return Append(text[..JsNumber.Format(value, text)]);
	}

	public ReadOnlySpan<char> Span(int start, int length) => _chars.AsSpan(start, length);

	/// <summary>Drops the characters from <paramref name="length"/> on.</summary>
	public void Truncate(int length) => Length = length;

	/// <summary>A new element, or one that ended, as the next child of <paramref name="parent"/>.</summary>
	public CssElement Element(string name, CssElement? parent)
	{
		var element = _freeElements.TryPop(out var free) ? free : new CssElement(this) { Place = _made++ };
		element.Start(name, parent);
		return element;
	}

	/// <summary>A copy of <paramref name="style"/>, in a style that ended where there is one.</summary>
	public ComputedStyle Copy(ComputedStyle style)
	{
		var copy = _freeStyles.TryPop(out var free) ? free : new ComputedStyle();
		copy.CopyFrom(style);
		return copy;
	}

	internal void Free(CssElement element) => _freeElements.Push(element);

	internal void Free(ComputedStyle style) => _freeStyles.Push(style);

	/// <summary>
	/// Lets go of the characters in use and of a buffer grown past what a render keeps, and puts the elements that ended
	/// back in the order they were first taken in.
	/// </summary>
	public void Clear()
	{
		Length = 0;
		if (_chars.Length > MaxRetainedChars)
		{
			_chars = new char[1024];
		}

		Reorder();
	}

	/// <summary>
	/// A render takes and ends its elements in one order, so the stack of ended elements is left in another order than it
	/// began in, and the next render of the same document would give each element another place. An element keeps the
	/// lists it grew for its children, attributes and classes, so each new place could grow them again, for many renders.
	/// In the order of <see cref="CssElement.Place"/>, the next render gives each element the place it had.
	/// </summary>
	private void Reorder()
	{
		var count = _freeElements.Count;
		if (_places.Length < _made + count)
		{
			_places = new CssElement?[Math.Max(_made + count, _places.Length * 2)];
		}

		// An element that had not ended at the last call kept the place it had then, which another may have now. It goes
		// after the others.
		var end = _made;
		while (_freeElements.TryPop(out var element))
		{
			var at = element.Place < _made && _places[element.Place] is null ? element.Place : end++;
			_places[at] = element;
		}

		// An element that has not ended is not in the stack, so the places are numbered again without it.
		var place = count;
		for (var i = end - 1; i >= 0; i--)
		{
			if (_places[i] is { } element)
			{
				_places[i] = null;
				element.Place = --place;
				_freeElements.Push(element);
			}
		}

		_made = count;
	}
}

/// <summary>
/// An element of the document <see cref="SvgWriter"/> writes in the attribute output, as a selector sees it: its name,
/// the attributes the renderer wrote, its parent and its place among its siblings. Its values are ranges of its
/// <see cref="CssDocument"/>'s characters, valid until its parent ends.
/// </summary>
internal sealed class CssElement
{
	private readonly CssDocument _document;
	private readonly List<CssElement> _children = [];

	/// <summary>Where the element comes among its document's elements in the order they were first taken in.</summary>
	internal int Place { get; set; }

	private readonly List<(string Name, int Start, int Length)> _attributes = [];
	private readonly List<(int Start, int Length)> _classes = [];
	private int _idStart = -1;
	private int _idLength;
	private int _valuesStart;

	/// <summary>An element of a document of its own, or of its parent's.</summary>
	public CssElement(string name, CssElement? parent)
		: this(parent?._document ?? new CssDocument())
	{
		Start(name, parent);
	}

	internal CssElement(CssDocument document) => _document = document;

	public CssDocument Document => _document;

	public string Name { get; private set; } = "";

	public CssElement? Parent { get; private set; }

	/// <summary>The element's place among its parent's children, from 0.</summary>
	public int Index { get; private set; }

	/// <summary>The element's place among its parent's children of the same name, from 1, as <c>:nth-of-type()</c> counts.</summary>
	public int TypeIndex { get; private set; }

	/// <summary>The number of attributes the renderer wrote.</summary>
	public int AttributeCount => _attributes.Count;

	public bool HasId => _idStart >= 0;

	/// <summary>The id, empty when <see cref="HasId"/> is false.</summary>
	public ReadOnlySpan<char> Id => _idStart >= 0 ? _document.Span(_idStart, _idLength) : [];

	/// <summary>The id of the document's root, which scopes the stylesheet.</summary>
	public ReadOnlySpan<char> RootId
	{
		get
		{
			var root = this;
			while (root.Parent is { } parent)
			{
				root = parent;
			}

			return root.Id;
		}
	}

	public int ClassCount => _classes.Count;

	/// <summary>The values <see cref="AttributeStyles"/> computed for the element, which its children inherit.</summary>
	public ComputedStyle? Style { get; set; }

	/// <summary>Whether <see cref="Style"/> is the element's own, which its document takes back when the element ends.</summary>
	public bool OwnsStyle { get; set; }

	/// <summary>The sibling before this one, or <c>null</c>.</summary>
	public CssElement? PreviousSibling(int steps = 1) =>
		Parent is { } parent && Index - steps >= 0 ? parent._children[Index - steps] : null;

	public string AttributeName(int index) => _attributes[index].Name;

	public ReadOnlySpan<char> AttributeValue(int index)
	{
		var (_, start, length) = _attributes[index];
		return _document.Span(start, length);
	}

	/// <summary>Where the attribute's value is in the document's characters.</summary>
	public (int Start, int Length) AttributeRange(int index) => (_attributes[index].Start, _attributes[index].Length);

	public ReadOnlySpan<char> Class(int index) => _document.Span(_classes[index].Start, _classes[index].Length);

	public bool HasClass(string name)
	{
		foreach (var (start, length) in _classes)
		{
			if (_document.Span(start, length).SequenceEqual(name))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Adds an attribute the renderer wrote.</summary>
	public void Add(string name, ReadOnlySpan<char> value) => _attributes.Add((name, _document.Append(value), value.Length));

	public bool TryAttribute(string name, out ReadOnlySpan<char> value)
	{
		foreach (var (key, start, length) in _attributes)
		{
			if (string.Equals(key, name, StringComparison.Ordinal))
			{
				value = _document.Span(start, length);
				return true;
			}
		}

		value = default;
		return false;
	}

	public bool HasAttribute(string name) => TryAttribute(name, out _);

	/// <summary>The attribute's value as a new string, or <c>null</c>.</summary>
	public string? AttributeText(string name) => TryAttribute(name, out var value) ? value.ToString() : null;

	/// <summary>Reads the id and classes once the start tag is complete.</summary>
	public void Complete()
	{
		foreach (var (key, start, length) in _attributes)
		{
			if (key == "id")
			{
				(_idStart, _idLength) = (start, length);
			}
			else if (key == "class")
			{
				var text = _document.Span(start, length);
				var at = 0;
				while (at < text.Length)
				{
					while (at < text.Length && text[at] is ' ' or '\t' or '\n' or '\r' or '\f')
					{
						at++;
					}

					var from = at;
					while (at < text.Length && text[at] is not (' ' or '\t' or '\n' or '\r' or '\f'))
					{
						at++;
					}

					if (at > from)
					{
						_classes.Add((start + from, at - from));
					}
				}
			}
		}
	}

	/// <summary>
	/// Drops the children and their values once the element ends, and gives back its own style. A selector of a later
	/// element reaches only that element's ancestors and their earlier siblings, never the children of an element that
	/// ended.
	/// </summary>
	public void End()
	{
		foreach (var child in _children)
		{
			_document.Free(child);
		}

		_children.Clear();
		_document.Truncate(ValuesEnd());

		if (OwnsStyle && Style is { } style)
		{
			_document.Free(style);
		}

		Style = null;
		OwnsStyle = false;
	}

	internal void Start(string name, CssElement? parent)
	{
		Name = name;
		Parent = parent;
		Index = 0;
		TypeIndex = 1;
		Style = null;
		OwnsStyle = false;
		_attributes.Clear();
		_classes.Clear();
		_children.Clear();
		_idStart = -1;
		_idLength = 0;
		_valuesStart = _document.Length;
		if (parent is null)
		{
			return;
		}

		var siblings = parent._children;
		Index = siblings.Count;
		for (var i = siblings.Count - 1; i >= 0; i--)
		{
			if (string.Equals(siblings[i].Name, name, StringComparison.Ordinal))
			{
				TypeIndex = siblings[i].TypeIndex + 1;
				break;
			}
		}

		siblings.Add(this);
	}

	// The end of the element's own values. The root's start tag waits through title and desc, so its values may come
	// before theirs.
	private int ValuesEnd()
	{
		var end = _valuesStart;
		foreach (var (_, start, length) in _attributes)
		{
			end = Math.Max(end, start + length);
		}

		return end;
	}
}

/// <summary>One compound selector: a type or <c>*</c>, ids, classes, attribute tests and pseudo-classes.</summary>
internal sealed class CssCompound
{
	public string? Type { get; init; }

	public string[] Ids { get; init; } = [];

	/// <summary>The ids written as <see cref="CssSelector.SvgId"/> and a suffix: each matches the root's id followed by the suffix.</summary>
	public string[] SvgIdSuffixes { get; init; } = [];

	public string[] Classes { get; init; } = [];

	/// <summary><c>[name]</c> has a <c>null</c> value, <c>[name="value"]</c> an <c>=</c> operator and <c>[name$="value"]</c> a <c>$</c>.</summary>
	public (string Name, char Operator, string? Value)[] Attributes { get; init; } = [];

	public CssCompound[] Negations { get; init; } = [];

	/// <summary>The <c>a</c> and <c>b</c> of each <c>:nth-of-type(an+b)</c>, with <c>:first-of-type</c> as <c>(0, 1)</c>.</summary>
	public (int A, int B)[] NthOfType { get; init; } = [];

	/// <summary>
	/// Whether the compound holds <c>:root</c>. Every selector is scoped under the SVG's id, so <c>:root</c> names an
	/// element that is no descendant of the SVG, and the compound matches nothing.
	/// </summary>
	public bool Never { get; init; }

	/// <summary>Ids, then classes, attribute tests and pseudo-classes, then types, each in 8 bits.</summary>
	public int Specificity
	{
		get
		{
			var specificity = ((Ids.Length + SvgIdSuffixes.Length) << 16) + ((Classes.Length + Attributes.Length + NthOfType.Length + (Never ? 1 : 0)) << 8) + (Type is null ? 0 : 1);
			foreach (var negation in Negations)
			{
				specificity += negation.Specificity;
			}

			return specificity;
		}
	}

	public bool Matches(CssElement element)
	{
		if (Never || (Type is not null && !string.Equals(Type, element.Name, StringComparison.Ordinal)))
		{
			return false;
		}

		foreach (var id in Ids)
		{
			if (!element.HasId || !element.Id.SequenceEqual(id))
			{
				return false;
			}
		}

		foreach (var suffix in SvgIdSuffixes)
		{
			var elementId = element.Id;
			if (!element.HasId || !elementId.EndsWith(suffix, StringComparison.Ordinal)
				|| !elementId[..(elementId.Length - suffix.Length)].SequenceEqual(element.RootId))
			{
				return false;
			}
		}

		foreach (var name in Classes)
		{
			if (!element.HasClass(name))
			{
				return false;
			}
		}

		foreach (var (name, op, value) in Attributes)
		{
			if (!element.TryAttribute(name, out var actual)
				|| (op == '=' && !actual.SequenceEqual(value))
				|| (op == '$' && (value!.Length == 0 || !actual.EndsWith(value, StringComparison.Ordinal))))
			{
				return false;
			}
		}

		foreach (var (a, b) in NthOfType)
		{
			var offset = element.TypeIndex - b;
			if (a == 0 ? offset != 0 : offset % a != 0 || offset / a < 0)
			{
				return false;
			}
		}

		foreach (var negation in Negations)
		{
			if (negation.Matches(element))
			{
				return false;
			}
		}

		return true;
	}
}

/// <summary>
/// A <see cref="CssSelector"/> read once for matching, as mermaid's <c>compileCSS</c> scopes it: under the SVG's id, or
/// the SVG itself for <see cref="CssSelector.Root"/>.
/// </summary>
internal sealed class CompiledSelector
{
	private const int IdSpecificity = 1 << 16;

	private CompiledSelector(CssCompound[] compounds, char[] combinators, bool isRoot)
	{
		Compounds = compounds;
		Combinators = combinators;
		IsRoot = isRoot;
		var specificity = IdSpecificity;
		foreach (var compound in compounds)
		{
			specificity += compound.Specificity;
		}

		Specificity = specificity;
	}

	/// <summary>The compounds from left to right.</summary>
	public CssCompound[] Compounds { get; }

	/// <summary>The combinator between each compound and the next: <c>' '</c>, <c>'&gt;'</c>, <c>'+'</c> or <c>'~'</c>.</summary>
	public char[] Combinators { get; }

	public bool IsRoot { get; }

	/// <summary>The specificity with the SVG's id, packed as <see cref="CssCompound.Specificity"/> packs it.</summary>
	public int Specificity { get; }

	/// <summary>The compound the matched element itself must match.</summary>
	public CssCompound? Subject => IsRoot ? null : Compounds[^1];

	/// <summary>
	/// Reads <paramref name="selector"/> in the grammar of <see cref="CssSelector.Parse"/>. Of the pseudo-classes, it
	/// takes <c>:not()</c> of a compound, <c>:nth-of-type()</c>, <c>:first-of-type</c> and <c>:root</c>.
	/// </summary>
	/// <exception cref="ArgumentException">The selector holds a pseudo-class or a form outside that grammar.</exception>
	public static CompiledSelector Compile(CssSelector selector)
	{
		if (selector.IsRoot)
		{
			return new([], [], true);
		}

		var text = selector.Text;
		var compounds = new List<CssCompound>();
		var combinators = new List<char>();
		var at = 0;
		while (true)
		{
			compounds.Add(ReadCompound(text, ref at, negated: false));
			var spaces = at;
			SkipSpaces(text, ref at);
			if (at == text.Length)
			{
				break;
			}

			var combinator = text[at] is '>' or '+' or '~' ? text[at++] : at > spaces ? ' ' : throw Unsupported(text);
			SkipSpaces(text, ref at);
			combinators.Add(combinator);
		}

		return new([.. compounds], [.. combinators], false);
	}

	/// <summary>Whether the selector matches <paramref name="element"/>.</summary>
	public bool Matches(CssElement element) =>
		IsRoot ? element.Parent is null : Matches(Compounds.Length - 1, element);

	// Each element a compound matches is a descendant of the SVG, so none is the root.
	private bool Matches(int index, CssElement element)
	{
		if (element.Parent is null || !Compounds[index].Matches(element))
		{
			return false;
		}

		if (index == 0)
		{
			return true;
		}

		switch (Combinators[index - 1])
		{
			case '>':
				return element.Parent is { } parent && Matches(index - 1, parent);
			case '+':
				return element.PreviousSibling() is { } previous && Matches(index - 1, previous);
			case '~':
				for (var steps = 1; element.PreviousSibling(steps) is { } sibling; steps++)
				{
					if (Matches(index - 1, sibling))
					{
						return true;
					}
				}

				return false;
			default:
				for (var ancestor = element.Parent; ancestor is not null; ancestor = ancestor.Parent)
				{
					if (Matches(index - 1, ancestor))
					{
						return true;
					}
				}

				return false;
		}
	}

	private static CssCompound ReadCompound(string text, ref int at, bool negated)
	{
		string? type = null;
		List<string>? ids = null;
		List<string>? svgIdSuffixes = null;
		List<string>? classes = null;
		List<(string, char, string?)>? attributes = null;
		List<CssCompound>? negations = null;
		List<(int, int)>? nth = null;
		var never = false;
		var start = at;
		if (at < text.Length && text[at] == '*')
		{
			at++;
		}
		else if (at < text.Length && CssText.IsNameChar(text[at]))
		{
			type = ReadName(text, ref at);
		}

		while (at < text.Length)
		{
			var c = text[at];
			if (c == '.')
			{
				at++;
				(classes ??= []).Add(ReadName(text, ref at));
			}
			else if (c == '#')
			{
				at++;
				if (at < text.Length && text[at] == CssSelector.SvgId[0])
				{
					at++;
					(svgIdSuffixes ??= []).Add(ReadName(text, ref at));
				}
				else
				{
					(ids ??= []).Add(ReadName(text, ref at));
				}
			}
			else if (c == '[' && !negated)
			{
				var end = text.IndexOf(']', at);
				(attributes ??= []).Add(ReadAttribute(text.AsSpan(at + 1, end - at - 1)));
				at = end + 1;
			}
			else if (c == ':' && !negated)
			{
				at++;
				var name = ReadName(text, ref at);
				if (name == "root")
				{
					never = true;
				}
				else if (name == "first-of-type")
				{
					(nth ??= []).Add((0, 1));
				}
				else if (name is "not" or "nth-of-type" && at < text.Length && text[at] == '(')
				{
					var end = text.IndexOf(')', at);
					var argument = text[(at + 1)..end];
					if (name == "not")
					{
						var inner = 0;
						var negation = ReadCompound(argument, ref inner, negated: true);
						if (inner != argument.Length)
						{
							throw Unsupported(text);
						}

						(negations ??= []).Add(negation);
					}
					else
					{
						(nth ??= []).Add(ReadNth(argument) ?? throw Unsupported(text));
					}

					at = end + 1;
				}
				else
				{
					throw Unsupported(text);
				}
			}
			else
			{
				break;
			}
		}

		if (at == start)
		{
			throw Unsupported(text);
		}

		return new CssCompound
		{
			Type = type,
			Ids = ids is null ? [] : [.. ids],
			SvgIdSuffixes = svgIdSuffixes is null ? [] : [.. svgIdSuffixes],
			Classes = classes is null ? [] : [.. classes],
			Attributes = attributes is null ? [] : [.. attributes],
			Negations = negations is null ? [] : [.. negations],
			NthOfType = nth is null ? [] : [.. nth],
			Never = never,
		};
	}

	private static string ReadName(string text, ref int at)
	{
		var start = at;
		while (at < text.Length && CssText.IsNameChar(text[at]))
		{
			at++;
		}

		return at > start ? text[start..at] : throw Unsupported(text);
	}

	// name, name="value" or name$="value", which CssSelector.Parse has checked.
	private static (string, char, string?) ReadAttribute(ReadOnlySpan<char> attribute)
	{
		var equals = attribute.IndexOf('=');
		if (equals < 0)
		{
			return (attribute.ToString(), '\0', null);
		}

		var suffix = equals > 0 && attribute[equals - 1] == '$';
		var name = attribute[..(suffix ? equals - 1 : equals)];
		return (name.ToString(), suffix ? '$' : '=', attribute[(equals + 2)..^1].ToString());
	}

	// an+b, n, -n+b, +n, b and their signed forms.
	private static (int, int)? ReadNth(string argument)
	{
		var n = argument.IndexOf('n', StringComparison.Ordinal);
		if (n < 0)
		{
			return int.TryParse(argument, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var only) ? (0, only) : null;
		}

		var before = argument[..n];
		var after = argument[(n + 1)..];
		int a;
		if (before is "" or "+")
		{
			a = 1;
		}
		else if (before == "-")
		{
			a = -1;
		}
		else if (!int.TryParse(before, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out a))
		{
			return null;
		}

		if (after.Length == 0)
		{
			return (a, 0);
		}

		return after[0] is '+' or '-' && int.TryParse(after, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var b) ? (a, b) : null;
	}

	private static void SkipSpaces(string text, ref int at)
	{
		while (at < text.Length && CssText.IsWhitespace(text[at]))
		{
			at++;
		}
	}

	private static ArgumentException Unsupported(string text) =>
		new($"'{text}' holds a selector the attribute output does not match.", nameof(text));
}
