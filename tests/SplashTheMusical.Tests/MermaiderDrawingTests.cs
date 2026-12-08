using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests;

public class MermaiderDrawingTests
{
	[Test]
	public void EveryCaseWithAMermaiderRowIsOneMermaiderDraws()
	{
		var rows = ResultFile.Read(Repository.Resolve("docs/benchmarks/mermaider-baseline.md")).Select(r => (r.Case, r.Stage)).Distinct().ToList();
		var cases = BenchmarkSet.Load().ToDictionary(c => c.Id, StringComparer.Ordinal);
		var verdicts = new Dictionary<string, MermaiderVerdict>(StringComparer.Ordinal);
		var problems = new List<string>();
		foreach (var (id, stage) in rows)
		{
			if (!cases.TryGetValue(id, out var benchmark))
			{
				problems.Add($"{id}: not in {BenchmarkSet.Manifest}");
				continue;
			}

			if (!verdicts.TryGetValue(id, out var verdict))
			{
				verdict = verdicts[id] = MermaiderDrawing.Judge(benchmark.Source);
			}

			if (!verdict.HasRow(stage))
			{
				problems.Add($"{id} {stage} ({benchmark.CorpusCase}): renders {verdict.Renders}, lacks {string.Join(' ', verdict.Missing)}, unlike {verdict.Unlike}");
			}
		}

		rows.Count.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[Test]
	public void EveryCaseOfAMeasuredTypeIsChecked()
	{
		var withoutLabels = BenchmarkSet.Load()
			.Where(c => StmBenchmarks.Measured.Contains(c.Type) && MermaiderDrawing.Labels(c.Source) is null)
			.Select(c => c.Id)
			.ToList();
		withoutLabels.Should().BeEmpty($"{string.Join('\n', withoutLabels)}");
	}

	[Test]
	[Arguments("er/parser-subgraph-005", "a b")]
	[Arguments("sequence/e2e-sequence-nightly-check-should-render-central-connection-dual-reverse-ltr", "circles at both ends with solid top reverse ltr bottom stick dotted")]
	[Arguments("sequence/docs-sequenceDiagram-013", "public database auth service")]
	public void RefusesACaseMermaiderDoesNotDraw(string corpusCase, string missing)
	{
		var verdict = MermaiderDrawing.Judge(BenchmarkSet.Read(Repository.Resolve("corpus"), corpusCase));
		var lacks = string.Join(' ', verdict.Missing);
		verdict.Renders.Should().BeTrue();
		lacks.Should().Be(missing);
	}

	[Test]
	[Arguments("requirement/e2e-requirement-nightly-check-a-not-so-simple-requirement-diagram-default")]
	[Arguments("c4/docs-c4-003")]
	[Arguments("flowchart/mermaider-rfc-build-flow")]
	[Arguments("block/docs-block-001")]
	public void AcceptsACaseMermaiderFormatsDifferently(string corpusCase)
	{
		var verdict = MermaiderDrawing.Judge(BenchmarkSet.Read(Repository.Resolve("corpus"), corpusCase));
		verdict.Draws.Should().BeTrue($"{corpusCase} lacks {string.Join(' ', verdict.Missing)}");
	}

	[Test]
	public void ALabelsWordsLeaveOutMarkupAndEntityCodes()
	{
		var words = string.Join(' ', MermaiderDrawing.Words("A <b>wide</b> one#quot;&amp;B\\nR"));
		words.Should().Be("a wide one b r");
	}

	[Test]
	public void TheSvgsWordsAreThoseInsideTextElements()
	{
		var words = string.Join(' ', MermaiderDrawing.TextWords("<svg><style>.a{fill:red}</style><text x=\"1\"><tspan>Auth &amp; Service</tspan></text><g><rect/></g></svg>").Order(StringComparer.Ordinal));
		words.Should().Be("auth service");
	}

	[Test]
	public void MermaiderHasNoRowOfACaseItDoesNotDraw()
	{
		var undrawn = BenchmarkSet.Load().Where(c => !MermaiderDrawing.Draws(c.Source)).Select(c => c.Id).ToHashSet(StringComparer.Ordinal);
		var rows = MermaiderBenchmarks.Cases().Where(row => undrawn.Contains(row[..row.IndexOf('/', StringComparison.Ordinal)])).ToList();
		rows.Should().BeEmpty($"{string.Join('\n', rows)}");
	}

	[Test]
	public void MermaiderHasAParseRowAndNoRenderRowOfACaseItDrawsUnlikeStm()
	{
		var rows = MermaiderBenchmarks.Cases().ToList();

		rows.Should().Contain("state-medium/parse");
		rows.Should().NotContain("state-medium/render");
		rows.Should().NotContain("class-large/render");
		rows.Should().Contain("state-small/render");
	}

	[Test]
	public void TheHandDrawnCasesOfTheSetAreUnlikeAndStayInIt()
	{
		var unlike = BenchmarkSet.Load()
			.Select(c => (c.Id, Verdict: MermaiderDrawing.Judge(c.Source)))
			.Where(c => c.Verdict.Unlike is not null)
			.ToList();

		VerifyEquivalent(unlike.Select(c => c.Id).ToHashSet(), new HashSet<string> { "class-large", "requirement-small", "state-medium", "swimlanes-medium", "venn-large" });
		unlike.Select(c => c.Verdict.Unlike).Distinct().Should().Equal(new[] { "look handDrawn" });
		var drawn = unlike.Where(c => c.Verdict.Renders).ToList();
		drawn.Should().HaveCount(4);
		drawn.All(c => c.Verdict.Draws && !c.Verdict.HasRow("render")).Should().BeTrue("bench-select keeps a listed case while Mermaider draws it, alike or not");
	}

	[Test]
	[Arguments("stateDiagram-v2\n  A --> B\n", null)]
	[Arguments("---\nconfig:\n  look: classic\n---\nstateDiagram-v2\n  A --> B\n", null)]
	[Arguments("---\nconfig:\n  look: handDrawn\n---\nstateDiagram-v2\n  A --> B\n", "look handDrawn")]
	[Arguments("%%{init: {\"look\": \"handDrawn\"}}%%\nflowchart LR\n  A --> B\n", "look handDrawn")]
	[Arguments("not a diagram", null)]
	public void UnlikeReadsTheResolvedLook(string source, string? reason)
	{
		MermaiderDrawing.Unlike(source).Should().Be(reason);
	}
}
