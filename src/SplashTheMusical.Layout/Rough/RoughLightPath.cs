using System.Globalization;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// The <c>d</c> of one op set in STM's light drawing, which <see cref="RoughOptions.Light"/> asks for. It is STM's own
/// writer and not a port of roughjs's <c>opsToPath</c>: each number is rounded to 2 decimals, each command is written
/// relative to the current point where that is shorter, and the curves of a pattern fill other than <c>dots</c> are
/// written as straight lines from their moves to their ends. Such a line starts at whichever of its ends is nearer the
/// current point, so the move to it is short.
/// </summary>
/// <remarks>
/// The current point is kept in rounded hundredths, so a relative command ends where its absolute form would, and the
/// rounding does not add up along a path. A number that is not finite, or too large to round in hundredths, is written
/// in full in an absolute command, and the command after it is absolute too.
/// </remarks>
internal static class RoughLightPath
{
	/// <summary>The characters to make room for per op before the first try. A curve of six short numbers fits.</summary>
	public const int CharsPerOp = 40;

	/// <summary>The fewest characters a stroke of a fill writes, <c>m0 0l0 0</c>: a move and a line.</summary>
	public const int MinCharsPerStroke = 8;

	// The characters of one command: a letter, six numbers of up to JsNumber.MaxLength and their separators.
	private const int CommandLength = 1 + (6 * (JsNumber.MaxLength + 1));

	// Larger than this, a number's hundredths would not fit a long exactly.
	private const double MaxRounded = 1e13;

	/// <summary>Whether <paramref name="drawing"/>'s curves are written as straight lines: those of a pattern fill other than <c>dots</c>.</summary>
	public static bool Straight(RoughDrawable drawable, RoughOpSet drawing) =>
		drawing.Type == RoughOpSetType.FillSketch && drawable.Options.FillStyle != "dots";

	/// <summary>The text of <see cref="TryFormat"/> as a string.</summary>
	public static string Format(RoughOpSet drawing, bool straight)
	{
		var buffer = new char[Math.Max(64, drawing.Ops.Count * CharsPerOp)];
		int written;
		while (!TryFormat(drawing, straight, buffer, LayoutCheck.None, RoughStrokeBudget.None, out written))
		{
			buffer = new char[buffer.Length * 2];
		}

		return new string(buffer, 0, written);
	}

	/// <summary>Writes the path of <paramref name="drawing"/> to <paramref name="destination"/>, or returns false when it does not fit.</summary>
	/// <param name="straight">Whether each curve is written as a line to its end, as <see cref="Straight"/> gives.</param>
	/// <param name="check">Ticked once per op.</param>
	/// <param name="budget">Reads the path's length before each op.</param>
	public static bool TryFormat(RoughOpSet drawing, bool straight, Span<char> destination, LayoutCheck check, RoughStrokeBudget budget, out int written)
	{
		Span<char> absolute = stackalloc char[CommandLength];
		Span<char> relative = stackalloc char[CommandLength];
		Span<long> numbers = stackalloc long[6];
		var state = new PathState();
		var ops = drawing.Ops;
		for (var i = 0; i < ops.Count; i++)
		{
			check.Tick();
			budget.Path(state.Length);
			var item = ops[i];
			if (straight && item.Kind == RoughOpKind.Move && i + 1 < ops.Count && ops[i + 1].Kind == RoughOpKind.BCurveTo && state.Known
				&& Nearer(ops[i + 1], item, state))
			{
				check.Tick();
				var end = ops[++i];
				if (!Write(RoughOp.Move(end.X, end.Y), false, destination, ref state, absolute, relative, numbers)
					|| !Write(RoughOp.LineTo(item.X, item.Y), false, destination, ref state, absolute, relative, numbers))
				{
					written = state.Length;
					return false;
				}

				continue;
			}

			if (!Write(item, item.Kind == RoughOpKind.BCurveTo && !straight, destination, ref state, absolute, relative, numbers))
			{
				written = state.Length;
				return false;
			}
		}

		written = state.Length;
		return true;
	}

	/// <summary>Whether a fill line's end is nearer the current point than its start, so the line is written from its end.</summary>
	private static bool Nearer(RoughOp end, RoughOp start, PathState state)
	{
		var x = state.X / 100.0;
		var y = state.Y / 100.0;
		return ((end.X - x) * (end.X - x)) + ((end.Y - y) * (end.Y - y)) < ((start.X - x) * (start.X - x)) + ((start.Y - y) * (start.Y - y));
	}

