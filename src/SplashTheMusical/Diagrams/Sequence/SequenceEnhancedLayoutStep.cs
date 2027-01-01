using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>
/// Lays a sequence diagram out with a card for each participant and a row for each message and note, over the same
/// <see cref="SequenceDb"/> as <see cref="SequenceLayoutStep"/>.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="SequenceColumns"/> keeps the lifelines as far apart as the cards, the messages and the notes need. A message
/// between two neighbours has its text over its line in the gap. One that passes other lifelines has its text in the gap
/// that is nearest to its middle and wide enough, and in any other case across the lifelines, which the text interrupts.
/// A text never stands on an activation.
/// </para>
/// <para>
/// A block such as <c>loop</c> is a frame around the lifelines, the texts and the frames of what it holds. Its start and each
/// of its branches have a row of their own for the tab with their word and their text, so a tab covers no message. A
/// <c>rect</c> is an area of its colour without a tab.
/// </para>
/// <para>
/// A statement counts from the message, the note, or the start, branch or end of a block before it, so an activation starts
/// at the line of the message it follows. One that the source does not end runs to the end of its lifeline.
/// </para>
/// <para>
/// The annotations add what stands outside the lifelines: the bands of the phases with their names at the left, and the
/// times and the notes in columns at the right, each in the row of its statement.
/// </para>
/// </remarks>
internal static partial class SequenceEnhancedLayoutStep
{
	/// <summary>The height of the pill around a message's number.</summary>
	public const double NumberHeight = 14;

	/// <summary>The radius of a central connection's circle.</summary>
	public const double CircleRadius = 5;

	/// <summary>Half of the cross at the end of a destroyed participant.</summary>
	public const double LifeEndRadius = 5;

	/// <summary>How much of the text's colour every second branch of a block has.</summary>
	public const double BranchTint = 0.05;

	private const double WidestName = 150;

	/// <summary>The widest name or message that is one word, which is broken only over this.</summary>
	private const double WidestNameWord = 230;

	/// <summary>The width over which a message wraps, unless its columns have more room anyway.</summary>
	private const double WidestMessage = 220;
	private const double WidestMessageWord = 420;
	private const double WidestMessageInRoom = 420;
	private const double WidestLoopText = 190;
	private const double WidestNote = 200;
	private const double WidestTitle = 220;

	private const double CardPaddingX = 12;
	private const double CardPaddingY = 8;
	private const double LeastCardWidth = 72;
	private const double LeastCardHeight = 36;
	private const double CardGap = 18;
	private const double SignGap = 7;
	private const double PanelPadding = 10;
	private const double PanelGap = 8;
	private const double TitlePadding = 7;

	private const double BarHalf = 5;

	/// <summary>How far right of the one around it a nested activation stands.</summary>
	private const double BarStep = 5;
	private const double LeastBar = 14;

	/// <summary>The room between a message's text and the lifelines beside it, which an arrowhead stands in.</summary>
	private const double TextPadding = 12;
	private const double NumberGap = 5;
	private const double LoopWidth = 26;
	private const double LoopHeight = 18;
	private const double LoopTextGap = 7;

	private const double NoteGap = 10;
	private const double NotePaddingX = 10;
	private const double NotePaddingY = 6;

	/// <summary>How far a note over several participants reaches past the lifelines of the outer two.</summary>
	private const double NoteReach = 24;

	/// <summary>Keeps a text in the width that it was measured to need, after the places are summed up.</summary>
	private const double Rounding = 0.01;

	private const double RowsGap = 8;
	private const double RowTop = 7;
	private const double TextLift = 4;
	private const double RowBottom = 8;
	private const double LifeEndDrop = 13;

	/// <summary>The least room between a lifeline and the side of a block around it.</summary>
	private const double FrameReach = 18;

	/// <summary>The room between an activation, a text, a note or a card and the side of the block around it.</summary>
	private const double FramePadding = 10;

	/// <summary>The room between the sides of a block and of the one around it.</summary>
	private const double FrameStep = 8;

	/// <summary>The room between the side of a block and the next lifeline, with the activations on it.</summary>
	private const double FrameGap = 8;

	/// <summary>The room over and under a block, and over the line between two branches.</summary>
	private const double FrameRowGap = 6;
	private const double WidestBlockTitle = 220;
	private const double TabPaddingX = 8;
	private const double TabPaddingY = 3;
	private const double TabWordGap = 6;

	/// <summary>The height of the rows over which the cards are repeated under them.</summary>
	private const double TallRows = 620;

