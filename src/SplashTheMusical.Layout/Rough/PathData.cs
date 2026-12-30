using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Layout.Rough.Fill;

namespace SplashTheMusical.Layout.Rough;

/// <summary>path-data-parser's segment: a command letter and its numbers.</summary>
internal readonly struct PathSegment(char key, double[] data)
{
	public char Key { get; } = key;

	public double[] Data { get; } = data;
}

/// <summary>
/// path-data-parser 0.1.0, which roughjs 4.6.6 reads an SVG path's <c>d</c> with: <c>parsePath</c>, <c>absolutize</c>,
/// and <c>normalize</c>, which leaves only <c>M</c>, <c>L</c>, <c>C</c> and <c>Z</c> and turns each arc into cubic curves
/// of at most 120 degrees. The tokenizer reads the text in one pass, as its regular expressions do.
/// </summary>
internal static class PathData
{
	private const string Commands = "aAcChHlLmMqQsStTvVzZ";

	/// <summary>
	/// <c>parsePath</c>. It throws <see cref="RoughPathException"/> where path-data-parser throws, where it reads a property
	/// of the missing token of a text it cannot tokenize, and where it loops for ever on a number after <c>Z</c>.
	/// </summary>
	public static List<PathSegment> Parse(string d)
	{
		var segments = new List<PathSegment>();
		var tokens = Tokenize(d) ?? throw new RoughPathException("roughjs cannot read the path data: it holds a character path-data-parser does not tokenize.");
		var mode = '\0';
		var index = 0;
		var token = tokens[index];
		while (!token.IsEnd)
		{
			int paramsCount;
			if (mode == '\0')
			{
				if (token.Command is 'M' or 'm')
				{
					index++;
					paramsCount = 2;
					mode = token.Command;
				}
				else
				{
					return Parse("M0,0" + d);
				}
			}
			else if (token.IsNumber)
			{
				paramsCount = ParamsCount(mode);
				if (paramsCount == 0)
				{
					throw new RoughPathException($"path-data-parser never ends on the number after '{mode}'.");
				}
			}
			else
			{
				index++;
				mode = token.Command;
				paramsCount = ParamsCount(mode);
			}

			if (index + paramsCount >= tokens.Count)
			{
				throw new RoughPathException("Path data ended short");
			}

			var data = new double[paramsCount];
			for (var i = 0; i < paramsCount; i++)
			{
				var numberToken = tokens[index + i];
				if (!numberToken.IsNumber)
				{
					throw new RoughPathException($"Param not a number: {mode},{numberToken.Text}");
				}

				data[i] = numberToken.Number;
			}

			segments.Add(new PathSegment(mode, data));
			index += paramsCount;
			token = tokens[index];
			if (mode == 'M')
			{
				mode = 'L';
			}

			if (mode == 'm')
			{
				mode = 'l';
			}
		}

		return segments;
	}

	/// <summary><c>absolutize</c>: every relative command as its absolute one, and <c>z</c> as <c>Z</c>.</summary>
	public static List<PathSegment> Absolutize(List<PathSegment> segments)
	{
		double cx = 0, cy = 0, subx = 0, suby = 0;
		var output = new List<PathSegment>(segments.Count);
		foreach (var segment in segments)
		{
			var key = segment.Key;
			var data = segment.Data;
			switch (key)
			{
				case 'M':
					output.Add(new('M', (double[])data.Clone()));
					(cx, cy) = (data[0], data[1]);
					(subx, suby) = (data[0], data[1]);
					break;
				case 'm':
					cx += data[0];
					cy += data[1];
					output.Add(new('M', [cx, cy]));
					subx = cx;
					suby = cy;
					break;
				case 'L':
					output.Add(new('L', (double[])data.Clone()));
					(cx, cy) = (data[0], data[1]);
					break;
				case 'l':
					cx += data[0];
					cy += data[1];
					output.Add(new('L', [cx, cy]));
					break;
				case 'C':
					output.Add(new('C', (double[])data.Clone()));
					cx = data[4];
					cy = data[5];
					break;
				case 'c':
					{
						var newData = Relative(data, cx, cy);
						output.Add(new('C', newData));
						cx = newData[4];
						cy = newData[5];
						break;
					}
				case 'Q':
					output.Add(new('Q', (double[])data.Clone()));
					cx = data[2];
					cy = data[3];
					break;
				case 'q':
					{
						var newData = Relative(data, cx, cy);
						output.Add(new('Q', newData));
						cx = newData[2];
						cy = newData[3];
						break;
					}
				case 'A':
					output.Add(new('A', (double[])data.Clone()));
					cx = data[5];
					cy = data[6];
					break;
				case 'a':
					cx += data[5];
					cy += data[6];
					output.Add(new('A', [data[0], data[1], data[2], data[3], data[4], cx, cy]));
					break;
				case 'H':
					output.Add(new('H', (double[])data.Clone()));
					cx = data[0];
					break;
				case 'h':
					cx += data[0];
					output.Add(new('H', [cx]));
					break;
				case 'V':
					output.Add(new('V', (double[])data.Clone()));
					cy = data[0];
					break;
				case 'v':
					cy += data[0];
					output.Add(new('V', [cy]));
					break;
				case 'S':
					output.Add(new('S', (double[])data.Clone()));
					cx = data[2];
					cy = data[3];
					break;
				case 's':
					{
						var newData = Relative(data, cx, cy);
						output.Add(new('S', newData));
						cx = newData[2];
						cy = newData[3];
						break;
					}
				case 'T':
					output.Add(new('T', (double[])data.Clone()));
					cx = data[0];
					cy = data[1];
					break;
				case 't':
					cx += data[0];
					cy += data[1];
					output.Add(new('T', [cx, cy]));
					break;
				case 'Z':
				case 'z':
					output.Add(new('Z', []));
					cx = subx;
					cy = suby;
					break;
			}
		}

		return output;
	}

