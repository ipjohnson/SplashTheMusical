using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Places a figure of tracks. A stage is a row and a track is a column, so a reader sees along a row which tracks have
/// the stage. A group of stages is a band across every column, and the table stands under the bands in the same columns.
/// </summary>
/// <remarks>
/// Every block has one width, and the blocks of a row have one height. The heights come first, because they decide where
/// the lines of a track's edges meet its blocks. Those lines run in lanes at the left of the blocks, and each lane has its
/// texts at its left. So the widths of the columns come after the lanes.
/// </remarks>
internal sealed class FigureTrackPlacer
{
	private const double Grid = 4;

	/// <summary>The widest that a block gets for a long word.</summary>
	private const double MostWidth = 304;

	/// <summary>The gap between two columns, and between the stages' names and the first one.</summary>
	private const double ColumnGap = 24;

	/// <summary>The gap between a station and what stands beside it, which an arrow at each end needs.</summary>
	private const double BesideGap = 40;
	private const double LeastBesideWidth = 120;

	/// <summary>A block beside a station gets wider when it is higher than this and than its station.</summary>
	private const double UsualBesideHeight = 96;
	private const double LeastStageWidth = 88;
	private const double UsualStageWidth = 152;
	private const double MostStageWidth = 200;

	/// <summary>The room over and under the blocks of a row.</summary>
	private const double RowPadding = 16;

	/// <summary>The same under the name of a group, which has room of its own over it.</summary>
	private const double UnderGroup = 8;
	private const double LeastRowHeight = 32;
	private const double BandGap = 8;
	private const double Padding = 12;
	private const double HeaderPaddingY = 8;
	private const double TableGap = 28;
	private const double CellPaddingY = 7;

	/// <summary>The gap between a block and the nearest lane, which an arrow's head needs.</summary>
	private const double Stem = 20;

	/// <summary>The least gap between two ends of lines at one side of a block.</summary>
	private const double PortGap = 12;

	/// <summary>The gap between a lane and the lane outside it, or the text between them.</summary>
	private const double LaneGap = 12;
	private const double TextGap = 4;
	private const double ChipPaddingX = 5;
	private const double ChipPaddingY = 1;

	/// <summary>The part of a text's width that a coloured chip leaves free at each side, for a font that draws it wider than STM measures it.</summary>
	private const double ChipSlack = 0.05;
	private const double Clearance = 4;
	private const double WidestText = 240;

	/// <summary>Half the gap in a line that another one runs over.</summary>
	private const double GapHalf = 4;

	private readonly FigureDocument _document;
	private readonly DiagramRenderContext _context;
	private readonly FigureTexts _texts;
	private readonly FigureCards _cards;
	private readonly DiagramTones _tones;
	private readonly FigurePlaces _places = new(FigureDirection.Down);
	private readonly FigureTrackPlaces _tracks = new();
	private readonly List<FigureStage> _stages;
	private readonly Dictionary<string, int> _rows = new(StringComparer.Ordinal);
	private readonly double[] _heights;
	private readonly double[] _tops;
	private readonly List<Column> _columns = [];
	private readonly double _cardWidth;
	private readonly double _stageWidth;
	private readonly List<double> _rules = [];
	private double _bandsTop;
	private double _bandsEnd;

	private FigureTrackPlacer(FigureDocument document, FigureStages stages, DiagramRenderContext context)
	{
		_document = document;
		_context = context;
		var family = Mermaid.FontFamily(context.Config);
		_texts = new FigureTexts(context.TextMeasurer, family, context.Checkpoint);
		_tones = DiagramTones.Of(context);
		_cards = new FigureCards(document, _texts, _tones, family, context.TextMeasurer);
		_places.Tracks = _tracks;
		_stages = stages.InOrder();
		for (var i = 0; i < _stages.Count; i++)
		{
			_rows[_stages[i].Name.Text] = i;
		}

		_heights = new double[_stages.Count];
		_tops = new double[_stages.Count];
		_cardWidth = CardWidth();
		_stageWidth = StageWidth(stages);
		foreach (var track in document.Tracks)
		{
			_columns.Add(Measure(track));
		}
	}

