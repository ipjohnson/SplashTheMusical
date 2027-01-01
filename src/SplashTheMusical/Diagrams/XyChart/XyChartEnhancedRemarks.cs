using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>The targets, the events and the callouts of a chart.</summary>
internal static partial class XyChartEnhancedLayoutStep
{
	/// <summary>The widest text of an event over the plot, and the width that many events wrap to.</summary>
	private const double WidestEvent = 220;
	private const double NarrowestEvent = 96;

	/// <summary>The highest text of a callout that is wrapped narrower for a place nearer to its value.</summary>
	private const double HighestCallout = 76;

	/// <summary>The most lines of a target or an event in the picture. A longer one stands under it, with a numbered mark.</summary>
	private const int MostRemarkLines = 4;

	/// <summary>The room between the plot and the texts of the events over it.</summary>
	private const double EventGap = 20;

	/// <summary>How far an event's line goes straight up over the plot, past the value axis's highest label.</summary>
	private const double EventRise = 8;

	/// <summary>The room between the line of a target or an event and its text.</summary>
	private const double RemarkGap = 3;

	private sealed partial class Step
	{
		/// <summary>The widest mark of a target or an event, with the room around it.</summary>
		private double RemarkMarkWidth => NumberedMark.Width(Math.Max(1, _details.Targets.Count + _details.Events.Count), _family, _measurer) + 4;

		private SideText Remark(XyChartRemark remark, string heading, double width, XyChartLabelKind kind)
		{
			var text = Text(remark.Text, width, kind);
			return new SideText(text, RemarkMarkWidth)
			{
				Remark = remark,
				Note = new FrameNote(remark.Text, heading),
				IsMark = text.Lines.Count > MostRemarkLines,
			};
		}

		/// <summary>Adds the words of the targets to those at the ends of the lines, and measures those of the events.</summary>
		private void ArrangeRemarks()
		{
			foreach (var target in _details.Targets)
			{
				_ends.Add(Remark(target, DataText(target.At), Math.Min(WidestSeries, _width * 0.3), XyChartLabelKind.Target));
			}

			_events.Clear();
			var width = _horizontal ? Math.Min(WidestSeries, _width * 0.3) : Math.Clamp((_width / Math.Max(1, _details.Events.Count)) - SeriesApart, NarrowestEvent, WidestEvent);
			foreach (var item in _details.Events)
			{
				_events.Add(Remark(item, _names is null ? item.Name : _names[(int)item.At], width, XyChartLabelKind.Event));
			}
		}

		/// <summary>Gives the longest texts of targets and events a numbered mark until all have room beside each other.</summary>
		private static void Shrink(List<SideText> texts, double room)
		{
			while (true)
			{
				SideText? widest = null;
				var sum = 0.0;
				foreach (var text in texts)
				{
					sum += text.Width + SeriesApart;
					if (!text.IsMark && text.Remark is not null && (widest is null || text.Width > widest.Width))
					{
						widest = text;
					}
				}

				if (sum <= room || widest is null)
				{
					return;
				}

				widest.IsMark = true;
			}
		}

		/// <summary>
		/// Whether the axis has no place for an event: the one value of a bar on a range of numbers stands in the middle, and
		/// so does the only number of the axis.
		/// </summary>
		private bool IsOffAxis(XyChartRemark item) =>
			_names is null && !_counted && !HasNoSpan && _slots == 1 && _barSeries > 0 && item.At != _db.XAxis.Min;

		/// <summary>The place of an event on the axis of the categories.</summary>
		private double At(XyChartRemark item)
		{
			if (_names is not null || _counted)
			{
				return _inset + ((item.At - (_counted ? 1 : 0)) * _spacing);
			}

			return HasNoSpan ? AxisLength / 2 : _inset + ((AxisLength - (2 * _inset)) * ((item.At - _db.XAxis.Min) / (_db.XAxis.Max - _db.XAxis.Min)));
		}

