using System.Text;

namespace SplashTheMusical.Animations;

/// <summary>Path data of a layer's shape: an outline as path data, and path data moved into the diagram's coordinates.</summary>
internal static class PathData
{
	/// <summary>
	/// <paramref name="data"/> with <paramref name="transform"/> applied, as absolute <c>M</c>, <c>L</c>, <c>C</c>,
	/// <c>Q</c>, <c>A</c> and <c>Z</c> commands with numbers to 3 decimals, or as it is under the identity. <c>null</c> for
	/// data it does not read, and for an arc under a transform that does not keep it an arc.
	/// </summary>
	public static string? Transform(string data, Affine transform)
	{
		if (transform.IsIdentity)
		{
			return data;
		}

		var text = data.AsSpan();
		var output = new StringBuilder(data.Length + 32);
		double x = 0, y = 0, startX = 0, startY = 0, controlX = 0, controlY = 0;
		var command = '\0';
		var previous = '\0';
		var at = 0;
		Span<double> n = stackalloc double[7];
		while (true)
		{
			at = Skip(text, at);
			if (at >= text.Length)
			{
				return output.ToString();
			}

			if (char.IsAsciiLetter(text[at]))
			{
				command = text[at++];
				if (command is 'Z' or 'z')
				{
					output.Append('Z');
					(x, y) = (startX, startY);
					previous = 'Z';
					continue;
				}
			}
			else if (command is '\0' or 'Z' or 'z')
			{
				return null;
			}

			var relative = char.IsAsciiLetterLower(command);
			var (baseX, baseY) = relative ? (x, y) : (0d, 0d);
			switch (char.ToUpperInvariant(command))
			{
				case 'M':
					if (!Read(text, ref at, n[..2]))
					{
						return null;
					}

					(x, y) = (n[0] + baseX, n[1] + baseY);
					(startX, startY) = (x, y);
					Point(output, 'M', transform, x, y);
					command = relative ? 'l' : 'L';
					previous = 'M';
					break;
				case 'L':
				case 'H':
				case 'V':
					var upper = char.ToUpperInvariant(command);
					if (!Read(text, ref at, n[..(upper == 'L' ? 2 : 1)]))
					{
						return null;
					}

					(x, y) = upper switch
					{
						'L' => (n[0] + baseX, n[1] + baseY),
						'H' => (n[0] + baseX, y),
						_ => (x, n[0] + (relative ? y : 0)),
					};
					Point(output, 'L', transform, x, y);
					previous = 'L';
					break;
				case 'C':
				case 'S':
					var smooth = char.ToUpperInvariant(command) == 'S';
					if (!Read(text, ref at, n[..(smooth ? 4 : 6)]))
					{
						return null;
					}

					double x1, y1;
					if (smooth)
					{
						(x1, y1) = previous is 'C' ? ((2 * x) - controlX, (2 * y) - controlY) : (x, y);
						n[..4].CopyTo(n[2..]);
					}
					else
					{
						(x1, y1) = (n[0] + baseX, n[1] + baseY);
					}

					(controlX, controlY) = (n[2] + baseX, n[3] + baseY);
					(x, y) = (n[4] + baseX, n[5] + baseY);
					Point(output, 'C', transform, x1, y1);
					Point(output, ',', transform, controlX, controlY);
					Point(output, ',', transform, x, y);
					previous = 'C';
					break;
				case 'Q':
				case 'T':
					var quadratic = char.ToUpperInvariant(command) == 'T';
					if (!Read(text, ref at, n[..(quadratic ? 2 : 4)]))
					{
						return null;
					}

					if (quadratic)
					{
						(controlX, controlY) = previous is 'Q' ? ((2 * x) - controlX, (2 * y) - controlY) : (x, y);
						(x, y) = (n[0] + baseX, n[1] + baseY);
					}
					else
					{
						(controlX, controlY) = (n[0] + baseX, n[1] + baseY);
						(x, y) = (n[2] + baseX, n[3] + baseY);
					}

					Point(output, 'Q', transform, controlX, controlY);
					Point(output, ',', transform, x, y);
					previous = 'Q';
					break;
				case 'A':
					if (!transform.IsSimilarity || !ReadArc(text, ref at, n))
					{
						return null;
					}

					var scale = Math.Sqrt(Math.Abs(transform.Determinant));
					var rotation = n[2] + (Math.Atan2(transform.B, transform.A) * 180 / Math.PI);
					var sweep = transform.Determinant < 0 ? 1 - n[4] : n[4];
					(x, y) = (n[5] + baseX, n[6] + baseY);
					output.Append('A');
					Number(output, Math.Abs(n[0]) * scale);
					output.Append(',');
					Number(output, Math.Abs(n[1]) * scale);
					output.Append(',');
					Number(output, rotation);
					output.Append(',').Append(n[3] == 0 ? '0' : '1').Append(',').Append(sweep == 0 ? '0' : '1');
					Point(output, ',', transform, x, y);
					previous = 'A';
					break;
				default:
					return null;
			}
		}
	}

