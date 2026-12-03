using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Layout.Venn;

/// <summary>
/// A plain JavaScript object keyed by set ids. Its keys enumerate as <c>Object.keys</c> and <c>for...in</c> do: the
/// array indexes first in numeric order, then the other keys in the order they were first set.
/// </summary>
internal sealed class JsObject<T>
{
	private readonly List<string> _keys = [];
	private readonly Dictionary<string, T> _values = new(StringComparer.Ordinal);

	/// <summary>
	/// The keys a plain object has through <c>Object.prototype</c>, which the <c>in</c> operator finds on every
	/// object.
	/// </summary>
	private static readonly HashSet<string> Inherited = new(StringComparer.Ordinal)
	{
		"constructor", "hasOwnProperty", "isPrototypeOf", "propertyIsEnumerable", "toLocaleString", "toString",
		"valueOf", "__defineGetter__", "__defineSetter__", "__lookupGetter__", "__lookupSetter__", "__proto__",
	};

	public IReadOnlyList<string> Keys => _keys;

	public int Count => _keys.Count;

	public T this[string key]
	{
		get => _values[key];
		set
		{
			if (!_values.ContainsKey(key))
			{
				Insert(key);
			}

			_values[key] = value;
		}
	}

	public bool TryGetValue(string key, out T value) => _values.TryGetValue(key, out value!);

	/// <summary>The own key, as <c>Object.hasOwn</c> reads it.</summary>
	public bool HasOwn(string key) => _values.ContainsKey(key);

	/// <summary>The <c>in</c> operator, which also finds the keys of <c>Object.prototype</c>.</summary>
	public bool In(string key) => _values.ContainsKey(key) || Inherited.Contains(key);

	private void Insert(string key)
	{
		var index = JsKeys.ArrayIndex(key);
		if (index < 0)
		{
			_keys.Add(key);
			return;
		}

		var at = 0;
		while (at < _keys.Count && JsKeys.ArrayIndex(_keys[at]) is >= 0 and var other && other < index)
		{
			at++;
		}

		_keys.Insert(at, key);
	}
}
