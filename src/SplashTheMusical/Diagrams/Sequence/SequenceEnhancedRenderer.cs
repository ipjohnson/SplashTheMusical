using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>Draws a <see cref="SequenceEnhancedDrawing"/>, from the groups at the back to the messages at the front.</summary>
/// <remarks>
/// Every colour is an attribute, and no class is one that the rules of <see cref="SequenceStyles"/> name. They have a rule
/// for every <c>line</c> element too, so each line here is a path, and an arrowhead is a path at the line's end.
/// </remarks>
internal static class SequenceEnhancedRenderer
{
	private const double HeadLength = 8;
	private const double HeadHalf = 4.5;
	private const double CrossHalf = 4;
	private const double LoopRadius = 5;

	public static void Render(SequenceEnhancedDrawing drawing, SvgWriter svg, string svgId, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		var colors = drawing.Colors;
		var texts = new Texts(fontFamily, measurer);
		if (drawing.Sheen is { } sheen)
		{
			FlowchartEffects.WriteSheenGradient(svg, svgId, sheen);
		}

		if (drawing.Panels.Count > 0)
		{
			Start(svg, "stm-seq-groups");
			foreach (var panel in drawing.Panels)
			{
				Box(svg, panel.Box, drawing.CornerRadius, panel.Fill, null, "stm-seq-group");
				texts.Write(svg, panel.Title);
			}

			svg.EndElement();
		}

		if (drawing.Bands.Count > 0)
		{
			Start(svg, "stm-seq-phases");
			foreach (var band in drawing.Bands)
			{
				Box(svg, band.Box, drawing.CornerRadius, colors.BandTint, null, "stm-seq-phase", SequenceEnhancedLayoutStep.BandTint);
				foreach (var label in band.Labels)
				{
					texts.Write(svg, label);
				}
			}

			svg.EndElement();
		}

		if (drawing.Frames.Count > 0)
		{
			Start(svg, "stm-seq-areas");
			foreach (var frame in drawing.Frames)
			{
				checkpoint.Check();
				Areas(svg, frame, drawing.CornerRadius, colors.BranchTint);
			}

			svg.EndElement();
		}

		Start(svg, "stm-seq-lifelines");
		foreach (var line in drawing.Lifelines)
		{
			Stroke(svg, $"M{Round(line.X)},{Round(line.Top)}L{Round(line.X)},{Round(line.Bottom)}", colors.Lifeline, 1, "stm-seq-lifeline", null);
		}

		foreach (var end in drawing.LifeEnds)
		{
			Cross(svg, end.X, end.Y, SequenceEnhancedLayoutStep.LifeEndRadius, colors.Line, "stm-seq-life-end");
		}

		svg.EndElement();
		if (drawing.Bars.Count > 0)
		{
			Start(svg, "stm-seq-activations");
			foreach (var bar in drawing.Bars)
			{
				checkpoint.Check();
				Box(svg, bar.Box, 2, colors.BarFill, colors.BarOutline, "stm-seq-activation");
			}

			svg.EndElement();
		}

		if (drawing.Waits.Count > 0)
		{
			Start(svg, "stm-seq-waits");
			foreach (var wait in drawing.Waits)
			{
				var box = wait.Box;
				Box(svg, box, 2, colors.Wait.Fill, colors.Wait.Outline, "stm-seq-wait");
				ToneDrawing.WriteHatch(svg, colors.Wait, Round(box.X + 0.5), Round(box.Y + 0.5), Round(box.Width - 1), Round(box.Height - 1), 1.5);
				texts.Write(svg, wait.Text);
			}

			svg.EndElement();
		}

		if (drawing.Frames.Count > 0)
		{
			Start(svg, "stm-seq-blocks");
			foreach (var frame in drawing.Frames)
			{
				checkpoint.Check();
				Frame(svg, frame, drawing, texts);
			}

			svg.EndElement();
		}

		Start(svg, "stm-seq-cards");
		foreach (var card in drawing.Cards)
		{
			checkpoint.Check();
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, card.Repeated ? "stm-seq-participant stm-seq-repeated" : "stm-seq-participant");
			if (!card.Repeated)
			{
				svg.WriteAttribute("data-et", "participant");
				svg.WriteAttribute("data-type", card.Type);
				svg.WriteAttribute(SvgName.DataId, card.Actor);
			}

			Card(svg, drawing, card.Box, colors.CardFill, colors.CardOutline, 1, "stm-seq-card", svgId);
			if (card.Sign is { } sign)
			{
				SequenceKinds.Write(svg, card.Type, Round(sign.X), Round(sign.Y), colors.CardOutline, colors.CardFill);
			}

			foreach (var label in card.Labels)
			{
				texts.Write(svg, label);
			}

			svg.EndElement();
		}