	public static SequenceLayout Run(SequenceDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	public static FontSpec Font(SequenceLabelKind kind, string family) => kind switch
	{
		SequenceLabelKind.Name => new(family, 13, 700),
		SequenceLabelKind.Group => new(family, 12, 700),
		SequenceLabelKind.Kind or SequenceLabelKind.Links or SequenceLabelKind.About or SequenceLabelKind.TimeWord => new(family, 11),
		SequenceLabelKind.Number => new(family, 10, 700),
		SequenceLabelKind.Block or SequenceLabelKind.Phase or SequenceLabelKind.LongestPhaseTime or SequenceLabelKind.LongestTime or SequenceLabelKind.RemarkHeading => new(family, 12, 700),
		_ => new(family, 12),
	};

	public static double LineHeight(SequenceLabelKind kind) => kind switch
	{
		SequenceLabelKind.Name or SequenceLabelKind.Group => 16,
		SequenceLabelKind.Kind or SequenceLabelKind.Links or SequenceLabelKind.About or SequenceLabelKind.TimeWord => 14,
		_ => 15,
	};

	/// <summary>A participant with its card and the place of its lifeline.</summary>
	private sealed class Column(SequenceDbActor actor, int index)
	{
		public SequenceDbActor Actor { get; } = actor;

		public int Index { get; } = index;

		public List<string> Name { get; set; } = [];

		public string? Kind { get; set; }

		public List<string> Links { get; set; } = [];

		public string? About { get; set; }

		public List<string> AboutLines { get; set; } = [];

		/// <summary>The notes about it, as numbered marks on its card.</summary>
		public List<Remark> Remarks { get; } = [];

		/// <summary>The width of the texts beside the sign.</summary>
		public double TextWidth { get; set; }

		public double CardWidth { get; set; }

		public double CardHeight { get; set; }

		/// <summary>Half of what the column keeps free for its card, or for the title of a group that it is alone in.</summary>
		public double Half { get; set; }

		/// <summary>The item that creates it, or <c>null</c> for one that is there from the start.</summary>
		public Item? CreatedBy { get; set; }

		public bool Destroyed { get; set; }

		public double CardTop { get; set; }

		public double LifeTop { get; set; }

		public double? LifeBottom { get; set; }

		public List<Bar> Bars { get; } = [];

		public List<Bar> Open { get; } = [];

		/// <summary>The most activations that stand beside each other on the lifeline.</summary>
		public int Levels { get; set; }

		/// <summary>The number of open activations after each statement that changed it, by the item before the statement.</summary>
		public List<(int Item, int Depth)> Depths { get; } = [];

		/// <summary>Where a text stands across the lifeline.</summary>
		public List<(double Top, double Bottom)> Cuts { get; } = [];
	}

	/// <param name="element">What an animation knows it as, as <see cref="SequenceActiveBar.Element"/> is.</param>
	private sealed class Bar(Column column, int level, string element)
	{
		public Column Column { get; } = column;

		public string Element { get; } = element;

		public int Level { get; } = level;

		public double Top { get; set; }

		public double? Bottom { get; set; }
	}

	/// <summary>
	/// A message, the wait before one, a note, or the start, a branch or the end of a block, each with a row. The one before the first row holds
	/// the activations that start there.
	/// </summary>
	private sealed class Item(SequenceDbMessage? message, int index, Column? from, Column? to)
	{
		/// <summary>The message, or <c>null</c> before the first row.</summary>
		public SequenceDbMessage? Message { get; } = message;

		/// <summary>The animation id of the follower that holds its wait, its time and its notes, or <c>null</c> for a block.</summary>
		public string? Follower { get; init; }

		/// <summary>The message as it is drawn.</summary>
		public SequenceArrowRow? Row { get; set; }

		public int Index { get; } = index;

		public Column? From { get; } = from;

		public Column? To { get; } = to;

		/// <summary>The block that starts, goes on or ends here, or <c>null</c> for a message and a note, which have participants.</summary>
		public Block? Block { get; init; }

		/// <summary>The branch of <see cref="Block"/> that starts here, or <c>null</c> where the block ends.</summary>
		public Branch? Branch { get; init; }

		public bool IsNote => Message is { Type: SequenceLineType.Note };

		/// <summary>Whether it is the wait of the sender before <see cref="Message"/>, whose row is the next one.</summary>
		public bool IsWait { get; init; }

		/// <summary>What the annotations above a message say, or <c>null</c> without any.</summary>
		public SequenceDetails? Details { get; init; }

		/// <summary>Whether another message of its block may run at the same time or in its place.</summary>
		public bool Apart { get; init; }

		public bool Longest { get; set; }

		/// <summary>The notes about it, at the right of its row.</summary>
		public List<Remark> Remarks { get; } = [];

		/// <summary>The middle of the first line of what stands at the right of the row.</summary>
		public double SideY { get; set; }

		/// <summary>The source's lines, as they are shown.</summary>
		public List<string> Parts { get; init; } = [];

		public List<string> Lines { get; set; } = [];

		/// <summary>The width of <see cref="Lines"/>, with the number before them.</summary>
		public double Width { get; set; }

		public string? Number { get; set; }

		/// <summary>The width of the number's pill.</summary>
		public double PillWidth { get; set; }

		/// <summary>The width of the number's pill and the signs, with the gap after each.</summary>
		public double LeadWidth { get; set; }

		/// <summary>Whether its line creates its receiver, whose card stands at the line's end.</summary>
		public bool Creates { get; set; }

		public bool Destroys { get; set; }

		public List<Bar> Starts { get; } = [];

		public List<Bar> Ends { get; } = [];

		/// <summary>The left of the text, or of a note's box.</summary>
		public double Left { get; set; }

		/// <summary>The width of a note's box.</summary>
		public double BoxWidth { get; set; }

		public double Top { get; set; }

		/// <summary>The message's line, or the upper one of a loop.</summary>
		public double LineY { get; set; }

		/// <summary>Where the activations of the statements after it start and end.</summary>
		public double JoinY { get; set; }

		public double Bottom { get; set; }
	}

	/// <summary>A block of the source, such as <c>loop</c> or <c>rect</c>, with the lifelines that it is around.</summary>
	private sealed class Block(SequenceDbMessage start, Branch? parent)
	{
		/// <summary>The statement that starts it. A <c>rect</c> has its colour as the text.</summary>
		public SequenceDbMessage Start { get; } = start;

		/// <summary>The branch that it stands in, or <c>null</c> for one that stands in no block.</summary>
		public Branch? Parent { get; } = parent;

		/// <summary>Whether it stands in the band of a phase.</summary>
		public bool InPhase { get; init; }

		public bool IsRect => Start.Type == SequenceLineType.RectStart;

		/// <summary>What it holds, in one branch or more. The first one starts where the block does.</summary>
		public List<Branch> Branches { get; } = [];

		/// <summary>The first lifeline in it, or -1 while it holds nothing.</summary>
		public int First { get; private set; } = -1;

		public int Last { get; private set; } = -1;

		/// <summary>How far left of its first lifeline it reaches.</summary>
		public double Before { get; private set; }

		/// <summary>How far right of its last lifeline it reaches.</summary>
		public double After { get; set; }

		public double Left { get; set; }

		public double Right { get; set; }

		public double Bottom { get; set; }

		public void Hold(int first, double before, int last, double after)
		{
			if (First < 0 || first < First)
			{
				(First, Before) = (first, before);
			}
			else if (first == First)
			{
				Before = Math.Max(Before, before);
			}

			if (last > Last)
			{
				(Last, After) = (last, after);
			}
			else if (last == Last)
			{
				After = Math.Max(After, after);
			}
		}
	}

	/// <summary>A part of a block, such as what an <c>else</c> starts, with the tab at its top.</summary>
	private sealed class Branch(Block block, string word, List<string> parts)
	{
		public Block Block { get; } = block;

		/// <summary>The keyword of the source, or nothing for a <c>rect</c>, which has no tab.</summary>
		public string Word { get; } = word;

		public double WordWidth { get; init; }

		public List<string> Parts { get; } = parts;

		public List<string> Lines { get; set; } = [];

		public double TabWidth { get; set; }

		public double TabHeight => (Math.Max(1, Lines.Count) * LineHeight(SequenceLabelKind.BlockTitle)) + (2 * TabPaddingY);

		public double Top { get; set; }

		/// <summary>What the branch is drawn on, which is the colour around its block unless the branch has a tint.</summary>
		public SchemeColor Fill { get; set; }
	}

	/// <summary>The neighbours that one <c>box</c> group of the source holds.</summary>
	private sealed class Group(SequenceDbBox source, int first)
	{
		public SequenceDbBox Source { get; } = source;

		public int First { get; } = first;

		public int Last { get; set; } = first;

		public List<string> Parts { get; set; } = [];

		public List<string> Lines { get; set; } = [];

		public SchemeColor Fill { get; set; }

		/// <summary>The notes about it, as numbered marks beside its title.</summary>
		public List<Remark> Remarks { get; } = [];
	}

	private sealed partial class Step
	{
		private readonly SequenceDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly SequenceDb _db;
		private readonly SequenceConf _conf;
		private readonly ITextMeasurer _measurer;
		private readonly Checkpoint _checkpoint;
		private readonly string _family;
		private readonly List<Column> _columns = [];
		private readonly Dictionary<string, Column> _byName = new(StringComparer.Ordinal);
		private readonly List<Group> _groups = [];
		private readonly List<Item> _items = [];

		/// <summary>The blocks in the source's order, so each stands after the one around it.</summary>
		private readonly List<Block> _blocks = [];
		private readonly Item _head = new(null, -1, null, null);

		/// <summary>The animation id of each activation, by the db id of the statement that starts it.</summary>
		private readonly Dictionary<int, string> _activations = [];
		private readonly SequenceColumns _places;
		private readonly SequenceColors _colors;
		private double _cardHeight = LeastCardHeight;
		private double _cardsTop;
		private double _rowsBottom;
		private double? _repeatTop;
		private double _bottom;
		private double _left = double.PositiveInfinity;
		private double _right = double.NegativeInfinity;

		public Step(SequenceDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_db = SequenceDb.From(document);
			_conf = SequenceConf.From(context.Config);
			_measurer = context.TextMeasurer;
			_checkpoint = context.Checkpoint;
			_family = Mermaid.FontFamily(context.Config);
			ReadColumns();
			ReadActivations();
			ReadItems();
			_places = new SequenceColumns(_columns.Count);
			_colors = Colors(DiagramTones.Of(context));
		}

		public SequenceLayout Run()
		{
			ReadNotes();
			ReadTimes();
			MeasureCards();
			KeepApart();
			_places.Solve(_checkpoint);
			WidenForTexts();
			PlaceAcross();
			PlaceSides();
			PlaceDown();
			var (width, height) = _columns.Count == 0 ? (0.0, 0.0) : (_right - _left, _bottom);

			// A diagram with any part of the frame has the frame's margin, and any other one the same margin of its own.
			var title = _document.DiagramTitle ?? _document.Title;
			var words = DiagramFrame.Of(_document.DiagramAnnotations, title is null ? null : EntityCodes.Decode(title), Legend(), _marks, _strayNotes);
			var margin = 0.0;
			var frame = FrameLayout.Of(words, width, height, _context);
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, width + (2 * margin), height + (2 * margin), _context);
			}

			var drawing = new SequenceEnhancedDrawing(frame, _colors)
			{
				CornerRadius = _context.Look.CornerRadius ?? 6,
				Shadow = _context.Look.Shadow,
				Sheen = ReadableSheen(_context.Look.Sheen, _colors),
			};
			if (_columns.Count > 0)
			{
				Draw(drawing, frame.PictureX + margin - _left, frame.PictureY + margin);
			}

			return new SequenceLayout(
				frame.Width,
				_context.Config.Sequence.UseMaxWidth ?? true ? null : frame.Height,
				new SvgViewBox(0, 0, frame.Width, frame.Height),
				_conf.Look,
				[],
				[],
				[],
				new SequenceLayoutParts([], [], [], []),
				SequenceStyles.Styling(_context.Config, new SequencePalette(_context.Config)))
			{
				Conf = _conf,
				Enhanced = drawing,
			};
		}

		/// <summary>The drawn participants in the db's order, and the groups of neighbours in one box.</summary>
		private void ReadColumns()
		{
			HashSet<string>? used = null;
			if (_conf.HideUnusedParticipants)
			{
				used = new HashSet<string>(StringComparer.Ordinal);
				foreach (var message in _db.Messages)
				{
					if (message.From is { } from)
					{
						used.Add(from);
					}

					if (message.To is { } to)
					{
						used.Add(to);
					}
				}
			}

			foreach (var actor in _db.Actors)
			{
				if (used is not null && !used.Contains(actor.Name))
				{
					continue;
				}

				var column = new Column(actor, _columns.Count);
				_columns.Add(column);
				_byName[actor.Name] = column;
				if (actor.Box is not { } box)
				{
					continue;
				}

				if (_groups.Count > 0 && _groups[^1].Source == box && _groups[^1].Last == column.Index - 1)
				{
					_groups[^1].Last = column.Index;
				}
				else
				{
					_groups.Add(new Group(box, column.Index) { Parts = Parts(box.Name) });
				}
			}
		}