	/// <summary>
	/// <c>normalize</c>: absolute segments as <c>M</c>, <c>L</c>, <c>C</c> and <c>Z</c> only. An arc's sines and cosines
	/// are Node's when <paramref name="nodeMath"/> is true and Chromium's otherwise, as <see cref="RoughOptions.NodeMath"/> says.
	/// </summary>
	public static List<PathSegment> Normalize(List<PathSegment> segments, bool nodeMath)
	{
		var output = new List<PathSegment>(segments.Count);
		var lastType = '\0';
		double cx = 0, cy = 0, subx = 0, suby = 0, lcx = 0, lcy = 0;
		foreach (var segment in segments)
		{
			var key = segment.Key;
			var data = segment.Data;
			switch (key)
			{
				case 'M':
					output.Add(new('M', (double[])data.Clone()));
					(cx, cy) = (data[0], data[1]);
					(subx, suby) = (data[0], data[1]);
					break;
				case 'C':
					output.Add(new('C', (double[])data.Clone()));
					cx = data[4];
					cy = data[5];
					lcx = data[2];
					lcy = data[3];
					break;
				case 'L':
					output.Add(new('L', (double[])data.Clone()));
					(cx, cy) = (data[0], data[1]);
					break;
				case 'H':
					cx = data[0];
					output.Add(new('L', [cx, cy]));
					break;
				case 'V':
					cy = data[0];
					output.Add(new('L', [cx, cy]));
					break;
				case 'S':
					{
						double cx1, cy1;
						if (lastType is 'C' or 'S')
						{
							cx1 = cx + (cx - lcx);
							cy1 = cy + (cy - lcy);
						}
						else
						{
							cx1 = cx;
							cy1 = cy;
						}

						output.Add(new('C', [cx1, cy1, data[0], data[1], data[2], data[3]]));
						lcx = data[0];
						lcy = data[1];
						cx = data[2];
						cy = data[3];
						break;
					}
				case 'T':
					{
						var (x, y) = (data[0], data[1]);
						double x1, y1;
						if (lastType is 'Q' or 'T')
						{
							x1 = cx + (cx - lcx);
							y1 = cy + (cy - lcy);
						}
						else
						{
							x1 = cx;
							y1 = cy;
						}

						output.Add(new('C', QuadraticAsCubic(cx, cy, x1, y1, x, y)));
						lcx = x1;
						lcy = y1;
						cx = x;
						cy = y;
						break;
					}
				case 'Q':
					{
						var (x1, y1, x, y) = (data[0], data[1], data[2], data[3]);
						output.Add(new('C', QuadraticAsCubic(cx, cy, x1, y1, x, y)));
						lcx = x1;
						lcy = y1;
						cx = x;
						cy = y;
						break;
					}
				case 'A':
					{
						var r1 = Math.Abs(data[0]);
						var r2 = Math.Abs(data[1]);
						var angle = data[2];
						var largeArcFlag = data[3];
						var sweepFlag = data[4];
						var x = data[5];
						var y = data[6];
						if (r1 == 0 || r2 == 0)
						{
							output.Add(new('C', [cx, cy, x, y, x, y]));
							cx = x;
							cy = y;
						}
						else if (cx != x || cy != y)
						{
							foreach (var curve in ArcToCubicCurves(cx, cy, x, y, r1, r2, angle, largeArcFlag, sweepFlag, nodeMath))
							{
								output.Add(new('C', curve));
							}

							cx = x;
							cy = y;
						}

						break;
					}
				case 'Z':
					output.Add(new('Z', []));
					cx = subx;
					cy = suby;
					break;
			}

			lastType = key;
		}

		return output;
	}

