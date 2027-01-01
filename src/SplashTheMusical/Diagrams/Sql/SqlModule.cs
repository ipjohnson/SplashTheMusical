using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Rendering;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.Sql;

/// <summary>
/// The module of the diagram type <c>sql</c>, STM's own: the tables of a SQL file, drawn as an ER diagram.
/// <see cref="SqlEntities"/> maps the tables onto an <see cref="ErDocument"/>, and <see cref="ErModule"/> lays it out,
/// styles it, draws it and animates it.
/// </summary>
internal sealed class SqlModule : DiagramModule<SqlDocument, ErLayout>
{
	/// <summary>The instance of <see cref="SchemaModules.Sql"/>.</summary>
	internal static SqlModule Instance { get; } = new();

	private static ErModule Er => ErModule.Instance;

	public override string DiagramType => SqlDocument.Type;

	internal override bool Animated => true;

	public override bool Detect(ReadOnlySpan<char> text) => KeywordLine.Starts(text, SqlDocument.Type);

	protected override SqlDocument? AsDocument(MermaidDocument document) => document as SqlDocument;

	protected override ErLayout? AsLayout(DiagramLayout layout) => layout as ErLayout;

	public override SqlDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) => SqlReader.Read(source, context);

	public override void Write(SqlDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		output.Append(SqlDocument.Type).Append('\n').Append(document.Text);
	}

	public override ErLayout Layout(SqlDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		return Er.Layout(Drawn(document), context);
	}

	public override void Render(SqlDocument document, ErLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		Er.Render(document.Entities, layout, svg, context);
	}

	internal override IReadOnlyList<CssRule> StyleRules(MermaidConfig config) => Er.StyleRules(config);

	internal override AnimationScope AnimationScope(MermaidDocument document) => Er.AnimationScope(EntitiesOf(document));

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => Er.NaturalOrder(EntitiesOf(document), scope, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => Er.Auto(EntitiesOf(document), scope);

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => Er.Target(layout, context, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => Er.Place(layout, element);

	/// <summary>The entities with the title and the config of <paramref name="document"/>, which its front matter sets after the parse.</summary>
	private static ErDocument Drawn(SqlDocument document) => document.CopyPreambleTo(new ErDocument { Statements = document.Entities.Statements });

	private static ErDocument EntitiesOf(MermaidDocument document) => ((SqlDocument)document).Entities;
}
