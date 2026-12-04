using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Architecture;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams.Architecture;

/// <summary>
/// The architecture layout: mermaid's constraints and fcose's positions against Fixtures/Fcose/layouts.txt, and the
/// places <c>drawEdges</c>, <c>drawGroups</c> and <c>drawServices</c> give the parts, from mermaid.js's SVG of the
/// corpus cases.
/// </summary>
public class ArchitectureLayoutTests
{
	[Test]
	public void TheConstraintsAreMermaids()
	{
		var problems = new List<string>();
		foreach (var record in FcoseRecord.CorpusCases)
		{
			var document = Parse(record.Source);
			var config = MermaidConfig.Resolve(null, document, document.DiagramType).Architecture;
			var constraints = ArchitectureConstraints.Of(document, (config.IdealEdgeLengthMultiplier ?? 1.5) * (config.IconSize ?? 80));
			var lines = constraints.Vertical.Select(ids => "vertical\t" + string.Join('\t', ids))
				.Concat(constraints.Horizontal.Select(ids => "horizontal\t" + string.Join('\t', ids)))
				.Concat(constraints.Relative.Select(r => $"relative\t{(r.Horizontal ? "left" : "top")}\t{r.First}\t{r.Second}\t{JsNumber.ToString(r.Gap)}"))
				.ToList();
			if (!lines.SequenceEqual(record.Constraints))
			{
				problems.Add($"{record.Name}:\n  mermaid: {string.Join(" | ", record.Constraints)}\n  STM:     {string.Join(" | ", lines)}");
			}
		}

		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
		Verify(() => FcoseRecord.CorpusCases.Count > 40);
	}

	[Test]
	public void TheNodesAreWhereFcosePutsThemUpToAMove()
	{
		var problems = new List<string>();
		var compared = FcoseRecord.CorpusCases.Where(r => !r.Failed && r.Runs == 2).ToList();
		foreach (var record in compared)
		{
			var layout = Layout(record.Source);
			var placed = layout.Services.Select(s => (s.Id, s.X, s.Y)).Concat(layout.Junctions.Select(j => (j.Id, j.X, j.Y))).ToList();
			if (placed.Count == 0)
			{
				continue;
			}

			var (firstId, firstX, firstY) = placed[0];
			var (dx, dy) = (record.At[firstId].X - firstX, record.At[firstId].Y - firstY);
			foreach (var (id, x, y) in placed)
			{
				var (ex, ey) = record.At[id];
				if (Math.Abs(ex - x - dx) > 0.01 || Math.Abs(ey - y - dy) > 0.01)
				{
					problems.Add($"{record.Name}: {id} at {x}, {y}, fcose at {ex - dx}, {ey - dy}");
				}
			}
		}

		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
		Verify(() => compared.Count > 20);
	}

	[Test]
	public void AStraightEdgeRunsBetweenTheSidesOfTheIconsItNames()
	{
		// corpus/architecture/docs-architecture-001, whose SVG has db:L -- R:server as
		// M 100.91357551748237,-43.46131677889235 L 40,-43.46131677889235 L-20.91357551748237,-43.46131677889235 with db
		// at translate(100.91357551748237,-83.46131677889235).
		var layout = Layout(Corpus("docs-architecture-001"));
		var db = layout.Services.Single(s => s.Id == "db");
		var server = layout.Services.Single(s => s.Id == "server");
		var edge = layout.Edges.Single(e => e.Source == "db" && e.Target == "server");
		Near(edge.Start, db.X, db.Y + 40);
		Near(edge.End, server.X + 80, server.Y + 40);
		Near(edge.Middle, (db.X + server.X + 80) / 2, db.Y + 40);
		Near((db.X - server.X, db.Y - server.Y), 100.91357551748237 + 100.91357551748237, 0);
		Verify(() => edge.SourceArrow is null && edge.TargetArrow is null && edge.Label is null);
	}

	[Test]
	public void ABentEdgeBendsAtTheCornerOfItsEnds()
	{
		var layout = Layout("architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  a:R --> T:b\n");
		var a = layout.Services[0];
		var b = layout.Services[1];
		var edge = layout.Edges[0];
		Near(edge.Start, a.X + 80, a.Y + 40);
		Near(edge.End, b.X + 40, b.Y);
		Near(edge.Middle, b.X + 40, a.Y + 40);
		var arrow = edge.TargetArrow!.Value;
		Verify(() => arrow.Points == "0,0 13.333333333333334,0 6.666666666666667,13.333333333333334");
	}

	[Test]
	public void AnEdgeToAGroupStopsOutsideItAndAnEdgeToAJunctionAtItsMiddle()
	{
		var layout = Layout("""
			architecture-beta
			  group g(cloud)[G]
			  group h(cloud)[H]
			  service a(server)[A] in g
			  service b(server)[B] in h
			  junction j
			  a{group}:R --> L:b{group}
			  b:B -- T:j
			""");
		var a = layout.Services.Single(s => s.Id == "a");
		var b = layout.Services.Single(s => s.Id == "b");
		var j = layout.Junctions.Single();
		var group = layout.Edges[0];
		Near(group.Start, a.X + 80 + 44, a.Y + 40);
		Near(group.End, b.X - 44, b.Y + 40);
		var arrow = group.TargetArrow!.Value;
		Verify(() => arrow.X == group.End.X - (80.0 / 6) + 2 && arrow.Points == "13.333333333333334,6.666666666666667 0,13.333333333333334 0,0");
		var junction = layout.Edges[1];
		Near(junction.End, j.X + 40, j.Y + 40);
	}