	private static double[] Relative(double[] data, double cx, double cy)
	{
		var newData = new double[data.Length];
		for (var i = 0; i < data.Length; i++)
		{
			newData[i] = data[i] + (i % 2 != 0 ? cy : cx);
		}

		return newData;
	}

	private static double[] QuadraticAsCubic(double cx, double cy, double x1, double y1, double x, double y) =>
	[
		cx + 2 * (x1 - cx) / 3,
		cy + 2 * (y1 - cy) / 3,
		x + 2 * (x1 - x) / 3,
		y + 2 * (y1 - y) / 3,
		x,
		y,
	];

	private static (double X, double Y) Rotate(double x, double y, double angleRad, bool nodeMath) =>
		(x * FillMath.Cos(angleRad, nodeMath) - y * FillMath.Sin(angleRad, nodeMath), x * FillMath.Sin(angleRad, nodeMath) + y * FillMath.Cos(angleRad, nodeMath));

	/// <summary>JavaScript's truth of a number: neither 0 nor NaN.</summary>
	private static bool Truthy(double value) => value != 0 && !double.IsNaN(value);

	private static List<double[]> ArcToCubicCurves(
		double x1, double y1, double x2, double y2, double r1, double r2, double angle, double largeArcFlag, double sweepFlag, bool nodeMath)
	{
		var angleRad = Math.PI * angle / 180;
		(x1, y1) = Rotate(x1, y1, -angleRad, nodeMath);
		(x2, y2) = Rotate(x2, y2, -angleRad, nodeMath);
		var x = (x1 - x2) / 2;
		var y = (y1 - y2) / 2;
		var h = x * x / (r1 * r1) + y * y / (r2 * r2);
		if (h > 1)
		{
			h = Math.Sqrt(h);
			r1 = h * r1;
			r2 = h * r2;
		}

		var sign = largeArcFlag == sweepFlag ? -1 : 1;
		var r1Pow = r1 * r1;
		var r2Pow = r2 * r2;
		var left = r1Pow * r2Pow - r1Pow * y * y - r2Pow * x * x;
		var right = r1Pow * y * y + r2Pow * x * x;
		var k = sign * Math.Sqrt(Math.Abs(left / right));
		var cx = k * r1 * y / r2 + (x1 + x2) / 2;
		var cy = k * -r2 * x / r1 + (y1 + y2) / 2;
		var f1 = JsMath.Asin(ToFixed9((y1 - cy) / r2));
		var f2 = JsMath.Asin(ToFixed9((y2 - cy) / r2));
		if (x1 < cx)
		{
			f1 = Math.PI - f1;
		}

		if (x2 < cx)
		{
			f2 = Math.PI - f2;
		}

		if (f1 < 0)
		{
			f1 = Math.PI * 2 + f1;
		}

		if (f2 < 0)
		{
			f2 = Math.PI * 2 + f2;
		}

		if (Truthy(sweepFlag) && f1 > f2)
		{
			f1 -= Math.PI * 2;
		}

		if (!Truthy(sweepFlag) && f2 > f1)
		{
			f2 -= Math.PI * 2;
		}

		var points = new List<(double X, double Y)>();
		ArcPoints(x1, y1, x2, y2, r1, r2, sweepFlag, f1, f2, cx, cy, nodeMath, points);
		var curves = new List<double[]>(points.Count / 3);
		for (var i = 0; i < points.Count; i += 3)
		{
			var a = Rotate(points[i].X, points[i].Y, angleRad, nodeMath);
			var b = Rotate(points[i + 1].X, points[i + 1].Y, angleRad, nodeMath);
			var c = Rotate(points[i + 2].X, points[i + 2].Y, angleRad, nodeMath);
			curves.Add([a.X, a.Y, b.X, b.Y, c.X, c.Y]);
		}

		return curves;
	}

