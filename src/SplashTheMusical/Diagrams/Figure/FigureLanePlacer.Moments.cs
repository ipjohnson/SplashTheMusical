using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The moments. One that leads to another lane is an upright line at its time, from the bar that ends or starts then to the
/// one that starts or ends then in the other lane. One that leads nowhere is a diamond over its lane. The text of each
/// stands in its own lane, in the strip over the rows or under them.
/// </summary>
internal sealed partial class FigureLanePlacer
{
	/// <summary>The gap between a line and its text.</summary>
	private const double MomentGap = 4;

	/// <summary>The least distance between two lines at one height.</summary>
	private const double LeastApart = 9;
	private const double SignRadius = 6;

	/// <summary>How many places beside its time a line tries for one that meets more of its bars.</summary>
	private const int NearSteps = 8;
	private const double StripGap = 4;

	/// <summary>The width under which the text of a moment is not broken further.</summary>
	private const double LeastText = 40;

	private readonly List<Moment> _moments = [];

	/// <summary>Finds the two ends of each moment's line and its place on the clock.</summary>
	private void TraceMoments()
	{
		var byName = new Dictionary<string, Lane>(StringComparer.Ordinal);
		var lanes = _all.FindAll(static lane => lane.StripPanel is null);
		foreach (var lane in lanes)
		{
			_ = byName.TryAdd(lane.Source.Name.Text, lane);
		}

		foreach (var lane in lanes)
		{
			foreach (var source in lane.Source.Moments)
			{
				_context.Checkpoint.Check();
				var target = source.Target is { } name && byName.GetValueOrDefault(name) is { } found && !ReferenceEquals(found, lane) ? found : null;
				if (PanelAt(source.Time, lane, target) is not { } panel)
				{
					continue;
				}

				var moment = new Moment(source, lane, target, panel, _moments.Count);
				_moments.Add(moment);
				(moment.LeadsDown ? lane.Below : lane.Above).Add(moment);
				if (target is null)
				{
					moment.To = BarAt(lane, panel, source.Time, fromTop: true, endFirst: true);
					(moment.FromAt, moment.ToAt) = (lane.AboveAt - Edge, moment.To is { } under ? under.Row!.At - Edge : lane.BelowAt - (2 * Edge));
					continue;
				}

				// Each end is the bar nearest to the other lane, so the line runs behind as few bars as it can.
				var down = moment.LeadsDown;
				moment.From = BarAt(lane, panel, source.Time, fromTop: !down, endFirst: true);
				moment.To = BarAt(target, panel, source.Time, fromTop: down, endFirst: false);
				var side = down ? Edge : -Edge;
				moment.FromAt = moment.From is { } from ? from.Row!.At + side : down ? lane.BelowAt - (2 * Edge) : lane.AboveAt + (2 * Edge);
				moment.ToAt = moment.To is { } to ? to.Row!.At - side : down ? target.AboveAt + (2 * Edge) : target.BelowAt - (2 * Edge);
			}
		}

		var placed = new List<Moment>();
		var order = new List<Moment>(_moments);

		// Of the lines at one time, one that leaves a bar at its end for another at its start has no other place.
		order.Sort(static (a, b) => a.Source.Time != b.Source.Time ? a.Source.Time.CompareTo(b.Source.Time)
			: a.IsTight != b.IsTight ? (a.IsTight ? -1 : 1)
			: a.Index.CompareTo(b.Index));
		foreach (var moment in order)
		{
			PlaceLine(moment, placed);
			placed.Add(moment);
		}
	}

	/// <summary>
	/// The panel that shows a time, or <c>null</c>. Where one ends and the next starts it is the one with the more bars for the
	/// line to meet.
	/// </summary>
	private Panel? PanelAt(double time, Lane lane, Lane? target)
	{
		Panel? found = null;
		var most = -1;
		foreach (var panel in _panels)
		{
			if (HasPanels && (time < panel.Start || time > panel.End))
			{
				continue;
			}

			var meets = (BarAt(lane, panel, time, fromTop: true, endFirst: true) is null ? 0 : 1)
				+ (target is null || BarAt(target, panel, time, fromTop: true, endFirst: false) is null ? 0 : 2);
			if (meets > most)
			{
				(found, most) = (panel, meets);
			}
		}

		return found;
	}

