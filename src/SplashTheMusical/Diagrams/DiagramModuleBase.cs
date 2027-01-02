using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The base of <see cref="DiagramModule{TDocument, TLayout}"/>. Its internal members are what the core's own modules give
/// for animations, styles and strict styling. A module that overrides none of them answers with their defaults, which
/// play no animation block, add no rules and drop no styling.
/// </summary>
public abstract class DiagramModuleBase : IDiagramModule, IDiagramStyleRules
{
	public abstract string DiagramType { get; }

	public abstract bool Detect(ReadOnlySpan<char> text);

	public abstract MermaidDocument? ParseDocument(ReadOnlySpan<char> source, DiagramParseContext context);

	public abstract void WriteDocument(MermaidDocument document, StringBuilder output);

	public abstract DiagramLayout LayoutDocument(MermaidDocument document, DiagramRenderContext context);

	public abstract void RenderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context);

	/// <summary>
	/// Whether the module draws the title, the notes and the sources of the document's annotations itself, as an enhanced
	/// layout does. Around the picture of any other module <see cref="Mermaid"/> draws them, in a look that enhances a type.
	/// </summary>
	internal virtual bool DrawsFrame(DiagramRenderContext context) => false;

	/// <summary>As the other overload, for a module whose layout a comment of <paramref name="document"/> picks too.</summary>
	internal virtual bool DrawsFrame(MermaidDocument document, DiagramRenderContext context) => DrawsFrame(context);

	/// <summary>
	/// The notes above the statements of <paramref name="document"/>, in source order, each with the element its statement
	/// draws. <see cref="Rendering.PartMarks"/> draws a numbered mark at each, around the picture of a module that does not
	/// draw the frame itself. A module whose parser keeps no such note gives none, and a module leaves out the note of a
	/// part that <paramref name="context"/> hides in a collapsed group.
	/// </summary>
	internal virtual IReadOnlyList<PartNote> PartNotes(MermaidDocument document, DiagramRenderContext context) => [];

	/// <summary>
	/// Where the mark of <paramref name="note"/> stands on <paramref name="layout"/>, or <c>null</c> when it draws nothing of
	/// the element. It is the top right corner of the element's box, or the point where a callout meets an edge. A module
	/// whose element is not as wide as its box, such as a slice, gives another place.
	/// </summary>
	internal virtual MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note)
	{
		ArgumentNullException.ThrowIfNull(note);
		if (Place(layout, note.Element) is not { } place)
		{
			return null;
		}

		return note.Element.Kind switch
		{
			AnimationElementKind.Group => Rendering.MarkPlace.AroundArea(place.Box),
			_ when place.Anchor is { Width: 0, Height: 0 } point => Rendering.MarkPlace.On(point.MinX, point.MinY),
			_ => Rendering.MarkPlace.Around(place.Box),
		};
	}

	/// <summary>The texts and the shapes of <paramref name="layout"/> that a mark keeps off.</summary>
	internal virtual MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context) => new();

	/// <summary>
	/// Whether an animation block can play on the module's diagrams. A module that sets it gives their scope with
	/// <see cref="AnimationScope"/>, their natural order with <see cref="NaturalOrder"/> and <see cref="Auto"/>, and what
	/// its renderer draws of each element with <see cref="Target"/> and <see cref="Place"/>.
	/// </summary>
	internal virtual bool Animated => false;

	/// <summary>The elements of <paramref name="document"/> an animation's targets can name, in document order.</summary>
	internal virtual AnimationScope AnimationScope(MermaidDocument document) => Animations.AnimationScope.None(document.DiagramType);

	/// <summary>
	/// The natural order of the elements of <paramref name="scope"/>, the scope of <paramref name="document"/>, which the
	/// presets of an animation block expand along. <paramref name="from"/> is the source id of a node the order starts
	/// from, or <c>null</c> for the diagram's roots.
	/// </summary>
	internal virtual AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => new([], []);

	/// <summary>
	/// The preset <c>auto</c> plays on <paramref name="document"/>: <c>walk</c>, <c>build</c>, <c>point</c> or
	/// <c>flow</c>. When that preset has nothing to play on the diagram, <c>auto</c> plays <c>build</c>.
	/// </summary>
	internal virtual string Auto(MermaidDocument document, AnimationScope scope) => "build";

	/// <summary>What the preset <c>point</c> rings on <paramref name="document"/>, or <c>null</c> when the type has nothing to pick.</summary>
	internal virtual PointPick? Point(MermaidDocument document, AnimationScope scope) => null;

	/// <summary>
	/// The source ids of the nodes of the route the preset <c>flow</c> runs along, each linked to the next, or <c>null</c>
	/// for every link of the diagram.
	/// </summary>
	internal virtual IReadOnlyList<string>? FlowPath(MermaidDocument document, AnimationScope scope) => null;

	/// <summary>
	/// The controls of a screen that <c>walk</c>, <c>type</c> and <c>press</c> visit, with where each is drawn, or
	/// <c>null</c> for a type that has none, as a mockup has them.
	/// </summary>
	internal virtual ScreenWalk? Walk(MermaidDocument document, AnimationScope scope, ResourceLimits limits) => null;

	/// <summary>
	/// Whether the module's layout reads <see cref="DiagramRenderContext.Played"/>, as a mockup draws the states the
	/// animation shows. Other modules lay a diagram out the same whether it plays or not.
	/// </summary>
	internal virtual bool LaysOutPlayed => false;

	/// <summary>The names of the states a host shows as tabs, as a mockup has them, or <c>null</c> for a type that has none.</summary>
	internal virtual IReadOnlyList<string>? States(MermaidDocument document) => null;

	/// <summary>
	/// The level, page and filter a render of <paramref name="document"/> with <paramref name="config"/> and
	/// <paramref name="choice"/> draws, in the frame it draws them in, for a type drawn one level at a time, which
	/// <see cref="Mermaid.Level"/> asks for. <c>null</c> for a type that is not. A choice that names no level, and a frame
	/// that cannot be drawn, add a warning to <paramref name="diagnostics"/>.
	/// </summary>
	internal virtual Levels.LevelView? View(MermaidDocument document, MermaidConfig config, Levels.LevelChoice? choice, ICollection<MermaidDiagnostic>? diagnostics) => null;

	/// <summary>
	/// Whether the layered render of <paramref name="animation"/> draws more than the still attribute output, which then
	/// takes a render of its own, as a mockup's layers draw each state the animation shows and the still only the last.
	/// <paramref name="animation"/> has no track when only the source's own syntax animates an edge.
	/// </summary>
	internal virtual bool LayersDrawMore(MermaidDocument document, DiagramAnimation animation) => false;

	/// <summary>
	/// <paramref name="lowered"/>, with its states lowered to <paramref name="states"/>, lowered further to what the
	/// players draw of the module's own animation, such as a mockup's frames.
	/// </summary>
	internal virtual DiagramAnimation LowerPlayed(MermaidDocument document, DiagramAnimation lowered, AnimationStates? states) => lowered;

	/// <summary>What the stylesheet output needs of <paramref name="element"/>, as <paramref name="layout"/> draws it.</summary>
	internal virtual AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => new(null, null, null, 0);

	/// <summary>
	/// Where <paramref name="layout"/> draws <paramref name="element"/> in the root's coordinates, for a callout, a group,
	/// a reason and a close focus, or <c>null</c> when it draws nothing of it.
	/// </summary>
	internal virtual AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => null;

	/// <summary>
	/// The boxes of the texts of <paramref name="layout"/> that the leader of a callout and the line of a reason keep off
	/// where they can, besides the places of the elements.
	/// </summary>
	internal virtual IReadOnlyList<Rendering.Shapes.ShapeBounds> Texts(DiagramLayout layout, DiagramRenderContext context) => [];

	/// <summary>Where <paramref name="layout"/> draws a gantt chart's times and tasks' bars, which a <c>sweep</c> runs along, or <c>null</c>.</summary>
	internal virtual SweepGeometry? Sweep(DiagramLayout layout, DiagramRenderContext context) => null;

	/// <summary>
	/// The box of the badges and the counts that the renderer draws clear of the texts, which the root grows to, or
	/// <see cref="ShapeBounds.None"/> when they are within <see cref="StateDrawing.Margin"/> of the diagram.
	/// </summary>
	/// <param name="pillWidth">The width of the pill of a text.</param>
	internal virtual ShapeBounds StatesBox(DiagramLayout layout, AnimationStates states, Func<string, double> pillWidth) => ShapeBounds.None;

	/// <summary>
	/// Whether <paramref name="layout"/> draws a link that stops at the end of a row and goes on in the next one. The
	/// highlight of a travel is then drawn by overlays, one for each row.
	/// </summary>
	internal virtual bool TravelsOverRows(DiagramLayout layout) => false;

	/// <summary>
	/// Whether <paramref name="layout"/> draws each link as a cell of a matrix, whose path is the cell's outline. What runs
	/// along a link, such as a travel's dot, then highlights the cell.
	/// </summary>
	internal virtual bool DrawsLinksAsCells(DiagramLayout layout) => false;

	/// <summary>Where <paramref name="layout"/> draws a board's columns and cards, which a <c>move</c> moves, or <c>null</c>.</summary>
	internal virtual BoardGeometry? Board(DiagramLayout layout, DiagramRenderContext context) => null;

	/// <summary>Each bar <paramref name="layout"/> draws by its element's id, which a <c>grow</c> grows, or <c>null</c>.</summary>
	internal virtual IReadOnlyDictionary<string, BarGeometry>? Bars(DiagramLayout layout) => null;

	/// <summary>
	/// The unit direction from the scope's <see cref="AnimationScope.Followers"/> towards the chart, as <paramref name="layout"/>
	/// places them, which a follower moves along while its leader is moved out, or <c>null</c> when it has none.
	/// </summary>
	internal virtual (double X, double Y)? FollowerNudge(DiagramLayout layout) => null;

	/// <summary>
	/// Whether the source of <paramref name="document"/> may animate an edge without an <c>animation</c> block, as
	/// mermaid.js's own syntax does, read without a layout, so a diagram that cannot is drawn once.
	/// </summary>
	internal virtual bool MayAnimateEdges(MermaidDocument document) => false;

	/// <summary>The edges <paramref name="layout"/> draws that mermaid.js animates, or <c>null</c> when it animates none.</summary>
	internal virtual EdgeAnimations? EdgeAnimations(DiagramLayout layout) => null;

	/// <summary>
	/// The rules of the type's <c>styles</c> function, which the stylesheet puts after the shared rules. They depend on
	/// the config alone, so <see cref="MermaidStyles"/> writes them once for every diagram of the type and config. A
	/// selector names the SVG's id with <see cref="CssSelector.SvgId"/>.
	/// </summary>
	internal virtual IReadOnlyList<CssRule> StyleRules(MermaidConfig config) => [];

	/// <summary>
	/// Whether the type is drawn one level at a time, as <see cref="MermaidDocument.DrawnInLevels"/> says of its
	/// documents. <see cref="LevelModule{TDocument}"/> sets it.
	/// </summary>
	internal virtual bool DrawnInLevels => false;

	bool IDiagramStyleRules.DrawnInLevels => DrawnInLevels;

	IReadOnlyList<CssRule> IDiagramStyleRules.StyleRules(MermaidConfig config) => StyleRules(config);

	/// <summary>
	/// The document without the styling <paramref name="styler"/> drops, for <see cref="StrictStyling"/>, with each
	/// dropped item given to <see cref="StrictStyler.Drop"/>. It never changes <paramref name="document"/>, and returns
	/// it when nothing is dropped.
	/// </summary>
	internal virtual MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => document;

	/// <summary>
	/// The document drawn with the data sets a host gives by name, for <see cref="RenderOptions.Data"/>, with each
	/// warning given to <paramref name="report"/>. It never changes <paramref name="document"/>, and returns it for a type
	/// that reads no data.
	/// </summary>
	/// <exception cref="MermaidParseException">A set the host gives has a problem, or the document drawn with it does.</exception>
	internal virtual MermaidDocument WithData(
		MermaidDocument document,
		IReadOnlyDictionary<string, string> data,
		ResourceLimits limits,
		Checkpoint checkpoint,
		Action<MermaidDiagnostic> report) => document;

	/// <summary>The source a document was parsed from, where the problems of its animation block are placed, or <c>null</c>.</summary>
	internal virtual string? SourceOf(MermaidDocument document) => null;
}