		/// <summary>
		/// Draws a line across the plot at each event, behind the bars, with its words over the plot, or at the right of a
		/// horizontal chart. Words that would meet move apart, and the line leads to them.
		/// </summary>
		private void DrawEvents(XyChartDrawing drawing, XyChartRoom room, List<FrameNote> words, double pictureX, double left, double top, double right, double bottom)
		{
			foreach (var item in _events)
			{
				item.Wanted = (_horizontal ? top : left) + At(item.Remark!);
			}

			var order = new List<SideText>(_events);
			SortByPlace(order);
			if (_horizontal)
			{
				Spread(order, text => text.Height, top - LabelGap, bottom + LabelGap);
			}
			else
			{
				Spread(order, text => text.Width + SeriesApart, pictureX - (SeriesApart / 2), pictureX + _width + (SeriesApart / 2));
			}

			foreach (var item in order)
			{
				var at = item.Wanted;
				var near = Near(item, _horizontal ? item.Height : item.Width);
				List<PathPoint> points;
				if (_horizontal)
				{
					DrawRemark(drawing, item, XyChartLabelKind.Event, right + SeriesGap, item.At, -1, words);
					points = [new(left, at), new(right + 2, at), new(right + SeriesGap - RemarkGap, near)];
				}
				else
				{
					var foot = top - EventGap;
					DrawRemark(drawing, item, XyChartLabelKind.Event, item.At, foot - (item.Height / 2), 0, words);
					points = [new(near, foot + RemarkGap), new(at, top - EventRise), new(at, bottom)];
				}

				drawing.Events.Add(new XyChartLeader(_colors.Baseline, points));
				AddEventLine(drawing, room, _horizontal ? new(left, at) : new(at, top), _horizontal ? new(right, at) : new(at, bottom));
			}
		}

		/// <summary>Keeps the texts off the line of an event where no bar stands over it.</summary>
		private void AddEventLine(XyChartDrawing drawing, XyChartRoom room, PathPoint from, PathPoint to)
		{
			foreach (var bar in drawing.Bars)
			{
				var box = bar.Box;
				if (_horizontal ? box.MinY <= from.Y && box.MaxY >= from.Y : box.MinX <= from.X && box.MaxX >= from.X)
				{
					room.AddEvent([from, _horizontal ? new(box.MinX, from.Y) : new(from.X, box.MinY)]);
					from = _horizontal ? new(box.MaxX, from.Y) : new(from.X, box.MaxY);
					break;
				}
			}

			room.AddEvent([from, to]);
		}

		/// <summary>Draws a target's dashed line across the plot and on to its words, which <see cref="Spread"/> has placed.</summary>
		private void DrawTarget(XyChartDrawing drawing, XyChartRoom room, SideText target, List<FrameNote> words, double left, double top, double right, double bottom)
		{
			var at = target.Wanted;
			var near = Near(target, _horizontal ? target.Width : target.Height);
			if (_horizontal)
			{
				DrawRemark(drawing, target, XyChartLabelKind.Target, target.At, bottom + SeriesGap + (target.Height / 2), 0, words);
				room.AddLine([new(at, top), new(at, bottom)]);
				drawing.Targets.Add(new XyChartLeader(_colors.Text, [new(at, top), new(at, bottom + 2), new(near, bottom + SeriesGap - RemarkGap)]));
				return;
			}

			DrawRemark(drawing, target, XyChartLabelKind.Target, right + SeriesGap, target.At, -1, words);
			room.AddLine([new(left, at), new(right, at)]);
			drawing.Targets.Add(new XyChartLeader(_colors.Text, [new(left, at), new(right + 2, at), new(right + SeriesGap - RemarkGap, near)]));
		}

		/// <summary>The place on the side of a text that is nearest to where its line comes from.</summary>
		private static double Near(SideText text, double extent)
		{
			var half = Math.Max(0, (extent / 2) - 2);
			return Math.Clamp(text.Wanted, text.At - half, text.At + half);
		}

