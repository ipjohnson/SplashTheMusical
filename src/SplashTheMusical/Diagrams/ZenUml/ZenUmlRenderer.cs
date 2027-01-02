// Upstream: @zenuml/core 3.50.1 src/svg/renderToSvg.ts and src/svg/components/*.ts
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// <c>composeSvg</c> of @zenuml/core: the frame with its header line and title, then the content group with the
/// groups, lifelines, participants, occurrences, messages, self calls, creations, returns, fragments, dividers and
/// comments, in that order, each drawn as its component function draws it.
/// </summary>
/// <remarks>
/// An arrow head is a path in its own transform rather than a nested <c>svg</c> with <c>overflow: visible</c>, which
/// <see cref="SvgWriter"/> does not write. The icons of the AWS and Azure annotators and of <c>@Database</c> are not
/// drawn, nor are emoji.
/// </remarks>
internal static class ZenUmlRenderer
{
	internal const double FragmentHeaderHeight = 25;
	internal const double BracketWidth = 3.89;
	private const double TextPadX = 4;
	private const string ArrowPath = "M1 1.25 L6.15 4.5 L1 7.75";

	/// <summary>Writes the layout. The checkpoint is checked before each group, lifeline, participant, occurrence, message, fragment, divider and comment.</summary>
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each participant, lifeline, occurrence
	/// and message, or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays: each message's after it, and the participants' after the messages, or <c>null</c>.</param>
	/// <param name="messages">The travels' drawings, which follow each message, and their tokens, after the participants' states, or <c>null</c>.</param>
	public static void Render(ZenUmlLayout layout, SvgWriter svg, Checkpoint checkpoint, AnimationStylesheet? animation = null, StateDrawing? states = null, MessageDrawing? messages = null)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var ids = animation is not null || states is not null || messages is not null || svg.RecordsLayers ? new ZenUmlAnimation.Ids(layout) : null;
		var box = layout.ViewBox!.Value;
		var width = box.Width;
		var height = box.Height;
		Rect(svg, "frame-border-outer", 0, 0, width, height, rx: 4, fill: "#666");
		Rect(svg, "frame-border-inner", 1, 1, width - 2, height - 2, rx: 3, fill: "#fff");
		if (layout.HasHeader)
		{
			var headerLineY = layout.ContentY - 0.5;
			Line(svg, "frame-header-line", 1, headerLineY, width - 1, headerLineY);
		}

		if (layout.Title is { } title)
		{
			Text(svg, "frame-title", title, 5, ZenUmlBoxes.TitleY, null, "central");
		}

		svg.StartElement("g");
		svg.WriteAttribute("transform", $"translate({layout.ContentX}, {layout.ContentY})");
		foreach (var group in layout.Groups)
		{
			checkpoint.Check();
			Group(svg, group);
		}