		private SequenceColors Colors(DiagramTones tones)
		{
			var variables = _context.Config.ThemeVariables;
			var background = AnimationRoles.Opaque(AnimationRoles.Variable(variables, "background"), SchemeColor.White);
			var plain = tones[DiagramTone.Plain];
			var ink = SchemeColor.FromKhroma(plain.Text);
			SchemeColor Of(string name, SchemeColor fallback) => AnimationRoles.Opaque(AnimationRoles.Variable(variables, name), fallback);

			var dark = background.Luminance < 0.18;
			var fills = new List<SchemeColor>(_groups.Count + 1) { background };
			foreach (var group in _groups)
			{
				group.Fill = PanelFill(group.Source.Fill, background, ink, dark);
				fills.Add(group.Fill);
			}

			var band = SchemeColor.Mix(ink, background, BandTint);
			for (var i = 1; i <= _groups.Count && _blocks.Count > 0; i++)
			{
				fills.Add(SchemeColor.Mix(ink, fills[i], BranchTint));
			}

			foreach (var block in _blocks)
			{
				_checkpoint.Check();
				var around = block.Parent?.Fill ?? (block.InPhase ? band : background);
				for (var i = 0; i < block.Branches.Count; i++)
				{
					var fill = block.IsRect ? RectFill(block.Start.Text, around, background, ink) : i % 2 == 1 ? SchemeColor.Mix(ink, around, BranchTint) : around;
					block.Branches[i].Fill = fill;
					if (!fills.Contains(fill))
					{
						fills.Add(fill);
					}
				}
			}

			for (var i = _phases.Count > 0 ? fills.Count - 1 : -1; i >= 0; i--)
			{
				fills.Add(SchemeColor.Mix(ink, fills[i], BandTint));
			}

			var behind = fills.ToArray();

			var text = SchemeColor.Readable(Of("signalTextColor", ink), behind, DiagramTones.TextContrast);
			var card = Of("actorBkg", SchemeColor.FromKhroma(plain.Fill));
			var note = Of("noteBkgColor", SchemeColor.FromKhroma(tones[DiagramTone.Ask].Fill));
			var bar = Of("activationBkgColor", card);
			var tab = Of("labelBoxBkgColor", card);
			var cardText = SchemeColor.Readable(Of("actorTextColor", ink), [card], DiagramTones.TextContrast);
			string Outline(string name, SchemeColor fill, double weight = 1)
			{
				var against = new SchemeColor[behind.Length + 1];
				behind.CopyTo(against, 0);
				against[^1] = fill;
				var color = SchemeColor.Mix(Of(name, SchemeColor.FromKhroma(plain.Outline)), background, weight);
				return SchemeColor.Readable(color, against, DiagramTones.LineContrast).Hex;
			}

			TonePaint Outcome(DiagramTone tone, ToneSign sign)
			{
				var paint = tones[tone];
				return new TonePaint(
					paint.Fill,
					SchemeColor.Readable(SchemeColor.FromKhroma(paint.Outline), behind, DiagramTones.LineContrast).Hex,
					paint.Text,
					paint.Label,
					sign);
			}

			var barOutline = Outline("activationBorderColor", bar);
			return new SequenceColors
			{
				Background = background.Hex,
				Text = text.Hex,
				Line = SchemeColor.Readable(Of("signalColor", ink), behind, DiagramTones.LineContrast).Hex,
				Lifeline = SchemeColor.Mix(text, background, 0.4).Hex,
				CardFill = card.Hex,
				CardOutline = Outline("actorBorder", card),
				CardText = cardText.Hex,
				CardQuiet = SchemeColor.Readable(SchemeColor.Mix(cardText, card, 0.72), [card], DiagramTones.TextContrast).Hex,
				NoteFill = note.Hex,
				NoteOutline = Outline("noteBorderColor", note),
				NoteText = SchemeColor.Readable(Of("noteTextColor", ink), [note], DiagramTones.TextContrast).Hex,
				BarFill = bar.Hex,
				BarOutline = barOutline,
				TabFill = tab.Hex,
				BranchTint = ink.Hex,
				FrameOutline = Outline("labelBoxBorderColor", tab, 0.65),
				TabText = SchemeColor.Readable(Of("labelTextColor", ink), [tab], DiagramTones.TextContrast).Hex,
				Quiet = SchemeColor.Readable(SchemeColor.Mix(text, background, 0.72), behind, DiagramTones.TextContrast).Hex,
				BandTint = ink.Hex,
				Failed = Outcome(DiagramTone.Fail, ToneSign.Cross),
				Retried = Outcome(DiagramTone.Active, ToneSign.Again),
				Worked = Outcome(DiagramTone.Good, ToneSign.Tick),
				Wait = new TonePaint(bar.Hex, barOutline, text.Hex, text.Hex, ToneSign.None),
				Tones = tones,
			};
		}

		/// <summary>
		/// The look's sheen, or none where it would hide the texts under it, as a white sheen does on the cards of a dark
		/// theme that the source sets.
		/// </summary>
		private static LookSheen? ReadableSheen(LookSheen? sheen, SequenceColors colors)
		{
			if (sheen is null)
			{
				return null;
			}

			var light = SchemeColor.Mix(SchemeColor.FromKhroma(sheen.Color), SchemeColor.FromKhroma(sheen.BottomColor ?? sheen.Color), 0.5);
			var weight = (sheen.TopOpacity + sheen.BottomOpacity) / 2;
			bool Reads(string text, string fill) =>
				SchemeColor.Contrast(SchemeColor.FromKhroma(text), SchemeColor.Mix(light, SchemeColor.FromKhroma(fill), weight)) >= DiagramTones.TextContrast;
			return Reads(colors.CardText, colors.CardFill) && Reads(colors.NoteText, colors.NoteFill) ? sheen : null;
		}

		/// <summary>
		/// The source's colour, or as much of it as keeps a text over it readable. A <c>rect</c> with no colour, or with one
		/// that cannot be told from what is around it, is a little darker or lighter than that.
		/// </summary>
		private static SchemeColor RectFill(string color, SchemeColor around, SchemeColor background, SchemeColor ink)
		{
			if (Khroma.TryRgba(color.Trim(), out var r, out var g, out var b, out var a) && a > 0)
			{
				var given = SchemeColor.FromRgb(r, g, b);
				var least = Math.Min(8, 0.72 * SchemeColor.Contrast(ink, background));
				var tint = SchemeColor.Mix(given, around, a);
				for (var step = 19; step >= 3 && SchemeColor.Contrast(ink, tint) < least; step--)
				{
					tint = SchemeColor.Mix(given, around, a * step / 20);
				}

				if (Shows(tint, around))
				{
					return tint;
				}
			}

			return SchemeColor.Mix(ink, around, 0.06);
		}

		/// <summary>
		/// A tint of the source's colour, so a text over it stays readable. A pale colour keeps more of itself than a strong
		/// one. A group with no colour, or with one that the background hides, has a grey.
		/// </summary>
		private static SchemeColor PanelFill(string color, SchemeColor background, SchemeColor ink, bool dark)
		{
			if (Khroma.TryRgba(color.Trim(), out var r, out var g, out var b, out var a) && a > 0)
			{
				var given = SchemeColor.FromRgb(r, g, b);
				var weight = Math.Min(1, (dark ? 62d : 51d) / Math.Max(1, Distance(given, background)));
				var tint = SchemeColor.Mix(given, background, Math.Clamp(a, 0.5, 1) * weight);
				if (Shows(tint, background))
				{
					return tint;
				}
			}

			return SchemeColor.Mix(ink, background, 0.06);
		}

		/// <summary>Whether a tint can be told from what is around it. A yellow on white differs in its colour and hardly in its contrast.</summary>
		private static bool Shows(SchemeColor tint, SchemeColor around) =>
			SchemeColor.Contrast(tint, around) > 1.03 || Distance(tint, around) >= 16;

		/// <summary>The largest difference of two colours in one of their channels.</summary>
		private static int Distance(SchemeColor a, SchemeColor b) =>
			Math.Max(Math.Abs(a.R - b.R), Math.Max(Math.Abs(a.G - b.G), Math.Abs(a.B - b.B)));

		private void ReadActivations()
		{
			var ended = SequenceAnimation.Activations(_db, out var unended);
			for (var i = 0; i < ended.Count; i++)
			{
				_activations[ended[i].Start] = SequenceRenderer.ActivationId(i);
			}

			foreach (var activation in unended)
			{
				_activations[activation.Start] = AnimationFollowers.TextsId(SequenceAnimation.Owner(activation));
			}
		}

