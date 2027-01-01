using SplashTheMusical;
using SplashTheMusical.Viewer;

/// <summary>
/// The level the playground shows of a diagram drawn one level at a time, from one render to the next. A click moves as
/// the viewers do, by <see cref="DrillState"/>.
/// </summary>
internal sealed class PlaygroundLevel
{
	private string? _source;
	private DrillState? _state;
	private DrillMove? _move;
	private bool _moved;

	/// <summary>
	/// The ids of the drawing's parts that open another level, or open or close a row in place, apart by spaces. A part of a
	/// page that is not drawn is among them. Empty for a diagram of another type, and for an animation, whose steps move through the levels.
	/// </summary>
	public string Parts { get; private set; } = "";

	/// <summary>
	/// The options that draw what a click on <paramref name="part"/> gives: the level it opens, or the rows a data document's
	/// outline then has open. A part that moves nothing draws the level on the page again. A source other than the one on
	/// the page is drawn as the options say.
	/// </summary>
	public RenderOptions Options(string source, string part, RenderOptions options)
	{
		if (_state is null || _source != source)
		{
			_source = source;
			_state = null;
			_move = null;
			_moved = false;
			return options;
		}

		_move = _state.Click(part);
		if (_move is { } move)
		{
			return options with { Focus = move.Focus, LevelPage = move.Page, LevelFilter = move.Filter, OpenRows = move.OpenRows ?? options.OpenRows };
		}

		// Before a click the options stay as they are, so a render warns again of a focus in the source that names no level.
		return _moved
			? options with { Focus = _state.Level.Focus, LevelPage = _state.Level.Page, LevelFilter = _state.Filter, OpenRows = _state.OpenRows ?? options.OpenRows }
			: options;
	}

	/// <summary>Takes the level of a render with the options that <see cref="Options"/> gave.</summary>
	public void Drawn(Mermaid mermaid, MermaidDocument document, RenderOptions options, bool animated)
	{
		// The render reported the level's warnings.
		var level = animated ? null : mermaid.Level(document, options with { Diagnostics = null });
		_state = level is null ? null
			: _state is null ? DrillState.From(level)
			: _move is { } move ? _state.Arrive(move, level)
			: new DrillState(level, _state.Stops);
		_moved |= _move is not null;
		_move = null;
		Parts = _state is null ? "" : string.Join(' ', Ids(_state.Level).Where(id => _state.Click(id) is not null));
	}

	private static IEnumerable<string> Ids(DiagramLevel level) =>
	[
		.. level.Crumbs.Select((_, i) => $"{level.SvgId}-crumb-{i}"),
		.. level.Filters.Select((_, i) => $"{level.SvgId}-filter-{i}"),
		.. level.Rows.Select((_, i) => $"{level.SvgId}-row-{i}"),
		$"{level.SvgId}-page-previous",
		$"{level.SvgId}-page-next",
	];
}
