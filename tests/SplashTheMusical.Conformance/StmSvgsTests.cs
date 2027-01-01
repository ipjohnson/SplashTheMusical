namespace SplashTheMusical.Conformance;

public class StmSvgsTests
{
	private sealed class PieOnly : IFactsProvider
	{
		public string Name => "pie-only";

		public CaseFacts Facts(string source) =>
			source.StartsWith("pie", StringComparison.Ordinal) ? new CaseFacts(true, null, [], [], Svg: "<svg/>")
			: source.StartsWith("gantt", StringComparison.Ordinal) ? new CaseFacts(true, null, [], [])
			: source.StartsWith("radar", StringComparison.Ordinal) ? new CaseFacts(true, null, [], [], NotDrawn: true)
			: CaseFacts.Refused("no");
	}

	[VerifyTest]
	public void WritesTheSvgOfEachCaseTheProviderDraws()
	{
		var root = Directory.CreateTempSubdirectory("stm-svgs-").FullName;
		try
		{
			var corpus = Path.Combine(root, "corpus");
			var folder = Path.Combine(root, "svg");
			Directory.CreateDirectory(Path.Combine(corpus, "pie"));
			Directory.CreateDirectory(Path.Combine(corpus, "xychart"));
			Directory.CreateDirectory(Path.Combine(corpus, "gantt"));
			Directory.CreateDirectory(Path.Combine(corpus, "radar"));
			File.WriteAllText(Path.Combine(corpus, "pie", "a.mmd"), "pie\n");
			File.WriteAllText(Path.Combine(corpus, "xychart", "a.mmd"), "xychart\n");
			File.WriteAllText(Path.Combine(corpus, "gantt", "a.mmd"), "gantt\n");
			File.WriteAllText(Path.Combine(corpus, "radar", "a.mmd"), "radar-beta\n");
			Directory.CreateDirectory(Path.Combine(folder, "old"));
			File.WriteAllText(Path.Combine(folder, "old", "left-over.svg"), "<svg/>");

			var result = StmSvgs.Write(corpus, new PieOnly(), folder);

			result.Written.Should().Be(1);
			string.Join(",", result.AcceptedWithoutSvg).Should().Be("gantt/a");
			string.Join(",", result.NotDrawn).Should().Be("radar/a");
			File.Exists(Path.Combine(folder, "radar", "a.svg")).Should().BeFalse();
			File.ReadAllText(Path.Combine(folder, "pie", "a.svg")).Should().Be("<svg/>");
			File.Exists(Path.Combine(folder, "xychart", "a.svg")).Should().BeFalse();
			File.Exists(Path.Combine(folder, "gantt", "a.svg")).Should().BeFalse();
			Directory.Exists(Path.Combine(folder, "old")).Should().BeFalse();
		}
		finally
		{
			Directory.Delete(root, recursive: true);
		}
	}

	/// <summary>
	/// <c>mise run stm-svg</c> and <c>mise run same-picture</c> run this with <see cref="StmSvgs.FolderVariable"/> set.
	/// Otherwise it writes nothing.
	/// </summary>
	[VerifyTest]
	public void WritesStmsSvgsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(StmSvgs.FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var result = StmSvgs.Write(CorpusCheck.CorpusRoot, new StmSvgs.StylesheetOutput(), folder, StmSvgs.CasesFromEnvironment());

		result.Written.Should().BeGreaterThan(0);
		result.AcceptedWithoutSvg.Should().BeEmpty($"accepted without an SVG:\n{string.Join('\n', result.AcceptedWithoutSvg)}");
	}

	/// <summary>
	/// <c>mise run stm-attribute-svg</c> runs this with <see cref="StmSvgs.AttributeFolderVariable"/> set. Otherwise it
	/// writes nothing. STM draws every case in the attribute output that it draws in the stylesheet output.
	/// </summary>
	[VerifyTest]
	public void WritesTheAttributeOutputWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(StmSvgs.AttributeFolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var result = StmSvgs.Write(CorpusCheck.CorpusRoot, new StmSvgs.AttributeOutput(), folder, StmSvgs.CasesFromEnvironment());
		Mockups.MockupSvgs.Write(folder, SvgOutput.Attributes, compact: false).Should().BeGreaterThan(0);
		Figures.FigureSvgs.Write(folder, SvgOutput.Attributes, compact: false).Should().BeGreaterThan(0);

		result.Written.Should().BeGreaterThan(0);
		result.AcceptedWithoutSvg.Should().BeEmpty($"accepted without an SVG:\n{string.Join('\n', result.AcceptedWithoutSvg)}");
	}

	/// <summary>
	/// <c>mise run same-picture-compact</c> runs this with <see cref="StmSvgs.CompactFolderVariable"/> and
	/// <see cref="StmSvgs.CompactAttributeFolderVariable"/> set, and writes each output in the compact look. Otherwise it
	/// writes nothing.
	/// </summary>
	[VerifyTest]
	public void WritesTheCompactOutputsWhenAsked()
	{
		foreach (var (variable, output) in new[] { (StmSvgs.CompactFolderVariable, SvgOutput.Stylesheet), (StmSvgs.CompactAttributeFolderVariable, SvgOutput.Attributes) })
		{
			if (Environment.GetEnvironmentVariable(variable) is not { Length: > 0 } folder)
			{
				continue;
			}

			var result = StmSvgs.Write(CorpusCheck.CorpusRoot, new StmSvgs.Drawing(output, compact: true), folder, StmSvgs.CasesFromEnvironment());
			Mockups.MockupSvgs.Write(folder, output, compact: true).Should().BeGreaterThan(0);
			Figures.FigureSvgs.Write(folder, output, compact: true).Should().BeGreaterThan(0);

			result.Written.Should().BeGreaterThan(0);
			result.AcceptedWithoutSvg.Should().BeEmpty($"accepted without an SVG:\n{string.Join('\n', result.AcceptedWithoutSvg)}");
		}
	}
}
