namespace SplashTheMusical.Conformance;

/// <summary>Turns a source into the facts the oracle writes for it, so the comparer can diff the two.</summary>
public interface IFactsProvider
{
	/// <summary>The name the comparison results carry.</summary>
	string Name { get; }

	/// <param name="source">The case's text as it is on disk.</param>
	CaseFacts Facts(string source);

	/// <summary>The facts of a corpus case, which a provider may draw with what the oracle seeds from the case's name.</summary>
	/// <param name="name">The case's path below the corpus without <c>.mmd</c>, such as <c>flowchart/basic</c>.</param>
	CaseFacts Facts(string source, string name) => Facts(source);
}
