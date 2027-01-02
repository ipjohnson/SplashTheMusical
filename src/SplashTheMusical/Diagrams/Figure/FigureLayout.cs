using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>A figure with the frame around it, as <see cref="FigureRenderer"/> draws it.</summary>
internal sealed class FigureLayout(FigurePlaces places, FrameLayout frame, FigureBox band, double left, double top, double width, double height)
	: DiagramLayout(width, height)
{
	/// <summary>The places of a path and of what stands beside it, of tracks, of lanes, of a map or of blocks inside blocks. A figure with questions has none of them.</summary>
	public FigurePlaces Places { get; } = places;

	/// <summary>The places of questions over their outcomes, or <c>null</c> for another arrangement.</summary>
	public FigureQuestionsPlaces? Questions { get; init; }

	public FrameLayout Frame { get; } = frame;

	/// <summary>The band behind the path, in the places' coordinates, or an empty box for a figure without one.</summary>
	public FigureBox Band { get; } = band;

	/// <summary>The panel behind the notes that stand in the figure's room, in the places' coordinates, or <c>null</c> for none there.</summary>
	public FigureBox? Panel { get; init; }

	/// <summary>The left of the places on the canvas.</summary>
	public double Left { get; } = left;

	/// <summary>The top of the places on the canvas.</summary>
	public double Top { get; } = top;

	public required DiagramTones Tones { get; init; }

	public required FigureColors Colors { get; init; }

	/// <summary>The figure, whose roles and kinds give the blocks and the edges their tones.</summary>
	public required FigureDocument Document { get; init; }
}

/// <summary>
/// The tones of a figure and the colours that no tone has. Each text beside the blocks is readable on the background and
/// on the band.
/// </summary>
/// <remarks>
/// A plain block is between the background and the text in colour and not the theme's node, which mermaid's default theme
/// fills with violet. A reader would look for that colour in the legend, where only a role has one.
/// </remarks>
internal sealed class FigureColors
{
	/// <summary>The levels of frames that each have a fill of their own. Deeper ones take the last two in turn, so each still differs from the one around it.</summary>
	internal const int FrameLevels = 6;

	/// <summary>
	/// The part of a tone's outline that each level adds to the fill of its frame. The outline is readable on the background
	/// in every look, where the fill of a card may be faint, so a step is seen in every look too.
	/// </summary>
	private const double FrameStep = 0.07;

	private readonly DiagramTones _tones;
	private readonly TonePaint _plain;
	private readonly SchemeColor[] _behind;
	private readonly TonePaint _group;
	private readonly TonePaint _innerGroup;

	private FigureColors(DiagramTones tones, TonePaint plain, SchemeColor[] behind, string band, string text, string quiet, string line, string rule, TonePaint group, TonePaint innerGroup)
	{
		_behind = behind;
		_tones = tones;
		_plain = plain;
		Band = band;
		Text = text;
		Quiet = quiet;
		Line = line;
		Rule = rule;
		_group = group;
		_innerGroup = innerGroup;
	}

	public TonePaint this[DiagramTone tone] => tone == DiagramTone.Plain ? _plain : _tones[tone];

	/// <summary>What stands behind the path and behind the notes in the figure's room.</summary>
	public string Band { get; }

	public string Text { get; }

	/// <summary>The headings of the parts and the notes of the row.</summary>
	public string Quiet { get; }

	/// <summary>The line of the path, of a track, and of the trail of a traced case.</summary>
	public string Line { get; }

	/// <summary>The thin line between two rows, which says no more than the gap between them.</summary>
	public string Rule { get; }

	/// <summary>The frame of a group of a map that no role gives a colour. One in another differs from the one around it.</summary>
	public TonePaint GroupAt(int depth) => depth % 2 == 0 ? _group : _innerGroup;

	/// <summary>The line to an outcome of a tone, readable on the background and on a band.</summary>
	public string LineOf(DiagramTone tone) => SchemeColor.Readable(SchemeColor.FromKhroma(this[tone].Outline), _behind, DiagramTones.LineContrast).Hex;