	/// <summary>Places the tracks of a figure that has stages and one track at least.</summary>
	public static FigurePlaces Place(FigureDocument document, FigureStages stages, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(stages);
		ArgumentNullException.ThrowIfNull(context);
		return new FigureTrackPlacer(document, stages, context).Place(stages);
	}

	private FigurePlaces Place(FigureStages stages)
	{
		var (x, right) = (Padding + _stageWidth + ColumnGap, 0.0);
		var labels = MeasureRows();
		PlaceAcross(stages, labels);
		foreach (var column in _columns)
		{
			PlanLanes(column);
			column.X = x;
			column.Width = column.Gutter + _cardWidth + (column.BesideWidth > 0 ? BesideGap + column.BesideWidth : 0);
			right = x + column.Width;
			x = right + ColumnGap;
		}

		_places.Width = right + Padding;
		PlaceHeaders(stages.Heading);
		foreach (var column in _columns)
		{
			_context.Checkpoint.Check();
			PlaceColumn(column);
		}

		_places.Height = PlaceTable();
		Move();
		return _places;
	}

	/// <summary>The width of every block: less for each track more, and no less than the longest word of a block or the table needs.</summary>
	private double CardWidth()
	{
		var usual = _document.Tracks.Count switch { <= 2 => 240, 3 => 208, 4 => 184, 5 => 160, _ => 144 };
		var word = 0.0;
		foreach (var track in _document.Tracks)
		{
			word = Math.Max(word, WidestWord(FigureTextKind.Name, FigureTexts.Runs([track.Name])) + (2 * Padding));
			word = Math.Max(word, WidestWord(FigureTextKind.Sentence, FigureTexts.Runs(track.Sentence)) + (2 * Padding));
			foreach (var station in track.Stations)
			{
				word = Math.Max(word, _cards.WordWidth(station.Block));
			}
		}

		foreach (var row in _document.Table?.Rows ?? [])
		{
			foreach (var cell in row.Cells)
			{
				word = Math.Max(word, WidestWord(FigureTextKind.Cell, FigureTexts.Runs(cell)) + (2 * Padding));
			}
		}

		return FigureCards.Up(Math.Clamp(word, usual, MostWidth));
	}

	private double WidestWord(FigureTextKind kind, List<FigureRun> runs) => Math.Ceiling(_texts.WidestWord(kind, runs));

	/// <summary>The width of the names and the words of the stages and the groups, and of the headings of the table's rows.</summary>
	private double StageWidth(FigureStages stages)
	{
		var (word, line) = (0.0, 0.0);
		void Add(FigureTextKind kind, List<FigureRun> runs)
		{
			word = Math.Max(word, WidestWord(kind, runs));
			line = Math.Max(line, Math.Ceiling(_texts.Wrap(kind, runs, UsualStageWidth).Width));
		}

		void AddStage(FigureStage stage, FigureTextKind kind)
		{
			Add(kind, FigureTexts.Runs([stage.Name]));
			Add(FigureTextKind.Sentence, FigureTexts.Runs(stage.Words));
		}

		foreach (var stage in stages.Stages)
		{
			AddStage(stage, stage.Stages.Count > 0 ? FigureTextKind.Heading : FigureTextKind.Stage);
			foreach (var held in stage.Stages)
			{
				AddStage(held, FigureTextKind.Stage);
			}
		}

		Add(FigureTextKind.Heading, FigureTexts.Runs(stages.Heading));
		Add(FigureTextKind.Heading, FigureTexts.Runs(_document.Table?.Heading));
		foreach (var row in _document.Table?.Rows ?? [])
		{
			Add(FigureTextKind.Stage, FigureTexts.Runs(row.Heading));
		}

		return FigureCards.Up(Math.Clamp(Math.Max(line, word), LeastStageWidth, MostStageWidth), Grid);
	}

