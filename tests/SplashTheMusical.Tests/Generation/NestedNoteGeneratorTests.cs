using CsCheck;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="NestedNoteGenerator"/> puts one note and two above the statements of each type, and leaves documents without any.</summary>
public class NestedNoteGeneratorTests
{
	[VerifyTest]
	public void TheDocumentsOfEachTypeHaveNotesOnTheirStatements()
	{
		Check(KanbanGenerator.Document);
		Check(MindmapGenerator.Document);
		Check(TreeViewGenerator.Document);
		Check(IshikawaGenerator.Document);
		Check(EventModelingGenerator.Document);
		Check(ZenUmlGenerator.Document);
	}

	private static void Check<T>(Gen<T> documents)
		where T : MermaidDocument
	{
		var (none, one, two) = (0, 0, 0);
		documents.Sample(
			document =>
			{
				var counts = NestedNoteParts.Of(document).Select(p => p.Annotations.Count).ToList();
				_ = Interlocked.Add(ref one, counts.Count(c => c == 1));
				_ = Interlocked.Add(ref two, counts.Count(c => c == 2));
				_ = Interlocked.Add(ref none, counts.Count > 0 && counts.TrueForAll(c => c == 0) ? 1 : 0);
			},
			iter: 300);

		new[] { none, one, two }.Min().Should().BeGreaterThan(0, typeof(T).Name);
	}
}
