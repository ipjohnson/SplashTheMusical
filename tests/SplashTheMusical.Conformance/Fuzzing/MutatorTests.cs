using SplashTheMusical.Conformance.Fuzzing;

namespace SplashTheMusical.Conformance;

public class MutatorTests
{
	[VerifyTest]
	[Row("flowchart LR\n  A-->B\r\n  B[\"x y\"]~~~C;")]
	[Row("")]
	[Row("graph TD\n  A((😀)) -.-> B{{b}}\r")]
	public void SplitsASourceIntoTokensThatJoinBackToIt(string source)
	{
		string.Concat(SourceTokens.Split(source).Select(t => t.Text)).Should().Be(source);
		string.Concat(SourceTokens.Lines(source)).Should().Be(source);
	}

	[VerifyTest]
	public void SplitsArrowsBracketsWordsAndLineBreaks()
	{
		var tokens = SourceTokens.Split("A-->B[x]\r\n");

		var joined = string.Join(",", tokens.Select(t => $"{t.Kind}:{Mutator.Escape(t.Text)}"));
		joined.Should().Be("Word:A,Arrow:-->,Word:B,Bracket:[,Word:x,Bracket:],Newline:\\r\\n");
	}

	[VerifyTest]
	public void MakesTheSameSourceFromTheSameSeedAndIndex()
	{
		const string Source = "flowchart LR\n  A-->B\n  B-->C[c]\n";

		var first = Enumerable.Range(0, 50).Select(i => Mutator.Mutate(Source, FuzzRandom.For(7, i))).ToList();
		var second = Enumerable.Range(0, 50).Select(i => Mutator.Mutate(Source, FuzzRandom.For(7, i))).ToList();

		string.Join("|", first).Should().Be(string.Join("|", second));
		first.Distinct(StringComparer.Ordinal).Count().Should().BeGreaterThan(40);
		first.Count(m => m != Source).Should().BeGreaterThan(45);
	}

	[VerifyTest]
	public void ChangesAnArrowToAnotherArrow()
	{
		for (var i = 0; i < 20; i++)
		{
			var mutated = Mutator.Apply("A-->B", MutatorEdit.ChangeArrow, FuzzRandom.For(1, i));

			mutated[0].Should().Be('A');
			mutated[^1].Should().Be('B');
			Mutator.Arrows.Should().Contain(mutated[1..^1]);
		}
	}

	[VerifyTest]
	public void ChangesABracketToAnotherBracket()
	{
		for (var i = 0; i < 20; i++)
		{
			var mutated = Mutator.Apply("A[x]", MutatorEdit.ChangeBracket, FuzzRandom.For(1, i));

			var changed = mutated.StartsWith("A[x", StringComparison.Ordinal)
				? mutated[3..]
				: mutated[1..mutated.IndexOf('x', StringComparison.Ordinal)];
			Mutator.Brackets.Should().Contain(changed);
		}
	}

	[VerifyTest]
	public void InsertsAnArrowWhenTheSourceHasNone()
	{
		var mutated = Mutator.Apply("A B", MutatorEdit.ChangeArrow, FuzzRandom.For(3, 0));

		Mutator.Arrows.Any(a => mutated.Contains(a, StringComparison.Ordinal)).Should().BeTrue();
	}

	[VerifyTest]
	[Row(MutatorEdit.InsertWhitespace)]
	[Row(MutatorEdit.InsertComment)]
	[Row(MutatorEdit.InsertLineBreak)]
	public void InsertsTextWithoutLosingAnyOfTheSource(MutatorEdit edit)
	{
		var mutated = Mutator.Apply("A-->B", edit, FuzzRandom.For(5, (int)edit));
		var inserted = edit switch
		{
			MutatorEdit.InsertWhitespace => Mutator.Whitespace,
			MutatorEdit.InsertComment => Mutator.Comments,
			_ => Mutator.LineBreaks,
		};

		inserted.Any(text => RemoveOnce(mutated, text) == "A-->B").Should().BeTrue();
	}

	[VerifyTest]
	public void DeletesDuplicatesAndSwapsTokens()
	{
		var deleted = Mutator.Apply("A --> B", MutatorEdit.Delete, FuzzRandom.For(2, 0));
		var duplicated = Mutator.Apply("A --> B", MutatorEdit.Duplicate, FuzzRandom.For(2, 0));
		var swapped = Mutator.Apply("A --> B", MutatorEdit.Swap, FuzzRandom.For(2, 1));

		SourceTokens.Split(deleted).Should().HaveCount(4);
		SourceTokens.Split(duplicated).Count.Should().BeGreaterThanOrEqualTo(5);
		string.Concat(swapped.Order()).Should().Be(string.Concat("A --> B".Order()));
	}

	private static string RemoveOnce(string text, string part)
	{
		var at = text.IndexOf(part, StringComparison.Ordinal);
		return at < 0 ? text : text.Remove(at, part.Length);
	}
}
