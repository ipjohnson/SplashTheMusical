using SplashTheMusical.Benchmarks;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

/// <summary>A viewer of one source that draws each move as <c>&lt;stm-diagram&gt;</c> and <c>StmDiagram</c> do: its request, then <see cref="DrillState.Arrive"/>.</summary>
internal sealed class OutlineViewer
{
	private readonly string _source;
	private readonly MermaidDocument _document;
	private readonly ViewerRequest _request = new();

	public OutlineViewer(string source, IReadOnlyList<string>? openRows = null)
	{
		_source = source;
		_document = Mermaid.Default.Parse(source);
		var drawing = ViewerRender.Draw(Mermaid.Default, source, _document, _request with { OpenRows = openRows }, null);
		State = DrillState.From(NotNull(drawing.Level));
		Svg = drawing.Rendered.Svg;
	}

	public DrillState State { get; private set; }

	public string Svg { get; private set; }

	public static string Corpus(string name) => File.ReadAllText(Path.Combine(Repository.Root(), "corpus", "data", name));

	public DiagramOutlineRow Row(string trail, DiagramOutlineMark? mark = null) =>
		State.Level.Outline!.Rows.First(r => r.Trail == trail && (mark is null ? r.Mark != DiagramOutlineMark.More : r.Mark == mark));

	public DrillMove Click(string trail, DiagramOutlineMark? mark = null) => Draw(State.Click(Row(trail, mark).Id));

	public DrillMove Draw(DrillMove? move)
	{
		var made = NotNull(move);
		var drawing = ViewerRender.Draw(Mermaid.Default, _source, _document, made.Request(_request), null);
		State = State.Arrive(made, NotNull(drawing.Level));
		Svg = drawing.Rendered.Svg;
		return made;
	}

	/// <summary>Each row shown, as its indent, its mark and its trail.</summary>
	public List<string> Lines() => [.. State.Level.Outline!.Rows.Select(r => $"{r.Indent} {r.Mark} {r.Trail}")];
}
