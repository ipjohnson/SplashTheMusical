using SplashTheMusical.Benchmarks;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests;

public class MermaiderDrawingTests
{
	[Test]
	public void EveryCaseWithAMermaiderRowIsOneMermaiderDraws()
	{
		var rows = ResultFile.Read(Repository.Resolve("docs/benchmarks/mermaider-baseline.md")).Select(r => r.Case).Distinct().ToList();
		var cases = BenchmarkSet.Load().ToDictionary(c => c.Id, StringComparer.Ordinal);
		var problems = new List<string>();
		foreach (var id in rows)
		{
			if (!cases.TryGetValue(id, out var benchmark))
			{
				problems.Add($"{id}: not in {BenchmarkSet.Manifest}");
				continue;
			}

			var verdict = MermaiderDrawing.Judge(benchmark.Source);
			if (!verdict.Draws)
			{
				problems.Add($"{id} ({benchmark.CorpusCase}): renders {verdict.Renders}, lacks {string.Join(' ', verdict.Missing)}");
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
}
