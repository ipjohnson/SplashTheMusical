using System.Globalization;
using System.Runtime.CompilerServices;

namespace SplashTheMusical.Rendering;

/// <summary>
/// An attribute value written as an interpolated string, such as <c>$"translate({x}, {y})"</c>, into the buffer of the
/// <see cref="SvgWriter"/> that writes it, so no string is made. A <see cref="double"/> is written as JavaScript's
/// <c>String</c> writes it, as <see cref="JsNumber"/> does, and an <see cref="int"/> in the invariant culture.
/// </summary>
[InterpolatedStringHandler]
internal ref struct SvgValueHandler
{
	private readonly SvgWriter _writer;
	private int _length;

	public SvgValueHandler(int literalLength, int formattedCount, SvgWriter writer)
	{
		_writer = writer;
		_length = 0;
		writer.ValueBuffer(literalLength + (formattedCount * 16));
	}

	/// <summary>The value written so far, in the writer's buffer.</summary>
	public readonly ReadOnlySpan<char> Text => _writer.ValueChars.AsSpan(0, _length);

	public void AppendLiteral(string text) => AppendFormatted(text.AsSpan());

	public void AppendFormatted(ReadOnlySpan<char> text)
	{
		text.CopyTo(Room(text.Length));
		_length += text.Length;
	}

	public void AppendFormatted(string? text) => AppendFormatted(text.AsSpan());

	public void AppendFormatted(char c)
	{
		Room(1)[0] = c;
		_length++;
	}

	public void AppendFormatted(double value) => _length += JsNumber.Format(value, Room(JsNumber.MaxLength));

	public void AppendFormatted(int value)
	{
		value.TryFormat(Room(11), out var written, default, CultureInfo.InvariantCulture);
		_length += written;
	}

	private readonly Span<char> Room(int count) => _writer.ValueBuffer(_length + count).AsSpan(_length);
}
