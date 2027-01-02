using CsCheck;
using SplashTheMusical.Diagrams.Git;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random git graphs: a direction, a title, the accessibility statements, and commits, branches, checkouts, merges and
/// cherry-picks with every option. Each step proposes a statement on the names and ids made so far, and the document
/// keeps it only when <see cref="GitDb"/> accepts it, so mermaid.js's db runs every document. Branch names are
/// references, which the writer leaves unquoted, or text, which it quotes. Text has quotes, backslashes, line breaks and
/// entity codes, and no <c>&lt;</c>, which <c>sanitizeText</c> could change, and no <c>%</c>, which
/// <c>removeDirectives</c> could take out. Commit ids are not reused, so no commit replaces another.
/// Every second graph has annotations.
/// </summary>
public static class GitGenerator
{
	private static readonly string[] References = ["develop", "feature/a-1", "1.0.1", "release_2", "x.y", "commits", "hotfix"];

	private static readonly string[] Ids = ["A", "B", "ZERO", "1-111", "init"];

	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string> Text = GenText.Label.Select(t => GenText.Without(t, "<%"));

	private static readonly Gen<GitCommitType?> Type = Gen.Frequency(
		(3, Gen.Const((GitCommitType?)null)),
		(1, Gen.OneOf(Gen.Const(GitCommitType.Normal), Gen.Const(GitCommitType.Reverse), Gen.Const(GitCommitType.Highlight)).Select(t => (GitCommitType?)t)));

	/// <summary>An operation, a choice among the names or ids, a text, tags, a type and a flag.</summary>
	private static readonly Gen<(int Op, int Pick, string Text, List<string> Tags, GitCommitType? Type, bool Flag)> Step =
		Gen.Select(Gen.Int[0, 9], Gen.Int[0, 15], Text, Text.List[0, 2], Type, Gen.Bool);

	public static Gen<GitDocument> Document { get; } =
		Gen.Select(
			Gen.OneOf(Gen.Const((GitDirection?)null), Gen.Const((GitDirection?)GitDirection.LR), Gen.Const((GitDirection?)GitDirection.TB), Gen.Const((GitDirection?)GitDirection.BT)),
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Step.List[0, 30],
			(direction, title, accTitle, accDescr, steps) => new GitDocument
			{
				Direction = direction,
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = accDescr,
				Statements = Statements(steps),
			})
			.SelectMany(document => Gen.Select(Gen.UInt, GenText.Line, (seed, text) => Annotated(document, seed, text)));

	/// <summary>The graph with annotations the parser refuses none of, on every second seed.</summary>
	private static GitDocument Annotated(GitDocument document, uint seed, string text)
	{
		if (seed % 2 == 0)
		{
			return document;
		}

		var random = new Random((int)seed);
		document.DiagramAnnotations = Pick(random, new("subtitle", text), new("about", text), new("look", "mermaid"), new("note", text), new("source", text));
		foreach (var statement in document.Statements)
		{
			statement.Annotations = statement switch
			{
				GitBranch => Pick(random, new("about", text), new("note", text), new("note", "Ask @ada first")),
				GitCheckout => Pick(random, new MermaidAnnotation("note", text)),
				_ => Pick(random, new("date", random.Next(2) == 0 ? "2028-02-29" : "2027-02-09 23:59"), new("note", text), new("note", "Who: \"Ada\" #1")),
			};
		}

		return document;
	}

	private static MermaidAnnotation[] Pick(Random random, params MermaidAnnotation[] annotations) => [.. annotations.Where(_ => random.Next(3) == 0)];

	private static List<GitStatement> Statements(List<(int Op, int Pick, string Text, List<string> Tags, GitCommitType? Type, bool Flag)> steps)
	{
		var statements = new List<GitStatement>();
		var branches = new List<string> { GitDb.MainBranch };
		var ids = new List<string>();
		var db = GitDb.Start();
		try
		{
			foreach (var (op, pick, text, tags, type, flag) in steps)
			{
				var proposed = Propose(op, pick, text, tags, type, flag, branches, ids, ref db);
				if (proposed is null || db.Apply(proposed, statements.Count) is not null)
				{
					continue;
				}

				statements.Add(proposed);
				switch (proposed)
				{
					case GitBranch branch:
						branches.Add(branch.Name);
						break;
					case GitCommit { Id: { Length: > 0 } id }:
						ids.Add(id);
						break;
					case GitMerge { Id: { Length: > 0 } id }:
						ids.Add(id);
						break;
				}
			}
		}
		finally
		{
			db.Dispose();
		}

		return statements;
	}

	private static GitStatement? Propose(int op, int pick, string text, List<string> tags, GitCommitType? type, bool flag, List<string> branches, List<string> ids, ref GitDb db)
	{
		string? NewId()
		{
			var id = pick < 6 ? null : pick < 11 ? Ids[pick - 6] : text;
			return id is null || ids.Contains(id) ? null : id;
		}

		switch (op)
		{
			case <= 3:
				var commit = new GitCommit { Id = NewId(), Message = flag ? text : null, Type = type, Tags = [.. tags] };
				return commit;
			case 4:
				return new GitBranch(pick < References.Length ? References[pick] : pick < 12 ? branches[0] + pick : text) { Order = flag ? pick : null };
			case 5 or 6:
				return new GitCheckout(branches[pick % branches.Count]);
			case 7:
				return new GitMerge(branches[pick % branches.Count]) { Id = flag ? NewId() : null, Type = type, Tags = [.. tags] };
			default:
				if (ids.Count == 0)
				{
					return null;
				}

				var source = ids[pick % ids.Count];
				var cherryPick = new GitCherryPick { Id = source, Parent = ParentOf(source, flag, ref db) };
				if (tags.Count > 0 && flag)
				{
					cherryPick.Tags.AddRange(tags);
				}
				else if (pick % 5 == 0)
				{
					cherryPick.Tags.Add("");
				}

				return cherryPick;
		}
	}

	/// <summary>A given parent id of the commit <paramref name="id"/>, for a merge or when <paramref name="flag"/> is set.</summary>
	private static string? ParentOf(string id, bool flag, ref GitDb db)
	{
		var commits = db.Commits;
		for (var seq = commits.Length - 1; seq >= 0; seq--)
		{
			if (db.IdOf(commits[seq].Id) == id && db.IsKept(seq))
			{
				if (commits[seq].Kind != GitCommitKind.Merge && !flag)
				{
					return null;
				}

				return db.IdOf(commits[seq].OtherParent) ?? db.IdOf(commits[seq].Parent);
			}
		}

		return null;
	}
}