	/// <summary>
	/// The bar of a lane in a panel that ends or starts at a time, or else one that runs then, or <c>null</c>. Of several it is the
	/// one in the first row from the side that the line comes from.
	/// </summary>
	/// <param name="endFirst">Whether a bar that ends then goes before one that starts then.</param>
	private static Bar? BarAt(Lane lane, Panel panel, double time, bool fromTop, bool endFirst)
	{
		for (var pass = 0; pass < 3; pass++)
		{
			for (var i = 0; i < lane.Rows.Count; i++)
			{
				foreach (var bar in lane.Rows[fromTop ? i : lane.Rows.Count - 1 - i].Bars)
				{
					var span = bar.Span;
					if (!ReferenceEquals(bar.Panel, panel))
					{
						continue;
					}

					if (pass == 2 ? span.Start < time && (span.End is not { } end || end > time)
						: endFirst == (pass == 0) ? span.End == time
						: span.Start == time)
					{
						return bar;
					}
				}
			}
		}

		return null;
	}

	/// <summary>
	/// Puts the line at its time, or a little beside it when another line is there, where it still meets the most of its
	/// bars.
	/// </summary>
	private void PlaceLine(Moment moment, List<Moment> placed)
	{
		var time = moment.Source.Time;
		var (clock, panel) = (moment.Panel.Clock, moment.Panel);
		var x = moment.To is not { } to ? clock.X(time)
			: to.Span.Start == time ? to.Left
			: to.Span.End == time ? to.Right
			: clock.X(time);
		moment.X = x;
		if (IsLineFree(moment, x, placed))
		{
			return;
		}

		var most = -1;
		for (var step = 1; step <= 2 * (placed.Count + 1) && (most < 0 || step <= NearSteps); step++)
		{
			_context.Checkpoint.Check();
			var moved = x + ((step % 2 == 1 ? 1 : -1) * LeastApart * ((step + 1) / 2));
			var meets = (Meets(moment.From, moved) ? 1 : 0) + (Meets(moment.To, moved) ? 1 : 0);
			if (meets > most && moved > panel.Left && moved < panel.Right && IsLineFree(moment, moved, placed))
			{
				(most, moment.X) = (meets, moved);
			}
		}
	}

	private static bool IsLineFree(Moment moment, double x, List<Moment> placed) =>
		!placed.Exists(other => Math.Abs(other.X - x) < LeastApart && other.Low < moment.High && moment.Low < other.High);

	private static bool Meets(Bar? bar, double x) => bar is not null && x >= bar.Left && x <= bar.Right;

	/// <summary>Places the texts of moments in lines over each other, the first nearest to the rows, and returns their height.</summary>
	/// <param name="at">The number of the strip.</param>
	private double PlaceTextLines(List<Moment> moments, int at)
	{
		var order = new List<Moment>(moments);
		order.Sort(static (a, b) => a.X != b.X ? a.X.CompareTo(b.X) : a.Index.CompareTo(b.Index));
		var placed = new List<Moment>();
		var heights = new List<double>();
		foreach (var moment in order)
		{
			_context.Checkpoint.Check();
			var texts = TextsOf(moment);
			if (texts.Count == 0 && moment.Target is not null)
			{
				continue;
			}

			PlaceText(moment, texts, placed, at);
			placed.Add(moment);
			while (heights.Count <= moment.Line)
			{
				heights.Add(0);
			}

			heights[moment.Line] = Math.Max(heights[moment.Line], Math.Max(moment.Text?.Height ?? 0, moment.Target is null ? 2 * SignRadius : 0) + StripGap);
		}

		var height = moments.Count > 0 ? RowGap : 0.0;
		foreach (var line in heights)
		{
			height += line;
		}

		var above = RowGap;
		for (var line = 0; line < heights.Count; line++)
		{
			foreach (var moment in placed)
			{
				if (moment.Line == line)
				{
					moment.FromRows = above;
				}
			}

			above += heights[line];
		}

		return FigureCards.Up(height, Grid);
	}

