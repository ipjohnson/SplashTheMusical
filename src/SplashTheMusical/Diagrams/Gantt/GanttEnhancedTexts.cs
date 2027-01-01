using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The places of the texts that the annotations give: the values beside a bar, and each note beside it, under it or as a
/// numbered mark. No text stands where a line goes while another place is free.
/// </summary>
internal static partial class GanttEnhancedLayoutStep
{
	/// <summary>The widest line of a note under its bar.</summary>
	private const double WidestNote = 340;

	private const int MostNoteLines = 2;

	/// <summary>The gap before a note or a mark.</summary>
	private const double NoteGap = 10;

	/// <summary>How far a text beside a bar may move on to leave a line free.</summary>
	private const double NearText = 30;

	/// <summary>How far it may when it has no place under the bar either.</summary>
	private const double FarText = 90;

	/// <summary>The gap between two notes under a bar.</summary>
	private const double UnderGap = 3;

	private sealed partial class Step
	{
		/// <summary>Gives each task, section and marker its notes, and each task the values that stand beside its bar.</summary>
		private void ReadNotes()
		{
			foreach (var (task, row) in _rows)
			{
				var details = row.Details;
				var values = new List<string>();
				if (_compact && details.Owner is { } owner)
				{
					values.Add(owner);
				}

				if (task.Milestone && Start(task) is { } start)
				{
					values.Add(_dates.Text(start));
				}

				if (details.ProgressText is { } progress)
				{
					values.Add(progress);
				}

				if (details.Difference is { } difference)
				{
					values.Add(difference);
				}

				row.Values = string.Join(", ", values);
				row.ValuesWidth = values.Count > 0 ? Width(row.Values, ValuesKind(row)) : 0;
				if (_compact && Start(task) is null)
				{
					// A compact chart does not draw the name of a task without a bar, which a mark would stand beside.
					AddStray(details.Notes);
					continue;
				}

				if (details.Wait is { } wait)
				{
					row.Remarks.Add(new Remark(new FrameNote(wait, "Waiting"), wait));
				}

				AddRemarks(row.Remarks, details.Notes);
			}

			var at = 0;
			List<string> ofSection = [];
			foreach (var statement in _document.Statements)
			{
				switch (statement)
				{
					case GanttSection:
						AddStray(ofSection);
						ofSection = GanttDetails.NotesOf(statement.Annotations);
						break;
					case GanttTask:
						// The section of the first task under the statement, because one without a task is not drawn.
						var task = _db.Tasks[at++];
						if (ofSection.Count > 0 && !task.Vert && _sections.Find(s => s.Rows.Contains(_rows[task])) is { } section && section.Lines.Count > 0)
						{
							AddRemarks(section.Remarks, ofSection);
							ofSection = [];
						}

						break;
					case GanttClick click:
						var notes = GanttDetails.NotesOf(click.Annotations);
						if (notes.Count > 0 && Target(click) is { } target)
						{
							AddRemarks(target, notes);
						}
						else
						{
							AddStray(notes);
						}

						break;
					default:
						break;
				}
			}

			AddStray(ofSection);
			var count = 0;
			foreach (var section in _sections)
			{
				count += section.Remarks.Count;
				foreach (var row in section.Rows)
				{
					count += row.Remarks.Count;
				}
			}

			foreach (var flag in _flags)
			{
				count += flag.Remarks.Count;
			}

			_markWidth = NumberedMark.Width(Math.Max(1, count), _family, _measurer);
		}

		/// <summary>The remarks of the first task that a <c>click</c> names and the chart draws, or <c>null</c>.</summary>
		private List<Remark>? Target(GanttClick click)
		{
			foreach (var id in click.Ids.Split(','))
			{
				if (_db.FindTask(id) is not { } task)
				{
					continue;
				}

				if (_rows.TryGetValue(task, out var row))
				{
					return row.Remarks;
				}

				if (_flags.Find(f => f.Tasks.Contains(task)) is { } flag)
				{
					return flag.Remarks;
				}
			}

			return null;
		}