	/// <summary>The fill of a block that holds others. The more frames are around it, the further it is from the background.</summary>
	/// <param name="level">How many frames are around it.</param>
	public string FrameFill(DiagramTone tone, int level)
	{
		var steps = level < FrameLevels ? level + 1 : FrameLevels - ((level - FrameLevels + 1) % 2);
		return SchemeColor.Mix(SchemeColor.FromKhroma(this[tone].Outline), _behind[0], FrameStep * steps).Hex;
	}

	/// <summary>The paint of a block of a chain, whose outline is readable on its fill and on what is around it.</summary>
	/// <param name="around">The fill of each block that holds it, or the background.</param>
	/// <param name="isShared">Whether it stands in both chains, where a block without a role has the colour of the lines.</param>
	public TonePaint Nested(DiagramTone tone, string fill, List<string> around, bool isShared)
	{
		ArgumentNullException.ThrowIfNull(around);
		var paint = this[tone];
		var behind = new SchemeColor[around.Count + 1];
		behind[0] = SchemeColor.FromKhroma(fill);
		for (var i = 0; i < around.Count; i++)
		{
			behind[i + 1] = SchemeColor.FromKhroma(around[i]);
		}

		var outline = SchemeColor.FromKhroma(isShared && tone == DiagramTone.Plain ? Line : paint.Outline);
		var text = SchemeColor.Readable(SchemeColor.FromKhroma(paint.Text), [behind[0]], DiagramTones.TextContrast).Hex;
		return new TonePaint(fill, SchemeColor.Readable(outline, behind, DiagramTones.LineContrast).Hex, text, text, paint.Sign);
	}

	/// <summary>A colour that is readable on each fill it lies on.</summary>
	public static string On(string color, List<string> fills, double contrast)
	{
		ArgumentNullException.ThrowIfNull(fills);
		return SchemeColor.Readable(SchemeColor.FromKhroma(color), fills.ConvertAll(SchemeColor.FromKhroma).ToArray(), contrast).Hex;
	}

	/// <summary>The outline of a mark's pill, readable on the pill and on <paramref name="ground"/>, the fill of its block.</summary>
	public string MarkOutline(string ground) =>
		SchemeColor.Readable(SchemeColor.FromKhroma(_plain.Outline), [SchemeColor.FromKhroma(_plain.Fill), SchemeColor.FromKhroma(ground)], DiagramTones.LineContrast).Hex;

	/// <summary>The background of the picture.</summary>
	public string Background => _behind[0].Hex;

	public static FigureColors Of(DiagramRenderContext context, DiagramTones tones)
	{
		ArgumentNullException.ThrowIfNull(context);
		var variables = context.Config.ThemeVariables;
		var background = AnimationRoles.Opaque(AnimationRoles.Variable(variables, "background"), SchemeColor.White);
		var given = AnimationRoles.Variable(variables, "primaryTextColor") ?? AnimationRoles.Variable(variables, "textColor");
		var text = SchemeColor.Readable(AnimationRoles.Opaque(given, SchemeColor.Black), [background], DiagramTones.TextContrast);
		var band = SchemeColor.Mix(text, background, 0.05);
		SchemeColor[] behind = [background, band];
		var isLight = background.Luminance > text.Luminance;
		var card = isLight ? background : SchemeColor.Mix(text, background, 0.11);
		var ink = SchemeColor.Readable(text, [background, card], DiagramTones.TextContrast).Hex;

		// A card in a dark look is lighter than the background, so a group in a group is not.
		var inner = isLight ? SchemeColor.Mix(text, background, 0.1) : background;
		var frame = SchemeColor.Mix(text, background, 0.28).Hex;
		var onGroup = SchemeColor.Readable(text, [band, inner], DiagramTones.TextContrast).Hex;
		return new FigureColors(
			tones,
			new TonePaint(card.Hex, SchemeColor.Readable(SchemeColor.Mix(text, background, 0.45), [background, band, card], DiagramTones.LineContrast).Hex, ink, ink, ToneSign.None),
			behind,
			band.Hex,
			SchemeColor.Readable(text, behind, DiagramTones.TextContrast).Hex,
			SchemeColor.Readable(SchemeColor.Mix(text, background, 0.72), behind, DiagramTones.TextContrast).Hex,
			SchemeColor.Readable(AnimationRoles.Opaque(AnimationRoles.Variable(variables, "lineColor"), text), behind, DiagramTones.LineContrast).Hex,
			SchemeColor.Mix(text, background, 0.18).Hex,
			new TonePaint(band.Hex, frame, onGroup, onGroup, ToneSign.None),
			new TonePaint(inner.Hex, frame, onGroup, onGroup, ToneSign.None));
	}
}

