using System.Buffers;
using System.Collections.Frozen;
using System.Globalization;
using System.Text;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The state of <see cref="LookOptions.CompactOutput"/>. <see cref="SvgWriter"/> writes the document to
/// <see cref="Held"/>, rewrites numbers and class names as it writes them, and records the range of each element the
/// output may leave out. When the root ends, <see cref="Finish"/> reads which ids the document names and copies it to
/// the render's output without the ranges of definitions nothing names and of empty groups.
/// </summary>
/// <remarks>
/// An <see cref="SvgScratch"/> keeps one for the next render, which reuses its buffers.
/// docs/looks-and-svg-writers.md records what it leaves out and why the picture stays the same.
/// </remarks>
internal sealed class CompactOutput
{
	/// <summary>The decimals of a coordinate or a length: at most 0.005 user units off.</summary>
	public const int Decimals = 2;

	/// <summary>
	/// The decimals of a roughjs path's coordinates, which <c>opsToPath</c> writes with <c>", "</c> between a curve's
	/// points as no other path of STM does. A hachure fill of strokes 1.5 apart drawn from 2 decimals scores under 0.99
	/// against its full numbers.
	/// </summary>
	public const int RoughDecimals = 3;

	/// <summary>
	/// The decimals of what places a line of text vertically: a <c>viewBox</c>, a <c>transform</c>'s translations and
	/// angles, and <c>y</c> and <c>dy</c>. Chromium paints a line of text on its baseline rounded to a whole pixel, and
	/// these add up, so 2 decimals moved an ER edge label whose baseline lay 0.002 units from a pixel's edge by a whole
	/// pixel.
	/// </summary>
	public const int PlacementDecimals = 3;

	/// <summary>The decimals of a factor of <c>scale()</c>, <c>matrix()</c>, <c>skewX()</c> or <c>skewY()</c>, which multiplies what it holds.</summary>
	public const int FactorDecimals = 6;

	/// <summary>The attributes whose numbers are coordinates, lengths, or, in <c>transform</c>, angles and factors.</summary>
	public static readonly FrozenSet<string> RoundedAttributes = FrozenSet.Create(
		StringComparer.Ordinal,
		"x", "y", "x1", "y1", "x2", "y2", "cx", "cy", "r", "rx", "ry", "width", "height", "d", "points", "viewBox", "transform", "refX", "refY",
		"markerWidth", "markerHeight", "dx", "dy", "stroke-width");

	private const int StackLength = 16;

	private readonly List<Removable> _removables = [];
	private readonly HashSet<string> _referenced = new(StringComparer.Ordinal);
	private readonly List<(int Start, int End)> _dropped = [];
	private bool[] _drop = [];
	private int[] _start = new int[StackLength];
	private int[] _from = new int[StackLength];
	private bool[] _kept = new bool[StackLength];
	private bool[] _tracked = new bool[StackLength];
	private Kind[] _kind = new Kind[StackLength];
	private string?[] _id = new string?[StackLength];
	private char[] _chars = new char[256];

	private enum Kind : byte
	{
		/// <summary>Drawn, or holds what is drawn.</summary>
		Other,

		/// <summary>A <c>g</c> or <c>defs</c>, which draws nothing of its own.</summary>
		Container,

		/// <summary>A <c>marker</c>, <c>filter</c>, gradient, <c>clipPath</c> or <c>mask</c>, which draws only where its id is named.</summary>
		Definition,
	}

	/// <summary>The document as the writer writes it, before the ranges are left out.</summary>
	public PooledBufferWriter Held { get; } = new();

	private PooledBufferWriter? _output;

	/// <summary>The render's output, which <see cref="Finish"/> writes the document to.</summary>
	public PooledBufferWriter Output
	{
		get => _output!;
		set => _output = value;
	}

	/// <summary>
	/// In the attribute output, the number of the clip each marker's shapes are drawn in, by the marker's id. Every end of
	/// a marker draws its shapes in the same box of the marker's own coordinates, so the ends share one <c>clipPath</c>.
	/// </summary>
	public Dictionary<string, int> MarkerClips { get; } = new(StringComparer.Ordinal);

	/// <summary>About how many bytes the state keeps between renders.</summary>
	public long RetainedBytes => Held.Capacity + ((long)_chars.Length * sizeof(char)) + ((long)_start.Length * 24) + _drop.Length;

	/// <summary>Starts a document, and lets go of the last one's ids.</summary>
	public void Begin()
	{
		Held.Reset();
		_removables.Clear();
		_referenced.Clear();
		MarkerClips.Clear();
		Array.Clear(_id);
	}

	/// <summary>Lets go of the render's output and its document, and keeps the buffers.</summary>
	public void Release()
	{
		Begin();
		_output = null;
	}

