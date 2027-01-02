using CsCheck;
using SplashTheMusical.Diagrams.Class;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// The coverage of <see cref="ClassGenerator"/>: every statement, every relation end and line, every interaction, the
/// forms of a class statement, nested namespaces and hard text.
/// </summary>
public class ClassGeneratorTests
{
	private static readonly Lazy<List<ClassDocument>> Sample = new(() =>
	{
		var documents = new List<ClassDocument>();
		ClassGenerator.Document.Sample(d => { lock (documents) { documents.Add(d); } }, iter: 5_000);
		return documents;
	});

	private static readonly Lazy<List<ClassStatement>> Statements = new(() => [.. Sample.Value.SelectMany(d => All(d.Statements))]);

	[VerifyTest]
	public void TheDocumentsUseEveryStatement() =>
		VerifyEquivalent(
			Statements.Value.Select(s => s.GetType()).ToHashSet(),
			typeof(ClassStatement).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(ClassStatement)) && !t.IsAbstract).ToHashSet());

	[VerifyTest]
	public void TheRelationsUseEveryEndAndLine()
	{
		var relations = Statements.Value.OfType<ClassRelation>().ToList();
		VerifyEquivalent(relations.Select(r => r.FromEnd).ToHashSet(), Enum.GetValues<ClassRelationEnd>().ToHashSet());
		VerifyEquivalent(relations.Select(r => r.ToEnd).ToHashSet(), Enum.GetValues<ClassRelationEnd>().ToHashSet());
		VerifyEquivalent(relations.Select(r => r.Line).ToHashSet(), Enum.GetValues<ClassLineStyle>().ToHashSet());
		relations.Where(r => r.FromCardinality != null && r.ToCardinality != null && r.Label != null).Should().NotBeEmpty();
	}

	[VerifyTest]
	public void TheInteractionsUseEveryKind()
	{
		var interactions = Statements.Value.OfType<ClassInteraction>().ToList();
		VerifyEquivalent(interactions.Select(i => i.Kind).ToHashSet(), Enum.GetValues<ClassInteractionKind>().ToHashSet());
		interactions.Where(i => i.Tooltip != null && i.LinkTarget != null).Should().NotBeEmpty();
		interactions.Where(i => i.Arguments != null).Should().NotBeEmpty();
	}

	[VerifyTest]
	public void TheClassesUseEveryFormAndName()
	{
		var definitions = Statements.Value.OfType<ClassDefinition>().ToList();
		definitions.Where(d => d.Label != null && d.CssClass != null && d.Members != null && d.Members.Count == 0).Should().NotBeEmpty();
		definitions.Where(d => d.Annotation != null && d.Members != null && d.Members.Count > 1).Should().NotBeEmpty();
		definitions.Where(d => d.Members != null && d.Members.Any(m => m.Contains(')', StringComparison.Ordinal))).Should().NotBeEmpty();
		definitions.Select(d => d.Name).Should().Contain("List~int~").And.Contain("my class").And.Contain("Ünïcödé");
	}

	[VerifyTest]
	public void TheNamespacesNest() =>
		Statements.Value.OfType<ClassNamespace>()
			.Where(n => n.Statements.OfType<ClassNamespace>().Any(m => m.Statements.OfType<ClassNamespace>().Any()))
			.Should().NotBeEmpty("a namespace holds a namespace that holds a namespace");

	[VerifyTest]
	public void TheNotesStandAboveEveryStatementThatDrawsAPart()
	{
		VerifyEquivalent(
			Statements.Value.Where(s => s.Annotations.Count > 0).Select(s => s.GetType()).ToHashSet(),
			Statements.Value.Select(s => s.GetType()).Where(t => t != typeof(ClassDirection) && t != typeof(ClassStyleDefinition)).ToHashSet());
		Statements.Value.OfType<ClassDefinition>().Where(d => d.MemberAnnotations is { Count: > 1 }).Should().NotBeEmpty();
		Statements.Value.OfType<ClassNamespace>().SelectMany(n => n.Statements).Where(s => s.Annotations.Count > 1).Should().NotBeEmpty();
		Sample.Value.Where(d => d.DiagramAnnotations.Count == 0 && All(d.Statements).All(s => s.Annotations.Count == 0)).Should().NotBeEmpty();
	}

	[VerifyTest]
	public void TheTextHoldsHardCharacters()
	{
		var quoted = Statements.Value.OfType<ClassNote>().Select(n => n.Text)
			.Concat(Statements.Value.OfType<ClassDefinition>().Select(d => d.Label).OfType<string>()).ToList();
		foreach (var text in new[] { "'", "[", "]", "{", "}", "#quot;", "&amp;", "<br>", "\n", "日本語", "😀" })
		{
			quoted.Where(label => label.Contains(text, StringComparison.Ordinal)).Should().NotBeEmpty($"a quoted text holds {text}");
		}

		VerifyEquivalent(Sample.Value.Select(d => d.Keyword).ToHashSet(), new HashSet<string> { "classDiagram", "classDiagram-v2" });
		Sample.Value.Where(d => d.AccessibilityTitle != null && d.AccessibilityDescription != null && d.AccessibilityDescription.Contains('\n')).Should().NotBeEmpty();
	}

	/// <summary>
	/// The document of the seed CI's macOS run failed on. Its member <c>Duck : *ß&lt;Node</c> lost a parenthesis, colon or
	/// semicolon after the tags were removed, and mermaid.js's <c>cleanupText</c> read the <c>&lt;Node</c> as a tag up to the
	/// <c>&gt;</c> of a later class label, rewriting the <c>="</c> on the way to <c>='</c>.
	/// </summary>
	[VerifyTest]
	public void TheTextAfterAColonHoldsNoTag() =>
		DocumentGenerators.Named("class").Documents.Sample(document => RoundTripPropertyTests.AssertRoundTrips(document), seed: "fXwAV48Tlua8", iter: 1, threads: 1);

	// mermaid.js 12.3.0 refused random/class/class-0018 of CI's oracle round trip, whose label was "😀  <br>  <br>".
	[VerifyTest]
	public void NoClassLabelHasOnlyWhitespaceBetweenTwoLineBreaks()
	{
		foreach (var label in Statements.Value.OfType<ClassDefinition>().Select(d => d.Label).OfType<string>())
		{
			label.Should().Be(GenText.WithoutBlankBreaks(label), "mermaid.js fails to draw the class");
		}
	}

	private static IEnumerable<ClassStatement> All(List<ClassStatement> statements) =>
		statements.SelectMany(s => s is ClassNamespace n ? [s, .. All(n.Statements)] : new[] { s });
}