		/// <summary>The messages, the notes and the blocks, with the activations and the lives that the statements between them change.</summary>
		private void ReadItems()
		{
			var number = 1.0;
			var step = 1.0;
			var visible = false;
			var (messages, notes) = (0, 0);
			Branch? branch = null;
			for (var i = 0; i < _db.Messages.Count; i++)
			{
				_checkpoint.Check();
				var message = _db.Messages[i];
				var last = _items.Count > 0 ? _items[^1] : _head;
				switch (message.Type)
				{
					case SequenceLineType.Autonumber:
						number = message.Start is { } start && start != 0 ? start : number;
						step = message.Step is { } given && given != 0 ? given : step;
						visible = message.Visible;
						break;
					case SequenceLineType.ActiveStart or SequenceLineType.ActiveEnd:
						// The id of an activate or a deactivate statement may be no participant.
						if (_byName.TryGetValue(message.From!, out var column))
						{
							if (message.Type == SequenceLineType.ActiveStart)
							{
								Activate(column, last, _activations[message.Id]);
							}
							else
							{
								Deactivate(column, last);
							}
						}

						break;
					case SequenceLineType.CentralConnection:
					case SequenceLineType.CentralConnectionReverse:
						break;
					case SequenceLineType.LoopStart or SequenceLineType.AltStart or SequenceLineType.OptStart or SequenceLineType.ParStart
						or SequenceLineType.ParOverStart or SequenceLineType.CriticalStart or SequenceLineType.BreakStart or SequenceLineType.RectStart:
						StartPhase(message.Annotations);
						var block = new Block(message, branch) { InPhase = _phases.Count > 0 };
						_blocks.Add(block);
						branch = StartBranch(block, message);
						break;
					case SequenceLineType.AltElse or SequenceLineType.ParAnd or SequenceLineType.CriticalOption:
						branch = StartBranch(branch!.Block, message);
						break;
					case SequenceLineType.LoopEnd or SequenceLineType.AltEnd or SequenceLineType.OptEnd or SequenceLineType.ParEnd
						or SequenceLineType.CriticalEnd or SequenceLineType.BreakEnd or SequenceLineType.RectEnd:
						_items.Add(new Item(message, _items.Count, null, null) { Block = branch!.Block });
						branch = branch.Block.Parent;
						break;
					case SequenceLineType.Note:
						_items.Add(new Item(message, _items.Count, _byName[message.From!], _byName[message.To!])
						{
							Parts = Parts(message.Text),
							Follower = Follower(message, SequenceRenderer.NoteId(notes++)),
						});
						break;
					default:
						StartPhase(message.Annotations);
						var details = SequenceDetails.Of(message.Annotations);
						var follower = Follower(message, SequenceRenderer.MessageId(messages++));
						if (details?.Wait is { } wait)
						{
							var sender = _byName[message.From!];
							_items.Add(new Item(message, _items.Count, sender, sender) { IsWait = true, Parts = PlainParts(wait), Follower = follower });
						}

						var item = new Item(message, _items.Count, _byName[message.From!], _byName[message.To!])
						{
							Parts = Parts(message.Text),
							Details = details,
							Follower = follower,
							Apart = IsApart(branch),
						};
						_items.Add(item);
						if (visible || _conf.ShowSequenceNumbers)
						{
							item.Number = JsNumber.ToString(number);
							item.PillWidth = Math.Max(NumberHeight, Math.Ceiling(Width(item.Number, SequenceLabelKind.Number)) + 8);
							item.LeadWidth = item.PillWidth + NumberGap;
						}

						item.LeadWidth += (details?.Signs ?? 0) * ((2 * SignRadius) + NumberGap);

						number = Math.Round((number + step) * 100, MidpointRounding.AwayFromZero) / 100;
						ReadLives(item, i);
						break;
				}
			}
		}

		private static string? Follower(SequenceDbMessage message, string id) => message.Annotations.Count > 0 ? AnimationFollowers.TextsId(id) : null;

		private Branch StartBranch(Block block, SequenceDbMessage message)
		{
			var word = BlockWord(message.Type);
			var branch = new Branch(block, word, word.Length == 0 ? [] : Parts(message.Text)) { WordWidth = Width(word, SequenceLabelKind.Block) };
			block.Branches.Add(branch);
			_items.Add(new Item(message, _items.Count, null, null) { Block = block, Branch = branch });
			return branch;
		}

		private static string BlockWord(int type) => type switch
		{
			SequenceLineType.LoopStart => "loop",
			SequenceLineType.AltStart => "alt",
			SequenceLineType.AltElse => "else",
			SequenceLineType.OptStart => "opt",
			SequenceLineType.ParStart or SequenceLineType.ParOverStart => "par",
			SequenceLineType.ParAnd => "and",
			SequenceLineType.CriticalStart => "critical",
			SequenceLineType.CriticalOption => "option",
			SequenceLineType.BreakStart => "break",
			_ => "",
		};

		/// <summary>The participant that a message creates, and the ones it ends.</summary>
		private void ReadLives(Item item, int index)
		{
			if (item.To!.CreatedBy is null && _db.CreatedActors.TryGetValue(item.To.Actor.Name, out var created) && created <= index)
			{
				item.To.CreatedBy = item;
				item.Creates = true;
			}

			End(item.To);
			End(item.From!);

			void End(Column column)
			{
				if (column.Destroyed || !_db.DestroyedActors.TryGetValue(column.Actor.Name, out var destroyed) || destroyed > index)
				{
					return;
				}

				column.Destroyed = true;
				item.Destroys = true;
				while (column.Open.Count > 0)
				{
					Deactivate(column, item);
				}
			}
		}

		private static void Activate(Column column, Item last, string element)
		{
			if (column.Destroyed)
			{
				return;
			}

			var bar = new Bar(column, column.Open.Count, element);
			column.Open.Add(bar);
			column.Levels = Math.Max(column.Levels, column.Open.Count);
			column.Bars.Add(bar);
			column.Depths.Add((last.Index, column.Open.Count));
			last.Starts.Add(bar);
		}

		private static void Deactivate(Column column, Item last)
		{
			if (column.Open.Count == 0)
			{
				return;
			}

			last.Ends.Add(column.Open[^1]);
			column.Open.RemoveAt(column.Open.Count - 1);
			column.Depths.Add((last.Index, column.Open.Count));
		}

		/// <summary>The number of activations at an item.</summary>
		/// <param name="joined">Whether the ones that start at the item's line count too.</param>
		private static int Depth(Column column, int item, bool joined)
		{
			var (low, high) = (0, column.Depths.Count);
			while (low < high)
			{
				var middle = (low + high) / 2;
				if (column.Depths[middle].Item < item)
				{
					low = middle + 1;
				}
				else
				{
					high = middle;
				}
			}

			var depth = low > 0 ? column.Depths[low - 1].Depth : 0;
			for (var i = low; joined && i < column.Depths.Count && column.Depths[i].Item == item; i++)
			{
				depth = Math.Max(depth, column.Depths[i].Depth);
			}

			return depth;
		}

		/// <summary>How far the activations at an item reach left of the lifeline.</summary>
		private static double LeftEdge(Column column, Item item, bool joined = true) => Depth(column, item.Index, joined) > 0 ? BarHalf : 0;

		/// <summary>How far the activations at an item reach right of the lifeline.</summary>
		private static double RightEdge(Column column, Item item, bool joined = true) => Depth(column, item.Index, joined) is > 0 and var depth ? BarHalf + ((depth - 1) * BarStep) : 0;

		/// <summary>How far from its lifeline the line of a message ends, on the side of the other end.</summary>
		private static double End(Column column, Item item, bool right)
		{
			if (item.Creates && column == item.To)
			{
				return column.CardWidth / 2;
			}

			var edge = right ? RightEdge(column, item) : LeftEdge(column, item);
			return Central(item, column) ? Math.Max(edge, CircleRadius) : edge;
		}

		private static bool Central(Item item, Column column) => item.Message!.CentralConnection switch
		{
			SequenceLineType.CentralConnection => column == item.To,
			SequenceLineType.CentralConnectionReverse => column == item.From,
			SequenceLineType.CentralConnectionDual => true,
			_ => false,
		};

		private void MeasureCards()
		{
			foreach (var column in _columns)
			{
				_checkpoint.Check();
				var actor = column.Actor;
				column.Name = Wrapped(Parts(actor.Description), SequenceLabelKind.Name, WidestName, WidestNameWord);
				column.Kind = SequenceKinds.Word(actor.Type);
				if (actor.Links.Count > 0)
				{
					var links = "Links: " + string.Join(", ", actor.Links);
					column.Links = Wrapped(Parts(links), SequenceLabelKind.Links, WidestName, WidestNameWord);
				}

				var width = Math.Max(Widest(column.Name, SequenceLabelKind.Name), Widest(column.Links, SequenceLabelKind.Links));
				if (column.Kind is { } kind)
				{
					width = Math.Max(width, Width(kind, SequenceLabelKind.Kind));
				}

				if (column.About is { } about)
				{
					column.AboutLines = Wrapped(PlainParts(about), SequenceLabelKind.About, WidestName, WidestNameWord);
					width = Math.Max(width, Widest(column.AboutLines, SequenceLabelKind.About));
				}

				column.TextWidth = width;
				column.CardWidth = Math.Max(LeastCardWidth, Math.Ceiling(width + (column.Kind is null ? 0 : SequenceKinds.Size + SignGap) + MarksWidth(column.Remarks) + (2 * CardPaddingX)));
				column.CardHeight = TextHeight(column);
				column.Half = column.CardWidth / 2;
				_cardHeight = Math.Max(_cardHeight, column.CardHeight + (2 * CardPaddingY));
			}
		}

