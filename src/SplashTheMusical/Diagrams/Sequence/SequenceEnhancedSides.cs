using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>
/// What the annotations add to the layout: the bands of the phases, the times and the notes at the right of the rows, the
/// waits, the signs of how a message went, and the numbered marks.
/// </summary>
internal static partial class SequenceEnhancedLayoutStep
{
	/// <summary>The radius of the sign before a message's text.</summary>
	public const double SignRadius = 6;

	/// <summary>How much of the text's colour the band of a phase has.</summary>
	public const double BandTint = 0.05;

	/// <summary>The room between the lifelines, the times and the notes.</summary>
	private const double SideGap = 18;

	/// <summary>The room between what stands at the right of a row and a leader that ends there.</summary>
	public const double SideInset = 4;

	private const double WidestRemark = 190;

	/// <summary>The most lines that the notes of one row have beside it. A note past them is a numbered mark.</summary>
	private const int MostRemarkLines = 4;

	/// <summary>The gap between two notes of one row, and between the notes of two rows.</summary>
	private const double RemarkGap = 4;

	private const double MarkGap = 5;

	private const double WidestPhase = 130;
	private const double WidestPhaseWord = 180;

	/// <summary>The room between the sides of a band and what it holds.</summary>
	private const double BandInset = 10;

	/// <summary>The room over the first row of a band and under its last one.</summary>
	private const double BandPadding = 4;

	private const double BandGap = 6;

	/// <summary>The room over the stretch of a wait.</summary>
	private const double WaitGap = 6;

	/// <summary>The least height of the stretch of a wait.</summary>
	private const double LeastWait = 30;

	/// <summary>An <c>@note</c>, which stands beside its row or has a number and its text under the picture.</summary>
	private sealed class Remark(string text)
	{
		public FrameNote Note { get; } = FrameNote.Of(text);

		/// <summary>The number of its mark, or 0 for one that stands beside its row.</summary>
		public int Number { get; set; }

		public List<string> Heading { get; set; } = [];

		public List<string> Lines { get; set; } = [];

		public double Height => (Heading.Count * LineHeight(SequenceLabelKind.RemarkHeading)) + (Lines.Count * LineHeight(SequenceLabelKind.Remark));
	}

	/// <summary>What an <c>@phase</c> starts, up to the next one or the end.</summary>
	private sealed class Phase(List<string> lines, int first)
	{
		public List<string> Lines { get; } = lines;

		/// <summary>The index of its first item.</summary>
		public int First { get; } = first;

		/// <summary>The sum of its messages' times in milliseconds, or <c>null</c> where a sum would be wrong.</summary>
		public double? Total { get; set; }

		public bool Longest { get; set; }

		/// <summary>Whether a sender waits in it, which its messages' times do not hold.</summary>
		public bool HasWait { get; set; }

		public double Top { get; set; }

		public double Bottom { get; set; }

		/// <summary>The texts under the name.</summary>
		public List<(SequenceLabelKind Kind, string Text)> Words { get; } = [];
	}

	private sealed partial class Step
	{
		private readonly List<Phase> _phases = [];
		private readonly List<FrameNote> _marks = [];
		private readonly List<FrameNote> _strayNotes = [];
		private double _markWidth;
		private double? _timesRight;
		private double _notesLeft;
		private double _bandLeft;

		/// <summary>The place of the wait that was drawn last, until its message is drawn.</summary>
		private ShapeBounds _wait = ShapeBounds.None;

		/// <summary>The bottom of the last note beside a row, which the next one stands under.</summary>
		private double _notesBottom = double.NegativeInfinity;

		private void StartPhase(IReadOnlyList<MermaidAnnotation> annotations)
		{
			if (SequenceDetails.ValueOf(annotations, "phase") is { } name)
			{
				_phases.Add(new Phase(Wrapped(PlainParts(name), SequenceLabelKind.Phase, WidestPhase, WidestPhaseWord), _items.Count));
			}
		}