		private void DrawRemark(XyChartDrawing drawing, SideText text, XyChartLabelKind kind, double x, double y, int anchor, List<FrameNote> words)
		{
			if (!text.IsMark)
			{
				drawing.Labels.Add(new XyChartLabel(kind, text.Text.Lines, x, y, anchor, _colors.Text));
				return;
			}

			words.Add(text.Note!);
			drawing.Marks.Add((new PathPoint(anchor < 0 ? x + (NumberedMark.Width(words.Count, _family, _measurer) / 2) : x, y), null));
		}

		/// <summary>
		/// Draws a dot on each value that a series calls out, and its number beside it with its text. All dots are in the
		/// room before the first text, so no text covers one.
		/// </summary>
		private void DrawCallouts(XyChartDrawing drawing, XyChartRoom room, List<(XyChartSeries Series, XyChartCurve Curve)> curves, List<FrameNote> words)
		{
			var placed = new List<(XyChartSeries Series, XyChartCallout Callout, PathPoint Point)>();
			for (var i = 0; i < _series.Count; i++)
			{
				var series = _series[i];
				foreach (var callout in _details.CalloutsOf(i))
				{
					var point = PointOf(drawing, curves, series, callout.Index);
					placed.Add((series, callout, point));
					drawing.Dots.Add(new XyChartDot(series.Paint, point, series.ElementOf(callout.Index)));
					room.Add(Around(point, DotRadius));
					room.AddText(Around(point, DotRadius * 0.7));
				}
			}

			foreach (var (series, callout, point) in placed)
			{
				var number = DataText(series.Values[callout.Index]!.Value);
				var (height, width) = (LineHeight(XyChartLabelKind.Called), Width(number, XyChartLabelKind.Called));
				var given = Joined(callout);
				var element = series.ElementOf(callout.Index);
				DrawNear(
					drawing,
					room,
					element,
					point,
					DotRadius,
					series.Paint.Color,
					CalloutTexts(given),
					width,
					height,
					given.Length == 0 ? new FrameNote(number) : new FrameNote(given, number),
					words,
					(box, text) =>
					{
						var middle = (box.MinX + box.MaxX) / 2;
						drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Called, [number], middle, box.MinY + (height / 2), 0, series.TextColor) { Plate = box, Element = element });
						if (text.Lines.Count > 0)
						{
							drawing.Labels.Add(new XyChartLabel(XyChartLabelKind.Callout, text.Lines, middle, box.MinY + height + (text.Height / 2), 0, _colors.Text) { Element = element });
						}
					});
			}
		}

		private static string Joined(XyChartCallout callout) => string.Join("<br>", callout.Texts);

		/// <summary>The text of a callout at its widest, and then narrower where that breaks no word.</summary>
		private List<Block> CalloutTexts(string given)
		{
			var texts = new List<Block> { Text(given, WidestPoint, XyChartLabelKind.Callout) };
			var widestWord = 0.0;
			foreach (var word in given.Replace("<br>", " ", StringComparison.Ordinal).Split(' '))
			{
				widestWord = Math.Max(widestWord, Width(word, XyChartLabelKind.Callout));
			}

			for (var width = WidestPoint - 30; width >= Math.Max(60, widestWord); width -= 30)
			{
				var text = Text(given, width, XyChartLabelKind.Callout);
				if (text.Height <= HighestCallout && text.Width < texts[^1].Width)
				{
					texts.Add(text);
				}
			}

			return texts;
		}

		/// <summary>
		/// The room past the highest value that lets the text of a callout stand over its point, or at the right of it in a
		/// horizontal chart. A long text has none, because it would take too much of the plot.
		/// </summary>
		/// <param name="length">The length of the value axis without room past its ends.</param>
		private double CalloutRoom(double length)
		{
			var most = 0.0;
			for (var i = 0; i < _series.Count; i++)
			{
				foreach (var callout in _details.CalloutsOf(i))
				{
					var text = Text(Joined(callout), WidestPoint, XyChartLabelKind.Callout);
					var value = _series[i].Values[callout.Index]!.Value;
					var under = (_reversed ? value - _low : _high - value) / (_high - _low) * length;
					var extent = _horizontal ? text.Width + 4 : LineHeight(XyChartLabelKind.Called) + text.Height;
					if (text.Height <= HighestCallout)
					{
						most = Math.Max(most, PointGap + extent + 2 - under);
					}
				}
			}

			return most;
		}

		private static ShapeBounds Around(PathPoint point, double radius) => new(point.X - radius, point.Y - radius, point.X + radius, point.Y + radius);

		/// <summary>The point of a value on its line, or the middle of the end of its bar, which then has no second number.</summary>
		private PathPoint PointOf(XyChartDrawing drawing, List<(XyChartSeries Series, XyChartCurve Curve)> curves, XyChartSeries series, int index)
		{
			if (series.IsBar)
			{
				var id = series.ElementOf(index);
				var bar = drawing.Bars.Find(b => b.Id == id)!;
				bar.IsCalled = true;
				var (box, forward) = (bar.Box, IsForward(bar.Value));
				return _horizontal
					? new PathPoint(forward ? box.MaxX : box.MinX, (box.MinY + box.MaxY) / 2)
					: new PathPoint((box.MinX + box.MaxX) / 2, forward ? box.MinY : box.MaxY);
			}

			var drawn = 0;
			for (var i = 0; i < index; i++)
			{
				drawn += series.Values[i] is null ? 0 : 1;
			}

			return curves[curves.FindIndex(c => c.Series == series)].Curve.Points[drawn];
		}

		/// <summary>
		/// Writes a text of a point in the first free place around it, with a leader to one that is further away. Each of
		/// <paramref name="texts"/> is tried near the point before one is further away. A text without a free place has a
		/// numbered mark, and stands under the chart.
		/// </summary>
		/// <param name="element">The animation id of the bar or the line with the point.</param>
		/// <param name="reach">How far the sign on the point reaches.</param>
		/// <param name="texts">The text in one or more widths.</param>
		/// <param name="headWidth">The width of what stands over the text, such as the number of a callout.</param>
		/// <param name="note">The text under the chart.</param>
		/// <param name="write">Writes the text into its box.</param>
		private void DrawNear(XyChartDrawing drawing, XyChartRoom room, string element, PathPoint point, double reach, string color, List<Block> texts, double headWidth, double headHeight, FrameNote note, List<FrameNote> words, Action<ShapeBounds, Block> write)
		{
			for (var far = 0; far < 2; far++)
			{
				foreach (var text in texts)
				{
					var (width, height) = (Math.Max(headWidth, text.Width) + 4, headHeight + text.Height);
					if (FreePlace(room, point, reach, width, height, far == 0 ? PointGap : NearPoint + PointStep, far == 0 ? NearPoint : FarthestPoint) is { } box)
					{
						room.AddText(box);
						write(box, text);
						DrawLeader(box);
						return;
					}
				}
			}

			words.Add(note);
			var (markWidth, markHeight) = (NumberedMark.Width(words.Count, _family, _measurer) + 4, NumberedMark.Height + 4);
			var mark = FreePlace(room, point, reach, markWidth, markHeight, PointGap, FarthestPoint)
				?? FreePlace(room, point, reach, markWidth, markHeight, PointGap, _plotWidth + _plotHeight, PlaceRule.OverLines)
				?? FreePlace(room, point, reach, markWidth, markHeight, PointGap, _plotWidth + _plotHeight, PlaceRule.OverLinesWithoutLeader)
				?? new ShapeBounds(point.X - (markWidth / 2), point.Y - (markHeight / 2), point.X + (markWidth / 2), point.Y + (markHeight / 2));
			room.AddText(mark);
			drawing.Marks.Add((new PathPoint((mark.MinX + mark.MaxX) / 2, (mark.MinY + mark.MaxY) / 2), element));
			DrawLeader(mark);

			void DrawLeader(ShapeBounds to)
			{
				if (Leader(point, to, reach) is var (from, end) && room.IsClear(from, end))
				{
					room.AddLine([from, end]);
					drawing.Leaders.Add(new XyChartLeader(color, [from, end]) { Element = element });
				}
			}
		}
	}
}