	/// <summary>The text of a moment in lines of each width that it may have, the widest first, or none without a text.</summary>
	private List<FigureChipText> TextsOf(Moment moment)
	{
		var texts = new List<FigureChipText>();
		var runs = FigureTexts.Runs(moment.Source.Text);
		var word = Math.Ceiling(_texts.WidestWord(FigureTextKind.Edge, runs));
		if (word <= 0)
		{
			return texts;
		}

		var hasSign = _tones[FigureTones.OfKind(_document, moment.Source.Kind)].Sign != ToneSign.None;
		ReadOnlySpan<double> widths = [240, 160, 100];
		foreach (var width in widths)
		{
			var lines = _texts.Wrap(FigureTextKind.Edge, runs, Math.Min(Math.Max(width, word), moment.Panel.Right - moment.Panel.Left - (4 * ClockInset)));
			texts.Add(new FigureChipText(lines, hasSign));
		}

		return texts;
	}

	/// <summary>
	/// Puts the text at the right or the left of its line, where no other line runs, in the line of texts nearest to the
	/// rows. When each place has a line, the other line gets a gap behind the text.
	/// </summary>
	private void PlaceText(Moment moment, List<FigureChipText> texts, List<Moment> placed, int at)
	{
		var gap = MomentGap + (moment.Target is null ? SignRadius : 0);
		var around = moment.Target is null ? SignRadius + 1 : 0;
		if (texts.Count == 0)
		{
			(moment.Left, moment.Right) = (moment.X - around, moment.X + around);
			moment.Line = LineOf(placed, moment.Left, moment.Right);
			return;
		}

		var found = false;
		foreach (var text in texts)
		{
			for (var side = 0; side < 2; side++)
			{
				var x = side == 0 ? moment.X + gap : moment.X - gap - text.Width;
				var (left, right) = (Math.Min(x, moment.X - around), Math.Max(x + text.Width, moment.X + around));
				if (left < moment.Panel.Left || right > moment.Panel.Right - MomentGap
					|| _moments.Exists(other => !ReferenceEquals(other, moment) && other.Low < at && other.High > at && other.X > left - MomentGap && other.X < right + MomentGap))
				{
					continue;
				}

				var line = LineOf(placed, left, right);
				if (!found || line < moment.Line)
				{
					(found, moment.Text, moment.TextX, moment.Left, moment.Right, moment.Line) = (true, text, x, left, right, line);
				}
			}
		}

		if (!found)
		{
			_faults += 2;

			// The text is broken to fit the wider side of its line, where it is wider than both.
			var room = Math.Max(moment.X - gap - moment.Panel.Left, moment.Panel.Right - MomentGap - moment.X - gap);
			var text = texts.Find(text => text.Width <= room) ?? BrokenText(moment, room);
			var x = moment.X + gap + text.Width <= moment.Panel.Right - MomentGap ? moment.X + gap : Math.Max(moment.Panel.Left, moment.X - gap - text.Width);
			(moment.Text, moment.TextX, moment.Left, moment.Right) = (text, x, Math.Min(x, moment.X - around), Math.Max(x + text.Width, moment.X + around));
			moment.Line = LineOf(placed, moment.Left, moment.Right);
		}
	}

	/// <summary>The text of a moment whose widest word has no room in <paramref name="room"/>, with that word broken.</summary>
	private FigureChipText BrokenText(Moment moment, double room)
	{
		var (runs, hasSign) = (FigureTexts.Runs(moment.Source.Text), _tones[FigureTones.OfKind(_document, moment.Source.Kind)].Sign != ToneSign.None);
		for (var width = room; ; width *= 0.9)
		{
			_context.Checkpoint.Check();
			var text = new FigureChipText(_texts.Wrap(FigureTextKind.Edge, runs, width), hasSign);
			if (text.Width <= room || width < LeastText)
			{
				return text;
			}
		}
	}

	/// <summary>The first line of texts in which nothing stands between two places.</summary>
	private static int LineOf(List<Moment> placed, double left, double right)
	{
		var line = 0;
		while (placed.Exists(other => other.Line == line && other.Left < right + Clearance && left < other.Right + Clearance))
		{
			line++;
		}

		return line;
	}