		private static void AddRemarks(List<Remark> remarks, List<string> notes)
		{
			foreach (var note in notes)
			{
				remarks.Add(new Remark(FrameNote.Of(note), note));
			}
		}

		private void AddStray(List<string> notes)
		{
			foreach (var note in notes)
			{
				_strayNotes.Add(FrameNote.Of(note));
			}
		}

		private static GanttLabelKind ValuesKind(Row row) => row.Task.Milestone ? GanttLabelKind.Date : GanttLabelKind.Values;

		/// <summary>The width that <paramref name="count"/> marks take with the gap before each.</summary>
		private double MarksWidth(int count) => count * (MarkGap + _markWidth);

		private double WidestBeside()
		{
			var widest = 0.0;
			foreach (var (_, row) in _rows)
			{
				widest = Math.Max(widest, BesideWidth(row));
			}

			return widest;
		}

		/// <summary>
		/// Finds the place of each text beside and under the bars, and numbers the notes that have none. The notes under the
		/// bars make their rows taller, which moves no line to the left or the right.
		/// </summary>
		private void PlaceTexts()
		{
			TraceWaits();
			var flags = new List<Flag>(_flags);
			flags.Sort((a, b) => a.Lane != b.Lane ? a.Lane - b.Lane : a.Time.CompareTo(b.Time));
			foreach (var flag in flags)
			{
				var next = _clock!.X(flag.Time) + TextGap + flag.Width + MarkGap;
				foreach (var remark in flag.Remarks)
				{
					next = Mark(remark, next);
				}
			}

			var taller = false;
			foreach (var section in _sections)
			{
				_checkpoint.Check();
				PlaceSectionNotes(section);
				var rows = section.Rows;
				if (_compact)
				{
					rows = new List<Row>(rows);
					rows.Sort((a, b) => a.Lane != b.Lane ? a.Lane - b.Lane : a.Left.CompareTo(b.Left));
				}

				foreach (var row in rows)
				{
					if (!row.Placed)
					{
						(row.Left, row.Right) = (_clockLeft, _clockLeft);
					}

					PlaceValues(row);
					PlaceNotes(row);
					taller |= row.UnderHeight > 0;
				}
			}

			if (taller)
			{
				PlaceRows();
				TraceWaits();
			}
		}

		/// <summary>Gives the remark the next number, with the left of its mark at <paramref name="left"/>, and returns where the next one may start.</summary>
		private double Mark(Remark remark, double left)
		{
			_marks.Add(remark.Note);
			remark.Number = _marks.Count;
			remark.X = left + (_markWidth / 2);
			return left + _markWidth + MarkGap;
		}

		/// <summary>One note of a section stands in the section's row, where no bar is. Several are marks beside its name.</summary>
		private void PlaceSectionNotes(Section section)
		{
			if (section.Remarks.Count == 1 && !_compact && OneLine(section.Remarks[0]) is { } line)
			{
				var remark = section.Remarks[0];
				var bottom = section.Rows[0].Top;
				var width = Width(line, GanttLabelKind.Note);
				if (FreeAt(bottom - SectionHeight(section), bottom, _clockLeft + ClockInset, width, _right - width) is { } free)
				{
					remark.Lines = [line];
					remark.X = free;
					return;
				}
			}

			var next = section.Lines.Count > 0 ? Width(section.Lines[0], GanttLabelKind.Section) + MarkGap : 0;
			foreach (var remark in section.Remarks)
			{
				next = Mark(remark, next);
			}
		}

		/// <summary>The note on one line, or <c>null</c> when a <c>br</c> tag breaks it.</summary>
		private string? OneLine(Remark remark) =>
			Wrapped(remark.Text, GanttLabelKind.Note, double.PositiveInfinity) is { Count: 1 } lines ? lines[0] : null;

