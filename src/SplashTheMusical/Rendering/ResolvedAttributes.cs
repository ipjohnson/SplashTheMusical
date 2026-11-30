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
}