	/// <summary>Writes one op as a command, relative where that is shorter, or returns false when it does not fit.</summary>
	private static bool Write(RoughOp item, bool curve, Span<char> destination, ref PathState state, Span<char> absolute, Span<char> relative, Span<long> numbers)
	{
		var count = curve ? 6 : 2;
		var letter = item.Kind switch
		{
			RoughOpKind.Move => 'M',
			_ when curve => 'C',
			_ => 'L',
		};

		var rounded = curve
			? Hundredths(item.X1, out numbers[0]) & Hundredths(item.Y1, out numbers[1]) & Hundredths(item.X2, out numbers[2])
				& Hundredths(item.Y2, out numbers[3]) & Hundredths(item.X, out numbers[4]) & Hundredths(item.Y, out numbers[5])
			: Hundredths(item.X, out numbers[0]) & Hundredths(item.Y, out numbers[1]);
		scoped ReadOnlySpan<char> command;
		if (!rounded)
		{
			command = absolute[..Unrounded(item, curve, letter, absolute)];
			state.Known = false;
		}
		else
		{
			var absoluteLength = Command(letter, numbers[..count], 0, 0, absolute);
			command = absolute[..absoluteLength];
			if (state.Known)
			{
				var relativeLength = Command(char.ToLowerInvariant(letter), numbers[..count], state.X, state.Y, relative);
				if (relativeLength < absoluteLength)
				{
					command = relative[..relativeLength];
				}
			}

			state.X = numbers[count - 2];
			state.Y = numbers[count - 1];
			state.Known = true;
		}

		if (!command.TryCopyTo(destination[state.Length..]))
		{
			return false;
		}

		state.Length += command.Length;
		return true;
	}

	/// <summary>The characters written, and the current point in rounded hundredths once a command has set it.</summary>
	private struct PathState
	{
		public int Length;
		public bool Known;
		public long X;
		public long Y;
	}

	/// <summary>The value in hundredths, rounded half away from zero, or false when it is not finite or too large.</summary>
	private static bool Hundredths(double value, out long hundredths)
	{
		if (!double.IsFinite(value) || Math.Abs(value) >= MaxRounded)
		{
			hundredths = 0;
			return false;
		}

		hundredths = (long)Math.Round(value * 100, MidpointRounding.AwayFromZero);
		return true;
	}

	/// <summary>A command of numbers in hundredths, each pair less <paramref name="x"/> and <paramref name="y"/>.</summary>
	private static int Command(char letter, ReadOnlySpan<long> numbers, long x, long y, Span<char> text)
	{
		text[0] = letter;
		var length = 1;
		for (var i = 0; i < numbers.Length; i++)
		{
			var value = numbers[i] - (i % 2 == 0 ? x : y);
			if (i > 0 && value >= 0)
			{
				text[length++] = ' ';
			}

			length += Number(value, text[length..]);
		}

		return length;
	}

	/// <summary>A number of hundredths, such as <c>-12.5</c> for -1250, without trailing zeros.</summary>
	private static int Number(long hundredths, Span<char> text)
	{
		var length = 0;
		if (hundredths < 0)
		{
			text[length++] = '-';
			hundredths = -hundredths;
		}

		var whole = hundredths / 100;
		var fraction = (int)(hundredths % 100);
		whole.TryFormat(text[length..], out var digits, default, CultureInfo.InvariantCulture);
		length += digits;
		if (fraction != 0)
		{
			text[length++] = '.';
			text[length++] = (char)('0' + (fraction / 10));
			if (fraction % 10 != 0)
			{
				text[length++] = (char)('0' + (fraction % 10));
			}
		}

		return length;
	}

	/// <summary>An absolute command of the op's numbers in full, for an op with a number <see cref="Hundredths"/> does not round.</summary>
	private static int Unrounded(RoughOp item, bool curve, char letter, Span<char> text)
	{
		text[0] = letter;
		var length = 1;
		var count = curve ? 6 : 2;
		for (var i = 0; i < count; i++)
		{
			var value = curve ? item[i] : item[i + (item.Kind == RoughOpKind.BCurveTo ? 4 : 0)];
			if (i > 0)
			{
				text[length++] = ' ';
			}

			length += JsNumber.Format(value, text[length..]);
		}

		return length;
	}
}