		private static double TextHeight(Column column) =>
			(column.Name.Count * LineHeight(SequenceLabelKind.Name))
			+ (column.Kind is null ? 0 : LineHeight(SequenceLabelKind.Kind))
			+ (column.AboutLines.Count * LineHeight(SequenceLabelKind.About))
			+ (column.Links.Count * LineHeight(SequenceLabelKind.Links));

		/// <summary>What the cards, the groups, the messages and the notes ask of the gaps.</summary>
		private void KeepApart()
		{
			foreach (var group in _groups)
			{
				var title = Widest(Wrapped(group.Parts, SequenceLabelKind.Group, WidestTitle, WidestTitle), SequenceLabelKind.Group) + MarksWidth(group.Remarks);
				var (first, last) = (_columns[group.First], _columns[group.Last]);
				if (first == last)
				{
					first.Half = Math.Max(first.Half, title / 2);
				}
				else
				{
					_places.Keep(group.First, group.Last, title - first.Half - last.Half);
				}
			}

			for (var i = 1; i < _columns.Count; i++)
			{
				var (before, after) = (GroupOf(i - 1), GroupOf(i));
				var gap = CardGap;
				if (before != after)
				{
					gap = PanelGap + (before is null ? 0 : PanelPadding) + (after is null ? 0 : PanelPadding) + (before is null || after is null ? 4 : 0);
				}

				_places.Keep(i - 1, i, _columns[i - 1].Half + _columns[i].Half + gap);
			}

			Block? block = null;
			foreach (var item in _items)
			{
				_checkpoint.Check();
				if (item.Block is { } own)
				{
					if (item.Branch is null)
					{
						KeepBlock(own);
						block = own.Parent?.Block;
					}
					else
					{
						block = own;
					}

					continue;
				}

				if (item.IsWait)
				{
					KeepWait(item);
				}
				else if (item.IsNote)
				{
					KeepNote(item);
				}
				else
				{
					KeepMessage(item);
				}

				if (block is not null)
				{
					Hold(block, item);
				}
			}
		}

		/// <summary>Has a block reach around a message or a note.</summary>
		private static void Hold(Block block, Item item)
		{
			var (left, right) = Ends(item);
			var (before, after) = (FrameReach, AfterBars(right));
			if (item.IsNote)
			{
				var placement = item.Message!.Placement;
				if (left != right)
				{
					before = Math.Max(before, NoteReach + FramePadding);
					after = Math.Max(after, NoteReach + FramePadding);
				}
				else if (placement == SequenceNotePlacement.LeftOf)
				{
					before = Math.Max(before, LeftEdge(left, item) + NoteGap + item.BoxWidth + FramePadding);
				}
				else if (placement == SequenceNotePlacement.RightOf)
				{
					after = Math.Max(after, RightEdge(right, item) + NoteGap + item.BoxWidth + FramePadding);
				}
				else
				{
					before = Math.Max(before, (item.BoxWidth / 2) + FramePadding);
					after = Math.Max(after, (item.BoxWidth / 2) + FramePadding);
				}
			}
			else if (item.IsWait)
			{
				after = Math.Max(after, WaitReach(item) + item.Width + FramePadding);
			}
			else if (left == right)
			{
				after = Math.Max(after, LoopReach(item) + LoopTextGap + item.Width + FramePadding);
			}

			if (item.Creates)
			{
				var card = (item.To!.CardWidth / 2) + FramePadding;
				before = item.To == left ? Math.Max(before, card) : before;
				after = item.To == right ? Math.Max(after, card) : after;
			}

			block.Hold(left.Index, before, right.Index, after);
		}

		/// <summary>How far right of its lifeline a block has to reach to be around the activations on it.</summary>
		private static double AfterBars(Column column) => Math.Max(FrameReach, BarsRight(column) + FramePadding);

		/// <summary>How far right of its lifeline the activations of a participant reach anywhere in the diagram.</summary>
		private static double BarsRight(Column column) => column.Levels == 0 ? 0 : BarHalf + ((column.Levels - 1) * BarStep);

		/// <summary>What a block whose statements are read asks of the gaps, and of the block around it.</summary>
		private void KeepBlock(Block block)
		{
			if (block.First < 0)
			{
				// Nothing says which participants an empty block is about, so it is around all of them.
				if (_columns.Count == 0)
				{
					return;
				}

				block.Hold(0, FrameReach, _columns.Count - 1, AfterBars(_columns[^1]));
			}

			var widest = 0.0;
			foreach (var branch in block.Branches)
			{
				if (branch.Word.Length > 0)
				{
					WrapTab(branch, WidestBlockTitle, WidestNameWord);
					widest = Math.Max(widest, branch.TabWidth + FramePadding);
				}
			}

			if (block.First == block.Last)
			{
				block.After = Math.Max(block.After, widest - block.Before);
			}
			else
			{
				_places.Keep(block.First, block.Last, widest - block.Before - block.After);
			}

			if (block.First > 0)
			{
				_places.Keep(block.First - 1, block.First, block.Before + FrameGap + BarsRight(_columns[block.First - 1]));
			}

			if (block.Last + 1 < _columns.Count)
			{
				_places.Keep(block.Last, block.Last + 1, block.After + FrameGap + BarHalf);
			}

			block.Parent?.Block.Hold(block.First, block.Before + FrameStep, block.Last, block.After + FrameStep);
		}

		private void WrapTab(Branch branch, double width, double widestWord)
		{
			branch.Lines = Wrapped(branch.Parts, SequenceLabelKind.BlockTitle, width, widestWord);
			var title = branch.Lines.Count == 0 ? 0 : TabWordGap + Widest(branch.Lines, SequenceLabelKind.BlockTitle);
			branch.TabWidth = (2 * TabPaddingX) + branch.WordWidth + title;
		}

		private void KeepMessage(Item item)
		{
			var (from, to) = (item.From!, item.To!);
			var loops = from == to;
			Wrap(item, loops ? WidestLoopText : WidestMessage, WidestMessageWord);
			if (loops)
			{
				if (from.Index + 1 < _columns.Count)
				{
					var next = _columns[from.Index + 1];
					_places.Keep(from.Index, next.Index, LoopReach(item) + LoopTextGap + item.Width + TextPadding + LeftEdge(next, item));
				}

				return;
			}

			var (left, right) = from.Index < to.Index ? (from, to) : (to, from);
			if (right.Index - left.Index == 1)
			{
				_places.Keep(left.Index, right.Index, End(left, item, right: true) + End(right, item, right: false) + item.Width + (2 * TextPadding));
			}
		}

		/// <summary>How far right of its lifeline a message to its own sender goes.</summary>
		private static double LoopReach(Item item) => End(item.From!, item, right: true) + LoopWidth;

		private void KeepNote(Item item)
		{
			var (left, right) = Ends(item);
			if (left == right)
			{
				item.Lines = Wrapped(item.Parts, SequenceLabelKind.Note, WidestNote, WidestMessageWord);
				item.BoxWidth = Math.Ceiling(Widest(item.Lines, SequenceLabelKind.Note)) + (2 * NotePaddingX);
			}
			else
			{
				var text = Widest(Wrapped(item.Parts, SequenceLabelKind.Note, WidestNote, WidestMessageWord), SequenceLabelKind.Note);
				_places.Keep(left.Index, right.Index, text + (2 * (NotePaddingX - NoteReach)));
			}

			var (before, after) = item.Message!.Placement switch
			{
				SequenceNotePlacement.LeftOf => (LeftEdge(left, item) + NoteGap + item.BoxWidth, 0.0),
				SequenceNotePlacement.RightOf => (0.0, RightEdge(left, item) + NoteGap + item.BoxWidth),
				_ when left == right => (item.BoxWidth / 2, item.BoxWidth / 2),
				_ => (NoteReach, NoteReach),
			};
			if (before > 0 && left.Index > 0)
			{
				_places.Keep(left.Index - 1, left.Index, before + NoteGap + RightEdge(_columns[left.Index - 1], item));
			}

			if (after > 0 && right.Index + 1 < _columns.Count)
			{
				_places.Keep(right.Index, right.Index + 1, after + NoteGap + LeftEdge(_columns[right.Index + 1], item));
			}
		}

		/// <summary>The outer participants of an item, the left one first.</summary>
		private static (Column Left, Column Right) Ends(Item item) => item.From!.Index <= item.To!.Index ? (item.From, item.To) : (item.To, item.From);

		private Group? GroupOf(int column)
		{
			foreach (var group in _groups)
			{
				if (column >= group.First && column <= group.Last)
				{
					return group;
				}
			}

			return null;
		}

