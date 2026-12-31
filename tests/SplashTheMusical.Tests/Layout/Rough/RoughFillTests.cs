using System.Globalization;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Layout.Rough.Fill;
using SplashTheMusical.Layout.Venn;

namespace SplashTheMusical.Tests.Layout.Rough;

/// <summary>
/// The fills of the roughjs port against Fixtures/Rough/fills.txt, which tools/oracle/rough-fixture.mjs writes from
/// roughjs 4.6.6: each fill style on a rectangle, an ellipse, a polygon, a closed arc and a path, under the options the
/// fills read, with the attributes of the paths <c>RoughSVG.draw</c> makes of them.
/// </summary>
public class RoughFillTests
{
	private const double Tolerance = 0.01;

	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Rough", "fills.txt"));

	[VerifyTest]
	public void TheFixtureIsFromRoughjs466() =>
		Lines[0].Should().Be("# roughjs 4.6.6 fills. Refresh with: mise run rough-fixture");

	[VerifyTest]
	public void TheFixtureHoldsEachStyleOnEachShape()
	{
		var cases = Cases();
		string[] styles = ["hachure", "solid", "zigzag", "cross-hatch", "dots", "dashed", "zigzag-line"];
		string[] methods = ["rectangle", "ellipse", "polygon", "arc", "path"];
		var missing = styles
			.SelectMany(style => methods.Select(method => (style, method)))
			.Where(p => !cases.Any(c => c.Method == p.method && c.Options.FillStyle == p.style && c.Sets.Count > 0 && c.Sets[0].Ops.Count > 0))
			.Select(p => $"{p.style} on {p.method}")
			.ToList();

		missing.Should().BeEmpty($"{string.Join('\n', missing)}");
	}

	[VerifyTest]
	public void EveryCaseGivesRoughjssFill()
	{
		var problems = new List<string>();
		foreach (var c in Cases())
		{
			var options = new RoughOptions(c.Options) { Unseeded = new Mulberry32(1).Next, NodeMath = true };
			problems.AddRange(Differences(c, c.Draw(options)));
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void HachureLinesOfASquareAtAngle0AreEveryGapFromItsTop()
	{
		RoughPoint[][] square = [[new(0, 0), new(10, 0), new(10, 10), new(0, 10)]];

		var lines = HachureFill.Lines(square, 2, 0);

		lines.Select(line => (line.Start.X, line.Start.Y, line.End.X, line.End.Y)).Should().Equal(Enumerable.Range(0, 5).Select(i => (0.0, 2.0 * i, 10.0, 2.0 * i)));
	}

	[VerifyTest]
	public void HachureLinesRotateThePolygonInPlaceAndBack()
	{
		RoughPoint[][] square = [[new(0, 0), new(10, 0), new(10, 10), new(0, 10)]];

		HachureFill.Lines(square, 2, 49);

		square[0].Zip(new RoughPoint[] { new(0, 0), new(10, 0), new(10, 10), new(0, 10) })
			.All(p => Math.Abs(p.First.X - p.Second.X) < 1e-9 && Math.Abs(p.First.Y - p.Second.Y) < 1e-9)
			.Should().BeTrue();
	}

	[VerifyTest]
	public void AnUnknownStyleFillsWithHachure()
	{
		var hachure = RoughGenerator.Rectangle(0, 0, 30, 20, new RoughOptions { Seed = 3, Fill = "#f00", FillStyle = "hachure" });
		var other = RoughGenerator.Rectangle(0, 0, 30, 20, new RoughOptions { Seed = 3, Fill = "#f00", FillStyle = "sketchy" });

		RoughFixture.Values(other.Sets[0].Ops).Should().Equal(RoughFixture.Values(hachure.Sets[0].Ops));
	}

	[VerifyTest]
	public void DotsDrawFromMathRandomWhateverTheSeed() =>
		Throws<InvalidOperationException>(() => RoughGenerator.Rectangle(0, 0, 30, 20, new RoughOptions { Seed = 3, Fill = "#f00", FillStyle = "dots" }));

	[VerifyTest]
	public void AnEmptyPolygonIsRefusedAsRoughjsRefusesIt() =>
		Throws<ArgumentException>(() => RoughGenerator.Polygon([], new RoughOptions { Seed = 3, Fill = "#f00", Unseeded = () => 0.5 }));

	[VerifyTest]
	public void APatternFillOfACurveIsRefused() =>
		Throws<NotSupportedException>(() =>
			RoughGenerator.Curve(new RoughPoint[] { new(0, 0), new(10, 10), new(20, 0), new(30, 10) }, new RoughOptions { Seed = 1, Fill = "#f00" }));

	[VerifyTest]
	public void ASinglePatternStrokeDrawsEachLineOnce()
	{
		var doubled = RoughGenerator.Rectangle(0, 0, 30, 20, new RoughOptions { Seed = 3, Fill = "#f00", Roughness = 0.5 });
		var single = RoughGenerator.Rectangle(0, 0, 30, 20, new RoughOptions { Seed = 3, Fill = "#f00", Roughness = 0.5, DisableMultiStrokeFill = true });

		single.Sets[0].Ops.Count.Should().Be(doubled.Sets[0].Ops.Count / 2);
		single.Sets[1].Ops.Count.Should().Be(doubled.Sets[1].Ops.Count);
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
				if (op.Kind != kind || values.Length != data.Length || data.Zip(values).Any(p => !Near(p.First, p.Second)))
				{
					problems.Add($"{c.Name}: set {s} op {i}: roughjs {kind} {string.Join(' ', data)}, the port {op.Kind} {string.Join(' ', values)}");
					break;
				}
			}
		}

		if (drawable.Options.EndSeed != c.EndSeed)
		{
			problems.Add($"{c.Name}: roughjs ends on seed {c.EndSeed}, the port on {drawable.Options.EndSeed}");
		}

		if (c.Method != "path")
		{
			problems.AddRange(SvgDifferences(c, RoughSvg.Draw(drawable)));
		}

		return problems;
	}

