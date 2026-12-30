using System.Globalization;
using System.Text.Json;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Layout.Venn;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The cases of the files in Fixtures/Rough, which tools/oracle/rough-fixture.mjs writes from roughjs 4.6.6's own
/// generator, and their differences from the port's drawables.
/// </summary>
internal static class RoughFixture
{
	private const double Tolerance = 0.01;

	public static string[] Lines(string file) => File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Rough", file));

	/// <summary>The differences of each case's drawable, drawn with <c>Math.random</c> as mulberry32 from seed 1, from roughjs's.</summary>
	public static List<string> Problems(string[] lines)
	{
		var problems = new List<string>();
		foreach (var c in Cases(lines))
		{
			var options = new RoughOptions(c.Options) { Unseeded = new Mulberry32(1).Next };
			if (c.Error is { } error)
			{
				try
				{
					c.Draw(options);
					problems.Add($"{c.Name}: roughjs throws '{error}', the port draws");
				}
				catch (RoughPathException)
				{
				}

				continue;
			}

			problems.AddRange(Differences(c, c.Draw(options)));
		}

		return problems;
	}

	public static List<Case> Cases(string[] lines)
	{
		var cases = new List<Case>();
		Case? current = null;
		foreach (var line in lines.Where(l => !l.StartsWith('#')))
		{
			var space = line.IndexOf(' ', StringComparison.Ordinal);
			var (kind, rest) = space < 0 ? (line, "") : (line[..space], line[(space + 1)..]);
			var fields = rest.Length == 0 ? [] : rest.Split(' ');
			switch (kind)
			{
				case "case":
					current = new Case(fields[0], fields[1]);
					cases.Add(current);
					break;
				case "options":
					current!.Options = new RoughOptions
					{
						MaxRandomnessOffset = Number(fields[0]),
						Roughness = Number(fields[1]),
						Bowing = Number(fields[2]),
						CurveFitting = Number(fields[3]),
						CurveTightness = Number(fields[4]),
						CurveStepCount = Number(fields[5]),
						Seed = int.Parse(fields[6], CultureInfo.InvariantCulture),
						DisableMultiStroke = fields[7] == "1",
						PreserveVertices = fields[8] == "1",
						Fill = fields[9] == "-" ? null : fields[9],
						FillStyle = fields[10],
						Stroke = fields[11],
						Simplification = fields[12] == "-" ? 0 : Number(fields[12]),
					};
					break;
				case "args":
					current!.Args = [.. fields.Select(Number)];
					break;
				case "points":
					current!.Points.Add(Points(fields));
					break;
				case "d":
					current!.D = JsonSerializer.Deserialize<string>(rest);
					break;
				case "flat":
					current!.Flat.Add(Points(fields));
					break;
				case "error":
					current!.Error = rest;
					break;
				case "set":
					current!.Sets.Add((rest switch
					{
						"path" => RoughOpSetType.Path,
						"fillPath" => RoughOpSetType.FillPath,
						_ => throw new FormatException(line),
					}, []));
					break;
				case "op":
					var opKind = fields[0] switch
					{
						"move" => RoughOpKind.Move,
						"bcurveTo" => RoughOpKind.BCurveTo,
						"lineTo" => RoughOpKind.LineTo,
						_ => throw new FormatException(line),
					};
					current!.Sets[^1].Ops.Add((opKind, [.. fields.Skip(1).Select(Number)]));
					break;
				case "seed":
					current!.EndSeed = int.Parse(rest, CultureInfo.InvariantCulture);
					break;
				default:
					throw new FormatException(line);
			}
		}

		return cases;

		static RoughPoint[] Points(string[] fields)
		{
			var numbers = fields.Select(Number).ToArray();
			return [.. Enumerable.Range(0, numbers.Length / 2).Select(i => new RoughPoint(numbers[2 * i], numbers[2 * i + 1]))];
		}
	}

	/// <summary>The differences of the points of each set from roughjs's, as a list of problems.</summary>
	public static List<string> PointDifferences(string name, IReadOnlyList<IReadOnlyList<RoughPoint>> expected, IReadOnlyList<IReadOnlyList<RoughPoint>> actual)
	{
		var problems = new List<string>();
		if (expected.Count != actual.Count)
		{
			problems.Add($"{name}: roughjs gives {expected.Count} sets of points, the port {actual.Count}");
			return problems;
		}

		for (var s = 0; s < expected.Count; s++)
		{
			if (expected[s].Count != actual[s].Count)
			{
				problems.Add($"{name}: set {s} has {expected[s].Count} points in roughjs, {actual[s].Count} in the port");
				continue;
			}

			for (var i = 0; i < expected[s].Count; i++)
			{
				var (e, a) = (expected[s][i], actual[s][i]);
				if (!(Math.Abs(e.X - a.X) <= Tolerance && Math.Abs(e.Y - a.Y) <= Tolerance))
				{
					problems.Add($"{name}: set {s} point {i}: roughjs {e.X} {e.Y}, the port {a.X} {a.Y}");
				}
			}
		}

		return problems;
	}