		/// <summary>The room for a text between two lifelines at a message.</summary>
		private (double Left, double Right) Room(Item item, Column left, Column right)
		{
			var (from, to) = (item.From!, item.To!);
			var inner = left == from || left == to ? End(left, item, right: true) : RightEdge(left, item);
			var outer = right == from || right == to ? End(right, item, right: false) : LeftEdge(right, item);
			return (_places[left.Index] + inner + TextPadding, _places[right.Index] - outer - TextPadding);
		}

		/// <summary>The widest room that a message's text has between two activations or ends.</summary>
		private (Column Left, Column Right) WidestRun(Item item)
		{
			var (first, last) = Ends(item);
			var start = first;
			var best = (Left: first, Right: last);
			var width = double.NegativeInfinity;
			for (var i = first.Index + 1; i <= last.Index; i++)
			{
				var column = _columns[i];
				if (column != last && Depth(column, item.Index, joined: true) == 0)
				{
					continue;
				}

				var (left, right) = Room(item, start, column);
				if (right - left > width)
				{
					best = (start, column);
					width = right - left;
				}

				start = column;
			}

			return best;
		}

		/// <summary>Widens what a message passes until its text has room between two activations.</summary>
		private void WidenForTexts()
		{
			foreach (var item in _items)
			{
				_checkpoint.Check();
				if (item.Block is not null || item.IsNote || item.IsWait)
				{
					continue;
				}

				var (first, last) = Ends(item);
				if (last.Index - first.Index < 2)
				{
					continue;
				}

				var (from, to) = WidestRun(item);
				var (left, right) = Room(item, from, to);
				if (right - left < item.Width)
				{
					_places.Stretch(from.Index, to.Index, _places[to.Index] - _places[from.Index] + item.Width - (right - left));
				}
			}
		}

		/// <summary>The left of every card, text and note, and how far the picture reaches.</summary>
		private void PlaceAcross()
		{
			foreach (var column in _columns)
			{
				Reach(_places[column.Index] - (column.CardWidth / 2), _places[column.Index] + (column.CardWidth / 2));
			}

			foreach (var group in _groups)
			{
				var (left, right) = Span(group);
				var room = right - left - (2 * PanelPadding) - MarksWidth(group.Remarks);
				group.Lines = Wrapped(group.Parts, SequenceLabelKind.Group, room, room);
				Reach(left, right);
			}

			if (_columns.Count > 0)
			{
				foreach (var block in _blocks)
				{
					_checkpoint.Check();
					PlaceBlock(block);
				}
			}

			foreach (var item in _items)
			{
				_checkpoint.Check();
				if (item.Block is not null)
				{
					continue;
				}

				if (item.IsWait)
				{
					item.Left = _places[item.From!.Index] + WaitReach(item);
					Reach(item.Left, item.Left + item.Width);
				}
				else if (item.IsNote)
				{
					PlaceNote(item);
				}
				else if (item.From == item.To)
				{
					item.Left = _places[item.From!.Index] + LoopReach(item) + LoopTextGap;
					Reach(item.Left, item.Left + item.Width);
				}
				else
				{
					PlaceText(item);
				}
			}
		}

		private (double Left, double Right) Span(Group group) =>
			(_places[group.First] - _columns[group.First].Half - PanelPadding, _places[group.Last] + _columns[group.Last].Half + PanelPadding);

		private void PlaceBlock(Block block)
		{
			block.Left = _places[block.First] - block.Before;
			block.Right = _places[block.Last] + block.After;
			Reach(block.Left, block.Right);
			foreach (var branch in block.Branches)
			{
				if (branch.Word.Length > 0)
				{
					var room = block.Right - block.Left - FramePadding - (2 * TabPaddingX) - branch.WordWidth - TabWordGap;
					WrapTab(branch, Math.Min(room, WidestMessageInRoom), room);
				}
			}
		}

		private void Reach(double left, double right)
		{
			_left = Math.Min(_left, left);
			_right = Math.Max(_right, right);
		}

		/// <summary>The text of a message in the gap nearest to its middle that holds it, or across the lifelines of its widest room.</summary>
		private void PlaceText(Item item)
		{
			var (first, last) = Ends(item);
			var natural = item.LeadWidth + Widest(item.Parts, SequenceLabelKind.Message);
			var middle = (_places[first.Index] + _places[last.Index]) / 2;
			(double Left, double Right)? room = null;
			var nearest = double.PositiveInfinity;
			for (var i = first.Index; i < last.Index; i++)
			{
				// Of two gaps as near, the one at the sender counts.
				var at = item.From == first ? i : last.Index - 1 - (i - first.Index);
				var gap = Room(item, _columns[at], _columns[at + 1]);
				var distance = Math.Abs(((gap.Left + gap.Right) / 2) - middle);
				if (gap.Right - gap.Left >= natural && distance < nearest - 1)
				{
					room = gap;
					nearest = distance;
				}
			}

			if (room is null)
			{
				var (from, to) = WidestRun(item);
				room = Room(item, from, to);
				Wrap(item, Math.Min(WidestMessageInRoom, room.Value.Right - room.Value.Left), room.Value.Right - room.Value.Left);
			}
			else
			{
				Wrap(item, double.PositiveInfinity, double.PositiveInfinity);
			}

			var (left, right) = room.Value;
			item.Left = _conf.MessageAlign switch
			{
				"left" or "start" => left,
				"right" or "end" => right - item.Width,
				_ => (left + right - item.Width) / 2,
			};
		}

		private void PlaceNote(Item item)
		{
			var (left, right) = Ends(item);
			var x = _places[left.Index];
			if (left != right)
			{
				item.BoxWidth = _places[right.Index] - x + (2 * NoteReach);
				item.Lines = Wrapped(item.Parts, SequenceLabelKind.Note, item.BoxWidth - (2 * NotePaddingX), item.BoxWidth - (2 * NotePaddingX));
				item.Left = x - NoteReach;
			}
			else
			{
				item.Left = item.Message!.Placement switch
				{
					SequenceNotePlacement.LeftOf => x - LeftEdge(left, item, joined: false) - NoteGap - item.BoxWidth,
					SequenceNotePlacement.RightOf => x + RightEdge(left, item, joined: false) + NoteGap,
					_ => x - (item.BoxWidth / 2),
				};
			}

			Reach(item.Left, item.Left + item.BoxWidth);
		}

		/// <summary>The rows from top to bottom, with the lives and the activations along them.</summary>
		private void PlaceDown()
		{
			var titles = 0;
			foreach (var group in _groups)
			{
				titles = Math.Max(titles, Math.Max(group.Lines.Count, group.Remarks.Count > 0 ? 1 : 0));
			}

			if (_groups.Count > 0)
			{
				_cardsTop = TitlePadding + (titles > 0 ? (titles * LineHeight(SequenceLabelKind.Group)) + TitlePadding : 0);
			}

			foreach (var column in _columns)
			{
				column.CardTop = _cardsTop;
				column.LifeTop = _cardsTop + _cardHeight;
			}

			_head.JoinY = _cardsTop + _cardHeight + RowsGap;
			_head.Bottom = _head.JoinY;
			var y = Join(_head);
			var top = y;
			var phase = -1;
			foreach (var item in _items)
			{
				_checkpoint.Check();
				if (phase + 1 < _phases.Count && _phases[phase + 1].First == item.Index)
				{
					y = EndPhase(phase, y);
					phase++;
					_phases[phase].Top = y;
					y += BandPadding;
				}

				y = PlaceSide(item, y);
				item.Top = y;
				if (item.Block is not null)
				{
					PlaceBlockRow(item);
				}
				else if (item.IsWait)
				{
					item.JoinY = y + WaitGap + Math.Max(LeastWait, item.Lines.Count * LineHeight(SequenceLabelKind.Wait));
					item.Bottom = item.JoinY;
				}
				else if (item.IsNote)
				{
					var height = (Math.Max(1, item.Lines.Count) * LineHeight(SequenceLabelKind.Note)) + (2 * NotePaddingY);
					item.Top = y + 5;
					item.JoinY = item.Top + height + 5;
					item.Bottom = item.JoinY;
				}
				else if (item.From == item.To)
				{
					PlaceLoop(item);
				}
				else
				{
					PlaceRow(item);
				}

				y = Join(item);
			}

			_rowsBottom = EndPhase(phase, y) + RowsGap;
			_bottom = _rowsBottom;
			if (_conf.MirrorActors && _rowsBottom - top > TallRows)
			{
				_repeatTop = _rowsBottom;
				_bottom = _rowsBottom + _cardHeight;
			}

			if (_groups.Count > 0)
			{
				_bottom += TitlePadding;
			}

			foreach (var column in _columns)
			{
				column.LifeBottom ??= _rowsBottom;
				foreach (var bar in column.Bars)
				{
					// An activate statement may stand above the message that creates its participant.
					bar.Top = Math.Max(bar.Top, column.LifeTop);
					bar.Bottom ??= column.LifeBottom;
				}
			}
		}