		/// <summary>
		/// Whether a message in <paramref name="branch"/> has no place of its own in the sum of a phase: the branches of a
		/// <c>par</c> run at the same time, and an <c>else</c> or an <c>option</c> in place of the branch before it.
		/// </summary>
		private static bool IsApart(Branch? branch)
		{
			for (; branch is not null; branch = branch.Block.Parent)
			{
				if (branch.Block.Start.Type is SequenceLineType.ParStart or SequenceLineType.ParOverStart || branch != branch.Block.Branches[0])
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>
		/// Reads what the participants are and the notes of every statement. A note of a group or a participant is a mark,
		/// and one of a row is a mark only when it has no room beside it. The marks are numbered from the top.
		/// </summary>
		private void ReadNotes()
		{
			foreach (var (actor, annotations) in _db.ActorAnnotations)
			{
				if (_byName.TryGetValue(actor, out var column))
				{
					column.About = SequenceDetails.ValueOf(annotations, "about") ?? column.About;
					AddRemarks(column.Remarks, annotations);
				}
				else
				{
					foreach (var note in Remarks(annotations))
					{
						_strayNotes.Add(note.Note);
					}
				}
			}

			foreach (var box in _db.Boxes)
			{
				if (box.Annotations.Count == 0)
				{
					continue;
				}

				if (_groups.Find(g => g.Source == box) is { } group)
				{
					AddRemarks(group.Remarks, box.Annotations);
				}
				else
				{
					foreach (var note in Remarks(box.Annotations))
					{
						_strayNotes.Add(note.Note);
					}
				}
			}

			var count = 0;
			foreach (var group in _groups)
			{
				count += group.Remarks.Count;
			}

			foreach (var column in _columns)
			{
				count += column.Remarks.Count;
			}

			foreach (var item in _items)
			{
				if (item.Message is { } message && message.Annotations.Count > 0 && !item.IsWait)
				{
					AddRemarks(item.Remarks, message.Annotations);
					count += item.Remarks.Count;
				}
			}

			_markWidth = NumberedMark.Width(Math.Max(1, count), _family, _measurer);
			foreach (var group in _groups)
			{
				Number(group.Remarks);
			}

			foreach (var column in _columns)
			{
				if (column.CreatedBy is null)
				{
					Number(column.Remarks);
				}
			}

			foreach (var item in _items)
			{
				_checkpoint.Check();
				if (item.Creates)
				{
					Number(item.To!.Remarks);
				}

				var lines = 0;
				foreach (var remark in item.Remarks)
				{
					remark.Heading = remark.Note.Heading is { } heading ? Wrapped(PlainParts(heading), SequenceLabelKind.RemarkHeading, WidestRemark, WidestRemark) : [];
					remark.Lines = Wrapped(PlainParts(remark.Note.Text), SequenceLabelKind.Remark, WidestRemark, WidestRemark);
					var own = remark.Heading.Count + remark.Lines.Count;
					if (lines + own <= MostRemarkLines)
					{
						lines += own;
					}
					else
					{
						Number(remark);
					}
				}
			}
		}

		private static List<Remark> Remarks(IReadOnlyList<MermaidAnnotation> annotations)
		{
			var remarks = new List<Remark>();
			AddRemarks(remarks, annotations);
			return remarks;
		}

		private static void AddRemarks(List<Remark> remarks, IReadOnlyList<MermaidAnnotation> annotations)
		{
			foreach (var annotation in annotations)
			{
				if (annotation is { Word: "note", Ignored: false, Value: { } value })
				{
					remarks.Add(new Remark(value));
				}
			}
		}

		private void Number(List<Remark> remarks)
		{
			foreach (var remark in remarks)
			{
				Number(remark);
			}
		}

		private void Number(Remark remark)
		{
			_marks.Add(remark.Note);
			remark.Number = _marks.Count;
		}

		/// <summary>The longest message, and the total of each phase that has one.</summary>
		private void ReadTimes()
		{
			var (least, most) = (double.PositiveInfinity, double.NegativeInfinity);
			foreach (var item in _items)
			{
				if (item.Details?.Took is { } took)
				{
					(least, most) = (Math.Min(least, took), Math.Max(most, took));
				}
			}

			foreach (var item in _items)
			{
				item.Longest = least < most && item.Details?.Took == most;
			}

			// A phase without a total may be the longest one, so none is marked then.
			var known = true;
			(least, most) = (double.PositiveInfinity, double.NegativeInfinity);
			for (var i = 0; i < _phases.Count; i++)
			{
				var phase = _phases[i];
				ReadTotal(phase, i + 1 < _phases.Count ? _phases[i + 1].First : _items.Count);
				known &= phase.Total is not null;
				(least, most) = (Math.Min(least, phase.Total ?? 0), Math.Max(most, phase.Total ?? 0));
			}

			foreach (var phase in _phases)
			{
				if (phase.Total is not { } total)
				{
					continue;
				}

				phase.Longest = known && least < most && total == most;
				phase.Words.Add((phase.Longest ? SequenceLabelKind.LongestPhaseTime : SequenceLabelKind.PhaseTime, SequenceDetails.TimeText(total)));
				if (phase.Longest)
				{
					phase.Words.Add((SequenceLabelKind.TimeWord, LongestWord));
				}

				if (phase.HasWait)
				{
					phase.Words.Add((SequenceLabelKind.TimeWord, "without the wait"));
				}
			}
		}

		private const string LongestWord = "longest";

		private void ReadTotal(Phase phase, int end)
		{
			var total = 0.0;
			var messages = 0;
			var whole = true;
			for (var i = phase.First; i < end; i++)
			{
				var item = _items[i];
				if (item.IsWait)
				{
					phase.HasWait = true;
				}
				else if (item.Block is null && !item.IsNote)
				{
					messages++;
					whole &= !item.Apart && item.Details?.Took is not null;
					total += item.Details?.Took ?? 0;
				}
			}

			phase.Total = whole && messages > 0 ? total : null;
		}

		/// <summary>An entry for each sign of how a message went that the picture has, and one for the waits.</summary>
		private List<LegendEntry> Legend()
		{
			var (retried, failed, worked, waits) = (false, false, false, false);
			foreach (var item in _items)
			{
				waits |= item.IsWait;
				retried |= item.Details is { Retried: true };
				failed |= item.Details is { Failed: true };
				worked |= item.Details is { Worked: true };
			}

			var legend = new List<LegendEntry>();
			if (failed)
			{
				legend.Add(LegendEntry.Sign("Failed", _colors.Failed));
			}

			if (retried)
			{
				legend.Add(LegendEntry.Sign("Tried again", _colors.Retried));
			}

			if (worked)
			{
				legend.Add(LegendEntry.Sign("Worked", _colors.Worked));
			}

			if (waits)
			{
				legend.Add(LegendEntry.Hatch("Waiting", _colors.Wait));
			}

			return legend;
		}

		private string ColorOf(Item item) => item.Details switch
		{
			{ Failed: true } => _colors.Failed.Outline,
			{ Worked: true } => _colors.Worked.Outline,
			{ Retried: true } => _colors.Retried.Outline,
			_ => _colors.Line,
		};

		private void DrawSigns(SequenceArrowRow row, Item item, double x, double middle)
		{
			if (item.Details is not { } details)
			{
				return;
			}

			if (details.Retried)
			{
				row.Signs.Add((_colors.Retried, x + SignRadius, middle));
				x += (2 * SignRadius) + NumberGap;
			}

			if (details.Failed || details.Worked)
			{
				row.Signs.Add((details.Failed ? _colors.Failed : _colors.Worked, x + SignRadius, middle));
			}
		}

		/// <summary>The text of an annotation between its <c>br</c> tags. It has no entity codes and no other tag.</summary>
		private static List<string> PlainParts(string text)
		{
			var parts = new List<string>();
			foreach (var line in MermaidText.SplitBreaks(text))
			{
				var part = line.ToString().Trim();
				if (part.Length > 0)
				{
					parts.Add(part);
				}
			}

			return parts;
		}

		/// <summary>How far right of its sender's lifeline the text of a wait starts.</summary>
		private static double WaitReach(Item item) => Math.Max(BarHalf, RightEdge(item.From!, item, joined: false)) + LoopTextGap;

		private void KeepWait(Item item)
		{
			item.Lines = Wrapped(item.Parts, SequenceLabelKind.Wait, WidestLoopText, WidestMessageWord);
			item.Width = Widest(item.Lines, SequenceLabelKind.Wait);
			var from = item.From!.Index;
			if (from + 1 < _columns.Count)
			{
				_places.Keep(from, from + 1, WaitReach(item) + item.Width + TextPadding + LeftEdge(_columns[from + 1], item));
			}
		}

		private void DrawWait(SequenceEnhancedDrawing drawing, Item item, double x, double y)
		{
			var depth = Depth(item.From!, item.Index, joined: false);
			var left = x + _places[item.From!.Index] - BarHalf + (Math.Max(0, depth - 1) * BarStep);
			var box = SequenceRect.FromEdges(left, y + item.Top + WaitGap, left + (2 * BarHalf), y + item.JoinY);
			var middle = ((box.Y + box.Bottom) / 2) - ((item.Lines.Count - 1) * LineHeight(SequenceLabelKind.Wait) / 2);
			_wait = new ShapeBounds(box.X, box.Y, Math.Max(box.Right, x + item.Left + item.Width), box.Bottom);
			drawing.Waits.Add(new SequenceWait(item.Follower!, box, new SequenceLabel(SequenceLabelKind.Wait, item.Lines, x + item.Left, middle, -1, _colors.Text)));
		}

		/// <summary>The columns of the times and the notes at the right of the lifelines, and the names of the phases at the left.</summary>
		private void PlaceSides()
		{
			var (times, notes) = (0.0, 0.0);
			foreach (var item in _items)
			{
				if (item.Details?.TookText is { } time)
				{
					times = Math.Max(times, Math.Max(Width(TimeHead, SequenceLabelKind.TimeWord), Width(time, TimeKind(item))));
					times = item.Longest ? Math.Max(times, Width(LongestWord, SequenceLabelKind.TimeWord)) : times;
				}

				var marks = 0;
				foreach (var remark in item.Remarks)
				{
					if (remark.Number > 0)
					{
						marks++;
					}
					else
					{
						notes = Math.Max(notes, Math.Max(Widest(remark.Heading, SequenceLabelKind.RemarkHeading), Widest(remark.Lines, SequenceLabelKind.Remark)));
					}
				}

				notes = Math.Max(notes, Math.Min(marks, MarksInRow) * (_markWidth + MarkGap));
			}

			if (times > 0)
			{
				_right += SideGap + times;
				_timesRight = _right;
			}

			if (notes > 0)
			{
				_notesLeft = _right + SideGap;
				_right = _notesLeft + notes;
			}

			if (_phases.Count > 0)
			{
				var names = 0.0;
				foreach (var phase in _phases)
				{
					names = Math.Max(names, Widest(phase.Lines, SequenceLabelKind.Phase));
					foreach (var (kind, text) in phase.Words)
					{
						names = Math.Max(names, Width(text, kind));
					}
				}

				_bandLeft = _left - SideGap - names - BandInset;
				_left = _bandLeft;
				_right += BandInset;
			}
		}

		private const string TimeHead = "Time";

		private static SequenceLabelKind TimeKind(Item item) => item.Longest ? SequenceLabelKind.LongestTime : SequenceLabelKind.Time;

		/// <summary>The number of marks that stand beside each other under the notes of a row.</summary>
		private int MarksInRow => (int)Math.Floor(WidestRemark / (_markWidth + MarkGap));

		private double MarksWidth(List<Remark> remarks) => remarks.Count * (MarkGap + _markWidth);

		/// <summary>Draws the marks of a card or a group to the right from <paramref name="x"/>.</summary>
		private void DrawMarks(SequenceEnhancedDrawing drawing, string? follower, List<Remark> remarks, double x, double middle)
		{
			if (remarks.Count == 0)
			{
				return;
			}

			var side = new SequenceSide(follower);
			drawing.Sides.Add(side);
			foreach (var remark in remarks)
			{
				side.Marks.Add((remark.Number, x + MarkGap + (_markWidth / 2), middle));
				x += MarkGap + _markWidth;
			}
		}

		/// <summary>
		/// Finds where the time and the notes of an item stand whose row may start at <paramref name="y"/>, and returns where
		/// the row starts, which is further down when the notes of a row before it reach there.
		/// </summary>
		private double PlaceSide(Item item, double y)
		{
			var line = LineHeight(SequenceLabelKind.Remark);
			var offset = item.Block is not null ? FrameRowGap + TabPaddingY + (line / 2)
				: item.IsNote ? 5 + NotePaddingY + (line / 2)
				: item.From == item.To ? RowBottom + (LoopRowHeight(item) / 2) + (item.Creates ? RowTop + _cardHeight : 0)
				: LineOffset(item) - TextLift - (line / 2);
			if (item.Remarks.Count > 0)
			{
				y = Math.Max(y, _notesBottom + RemarkGap - offset + (line / 2));
				_notesBottom = y + offset - (line / 2) + NotesHeight(item);
			}

			item.SideY = y + offset;
			return y;
		}

		private double NotesHeight(Item item)
		{
			var height = 0.0;
			var marks = 0;
			foreach (var remark in item.Remarks)
			{
				if (remark.Number > 0)
				{
					marks++;
				}
				else
				{
					height += remark.Height + RemarkGap;
				}
			}

			return height + (Math.Ceiling(marks / (double)MarksInRow) * (NumberedMark.Height + RemarkGap));
		}

		/// <summary>
		/// Ends the phase at <paramref name="index"/>, if there is one, under its rows, the notes beside them and its name, and
		/// returns where the next row may start.
		/// </summary>
		private double EndPhase(int index, double y)
		{
			y = Math.Max(y, _notesBottom);
			if (index < 0)
			{
				return y;
			}

			var phase = _phases[index];
			var words = phase.Lines.Count * LineHeight(SequenceLabelKind.Phase);
			foreach (var (kind, _) in phase.Words)
			{
				words += LineHeight(kind);
			}

			phase.Bottom = Math.Max(y + BandPadding, phase.Top + (2 * (BandPadding + RowTop)) + words);
			return phase.Bottom + BandGap;
		}

		private void DrawPhases(SequenceEnhancedDrawing drawing, double x, double y)
		{
			foreach (var phase in _phases)
			{
				var band = new SequenceBand(SequenceRect.FromEdges(x + _bandLeft, y + phase.Top, x + _right, y + phase.Bottom));
				var (left, top) = (band.Box.X + BandInset, band.Box.Y + BandPadding + RowTop);
				if (phase.Lines.Count > 0)
				{
					band.Labels.Add(new SequenceLabel(SequenceLabelKind.Phase, phase.Lines, left, top + (LineHeight(SequenceLabelKind.Phase) / 2), -1, _colors.Text));
					top += phase.Lines.Count * LineHeight(SequenceLabelKind.Phase);
				}

				foreach (var (kind, text) in phase.Words)
				{
					band.Labels.Add(new SequenceLabel(kind, [text], left, top + (LineHeight(kind) / 2), -1, kind == SequenceLabelKind.TimeWord ? _colors.Quiet : _colors.Text));
					top += LineHeight(kind);
				}

				drawing.Bands.Add(band);
			}
		}

		private void DrawSides(SequenceEnhancedDrawing drawing, double x, double y)
		{
			if (_timesRight is { } right)
			{
				var head = new SequenceSide(null);
				drawing.Sides.Add(head);
				head.Labels.Add(new SequenceLabel(SequenceLabelKind.TimeWord, [TimeHead], x + right, y + _cardsTop + _cardHeight - (LineHeight(SequenceLabelKind.TimeWord) / 2), 1, _colors.Quiet));
			}

			foreach (var item in _items)
			{
				_checkpoint.Check();
				if (item.Details?.TookText is null && item.Remarks.Count == 0)
				{
					continue;
				}

				var side = new SequenceSide(item.Follower);
				drawing.Sides.Add(side);
				var middle = y + item.SideY;
				var top = middle - (LineHeight(SequenceLabelKind.Remark) / 2);
				var extent = ShapeBounds.None;
				if (item.Details?.TookText is { } time)
				{
					var end = x + _timesRight!.Value;
					side.Labels.Add(new SequenceLabel(TimeKind(item), [time], end, middle, 1, _colors.Text));
					extent = new ShapeBounds(end - Width(time, TimeKind(item)), top, end, top + LineHeight(TimeKind(item)));
					if (item.Longest)
					{
						side.Labels.Add(new SequenceLabel(SequenceLabelKind.TimeWord, [LongestWord], end, middle + LineHeight(SequenceLabelKind.TimeWord), 1, _colors.Quiet));
						extent = extent.Union(new ShapeBounds(end - Width(LongestWord, SequenceLabelKind.TimeWord), top, end, top + LineHeight(TimeKind(item)) + LineHeight(SequenceLabelKind.TimeWord)));
					}
				}

				if (item.Remarks.Count > 0)
				{
					var end = DrawRemarks(side, item, x + _notesLeft, top);
					extent = extent.Union(new ShapeBounds(x + _notesLeft, top, end, top + NotesHeight(item) - RemarkGap));
				}

				if (item.Row is { } row)
				{
					row.Extent = row.Extent.Union(extent);
					row.SidesRight = extent.MaxX;
				}
			}
		}

		/// <summary>Draws the notes beside the row of an item, and returns where the widest one ends.</summary>
		private double DrawRemarks(SequenceSide side, Item item, double x, double top)
		{
			var right = x;
			foreach (var remark in item.Remarks)
			{
				if (remark.Number > 0)
				{
					continue;
				}

				Add(SequenceLabelKind.RemarkHeading, remark.Heading);
				Add(SequenceLabelKind.Remark, remark.Lines);
				top += RemarkGap;
			}

			var at = 0;
			foreach (var remark in item.Remarks)
			{
				if (remark.Number > 0)
				{
					var row = Math.Floor(at / (double)MarksInRow);
					var left = x + ((at - (row * MarksInRow)) * (_markWidth + MarkGap));
					right = Math.Max(right, left + _markWidth);
					side.Marks.Add((remark.Number, left + (_markWidth / 2), top + (row * (NumberedMark.Height + RemarkGap)) + (NumberedMark.Height / 2)));
					at++;
				}
			}

			return right;

			void Add(SequenceLabelKind kind, List<string> lines)
			{
				if (lines.Count > 0)
				{
					right = Math.Max(right, x + Widest(lines, kind));
					side.Labels.Add(new SequenceLabel(kind, lines, x, top + (LineHeight(kind) / 2), -1, kind == SequenceLabelKind.Remark ? _colors.Quiet : _colors.Text));
					top += lines.Count * LineHeight(kind);
				}
			}
		}
	}
}
