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
	[VerifyTest]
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

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		FcoseRecord.CorpusCases.Count.Should().BeGreaterThan(40);
	}

	[VerifyTest]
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

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		compared.Count.Should().BeGreaterThan(20);
	}

	[VerifyTest]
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
		edge.SourceArrow.Should().BeNull();
		edge.TargetArrow.Should().BeNull();
		edge.Label.Should().BeNull();
	}

	[VerifyTest]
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
		arrow.Points.Should().Be("0,0 13.333333333333334,0 6.666666666666667,13.333333333333334");
	}

	[VerifyTest]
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
		arrow.X.Should().Be(group.End.X - (80.0 / 6) + 2);
		arrow.Points.Should().Be("13.333333333333334,6.666666666666667 0,13.333333333333334 0,0");
		var junction = layout.Edges[1];
		Near(junction.End, j.X + 40, j.Y + 40);
	}

	[VerifyTest]
	public void AGroupIsTheBoxOfItsChildrenAndTheirLabelsWithItsPadding()
	{
		// corpus/architecture/docs-architecture-001: mermaid.js's group box is 366.827 by 382.923 and starts 42.5 left
		// of the left icon's middle and 42.5 above the top icon's middle.
		var layout = Layout(Corpus("docs-architecture-001"));
		var group = layout.Groups.Single();
		var server = layout.Services.Single(s => s.Id == "server");
		Math.Abs(group.Box.Width - 366.827).Should().BeLessThan(0.01);
		Math.Abs(group.Box.Height - 382.923).Should().BeLessThan(1.5);
		Math.Abs(group.Box.X - (server.X - 42.5)).Should().BeLessThan(0.01);
		Math.Abs(group.Box.Y - (server.Y - 42.5)).Should().BeLessThan(0.01);
		NotNull(group.Icon);
		group.IconSize.Should().Be(30);
		group.Title!.Box.X.Should().BeGreaterThan(group.IconX + 30);
	}

	[VerifyTest]
	public void TheViewBoxIsTheDrawingWithThePadding()
	{
		var layout = Layout(Corpus("docs-architecture-001"));
		var group = layout.Groups.Single().Box;
		var box = layout.ViewBox!.Value;
		box.X.Should().Be(group.X - 40);
		box.Y.Should().Be(group.Y - 40);
		box.Width.Should().Be(group.Width + 80);
		layout.Height.Should().NotHaveValue();
	}

	[VerifyTest]
	public void AServiceWithoutAnIconDrawsItsIconTextOrTheRoundedSquare()
	{
		var layout = Layout("architecture-beta\n  service a \"one two three four five six seven eight nine ten eleven twelve thirteen\"[A]\n  service b \"\"[B]\n  service c(nothing:here)[C]\n");
		var a = layout.Services[0];
		NotNull(a.Icon);
		NotNull(a.IconText);
		a.IconText.Lines.Should().HaveCount(4);
		layout.Services[1].Icon.Should().BeNull();
		layout.Services[1].IconText.Should().BeNull();
		layout.Services[2].Icon.Should().BeSameAs(MermaidIcons.Unknown);
	}

	[VerifyTest]
	public void IconTextBreaksOnlyAtBrAndSitsAtTheStartOfTheIcon()
	{
		var layout = Layout("architecture-beta\n  service a \"say \\n hi\"[A]\n  service b \"one<br>two\"[B]\n");
		var a = layout.Services[0].IconText!;
		var b = layout.Services[1].IconText!;
		a.Lines.Should().HaveCount(1);
		a.Lines[0].Should().Be("say hi");
		b.Lines.Should().HaveCount(2);
		b.Lines[0].Should().Be("one");
		b.Lines[1].Should().Be("two");
		a.CenterX.Should().BeLessThan(40);
		b.CenterX.Should().BeLessThan(a.CenterX);
		Math.Abs(a.FirstBaseline - b.FirstBaseline - (b.LineHeight / 2)).Should().BeLessThan(1e-9);
	}

	[VerifyTest]
	public void TheBuiltInIconsDrawWhateverTheHostsProvider()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var layout = Layout("architecture-beta\n  service a(database)[A]\n  service b(logos:aws)[B]\n", diagnostics);
		layout.Services[0].Icon.Should().BeSameAs(MermaidIcons.Architecture.GetIcon("database"));
		layout.Services[1].Icon.Should().BeSameAs(MermaidIcons.Unknown);
		diagnostics.Should().HaveCount(1);
		diagnostics[0].Severity.Should().Be(DiagnosticSeverity.Warning);
		diagnostics[0].Message.Should().Contain("'logos:aws' of service 'b'");
	}

	[VerifyTest]
	public void SeedZeroIsDrawnAsSeedOne()
	{
		const string Body = "architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:B -- T:c\n";
		var zero = Layout("---\nconfig:\n  architecture:\n    seed: 0\n---\n" + Body);
		var one = Layout(Body);
		zero.Services.Select(s => (s.X, s.Y)).Should().Equal(one.Services.Select(s => (s.X, s.Y)));
	}

	[VerifyTest]
	public void ContradictingAlignmentsFailAsMermaidJsDoes()
	{
		var error = Throws<MermaidParseException>(() => Layout("architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  service c(server)[C]\n  a:R -- L:b\n  b:R -- L:c\n  align row c a\n"));
		error.Message.Should().Contain("Architecture layout failed");
	}

	[VerifyTest]
	public void ACancelledRenderStopsTheLayout()
	{
		using var cancel = new CancellationTokenSource();
		cancel.Cancel();
		var document = Parse(Corpus("docs-architecture-001"));
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, cancellationToken: cancel.Token);
		Throws<OperationCanceledException>(() => new ArchitectureModule().Layout(document, context));
	}

	[VerifyTest]
	public void TwoEdgesWithOneIdStopTheLayout()
	{
		var error = Throws<MermaidParseException>(() => Layout("architecture-beta\n  service a(server)[A]\n  service b(server)[B]\n  a:R -- L:b\n  a:T -- B:b\n"));
		error.Message.Should().Contain("Can not create second element with ID `a-b`");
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

	private static void Near(ArchitecturePoint actual, double x, double y) => Near((actual.X, actual.Y), x, y);

	private static void Near((double X, double Y) actual, double x, double y) =>
		(Math.Abs(actual.X - x) < 1e-6 && Math.Abs(actual.Y - y) < 1e-6).Should().BeTrue($"{actual} is not ({x}, {y})");
}
