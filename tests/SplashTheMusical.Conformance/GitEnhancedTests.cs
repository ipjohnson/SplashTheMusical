using System.Collections.Concurrent;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of a git graph draws every case of corpus/git that mermaid.js draws, in both outputs and in every
/// look. No label, name or tag touches another one, a commit or a line, and every commit is joined with its parents.
/// </summary>
public class GitEnhancedTests
{
	[VerifyTest]
	public void EveryCaseDrawsInEveryLookWithLabelsThatTouchNothing()
	{
		var looks = new List<(IDiagramLook Look, string Background)> { (EnhancedGitLook.Instance, "#ffffff") };
		looks.AddRange(StmLook.All.Select(l => ((IDiagramLook)new EnhancedGitLook("enhanced-" + l.Name, l), l.Background)));
		var hosts = looks.ConvertAll(l => (Host: new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited, Look = l.Look.Name }, looks: [l.Look]), l.Look.Name, l.Background));
		var problems = new ConcurrentQueue<string>();
		var drawn = 0;
		Parallel.ForEach(CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("git/", StringComparison.Ordinal)), name =>
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (new StmSvgs.StylesheetOutput().Facts(source).Svg is null)
			{
				return;
			}

			Interlocked.Increment(ref drawn);

			// The background of a theme that the source names is not the look's.
			var hasTheme = source.Contains("theme", StringComparison.Ordinal);
			foreach (var (host, look, background) in hosts)
			{
				var document = (GitDocument)host.Parse(source)!;
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var picture = new GitPicture(host.RenderSvg(document, new RenderOptions { Output = output }), hasTheme ? null : background);
					foreach (var problem in picture.Problems().Concat(picture.SourceProblems(document, !IsOff(source, "showBranches"), !IsOff(source, "showCommitLabel"))))
					{
						problems.Enqueue($"{name} in {look}, {output}: {problem}");
					}
				}
			}
		});

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Order(StringComparer.Ordinal).Take(60))}");
		drawn.Should().BeGreaterThan(0);
	}

	/// <summary>Whether the config of a source turns an option off, in the front matter or in a directive.</summary>
	private static bool IsOff(string source, string option) =>
		source.Contains($"'{option}': false", StringComparison.Ordinal) || source.Split('\n').Any(line => line.Trim() == option + ": false");
}