	private static IEnumerable<string> SvgDifferences(Case c, List<RoughSvgPath> paths)
	{
		if (paths.Count != c.Svg.Count)
		{
			yield return $"{c.Name}: roughjs draws {c.Svg.Count} SVG paths, the port {paths.Count}";
			yield break;
		}

		for (var i = 0; i < paths.Count; i++)
		{
			var expected = c.Svg[i];
			var p = paths[i];
			var actual = new List<(string Name, string Value)>();
			if (expected.Any(a => a.Name == "d"))
			{
				actual.Add(("d", p.D));
			}

			actual.Add(("stroke", p.Stroke));
			actual.Add(("stroke-width", p.StrokeWidth));
			actual.Add(("fill", p.Fill));
			if (p.FillRule is { } fillRule)
			{
				actual.Add(("fill-rule", fillRule));
			}

			if (p.StrokeDashArray is { } dashArray)
			{
				actual.Add(("stroke-dasharray", dashArray));
			}

			if (p.StrokeDashOffset is { } dashOffset)
			{
				actual.Add(("stroke-dashoffset", dashOffset));
			}

			var same = actual.Count == expected.Count && actual.Zip(expected).All(a =>
				a.First.Name == a.Second.Name && (a.First.Name == "d" ? SamePath(a.First.Value, a.Second.Value) : a.First.Value == a.Second.Value));
			if (!same)
			{
				yield return $"{c.Name}: SVG path {i} is {Show(expected)} in roughjs, {Show(actual)} in the port";
			}
		}

		static string Show(List<(string Name, string Value)> attributes) =>
			string.Join(' ', attributes.Select(a => $"{a.Name}=\"{a.Value}\""));
	}

	/// <summary>Whether two <c>d</c> values have the same commands and separators and numbers within the tolerance.</summary>
	private static bool SamePath(string actual, string expected)
	{
		var a = actual.Split(' ');
		var e = expected.Split(' ');
		return a.Length == e.Length && a.Zip(e).All(p => SameToken(p.First, p.Second));

		static bool SameToken(string a, string e)
		{
			var (aCommand, aNumber, aComma) = Token(a);
			var (eCommand, eNumber, eComma) = Token(e);
			return aCommand == eCommand && aComma == eComma && Near(Number(aNumber), Number(eNumber));
		}

		static (string Command, string Number, bool Comma) Token(string token)
		{
			var command = token.Length > 0 && char.IsLetter(token[0]) ? token[..1] : "";
			var comma = token.EndsWith(',');
			return (command, token[command.Length..(comma ? token.Length - 1 : token.Length)], comma);
		}
	}