		/// <summary>The row of a tab, or the room over and under a side of a block that has none.</summary>
		private static void PlaceBlockRow(Item item)
		{
			var side = item.Top + FrameRowGap;
			if (item.Branch is { } branch)
			{
				branch.Top = side;
				item.JoinY = side + (branch.Word.Length == 0 ? 0 : branch.TabHeight);
				item.Bottom = item.JoinY;
				return;
			}

			// An activation that ends after the block is seen to pass its end.
			item.Block!.Bottom = side;
			item.JoinY = side + (FrameRowGap / 2);
			item.Bottom = side + FrameRowGap;
		}

		private void PlaceRow(Item item)
		{
			item.LineY = item.Top + LineOffset(item);
			item.Bottom = item.LineY + RowBottom;
			if (item.Creates)
			{
				item.To!.CardTop = item.LineY - (_cardHeight / 2);
				item.To.LifeTop = item.LineY + (_cardHeight / 2);
				item.Bottom = item.To.LifeTop + RowBottom;
			}

			item.JoinY = item.LineY;
			EndLives(item);
		}

		/// <summary>How far under the top of its row the line of a message stands.</summary>
		private double LineOffset(Item item)
		{
			var offset = RowTop + (Math.Max(1, item.Lines.Count) * LineHeight(SequenceLabelKind.Message)) + TextLift;
			return item.Creates ? Math.Max(offset, RowTop + (_cardHeight / 2)) : offset;
		}

		private static double LoopRowHeight(Item item) => Math.Max(Math.Max(1, item.Lines.Count) * LineHeight(SequenceLabelKind.Message), LoopHeight);

		private void PlaceLoop(Item item)
		{
			if (item.Creates)
			{
				item.To!.CardTop = item.Top + RowTop;
				item.To.LifeTop = item.To.CardTop + _cardHeight;
				item.Top = item.To.LifeTop;
			}

			var height = LoopRowHeight(item);
			item.LineY = item.Top + RowBottom + ((height - LoopHeight) / 2);
			item.JoinY = item.LineY + LoopHeight;
			item.Bottom = item.Top + RowBottom + height + RowBottom;
			EndLives(item);
		}

		private static void EndLives(Item item)
		{
			if (!item.Destroys)
			{
				return;
			}

			foreach (var column in new[] { item.From!, item.To! })
			{
				if (column.Destroyed && column.LifeBottom is null)
				{
					column.LifeBottom = Math.Max(item.JoinY, column.LifeTop) + LifeEndDrop;
					item.Bottom = Math.Max(item.Bottom, column.LifeBottom.Value + LifeEndRadius + 3);
				}
			}
		}

		/// <summary>Starts and ends the activations of the statements after an item, and returns where the next row starts.</summary>
		private static double Join(Item item)
		{
			var bottom = item.Bottom;
			foreach (var bar in item.Starts)
			{
				bar.Top = Math.Max(item.JoinY, bar.Column.LifeTop);
			}

			foreach (var bar in item.Ends)
			{
				bar.Bottom = Math.Max(item.JoinY, bar.Top + LeastBar);
				bottom = Math.Max(bottom, bar.Bottom.Value + 3);
			}

			return bottom;
		}

		private void Draw(SequenceEnhancedDrawing drawing, double x, double y)
		{
			foreach (var group in _groups)
			{
				var (left, right) = Span(group);
				var middle = x + ((left + right - MarksWidth(group.Remarks)) / 2);
				var line = y + TitlePadding + (LineHeight(SequenceLabelKind.Group) / 2);
				var title = group.Lines.Count == 0 ? null : new SequenceLabel(SequenceLabelKind.Group, group.Lines, middle, line, 0, _colors.Text);
				DrawMarks(drawing, null, group.Remarks, middle + (group.Lines.Count == 0 ? 0 : Width(group.Lines[0], SequenceLabelKind.Group) / 2), line);
				drawing.Panels.Add(new SequencePanel(SequenceRect.FromEdges(x + left, y, x + right, y + _bottom), group.Fill.Hex, title));
			}

			foreach (var block in _blocks)
			{
				_checkpoint.Check();
				DrawBlock(drawing, block, x, y);
			}

			foreach (var item in _items)
			{
				_checkpoint.Check();
				if (item.Block is not null)
				{
					continue;
				}

				if (item.IsWait)
				{
					DrawWait(drawing, item, x, y);
				}
				else if (item.IsNote)
				{
					DrawNote(drawing, item, x, y);
				}
				else
				{
					DrawMessage(drawing, item, x, y);
				}
			}

			foreach (var column in _columns)
			{
				_checkpoint.Check();
				DrawColumn(drawing, column, x, y);
			}

			DrawPhases(drawing, x, y);
			DrawSides(drawing, x, y);
		}

		private void DrawBlock(SequenceEnhancedDrawing drawing, Block block, double x, double y)
		{
			var (left, right) = (x + block.Left, x + block.Right);
			var frame = new SequenceFrame(block.Start.Id, SequenceRect.FromEdges(left, y + block.Branches[0].Top, right, y + block.Bottom), block.IsRect ? block.Branches[0].Fill.Hex : null);
			drawing.Frames.Add(frame);
			for (var i = 0; i < block.Branches.Count && !block.IsRect; i++)
			{
				var branch = block.Branches[i];
				var bottom = i + 1 < block.Branches.Count ? block.Branches[i + 1].Top : block.Bottom;
				var tab = new SequenceRect(left, y + branch.Top, branch.TabWidth, branch.TabHeight);
				var middle = tab.Y + TabPaddingY + (LineHeight(SequenceLabelKind.BlockTitle) / 2);
				var word = new SequenceLabel(SequenceLabelKind.Block, [branch.Word], left + TabPaddingX, middle, -1, _colors.TabText);
				var title = branch.Lines.Count == 0
					? null
					: new SequenceLabel(SequenceLabelKind.BlockTitle, branch.Lines, left + TabPaddingX + branch.WordWidth + TabWordGap, middle, -1, _colors.TabText);
				frame.Branches.Add(new SequenceBranch(SequenceRect.FromEdges(left, tab.Y, right, y + bottom), tinted: i % 2 == 1, tab, word, title));
			}
		}

		private void DrawColumn(SequenceEnhancedDrawing drawing, Column column, double x, double y)
		{
			var name = column.Actor.Name;
			var at = x + _places[column.Index];
			var bottom = column.LifeBottom!.Value;
			var top = column.LifeTop;
			foreach (var (from, to) in column.Cuts)
			{
				if (to > top && from < bottom)
				{
					if (from > top)
					{
						drawing.Lifelines.Add(new SequenceLifeline(name, at, y + top, y + from));
					}

					top = to;
				}
			}

			if (bottom > top)
			{
				drawing.Lifelines.Add(new SequenceLifeline(name, at, y + top, y + bottom));
			}

			if (column.Destroyed)
			{
				drawing.LifeEnds.Add(new SequenceLifeEnd(name, at, y + bottom));
			}

			foreach (var bar in column.Bars)
			{
				if (bar.Bottom > bar.Top)
				{
					var left = at - BarHalf + (bar.Level * BarStep);
					drawing.Bars.Add(new SequenceActiveBar(bar.Element, new SequenceRect(left, y + bar.Top, 2 * BarHalf, bar.Bottom.Value - bar.Top)));
				}
			}

			DrawCard(drawing, column, at, y + column.CardTop, repeated: false);
			if (_repeatTop is { } repeat && !column.Destroyed)
			{
				DrawCard(drawing, column, at, y + repeat, repeated: true);
			}
		}

		private void DrawCard(SequenceEnhancedDrawing drawing, Column column, double middle, double top, bool repeated)
		{
			var signed = column.Kind is not null;
			var marks = MarksWidth(column.Remarks);
			var content = column.TextWidth + (signed ? SequenceKinds.Size + SignGap : 0) + marks;
			var left = middle - (content / 2);
			var box = new SequenceRect(middle - (column.CardWidth / 2), top, column.CardWidth, _cardHeight);
			var y = top + ((_cardHeight - column.CardHeight) / 2);
			var card = new SequenceCard(column.Actor.Name, column.Actor.Type, box, repeated)
			{
				Sign = signed ? (left, top + ((_cardHeight - SequenceKinds.Size) / 2)) : null,
			};
			drawing.Cards.Add(card);

			// Beside a sign the texts start at one line, and without one each is centred.
			var (textX, anchor) = signed ? (left + SequenceKinds.Size + SignGap, -1) : (middle - (marks / 2), 0);
			DrawMarks(drawing, AnimationFollowers.TextsId(column.Actor.Name), column.Remarks, left + content - marks, top + (_cardHeight / 2));
			void Add(SequenceLabelKind kind, List<string> lines, string color)
			{
				if (lines.Count > 0)
				{
					card.Labels.Add(new SequenceLabel(kind, lines, textX, y + (LineHeight(kind) / 2), anchor, color));
					y += lines.Count * LineHeight(kind);
				}
			}

			Add(SequenceLabelKind.Name, column.Name, _colors.CardText);
			Add(SequenceLabelKind.Kind, column.Kind is { } word ? [word] : [], _colors.CardQuiet);
			Add(SequenceLabelKind.About, column.AboutLines, _colors.CardQuiet);
			Add(SequenceLabelKind.Links, column.Links, _colors.CardQuiet);
		}