		/// <summary>
		/// The values at the right of the bar, at its left or under it, the first of these that no line goes through. The
		/// date of a milestone that is before its plan stands beside the milestone and not beside the plan.
		/// </summary>
		private void PlaceValues(Row row)
		{
			var right = row.LastX + TextGap;
			if (_compact)
			{
				row.ValuesX = right + NameWidth(row) + TextGap;
				row.NextX = row.ValuesWidth > 0 ? row.ValuesX + row.ValuesWidth + MarkGap : row.ValuesX;
				return;
			}

			row.NextX = right;
			if (row.Values.Length == 0)
			{
				return;
			}

			var width = row.ValuesWidth;
			var left = row.FirstX - TextGap - width;
			bool Free(double x) => x >= _clockLeft && !Crossed(Plate(row, x, width));
			var early = row.Task.Milestone && row.LastX > row.Right;
			var between = row.Right + TextGap;
			if (early && between + width + TextGap <= row.LastX - (2 * (MilestoneRadius + PlanOutset)) && Free(between))
			{
				row.ValuesX = between;
				return;
			}

			row.ValuesX = !early && Free(right) ? right
				: Free(left) ? left
				: early ? double.NaN
				: BesideAt(row, right, width, row.Remarks.Count, NearText) ?? double.NaN;
			if (double.IsNaN(row.ValuesX))
			{
				if (UnderAt(row, width) is { } under)
				{
					row.ValuesX = under;
					row.ValuesOffset = AddUnder(row, 1);
					return;
				}

				row.ValuesX = BesideAt(row, right, width, row.Remarks.Count, FarText) ?? right;
			}

			if (row.ValuesX >= right)
			{
				row.NextX = row.ValuesX + width + MarkGap;
			}
		}

		private void PlaceNotes(Row row)
		{
			for (var i = 0; i < row.Remarks.Count; i++)
			{
				_checkpoint.Check();
				var remark = row.Remarks[i];
				if (!_compact)
				{
					// The first note may stand in the bar's line, and each after it has its own.
					var left = row.Remarks.Count - i - 1;
					var start = row.NextX > row.LastX + TextGap ? row.NextX + NoteGap - MarkGap : row.NextX;
					if (i == 0 && OneLine(remark) is { } line && BesideAt(row, start, Width(line, GanttLabelKind.Note), left, NearText) is { } beside)
					{
						remark.Lines = [line];
						remark.X = beside;
						row.NextX = beside + Width(line, GanttLabelKind.Note) + MarkGap;
						continue;
					}

					if (PlaceUnder(row, remark))
					{
						continue;
					}
				}

				row.NextX = Mark(remark, (_compact ? null : BesideAt(row, row.NextX, _markWidth, 0, NearText)) ?? row.NextX);
			}
		}

		/// <summary>The first free left at or after <paramref name="from"/>, near the bar, that leaves room for <paramref name="marks"/>.</summary>
		private double? BesideAt(Row row, double from, double width, int marks, double furthest)
		{
			var half = LineHeight(GanttLabelKind.Task) / 2;
			return FreeAt(row.Middle - half, row.Middle + half, from, width, Math.Min(from + furthest, _right - width - MarksWidth(marks)));
		}

		/// <summary>Puts a note in two lines at most under its bar, where no line goes through it.</summary>
		private bool PlaceUnder(Row row, Remark remark)
		{
			var whole = Width(remark.Text, GanttLabelKind.Note);
			ReadOnlySpan<double> widths = [whole, Math.Max(whole * 0.55, 140)];
			foreach (var most in widths)
			{
				if (most > Math.Min(WidestNote, _right - _clockLeft))
				{
					continue;
				}

				var lines = Wrapped(remark.Text, GanttLabelKind.Note, most + 0.01);
				if (lines.Count is > 0 and <= MostNoteLines && UnderAt(row, Widest(lines, GanttLabelKind.Note)) is { } left)
				{
					remark.Lines = lines;
					remark.X = left;
					remark.Offset = AddUnder(row, lines.Count);
					return true;
				}
			}

			return false;
		}