	private static bool Near(double a, double b) => Math.Abs(a - b) <= Tolerance;

	private static double Number(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

	private static List<double>? Dash(string text) => text == "-" ? null : [.. text.Split(',').Select(Number)];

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
						HachureAngle = Number(fields[12]),
						HachureGap = Number(fields[13]),
						FillWeight = Number(fields[14]),
						StrokeWidth = Number(fields[15]),
						DashOffset = Number(fields[16]),
						DashGap = Number(fields[17]),
						ZigzagOffset = Number(fields[18]),
						DisableMultiStrokeFill = fields[19] == "1",
						FillLineDash = Dash(fields[20]),
						StrokeLineDash = Dash(fields[21]),
						FillLineDashOffset = Number(fields[22]),
						StrokeLineDashOffset = Number(fields[23]),
					};
					break;
				case "args":
					current!.Args = [.. fields.Select(Number)];
					break;
				case "d":
					break;
				case "points":
					var numbers = fields.Select(Number).ToArray();
					current!.Points.Add([.. Enumerable.Range(0, numbers.Length / 2).Select(i => new RoughPoint(numbers[2 * i], numbers[2 * i + 1]))]);
					break;
				case "start":
					current!.StartSeed = int.Parse(rest, CultureInfo.InvariantCulture);
					break;
				case "set":
					current!.Sets.Add((rest switch
					{
						"path" => RoughOpSetType.Path,
						"fillPath" => RoughOpSetType.FillPath,
						"fillSketch" => RoughOpSetType.FillSketch,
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
				case "svg":
					current!.Svg.Add([]);
					break;
				case "attr":
					var nameEnd = rest.IndexOf(' ', StringComparison.Ordinal);
					current!.Svg[^1].Add(nameEnd < 0 ? (rest, "") : (rest[..nameEnd], rest[(nameEnd + 1)..]));
					break;
				default:
					throw new FormatException(line);
			}
		}

		return cases;
	}

	private sealed class Case(string name, string method)
	{
		public string Name { get; } = name;

		public string Method { get; } = method;

		public RoughOptions Options { get; set; } = new();

		public double[] Args { get; set; } = [];

		public List<RoughPoint[]> Points { get; } = [];

		public int StartSeed { get; set; }

		public List<(RoughOpSetType Type, List<(RoughOpKind Kind, double[] Data)> Ops)> Sets { get; } = [];

		public int EndSeed { get; set; }

		public List<List<(string Name, string Value)>> Svg { get; } = [];

		public RoughDrawable Draw(RoughOptions o)
		{
			var a = Args;
			return Method switch
			{
				"rectangle" => RoughGenerator.Rectangle(a[0], a[1], a[2], a[3], o),
				"ellipse" => RoughGenerator.Ellipse(a[0], a[1], a[2], a[3], o),
				"polygon" => RoughGenerator.Polygon(Points[0], o),
				"arc" => RoughGenerator.Arc(a[0], a[1], a[2], a[3], a[4], a[5], a[6] == 1, o),
				"path" => PathFill(o),
				_ => throw new FormatException(Method),
			};
		}

		/// <summary>The fill <c>generator.path</c> gives its point sets, from the seed its outline leaves.</summary>
		private RoughDrawable PathFill(RoughOptions o)
		{
			o = new RoughOptions(o) { Randomizer = new RoughRandom(StartSeed, o.Unseeded) };
			var sets = Points.Select(p => (IReadOnlyList<RoughPoint>)p).ToList();
			var fill = o.FillStyle == "solid" ? RoughRenderer.SolidFillPolygon(sets, o) : RoughRenderer.PatternFillPolygons(sets, o);
			return new RoughDrawable("path", [fill], o);
		}
	}
}