	[Test]
	public void AGroupIsTheBoxOfItsChildrenAndTheirLabelsWithItsPadding()
	{
		// corpus/architecture/docs-architecture-001: mermaid.js's group box is 366.827 by 382.923 and starts 42.5 left
		// of the left icon's middle and 42.5 above the top icon's middle.
		var layout = Layout(Corpus("docs-architecture-001"));
		var group = layout.Groups.Single();
		var server = layout.Services.Single(s => s.Id == "server");
		Verify(() => Math.Abs(group.Box.Width - 366.827) < 0.01);
		Verify(() => Math.Abs(group.Box.Height - 382.923) < 1.5);
		Verify(() => Math.Abs(group.Box.X - (server.X - 42.5)) < 0.01 && Math.Abs(group.Box.Y - (server.Y - 42.5)) < 0.01);
		Verify(() => group.Icon is not null && group.IconSize == 30 && group.Title!.Box.X > group.IconX + 30);
	}

	[Test]
	public void TheViewBoxIsTheDrawingWithThePadding()
	{
		var layout = Layout(Corpus("docs-architecture-001"));
		var group = layout.Groups.Single().Box;
		var box = layout.ViewBox!.Value;
		Verify(() => box.X == group.X - 40 && box.Y == group.Y - 40 && box.Width == group.Width + 80);
		Verify(() => layout.Height is null);
	}

	[Test]
	public void AServiceWithoutAnIconDrawsItsIconTextOrTheRoundedSquare()
	{
		var layout = Layout("architecture-beta\n  service a \"one two three four five six seven eight nine ten eleven twelve thirteen\"[A]\n  service b \"\"[B]\n  service c(nothing:here)[C]\n");
		var a = layout.Services[0];
		Verify(() => a.Icon is not null && a.IconText != null && a.IconText.Lines.Count == 4);
		Verify(() => layout.Services[1].Icon is null && layout.Services[1].IconText is null);
		Verify(() => ReferenceEquals(layout.Services[2].Icon, MermaidIcons.Unknown));
	}

	[Test]
	public void IconTextBreaksOnlyAtBrAndSitsAtTheStartOfTheIcon()
	{
		var layout = Layout("architecture-beta\n  service a \"say \\n hi\"[A]\n  service b \"one<br>two\"[B]\n");
		var a = layout.Services[0].IconText!;
		var b = layout.Services[1].IconText!;
		Verify(() => a.Lines.Count == 1 && a.Lines[0] == "say hi");
		Verify(() => b.Lines.Count == 2 && b.Lines[0] == "one" && b.Lines[1] == "two");
		Verify(() => a.CenterX < 40 && b.CenterX < a.CenterX);
		Verify(() => Math.Abs(a.FirstBaseline - b.FirstBaseline - (b.LineHeight / 2)) < 1e-9);
	}

	[Test]
	public void TheBuiltInIconsDrawWhateverTheHostsProvider()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var layout = Layout("architecture-beta\n  service a(database)[A]\n  service b(logos:aws)[B]\n", diagnostics);
		Verify(() => ReferenceEquals(layout.Services[0].Icon, MermaidIcons.Architecture.GetIcon("database")));
		Verify(() => ReferenceEquals(layout.Services[1].Icon, MermaidIcons.Unknown));
		Verify(() => diagnostics.Count == 1 && diagnostics[0].Severity == DiagnosticSeverity.Warning && diagnostics[0].Message.Contains("'logos:aws' of service 'b'", StringComparison.Ordinal));
	}

	[Test]
	public void SeedZeroIsDrawnAsSeedOne()
	{
		const string Body = "architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:B -- T:c\n";
		var zero = Layout("---\nconfig:\n  architecture:\n    seed: 0\n---\n" + Body);
		var one = Layout(Body);
		Verify(() => zero.Services.Select(s => (s.X, s.Y)).SequenceEqual(one.Services.Select(s => (s.X, s.Y))));
	}

	[Test]
	public void ContradictingAlignmentsFailAsMermaidJsDoes()
	{
		var error = Throws<MermaidParseException>(() => Layout("architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:R -- L:c\n  align row c a\n"));
		Verify(() => error.Message.Contains("Architecture layout failed", StringComparison.Ordinal));
	}

	[Test]
	public void ACancelledRenderStopsTheLayout()
	{
		using var cancel = new CancellationTokenSource();
		cancel.Cancel();
		var document = Parse(Corpus("docs-architecture-001"));
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, cancellationToken: cancel.Token);
		Throws<OperationCanceledException>(() => new ArchitectureModule().Layout(document, context));
	}

	[Test]
	public void TwoEdgesWithOneIdStopTheLayout()
	{
		var error = Throws<MermaidParseException>(() => Layout("architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  a:R -- L:b\n  a:T -- B:b\n"));
		Verify(() => error.Message.Contains("Can not create second element with ID `a-b`", StringComparison.Ordinal));
	}

	internal static string Corpus(string name) => File.ReadAllText(Benchmarks.Repository.Resolve($"corpus/architecture/{name}.mmd"));

	internal static ArchitectureDocument Parse(string source) => (ArchitectureDocument)Mermaid.Default.Parse(source);

	internal static ArchitectureLayout Layout(string source, List<MermaidDiagnostic>? diagnostics = null)
	{
		var document = Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, diagnostics: diagnostics);
		return new ArchitectureModule().Layout(document, context);
	}

	private static void Near((double X, double Y) actual, double x, double y) =>
		Verify(Math.Abs(actual.X - x) < 1e-6 && Math.Abs(actual.Y - y) < 1e-6, $"{actual} is not ({x}, {y})");
}
