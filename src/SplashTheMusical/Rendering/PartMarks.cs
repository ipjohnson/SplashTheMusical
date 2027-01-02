using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The numbered marks of the notes above a diagram's statements, for every type whose module gives
/// <see cref="DiagramModuleBase.PartNotes"/> and draws no frame itself. Each mark stands at the part its note is about, and
/// <see cref="FramedPicture"/> puts the note's text under the picture.
/// </summary>
/// <remarks>
/// The numbers follow the reading order of the picture: its rows from the top, each from the left, where a part that is
/// as high as several others is read before or after all of them. The marks of one part stand side by side.
/// </remarks>
internal sealed class PartMarks
{
	/// <summary>The room between two marks.</summary>
	private const double Gap = 2;

	/// <summary>How much worse a covered text or mark is than a covered shape.</summary>
	private const double TextCost = 1000;

	// How many times the parts are split into rows and columns. The rest is read from top to bottom.
	private const int MostSplits = 32;

	private readonly List<Part> _parts;
	private readonly DiagramTones _tones;
	private readonly string _fontFamily;
	private readonly ITextMeasurer _measurer;

	private PartMarks(List<Part> parts, IReadOnlyList<FrameNote> unplaced, DiagramRenderContext context)
	{
		_parts = parts;
		_tones = DiagramTones.Of(context);
		_fontFamily = Mermaid.FontFamily(context.Config);
		_measurer = context.TextMeasurer;
		Unplaced = unplaced;
		Order(parts, context.Checkpoint);
		var texts = new List<FrameNote>();
		foreach (var part in parts)
		{
			part.First = texts.Count + 1;
			foreach (var note in part.Notes)
			{
				texts.Add(note.ToFrameNote());
			}
		}

		Texts = texts;
	}

	/// <summary>The texts of the marks, the first of them of mark 1.</summary>
	public IReadOnlyList<FrameNote> Texts { get; }

	/// <summary>The notes about what the picture does not draw.</summary>
	public IReadOnlyList<FrameNote> Unplaced { get; }

	/// <summary>The box of every mark, in the coordinates of the module's picture, or <see cref="ShapeBounds.None"/>.</summary>
	public ShapeBounds Bounds { get; private set; } = ShapeBounds.None;

	/// <summary>The box of the marks of each part, in the coordinates of the module's picture.</summary>
	public IReadOnlyList<ShapeBounds> Boxes { get; private set; } = [];

	/// <summary>The marks of <paramref name="notes"/> on <paramref name="layout"/>.</summary>
	/// <param name="signs">The boxes of what an animation draws at the parts, which a mark keeps off as it keeps off a text.</param>
	public static PartMarks Of(IReadOnlyList<PartNote> notes, DiagramModuleBase module, DiagramLayout layout, DiagramRenderContext context, IReadOnlyList<ShapeBounds>? signs = null)
	{
		ArgumentNullException.ThrowIfNull(notes);
		ArgumentNullException.ThrowIfNull(module);
		ArgumentNullException.ThrowIfNull(context);
		var parts = new List<Part>();
		var byPart = new Dictionary<(AnimationElement Element, int Part), Part>();
		var unplaced = new List<FrameNote>();
		foreach (var note in notes)
		{
			context.Checkpoint.Check();
			var key = (note.Element, note.Part);
			if (!byPart.TryGetValue(key, out var part))
			{
				if (module.MarkPlace(layout, context, note) is not { } place)
				{
					unplaced.Add(note.ToFrameNote());
					continue;
				}

				byPart[key] = part = new Part(note.Element, place, parts.Count);
				parts.Add(part);
			}

			part.Notes.Add(note);
		}

		var marks = new PartMarks(parts, unplaced, context);
		if (parts.Count > 0)
		{
			var around = module.MarkSurroundings(layout, context);
			around.Texts.AddRange(signs ?? []);
			marks.Place(around, context.Checkpoint);
		}

		return marks;
	}