		svg.EndElement();
		if (drawing.Notes.Count > 0)
		{
			Start(svg, "stm-seq-notes");
			foreach (var note in drawing.Notes)
			{
				checkpoint.Check();
				svg.StartElement(SvgName.G);
				svg.WriteAttribute("data-et", "note");
				svg.WriteAttribute(SvgName.DataId, $"i{note.Id}");
				Card(svg, drawing, note.Box, colors.NoteFill, colors.NoteOutline, 0.6, "stm-seq-note", svgId);
				texts.Write(svg, note.Text);
				svg.EndElement();
			}

			svg.EndElement();
		}

		Start(svg, "stm-seq-messages");
		foreach (var message in drawing.Messages)
		{
			checkpoint.Check();
			Message(svg, message, colors, texts);
		}

		svg.EndElement();
		if (drawing.Sides.Count > 0)
		{
			Start(svg, "stm-seq-sides");
			foreach (var label in drawing.Sides)
			{
				texts.Write(svg, label);
			}

			svg.EndElement();
		}

		foreach (var (number, x, y) in drawing.Marks)
		{
			NumberedMark.Write(svg, colors.Tones, number, x, y, fontFamily, measurer);
		}

		drawing.Frame.Write(svg);
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Start(SvgWriter svg, string @class)
	{
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, @class);
	}

	/// <summary>A box with the look's shadow under it and its sheen over it.</summary>
	private static void Card(SvgWriter svg, SequenceEnhancedDrawing drawing, SequenceRect box, string fill, string outline, double shade, string @class, string svgId)
	{
		var radius = drawing.CornerRadius;
		if (drawing.Shadow is { } shadow)
		{
			var under = shadow with { Opacity = shadow.Opacity * shade };
			FlowchartEffects.WriteRectShadow(svg, Round(box.X), Round(box.Y), Round(box.Width), Round(box.Height), radius, under);
		}

		Box(svg, box, radius, fill, outline, @class);
		if (drawing.Sheen is not null)
		{
			FlowchartEffects.WriteRectSheen(svg, Round(box.X), Round(box.Y), Round(box.Width), Round(box.Height), radius, svgId);
		}
	}

	private static void Box(SvgWriter svg, SequenceRect box, double radius, string fill, string? outline, string @class, double opacity = 1)
	{
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.X, Round(box.X));
		svg.WriteAttribute(SvgName.Y, Round(box.Y));
		svg.WriteAttribute(SvgName.Width, Round(box.Width));
		svg.WriteAttribute(SvgName.Height, Round(box.Height));
		if (radius > 0)
		{
			svg.WriteAttribute("rx", radius);
			svg.WriteAttribute("ry", radius);
		}

		svg.WriteAttribute(SvgName.Fill, fill);
		if (opacity < 1)
		{
			svg.WriteAttribute("fill-opacity", opacity);
		}

		if (outline is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, outline);
			svg.WriteAttribute(SvgName.StrokeWidth, 1);
		}

		svg.EndElement();
	}

	/// <summary>The colour of a <c>rect</c>, and the tints of a block's branches, which stand behind the lifelines.</summary>
	private static void Areas(SvgWriter svg, SequenceFrame frame, double radius, string tint)
	{
		if (frame.Fill is { } fill)
		{
			Box(svg, frame.Box, radius, fill, null, "stm-seq-rect");
		}

		for (var i = 0; i < frame.Branches.Count; i++)
		{
			if (frame.Branches[i].Tinted)
			{
				var last = i == frame.Branches.Count - 1 ? radius : 0;
				Rounded(svg, frame.Branches[i].Box, 0, last, last, tint, null, "stm-seq-branch", SequenceEnhancedLayoutStep.BranchTint);
			}
		}
	}

	/// <summary>The sides of a block, the lines between its branches and their tabs, over the lifelines and the activations.</summary>
	private static void Frame(SvgWriter svg, SequenceFrame frame, SequenceEnhancedDrawing drawing, Texts texts)
	{
		if (frame.Branches.Count == 0)
		{
			return;
		}

		var (colors, radius) = (drawing.Colors, drawing.CornerRadius);
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-seq-block");
		svg.WriteAttribute("data-et", "control-structure");
		svg.WriteAttribute(SvgName.DataId, $"i{frame.Id}");
		Box(svg, frame.Box, radius, "none", colors.FrameOutline, "stm-seq-frame");
		for (var i = 0; i < frame.Branches.Count; i++)
		{
			var branch = frame.Branches[i];
			if (i > 0)
			{
				Stroke(svg, $"M{Round(branch.Box.X)},{Round(branch.Box.Y)}L{Round(branch.Box.Right)},{Round(branch.Box.Y)}", colors.FrameOutline, 1, "stm-seq-divider", "5 3");
			}

			Rounded(svg, branch.Tab, i == 0 ? radius : 0, radius, 0, colors.TabFill, colors.FrameOutline, "stm-seq-tab");
			texts.Write(svg, branch.Word);
			texts.Write(svg, branch.Title);
		}

		svg.EndElement();
	}

	/// <summary>A box with a radius for each corner except the upper right one.</summary>
	private static void Rounded(SvgWriter svg, SequenceRect box, double upperLeft, double lowerRight, double lowerLeft, string fill, string? outline, string @class, double opacity = 1)
	{
		var (left, top, right, bottom) = (box.X, box.Y, box.Right, box.Bottom);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(
			SvgName.D,
			$"M{Round(left + upperLeft)},{Round(top)}L{Round(right)},{Round(top)}L{Round(right)},{Round(bottom - lowerRight)}Q{Round(right)},{Round(bottom)},{Round(right - lowerRight)},{Round(bottom)}L{Round(left + lowerLeft)},{Round(bottom)}Q{Round(left)},{Round(bottom)},{Round(left)},{Round(bottom - lowerLeft)}L{Round(left)},{Round(top + upperLeft)}Q{Round(left)},{Round(top)},{Round(left + upperLeft)},{Round(top)}Z");
		svg.WriteAttribute(SvgName.Fill, fill);
		if (opacity < 1)
		{
			svg.WriteAttribute("fill-opacity", opacity);
		}

		if (outline is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, outline);
			svg.WriteAttribute(SvgName.StrokeWidth, 1);
		}

		svg.EndElement();
	}

	private static void Message(SvgWriter svg, SequenceArrowRow message, SequenceColors colors, Texts texts)
	{
		var type = (SequenceArrow)message.Message.Type;
		var (from, to) = Heads(type);

		// A message to its own sender leaves to the right and comes back from there.
		var leaves = message.LoopX is not null || message.X2 > message.X1 ? 1 : -1;
		var arrives = message.LoopX is not null ? -1 : leaves;
		var x1 = message.X1 + (leaves * Inset(from));
		var x2 = message.X2 - (arrives * Inset(to));
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-seq-message");
		svg.WriteAttribute("data-et", "message");
		svg.WriteAttribute(SvgName.DataId, $"i{message.Message.Id}");
		svg.WriteAttribute("data-from", message.Message.From!);
		svg.WriteAttribute("data-to", message.Message.To!);
		var dash = SequenceRenderer.IsDotted(type) ? "4 3" : null;
		const string Line = "stm-seq-line";
		if (message.LoopX is { } loop)
		{
			Stroke(
				svg,
				$"M{Round(x1)},{Round(message.Y1)}L{Round(loop - LoopRadius)},{Round(message.Y1)}Q{Round(loop)},{Round(message.Y1)},{Round(loop)},{Round(message.Y1 + LoopRadius)}L{Round(loop)},{Round(message.Y2 - LoopRadius)}Q{Round(loop)},{Round(message.Y2)},{Round(loop - LoopRadius)},{Round(message.Y2)}L{Round(x2)},{Round(message.Y2)}",
				message.Color,
				1.5,
				Line,
				dash);
		}
		else
		{
			Stroke(svg, $"M{Round(x1)},{Round(message.Y1)}L{Round(x2)},{Round(message.Y2)}", message.Color, 1.5, Line, dash);
		}

		WriteHead(svg, from, message.X1, message.Y1, -leaves, message.Color);
		WriteHead(svg, to, message.X2, message.Y2, arrives, message.Color);
		foreach (var (x, y) in message.Circles)
		{
			svg.StartElement("circle");
			svg.WriteAttribute(SvgName.Class, "stm-seq-central");
			svg.WriteAttribute("cx", Round(x));
			svg.WriteAttribute("cy", Round(y));
			svg.WriteAttribute("r", SequenceEnhancedLayoutStep.CircleRadius - 0.5);
			svg.WriteAttribute(SvgName.Fill, colors.Background);
			svg.WriteAttribute(SvgName.Stroke, message.Color);
			svg.WriteAttribute(SvgName.StrokeWidth, 1.5);
			svg.EndElement();
		}

		if (message.Number is { } number)
		{
			Box(svg, message.NumberBox, SequenceEnhancedLayoutStep.NumberHeight / 2, "none", message.Color, "stm-seq-pill");
			texts.Write(svg, number);
		}

		foreach (var (paint, x, y) in message.Signs)
		{
			ToneDrawing.WriteSign(svg, paint, Round(x), Round(y), SequenceEnhancedLayoutStep.SignRadius);
		}

		texts.Write(svg, message.Text);
		svg.EndElement();
	}

	/// <summary>An end of a message's line. A half head stands above the line or under it.</summary>
	private enum Head
	{
		None,
		Filled,
		Open,
		Cross,
		FilledAbove,
		FilledUnder,
		OpenAbove,
		OpenUnder,
	}

	/// <summary>The ends of an arrow, at the sender and at the receiver. A half head is on the side its name says in both directions.</summary>
	private static (Head From, Head To) Heads(SequenceArrow type) => type switch
	{
		SequenceArrow.Solid or SequenceArrow.Dotted => (Head.None, Head.Filled),
		SequenceArrow.BidirectionalSolid or SequenceArrow.BidirectionalDotted => (Head.Filled, Head.Filled),
		SequenceArrow.SolidPoint or SequenceArrow.DottedPoint => (Head.None, Head.Open),
		SequenceArrow.SolidCross or SequenceArrow.DottedCross => (Head.None, Head.Cross),
		SequenceArrow.SolidTop or SequenceArrow.SolidTopDotted => (Head.None, Head.FilledAbove),
		SequenceArrow.SolidBottom or SequenceArrow.SolidBottomDotted => (Head.None, Head.FilledUnder),
		SequenceArrow.StickTop or SequenceArrow.StickTopDotted => (Head.None, Head.OpenAbove),
		SequenceArrow.StickBottom or SequenceArrow.StickBottomDotted => (Head.None, Head.OpenUnder),
		SequenceArrow.SolidArrowTopReverse or SequenceArrow.SolidArrowTopReverseDotted => (Head.FilledAbove, Head.None),
		SequenceArrow.SolidArrowBottomReverse or SequenceArrow.SolidArrowBottomReverseDotted => (Head.FilledUnder, Head.None),
		SequenceArrow.StickArrowTopReverse or SequenceArrow.StickArrowTopReverseDotted => (Head.OpenAbove, Head.None),
		SequenceArrow.StickArrowBottomReverse or SequenceArrow.StickArrowBottomReverseDotted => (Head.OpenUnder, Head.None),
		_ => (Head.None, Head.None),
	};

	/// <summary>How far before its end a line stops, so it does not show at the tip.</summary>
	private static double Inset(Head head) => head switch
	{
		Head.Filled => HeadLength - 1,
		Head.Cross => CrossHalf + 2,
		Head.None => 0,
		_ => 1,
	};

	/// <param name="direction">1 for a head that points right, and -1 for one that points left.</param>
	private static void WriteHead(SvgWriter svg, Head head, double x, double y, int direction, string color)
	{
		var back = x - (direction * HeadLength);
		const string Class = "stm-seq-head";
		switch (head)
		{
			case Head.Filled:
				Fill(svg, $"M{Round(x)},{Round(y)}L{Round(back)},{Round(y - HeadHalf)}L{Round(back)},{Round(y + HeadHalf)}Z", color);
				break;
			case Head.FilledAbove:
				Fill(svg, $"M{Round(x)},{Round(y + 0.75)}L{Round(back)},{Round(y - HeadHalf - 1)}L{Round(back)},{Round(y + 0.75)}Z", color);
				break;
			case Head.FilledUnder:
				Fill(svg, $"M{Round(x)},{Round(y - 0.75)}L{Round(back)},{Round(y + HeadHalf + 1)}L{Round(back)},{Round(y - 0.75)}Z", color);
				break;
			case Head.Open:
				Stroke(svg, $"M{Round(back)},{Round(y - HeadHalf)}L{Round(x - direction)},{Round(y)}L{Round(back)},{Round(y + HeadHalf)}", color, 1.5, Class, null);
				break;
			case Head.OpenAbove:
				Stroke(svg, $"M{Round(back)},{Round(y - HeadHalf - 1)}L{Round(x - direction)},{Round(y)}", color, 1.5, Class, null);
				break;
			case Head.OpenUnder:
				Stroke(svg, $"M{Round(back)},{Round(y + HeadHalf + 1)}L{Round(x - direction)},{Round(y)}", color, 1.5, Class, null);
				break;
			case Head.Cross:
				Cross(svg, x - (direction * (CrossHalf + 2)), y, CrossHalf, color, Class);
				break;
			default:
				break;
		}
	}

	private static void Cross(SvgWriter svg, double x, double y, double half, string color, string @class) =>
		Stroke(svg, $"M{Round(x - half)},{Round(y - half)}L{Round(x + half)},{Round(y + half)}M{Round(x + half)},{Round(y - half)}L{Round(x - half)},{Round(y + half)}", color, 1.75, @class, null);

	private static void Stroke(SvgWriter svg, [System.Runtime.CompilerServices.InterpolatedStringHandlerArgument("svg")] ref SvgValueHandler d, string color, double width, string @class, string? dash)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.D, d.Text);
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute(SvgName.StrokeWidth, width);
		if (dash is not null)
		{
			svg.WriteAttribute(SvgName.StrokeDashArray, dash);
		}

		svg.EndElement();
	}

	private static void Fill(SvgWriter svg, [System.Runtime.CompilerServices.InterpolatedStringHandlerArgument("svg")] ref SvgValueHandler d, string color)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-seq-head");
		svg.WriteAttribute(SvgName.D, d.Text);
		svg.WriteAttribute(SvgName.Fill, color);
		svg.EndElement();
	}

	private static string ClassOf(SequenceLabelKind kind) => kind switch
	{
		SequenceLabelKind.Group => "stm-seq-group-title",
		SequenceLabelKind.Name => "stm-seq-name",
		SequenceLabelKind.Kind => "stm-seq-kind",
		SequenceLabelKind.Links => "stm-seq-links",
		SequenceLabelKind.Number => "stm-seq-number",
		SequenceLabelKind.Note => "stm-seq-note-text",
		SequenceLabelKind.Block => "stm-seq-block-word",
		SequenceLabelKind.BlockTitle => "stm-seq-block-title",
		SequenceLabelKind.About => "stm-seq-about",
		SequenceLabelKind.Phase => "stm-seq-phase-name",
		SequenceLabelKind.PhaseTime or SequenceLabelKind.LongestPhaseTime => "stm-seq-phase-time",
		SequenceLabelKind.Time or SequenceLabelKind.LongestTime => "stm-seq-time",
		SequenceLabelKind.TimeWord => "stm-seq-time-word",
		SequenceLabelKind.Wait => "stm-seq-wait-text",
		SequenceLabelKind.RemarkHeading => "stm-seq-remark-heading",
		SequenceLabelKind.Remark => "stm-seq-remark",
		_ => "stm-seq-text",
	};

	/// <summary>Writes the labels in the font of the render.</summary>
	private readonly struct Texts(string fontFamily, ITextMeasurer measurer)
	{
		public void Write(SvgWriter svg, SequenceLabel? label)
		{
			if (label is null)
			{
				return;
			}

			var font = SequenceEnhancedLayoutStep.Font(label.Kind, fontFamily);
			svg.StartElement(SvgName.TextElement);
			svg.WriteAttribute(SvgName.Class, ClassOf(label.Kind));
			svg.WriteAttribute("font-family", fontFamily);
			svg.WriteAttribute(SvgName.FontSize, font.Size);
			if (font.Weight != 400)
			{
				svg.WriteAttribute("font-weight", font.Weight);
			}

			if (label.Anchor >= 0)
			{
				svg.WriteAttribute(SvgName.TextAnchor, label.Anchor == 0 ? "middle" : "end");
			}

			svg.WriteAttribute(SvgName.Fill, label.Color);
			var metrics = measurer.Measure("x", font);
			var baseline = label.Middle + ((metrics.Ascent - metrics.Descent) / 2);
			if (label.Lines.Count == 1)
			{
				svg.WriteAttribute(SvgName.X, Round(label.X));
				svg.WriteAttribute(SvgName.Y, Round(baseline));
				svg.WriteText(label.Lines[0]);
				svg.EndElement();
				return;
			}

			for (var i = 0; i < label.Lines.Count; i++)
			{
				svg.StartElement(SvgName.Tspan);
				svg.WriteAttribute(SvgName.X, Round(label.X));
				svg.WriteAttribute(SvgName.Y, Round(baseline + (i * SequenceEnhancedLayoutStep.LineHeight(label.Kind))));
				svg.WriteText(label.Lines[i]);
				svg.EndElement();
			}

			svg.EndElement();
		}
	}
}