	private Column Measure(FigureTrack track)
	{
		var column = new Column(track);
		foreach (var station in track.Stations)
		{
			if (station.Beside is { } beside)
			{
				var width = FigureCards.Up(Math.Clamp(_cards.WordWidth(beside), LeastBesideWidth, MostWidth));
				var height = Math.Max(UsualBesideHeight, _cards.Measure(station.Block, _cardWidth).Height);
				while (width < _cardWidth && _cards.Measure(beside, width).Height > height)
				{
					width += 2 * FigureCards.HeightStep;
				}

				column.BesideWidth = Math.Max(column.BesideWidth, width);
			}
		}

		foreach (var station in track.Stations)
		{
			var beside = station.Beside is { } block ? _cards.Measure(block, column.BesideWidth) : null;
			column.Stops.Add(new Stop(_rows[station.Stage], _cards.Measure(station.Block, _cardWidth), beside));
		}

		foreach (var edge in track.Edges)
		{
			column.Edges.Add(new Edge(edge, RowOf(track, edge.Stops[0].Ends[0]), RowOf(track, edge.Stops[1].Ends[0]), column.Edges.Count));
		}

		// The shorter a line, the nearer it runs to the blocks.
		column.Edges.Sort(static (a, b) => a.Span != b.Span ? a.Span.CompareTo(b.Span) : a.Index.CompareTo(b.Index));
		return column;
	}

	/// <summary>The row of a stage, which the edge gives by the stage's name or by the track's own.</summary>
	private int RowOf(FigureTrack track, FigureEnd end)
	{
		var name = end.Names[0];
		foreach (var station in track.Stations)
		{
			if (station.Block.Names[0].Text == name)
			{
				return _rows[station.Stage];
			}
		}

		return _rows[name];
	}

	/// <summary>Finds the height of each row, and gives the name and the words of each stage.</summary>
	private List<(FigureLines Name, FigureLines Words)> MeasureRows()
	{
		var labels = new List<(FigureLines Name, FigureLines Words)>();
		for (var i = 0; i < _stages.Count; i++)
		{
			var name = _texts.Wrap(FigureTextKind.Stage, FigureTexts.Runs([_stages[i].Name]), _stageWidth);
			var words = _texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs(_stages[i].Words), _stageWidth);
			labels.Add((name, words));
			_heights[i] = Math.Max(LeastRowHeight, name.Height + words.Height);
		}

		foreach (var column in _columns)
		{
			foreach (var stop in column.Stops)
			{
				var ports = 0;
				foreach (var edge in column.Edges)
				{
					ports += (edge.From == stop.Row ? 1 : 0) + (edge.To == stop.Row ? 1 : 0);
				}

				_heights[stop.Row] = Math.Max(_heights[stop.Row], Math.Max(stop.Card.Height, Math.Max(stop.Beside?.Height ?? 0, (ports + 1) * PortGap)));
			}
		}

		for (var i = 0; i < _heights.Length; i++)
		{
			_heights[i] = FigureCards.Up(_heights[i]);
		}