		/// <summary>
		/// Where a text under the bar meets no line: from the bar's left, after the line that leaves the bar, before that
		/// line, or up to the page's right.
		/// </summary>
		private double? UnderAt(Row row, double width)
		{
			var (top, bottom) = (row.Middle + UnderTop(row), row.Top + row.MainHeight);
			if (FreeAt(top, bottom, row.Left, width, Math.Min(row.Right + TextGap, _right - width)) is { } place)
			{
				return place;
			}

			var end = Crossing(new ShapeBox(row.Left, top, row.Right + TextGap, bottom)) is { } line ? line.First - TextGap : row.Right;
			ReadOnlySpan<double> others = [end - width, _right - width];
			foreach (var x in others)
			{
				if (x >= _clockLeft && x <= row.Left && FreeAt(top, bottom, x, width, x) is not null)
				{
					return x;
				}
			}

			return null;
		}

		/// <summary>Makes room for lines of text under the bar and returns the middle of the first, from the middle of the bar.</summary>
		private double AddUnder(Row row, int lines)
		{
			row.UnderHeight += row.UnderHeight > 0 ? UnderGap : 0;
			var offset = UnderTop(row) + row.UnderHeight + (LineHeight(GanttLabelKind.Note) / 2);
			row.UnderHeight += lines * LineHeight(GanttLabelKind.Note);
			return offset;
		}

		/// <summary>
		/// The first left from <paramref name="from"/> to <paramref name="most"/> at which no line goes through a text of
		/// <paramref name="width"/> between the two heights, or <c>null</c>.
		/// </summary>
		private double? FreeAt(double top, double bottom, double from, double width, double most)
		{
			while (from <= most)
			{
				_checkpoint.Check();
				if (Crossing(new ShapeBox(from - TextInset, top, from + width + TextInset, bottom)) is not { } line)
				{
					return from;
				}

				from = line.Last + TextGap;
			}

			return null;
		}

		private static void DrawMarks(GanttTexts texts, List<Remark> remarks, double x, double middle)
		{
			foreach (var remark in remarks)
			{
				if (remark.Number > 0)
				{
					texts.Marks.Add(new GanttMark(remark.Number, x + remark.X, middle));
				}
			}
		}

		/// <summary>The notes that stand as texts beside or under the bar, or in the row of their section.</summary>
		private void DrawNotes(GanttEnhancedDrawing drawing, GanttTexts texts, List<Remark> remarks, double x, double y, double middle)
		{
			var lineHeight = LineHeight(GanttLabelKind.Note);
			foreach (var remark in remarks)
			{
				if (remark.Lines.Count == 0)
				{
					continue;
				}

				var first = middle + remark.Offset;
				var top = first - (lineHeight / 2);
				AddPlate(drawing, texts, new ShapeBox(remark.X - TextInset, top, remark.X + Widest(remark.Lines, GanttLabelKind.Note) + TextInset, top + (remark.Lines.Count * lineHeight)), x, y);
				texts.Labels.Add(new GanttLabel(GanttLabelKind.Note, remark.Lines, x + remark.X, y + first, _colors.Quiet));
			}
		}

		/// <summary>Whether a marker or the line of a waiting task goes through the box.</summary>
		private bool Crossed(ShapeBox box) => Crossing(box) is not null;

		/// <summary>The left of the first and the right of the last marker or line of a waiting task that goes through the box, or <c>null</c>.</summary>
		private (double First, double Last)? Crossing(ShapeBox box)
		{
			var first = double.PositiveInfinity;
			var last = double.NegativeInfinity;
			foreach (var flag in _flags)
			{
				var at = _clock!.X(flag.Time);
				if (at > box.Left && at < box.Right)
				{
					(first, last) = (Math.Min(first, at), Math.Max(last, at));
				}
			}

			foreach (var wait in _waits)
			{
				_checkpoint.Check();
				for (var i = 1; i < wait.Points.Count; i++)
				{
					var (ax, ay) = wait.Points[i - 1];
					var (bx, by) = wait.Points[i];
					var (left, right) = (Math.Min(ax, bx), Math.Max(ax, bx));
					if (right > box.Left && left < box.Right && Math.Max(ay, by) > box.Top && Math.Min(ay, by) < box.Bottom)
					{
						(first, last) = (Math.Min(first, left), Math.Max(last, right));
					}
				}
			}

			return first <= last ? (first, last) : null;
		}
	}
}
