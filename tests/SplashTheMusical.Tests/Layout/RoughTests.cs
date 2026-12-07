using System.Globalization;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Layout.Venn;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The roughjs port against Fixtures/Rough/ops.txt, which tools/oracle/rough-fixture.mjs writes from roughjs 4.6.6's own
/// generator: each method on short, long and degenerate inputs, under seeds that wrap and seeds of 0, which draw from
/// <c>Math.random</c>, with each option the strokes read, and with solid fills and no stroke.
/// </summary>
public class RoughTests
{
	private const double Tolerance = 0.01;

	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Rough", "ops.txt"));

	[Test]
	public void TheFixtureIsFromRoughjs466() =>
		Verify(() => Lines[0] == "# roughjs 4.6.6 drawables. Refresh with: mise run rough-fixture");

	[Test]
	public void EveryCaseGivesRoughjssDrawable()
	{
		var problems = new List<string>();
		foreach (var c in Cases())
		{
			var options = c.Options with { Unseeded = new Mulberry32(1).Next };
			var drawable = c.Draw(options);
			problems.AddRange(Differences(c, drawable));
		}

		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
	}

	[Test]
	public void TheGeneratorDrawsWhatTheRendererDrawsWithoutAFill()
	{
		var points = new RoughPoint[] { new(0, 0), new(30, 10), new(60, 0), new(90, 10) };
		Same(RoughGenerator.Line(0, 0, 50, 20, Seeded()).Sets[0], RoughRenderer.Line(0, 0, 50, 20, Seeded()));
		Same(RoughGenerator.Rectangle(0, 0, 50, 20, Seeded()).Sets[0], RoughRenderer.Rectangle(0, 0, 50, 20, Seeded()));
		Same(RoughGenerator.Ellipse(0, 0, 50, 20, Seeded()).Sets[0], RoughRenderer.Ellipse(0, 0, 50, 20, Seeded()));
		Same(RoughGenerator.Polygon(points, Seeded()).Sets[0], RoughRenderer.Polygon(points, Seeded()));
		Same(RoughGenerator.LinearPath(points, Seeded()).Sets[0], RoughRenderer.LinearPath(points, false, Seeded()));
		Same(RoughGenerator.Arc(0, 0, 50, 20, 0, 2, true, Seeded()).Sets[0], RoughRenderer.Arc(0, 0, 50, 20, 0, 2, true, true, Seeded()));
		Same(RoughGenerator.Curve(points, Seeded()).Sets[0], RoughRenderer.Curve(points, Seeded()));

		static RoughOptions Seeded() => new() { Seed = 17 };

		static void Same(RoughOpSet generated, RoughOpSet rendered) =>
			Verify(() => generated.Type == rendered.Type && generated.Ops.SequenceEqual(rendered.Ops));
	}

	[Test]
	public void TheRandomIsParkMillerOnInt32()
	{
		var random = new RoughRandom(1, null);
		var first = random.Next();
		Verify(() => random.Seed == 48271);
		Verify(() => first == 48271 / 2147483648.0);

		var wrapped = new RoughRandom(int.MaxValue, null);
		wrapped.Next();
		Verify(() => wrapped.Seed == unchecked(int.MaxValue * 48271));
	}

	[Test]
	public void ASeedOf0DrawsFromTheUnseededSource()
	{
		var draws = 0;
		var random = new RoughRandom(0, () => ++draws / 10.0);

		Verify(() => random.Next() == 0.1);
		Verify(() => random.Next() == 0.2);
		Verify(() => random.Seed == 0);
	}

	[Test]
	public void ASeedOf0WithoutAnUnseededSourceThrows() =>
		Throws<InvalidOperationException>(() => RoughRenderer.Line(0, 0, 10, 10, new RoughOptions()));

	[Test]
	public void APatternFillIsRefused() =>
		Throws<NotSupportedException>(() => RoughGenerator.Rectangle(0, 0, 10, 10, new RoughOptions { Seed = 1, Fill = "#fff" }));

	[Test]
	public void OptionsDrawOnlyForTheirOwnCall()
	{
		var first = new RoughOptions { Seed = 5 };
		var second = new RoughOptions { Seed = 5 };
		var a = RoughGenerator.Line(0, 0, 40, 40, first);
		var b = RoughGenerator.Line(0, 0, 40, 40, second);

		Verify(() => a.Sets[0].Ops.SequenceEqual(b.Sets[0].Ops));
		Verify(() => first.EndSeed == second.EndSeed && first.EndSeed != 5);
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

	private static List<Case> Cases()
	{
		var cases = new List<Case>();
		Case? current = null;
		foreach (var line in Lines.Where(l => !l.StartsWith('#')))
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
					};
					break;
				case "args":
					current!.Args = [.. fields.Select(Number)];
					break;
				case "points":
					var numbers = fields.Select(Number).ToArray();
					current!.Points.Add([.. Enumerable.Range(0, numbers.Length / 2).Select(i => new RoughPoint(numbers[2 * i], numbers[2 * i + 1]))]);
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

		static double Number(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private sealed class Case(string name, string method)
	{
		public string Name { get; } = name;

		public RoughOptions Options { get; set; } = new();

		public double[] Args { get; set; } = [];

		public List<RoughPoint[]> Points { get; } = [];

		public List<(RoughOpSetType Type, List<(RoughOpKind Kind, double[] Data)> Ops)> Sets { get; } = [];

		public int EndSeed { get; set; }

		public RoughDrawable Draw(RoughOptions o)
		{
			var a = Args;
			return method switch
			{
				"line" => RoughGenerator.Line(a[0], a[1], a[2], a[3], o),
				"rectangle" => RoughGenerator.Rectangle(a[0], a[1], a[2], a[3], o),
				"ellipse" => RoughGenerator.Ellipse(a[0], a[1], a[2], a[3], o),
				"circle" => RoughGenerator.Circle(a[0], a[1], a[2], o),
				"arc" => RoughGenerator.Arc(a[0], a[1], a[2], a[3], a[4], a[5], a[6] == 1, o),
				"linearPath" => RoughGenerator.LinearPath(Points[0], o),
				"polygon" => RoughGenerator.Polygon(Points[0], o),
				"curve" => RoughGenerator.Curve(Points.Count == 0 ? [] : Points[0], o),
				"curves" => RoughGenerator.Curve([.. Points.Select(p => (IReadOnlyList<RoughPoint>)p)], o),
				_ => throw new FormatException(method),
			};
		}
	}
}