		private void DrawNote(SequenceEnhancedDrawing drawing, Item item, double x, double y)
		{
			var box = SequenceRect.FromEdges(x + item.Left, y + item.Top, x + item.Left + item.BoxWidth, y + item.JoinY - 5);
			var (textX, anchor) = _conf.NoteAlign switch
			{
				"left" or "start" => (box.X + NotePaddingX, -1),
				"right" or "end" => (box.Right - NotePaddingX, 1),
				_ => ((box.X + box.Right) / 2, 0),
			};
			var text = item.Lines.Count == 0
				? null
				: new SequenceLabel(SequenceLabelKind.Note, item.Lines, textX, box.Y + NotePaddingY + (LineHeight(SequenceLabelKind.Note) / 2), anchor, _colors.NoteText);
			drawing.Notes.Add(new SequenceRemark(item.Message!.Id, box, text));
		}

		private void DrawMessage(SequenceEnhancedDrawing drawing, Item item, double x, double y)
		{
			var (from, to) = (item.From!, item.To!);
			var (fromX, toX) = (_places[from.Index], _places[to.Index]);
			var color = ColorOf(item);
			SequenceArrowRow row;
			double textTop;
			var lines = Math.Max(1, item.Lines.Count);
			var textHeight = lines * LineHeight(SequenceLabelKind.Message);
			if (from == to)
			{
				var central = item.Message!.CentralConnection;
				var least = central is SequenceLineType.CentralConnectionReverse or SequenceLineType.CentralConnectionDual ? CircleRadius : 0;
				var start = fromX + Math.Max(RightEdge(from, item, joined: item.Creates), least);
				var end = fromX + End(from, item, right: true);
				if (item.Creates)
				{
					end = start;
				}

				row = new SequenceArrowRow(item.Message, x + start, y + item.LineY, x + end, y + item.JoinY) { Color = color, LoopX = x + fromX + LoopReach(item) };
				textTop = ((item.LineY + item.JoinY) / 2) - (textHeight / 2);
			}
			else
			{
				var right = from.Index < to.Index;
				var start = fromX + (right ? End(from, item, right: true) : -End(from, item, right: false));
				var end = toX + (right ? -End(to, item, right: false) : End(to, item, right: true));
				row = new SequenceArrowRow(item.Message!, x + start, y + item.LineY, x + end, y + item.LineY) { Color = color };
				textTop = item.LineY - TextLift - textHeight;
			}

			drawing.Messages.Add(row);
			item.Row = row;
			AddCircles(row, item);
			var body = new ShapeBounds(Math.Min(row.X1, row.X2), row.Y1, row.LoopX ?? Math.Max(row.X1, row.X2), row.Y2);
			if (item.Width > 0)
			{
				body = body.Union(new ShapeBounds(x + item.Left, y + textTop, x + item.Left + item.Width, y + textTop + textHeight));
			}

			row.Body = body;
			row.Extent = body.Union(_wait);
			_wait = ShapeBounds.None;
			if (item.Lines.Count == 0 && item.LeadWidth == 0)
			{
				return;
			}

			// A loop's text starts beside it. The lines of any other text are centred over the line.
			var middle = textTop + (LineHeight(SequenceLabelKind.Message) / 2);
			var anchor = from == to || _conf.MessageAlign is "left" or "start" ? -1 : _conf.MessageAlign is "right" or "end" ? 1 : 0;
			var numberX = x + item.Left;
			if (item.Lines.Count > 0)
			{
				var width = item.Width - item.LeadWidth;
				var spare = (anchor + 1) * (width - Width(item.Lines[0], SequenceLabelKind.Message)) / 2;
				row.Text = new SequenceLabel(SequenceLabelKind.Message, item.Lines, x + item.Left + item.LeadWidth + ((anchor + 1) * width / 2), y + middle, anchor, _colors.Text);
				numberX += spare;
			}

			if (item.Number is { } number)
			{
				var width = item.PillWidth;
				row.NumberBox = new SequenceRect(numberX, y + middle - (NumberHeight / 2), width, NumberHeight);
				row.Number = new SequenceLabel(SequenceLabelKind.Number, [number], numberX + (width / 2), y + middle, 0, _colors.Text);
				numberX += width + NumberGap;
			}

			DrawSigns(row, item, numberX, y + middle);

			var (first, last) = Ends(item);
			for (var i = first.Index + 1; i < last.Index; i++)
			{
				if (_places[i] > item.Left - 2 && _places[i] < item.Left + item.Width + 2)
				{
					_columns[i].Cuts.Add((textTop - 1, textTop + textHeight + 1));
				}
			}
		}

		private static void AddCircles(SequenceArrowRow row, Item item)
		{
			// The line ends at the circle, which is as wide as an activation and stands on it.
			var right = row.LoopX is null && row.X1 < row.X2;
			if (Central(item, item.From!) && !(row.LoopX is not null && item.Message!.CentralConnection == SequenceLineType.CentralConnection))
			{
				row.Circles.Add((row.X1 - (right || row.LoopX is not null ? CircleRadius : -CircleRadius), row.Y1));
			}

			if (Central(item, item.To!) && !(row.LoopX is not null && item.Message!.CentralConnection == SequenceLineType.CentralConnectionReverse))
			{
				row.Circles.Add((row.X2 + (right ? CircleRadius : -CircleRadius), row.Y2));
			}
		}

		/// <summary>
		/// The lines of a text of the source between its <c>br</c> tags, each as mermaid.js shows it: its entity codes as
		/// their characters, and without the other tags.
		/// </summary>
		private static List<string> Parts(string? text)
		{
			var parts = new List<string>();
			if (string.IsNullOrEmpty(text))
			{
				return parts;
			}

			foreach (var line in MermaidText.SplitBreaks(text))
			{
				var part = FlowchartLabels.HtmlTextOf(line.ToString());
				if (!string.IsNullOrWhiteSpace(part))
				{
					parts.Add(part.Trim());
				}
			}

			return parts;
		}

		private void Wrap(Item item, double width, double widestWord)
		{
			item.Lines = Wrapped(item.Parts, SequenceLabelKind.Message, width - item.LeadWidth, widestWord - item.LeadWidth);
			item.Width = Widest(item.Lines, SequenceLabelKind.Message) + (item.Lines.Count == 0 && item.LeadWidth > 0 ? item.LeadWidth - NumberGap : item.LeadWidth);
		}

		/// <summary>The lines within <paramref name="width"/>, or within <paramref name="widestWord"/> when a word needs it.</summary>
		private List<string> Wrapped(List<string> parts, SequenceLabelKind kind, double width, double widestWord)
		{
			var font = Font(kind, _family);
			var fit = width;
			foreach (var part in parts)
			{
				for (var at = 0; at < part.Length && fit < widestWord;)
				{
					_checkpoint.Check();
					var space = part.IndexOf(' ', at);
					var end = space < 0 ? part.Length : space;
					if (end > at)
					{
						fit = Math.Min(widestWord, Math.Max(fit, _measurer.Measure(part.AsSpan(at, end - at), font).Width));
					}

					at = end + 1;
				}
			}

			var lines = new List<string>();
			foreach (var part in parts)
			{
				lines.AddRange(Balanced(part, fit + Rounding, font));
			}

			return lines;
		}

		/// <summary>The lines of a text within a width, as even as they are in no more lines, so no word is left alone at the end.</summary>
		private List<string> Balanced(string part, double width, in FontSpec font)
		{
			var best = WrappedText.Lines(part, width, font, _measurer, _checkpoint, tags: false);
			if (best.Count < 2)
			{
				return best;
			}

			var (low, high) = (width / 2, width);
			for (var i = 0; i < 6; i++)
			{
				var middle = (low + high) / 2;
				var lines = WrappedText.Lines(part, middle, font, _measurer, _checkpoint, tags: false);
				if (lines.Count > best.Count || Broken(part, lines))
				{
					low = middle;
				}
				else
				{
					(best, high) = (lines, middle);
				}
			}

			return best;
		}

		/// <summary>Whether a line ends inside a word.</summary>
		private static bool Broken(string part, List<string> lines)
		{
			var length = lines.Count - 1;
			foreach (var line in lines)
			{
				length += line.Length;
			}

			var words = 0;
			for (var i = 0; i < part.Length; i++)
			{
				if (!char.IsWhiteSpace(part[i]))
				{
					words++;
				}
				else if (i + 1 < part.Length && !char.IsWhiteSpace(part[i + 1]))
				{
					words++;
				}
			}

			return length > words;
		}

		private double Widest(List<string> lines, SequenceLabelKind kind) => WrappedText.Widest(lines, Font(kind, _family), _measurer);

		private double Width(string text, SequenceLabelKind kind) => _measurer.Measure(text, Font(kind, _family)).Width;
	}
}
