using System.Text;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.Data;

/// <summary>
/// STM's own data documents: a keyword line <c>json</c>, <c>yaml</c> or <c>toml</c>, then the document, drawn as an
/// outline whose rows open in place. mermaid.js has no such type. <see cref="DataLevels"/> maps the document onto the
/// levels, and <see cref="LevelModule{TDocument}"/> draws them.
/// </summary>
internal sealed class DataModule : LevelModule<DataDocument>
{
	internal const string Type = "data";

	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static DataModule Instance { get; } = new();

	public override string DiagramType => Type;

	/// <summary>Whether the text starts with a keyword, <c>json</c>, <c>yaml</c> or <c>toml</c>, that ends at a space or the end.</summary>
	public override bool Detect(ReadOnlySpan<char> text) =>
		(text.StartsWith("json", StringComparison.Ordinal) || text.StartsWith("yaml", StringComparison.Ordinal) || text.StartsWith("toml", StringComparison.Ordinal))
		&& (text.Length == 4 || char.IsWhiteSpace(text[4]));

	protected override DataDocument? AsDocument(MermaidDocument document) => document as DataDocument;

	public override DataDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return DataReader.Read(source, context);
	}

	public override void Write(DataDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append(DataDocument.Keyword(document.Format)).Append('\n').Append(document.Text);
		if (document.Text.Length > 0 && document.Text[^1] != '\n')
		{
			output.Append('\n');
		}
	}

	protected override bool HasOutline => true;

	/// <exception cref="MermaidParseException">A document a host built has text its format's reader refuses.</exception>
	protected override LevelTree Tree(DataDocument document, ResourceLimits limits, Checkpoint checkpoint) =>
		DataLevels.Tree(document.Tree ?? Read(document, limits, checkpoint), document.Format, outline: true);

	/// <exception cref="MermaidParseException">A document a host built has text its format's reader refuses.</exception>
	protected override LevelTree Tree(DataDocument document, LevelFrame frame, bool outline, ResourceLimits limits, Checkpoint checkpoint) =>
		DataLevels.Tree(document.Tree ?? Read(document, limits, checkpoint), document.Format, outline);

	private static DataTree Read(DataDocument document, ResourceLimits limits, Checkpoint checkpoint)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		return DataReader.ReadTree(document.Format, document.Text, 1, limits, checkpoint, diagnostics)
			?? throw new MermaidParseException(diagnostics);
	}
}
