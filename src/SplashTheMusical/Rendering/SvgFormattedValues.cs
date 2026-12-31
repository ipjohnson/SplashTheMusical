namespace SplashTheMusical.Rendering;

/// <summary>
/// An attribute value <see cref="SvgWriter"/> formats into its own buffer, so a value of numbers is written without a
/// string. Numbers are written as JavaScript's <c>String</c> writes them.
/// </summary>
internal interface ISvgValue
{
	/// <summary>Writes the value to <paramref name="destination"/>, or returns false when it does not fit.</summary>
	bool TryFormat(Span<char> destination, out int written);
}

/// <summary><c>translate(x, y)</c>, with <see cref="Separator"/> between the numbers.</summary>
internal readonly struct SvgTranslate(double x, double y, string separator = ", ") : ISvgValue
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public string Separator { get; } = separator;

	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		text.Append("translate(");
		text.Append(X);
		text.Append(Separator);
		text.Append(Y);
		text.Append(")");
		written = text.Length;
		return !text.Overflowed;
	}
}

/// <summary>A polygon's or polyline's <c>points</c>: <c>x,y</c> for each point, separated by a space.</summary>
internal readonly struct SvgPoints(IReadOnlyList<Shapes.ShapePoint> points) : ISvgValue
{
	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		for (var i = 0; i < points.Count; i++)
		{
			if (i > 0)
			{
				text.Append(" ");
			}

			text.Append(points[i].X);
			text.Append(",");
			text.Append(points[i].Y);
		}

		written = text.Length;
		return !text.Overflowed;
	}
}

/// <summary>Writes text and numbers to a span, and records whether they did not fit.</summary>
internal ref struct SvgText(Span<char> destination)
{
	private readonly Span<char> _destination = destination;

	public int Length { get; private set; }

	public bool Overflowed { get; private set; }

	public void Append(ReadOnlySpan<char> text)
	{
		if (Overflowed || !text.TryCopyTo(_destination[Length..]))
		{
			Overflowed = true;
			return;
		}

		Length += text.Length;
	}

	public void Append(double value)
	{
		if (Overflowed || _destination.Length - Length < JsNumber.MaxLength)
		{
			Overflowed = true;
			return;
		}

		Length += JsNumber.Format(value, _destination[Length..]);
	}

	/// <summary>Drops the trailing <paramref name="character"/>s written.</summary>
	public void TrimEnd(char character)
	{
		while (!Overflowed && Length > 0 && _destination[Length - 1] == character)
		{
			Length--;
		}
	}

	/// <summary>The value as a string, for a caller that needs one.</summary>
	public static string Format<T>(T value)
		where T : ISvgValue
	{
		var buffer = new char[256];
		int written;
		while (!value.TryFormat(buffer, out written))
		{
			buffer = new char[buffer.Length * 2];
		}

		return new string(buffer, 0, written);
	}
}