	/// <summary>
	/// The part of <c>arcToCubicCurves</c> its recursive calls share: the control points and end of the arc's first
	/// curve of at most 120 degrees, then those of the rest of the arc.
	/// </summary>
	private static void ArcPoints(
		double x1, double y1, double x2, double y2, double r1, double r2, double sweepFlag, double f1, double f2, double cx, double cy,
		bool nodeMath, List<(double X, double Y)> points)
	{
		var rest = new List<(double X, double Y)>();
		var df = f2 - f1;
		if (Math.Abs(df) > Math.PI * 120 / 180)
		{
			var f2Old = f2;
			var x2Old = x2;
			var y2Old = y2;
			f2 = Truthy(sweepFlag) && f2 > f1
				? f1 + Math.PI * 120 / 180 * 1
				: f1 + Math.PI * 120 / 180 * -1;
			x2 = cx + r1 * FillMath.Cos(f2, nodeMath);
			y2 = cy + r2 * FillMath.Sin(f2, nodeMath);
			ArcPoints(x2, y2, x2Old, y2Old, r1, r2, sweepFlag, f2, f2Old, cx, cy, nodeMath, rest);
		}

		df = f2 - f1;
		var c1 = FillMath.Cos(f1, nodeMath);
		var s1 = FillMath.Sin(f1, nodeMath);
		var c2 = FillMath.Cos(f2, nodeMath);
		var s2 = FillMath.Sin(f2, nodeMath);
		var t = JsMath.Tan(df / 4);
		var hx = 4.0 / 3 * r1 * t;
		var hy = 4.0 / 3 * r2 * t;
		var m2X = x1 + hx * s1;
		var m2Y = y1 - hy * c1;
		points.Add((2 * x1 - m2X, 2 * y1 - m2Y));
		points.Add((x2 + hx * s2, y2 - hy * c2));
		points.Add((x2, y2));
		points.AddRange(rest);
	}

	/// <summary><c>parseFloat(value.toFixed(9))</c>.</summary>
	private static double ToFixed9(double value)
	{
		if (!double.IsFinite(value) || Math.Abs(value) >= 1e21)
		{
			return value;
		}

		Span<char> text = stackalloc char[JsNumber.MaxFixedLength];
		var length = JsNumber.FormatFixed(value, 9, text);
		return double.Parse(text[..length], NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private static int ParamsCount(char command) => command switch
	{
		'A' or 'a' => 7,
		'C' or 'c' => 6,
		'H' or 'h' or 'V' or 'v' => 1,
		'L' or 'l' or 'M' or 'm' or 'T' or 't' => 2,
		'Q' or 'q' or 'S' or 's' => 4,
		_ => 0,
	};

	/// <summary>The tokens of <c>tokenize</c> with the end token last, or null where it gives none.</summary>
	private static List<Token>? Tokenize(string d)
	{
		var tokens = new List<Token>();
		var i = 0;
		while (i < d.Length)
		{
			var c = d[i];
			if (c is ' ' or '\t' or '\r' or '\n' or ',')
			{
				i++;
			}
			else if (Commands.Contains(c))
			{
				tokens.Add(Token.ForCommand(c));
				i++;
			}
			else if (NumberLength(d, i) is var length and > 0)
			{
				var text = d.Substring(i, length);
				tokens.Add(Token.ForNumber(double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture), text));
				i += length;
			}
			else
			{
				return null;
			}
		}

		tokens.Add(Token.End);
		return tokens;
	}

	/// <summary>The length of the match of <c>([-+]?[0-9]+(\.[0-9]*)?|[-+]?\.[0-9]+)([eE][-+]?[0-9]+)?</c> at a position, or 0.</summary>
	private static int NumberLength(string d, int start)
	{
		var i = start;
		if (i < d.Length && d[i] is '-' or '+')
		{
			i++;
		}

		var integerDigits = Digits(d, i);
		if (integerDigits > 0)
		{
			i += integerDigits;
			if (i < d.Length && d[i] == '.')
			{
				i++;
				i += Digits(d, i);
			}
		}
		else if (i < d.Length && d[i] == '.' && Digits(d, i + 1) is var fractionDigits and > 0)
		{
			i += 1 + fractionDigits;
		}
		else
		{
			return 0;
		}

		if (i < d.Length && d[i] is 'e' or 'E')
		{
			var e = i + 1;
			if (e < d.Length && d[e] is '-' or '+')
			{
				e++;
			}

			if (Digits(d, e) is var exponentDigits and > 0)
			{
				i = e + exponentDigits;
			}
		}

		return i - start;
	}

	private static int Digits(string d, int start)
	{
		var i = start;
		while (i < d.Length && char.IsAsciiDigit(d[i]))
		{
			i++;
		}

		return i - start;
	}

	private readonly struct Token(int kind, char command, double number, string text)
	{
		public int Kind { get; } = kind;

		public char Command { get; } = command;

		public double Number { get; } = number;

		public string Text { get; } = text;

		public static readonly Token End = new(2, '\0', 0, "");

		public bool IsNumber => Kind == 1;

		public bool IsEnd => Kind == 2;

		public static Token ForCommand(char command) => new(0, command, 0, command.ToString());

		public static Token ForNumber(double number, string text) => new(1, '\0', number, text);
	}
}
