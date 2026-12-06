using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Git;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="GitGenerator"/> reaches every direction, statement and option, branch names written as references and as
/// strings, and the db's merge and cherry-pick commits, and makes only documents the db accepts.
/// </summary>
public class GitGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var refused = 0;
		GitGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string> { "direction " + (document.Direction?.ToString() ?? "none") };
				parts.Add(document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" });
				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is { } description)
				{
					parts.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr block" : "accDescr");
				}

				foreach (var statement in document.Statements)
				{
					parts.AddRange(Parts(statement));
				}

				try
				{
					var data = GitData.Build(document);
					parts.AddRange(data.Commits.Select(c => "db " + c.Kind));
				}
				catch (ArgumentException)
				{
					Interlocked.Increment(ref refused);
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3000);

		refused.Should().Be(0);
		seen.Should().Contain(
		[
			"direction none", "direction LR", "direction TB", "direction BT", "no title", "empty title", "title", "accTitle",
			"accDescr", "accDescr block", "commit", "commit id", "commit msg", "commit tag", "commit type", "branch reference",
			"branch string", "branch order", "checkout", "merge", "merge id", "merge tag", "merge type", "cherry-pick",
			"cherry-pick parent", "cherry-pick tag", "cherry-pick empty tag", "db Normal", "db Reverse", "db Highlight",
			"db Merge", "db CherryPick",
		]);
	}

	private static IEnumerable<string> Parts(GitStatement statement)
	{
		switch (statement)
		{
			case GitCommit commit:
				yield return "commit";
				if (commit.Id is not null)
				{
					yield return "commit id";
				}

				if (commit.Message is not null)
				{
					yield return "commit msg";
				}

				if (commit.Tags.Count > 0)
				{
					yield return "commit tag";
				}

				if (commit.Type is not null)
				{
					yield return "commit type";
				}

				break;
			case GitBranch branch:
				yield return GitLexer.IsReference(branch.Name) ? "branch reference" : "branch string";
				if (branch.Order is not null)
				{
					yield return "branch order";
				}

				break;
			case GitCheckout:
				yield return "checkout";
				break;
			case GitMerge merge:
				yield return "merge";
				if (merge.Id is not null)
				{
					yield return "merge id";
				}

				if (merge.Tags.Count > 0)
				{
					yield return "merge tag";
				}

				if (merge.Type is not null)
				{
					yield return "merge type";
				}

				break;
			case GitCherryPick cherryPick:
				yield return "cherry-pick";
				if (cherryPick.Parent is not null)
				{
					yield return "cherry-pick parent";
				}

				if (cherryPick.Tags.Count > 0)
				{
					yield return cherryPick.Tags.All(t => t.Length == 0) ? "cherry-pick empty tag" : "cherry-pick tag";
				}

				break;
		}
	}
}