/// <summary>
/// Places the frame around a figure, with the notes in the free room of a path's shorter side or beside the table of the
/// outcomes. The notes of a path with a table stand under it.
/// </summary>
internal static class FigureLayoutStep
{
	/// <summary>How far the band reaches over the path at each side.</summary>
	private const double BandPadding = 8;

	/// <summary>The gap between the notes and the edge of the panel behind them.</summary>
	private const double PanelPadding = 12;

	/// <summary>The gap between the panel of the notes and what stands over them or beside them.</summary>
	private const double RoomGap = 24;

	public static FigureLayout Run(FigureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var questions = document.Questions is null ? null : FigureQuestionsPlacer.Place(document, context);
		var places = questions is not null
			? new FigurePlaces(FigureDirection.Down) { Width = questions.Width, Height = questions.Height }
			: document.Stages is { } stages && document.Tracks.Count > 0
				? FigureTrackPlacer.Place(document, stages, context)
				: document.Clock is { } clock ? FigureLanePlacer.Place(document, clock, context)
				: document.Map is { } map ? FigureMapPlacer.Place(document, map, context)
				: document.Nests.Count > 0 ? FigureNestRouter.Route(document, context)
				: FigureRouter.Route(document, context);
		if (places.Map is not null && document.Routes.Count > 0)
		{
			context.Report(new MermaidDiagnostic(
				DiagnosticSeverity.Warning,
				"STM draws the parts of a map and writes the steps of its routes under them, and does not draw the lines of the steps yet. Write a 'flowchart' where a reader needs to see the way now.",
				document.Routes[0].Line,
				document.Routes[0].Column)
			{ Code = FigureProblems.NotBuilt, Length = FigureSyntax.Route.Length });
		}

		var tones = DiagramTones.Of(context);
		var colors = FigureColors.Of(context, tones);
		var band = questions is null ? BandOf(places) : default;
		var (left, top) = (Math.Max(0, -band.X), Math.Max(0, -band.Y));
		var (width, height) = (left + Math.Max(places.Width, band.Right), top + Math.Max(places.Height, band.Bottom));
		var freeRoom = questions is not null ? questions.Corner : document.Table is null ? NotesRoom(places) : null;
		FrameRoom? room = freeRoom is { } free ? new FrameRoom(left + free.X + PanelPadding, top + free.Y + PanelPadding, free.Width - (2 * PanelPadding), free.Height - (2 * PanelPadding)) : null;
		var frame = FrameLayout.Of(
			new DiagramFrame
			{
				IsMarked = true,
				Title = document.ShownTitle,
				Subtitle = document.Subtitle,
				Legend = FigureLegend.Of(document, tones, colors, questions, places.Tracks is { } tracks && tracks.Lines.Exists(static line => line.Passes)),
				Marks = places.Lanes?.Notes ?? [],
				Notes = document.Notes.ConvertAll(static note => new FrameNote(note.Text, note.Heading)),
				Sources = document.Sources,
				LeftOut = document.LeftOut,
			},
			width,
			height,
			context,
			room);

		// A frame with no part has no margin.
		var margin = frame.PictureX > 0 ? 0 : FrameLayout.Margin;
		FigureBox? panel = frame.NotesHeight is { } notes && room is { } taken
			? new FigureBox(taken.X - left - PanelPadding, taken.Y - top - PanelPadding, taken.Width + (2 * PanelPadding), notes + (2 * PanelPadding))
			: null;
		return new FigureLayout(places, frame, band, frame.PictureX + margin + left, frame.PictureY + margin + top, frame.Width + (2 * margin), frame.Height + (2 * margin))
		{
			ViewBox = new SvgViewBox(0, 0, frame.Width + (2 * margin), frame.Height + (2 * margin)),
			Tones = tones,
			Colors = colors,
			Panel = panel,
			Questions = questions,
			Document = document,
		};
	}

