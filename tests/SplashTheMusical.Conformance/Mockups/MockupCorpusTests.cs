using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Mockups;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance.Mockups;

/// <summary>
/// The cases of <c>corpus/mockup</c>, each a <c>.mockup</c> source with <c>.chromium.txt</c>, the boxes Chromium gives the
/// same tree as an HTML page. A case with states has a page, and so a file, for each state. <c>mise run mockup-oracle</c> writes the pages with <see cref="WritesThePagesWhenAsked"/>
/// and then Chromium's boxes with tools/oracle/mockup.mjs.
/// </summary>
public class MockupCorpusTests
{
	/// <summary>The folder <see cref="WritesThePagesWhenAsked"/> writes to, from the repository's root unless it is rooted.</summary>
	internal const string PagesVariable = "STM_MOCKUP_PAGES";

	/// <summary>How far, in pixels, an edge of one of STM's boxes may be from Chromium's.</summary>
	internal const double Tolerance = 0.25;

	private static string Corpus => Path.Combine(CorpusCheck.CorpusRoot, "mockup");

	private static List<string> Cases()
	{
		var names = new List<string>();
		foreach (var file in Directory.EnumerateFiles(Corpus, "*.mockup"))
		{
			names.Add(Path.GetFileNameWithoutExtension(file));
		}

		names.Sort(StringComparer.Ordinal);
		return names;
	}

	[VerifyTest]
	public void StmsBoxesAreChromiums()
	{
		var problems = new List<string>();
		var cases = Cases();
		foreach (var name in cases)
		{
			var document = Document(name);
			foreach (var (page, state) in Pages(name, document))
			{
				var file = Path.Combine(Corpus, page + ".chromium.txt");
				if (!File.Exists(file))
				{
					problems.Add($"{page}: no {page}.chromium.txt. Run mise run mockup-oracle.");
				}
				else if (Difference(Boxes(document, state), File.ReadAllLines(file)) is { } difference)
				{
					problems.Add($"{page}: {difference}");
				}
			}
		}

		cases.Should().NotBeEmpty();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EveryChromiumFileIsOfACasesPage()
	{
		var pages = new HashSet<string>(StringComparer.Ordinal);
		foreach (var name in Cases())
		{
			foreach (var (page, _) in Pages(name, Document(name)))
			{
				pages.Add(page);
			}
		}

		var strays = new List<string>();
		foreach (var file in Directory.EnumerateFiles(Corpus, "*.chromium.txt"))
		{
			var page = Path.GetFileName(file)[..^".chromium.txt".Length];
			if (!pages.Contains(page))
			{
				strays.Add(page);
			}
		}

		strays.Should().BeEmpty($"{string.Join('\n', strays)}");
	}

	[VerifyTest]
	public void ThePresetCasesAreOneTreeInEachPreset()
	{
		var clean = File.ReadAllText(Path.Combine(Corpus, "preset-clean.mockup"), Encoding.UTF8);
		var wireframe = File.ReadAllText(Path.Combine(Corpus, "preset-wireframe.mockup"), Encoding.UTF8);

		clean.Should().Contain("\npreset: clean\n");
		wireframe.Replace("\npreset: wireframe\n", "\npreset: clean\n", StringComparison.Ordinal).Should().Be(clean);
	}

	[VerifyTest]
	public void ADifferenceNamesTheFirstBoxThatIsOff()
	{
		string[] chromium = ["/ html 0 0 100 50", "/0 p 0 0 100 20", "/0 #text 0 2 40 16"];

		Difference(["/ html 0 0 100 50", "/0 p 0 0.2 100 20", "/0 #text 0 2 40.25 16"], chromium).Should().BeNull();
		Difference(["/ html 0 0 100 50", "/0 p 0 0 100 21", "/0 #text 0 2 40 16"], chromium).Should().Be("line 2: STM has '/0 p 0 0 100 21' and Chromium '/0 p 0 0 100 20'");
		Difference(["/ html 0 0 100 50", "/0 div 0 0 100 20", "/0 #text 0 2 40 16"], chromium).Should().StartWith("line 2:");
		Difference(["/ html 0 0 100 50"], chromium).Should().Be("STM has 1 boxes and Chromium 3");
	}

	[VerifyTest]
	[AllowNoChecks]
	public void WritesThePagesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(PagesVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		folder = Path.GetFullPath(folder, CorpusCheck.RepositoryRoot);
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		Directory.CreateDirectory(folder);
		foreach (var name in Cases())
		{
			var document = Document(name);
			foreach (var (page, state) in Pages(name, document))
			{
				File.WriteAllText(Path.Combine(folder, page + ".html"), MockupPage.Html(document, dark: false, state));
				File.WriteAllText(Path.Combine(folder, page + ".svg"), Mockup.Default.RenderSvg(document, new RenderOptions { State = state?.Name }));
				File.WriteAllLines(Path.Combine(folder, page + ".stm.txt"), Boxes(document, state));
			}
		}
	}

	private static MockupDocument Document(string name) =>
		(MockupDocument)Mockup.Default.Parse(File.ReadAllText(Path.Combine(Corpus, name + ".mockup"), Encoding.UTF8));

	/// <summary>The pages of a case: the case itself, or <c>case@state</c> for each state of a case that has states.</summary>
	private static List<(string Page, MockupState? State)> Pages(string name, MockupDocument document)
	{
		var pages = new List<(string, MockupState?)>();
		if (document.States.Count == 0)
		{
			pages.Add((name, null));
		}

		foreach (var state in document.States)
		{
			pages.Add(($"{name}@{state.Slug}", state));
		}

		return pages;
	}

	/// <summary>
	/// STM's boxes of a case in one state, on a canvas as tall as that state's own content, as Chromium's page of the
	/// state is. A render gives every state the height of the tallest, which <c>MockupRenderTests</c> holds.
	/// </summary>
	private static List<string> Boxes(MockupDocument document, MockupState? state)
	{
		var styles = Mockup.Default.ResolveStyles(document);
		var context = new DiagramRenderContext(styles.Config, "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Default);
		return MockupBoxes.Lines(MockupLayoutStep.Frame(document, new MockupCascade(document), state, MockupModule.RenderContext(context)));
	}

	/// <summary>What the first line of STM's boxes that is not Chromium's differs in, or <c>null</c> when every edge is within <see cref="Tolerance"/>.</summary>
	internal static string? Difference(IReadOnlyList<string> stm, IReadOnlyList<string> chromium)
	{
		if (stm.Count != chromium.Count)
		{
			return $"STM has {stm.Count} boxes and Chromium {chromium.Count}";
		}

		for (var i = 0; i < stm.Count; i++)
		{
			var ours = stm[i].Split(' ');
			var theirs = chromium[i].Split(' ');
			var same = ours.Length == theirs.Length && ours[0] == theirs[0] && ours[1] == theirs[1];
			for (var part = 2; same && part < ours.Length; part++)
			{
				same = ours[part] == theirs[part]
					|| (double.TryParse(ours[part], CultureInfo.InvariantCulture, out var a)
						&& double.TryParse(theirs[part], CultureInfo.InvariantCulture, out var b)
						&& Math.Abs(a - b) <= Tolerance);
			}

			if (!same)
			{
				return $"line {i + 1}: STM has '{stm[i]}' and Chromium '{chromium[i]}'";
			}
		}

		return null;
	}
}
