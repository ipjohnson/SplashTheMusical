using SplashTheMusical.Animations;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The attributes the attribute output writes on one start tag, in order. Each value is a range of the
/// <see cref="CssDocument"/>'s characters: an element's own value where it is written as the renderer wrote it, and
/// otherwise text added after the element's values, which the writer drops once the tag is written.
/// </summary>
internal sealed class ResolvedAttributes(CssDocument document)
{
	private readonly List<(string Name, int Start, int Length)> _items = [];

	public int Count => _items.Count;

	public string Name(int index) => _items[index].Name;

	public ReadOnlySpan<char> Value(int index) => document.Span(_items[index].Start, _items[index].Length);

	public void Clear() => _items.Clear();

	public void Add(string name, ReadOnlySpan<char> value) => _items.Add((name, document.Append(value), value.Length));

	/// <summary>Adds an attribute whose value is already in the document's characters.</summary>
	public void Add(string name, (int Start, int Length) range) => _items.Add((name, range.Start, range.Length));

	/// <summary>Adds a number as JavaScript's <c>String</c> writes it.</summary>
	public void AddNumber(string name, double value)
	{
		var start = document.Length;
		_items.Add((name, document.AppendNumber(value), document.Length - start));
	}

	/// <summary>Adds the transform <c>translate(x,y)</c>, with each number as JavaScript's <c>String</c> writes it.</summary>
	public void AddTranslate(double x, double y)
	{
		Span<char> text = stackalloc char[(2 * JsNumber.MaxLength) + 12];
		"translate(".AsSpan().CopyTo(text);
		var at = 10;
		at += JsNumber.Format(x, text[at..]);
		text[at++] = ',';
		at += JsNumber.Format(y, text[at..]);
		text[at++] = ')';
		Add("transform", text[..at]);
	}

	public bool TryGet(string name, out ReadOnlySpan<char> value)
	{
		foreach (var (key, start, length) in _items)
		{
			if (string.Equals(key, name, StringComparison.Ordinal))
			{
				value = document.Span(start, length);
				return true;
			}
		}

		value = default;
		return false;
	}

	/// <summary>The four numbers of <c>viewBox</c>, or <c>null</c> when it is missing or holds fewer than four.</summary>
	public (double X, double Y, double Width, double Height)? ViewBox()
	{
		if (!TryGet("viewBox", out var box))
		{
			return null;
		}

		Span<double> numbers = stackalloc double[4];
		var at = 0;
		for (var count = 0; count < 4; count++)
		{
			SkipSeparators(box, ref at);
			if (!Affine.TryNumber(box, ref at, out numbers[count]))
			{
				return null;
			}
		}

		return (numbers[0], numbers[1], numbers[2], numbers[3]);
	}

	/// <summary>
	/// Replaces <c>width</c> and <c>height</c> with the width and height of <c>viewBox</c>, in the characters the view box
	/// is written in, and adds either before the view box when it is missing. Does nothing without a view box of four
	/// numbers whose width and height are not negative.
	/// </summary>
	public void SizeToViewBox()
	{
		var index = IndexOf("viewBox");
		if (index < 0)
		{
			return;
		}

		var (_, start, length) = _items[index];
		var box = document.Span(start, length);
		var at = 0;
		Span<int> starts = stackalloc int[4];
		Span<int> ends = stackalloc int[4];
		for (var count = 0; count < 4; count++)
		{
			SkipSeparators(box, ref at);
			starts[count] = at;
			if (!Affine.TryNumber(box, ref at, out var number) || (count >= 2 && number < 0))
			{
				return;
			}

			ends[count] = at;
		}

		Set("width", start + starts[2], ends[2] - starts[2]);
		Set("height", start + starts[3], ends[3] - starts[3]);
	}

	/// <summary>Removes each attribute named <paramref name="first"/>, <paramref name="second"/> or <paramref name="third"/>.</summary>
	public void Remove(string first, string second, string third)
	{
		for (var i = _items.Count - 1; i >= 0; i--)
		{
			if (_items[i].Name == first || _items[i].Name == second || _items[i].Name == third)
			{
				_items.RemoveAt(i);
			}
		}
	}

	private int IndexOf(string name)
	{
		for (var i = 0; i < _items.Count; i++)
		{
			if (string.Equals(_items[i].Name, name, StringComparison.Ordinal))
			{
				return i;
			}
		}

		return -1;
	}

	// Gives name the value at start, in its place when the element has it and otherwise before the viewBox.
	private void Set(string name, int start, int length)
	{
		var index = IndexOf(name);
		if (index >= 0)
		{
			_items[index] = (name, start, length);
		}
		else
		{
			_items.Insert(IndexOf("viewBox"), (name, start, length));
		}
	}

	private static void SkipSeparators(ReadOnlySpan<char> text, ref int at)
	{
		while (at < text.Length && (char.IsWhiteSpace(text[at]) || text[at] == ','))
		{
			at++;
		}
	}
}