	/// <summary>
	/// A follower for each element of <paramref name="scope"/> that has a mark, so the marks fade with the element and stand
	/// still while it is raised.
	/// </summary>
	public IReadOnlyList<ScopeFollower> Followers(AnimationScope scope)
	{
		ArgumentNullException.ThrowIfNull(scope);
		var marked = new HashSet<AnimationElement>();
		foreach (var part in _parts)
		{
			_ = marked.Add(part.Element);
		}

		var followers = new List<ScopeFollower>();
		foreach (var element in scope.Elements)
		{
			if (marked.Remove(element.Element))
			{
				followers.Add(new ScopeFollower(new AnimationElement(AnimationFollowers.MarksId(element.Element.Id), AnimationElementKind.Node), element));
			}
		}

		return followers;
	}

	/// <summary>Writes the marks in the coordinates of the module's picture, each part's in the layer and the group of its follower.</summary>
	public void Write(SvgWriter svg, AnimationStylesheet? sheet)
	{
		ArgumentNullException.ThrowIfNull(svg);
		foreach (var part in _parts)
		{
			var follower = AnimationFollowers.MarksId(part.Element.Id);
			svg.BeginLayer(follower);
			var animated = AnimationStylesheet.StartGroup(svg, sheet?.ClassOf(follower));
			var left = part.Left;
			for (var i = 0; i < part.Notes.Count; i++)
			{
				var width = Width(part.First + i);
				NumberedMark.Write(svg, _tones, part.First + i, left + (width / 2), part.Y, _fontFamily, _measurer);
				left += width + Gap;
			}

			AnimationStylesheet.EndGroup(svg, animated);
			svg.EndLayer();
		}
	}

	private double Width(int number) => NumberedMark.Width(number, _fontFamily, _measurer);

	private void Place(MarkSurroundings around, Checkpoint checkpoint)
	{
		var placed = new List<ShapeBounds>();
		foreach (var part in _parts)
		{
			checkpoint.Check();
			var width = -Gap;
			for (var i = 0; i < part.Notes.Count; i++)
			{
				width += Width(part.First + i) + Gap;
			}

			var first = Width(part.First);
			var last = Width(part.First + part.Notes.Count - 1);
			ShapeBounds Row(MarkSpot spot)
			{
				var left = spot.Align switch
				{
					MarkAlign.First => spot.X - (first / 2),
					MarkAlign.Last => spot.X + (last / 2) - width,
					_ => spot.X - (width / 2),
				};
				return new ShapeBounds(left, spot.Y - (NumberedMark.Height / 2), left + width, spot.Y + (NumberedMark.Height / 2));
			}

			// Only what some place of the part comes near to is looked at for each place.
			var reach = ShapeBounds.None;
			foreach (var spot in part.Place.Spots)
			{
				reach = reach.Union(Row(spot));
			}

			var texts = new List<ShapeBounds>();
			var shapes = new List<ShapeBounds>();
			foreach (var text in around.Texts)
			{
				AddNear(texts, text, reach);
			}

			foreach (var mark in placed)
			{
				AddNear(texts, new ShapeBounds(mark.MinX - Gap, mark.MinY - Gap, mark.MaxX + Gap, mark.MaxY + Gap), reach);
			}

			foreach (var (element, box) in around.Shapes)
			{
				if (element is null || element != part.Element.Id)
				{
					AddNear(shapes, box, reach);
				}
			}

			var best = Row(part.Place.Spots[0]);
			var least = double.PositiveInfinity;
			foreach (var spot in part.Place.Spots)
			{
				var row = Row(spot);
				var cost = (Covered(row, texts) * TextCost) + Covered(row, shapes);
				if (cost < least)
				{
					best = row;
					least = cost;
				}

				if (cost == 0)
				{
					break;
				}
			}

			part.Left = best.MinX;
			part.Y = (best.MinY + best.MaxY) / 2;
			placed.Add(best);
			Bounds = Bounds.Union(best);
		}

		Boxes = placed;
	}

	private static void AddNear(List<ShapeBounds> near, ShapeBounds box, ShapeBounds reach)
	{
		if (Overlap(box, reach) > 0)
		{
			near.Add(box);
		}
	}

	private static double Covered(ShapeBounds row, List<ShapeBounds> boxes)
	{
		var covered = 0.0;
		foreach (var box in boxes)
		{
			covered += Overlap(row, box);
		}

		return covered;
	}

