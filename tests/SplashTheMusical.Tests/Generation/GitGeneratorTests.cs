using CsCheck;
using SplashTheMusical.Diagrams.Git;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="GitGenerator"/> reaches every direction, statement and option, branch names written as references and as
/// strings, and the db's merge and cherry-pick commits, and makes only documents the db accepts.
/// </summary>
public class GitGeneratorTests
{
	[VerifyTest]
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

				if (document.DiagramAnnotations.Count == 0 && document.Statements.TrueForAll(s => s.Annotations.Count == 0))
				{
					parts.Add("no annotation");
				}

				parts.AddRange(document.DiagramAnnotations.Select(a => $"@{a.Word} above the keyword line"));
				foreach (var statement in document.Statements)
				{
					parts.AddRange(Parts(statement));
					parts.AddRange(statement.Annotations.Select(a => $"@{a.Word} above a {statement.GetType().Name}"));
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
		seen.ToList().Should().Contain("direction none").And.Contain("direction LR").And.Contain("direction TB").And.Contain("direction BT").And.Contain("no title").And.Contain("empty title").And.Contain("title").And.Contain("accTitle").And.Contain("accDescr").And.Contain("accDescr block").And.Contain("commit").And.Contain("commit id").And.Contain("commit msg").And.Contain("commit tag").And.Contain("commit type").And.Contain("branch reference").And.Contain("branch string").And.Contain("branch order").And.Contain("checkout").And.Contain("merge").And.Contain("merge id").And.Contain("merge tag").And.Contain("merge type").And.Contain("cherry-pick").And.Contain("cherry-pick parent").And.Contain("cherry-pick tag").And.Contain("cherry-pick empty tag").And.Contain("db Normal").And.Contain("db Reverse").And.Contain("db Highlight").And.Contain("db Merge").And.Contain("db CherryPick")
			.And.Contain("no annotation").And.Contain("@about above the keyword line").And.Contain("@about above a GitBranch").And.Contain("@date above a GitCommit").And.Contain("@date above a GitMerge").And.Contain("@date above a GitCherryPick").And.Contain("@note above a GitCheckout");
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