		foreach (var lifeline in layout.Lifelines)
		{
			checkpoint.Check();
			svg.BeginLayer(lifeline.Participant);
			var faded = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(lifeline.Participant, AnimationPart.Fade));
			Lifeline(svg, lifeline);
			AnimationStylesheet.EndGroup(svg, faded);
			svg.EndLayer();
		}

		var created = new HashSet<string>(StringComparer.Ordinal);
		foreach (var creation in layout.Creations)
		{
			created.Add(creation.Participant.Name);
		}

		foreach (var p in layout.Participants)
		{
			checkpoint.Check();
			if (!created.Contains(p.Name))
			{
				AnimatedParticipant(svg, p, animation);
			}
		}

		foreach (var o in layout.Occurrences)
		{
			checkpoint.Check();
			var index = ids?.Activation(o.Number) ?? -1;
			var animated = false;
			if (index >= 0)
			{
				svg.BeginNumberedLayer("activation:", index + 1);
				animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(ZenUmlAnimation.ActivationId(index)));
			}

			svg.StartElement("rect");
			svg.WriteAttribute("x", o.X + 1);
			svg.WriteAttribute("y", o.Y + 1);
			svg.WriteAttribute("width", o.Width - 2);
			svg.WriteAttribute("height", o.Height - 2);
			svg.WriteAttribute("rx", "1");
			svg.WriteAttribute("class", "occurrence");
			svg.WriteAttribute("data-participant", o.Participant);
			svg.EndElement();
			if (index >= 0)
			{
				AnimationStylesheet.EndGroup(svg, animated);
				svg.EndLayer();
			}
		}

		foreach (var p in layout.Participants)
		{
			checkpoint.Check();
			if (created.Contains(p.Name))
			{
				AnimatedParticipant(svg, p, animation);
			}
		}

		foreach (var m in layout.Messages)
		{
			checkpoint.Check();
			var index = ids?.Message(m.Number) ?? -1;
			var animated = BeginMessage(svg, index, animation);
			Message(svg, m);
			EndMessage(svg, layout, index, animated, animation, states, messages, null);
		}

		foreach (var s in layout.SelfCalls)
		{
			checkpoint.Check();
			var index = ids?.Message(s.Number) ?? -1;
			var animated = BeginMessage(svg, index, animation);
			SelfCall(svg, s);
			EndMessage(svg, layout, index, animated, animation, states, messages, null);
		}

		foreach (var c in layout.Creations)
		{
			checkpoint.Check();
			var index = ids?.Message(c.Message.Number) ?? -1;
			var animated = BeginMessage(svg, index, animation);
			Creation(svg, c);
			EndMessage(svg, layout, index, animated, animation, states, messages, "6, 4");
		}

		foreach (var r in layout.Returns)
		{
			checkpoint.Check();
			var index = ids?.Message(r.Number) ?? -1;
			var animated = BeginMessage(svg, index, animation);
			Return(svg, r);
			EndMessage(svg, layout, index, animated, animation, states, messages, r.IsSelf ? null : "6, 4");
		}

		foreach (var f in layout.Fragments)
		{
			checkpoint.Check();
			Fragment(svg, f);
		}

		foreach (var d in layout.Dividers)
		{
			checkpoint.Check();
			Divider(svg, d);
		}

		foreach (var c in layout.Comments)
		{
			checkpoint.Check();
			Comment(svg, c);
		}

		if (states is not null && layout.Participants.Exists(p => states.Draws(p.Name)))
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-states");
			foreach (var p in layout.Participants)
			{
				states.WriteOn(svg, p.Name, p.X, p.Y + (p.Height / 2), p.Width, p.Height);
			}

			svg.EndElement();
		}

		if (messages is not null && DrawsAny(messages, layout.Sent.Count))
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-tokens");
			for (var i = 0; i < layout.Sent.Count; i++)
			{
				messages.WriteTokens(svg, ZenUmlAnimation.MessageId(i));
			}

			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary>A participant in the layer and the stylesheet output's group of its name.</summary>
	private static void AnimatedParticipant(SvgWriter svg, ZenUmlParticipantGeometry p, AnimationStylesheet? animation)
	{
		svg.BeginLayer(p.Name);
		var animated = AnimationStylesheet.StartGroup(svg, animation?.ClassOf(p.Name));
		Participant(svg, p);
		AnimationStylesheet.EndGroup(svg, animated);
		svg.EndLayer();
	}

	/// <summary>Starts the layer and the group of the message at <paramref name="index"/> of the animation's messages, when it has one.</summary>
	private static bool BeginMessage(SvgWriter svg, int index, AnimationStylesheet? animation)
	{
		if (index < 0)
		{
			return false;
		}

		svg.BeginNumberedLayer("msg:", index + 1);
		return AnimationStylesheet.StartGroup(svg, animation?.ClassOf(ZenUmlAnimation.MessageId(index)));
	}

	/// <summary>
	/// Ends what <see cref="BeginMessage"/> started, with the message's travels inside its group, and its state's line
	/// and its drawings after it.
	/// </summary>
	private static void EndMessage(SvgWriter svg, ZenUmlLayout layout, int index, bool animated, AnimationStylesheet? animation, StateDrawing? states, MessageDrawing? messages, string? dashes)
	{
		if (index < 0)
		{
			return;
		}

		var id = animation is null && states is null && messages is null ? null : ZenUmlAnimation.MessageId(index);
		if (id is not null)
		{
			animation?.WriteTravels(svg, id);
		}

		AnimationStylesheet.EndGroup(svg, animated);
		svg.EndLayer();
		if (id is null)
		{
			return;
		}

		if (states is not null && ZenUmlAnimation.Target(layout, new AnimationElement(id, AnimationElementKind.Message)).Path is { } path)
		{
			states.WriteLink(svg, id, path, 2, dashes);
		}

		messages?.WriteLink(svg, id);
	}

	private static string N(double value) => JsNumber.ToString(value);

	private static void Rect(SvgWriter svg, string? cls, double x, double y, double width, double height, double? rx = null, string? fill = null)
	{
		svg.StartElement("rect");
		if (cls is not null)
		{
			svg.WriteAttribute("class", cls);
		}

		svg.WriteAttribute("x", x);
		svg.WriteAttribute("y", y);
		svg.WriteAttribute("width", width);
		svg.WriteAttribute("height", height);
		if (rx is { } r)
		{
			svg.WriteAttribute("rx", r);
		}

		if (fill is not null)
		{
			svg.WriteAttribute("fill", fill);
		}

		svg.EndElement();
	}

	private static void Line(SvgWriter svg, string cls, double x1, double y1, double x2, double y2, string? dasharray = null)
	{
		svg.StartElement("line");
		svg.WriteAttribute("x1", x1);
		svg.WriteAttribute("y1", y1);
		svg.WriteAttribute("x2", x2);
		svg.WriteAttribute("y2", y2);
		svg.WriteAttribute("class", cls);
		if (dasharray is not null)
		{
			svg.WriteAttribute("stroke-dasharray", dasharray);
		}

		svg.EndElement();
	}

	private static void Text(SvgWriter svg, string cls, string text, double x, double y, string? anchor, string? baseline, string? fill = null, double? opacity = null)
	{
		svg.StartElement("text");
		svg.WriteAttribute("x", x);
		svg.WriteAttribute("y", y);
		if (anchor is not null)
		{
			svg.WriteAttribute("text-anchor", anchor);
		}

		if (baseline is not null)
		{
			svg.WriteAttribute("dominant-baseline", baseline);
		}

		svg.WriteAttribute("class", cls);
		if (fill is not null)
		{
			svg.WriteAttribute("fill", fill);
		}

		if (opacity is { } o)
		{
			svg.WriteAttribute("opacity", o);
		}

		svg.WriteText(text);
		svg.EndElement();
	}

	private static void Number(SvgWriter svg, string? number, double x, double y, string? baseline = null)
	{
		if (number is not null)
		{
			Text(svg, "seq-number", number, x, y, "end", baseline);
		}
	}

	// group.ts and lifeline.ts.

	private static void Group(SvgWriter svg, ZenUmlGroupGeometry g)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "participant-group");
		svg.StartElement("rect");
		svg.WriteAttribute("x", g.X - 0.5);
		svg.WriteAttribute("y", g.Y - 2);
		svg.WriteAttribute("width", g.Width + 1);
		svg.WriteAttribute("height", g.Height + 1.5);
		svg.WriteAttribute("class", "group-outline");
		svg.WriteAttribute("stroke-width", "1");
		svg.WriteAttribute("stroke-dasharray", "4 3");
		svg.EndElement();
		if (g.Name.Length > 0)
		{
			Rect(svg, "group-title-bg", g.X + 0.5, g.Y - 1.5, g.Width - 1, 19.5);
			Text(svg, "group-title-text", g.Name, g.X + (g.Width / 2), g.Y + 10, "middle", "middle");
		}

		svg.EndElement();
	}

	private static void Lifeline(SvgWriter svg, ZenUmlLifelineGeometry l)
	{
		svg.StartElement("line");
		svg.WriteAttribute("x1", l.X + 0.5);
		svg.WriteAttribute("y1", l.TopY);
		svg.WriteAttribute("x2", l.X + 0.5);
		svg.WriteAttribute("y2", l.BottomY);
		svg.WriteAttribute("class", "lifeline");
		svg.WriteAttribute("stroke-dasharray", "5,5");
		svg.WriteAttribute("stroke-dashoffset", "5");
		svg.EndElement();
	}

	// participant.ts.

	/// <summary>Where <c>renderParticipant</c> puts a participant's label and stereotype.</summary>
	internal readonly struct LabelPlace(double x, double y, double anchor, double stereotypeX, double stereotypeY)
	{
		public double X { get; } = x;

		public double Y { get; } = y;

		public double Anchor { get; } = anchor;

		public double StereotypeX { get; } = stereotypeX;

		public double StereotypeY { get; } = stereotypeY;
	}

	internal static LabelPlace ParticipantLabel(ZenUmlParticipantGeometry p)
	{
		var textY = p.Y + (p.Height / 2) - 0.25;
		var labelY = p.Stereotype is not null ? textY + 8 : textY;
		var textX = p.X;
		var anchor = 0.5;
		var hasIcon = ZenUmlIcons.Has(p.Type);
		if (hasIcon)
		{
			var textWidth = p.LabelWidth ?? 0;
			var emojiExtra = p.Emoji is not null ? ZenUmlLayoutStep.ParticipantEmojiWidth : 0;
			var groupX = p.X - ((24 + 4 + 16 + textWidth + emojiExtra) / 2);
			textX = p.Emoji is not null ? groupX + 4 + 24 + 4 + ZenUmlLayoutStep.ParticipantEmojiWidth + 4 : groupX + 24 + 4 + 8;
			anchor = 0;
		}
		else if (p.Emoji is not null)
		{
			var groupWidth = ZenUmlLayoutStep.ParticipantEmojiWidth + 8 + (p.LabelWidth ?? 0);
			var groupX = p.X - (Math.Max(groupWidth, p.StereotypeWidth ?? 0) / 2);
			textX = groupX + ZenUmlLayoutStep.ParticipantEmojiWidth + 4;
			anchor = 0;
		}

		var stereotypeX = hasIcon && p.LabelWidth is { } labelWidth ? textX + (labelWidth / 2) : p.X;
		return new LabelPlace(textX, labelY, anchor, stereotypeX, textY - 8);
	}

	private static void Participant(SvgWriter svg, ZenUmlParticipantGeometry p)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", p.IsStarter ? "participant participant-starter" : "participant");
		svg.WriteAttribute("data-participant", p.Name);
		svg.StartElement("rect");
		svg.WriteAttribute("x", p.X - (p.Width / 2) + 1);
		svg.WriteAttribute("y", p.Y + 1);
		svg.WriteAttribute("width", p.Width - 2);
		svg.WriteAttribute("height", p.Height - 2);
		svg.WriteAttribute("rx", "3");
		svg.WriteAttribute("class", p.ColorClass is { } colorClass ? "participant-box " + colorClass : "participant-box");
		svg.EndElement();
		if (p.IsStarter)
		{
			Icon(svg, ZenUmlIcons.Get("actor")!, p.X - 14, p.Y + 8);
			svg.EndElement();
			return;
		}

		var place = ParticipantLabel(p);
		if (ZenUmlIcons.Has(p.Type) && ZenUmlIcons.Get(p.Type) is { } icon)
		{
			var textWidth = p.LabelWidth ?? 0;
			var emojiExtra = p.Emoji is not null ? ZenUmlLayoutStep.ParticipantEmojiWidth : 0;
			var groupX = p.X - ((24 + 4 + 16 + textWidth + emojiExtra) / 2);
			var tweak = string.Equals(p.Type, "boundary", StringComparison.OrdinalIgnoreCase) ? 2.75 : 0;
			Icon(svg, icon, groupX + 4, p.Y + ((p.Height - 24) / 2) + tweak);
		}

		if (p.Stereotype is { } stereotype)
		{
			Text(svg, "stereotype-label", "«" + stereotype + "»", place.StereotypeX, place.StereotypeY, "middle", "central", "#222");
		}

		Text(svg, "participant-label", p.Label, place.X, place.Y, place.Anchor == 0 ? "start" : "middle", "central");
		svg.EndElement();
	}

	private static void Icon(SvgWriter svg, ZenUmlIcon icon, double x, double y)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "participant-icon");
		svg.WriteAttribute("transform", $"translate({x}, {y}) scale({24 / Math.Max(icon.Width, icon.Height)})");
		svg.WriteAttribute("fill", "none");
		foreach (var path in icon.Paths)
		{
			svg.StartElement("path");
			svg.WriteAttribute("d", path.D);
			svg.WriteAttribute("stroke", "currentColor");
			if (path.StrokeWidth is { } strokeWidth)
			{
				svg.WriteAttribute("stroke-width", strokeWidth);
			}

			svg.EndElement();
		}

		svg.EndElement();
	}

	// message.ts.

	/// <summary>The line, label and ends <c>renderMessage</c> draws.</summary>
	internal readonly struct MessageEnds(double x1, double x2, double lineY, double labelX, double labelY)
	{
		public double X1 { get; } = x1;

		public double X2 { get; } = x2;

		public double LineY { get; } = lineY;

		public double LabelX { get; } = labelX;

		public double LabelY { get; } = labelY;
	}

	internal static MessageEnds MessageDrawing(ZenUmlMessageGeometry m)
	{
		var isLtr = m.FromX < m.ToX;
		var x1 = isLtr ? m.FromX + 1 : m.FromX;
		var x2 = isLtr ? m.ToX : m.ToX + 1;
		var direction = Math.Sign(m.ToX - m.FromX);
		return new MessageEnds(x1, x2, m.Y - 0.5, ((m.FromX + m.ToX) / 2) - (direction * 3.5) + 0.5, m.Y - 3.5);
	}

	private static void Message(SvgWriter svg, ZenUmlMessageGeometry m)
	{
		var d = MessageDrawing(m);
		svg.StartElement("g");
		svg.WriteAttribute("class", "message");
		Line(svg, "message-line", d.X1, d.LineY, d.X2, d.LineY);
		ArrowHead(svg, d.X2, d.LineY, m.IsReverse, !m.Open);
		Text(svg, "message-label", m.Label, d.LabelX, d.LabelY, "middle", null);
		Number(svg, m.Number, Math.Min(d.X1, d.X2) - 4, d.LabelY);
		svg.EndElement();
	}

	private static void ArrowHead(SvgWriter svg, double tipX, double tipY, bool pointsLeft, bool filled)
	{
		var svgX = pointsLeft ? tipX : tipX - 7;
		var svgY = tipY - 5 + 0.5;
		svg.StartElement("g");
		svg.WriteAttribute("class", filled ? "arrow-head" : "arrow-head arrow-open");
		if (pointsLeft)
		{
			svg.WriteAttribute("transform", $"translate({svgX + 7}, {svgY}) scale(-1, 1)");
		}
		else
		{
			svg.WriteAttribute("transform", $"translate({svgX}, {svgY})");
		}

		svg.StartElement("path");
		svg.WriteAttribute("d", filled ? ArrowPath + " Z" : ArrowPath);
		svg.WriteAttribute("stroke", "#000");
		svg.WriteAttribute("stroke-linecap", "round");
		svg.WriteAttribute("stroke-width", "2");
		svg.WriteAttribute("fill", filled ? "#000" : "none");
		svg.EndElement();
		svg.EndElement();
	}

	private static void SelfCall(SvgWriter svg, ZenUmlSelfCallGeometry s)
	{
		var x1 = s.X;
		svg.StartElement("g");
		svg.WriteAttribute("class", "message self-call");
		svg.StartElement("svg");
		svg.WriteAttribute("x", x1 + 1);
		svg.WriteAttribute("y", s.Y + (s.Open ? 20 : 14));
		svg.WriteAttribute("width", "30");
		svg.WriteAttribute("height", "24");
		svg.StartElement("path");
		svg.WriteAttribute("d", "M0,2 L26,2 Q28,2 28,4 L28,13 Q28,15 26,15 " + (s.Open ? "L1,15" : "L14,15"));
		svg.WriteAttribute("fill", "none");
		svg.WriteAttribute("stroke", "#000");
		svg.WriteAttribute("stroke-width", "2");
		svg.EndElement();
		svg.StartElement("g");
		svg.WriteAttribute("transform", s.Open ? "translate(0, 10)" : "translate(7, 10)");
		svg.StartElement("svg");
		svg.WriteAttribute("height", "10");
		svg.WriteAttribute("width", "7");
		svg.WriteAttribute("viewBox", "0 0 7 9");
		svg.StartElement("g");
		svg.WriteAttribute("transform", "scale(-1, 1) translate(-7, 0)");
		svg.StartElement("path");
		svg.WriteAttribute("d", s.Open ? ArrowPath : ArrowPath + " Z");
		svg.WriteAttribute("stroke", "#000");
		svg.WriteAttribute("stroke-linecap", "round");
		svg.WriteAttribute("fill", s.Open ? "none" : "#000");
		svg.WriteAttribute("stroke-width", "2");
		svg.EndElement();
		svg.EndElement();
		svg.EndElement();
		svg.EndElement();
		svg.EndElement();
		Text(svg, "message-label", s.Label.Trim(), x1 + 6, s.Y + (s.Open ? 15 : 12), "start", null);
		Number(svg, s.Number, x1 - 3, s.Y + 12);
		svg.EndElement();
	}

	// creation.ts.

	/// <summary>The ends and label <c>renderCreation</c> draws: the arrow stops at the edge of the new participant's box.</summary>
	internal readonly struct CreationEnds(double fromX, double toX, bool isRtl, double labelX, double labelY)
	{
		public double FromX { get; } = fromX;

		public double ToX { get; } = toX;

		public bool IsRtl { get; } = isRtl;

		public double LabelX { get; } = labelX;

		public double LabelY { get; } = labelY;
	}

	internal static CreationEnds CreationDrawing(ZenUmlCreationGeometry c)
	{
		var m = c.Message;
		var p = c.Participant;
		var isRtl = m.ToX < m.FromX;
		var toX = isRtl ? p.X + (p.Width / 2) : p.X - (p.Width / 2);
		var fromX = isRtl ? m.FromX : m.FromX + 1;
		return new CreationEnds(fromX, toX, isRtl, fromX + ((toX - fromX) / 2) + (isRtl ? 3.5 : -3), m.Y - 3);
	}

	/// <summary>The spans of a creation's label, each with its <c>dx</c>: <c>«</c>, the parameters 4px on, and <c>»</c> 4px on.</summary>
	internal static List<(string Text, double Dx)> CreationLabel(string label)
	{
		if (label.Length > 2 && label[0] == '«' && label[^1] == '»' && label[1..^1] is var inner && inner != "create")
		{
			return [("«", 0), (inner, 4), ("»", 4)];
		}

		return [(label, 0)];
	}

	private static void Creation(SvgWriter svg, ZenUmlCreationGeometry c)
	{
		var d = CreationDrawing(c);
		var y = c.Message.Y;
		svg.StartElement("g");
		svg.WriteAttribute("class", "creation");
		Line(svg, "message-line", d.FromX, y, d.ToX, y, "6,4");
		var arrowX = d.ToX + ((d.IsRtl ? 1 : -1) * 5.15);
		Polyline(svg, "arrow-head arrow-open", arrowX, y - 3.25, d.ToX, y, y + 3.25);
		svg.StartElement("text");
		svg.WriteAttribute("x", d.LabelX);
		svg.WriteAttribute("y", d.LabelY);
		svg.WriteAttribute("text-anchor", "middle");
		svg.WriteAttribute("class", "message-label");
		foreach (var (text, dx) in CreationLabel(c.Message.Label))
		{
			svg.StartElement("tspan");
			if (dx != 0)
			{
				svg.WriteAttribute("dx", dx);
			}

			svg.WriteText(text);
			svg.EndElement();
		}

		svg.EndElement();
		Number(svg, c.Message.Number, Math.Min(d.FromX, d.ToX) - 4, d.LabelY);
		svg.EndElement();
	}

	private static void Polyline(SvgWriter svg, string cls, double x1, double y1, double tipX, double tipY, double y2)
	{
		svg.StartElement("polyline");
		svg.WriteAttribute("points", $"{x1},{y1} {tipX},{tipY} {x1},{y2}");
		svg.WriteAttribute("fill", "none");
		svg.WriteAttribute("stroke-linecap", "round");
		svg.WriteAttribute("class", cls);
		svg.EndElement();
	}

	// return.ts.

	/// <summary>The line, label and arrow of <c>renderReturn</c>: the line sits on a whole pixel and the label 3px above it.</summary>
	internal readonly struct ReturnEnds(double lineY, double labelX, double labelY, double arrowX)
	{
		public double LineY { get; } = lineY;

		public double LabelX { get; } = labelX;

		public double LabelY { get; } = labelY;

		public double ArrowX { get; } = arrowX;
	}

	internal static ReturnEnds ReturnDrawing(ZenUmlReturnGeometry r)
	{
		var lineY = Math.Floor(r.Y);
		var labelX = Math.Min(r.FromX, r.ToX) + (Math.Abs(r.ToX - r.FromX) / 2) + (r.IsReverse ? 3.5 : -3.5);
		return new ReturnEnds(lineY, labelX, lineY - 3, r.ToX - ((r.IsReverse ? -1 : 1) * 5.15));
	}

	private static void Return(SvgWriter svg, ZenUmlReturnGeometry r)
	{
		svg.StartElement("g");
		if (r.IsSelf)
		{
			svg.WriteAttribute("class", "return return-self");
			var iconX = r.FromX + 4;
			svg.StartElement("g");
			svg.WriteAttribute("transform", $"translate({iconX},{r.Y - 12}) scale({12.0 / 512})");
			foreach (var d in ZenUmlIcons.SelfReturn)
			{
				svg.StartElement("path");
				svg.WriteAttribute("d", d);
				svg.WriteAttribute("class", "return-icon");
				svg.EndElement();
			}

			svg.EndElement();
			Text(svg, "return-label", r.Label, iconX + 16, r.Y - 1, "start", null);
			svg.EndElement();
			return;
		}

		svg.WriteAttribute("class", "return");
		var e = ReturnDrawing(r);
		Line(svg, "return-line", r.FromX, e.LineY, r.ToX, e.LineY);
		Polyline(svg, "return-arrow", e.ArrowX, e.LineY - 3.25, r.ToX, e.LineY, e.LineY + 3.25);
		Text(svg, "return-label", r.Label, e.LabelX, e.LabelY, "middle", null);
		Number(svg, r.Number, Math.Min(r.FromX, r.ToX) - 4, e.LabelY);
		svg.EndElement();
	}

	// fragment.ts.

	internal static string KindLabel(string kind) =>
		kind switch
		{
			"alt" => "Alt",
			"loop" => "Loop",
			"opt" => "Opt",
			"par" => "Par",
			"critical" => "Critical",
			"section" => "Section",
			"tcf" => "Try",
			"ref" => "Ref",
			_ => kind.Length > 0 ? char.ToUpperInvariant(kind[0]) + kind[1..] : kind,
		};

	private static void Fragment(SvgWriter svg, ZenUmlFragmentGeometry f)
	{
		svg.StartElement("g");
		svg.WriteAttribute("class", "fragment fragment-" + f.Kind);
		Rect(svg, "fragment-border", f.X + 0.5, f.Y + 0.5, f.Width - 1, f.Height - 1, rx: 4);
		var headerX = f.X + 1;
		Rect(svg, "fragment-header", headerX, f.HeaderY, f.Width - 2, FragmentHeaderHeight);
		ZenUmlIcons.WriteFragmentIcon(svg, f.Kind, headerX + 4, f.HeaderY);
		Text(svg, "fragment-label", KindLabel(f.Kind), headerX + 26, f.HeaderY + (FragmentHeaderHeight / 2) - 0.5, null, "central");
		Number(svg, f.Number, f.X - 3, f.HeaderY + (FragmentHeaderHeight / 2) - 4.5, "central");
		if (f.Label.Length > 0)
		{
			Bracketed(svg, headerX, f.HeaderY + FragmentHeaderHeight + 15, f.Label, f.LabelWidth, "fragment-condition");
		}

		for (var i = 1; i < f.Sections.Count; i++)
		{
			var section = f.Sections[i];
			var lineY = section.Y;
			Line(svg, "fragment-separator", f.X + 1 + section.ContentInsetLeft, lineY + 0.5, f.X + f.Width - 1, lineY + 0.5);
			if (section.Label.Length == 0)
			{
				continue;
			}

			var labelY = lineY + 16;
			if (section.InnerLabel is { } inner && section.Label != "[else]")
			{
				Bracketed(svg, f.X + 1, labelY, inner, section.InnerLabelWidth, "fragment-section-label");
				continue;
			}

			if (section.Keyword is { } keyword)
			{
				var keywordWidth = section.KeywordWidth ?? keyword.Length * 7;
				var detail = section.Detail ?? "";
				var keywordX = f.X + 5;
				svg.StartElement("g");
				svg.WriteAttribute("opacity", "0.65");
				Rect(svg, null, keywordX - TextPadX, lineY + 1, keywordWidth + (section.DetailWidth ?? detail.Length * 7) + (TextPadX * 4), 20, fill: "#fff");
				Text(svg, "fragment-section-label", keyword, keywordX, labelY, null, null, "#222");
				Text(svg, "fragment-section-label", detail, keywordX + keywordWidth + (TextPadX * 2), labelY, null, null, "#222");
				svg.EndElement();
				continue;
			}

			if (section.Label == "[else]")
			{
				Text(svg, "fragment-section-label", section.Label, f.X + 5, labelY, null, null);
				continue;
			}

			svg.StartElement("g");
			svg.WriteAttribute("opacity", "0.65");
			Rect(svg, null, f.X + 5 - TextPadX, lineY + 1, (section.LabelWidth ?? section.Label.Length * 7) + (TextPadX * 2), 20, fill: "#fff");
			Text(svg, "fragment-section-label", section.Label, f.X + 5, labelY, null, null);
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void Bracketed(SvgWriter svg, double x, double y, string inner, double? innerWidth, string cls)
	{
		var innerX = x + BracketWidth + TextPadX;
		svg.StartElement("g");
		Text(svg, cls, "[", x, y, null, null);
		Text(svg, cls, inner, innerX, y, null, null, opacity: 0.65);
		Text(svg, cls, "]", innerX + (innerWidth ?? inner.Length * 7) + TextPadX, y, null, null);
		svg.EndElement();
	}

	// divider.ts and comment.ts.

	private static void Divider(SvgWriter svg, ZenUmlDividerGeometry d)
	{
		const double PadX = 8;
		const double BoxHeight = 28;
		var centerX = d.Width / 2;
		var totalWidth = d.LabelWidth + (PadX * 2) + 2;
		var innerWidth = totalWidth - 1;
		var boxX = centerX - (innerWidth / 2);
		svg.StartElement("g");
		svg.WriteAttribute("class", "divider");
		Line(svg, "divider-line", 0, d.Y, boxX - 0.5, d.Y);
		Line(svg, "divider-line", boxX + innerWidth + 0.5, d.Y, d.Width, d.Y);
		Rect(svg, "divider-bg", boxX, d.Y - ((BoxHeight - 1) / 2), innerWidth, BoxHeight - 1, rx: 2);
		Text(svg, "divider-label", d.Label, centerX, d.Y, "middle", "central");
		svg.EndElement();
	}

	private static void Comment(SvgWriter svg, ZenUmlCommentGeometry c)
	{
		svg.StartElement("text");
		svg.WriteAttribute("class", "comment-text");
		for (var i = 0; i < c.Lines.Count; i++)
		{
			svg.StartElement("tspan");
			svg.WriteAttribute("x", c.X);
			if (i == 0)
			{
				svg.WriteAttribute("y", c.Y);
			}
			else
			{
				svg.WriteAttribute("dy", "20");
			}

			svg.WriteText(c.Lines[i].Length > 0 ? c.Lines[i] : " ");
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static bool DrawsAny(MessageDrawing messages, int sent)
	{
		for (var i = 0; i < sent; i++)
		{
			if (messages.DrawsTokens(ZenUmlAnimation.MessageId(i)))
			{
				return true;
			}
		}

		return false;
	}
}