	/// <summary>
	/// An element starts at <paramref name="depth"/>, with what <see cref="Held"/> holds before its bytes. An element that
	/// is not <paramref name="tracked"/>, such as one whose bytes go elsewhere, is never left out.
	/// </summary>
	public void Open(int depth, string name, bool tracked)
	{
		if (depth == _start.Length)
		{
			var length = depth * 2;
			Array.Resize(ref _start, length);
			Array.Resize(ref _from, length);
			Array.Resize(ref _kept, length);
			Array.Resize(ref _tracked, length);
			Array.Resize(ref _kind, length);
			Array.Resize(ref _id, length);
		}

		_start[depth] = Held.WrittenSpan.Length;
		_from[depth] = _removables.Count;
		_kept[depth] = false;
		_tracked[depth] = tracked;
		_id[depth] = null;
		_kind[depth] = depth == 0 ? Kind.Other : name switch
		{
			"g" or "defs" => Kind.Container,
			"marker" or "filter" or "linearGradient" or "radialGradient" or "clipPath" or "mask" => Kind.Definition,
			_ => Kind.Other,
		};
	}

	/// <summary>The element at <paramref name="depth"/> has the id <paramref name="id"/>.</summary>
	public void SetId(int depth, ReadOnlySpan<char> id) => _id[depth] = id.ToString();

	/// <summary>The element at <paramref name="depth"/> holds text or an element that draws.</summary>
	public void Keep(int depth)
	{
		if (depth >= 0)
		{
			_kept[depth] = true;
		}
	}

	/// <summary>The element at <paramref name="depth"/> has ended, and <see cref="Held"/> holds its end tag.</summary>
	public void Close(int depth)
	{
		if (!_tracked[depth])
		{
			return;
		}

		var kind = _kind[depth];
		if (kind == Kind.Definition || (kind == Kind.Container && !_kept[depth]))
		{
			_removables.Add(new Removable(_start[depth], Held.WrittenSpan.Length, _id[depth], _from[depth], kind == Kind.Definition));
			return;
		}

		Keep(depth - 1);
	}

	/// <summary>
	/// Writes the document to <see cref="Output"/> without each definition whose id it does not name, and without each
	/// empty container whose id it does not name, and starts the next.
	/// </summary>
	public void Finish()
	{
		var output = Output;
		var bytes = Held.WrittenSpan;
		if (_removables.Count == 0)
		{
			output.Write(bytes);
			Held.Reset();
			return;
		}

		ReadReferences(bytes);
		if (_drop.Length < _removables.Count)
		{
			_drop = new bool[Math.Max(_removables.Count, _drop.Length * 2)];
		}

		_dropped.Clear();
		for (var i = 0; i < _removables.Count; i++)
		{
			var removable = _removables[i];
			var drop = removable.Id is null || !IsNamed(removable.Id);

			// A container's own removables come just before it, and it goes only with all of them.
			for (var j = removable.From; drop && !removable.Definition && j < i; j++)
			{
				drop = _drop[j];
			}

			_drop[i] = drop;
			if (drop)
			{
				_dropped.Add((removable.Start, removable.End));
			}
		}

		_dropped.Sort();
		var at = 0;
		foreach (var (start, end) in _dropped)
		{
			if (start < at)
			{
				continue;
			}

			output.Write(bytes[at..start]);
			at = end;
		}

		output.Write(bytes[at..]);
		Held.Reset();
		_removables.Clear();
		_referenced.Clear();
	}

	/// <summary>
	/// The value to write for the attribute <paramref name="name"/>: numbers rounded where it holds coordinates, lengths
	/// or a transform, and each class name once. Otherwise <paramref name="value"/>.
	/// </summary>
	/// <param name="root">
	/// Whether the attribute is the attribute output's root's, whose <c>width</c> and <c>height</c> are rounded as its
	/// <c>viewBox</c> is, so they stay equal to it.
	/// </param>
	public ReadOnlySpan<char> Value(string name, ReadOnlySpan<char> value, bool root = false) =>
		name == "class" ? Classes(value)
		: RoundedAttributes.Contains(name) ? Round(value, name == "transform", DecimalsOf(name, value, root))
		: value;

	private static int DecimalsOf(string name, ReadOnlySpan<char> value, bool root) =>
		name is "transform" or "viewBox" or "y" or "dy" || (root && name is "width" or "height") ? PlacementDecimals
		: name == "d" && value.Contains(", ", StringComparison.Ordinal) ? RoughDecimals
		: Decimals;

	// An id the document names in a url(#id) or an href="#id". An id that XML or CSS would escape counts as named, because
	// its references are not compared.
	private bool IsNamed(string id) =>
		_referenced.Contains(id) || id.AsSpan().ContainsAny("&<>\"'\\()") || !Ascii.IsValid(id);

	private void ReadReferences(ReadOnlySpan<byte> bytes)
	{
		_referenced.Clear();
		Read(bytes, "url(#"u8, (byte)')');
		Read(bytes, "href=\"#"u8, (byte)'"');

		void Read(ReadOnlySpan<byte> bytes, ReadOnlySpan<byte> start, byte end)
		{
			var rest = bytes;
			for (var at = rest.IndexOf(start); at >= 0; at = rest.IndexOf(start))
			{
				rest = rest[(at + start.Length)..];
				var length = rest.IndexOf(end);
				if (length < 0)
				{
					return;
				}

				_referenced.Add(Encoding.UTF8.GetString(rest[..length]));
				rest = rest[length..];
			}
		}
	}