	/// <summary>
	/// The outline of a <c>path</c>, <c>line</c>, <c>rect</c>, <c>circle</c>, <c>ellipse</c>, <c>polygon</c> or
	/// <c>polyline</c> as path data in its own coordinates, from its attributes, or <c>null</c>.
	/// </summary>
	public static string? Outline(string name, Func<string, string?> attribute)
	{
		switch (name)
		{
			case "path":
				return attribute("d") is { Length: > 0 } d ? d : null;
			case "line":
				{
					var output = new StringBuilder();
					Pair(output, 'M', Coordinate(attribute, "x1"), Coordinate(attribute, "y1"));
					Pair(output, 'L', Coordinate(attribute, "x2"), Coordinate(attribute, "y2"));
					return output.ToString();
				}

			case "rect":
				return Rect(attribute);
			case "circle":
				{
					var r = Coordinate(attribute, "r");
					return Ellipse(Coordinate(attribute, "cx"), Coordinate(attribute, "cy"), r, r);
				}

			case "ellipse":
				return Ellipse(Coordinate(attribute, "cx"), Coordinate(attribute, "cy"), Coordinate(attribute, "rx"), Coordinate(attribute, "ry"));
			case "polygon":
			case "polyline":
				{
					var points = attribute("points").AsSpan();
					var output = new StringBuilder();
					var at = 0;
					var first = true;
					Span<double> pair = stackalloc double[2];
					while (Skip(points, at) < points.Length)
					{
						if (!Read(points, ref at, pair))
						{
							return null;
						}

						Pair(output, first ? 'M' : 'L', pair[0], pair[1]);
						first = false;
					}

					if (first)
					{
						return null;
					}

					return name == "polygon" ? output.Append('Z').ToString() : output.ToString();
				}

			default:
				return null;
		}
	}

	private static string? Rect(Func<string, string?> attribute)
	{
		var (x, y) = (Coordinate(attribute, "x"), Coordinate(attribute, "y"));
		var (width, height) = (Coordinate(attribute, "width"), Coordinate(attribute, "height"));
		if (!(width > 0) || !(height > 0))
		{
			return null;
		}

		var rx = attribute("rx") is null ? double.NaN : Coordinate(attribute, "rx");
		var ry = attribute("ry") is null ? double.NaN : Coordinate(attribute, "ry");
		rx = double.IsNaN(rx) ? (double.IsNaN(ry) ? 0 : ry) : rx;
		ry = double.IsNaN(ry) ? rx : ry;
		rx = Math.Min(Math.Max(rx, 0), width / 2);
		ry = Math.Min(Math.Max(ry, 0), height / 2);
		var output = new StringBuilder();
		if (rx == 0 || ry == 0)
		{
			Pair(output, 'M', x, y);
			Single(output, 'H', x + width);
			Single(output, 'V', y + height);
			Single(output, 'H', x);
			return output.Append('Z').ToString();
		}

		Pair(output, 'M', x + rx, y);
		Single(output, 'H', x + width - rx);
		Arc(output, rx, ry, x + width, y + ry);
		Single(output, 'V', y + height - ry);
		Arc(output, rx, ry, x + width - rx, y + height);
		Single(output, 'H', x + rx);
		Arc(output, rx, ry, x, y + height - ry);
		Single(output, 'V', y + ry);
		Arc(output, rx, ry, x + rx, y);
		return output.Append('Z').ToString();
	}

	private static string? Ellipse(double cx, double cy, double rx, double ry)
	{
		if (!(rx > 0) || !(ry > 0))
		{
			return null;
		}

		var output = new StringBuilder();
		Pair(output, 'M', cx - rx, cy);
		Arc(output, rx, ry, cx + rx, cy);
		Arc(output, rx, ry, cx - rx, cy);
		return output.Append('Z').ToString();
	}

	private static void Arc(StringBuilder output, double rx, double ry, double x, double y)
	{
		output.Append('A');
		Number(output, rx);
		output.Append(',');
		Number(output, ry);
		output.Append(",0,0,1,");
		Number(output, x);
		output.Append(',');
		Number(output, y);
	}

	private static double Coordinate(Func<string, string?> attribute, string name)
	{
		var text = attribute(name).AsSpan().Trim();
		if (text.EndsWith("px", StringComparison.Ordinal))
		{
			text = text[..^2];
		}

		var at = 0;
		return Affine.TryNumber(text, ref at, out var value) && at == text.Length ? value : 0;
	}

	private static void Point(StringBuilder output, char command, Affine transform, double x, double y)
	{
		var (px, py) = transform.Apply(x, y);
		Pair(output, command, px, py);
	}

	private static void Pair(StringBuilder output, char command, double x, double y)
	{
		output.Append(command);
		Number(output, x);
		output.Append(',');
		Number(output, y);
	}

	private static void Single(StringBuilder output, char command, double value)
	{
		output.Append(command);
		Number(output, value);
	}

	/// <summary>Appends <paramref name="value"/> to 3 decimals, as d3-path writes an edge's numbers.</summary>
	public static void Number(StringBuilder output, double value)
	{
		Span<char> buffer = stackalloc char[JsNumber.MaxLength];
		var rounded = Math.Round(value, 3, MidpointRounding.AwayFromZero);
		output.Append(buffer[..JsNumber.Format(rounded == 0 ? 0 : rounded, buffer)]);
	}

	private static bool Read(ReadOnlySpan<char> text, ref int at, Span<double> numbers)
	{
		for (var i = 0; i < numbers.Length; i++)
		{
			at = Skip(text, at);
			if (!Affine.TryNumber(text, ref at, out numbers[i]))
			{
				return false;
			}
		}

		return true;
	}

	// An arc's two flags are single digits, which compact path data writes without a separator.
	private static bool ReadArc(ReadOnlySpan<char> text, ref int at, Span<double> numbers)
	{
		if (!Read(text, ref at, numbers[..3]))
		{
			return false;
		}

		for (var i = 3; i < 5; i++)
		{
			at = Skip(text, at);
			if (at >= text.Length || text[at] is not ('0' or '1'))
			{
				return false;
			}

			numbers[i] = text[at++] - '0';
		}

		return Read(text, ref at, numbers[5..7]);
	}

	private static int Skip(ReadOnlySpan<char> text, int at)
	{
		while (at < text.Length && (char.IsWhiteSpace(text[at]) || text[at] == ','))
		{
			at++;
		}

		return at;
	}
}