	/// <summary>Draws each moment's line with its text, and leaves out the parts that run behind a bar or a text.</summary>
	private void DrawMoments()
	{
		var routes = new List<(Moment Moment, FigureRoute Route, FigureMomentSign? Sign)>();
		foreach (var moment in _moments)
		{
			var source = moment.Source;
			var route = new FigureRoute(new FigureChain { Kind = source.Kind, Text = source.Text, Line = source.Line, Column = source.Column }, isDashed: false);
			var textHeight = moment.Text?.Height ?? 0;
			var height = Math.Max(textHeight, moment.Target is null ? 2 * SignRadius : 0);
			var top = moment.LeadsDown ? moment.Lane.RowsBottom + moment.FromRows : moment.Lane.RowsTop - moment.FromRows - height;
			FigureMomentSign? sign = null;
			if (moment.Text is { } text)
			{
				route.Chips.Add(text.At(moment.TextX, top + ((height - textHeight) / 2)));
			}

			var from = moment.From is { } start ? moment.LeadsDown ? start.Box.Bottom : start.Box.Y
				: moment.LeadsDown ? moment.Lane.RowsBottom : moment.Lane.RowsTop;
			var to = moment.To is { } bar ? moment.LeadsDown || moment.Target is null ? bar.Box.Y : bar.Box.Bottom
				: moment.Target is { } target ? moment.LeadsDown ? target.RowsTop : target.RowsBottom
				: moment.Lane.RowsBottom;
			if (moment.Target is null)
			{
				sign = new FigureMomentSign(new FigureBox(moment.X - SignRadius, top + (height / 2) - SignRadius, 2 * SignRadius, 2 * SignRadius), FigureTones.OfKind(_document, source.Kind));
				_lanes.Moments.Add(sign);
				from = sign.Box.Bottom;
			}
			else
			{
				route.Dots.Add(new FigurePoint(moment.X, from));
			}

			route.Lines.Add(new FigureStroke([new(moment.X, from), new(moment.X, to)], hasArrowAtStart: false, hasArrowAtEnd: moment.Target is not null));
			_places.Routes.Add(route);
			routes.Add((moment, route, sign));
		}

		var covered = _lanes.Bars.ConvertAll(static bar => bar.Box);
		_lanes.Bars.ForEach(bar => AddTextsBeside(covered, bar));
		_lanes.Numbers.ForEach(number => covered.Add(number.Box));
		foreach (var (moment, route, own) in routes)
		{
			_context.Checkpoint.Check();
			var boxes = new List<FigureBox>(covered);
			foreach (var (other, otherRoute, sign) in routes)
			{
				if (!ReferenceEquals(other, moment))
				{
					otherRoute.Chips.ForEach(chip => boxes.Add(chip.Box));
					if (sign is not null)
					{
						boxes.Add(sign.Box);
					}
				}
			}

			AddGaps(route.Lines[0], boxes);
		}
	}

	/// <summary>A moment with its line, which runs from one number of the strips and the rows to another.</summary>
	private sealed class Moment(FigureMoment source, Lane lane, Lane? target, Panel panel, int index)
	{
		public FigureMoment Source { get; } = source;

		public Lane Lane { get; } = lane;

		public Lane? Target { get; } = target;

		public Panel Panel { get; } = panel;

		public int Index { get; } = index;

		public bool LeadsDown => Target is not null && Target.Index > Lane.Index;

		public Bar? From { get; set; }

		public Bar? To { get; set; }

		public double FromAt { get; set; }

		public double ToAt { get; set; }

		public double Low => Math.Min(FromAt, ToAt);

		public double High => Math.Max(FromAt, ToAt);

		/// <summary>Whether one bar ends and the other starts at the moment.</summary>
		public bool IsTight => From is { } from && from.Span.End == Source.Time && To is { } to && to.Span.Start == Source.Time;

		public double X { get; set; }

		public FigureChipText? Text { get; set; }

		public double TextX { get; set; }

		/// <summary>The left of the text and the diamond.</summary>
		public double Left { get; set; }

		public double Right { get; set; }

		/// <summary>The line of texts that its text stands in, from the one nearest to the rows.</summary>
		public int Line { get; set; }

		/// <summary>The distance between the rows and its text.</summary>
		public double FromRows { get; set; }

		/// <summary>Whether the line runs through a row or ends at a bar of it.</summary>
		public bool Touches(int row) => Low < row + (2 * Edge) && High > row - (2 * Edge);
	}
}
