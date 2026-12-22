namespace SplashTheMusical.Viewer;

/// <summary>How <see cref="SourceClassifier"/> reads the body of a diagram type, after its type line.</summary>
internal enum SourceBody
{
	/// <summary>Words, operators, punctuation, strings, numbers, comments and directives, as the type's table lists them.</summary>
	Lines,

	/// <summary>A flowchart's statements, shapes, arrows, edge labels, class names, shape blocks and style lists.</summary>
	Flowchart,

	/// <summary>A mockup's YAML body: its keys, selectors, attributes and values, and the CSS of its <c>style</c> blocks.</summary>
	Mockup,
}

/// <summary>
/// What <see cref="SourceClassifier"/> knows of one diagram type: the keywords of its type line, how its body is read,
/// and the words, operators and punctuation of that body.
/// </summary>
internal sealed class SourceTable
{
	public SourceTable(string[] types, SourceBody body, string[] keywords, string[] operators, string punctuation, bool wordsAreIds)
	{
		Types = types;
		Body = body;
		Keywords = keywords;
		Operators = operators;
		Punctuation = punctuation;
		WordsAreIds = wordsAreIds;
	}

	/// <summary>The keywords of the type line that choose this table, each matched as a whole word.</summary>
	public string[] Types { get; }

	public SourceBody Body { get; }

	/// <summary>The words that are <see cref="SourceKind.Keyword"/>, matched case-sensitively as whole words.</summary>
	public string[] Keywords { get; }

	/// <summary>The operators of <see cref="SourceBody.Lines"/>, each tried in this order, so a longer one comes before its prefix.</summary>
	public string[] Operators { get; }

	/// <summary>The characters that are <see cref="SourceKind.Punctuation"/> in <see cref="SourceBody.Lines"/>.</summary>
	public string Punctuation { get; }

	/// <summary>Whether a word that is not a keyword is <see cref="SourceKind.Id"/> in <see cref="SourceBody.Lines"/>. Otherwise it has no span.</summary>
	public bool WordsAreIds { get; }
}

/// <summary>
/// The tables of <see cref="SourceClassifier"/>, one per diagram type. A type without one is read with
/// <see cref="Fallback"/>, which knows strings, numbers, comments and directives and nothing else.
/// </summary>
internal static class SourceTables
{
	/// <summary>The keywords of a flowchart, from the rules of <c>FlowchartLexer</c>, with the directions of the type line and of <c>direction</c>.</summary>
	public static readonly string[] FlowchartKeywords = BuildFlowchartKeywords();

	/// <summary>The keys of a mockup's body: those <c>MockupParser.BodyKeyTable</c> lists, and <c>components</c> and <c>use</c>.</summary>
	public static readonly string[] MockupBodyKeys = BuildMockupBodyKeys();

	public static readonly SourceTable Fallback = new([], SourceBody.Lines, [], [], "", false);

	public static readonly SourceTable[] All = BuildAll();

	private static string[] BuildFlowchartKeywords() =>
	[
		"subgraph", "end", "direction", "classDef", "class", "style", "linkStyle", "click", "call", "href", "default",
		"interpolate", "accTitle", "accDescr", "TB", "TD", "BT", "RL", "LR", "_self", "_blank", "_parent", "_top",
	];

	private static string[] BuildMockupBodyKeys() => ["body", "style", "preset", "canvas", "states", "data", "fill", "components", "use"];

	private static SourceTable[] BuildAll() =>
	[
		new(["flowchart", "graph", "flowchart-elk", "swimlane-beta"], SourceBody.Flowchart, FlowchartKeywords, [], "", true),
		new(["mockup"], SourceBody.Mockup, MockupBodyKeys, [], "", false),
	];

	/// <summary>The table whose <see cref="SourceTable.Types"/> holds the word of <paramref name="text"/> at <paramref name="start"/>, or <see cref="Fallback"/>.</summary>
	public static SourceTable For(string text, int start, int length)
	{
		foreach (var table in All)
		{
			if (SourceScan.IsAny(text, start, length, table.Types))
			{
				return table;
			}
		}

		return Fallback;
	}
}