	/// <summary>The area that the boxes share, or 0.</summary>
	private static double Overlap(ShapeBounds a, ShapeBounds b) =>
		Math.Max(0, Math.Min(a.MaxX, b.MaxX) - Math.Max(a.MinX, b.MinX)) * Math.Max(0, Math.Min(a.MaxY, b.MaxY) - Math.Max(a.MinY, b.MinY));

	/// <summary>
	/// Puts the parts in the reading order of the picture. The parts of one element, such as the members of a class, stand
	/// together, in the order of their first places. Two boxes with one id, such as two cards of a kanban board, do not.
	/// </summary>
	private static void Order(List<Part> parts, Checkpoint checkpoint)
	{
		var elements = new List<List<Part>>();
		var byElement = new Dictionary<(AnimationElement Element, double X, double Y), List<Part>>();
		foreach (var part in parts)
		{
			var key = (part.Element, part.Place.Order.MinX, part.Place.Order.MinY);
			if (!byElement.TryGetValue(key, out var own))
			{
				byElement[key] = own = [];
				elements.Add(own);
			}

			own.Add(part);
		}

		parts.Clear();
		Read(elements, 0, parts, checkpoint);
	}

	private static void Read(List<List<Part>> elements, int split, List<Part> read, Checkpoint checkpoint)
	{
		checkpoint.Check();
		if (elements.Count > 1 && split < MostSplits)
		{
			var bands = Split(elements, rows: true);
			if (bands.Count == 1)
			{
				bands = Split(elements, rows: false);
			}

			if (bands.Count > 1)
			{
				foreach (var band in bands)
				{
					Read(band, split + 1, read, checkpoint);
				}

				return;
			}
		}

		elements.Sort(static (a, b) => Compare(a[0].Place.Order.MinY, b[0].Place.Order.MinY, a[0].Place.Order.MinX, b[0].Place.Order.MinX, a[0].Source, b[0].Source));
		foreach (var element in elements)
		{
			element.Sort(static (a, b) => Compare(a.Place.Spots[0].Y, b.Place.Spots[0].Y, a.Place.Spots[0].X, b.Place.Spots[0].X, a.Source, b.Source));
			read.AddRange(element);
		}
	}

	private static int Compare(double a, double b, double thenA, double thenB, int lastA, int lastB) =>
		a != b ? a.CompareTo(b) : thenA != thenB ? thenA.CompareTo(thenB) : lastA.CompareTo(lastB);

	/// <summary>The elements in rows, or in columns, with a line between two of them that no element crosses.</summary>
	private static List<List<List<Part>>> Split(List<List<Part>> elements, bool rows)
	{
		var sorted = new List<(double From, double To, int Index)>(elements.Count);
		for (var i = 0; i < elements.Count; i++)
		{
			var box = elements[i][0].Place.Order;
			sorted.Add(rows ? (box.MinY, box.MaxY, i) : (box.MinX, box.MaxX, i));
		}

		sorted.Sort(static (a, b) => a.From != b.From ? a.From.CompareTo(b.From) : a.Index.CompareTo(b.Index));
		var bands = new List<List<List<Part>>>();
		var end = double.NegativeInfinity;
		foreach (var (from, to, index) in sorted)
		{
			if (bands.Count == 0 || from > end)
			{
				bands.Add([]);
			}

			bands[^1].Add(elements[index]);
			end = Math.Max(end, to);
		}

		return bands;
	}

	/// <summary>The notes of one part, whose marks stand in a row.</summary>
	private sealed class Part(AnimationElement element, MarkPlace place, int source)
	{
		public AnimationElement Element { get; } = element;

		public MarkPlace Place { get; } = place;

		/// <summary>The part's turn in the source.</summary>
		public int Source { get; } = source;

		public List<PartNote> Notes { get; } = [];

		/// <summary>The number of its first mark.</summary>
		public int First { get; set; }

		/// <summary>The left of its first mark.</summary>
		public double Left { get; set; }

		/// <summary>The middle of its marks.</summary>
		public double Y { get; set; }
	}
}
