using CsCheck;
using SplashTheMusical.Diagrams.Cynefin;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random Cynefin diagrams: a title, the accessibility statements, domain blocks with and without items, some of a
/// domain that has a block already, and transitions with and without a label, some from a domain to itself. Labels
/// have quotes, backslashes, line breaks and entity codes, which the writer escapes or keeps, and no HTML tag but
/// <c>&lt;br&gt;</c>, because mermaid.js rewrites a tag's attributes before it parses. A label with <c>%%</c> loses every
/// <c>%</c>, because <c>removeDirectives</c> takes <c>%%{</c> and the text after it out.
/// </summary>
public static class CynefinGenerator
{
	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string> Label = Gen.Frequency(
		(8, GenText.Label.Select(GenText.WithoutTags).Select(WithoutDirectives)),
		(1, Gen.Const("")));

	private static readonly Gen<CynefinDomain> Domain = Gen.Enum<CynefinDomain>();

	private static readonly Gen<CynefinDomainBlock> Block =
		Gen.Select(Domain, Label.List[0, 4], (domain, items) => new CynefinDomainBlock { Domain = domain, Items = items });

	private static readonly Gen<CynefinTransition> Transition =
		Gen.Select(Domain, Domain, Label.OrNull(), (from, to, label) => new CynefinTransition { From = from, To = to, Label = label });

	public static Gen<CynefinDocument> Document { get; } =
		Gen.Select(
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Block.List[0, 7],
			Transition.List[0, 6],
			(title, accTitle, accDescr, domains, transitions) => new CynefinDocument
			{
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = accDescr,
				Domains = domains,
				Transitions = transitions,
			});

	private static string WithoutDirectives(string label) =>
		label.Contains("%%", StringComparison.Ordinal) ? GenText.Without(label, "%") : label;
}