	private ReadOnlySpan<char> Round(ReadOnlySpan<char> value, bool transform, int decimals)
	{
		if (!value.ContainsAny('.', 'e', 'E'))
		{
			return value;
		}

		// A token can gain a space before and after it, and never grows otherwise.
		var chars = Chars(value.Length * 2);
		var at = 0;
		var factor = false;
		Span<char> text = stackalloc char[JsNumber.MaxLength];
		for (var i = 0; i < value.Length;)
		{
			var c = value[i];
			if (transform && char.IsAsciiLetter(c))
			{
				var word = i;
				while (i < value.Length && char.IsAsciiLetter(value[i]))
				{
					chars[at++] = value[i++];
				}

				factor = value[word..i] is "scale" or "matrix" or "skewX" or "skewY";
				continue;
			}

			if (!IsNumberStart(value, i))
			{
				chars[at++] = c;
				i++;
				continue;
			}

			var end = NumberEnd(value, i);
			var token = value[i..end];
			if (!token.ContainsAny('.', 'e', 'E')
				|| !double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
				|| !double.IsFinite(number))
			{
				token.CopyTo(chars[at..]);
				at += token.Length;
				i = end;
				continue;
			}

			var length = JsNumber.Format(Math.Round(number, factor ? FactorDecimals : decimals, MidpointRounding.AwayFromZero), text);
			var written = text[..length];

			// A sign that was the only separator from the number before stays a separator.
			if (token[0] is '-' or '+' && written[0] != '-' && at > 0 && (char.IsAsciiDigit(chars[at - 1]) || chars[at - 1] == '.'))
			{
				chars[at++] = ' ';
			}

			written.CopyTo(chars[at..]);
			at += length;

			// A number that lost its point would join a number after it that starts with one.
			if (end < value.Length && value[end] == '.' && !written.ContainsAny('.', 'e'))
			{
				chars[at++] = ' ';
			}

			i = end;
		}

		return chars[..at];
	}

	private static bool IsNumberStart(ReadOnlySpan<char> value, int i)
	{
		var c = value[i];
		if (c is '-' or '+')
		{
			i++;
			if (i == value.Length)
			{
				return false;
			}

			c = value[i];
		}

		return char.IsAsciiDigit(c) || (c == '.' && i + 1 < value.Length && char.IsAsciiDigit(value[i + 1]));
	}

	// The end of the number at start: a sign, digits, a point and digits, and an exponent with digits.
	private static int NumberEnd(ReadOnlySpan<char> value, int start)
	{
		var i = start;
		if (value[i] is '-' or '+')
		{
			i++;
		}

		while (i < value.Length && char.IsAsciiDigit(value[i]))
		{
			i++;
		}

		if (i < value.Length && value[i] == '.')
		{
			i++;
			while (i < value.Length && char.IsAsciiDigit(value[i]))
			{
				i++;
			}
		}

		if (i < value.Length && value[i] is 'e' or 'E')
		{
			var exponent = i + 1;
			if (exponent < value.Length && value[exponent] is '-' or '+')
			{
				exponent++;
			}

			if (exponent < value.Length && char.IsAsciiDigit(value[exponent]))
			{
				i = exponent;
				while (i < value.Length && char.IsAsciiDigit(value[i]))
				{
					i++;
				}
			}
		}

		return i;
	}

	// The class names in their order, each once, one space apart.
	private ReadOnlySpan<char> Classes(ReadOnlySpan<char> value)
	{
		var chars = Chars(value.Length);
		var at = 0;
		foreach (var range in value.SplitAny(" \t\n\r\f"))
		{
			var name = value[range];
			if (name.IsEmpty || Contains(chars[..at], name))
			{
				continue;
			}

			if (at > 0)
			{
				chars[at++] = ' ';
			}

			name.CopyTo(chars[at..]);
			at += name.Length;
		}

		return at == value.Length ? value : chars[..at];

		static bool Contains(ReadOnlySpan<char> names, ReadOnlySpan<char> name)
		{
			foreach (var range in names.Split(' '))
			{
				if (names[range].SequenceEqual(name))
				{
					return true;
				}
			}

			return false;
		}
	}

	private Span<char> Chars(int length)
	{
		if (_chars.Length < length)
		{
			_chars = new char[Math.Max(length, _chars.Length * 2)];
		}

		return _chars;
	}

	// An element's bytes in Held, the id it has, and where the removables inside it start in the list.
	private readonly struct Removable(int start, int end, string? id, int from, bool definition)
	{
		public int Start { get; } = start;

		public int End { get; } = end;

		public string? Id { get; } = id;

		public int From { get; } = from;

		public bool Definition { get; } = definition;
	}
}
