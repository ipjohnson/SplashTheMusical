namespace SplashTheMusical.Conformance;

public class ElkBaselineTests
{
	[VerifyTest]
	[AllowNoChecks]
	public void WritesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(ElkBaseline.WriteVariable) is not { Length: > 0 })
		{
			return;
		}

		var corpus = CorpusCheck.CorpusRoot;
		var dagre = ElkBaseline.Run(corpus, (graph, name, _) => ElkBaseline.Dagre(corpus, graph, name));
		var sugiyama = ElkBaseline.Run(corpus, (graph, _, type) => SugiyamaOnElkInput.Layout(graph, type));
		var engine = ElkBaseline.Run(corpus, (graph, _, _) => ElkBaseline.Engine(graph));
		Directory.CreateDirectory(Path.GetDirectoryName(ElkBaseline.FilePath)!);
		File.WriteAllText(ElkBaseline.FilePath, ElkBaseline.Render(dagre, sugiyama, engine, CorpusCheck.PinnedMermaid()));
		File.WriteAllText(ElkBaseline.FailuresPath, ElkBaseline.Failures(engine));
		Console.WriteLine($"wrote {ElkBaseline.FilePath} and {ElkBaseline.FailuresPath}");
	}

	[VerifyTest]
	public void TheSugiyamaVersionIsThePinnedOne()
	{
		var props = File.ReadAllText(Path.Combine(CorpusCheck.RepositoryRoot, "Directory.Packages.props"));
		var pin = $"<PackageVersion Include=\"Sugiyama\" Version=\"{SugiyamaOnElkInput.PackageVersion}\" />";
		props.Should().Contain(pin, $"Directory.Packages.props does not pin {pin}. Update SugiyamaOnElkInput's version and commit.");
	}

	/// <summary>No project under src references Mermaider, and only SplashTheMusical.Layout.Sugiyama references its <c>Sugiyama</c> package.</summary>
	[VerifyTest]
	public void OnlyTheSugiyamaLayoutReferencesMermaidersPackages()
	{
		var src = Path.Combine(CorpusCheck.RepositoryRoot, "src");
		var references = Directory.EnumerateFiles(src, "*.csproj", SearchOption.AllDirectories)
			.Where(path =>
			{
				var text = File.ReadAllText(path);
				var sugiyamaLayout = Path.GetFileName(path) == "SplashTheMusical.Layout.Sugiyama.csproj";
				return text.Contains("\"Mermaider\"", StringComparison.Ordinal) || (!sugiyamaLayout && text.Contains("\"Sugiyama\"", StringComparison.Ordinal));
			})
			.Select(path => Path.GetRelativePath(CorpusCheck.RepositoryRoot, path))
			.ToList();
		references.Should().BeEmpty($"{string.Join('\n', references)}");
	}

	[VerifyTest]
	public void TheComparisonNamesTheMeasuresSugiyamaPassesMoreAndLessOften()
	{
		var pass = new ElkLayoutScore(null, null, null, null);
		var dagre = new[]
		{
			new CaseScore("flowchart/a", "flowchart", pass, 1),
			new CaseScore("flowchart/b", "flowchart", new ElkLayoutScore(null, "order", null, "bends"), 2),
			new CaseScore("er/a", "er", ElkLayoutScore.Failed("threw"), 3, "threw"),
		};
		var sugiyama = new[]
		{
			new CaseScore("flowchart/a", "flowchart", new ElkLayoutScore("layer", null, null, null), 1),
			new CaseScore("flowchart/b", "flowchart", pass, 2),
			new CaseScore("er/a", "er", new ElkLayoutScore("layer", null, null, null), 3),
		};

		var engine = new[]
		{
			new CaseScore("flowchart/a", "flowchart", pass, 1),
			new CaseScore("flowchart/b", "flowchart", pass, 2),
			new CaseScore("er/a", "er", ElkLayoutScore.Failed("threw"), 3, "threw"),
		};

		var lines = ElkBaseline.Render(dagre, sugiyama, engine, "12.3.0").Split('\n');

		lines.Should().Contain("| flowchart | 2 | 100.0% (2 of 2) | 50.0% (1 of 2) | 100.0% (2 of 2) | 50.0% (1 of 2) | 50.0% (1 of 2) |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| **Total** | 3 | 66.7% (2 of 3) | 33.3% (1 of 3) | 66.7% (2 of 3) | 33.3% (1 of 3) | 33.3% (1 of 3) |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("2 of the 3 cases have more than one layer in ELK's layout. The coordinates are", $"{string.Join('\n', lines)}");
		lines.Should().Contain("Of all recorded cases, `Sugiyama` passes same order (3 cases against 1), boxes and canvas (3 cases against 2) and same bends (3 cases against 1) more often than the dagre port, and same layers (1 case against 2) less often. It passes all four (1 case against 1) as often.", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| er | 0 | +1 | +1 | +1 | 0 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| dagre port | 1 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| Sugiyama | 0 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| layered engine | 1 |", $"{string.Join('\n', lines)}");
		lines.Should().Contain("| flowchart | 2 | 100.0% (2 of 2) | 100.0% (2 of 2) | 100.0% (2 of 2) | 100.0% (2 of 2) | 100.0% (2 of 2) |", $"{string.Join('\n', lines)}");
	}

	[VerifyTest]
	public void TheFailuresNameTheFirstMeasureEachCaseFails()
	{
		var scores = new[]
		{
			new CaseScore("flowchart/a", "flowchart", new ElkLayoutScore(null, null, null, null), 1),
			new CaseScore("flowchart/b", "flowchart", new ElkLayoutScore(null, "b before a", "box of a", "bends"), 2),
		};

		var lines = ElkBaseline.Failures(scores).Split('\n');

		lines.Should().Contain("- `flowchart/b` order: b before a", $"{string.Join('\n', lines)}");
		lines.Any(l => l.Contains("flowchart/a", StringComparison.Ordinal)).Should().BeFalse($"{string.Join('\n', lines)}");
	}
}