	/// <summary>The band behind the blocks of the path and the texts of its hops.</summary>
	private static FigureBox BandOf(FigurePlaces places)
	{
		var (left, top, right, bottom) = (double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
		void Add(FigureBox box)
		{
			(left, top) = (Math.Min(left, box.X), Math.Min(top, box.Y));
			(right, bottom) = (Math.Max(right, box.Right), Math.Max(bottom, box.Bottom));
		}

		foreach (var block in places.Path)
		{
			Add(block.Box);
		}

		foreach (var hop in places.Hops)
		{
			foreach (var label in new[] { hop.Event, hop.Name })
			{
				if (label is not null)
				{
					Add(label.Box);
				}
			}

			if (hop.Diamond is { } diamond)
			{
				Add(diamond);
			}
		}

		return left > right ? default : new FigureBox(left - BandPadding, top - BandPadding, right - left + (2 * BandPadding), bottom - top + (2 * BandPadding));
	}

	/// <summary>
	/// The room after the last block of the side that ends first, up to where the figure ends, or <c>null</c> without a
	/// side. A line or a text that stands there moves the room's start behind it.
	/// </summary>
	private static FigureBox? NotesRoom(FigurePlaces places)
	{
		var (left, right) = (SideOf(places, places.Left, isLeft: true), SideOf(places, places.Right, isLeft: false));
		if ((left ?? right) is null)
		{
			return null;
		}

		var turned = places.Direction == FigureDirection.Right;
		double EndOf(FigureBox box) => turned ? box.Right : box.Bottom;
		var side = left is { } first && (right is not { } second || EndOf(first) <= EndOf(second)) ? first : right!.Value;
		var start = EndOf(side) + RoomGap;
		foreach (var box in Obstacles(places))
		{
			var isBeside = turned ? box.Y < side.Bottom && box.Bottom > side.Y : box.X < side.Right && box.Right > side.X;
			if (isBeside && (turned ? box.X : box.Y) < places.End)
			{
				start = Math.Max(start, EndOf(box) + RoomGap);
			}
		}

		return start >= places.End ? null
			: turned ? new FigureBox(start, side.Y, places.End - start, side.Height)
			: new FigureBox(side.X, start, side.Width, places.End - start);
	}

	/// <summary>The box of the blocks of a side and of the stubs' sentences there, or <c>null</c> for a side with neither.</summary>
	private static FigureBox? SideOf(FigurePlaces places, List<FigurePlacedBlock> blocks, bool isLeft)
	{
		var boxes = new List<FigureBox>();
		foreach (var block in blocks)
		{
			boxes.Add(block.Box);
		}

		var path = places.Path.Count > 0 ? places.Path[0].Box : default;
		foreach (var stub in places.Stubs)
		{
			foreach (var sentence in stub.Sentences)
			{
				var box = sentence.Label.Box;
				if (isLeft == (places.Direction == FigureDirection.Right ? box.Bottom <= path.Y : box.Right <= path.X))
				{
					boxes.Add(box);
				}
			}
		}

		if (boxes.Count == 0)
		{
			return null;
		}

		var (left, top, right, bottom) = (boxes[0].X, boxes[0].Y, boxes[0].Right, boxes[0].Bottom);
		foreach (var box in boxes)
		{
			(left, top) = (Math.Min(left, box.X), Math.Min(top, box.Y));
			(right, bottom) = (Math.Max(right, box.Right), Math.Max(bottom, box.Bottom));
		}

		return new FigureBox(left, top, right - left, bottom - top);
	}

	/// <summary>The lines and the texts of the edges.</summary>
	private static List<FigureBox> Obstacles(FigurePlaces places)
	{
		var boxes = new List<FigureBox>();
		foreach (var route in places.Routes)
		{
			foreach (var chip in route.Chips)
			{
				boxes.Add(chip.Box);
			}

			foreach (var line in route.Lines)
			{
				for (var i = 1; i < line.Points.Count; i++)
				{
					var (from, to) = (line.Points[i - 1], line.Points[i]);
					boxes.Add(new FigureBox(Math.Min(from.X, to.X), Math.Min(from.Y, to.Y), Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y)));
				}
			}
		}

		return boxes;
	}
}
