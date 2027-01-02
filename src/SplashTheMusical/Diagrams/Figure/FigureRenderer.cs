using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>Draws a <see cref="FigureLayout"/>, from the bands behind the blocks to the texts of the edges and the frame.</summary>
internal static class FigureRenderer
{
	private const double PathLine = 2.5;
	private const double EdgeLine = 1.5;

	/// <summary>The line of a track between two stages that it has, and past one that it does not have.</summary>
	private const double TrackLine = 4;
	public const double PassingLine = 1;
	private const double TrackArrow = 13;
	private const double PathArrow = 11;
	private const double EdgeArrow = 9;
	private const double DotRadius = 3;
	private const double ChipRadius = 4;

	/// <summary>The line of a stub.</summary>
	private const string StubDash = "3 3";

	public static void Render(FigureLayout layout, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(fontFamily);
		ArgumentNullException.ThrowIfNull(measurer);
		new Drawing(layout, svg, fontFamily, measurer, checkpoint).Write();
	}

	private sealed class Drawing(FigureLayout layout, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		private readonly FigurePlaces _places = layout.Places;
		private readonly DiagramTones _tones = layout.Tones;
		private readonly FigureColors _colors = layout.Colors;

		public void Write()
		{
			Start("stm-figure");
			svg.WriteAttribute(SvgName.Transform, $"translate({layout.Left}, {layout.Top})");
			if (_places.Tracks is { } tracks)
			{
				Across(tracks);
			}
			else
			{
				Box(layout.Band, 12, _colors.Band, null, 0, "stm-figure-band");
			}

			if (layout.Panel is { } panel)
			{
				Box(panel, 6, _colors.Band, null, 0, "stm-figure-panel");
			}

			Lines();
			Start("stm-figure-blocks");
			foreach (var blocks in new[] { _places.Row, _places.Path, _places.Left, _places.Right, _places.Tracks?.Stations ?? [] })
			{
				foreach (var block in blocks)
				{
					checkpoint.Check();
					Block(block);
				}
			}

			svg.EndElement();
			Texts();
			svg.EndElement();
			layout.Frame.Write(svg);
		}

		private static double Round(double value) => FrameLayout.Round(value);

		private void Start(string @class)
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, @class);
		}

		/// <summary>Draws what stands behind the tracks: the panels over them, the bands of the stages and the lines between rows.</summary>
		private void Across(FigureTrackPlaces tracks)
		{
			foreach (var header in tracks.Headers)
			{
				Box(header, 8, _colors.Band, null, 0, "stm-figure-track");
			}

			foreach (var band in tracks.Bands)
			{
				Box(band, 8, _colors.Band, null, 0, "stm-figure-stages");
			}

			foreach (var rule in tracks.Rules)
			{
				Line(rule, _colors.Rule, 1, 0, null, "stm-figure-rule");
			}
		}

		private void Lines()
		{
			Start("stm-figure-lines");
			foreach (var line in _places.Tracks?.Lines ?? [])
			{
				Line(line.Stroke, _colors.Line, line.Passes ? PassingLine : TrackLine, line.Passes ? EdgeArrow : TrackArrow, null, line.Passes ? "stm-figure-passing" : "stm-figure-track-line");
			}

			foreach (var way in _places.Tracks?.Ways ?? [])
			{
				Line(way, _colors.Line, EdgeLine, EdgeArrow, null, "stm-figure-beside");
			}

			foreach (var line in _places.RowLines)
			{
				Line(line, _colors.Line, EdgeLine, EdgeArrow, null, "stm-figure-row-line");
			}

			foreach (var route in _places.Routes)
			{
				checkpoint.Check();
				var paint = PaintOf(route.Edge);
				foreach (var line in route.Lines)
				{
					Line(line, paint.Line, EdgeLine, EdgeArrow, route.IsDashed ? StubDash : paint.Dash, "stm-figure-edge");
				}

				foreach (var dot in route.Dots)
				{
					svg.StartElement("circle");
					svg.WriteAttribute("cx", Round(dot.X));
					svg.WriteAttribute("cy", Round(dot.Y));
					svg.WriteAttribute("r", DotRadius);
					svg.WriteAttribute(SvgName.Fill, paint.Line);
					svg.EndElement();
				}
			}

			foreach (var stub in _places.Stubs)
			{
				if (stub.Y1 != stub.Y2)
				{
					var line = new FigureStroke([new FigurePoint(stub.X, stub.Y1), new FigurePoint(stub.X, stub.Y2)], hasArrowAtStart: false, hasArrowAtEnd: true);
					Line(line, PaintOf(stub.Sentences[0].Edge).Line, EdgeLine, EdgeArrow, StubDash, "stm-figure-stub");
				}
			}

			foreach (var hop in _places.Hops)
			{
				var (from, to) = (new FigurePoint(hop.X1, hop.Y1), new FigurePoint(hop.X2, hop.Y2));
				if (hop.Diamond is { } diamond)
				{
					var turned = _places.Direction == FigureDirection.Right;
					Hop(from, turned ? new FigurePoint(diamond.X, hop.Y1) : new FigurePoint(hop.X1, diamond.Y));
					Hop(turned ? new FigurePoint(diamond.Right, hop.Y1) : new FigurePoint(hop.X1, diamond.Bottom), to);
					Diamond.Write(svg, diamond.MiddleX, diamond.MiddleY, diamond.Width / 2, _colors[DiagramTone.Plain].Fill, _colors[DiagramTone.Plain].Outline, 1.5, null, "stm-figure-point");
				}
				else
				{
					Hop(from, to);
				}
			}

			svg.EndElement();
		}

		private void Hop(FigurePoint from, FigurePoint to) =>
			Line(new FigureStroke([from, to], hasArrowAtStart: false, hasArrowAtEnd: true), _colors.Line, PathLine, PathArrow, null, "stm-figure-path");

		private EdgePaint PaintOf(FigureEdge edge) => _tones.Edge(FigureTones.OfKind(layout.Document, edge.Kind));

		/// <summary>Writes a line without its gaps up to the backs of its arrows, and then the arrows.</summary>
		private void Line(FigureStroke line, string color, double width, double arrow, string? dash, string @class)
		{
			var pieces = line.Pieces();
			if (line.HasArrowAtEnd)
			{
				var last = pieces[^1];
				last[^1] = Back(last[^1], last[^2], arrow);
			}

			if (line.HasArrowAtStart)
			{
				var first = pieces[0];
				first[0] = Back(first[0], first[1], arrow);
			}

			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, @class);
			svg.WriteAttribute(SvgName.D, new LinePath(pieces));
			svg.WriteAttribute(SvgName.Fill, "none");
			svg.WriteAttribute(SvgName.Stroke, color);
			svg.WriteAttribute("stroke-width", width);
			svg.WriteAttribute("stroke-linejoin", "round");
			if (dash is not null)
			{
				svg.WriteAttribute("stroke-dasharray", dash);
			}

			svg.EndElement();
			if (line.HasArrowAtEnd)
			{
				Arrow(line.Points[^1], line.Points[^2], arrow, color);
			}

			if (line.HasArrowAtStart)
			{
				Arrow(line.Points[0], line.Points[1], arrow, color);
			}
		}

		/// <summary>The point an arrow's length before its tip, on a level or an upright line.</summary>
		private static FigurePoint Back(FigurePoint tip, FigurePoint from, double arrow)
		{
			var length = Math.Min(arrow - 1, Math.Abs(from.X - tip.X) + Math.Abs(from.Y - tip.Y));
			return new FigurePoint(tip.X + (Math.Sign(from.X - tip.X) * length), tip.Y + (Math.Sign(from.Y - tip.Y) * length));
		}

		private void Arrow(FigurePoint tip, FigurePoint from, double length, string color)
		{
			var (x, y) = (Math.Sign(from.X - tip.X), Math.Sign(from.Y - tip.Y));
			var (backX, backY, half) = (tip.X + (x * length), tip.Y + (y * length), length / 2);
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-figure-arrow");
			svg.WriteAttribute(SvgName.D, $"M{Round(tip.X)},{Round(tip.Y)}L{Round(backX + (y * half))},{Round(backY + (x * half))}L{Round(backX - (y * half))},{Round(backY - (x * half))}Z");
			svg.WriteAttribute(SvgName.Fill, color);
			svg.EndElement();
		}

		private void Block(FigurePlacedBlock block)
		{
			var card = block.Card;
			var paint = _colors[card.Tone];
			Start("stm-figure-block");
			svg.WriteAttribute(SvgName.Transform, $"translate({Round(block.Box.X)}, {Round(block.Box.Y)})");
			Box(new FigureBox(0, 0, block.Box.Width, block.Box.Height), card.Radius, paint.Fill, paint.Outline, card.Number > 0 ? 1.5 : 1, "stm-figure-card");
			if (card.Number > 0)
			{
				NumberedMark.Write(svg, _tones, card.Number, card.NumberBox.MiddleX, card.NumberBox.MiddleY, fontFamily, measurer);
			}

			ToneDrawing.WriteSign(svg, paint, Round(card.SignBox.MiddleX), Round(card.SignBox.MiddleY), card.SignBox.Width / 2);
			foreach (var mark in card.Marks)
			{
				var plain = _colors[DiagramTone.Plain];
				Box(mark.Box, Math.Min(mark.Box.Height / 2, 8), plain.Fill, plain.Outline, 1, "stm-figure-mark");
				Label(mark.Label, plain.Text);
			}

			foreach (var label in card.Labels)
			{
				Label(label, paint.Text);
			}

			svg.EndElement();
		}

		private void Texts()
		{
			Start("stm-figure-texts");
			foreach (var label in _places.Labels)
			{
				Label(label, label.Text.Kind is FigureTextKind.Heading or FigureTextKind.Note ? _colors.Quiet : _colors.Text);
			}

			foreach (var hop in _places.Hops)
			{
				foreach (var label in new[] { hop.Event, hop.Name })
				{
					if (label is not null)
					{
						Label(label, _colors.Text);
					}
				}
			}

			foreach (var stub in _places.Stubs)
			{
				foreach (var sentence in stub.Sentences)
				{
					Sign(sentence.Edge, sentence.Sign);
					Label(sentence.Label, sentence.Sign is null ? _colors.Text : PaintOf(sentence.Edge).Text);
				}
			}

			foreach (var route in _places.Routes)
			{
				var tone = FigureTones.OfKind(layout.Document, route.Edge.Kind);
				foreach (var chip in route.Chips)
				{
					if (tone != DiagramTone.Plain)
					{
						Box(chip.Box, ChipRadius, _tones[tone].Fill, null, 0, "stm-figure-chip");
					}

					Sign(route.Edge, chip.Sign);
					Label(chip.Label, tone == DiagramTone.Plain ? _colors.Text : PaintOf(route.Edge).Text);
				}
			}

			svg.EndElement();
		}

		private void Sign(FigureEdge edge, FigureBox? box)
		{
			if (box is { } sign)
			{
				ToneDrawing.WriteSign(svg, _tones[FigureTones.OfKind(layout.Document, edge.Kind)], Round(sign.MiddleX), Round(sign.MiddleY), sign.Width / 2);
			}
		}

		private void Label(FigureLabel label, string color) => FigureTextDrawing.Write(svg, label, fontFamily, measurer, color, ClassOf(label.Text.Kind));

		// The outline stands inside the box, so a line that ends at the box meets it.
		private void Box(FigureBox box, double radius, string fill, string? outline, double outlineWidth, string @class)
		{
			var inset = outlineWidth / 2;
			svg.StartElement(SvgName.Rect);
			svg.WriteAttribute(SvgName.Class, @class);
			svg.WriteAttribute(SvgName.X, Round(box.X + inset));
			svg.WriteAttribute(SvgName.Y, Round(box.Y + inset));
			svg.WriteAttribute(SvgName.Width, Round(box.Width - outlineWidth));
			svg.WriteAttribute(SvgName.Height, Round(box.Height - outlineWidth));
			svg.WriteAttribute("rx", Round(radius));
			svg.WriteAttribute("ry", Round(radius));
			svg.WriteAttribute(SvgName.Fill, fill);
			if (outline is not null)
			{
				svg.WriteAttribute(SvgName.Stroke, outline);
				svg.WriteAttribute("stroke-width", outlineWidth);
			}

			svg.EndElement();
		}
	}

	private static string ClassOf(FigureTextKind kind) => kind switch
	{
		FigureTextKind.Name => "stm-figure-name",
		FigureTextKind.Sentence => "stm-figure-sentence",
		FigureTextKind.Row => "stm-figure-row",
		FigureTextKind.Note => "stm-figure-note",
		FigureTextKind.Mark => "stm-figure-mark-name",
		FigureTextKind.Heading => "stm-figure-heading",
		FigureTextKind.Event => "stm-figure-event",
		FigureTextKind.Point => "stm-figure-point-name",
		FigureTextKind.Stub => "stm-figure-stub-text",
		FigureTextKind.Stage => "stm-figure-stage",
		FigureTextKind.Cell => "stm-figure-cell",
		_ => "stm-figure-edge-text",
	};

	/// <summary>The pieces of a line as a path's <c>d</c>.</summary>
	private readonly struct LinePath(List<List<FigurePoint>> pieces) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			foreach (var piece in pieces)
			{
				for (var i = 0; i < piece.Count; i++)
				{
					text.Append(i == 0 ? "M" : "L");
					text.Append(FrameLayout.Round(piece[i].X));
					text.Append(",");
					text.Append(FrameLayout.Round(piece[i].Y));
				}
			}

			written = text.Length;
			return !text.Overflowed;
		}
	}
}
