using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>An activation that mermaid.js draws, which is one that ends.</summary>
/// <param name="start">The db id of the statement that starts it.</param>
/// <param name="with">The number of the last message before it, or 0 for none.</param>
internal readonly struct SequenceActivationSpan(string actor, int start, int with)
{
	public string Actor { get; } = actor;

	public int Start { get; } = start;

	public int With { get; } = with;
}

/// <summary>What an animation finds of a <see cref="SequenceEnhancedDrawing"/>: where each element stands and how it is painted.</summary>
internal static class SequenceAnimation
{
	/// <summary>The width of a message's line.</summary>
	public const double LineWidth = 1.5;

	/// <summary>
	/// The activations the animation names, in the order they start, each <c>activation:&lt;n&gt;</c> from 1. A deactivation
	/// ends the participant's latest one, or the latest of all, as <c>bounds.endActivation</c> does, and an activation of a
	/// participant the db does not hold is none.
	/// </summary>
	/// <param name="unended">The activations that never end, which mermaid.js does not draw and the enhanced layout does.</param>
	public static List<SequenceActivationSpan> Activations(SequenceDb db, out List<SequenceActivationSpan> unended)
	{
		ArgumentNullException.ThrowIfNull(db);
		var messages = 0;
		var open = new List<SequenceActivationSpan>();
		var ended = new List<(SequenceActivationSpan Span, int Index)>();
		foreach (var message in db.Messages)
		{
			switch (message.Type)
			{
				case SequenceLineType.ActiveStart or SequenceLineType.CentralConnection or SequenceLineType.CentralConnectionReverse:
					if (message.From is { } actor && db.Actor(actor) is not null)
					{
						open.Add(new(actor, message.Id, messages));
					}

					break;
				case SequenceLineType.ActiveEnd:
					var index = open.FindLastIndex(a => a.Actor == message.From);
					index = index < 0 ? open.Count - 1 : index;
					if (index >= 0)
					{
						ended.Add((open[index], ended.Count));
						open.RemoveAt(index);
					}

					break;
				case var type when SequenceLayoutStep.IsSignal(type):
					messages++;
					break;
			}
		}

		ended.Sort(static (a, b) => a.Span.Start != b.Span.Start ? a.Span.Start.CompareTo(b.Span.Start) : a.Index.CompareTo(b.Index));
		var started = new List<SequenceActivationSpan>(ended.Count);
		foreach (var (span, _) in ended)
		{
			started.Add(span);
		}

		unended = open;
		return started;
	}

	/// <summary>
	/// The id of the message whose follower an activation that never ends is a part of, because no target names one. One
	/// before every message comes with the first, as <see cref="AnimationOrder.Messages"/> has it.
	/// </summary>
	public static string Owner(SequenceActivationSpan unended) => SequenceRenderer.MessageId(Math.Max(0, unended.With - 1));

	/// <summary>The fill, the outline and the path that <paramref name="element"/> is drawn with.</summary>
	public static AnimationTarget Target(SequenceEnhancedDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		var colors = drawing.Colors;
		switch (element.Kind)
		{
			case AnimationElementKind.Note:
				return new(colors.NoteFill, colors.NoteOutline, null);
			case AnimationElementKind.Activation:
				return new(colors.BarFill, colors.BarOutline, null);
			case AnimationElementKind.Participant:
				return new(colors.CardFill, colors.CardOutline, null);
			case not AnimationElementKind.Message:
				return default;
		}

		var index = SequenceRenderer.MessageIndex(element.Id);
		if (index < 0 || index >= drawing.Messages.Count)
		{
			return new(null, colors.Line, null);
		}

		var message = drawing.Messages[index];
		return new(null, message.Color, Path(message), LineWidth);
	}

	/// <summary>
	/// Where <paramref name="element"/> stands. A participant is its column, anchored at its top card. A message is its line
	/// with its texts, and its anchor is the line from its middle to the end of what stands at the right of it. A note and
	/// an activation are their box.
	/// </summary>
	public static AttentionPlace? Place(SequenceEnhancedDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		switch (element.Kind)
		{
			case AnimationElementKind.Participant:
				return Column(drawing, element.Id);
			case AnimationElementKind.Note:
				var note = SequenceRenderer.IndexOf(element.Id, "note:");
				return note >= 0 && note < drawing.Notes.Count ? Whole(Bounds(drawing.Notes[note].Box)) : null;
			case AnimationElementKind.Activation:
				foreach (var bar in drawing.Bars)
				{
					if (bar.Element == element.Id)
					{
						return Whole(Bounds(bar.Box));
					}
				}

				return null;
		}

		var index = SequenceRenderer.MessageIndex(element.Id);
		if (index < 0 || index >= drawing.Messages.Count)
		{
			return null;
		}

		var message = drawing.Messages[index];
		var (x, y) = message.LoopX is { } loop ? (loop, (message.Y1 + message.Y2) / 2) : ((message.X1 + message.X2) / 2, message.Y1);
		var beside = message.SidesRight ?? (message.LoopX is not null && message.Body.MaxX > x ? message.Body.MaxX : null);
		var right = beside is { } end ? end + SequenceEnhancedLayoutStep.SideInset : x;
		return new AttentionPlace(message.Extent, new ShapeBounds(x, y, right, y));

		static AttentionPlace Whole(ShapeBounds box) => new(box, box);
	}

	private static AttentionPlace? Column(SequenceEnhancedDrawing drawing, string actor)
	{
		ShapeBounds? top = null;
		ShapeBounds? foot = null;
		foreach (var card in drawing.Cards)
		{
			if (card.Actor != actor)
			{
				continue;
			}

			if (card.Repeated)
			{
				foot = Bounds(card.Box);
			}
			else
			{
				top = Bounds(card.Box);
			}
		}

		if (top is not { } anchor)
		{
			return null;
		}

		var box = foot is { } drawn ? anchor.Union(drawn) : anchor;
		foreach (var line in drawing.Lifelines)
		{
			if (line.Actor == actor)
			{
				box = box.Add(line.X, line.Bottom);
			}
		}

		return new AttentionPlace(box, anchor, foot, anchor);
	}

	private static ShapeBounds Bounds(SequenceRect box) => new(box.X, box.Y, box.Right, box.Bottom);

	/// <summary>
	/// The line of a message, or the loop of one to its own sender, as <see cref="SequenceEnhancedRenderer"/> draws it from
	/// the sender to the head at the receiver. The layers take a travel's path from the line in the document, so the two
	/// must be the same.
	/// </summary>
	public static string Path(SequenceArrowRow message)
	{
		ArgumentNullException.ThrowIfNull(message);
		var (from, to) = SequenceEnhancedRenderer.Insets((SequenceArrow)message.Message.Type);
		var (x1, x2, y1, y2) = (message.X1, message.X2, N(message.Y1), N(message.Y2));
		if (message.LoopX is { } loop)
		{
			const double Radius = SequenceEnhancedRenderer.LoopRadius;
			var (side, before) = (N(loop), N(loop - Radius));
			return $"M{N(x1 + from)},{y1}L{before},{y1}Q{side},{y1},{side},{N(message.Y1 + Radius)}L{side},{N(message.Y2 - Radius)}Q{side},{y2},{before},{y2}L{N(x2 + to)},{y2}";
		}

		var right = x2 > x1 ? 1 : -1;
		return $"M{N(x1 + (right * from))},{y1}L{N(x2 - (right * to))},{y2}";

		static string N(double value) => JsNumber.ToString(FrameLayout.Round(value));
	}
}