	private static List<string> Differences(Case c, RoughDrawable drawable)
	{
		var problems = new List<string>();
		if (drawable.Sets.Count != c.Sets.Count)
		{
			problems.Add($"{c.Name}: roughjs draws {c.Sets.Count} sets, the port {drawable.Sets.Count}");
			return problems;
		}

		for (var s = 0; s < c.Sets.Count; s++)
		{
			var (type, expectedOps) = c.Sets[s];
			var actual = drawable.Sets[s];
			if (actual.Type != type)
			{
				problems.Add($"{c.Name}: set {s} is a {type} in roughjs, a {actual.Type} in the port");
			}

			if (actual.Ops.Count != expectedOps.Count)
			{
				problems.Add($"{c.Name}: set {s} has {expectedOps.Count} ops in roughjs, {actual.Ops.Count} in the port");
				continue;
			}

			for (var i = 0; i < expectedOps.Count; i++)
			{
				var (kind, data) = expectedOps[i];
				var op = actual.Ops[i];
				var values = Enumerable.Range(0, op.Count).Select(k => op[k]).ToArray();
				if (op.Kind != kind || values.Length != data.Length || data.Zip(values).Any(p => !(Math.Abs(p.First - p.Second) <= Tolerance)))
				{
					problems.Add($"{c.Name}: set {s} op {i}: roughjs {kind} {string.Join(' ', data)}, the port {op.Kind} {string.Join(' ', values)}");
				}
			}
		}

		if (drawable.Options.EndSeed != c.EndSeed)
		{
			problems.Add($"{c.Name}: roughjs ends on seed {c.EndSeed}, the port on {drawable.Options.EndSeed}");
		}

		return problems;
	}

	/// <summary>The kind and numbers of each op, which a test compares two drawings by.</summary>
	public static IEnumerable<(RoughOpKind Kind, double X1, double Y1, double X2, double Y2, double X, double Y)> Values(IEnumerable<RoughOp> ops) =>
		ops.Select(op => (op.Kind, op.X1, op.Y1, op.X2, op.Y2, op.X, op.Y));

	private static double Number(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

	internal sealed class Case(string name, string method)
	{
		public string Name { get; } = name;

		public string Method { get; } = method;

		public RoughOptions Options { get; set; } = new();

		public double[] Args { get; set; } = [];

		public List<RoughPoint[]> Points { get; } = [];

		/// <summary>The <c>d</c> of a <c>path</c> case.</summary>
		public string? D { get; set; }

		/// <summary>The points of each subpath points-on-path gives a <c>path</c> case.</summary>
		public List<RoughPoint[]> Flat { get; } = [];

		/// <summary>The message roughjs throws, or null.</summary>
		public string? Error { get; set; }

		public List<(RoughOpSetType Type, List<(RoughOpKind Kind, double[] Data)> Ops)> Sets { get; } = [];

		public int EndSeed { get; set; }

		public RoughDrawable Draw(RoughOptions o)
		{
			var a = Args;
			return Method switch
			{
				"line" => RoughGenerator.Line(a[0], a[1], a[2], a[3], o),
				"rectangle" => RoughGenerator.Rectangle(a[0], a[1], a[2], a[3], o),
				"ellipse" => RoughGenerator.Ellipse(a[0], a[1], a[2], a[3], o),
				"circle" => RoughGenerator.Circle(a[0], a[1], a[2], o),
				"arc" => RoughGenerator.Arc(a[0], a[1], a[2], a[3], a[4], a[5], a[6] == 1, o),
				"linearPath" => RoughGenerator.LinearPath(Points[0], o),
				"polygon" => RoughGenerator.Polygon(Points[0], o),
				"curve" => RoughGenerator.Curve(Points.Count == 0 ? [] : Points[0], o),
				"curves" => RoughGenerator.Curves([.. Points.Select(p => (IReadOnlyList<RoughPoint>)p)], o),
				"path" => RoughGenerator.Path(D, o),
				_ => throw new FormatException(Method),
			};
		}
	}
}
