using System.Globalization;
using InauguralSwim;

namespace SplashTheMusical.Animations;

/// <summary>
/// An SVG transform as the matrix <c>[A C E; B D F; 0 0 1]</c>, which takes (x, y) to (Ax + Cy + E, Bx + Dy + F).
/// </summary>
internal readonly struct Affine(double a, double b, double c, double d, double e, double f)
{
	public double A { get; } = a;

	public double B { get; } = b;

	public double C { get; } = c;

	public double D { get; } = d;

	public double E { get; } = e;

	public double F { get; } = f;

	public static Affine Identity { get; } = new(1, 0, 0, 1, 0, 0);

	public bool IsIdentity => A == 1 && B == 0 && C == 0 && D == 1 && E == 0 && F == 0;

	/// <summary>Whether the transform keeps angles and scales both axes alike, so an arc stays an arc.</summary>
	public bool IsSimilarity => Math.Abs(A - D) < 1e-9 && Math.Abs(B + C) < 1e-9;

	public double Determinant => (A * D) - (B * C);

	public static Affine Translate(double x, double y) => new(1, 0, 0, 1, x, y);

	public static Affine Scale(double x, double y) => new(x, 0, 0, y, 0, 0);

	/// <summary><paramref name="first"/> applied after this transform: <c>this · first</c>, as a nested element's transform follows its parent's.</summary>
	public Affine Then(Affine first) => new(
		(A * first.A) + (C * first.B),
		(B * first.A) + (D * first.B),
		(A * first.C) + (C * first.D),
		(B * first.C) + (D * first.D),
		(A * first.E) + (C * first.F) + E,
		(B * first.E) + (D * first.F) + F);

	public (double X, double Y) Apply(double x, double y) => ((A * x) + (C * y) + E, (B * x) + (D * y) + F);

	/// <summary>The inverse, or the identity for a transform that has none.</summary>
	public Affine Invert()
	{
		var det = Determinant;
		if (det == 0 || !double.IsFinite(det))
		{
			return Identity;
		}

		return new(D / det, -B / det, -C / det, A / det, ((C * F) - (D * E)) / det, ((B * E) - (A * F)) / det);
	}

	/// <summary>
	/// The transform list of an SVG <c>transform</c> attribute, of <c>matrix</c>, <c>translate</c>, <c>scale</c>,
	/// <c>rotate</c>, <c>skewX</c> and <c>skewY</c>, or <c>null</c> for a value it does not read.
	/// </summary>
	public static Affine? Parse(ReadOnlySpan<char> text)
	{
		var result = Identity;
		Span<double> numbers = stackalloc double[6];
		var at = 0;
		while (true)
		{
			at = SkipSeparators(text, at);
			if (at >= text.Length)
			{
				return result;
			}

			var nameStart = at;
			while (at < text.Length && char.IsAsciiLetter(text[at]))
			{
				at++;
			}

			var name = text[nameStart..at];
			while (at < text.Length && char.IsWhiteSpace(text[at]))
			{
				at++;
			}

			if (name.IsEmpty || at >= text.Length || text[at] != '(')
			{
				return null;
			}

			var close = text[at..].IndexOf(')');
			if (close < 0)
			{
				return null;
			}

			var arguments = text[(at + 1)..(at + close)];
			at += close + 1;
			var count = 0;
			var position = 0;
			while (true)
			{
				position = SkipSeparators(arguments, position);
				if (position >= arguments.Length)
				{
					break;
				}

				if (count == numbers.Length || !TryNumber(arguments, ref position, out numbers[count]))
				{
					return null;
				}

				count++;
			}

			var kind = name switch
			{
				"matrix" => Kind.Matrix,
				"translate" => Kind.Translate,
				"scale" => Kind.Scale,
				"rotate" => Kind.Rotate,
				"skewX" => Kind.SkewX,
				"skewY" => Kind.SkewY,
				_ => Kind.None,
			};
			Affine? next = kind switch
			{
				Kind.Matrix when count == 6 => new Affine(numbers[0], numbers[1], numbers[2], numbers[3], numbers[4], numbers[5]),
				Kind.Translate when count == 1 => Translate(numbers[0], 0),
				Kind.Translate when count == 2 => Translate(numbers[0], numbers[1]),
				Kind.Scale when count == 1 => Scale(numbers[0], numbers[0]),
				Kind.Scale when count == 2 => Scale(numbers[0], numbers[1]),
				Kind.Rotate when count == 1 => Rotation(numbers[0]),
				Kind.Rotate when count == 3 => Translate(numbers[1], numbers[2]).Then(Rotation(numbers[0])).Then(Translate(-numbers[1], -numbers[2])),
				Kind.SkewX when count == 1 => new Affine(1, 0, JsMath.Tan(numbers[0] * Math.PI / 180), 1, 0, 0),
				Kind.SkewY when count == 1 => new Affine(1, JsMath.Tan(numbers[0] * Math.PI / 180), 0, 1, 0, 0),
				_ => null,
			};
			if (next is not { } transform)
			{
				return null;
			}

			result = result.Then(transform);
		}
	}

	private enum Kind
	{
		None,
		Matrix,
		Translate,
		Scale,
		Rotate,
		SkewX,
		SkewY,
	}

	private static Affine Rotation(double degrees)
	{
		var radians = degrees * Math.PI / 180;
		var (sin, cos) = (JsMath.Sin(radians), JsMath.Cos(radians));
		return new(cos, sin, -sin, cos, 0, 0);
	}

	private static int SkipSeparators(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && (char.IsWhiteSpace(text[at]) || text[at] == ','))
		{
			at++;
		}

		return at;
	}

	/// <summary>Reads the number at <paramref name="at"/> of SVG's number grammar, which ends where a second sign or point starts the next.</summary>
	internal static bool TryNumber(ReadOnlySpan<char> text, ref int at, out double value)
	{
		var start = at;
		if (at < text.Length && text[at] is '+' or '-')
		{
			at++;
		}

		var digits = false;
		while (at < text.Length && char.IsAsciiDigit(text[at]))
		{
			at++;
			digits = true;
		}

		if (at < text.Length && text[at] == '.')
		{
			at++;
			while (at < text.Length && char.IsAsciiDigit(text[at]))
			{
				at++;
				digits = true;
			}
		}

		if (digits && at < text.Length && text[at] is 'e' or 'E')
		{
			var exponent = at + 1;
			if (exponent < text.Length && text[exponent] is '+' or '-')
			{
				exponent++;
			}

			if (exponent < text.Length && char.IsAsciiDigit(text[exponent]))
			{
				at = exponent;
				while (at < text.Length && char.IsAsciiDigit(text[at]))
				{
					at++;
				}
			}
		}

		value = 0;
		return digits && double.TryParse(text[start..at], NumberStyles.Float, CultureInfo.InvariantCulture, out value) && double.IsFinite(value);
	}
}
