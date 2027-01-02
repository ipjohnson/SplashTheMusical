using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// What the animation names on a ZenUML diagram: its participants by name, its messages in the order they happen, each
/// <c>msg:&lt;n&gt;</c> from 1, and the occurrences its sync messages and creations start, each
/// <c>activation:&lt;n&gt;</c> in the order of those messages.
/// </summary>
internal static class ZenUmlAnimation
{
	private const string ParticipantFill = "#ffffff";
	private const string ParticipantStroke = "#666";
	private const string MessageStroke = "#000";
	private const string OccurrenceFill = "#dedede";

	public static AnimationScope Scope(ZenUmlDocument document)
	{
		var elements = new List<ScopeElement>();
		// The starter no @Starter names draws an actor without a label.
		foreach (var participant in ZenUmlData.From(document).Participants)
		{
			var label = participant.Name == ZenUmlData.DefaultStarter ? "" : participant.DisplayName;
			elements.Add(new ScopeElement(new AnimationElement(participant.Name, AnimationElementKind.Participant), participant.Name, label, null, null, []));
		}

		var sent = ZenUmlLayoutStep.Sent(document, default);
		var labels = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var element in elements)
		{
			labels.Add(element.Element.Id, element.Label);
		}

		var activations = new List<ScopeElement>();
		for (var i = 0; i < sent.Count; i++)
		{
			var message = sent[i];
			var id = MessageId(i);
			elements.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Message), null, message.Label, message.From, message.To, []));
			if (message.Occurs)
			{
				var activation = ActivationId(activations.Count);
				activations.Add(new ScopeElement(new AnimationElement(activation, AnimationElementKind.Activation), null, labels.GetValueOrDefault(message.To, message.To), null, null, []) { With = id });
			}
		}

		elements.AddRange(activations);
		return AnimationScope.Messages("ZenUML diagram", elements);
	}

	public static string MessageId(int index) => "msg:" + (index + 1).ToString(CultureInfo.InvariantCulture);

	public static string ActivationId(int index) => "activation:" + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The animation ids of a layout: each message's by its number, and each occurrence's by its message's number.</summary>
	public sealed class Ids
	{
		private readonly Dictionary<string, int> _messages = new(StringComparer.Ordinal);
		private readonly Dictionary<string, int> _activations = new(StringComparer.Ordinal);

		public Ids(ZenUmlLayout layout)
		{
			ArgumentNullException.ThrowIfNull(layout);
			foreach (var message in layout.Sent)
			{
				_messages.TryAdd(message.Number, _messages.Count);
				if (message.Occurs)
				{
					_activations.TryAdd(message.Number, _activations.Count);
				}
			}
		}

		/// <summary>The index of the message with <paramref name="number"/>, or -1.</summary>
		public int Message(string? number) => number is not null && _messages.TryGetValue(number, out var index) ? index : -1;

		/// <summary>The index of the occurrence the message with <paramref name="number"/> starts, or -1.</summary>
		public int Activation(string? number) => number is not null && _activations.TryGetValue(number, out var index) ? index : -1;
	}

	/// <summary>
	/// The paint and path of an element: a participant's box, a message's line in the content group's coordinates, and
	/// an occurrence's bar, in the colours of <see cref="ZenUmlStyles"/>.
	/// </summary>
	public static AnimationTarget Target(ZenUmlLayout layout, AnimationElement element) => element.Kind switch
	{
		AnimationElementKind.Message => new(null, MessageStroke, Line(layout, element.Id) is { } line ? line.Path : null, 2),
		AnimationElementKind.Activation => new(OccurrenceFill, ParticipantStroke, null),
		_ => new(ParticipantFill, ParticipantStroke, null),
	};

	/// <summary>
	/// Where an element is in the root's coordinates: a participant's column from its box to the end of its lifeline,
	/// anchored at its box, a message's line and label, anchored at the middle of its line, and an occurrence's bar.
	/// </summary>
	public static AttentionPlace? Place(ZenUmlLayout layout, AnimationElement element)
	{
		var (dx, dy) = (layout.ContentX, layout.ContentY);
		switch (element.Kind)
		{
			case AnimationElementKind.Participant:
				var participant = layout.Participants.Find(p => p.Name == element.Id);
				if (participant is null)
				{
					return null;
				}

				var top = new ShapeBounds(participant.X - (participant.Width / 2) + dx, participant.Y + dy, participant.X + (participant.Width / 2) + dx, participant.Y + participant.Height + dy);
				var column = layout.Lifelines.Find(l => l.Participant == element.Id) is { } lifeline ? top.Add(lifeline.X + dx, lifeline.BottomY + dy) : top;
				return new AttentionPlace(column, top);
			case AnimationElementKind.Activation:
				var ids = new Ids(layout);
				var occurrence = layout.Occurrences.Find(o => ids.Activation(o.Number) is var k and >= 0 && ActivationId(k) == element.Id);
				if (occurrence is null)
				{
					return null;
				}

				var bar = new ShapeBounds(occurrence.X + dx, occurrence.Y + dy, occurrence.X + occurrence.Width + dx, occurrence.Y + occurrence.Height + dy);
				return new AttentionPlace(bar, bar);
			default:
				if (Line(layout, element.Id) is not { } drawn)
				{
					return null;
				}

				var (x1, y1, x2, y2) = (drawn.X1, drawn.Y1, drawn.X2, drawn.Y2);
				var box = new ShapeBounds(Math.Min(x1, x2) + dx, Math.Min(y1, y2) - 16 + dy, Math.Max(x1, x2) + dx, Math.Max(y1, y2) + dy);
				var (mx, my) = (((x1 + x2) / 2) + dx, ((y1 + y2) / 2) + dy);
				return new AttentionPlace(box, new ShapeBounds(mx, my, mx, my));
		}
	}

	/// <summary>
	/// The line of the message <paramref name="id"/> names, in the content group's coordinates: a message's, a creation's
	/// and a return's from its sender to its receiver, and a self call's loop. A self return, which draws an icon, is a
	/// short line under its label. <c>null</c> when the layout draws no message of that number.
	/// </summary>
	private static MessageLine? Line(ZenUmlLayout layout, string id)
	{
		if (NumberOf(layout, id) is not { } number)
		{
			return null;
		}

		if (layout.Messages.Find(m => m.Number == number) is { } message)
		{
			var d = ZenUmlRenderer.MessageDrawing(message);
			return Straight(d.X1, d.X2, d.LineY);
		}

		if (layout.SelfCalls.Find(s => s.Number == number) is { } self)
		{
			var (x, y) = (self.X + 1, self.Y + (self.Open ? 20 : 14));
			var end = self.Open ? 1 : 14;
			var path = $"M{N(x)},{N(y + 2)}L{N(x + 26)},{N(y + 2)}Q{N(x + 28)},{N(y + 2)} {N(x + 28)},{N(y + 4)}L{N(x + 28)},{N(y + 13)}Q{N(x + 28)},{N(y + 15)} {N(x + 26)},{N(y + 15)}L{N(x + end)},{N(y + 15)}";
			return new MessageLine(path, x, y + 2, x + 28, y + 15);
		}

		if (layout.Creations.Find(c => c.Message.Number == number) is { } creation)
		{
			var d = ZenUmlRenderer.CreationDrawing(creation);
			return Straight(d.FromX, d.ToX, creation.Message.Y);
		}

		if (layout.Returns.Find(r => r.Number == number) is { } returned)
		{
			if (returned.IsSelf)
			{
				return Straight(returned.FromX + 4, returned.FromX + 16, returned.Y);
			}

			return Straight(returned.FromX, returned.ToX, ZenUmlRenderer.ReturnDrawing(returned).LineY);
		}

		return null;

		static MessageLine Straight(double x1, double x2, double y) =>
			new($"M{N(x1)},{N(y)}L{N(x2)},{N(y)}", x1, y, x2, y);
	}

	/// <summary>The number that the geometry of the message <paramref name="id"/> names carries, or <c>null</c> when the layout has no such message.</summary>
	public static string? NumberOf(ZenUmlLayout layout, string id)
	{
		var index = id.StartsWith("msg:", StringComparison.Ordinal) && int.TryParse(id.AsSpan(4), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n - 1 : -1;
		return index >= 0 && index < layout.Sent.Count ? layout.Sent[index].Number : null;
	}

	/// <summary>A message's line: its path and its two ends.</summary>
	private readonly struct MessageLine(string path, double x1, double y1, double x2, double y2)
	{
		public string Path { get; } = path;

		public double X1 { get; } = x1;

		public double Y1 { get; } = y1;

		public double X2 { get; } = x2;

		public double Y2 { get; } = y2;
	}

	private static string N(double value) => JsNumber.ToString(value);
}