		return labels;
	}

	/// <summary>Places the bands, the rows in them and the texts at their left, with their tops from the first band's.</summary>
	private void PlaceAcross(FigureStages stages, List<(FigureLines Name, FigureLines Words)> labels)
	{
		var (y, row) = (0.0, 0);
		for (var i = 0; i < stages.Stages.Count;)
		{
			var top = y;
			var count = stages.Stages[i].Stages.Count;
			if (count > 0)
			{
				y = AddLines(FigureTextKind.Heading, FigureTexts.Runs([stages.Stages[i].Name]), y + Padding);
				y = AddLines(FigureTextKind.Sentence, FigureTexts.Runs(stages.Stages[i].Words), y);
				y = FigureCards.Up(y + UnderGroup - RowPadding, Grid);
				i++;
			}
			else
			{
				for (; i < stages.Stages.Count && stages.Stages[i].Stages.Count == 0; i++)
				{
					count++;
				}
			}

			for (var first = row; row < first + count; row++)
			{
				if (row > first)
				{
					_rules.Add(y);
				}

				y += RowPadding;
				_tops[row] = y;
				var (name, words) = labels[row];
				var middle = y + ((_heights[row] - name.Height - words.Height) / 2);
				_places.Labels.Add(new FigureLabel(name, Padding, middle));
				if (words.Lines.Count > 0)
				{
					_places.Labels.Add(new FigureLabel(words, Padding, middle + name.Height));
				}

				y += _heights[row] + RowPadding;
			}

			_tracks.Bands.Add(new FigureBox(0, top, 0, y - top));
			_bandsEnd = y;
			y += BandGap;
		}
	}

	/// <summary>Adds a text at the left of the tracks, and returns its bottom.</summary>
	private double AddLines(FigureTextKind kind, List<FigureRun> runs, double y)
	{
		var lines = _texts.Wrap(kind, runs, _stageWidth);
		if (lines.Lines.Count > 0)
		{
			_places.Labels.Add(new FigureLabel(lines, Padding, y));
		}

		return y + lines.Height;
	}

	/// <summary>Finds where the lines of the track's edges meet its blocks, the lane of each and the place of its text.</summary>
	private void PlanLanes(Column column)
	{
		if (column.Edges.Count == 0)
		{
			return;
		}

		PlacePorts(column);
		for (var i = 0; i < column.Edges.Count; i++)
		{
			var edge = column.Edges[i];
			MeasureText(edge);
			var (low, high) = Reach(edge);
			for (var j = 0; j < i; j++)
			{
				var (otherLow, otherHigh) = Reach(column.Edges[j]);
				if (low < otherHigh && otherLow < high)
				{
					edge.Lane = Math.Max(edge.Lane, column.Edges[j].Lane + 1);
				}
			}
		}

		// A text with no place goes outside every other lane, where no line crosses it. That may take the place of another
		// one, so each edge moves once.
		for (var moved = new HashSet<Edge>(); PlaceTexts(column) is { } left;)
		{
			if (moved.Add(left))
			{
				left.Lane = column.Edges.Count + moved.Count;
			}
			else
			{
				Report(left);
				left.Lines = null;
			}
		}

		PlaceLanes(column);
	}

	/// <summary>
	/// Shares out the left sides of the blocks. Lines that lead up meet a block over those that lead down, and the ones of
	/// an outer lane stand between those of the inner lanes, so a line crosses none that it runs around.
	/// </summary>
	private void PlacePorts(Column column)
	{
		foreach (var stop in column.Stops)
		{
			var (up, own, down) = (new List<Edge>(), new List<Edge>(), new List<Edge>());
			foreach (var edge in column.Edges)
			{
				if (edge.From == stop.Row && edge.To == stop.Row)
				{
					own.Add(edge);
				}
				else if (edge.From == stop.Row || edge.To == stop.Row)
				{
					(Math.Min(edge.From, edge.To) == stop.Row ? down : up).Add(edge);
				}
			}

			down.Reverse();
			var count = up.Count + (2 * own.Count) + down.Count;
			var port = 0;
			double Next() => _tops[stop.Row] + Math.Round(_heights[stop.Row] * ++port / (count + 1));
			void Meet(Edge edge)
			{
				if (edge.From == stop.Row)
				{
					edge.FromY = Next();
				}
				else
				{
					edge.ToY = Next();
				}
			}

			foreach (var edge in up)
			{
				Meet(edge);
			}

			foreach (var edge in own)
			{
				edge.ToY = Next();
				edge.FromY = Next();
			}

			foreach (var edge in down)
			{
				Meet(edge);
			}
		}
	}

	private void MeasureText(Edge edge)
	{
		var runs = FigureTexts.Runs(edge.Source.Text);
		var usual = _columns.Count > 3 ? 96 : 120;
		var lines = _texts.Wrap(FigureTextKind.Edge, runs, Math.Clamp(WidestWord(FigureTextKind.Edge, runs), usual, WidestText));
		if (lines.Lines.Count == 0)
		{
			return;
		}

		edge.Lines = lines;
		edge.SignRoom = _tones[FigureTones.OfKind(_document, edge.Source.Kind)].Sign == ToneSign.None ? 0 : FigureTones.SignRoom;
		edge.TextPadding = ChipPaddingX + (edge.SignRoom > 0 ? Math.Ceiling(lines.Width * ChipSlack) : 0);
		edge.ChipWidth = Math.Ceiling(lines.Width) + edge.SignRoom + (2 * edge.TextPadding);
		edge.ChipHeight = lines.Height + (2 * ChipPaddingY);
	}

	/// <summary>The heights between which the line of an edge and its text in the middle of it stand.</summary>
	private static (double Low, double High) Reach(Edge edge)
	{
		var (middle, half) = ((edge.Low + edge.High) / 2, edge.Lines is null ? 0 : edge.ChipHeight / 2);
		return (Math.Min(edge.Low, middle - half) - Clearance, Math.Max(edge.High, middle + half) + Clearance);
	}

	/// <summary>Gives each text a place at the left of its lane, and returns the first that has none, or <c>null</c>.</summary>
	private Edge? PlaceTexts(Column column)
	{
		foreach (var edge in column.Edges)
		{
			edge.ChipY = null;
		}

		foreach (var edge in column.Edges)
		{
			if (edge.Lines is null)
			{
				continue;
			}

			_context.Checkpoint.Check();
			var start = Math.Round(((edge.Low + edge.High) / 2) - (edge.ChipHeight / 2));
			var reach = ((edge.High - edge.Low) / 2) + (edge.ChipHeight / 2) - Clearance;
			for (var offset = 0.0; offset <= reach && edge.ChipY is null; offset += Grid)
			{
				edge.ChipY = IsFree(column, edge, start + offset) ? start + offset
					: IsFree(column, edge, start - offset) ? start - offset
					: null;
			}

			if (edge.ChipY is null)
			{
				return edge;
			}
		}

		return null;
	}

	/// <summary>Whether the text of an edge covers nothing with its top at <paramref name="y"/>.</summary>
	private bool IsFree(Column column, Edge edge, double y)
	{
		var (low, high) = (y - Clearance, y + edge.ChipHeight + Clearance);
		if (y < 0 || y + edge.ChipHeight > _bandsEnd)
		{
			return false;
		}

		foreach (var other in column.Edges)
		{
			// The level parts of a line outside this lane run through it.
			if (other.Lane > edge.Lane && ((other.FromY > low && other.FromY < high) || (other.ToY > low && other.ToY < high)))
			{
				return false;
			}

			if (other.Lane == edge.Lane && !ReferenceEquals(other, edge)
				&& ((other.Low < high && other.High > low) || (other.ChipY is { } taken && taken < high && taken + other.ChipHeight > low)))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>Gives each lane that is used a distance from the blocks, which its texts push the next lane away by.</summary>
	private static void PlaceLanes(Column column)
	{
		var inOrder = new List<Edge>(column.Edges);
		inOrder.Sort(static (a, b) => a.Lane != b.Lane ? a.Lane.CompareTo(b.Lane) : a.Index.CompareTo(b.Index));
		var (distance, end) = (Stem, 0.0);
		for (var i = 0; i < inOrder.Count;)
		{
			var (lane, width) = (inOrder[i].Lane, 0.0);
			for (; i < inOrder.Count && inOrder[i].Lane == lane; i++)
			{
				inOrder[i].Distance = distance;
				width = Math.Max(width, inOrder[i].Lines is null ? 0 : TextGap + inOrder[i].ChipWidth);
			}

			end = distance + width;
			distance = end + LaneGap;
		}

		column.Gutter = FigureCards.Up(end + TextGap, Grid);
	}

	private void Report(Edge edge)
	{
		var source = edge.Source;
		_context.Report(new MermaidDiagnostic(
			DiagnosticSeverity.Warning,
			$"The text of '{source.Stops[0].Ends[0].Names[0]} -> {source.Stops[1].Ends[0].Names[0]}' is not drawn, because it has no place where it covers nothing: '{source.Text}'. Write fewer words, or leave out an edge.",
			source.Line,
			source.Column)
		{
			Code = FigureProblems.NoRoomForText,
		});
	}

	/// <summary>Places the panels over the tracks with their texts, whose bottoms are at one height, and the heading of the stages beside them.</summary>
	private void PlaceHeaders(string? heading)
	{
		var texts = new List<(FigureLines Name, FigureLines Sentence)>();
		var height = 0.0;
		foreach (var column in _columns)
		{
			var width = column.Width - (2 * Padding);
			var name = _texts.Wrap(FigureTextKind.Name, FigureTexts.Runs([column.Track.Name]), width);
			var sentence = _texts.Wrap(FigureTextKind.Sentence, FigureTexts.Runs(column.Track.Sentence), width);
			texts.Add((name, sentence));
			height = Math.Max(height, name.Height + sentence.Height + (2 * HeaderPaddingY));
		}

		var corner = _texts.Wrap(FigureTextKind.Heading, FigureTexts.Runs(heading), _stageWidth);
		height = FigureCards.Up(Math.Max(height, corner.Height + (2 * HeaderPaddingY)), Grid);
		_bandsTop = height + RowPadding;
		if (corner.Lines.Count > 0)
		{
			_places.Labels.Add(new FigureLabel(corner, Padding, -RowPadding - HeaderPaddingY - corner.Height));
		}

		for (var i = 0; i < _columns.Count; i++)
		{
			var column = _columns[i];
			_tracks.Headers.Add(new FigureBox(column.X, -_bandsTop, column.Width, height));
			var (name, sentence) = texts[i];
			_places.Labels.Add(new FigureLabel(name, column.X + Padding, HeaderPaddingY - _bandsTop));
			if (sentence.Lines.Count > 0)
			{
				_places.Labels.Add(new FigureLabel(sentence, column.X + Padding, HeaderPaddingY - _bandsTop + name.Height));
			}
		}
	}

	/// <summary>Places the blocks of a track, its line and its edges.</summary>
	private void PlaceColumn(Column column)
	{
		var left = column.X + column.Gutter;
		var middle = left + (_cardWidth / 2);
		var from = -RowPadding;
		var before = -1;
		foreach (var stop in column.Stops)
		{
			var (top, height) = (_tops[stop.Row], _heights[stop.Row]);
			FigureCards.Stretch(stop.Card, height);
			_tracks.Stations.Add(new FigurePlacedBlock(stop.Card, left, top));
			_tracks.Lines.Add(new FigureTrackLine(new FigureStroke([new(middle, from), new(middle, top)], hasArrowAtStart: false, hasArrowAtEnd: true), stop.Row > before + 1));
			(from, before) = (top + height, stop.Row);
			if (stop.Beside is { } beside)
			{
				FigureCards.Stretch(beside, height);
				var x = left + _cardWidth + BesideGap;
				_tracks.Stations.Add(new FigurePlacedBlock(beside, x, top));
				_tracks.Ways.Add(new FigureStroke([new(x - BesideGap, top + (height / 2)), new(x, top + (height / 2))], hasArrowAtStart: !beside.Block.End, hasArrowAtEnd: true));
			}
		}

		// Nothing follows an end, so its track passes no stage after it.
		if (before >= 0 && before < _stages.Count - 1 && !column.Stops[^1].Card.Block.End)
		{
			_tracks.Lines.Add(new FigureTrackLine(new FigureStroke([new(middle, from), new(middle, _bandsEnd)], hasArrowAtStart: false, hasArrowAtEnd: false), passes: true));
		}

		foreach (var edge in column.Edges)
		{
			_places.Routes.Add(RouteOf(column, edge, left));
		}
	}

	private FigureRoute RouteOf(Column column, Edge edge, double left)
	{
		var x = left - edge.Distance;
		var stroke = new FigureStroke(
			[new(left + Inset(column, edge.From, edge.FromY), edge.FromY), new(x, edge.FromY), new(x, edge.ToY), new(left + Inset(column, edge.To, edge.ToY), edge.ToY)],
			hasArrowAtStart: false,
			hasArrowAtEnd: true);

		// The nearer lanes that the level parts cross, from the blocks on and then back to them.
		var crossed = column.Edges.FindAll(other => other.Distance < edge.Distance);
		crossed.Sort(static (a, b) => a.Distance.CompareTo(b.Distance));
		var at = 0.0;
		foreach (var other in crossed)
		{
			if (edge.FromY > other.Low && edge.FromY < other.High && other.Distance > at)
			{
				at = other.Distance;
				stroke.Gaps.Add(new FigureGap(0, new(left - at + GapHalf, edge.FromY), new(left - at - GapHalf, edge.FromY)));
			}
		}

		at = double.PositiveInfinity;
		for (var i = crossed.Count - 1; i >= 0; i--)
		{
			var other = crossed[i];
			if (edge.ToY > other.Low && edge.ToY < other.High && other.Distance < at)
			{
				at = other.Distance;
				stroke.Gaps.Add(new FigureGap(2, new(left - at - GapHalf, edge.ToY), new(left - at + GapHalf, edge.ToY)));
			}
		}

		var route = new FigureRoute(edge.Source, isDashed: false);
		route.Lines.Add(stroke);
		if (edge.Lines is { } lines && edge.ChipY is { } y)
		{
			var box = new FigureBox(x - TextGap - edge.ChipWidth, y, edge.ChipWidth, edge.ChipHeight);
			var label = new FigureLabel(lines, box.X + edge.TextPadding + edge.SignRoom, y + ChipPaddingY);
			route.Chips.Add(new FigureChip(label, box, edge.SignRoom > 0 ? FigureTones.SignBefore(lines, label.X, label.Y) : null));
		}

		return route;
	}

	/// <summary>How far the left side of a block stands from its box at a height, where its corner is round.</summary>
	private double Inset(Column column, int row, double y)
	{
		foreach (var stop in column.Stops)
		{
			if (stop.Row == row)
			{
				var radius = stop.Card.Radius;
				var into = radius - Math.Min(y - _tops[row], _tops[row] + _heights[row] - y);
				return into <= 0 ? 0 : radius - Math.Sqrt((radius * radius) - (into * into));
			}
		}

		return 0;
	}

	/// <summary>Places the table in the columns of the tracks, and returns the bottom of the picture.</summary>
	private double PlaceTable()
	{
		if (_document.Table is not { } table)
		{
			return _bandsEnd;
		}

		var y = _bandsEnd + TableGap;
		var bottom = AddLines(FigureTextKind.Heading, FigureTexts.Runs(table.Heading), y);
		foreach (var column in _columns)
		{
			bottom = Math.Max(bottom, AddCell(column, FigureTextKind.Stage, FigureTexts.Runs([column.Track.Name]), y));
		}

		foreach (var row in table.Rows)
		{
			_context.Checkpoint.Check();
			y = FigureCards.Up(bottom + CellPaddingY, Grid);
			_rules.Add(y);
			y += CellPaddingY;
			bottom = AddLines(FigureTextKind.Stage, FigureTexts.Runs(row.Heading), y);
			for (var i = 0; i < _columns.Count; i++)
			{
				bottom = Math.Max(bottom, AddCell(_columns[i], FigureTextKind.Cell, FigureTexts.Runs(row.Cells[i]), y));
			}
		}

		return bottom + CellPaddingY;
	}

	private double AddCell(Column column, FigureTextKind kind, List<FigureRun> runs, double y)
	{
		var lines = _texts.Wrap(kind, runs, column.Width - (2 * Padding));
		if (lines.Lines.Count > 0)
		{
			_places.Labels.Add(new FigureLabel(lines, column.X + Padding, y));
		}

		return y + lines.Height;
	}

	/// <summary>Moves every part down by the height of the panels over the tracks, and draws the bands and the rules across the picture.</summary>
	private void Move()
	{
		FigureBox Moved(FigureBox box) => new(box.X, box.Y + _bandsTop, box.Width, box.Height);
		FigurePoint Lower(FigurePoint point) => new(point.X, point.Y + _bandsTop);
		FigureLabel LowerLabel(FigureLabel label) => new(label.Text, label.X, label.Y + _bandsTop, label.Anchor);
		FigureStroke LowerStroke(FigureStroke stroke)
		{
			var moved = new FigureStroke(stroke.Points.ConvertAll(Lower), stroke.HasArrowAtStart, stroke.HasArrowAtEnd);
			moved.Gaps.AddRange(stroke.Gaps.ConvertAll(gap => new FigureGap(gap.Part, Lower(gap.From), Lower(gap.To))));
			return moved;
		}

		void Replace<T>(List<T> list, Func<T, T> move)
		{
			for (var i = 0; i < list.Count; i++)
			{
				list[i] = move(list[i]);
			}
		}

		Replace(_tracks.Headers, Moved);
		Replace(_tracks.Bands, box => new FigureBox(0, box.Y + _bandsTop, _places.Width, box.Height));
		Replace(_tracks.Lines, line => new FigureTrackLine(LowerStroke(line.Stroke), line.Passes));
		Replace(_tracks.Stations, block => new FigurePlacedBlock(block.Card, block.Box.X, block.Box.Y + _bandsTop));
		Replace(_tracks.Ways, LowerStroke);
		Replace(_places.Labels, LowerLabel);
		foreach (var route in _places.Routes)
		{
			Replace(route.Lines, LowerStroke);
			Replace(route.Chips, chip => new FigureChip(LowerLabel(chip.Label), Moved(chip.Box), chip.Sign is { } sign ? Moved(sign) : null));
		}

		foreach (var y in _rules)
		{
			_tracks.Rules.Add(RuleAt(y + _bandsTop));
		}

		_places.Height += _bandsTop;
		_places.End = _places.Height;
	}

	/// <summary>A level line across the picture, which leaves out the texts of the edges.</summary>
	private FigureStroke RuleAt(double y)
	{
		var rule = new FigureStroke([new(0, y), new(_places.Width, y)], hasArrowAtStart: false, hasArrowAtEnd: false);
		var covered = new List<FigureBox>();
		foreach (var route in _places.Routes)
		{
			covered.AddRange(route.Chips.ConvertAll(static chip => chip.Box).FindAll(box => box.Y < y + TextGap && box.Bottom > y - TextGap));
		}

		covered.Sort(static (a, b) => a.X.CompareTo(b.X));
		foreach (var box in covered)
		{
			rule.Gaps.Add(new FigureGap(0, new(box.X, y), new(box.Right, y)));
		}

		return rule;
	}

	/// <summary>A track with what is known of its column.</summary>
	private sealed class Column(FigureTrack track)
	{
		public FigureTrack Track { get; } = track;

		public List<Stop> Stops { get; } = [];

		/// <summary>The edges, the one with the shortest line first.</summary>
		public List<Edge> Edges { get; } = [];

		/// <summary>The width of what stands beside the stations, or 0 for a track with nothing there.</summary>
		public double BesideWidth { get; set; }

		/// <summary>The room at the left of the blocks for the lanes and their texts.</summary>
		public double Gutter { get; set; }

		public double X { get; set; }

		public double Width { get; set; }
	}

	/// <summary>A station with its measured blocks.</summary>
	private sealed class Stop(int row, FigureCard card, FigureCard? beside)
	{
		public int Row { get; } = row;

		public FigureCard Card { get; } = card;

		public FigureCard? Beside { get; } = beside;
	}

	/// <summary>An edge of a track, whose line leaves a block at its left and comes back to another one there.</summary>
	private sealed class Edge(FigureChain source, int from, int to, int index)
	{
		public FigureChain Source { get; } = source;

		/// <summary>The row that the line starts at.</summary>
		public int From { get; } = from;

		public int To { get; } = to;

		/// <summary>The place of the edge among the track's, in the order of the source.</summary>
		public int Index { get; } = index;

		public int Span => Math.Abs(From - To);

		public double FromY { get; set; }

		public double ToY { get; set; }

		public double Low => Math.Min(FromY, ToY);

		public double High => Math.Max(FromY, ToY);

		/// <summary>The lane, from the one nearest to the blocks.</summary>
		public int Lane { get; set; }

		/// <summary>How far the lane stands from the blocks.</summary>
		public double Distance { get; set; }

		/// <summary>The text, or <c>null</c> for an edge with none or with no place for it.</summary>
		public FigureLines? Lines { get; set; }

		public double SignRoom { get; set; }

		public double TextPadding { get; set; }

		public double ChipWidth { get; set; }

		public double ChipHeight { get; set; }

		/// <summary>The top of the text with its padding.</summary>
		public double? ChipY { get; set; }
	}
}
