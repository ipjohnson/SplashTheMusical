using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Draws a <see cref="FigureLayout"/>: a path, tracks, lanes or a map with its steps, from what stands behind the blocks
/// to the texts, with <see cref="FigureLanesRenderer"/> for what only lanes have, questions with
/// <see cref="FigureQuestionsRenderer"/>, or blocks inside blocks with <see cref="FigureNestRenderer"/>, and then the frame.
/// </summary>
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
		private readonly FigurePen _pen = new(layout, svg, fontFamily, measurer);
		private readonly FigurePlaces _places = layout.Places;
		private readonly DiagramTones _tones = layout.Tones;
		private readonly FigureColors _colors = layout.Colors;

		public void Write()
		{
			_pen.Start("stm-figure");
			svg.WriteAttribute(SvgName.Transform, $"translate({layout.Left}, {layout.Top})");
			if (_places.Tracks is { } tracks)
			{
				Across(tracks);
			}
			else if (_places.Lanes is { } lanes)
			{
				FigureLanesRenderer.Bands(lanes, _colors, _pen, svg);
			}
			else if (_places.Map is { } map)
			{
				foreach (var group in map.Groups)
				{
					checkpoint.Check();
					_pen.Group(group);
				}
			}
			else if (layout.Questions is null && _places.Nest is null)
			{
				_pen.Box(layout.Band, 12, _colors.Band, null, 0, "stm-figure-band");
			}

			foreach (var rule in _places.Rules)
			{
				_pen.Line(rule, _colors.Rule, 1, 0, null, "stm-figure-rule");
			}

			if (layout.Panel is { } panel)
			{
				_pen.Box(panel, 6, _colors.Band, null, 0, "stm-figure-panel");
			}

			if (layout.Questions is { } questions)
			{
				FigureQuestionsRenderer.Write(layout, questions, _pen, svg, fontFamily, measurer, checkpoint);
			}
			else if (_places.Nest is { } nest)
			{
				FigureNestRenderer.Write(layout, nest, _pen, svg, checkpoint);
			}
			else
			{
				Blocks();
				if (_places.Map is { } routed && routed.Routes.Count > 0)
				{
					Steps(routed);
				}
			}

			svg.EndElement();
			layout.Frame.Write(svg);
		}

		/// <summary>Draws the lines, the blocks and the texts of a path, of tracks, of lanes or of a map.</summary>
		private void Blocks()
		{
			Lines();
			if (_places.Lanes is { } lanes)
			{
				FigureLanesRenderer.Bars(lanes, _colors, _pen, svg, checkpoint);
				Texts();
				FigureLanesRenderer.Numbers(lanes, _tones, svg, fontFamily, measurer);
				return;
			}

			_pen.Start("stm-figure-blocks");
			foreach (var blocks in new[] { _places.Row, _places.Path, _places.Left, _places.Right, _places.Tracks?.Stations ?? [], _places.Map?.Parts ?? [] })
			{
				foreach (var block in blocks)
				{
					checkpoint.Check();
					_pen.Block(block);
				}
			}

			svg.EndElement();
			Texts();
		}

		/// <summary>Draws the column of each route under the map.</summary>
		private void Steps(FigureMapPlaces map)
		{
			_pen.Start("stm-figure-steps");
			foreach (var route in map.Routes)
			{
				_pen.Line(route.Sample, _colors.Line, route.Stroke.Width, 0, route.Stroke.Dash, "stm-figure-route-sample");
				_pen.Label(route.Heading, _colors.Text);
				foreach (var step in route.Steps)
				{
					checkpoint.Check();
					NumberedMark.Write(svg, _tones, step.Step.Number, step.Mark.MiddleX, step.Mark.MiddleY, fontFamily, measurer);
					_pen.Label(step.Label, _colors.Text);
				}
			}

			svg.EndElement();
		}

		/// <summary>Draws what stands behind the tracks: the panels over them and the bands of the stages.</summary>
		private void Across(FigureTrackPlaces tracks)
		{
			foreach (var header in tracks.Headers)
			{
				_pen.Box(header, 8, _colors.Band, null, 0, "stm-figure-track");
			}

			foreach (var band in tracks.Bands)
			{
				_pen.Box(band, 8, _colors.Band, null, 0, "stm-figure-stages");
			}
		}

		private void Lines()
		{
			_pen.Start("stm-figure-lines");
			foreach (var line in _places.Tracks?.Lines ?? [])
			{
				_pen.Line(line.Stroke, _colors.Line, line.Passes ? PassingLine : TrackLine, line.Passes ? EdgeArrow : TrackArrow, null, line.Passes ? "stm-figure-passing" : "stm-figure-track-line");
			}

			foreach (var way in _places.Tracks?.Ways ?? [])
			{
				_pen.Line(way, _colors.Line, EdgeLine, EdgeArrow, null, "stm-figure-beside");
			}

			foreach (var line in _places.RowLines)
			{
				_pen.Line(line, _colors.Line, EdgeLine, EdgeArrow, null, "stm-figure-row-line");
			}

			foreach (var route in _places.Routes)
			{
				checkpoint.Check();
				var paint = PaintOf(route.Edge);
				foreach (var line in route.Lines)
				{
					_pen.Line(line, paint.Line, EdgeLine, EdgeArrow, route.IsDashed ? StubDash : paint.Dash, "stm-figure-edge");
				}

				foreach (var dot in route.Dots)
				{
					_pen.Dot(dot, DotRadius, paint.Line);
				}
			}

			foreach (var stub in _places.Stubs)
			{
				if (stub.Y1 != stub.Y2)
				{
					var line = new FigureStroke([new FigurePoint(stub.X, stub.Y1), new FigurePoint(stub.X, stub.Y2)], hasArrowAtStart: false, hasArrowAtEnd: true);
					_pen.Line(line, PaintOf(stub.Sentences[0].Edge).Line, EdgeLine, EdgeArrow, StubDash, "stm-figure-stub");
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
			_pen.Line(new FigureStroke([from, to], hasArrowAtStart: false, hasArrowAtEnd: true), _colors.Line, PathLine, PathArrow, null, "stm-figure-path");

		private EdgePaint PaintOf(FigureEdge edge) => _tones.Edge(FigureTones.OfKind(layout.Document, edge.Kind));

		private void Texts()
		{
			_pen.Start("stm-figure-texts");
			foreach (var label in _places.Labels)
			{
				_pen.Label(label, label.Text.Kind is FigureTextKind.Heading or FigureTextKind.Note or FigureTextKind.Tick ? _colors.Quiet : _colors.Text);
			}

			foreach (var hop in _places.Hops)
			{
				foreach (var label in new[] { hop.Event, hop.Name })
				{
					if (label is not null)
					{
						_pen.Label(label, _colors.Text);
					}
				}
			}

			foreach (var stub in _places.Stubs)
			{
				foreach (var sentence in stub.Sentences)
				{
					Sign(sentence.Edge, sentence.Sign);
					_pen.Label(sentence.Label, sentence.Sign is null ? _colors.Text : PaintOf(sentence.Edge).Text);
				}
			}

			foreach (var route in _places.Routes)
			{
				var tone = FigureTones.OfKind(layout.Document, route.Edge.Kind);
				foreach (var chip in route.Chips)
				{
					if (tone != DiagramTone.Plain)
					{
						_pen.Box(chip.Box, ChipRadius, _tones[tone].Fill, null, 0, "stm-figure-chip");
					}

					Sign(route.Edge, chip.Sign);
					_pen.Label(chip.Label, tone == DiagramTone.Plain ? _colors.Text : PaintOf(route.Edge).Text);
				}
			}

			svg.EndElement();
		}

		private void Sign(FigureEdge edge, FigureBox? box)
		{
			if (box is { } sign)
			{
				ToneDrawing.WriteSign(svg, _tones[FigureTones.OfKind(layout.Document, edge.Kind)], FrameLayout.Round(sign.MiddleX), FrameLayout.Round(sign.MiddleY), sign.Width / 2);
			}
		}
	}
}
