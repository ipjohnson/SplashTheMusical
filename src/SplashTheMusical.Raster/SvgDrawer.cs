using SkiaSharp;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Raster;

/// <summary>The viewBox of the root, in user units.</summary>
internal readonly record struct ViewBox(double X, double Y, double Width, double Height);

/// <summary>Where a text chunk sits against its start position.</summary>
internal enum TextAnchor
{
	Start,
	Middle,
	End,
}

/// <summary>The lines a <c>text-decoration</c> draws.</summary>
[Flags]
internal enum TextDecoration
{
	None = 0,
	Underline = 1,
	Overline = 2,
	LineThrough = 4,
}

/// <summary>The properties an element inherits from its parent, with SVG's initial values.</summary>
internal sealed record DrawStyle
{
	public static readonly DrawStyle Initial = new();

	public Paint Fill { get; init; } = Paint.Black;

	public double FillOpacity { get; init; } = 1;

	public SKPathFillType FillRule { get; init; } = SKPathFillType.Winding;

	public Paint Stroke { get; init; } = Paint.None;

	public double StrokeOpacity { get; init; } = 1;

	public double StrokeWidth { get; init; } = 1;

	public float[]? Dashes { get; init; }

	public SKStrokeCap LineCap { get; init; } = SKStrokeCap.Butt;

	public SKStrokeJoin LineJoin { get; init; } = SKStrokeJoin.Miter;

	public double MiterLimit { get; init; } = 4;

	public string FontFamily { get; init; } = "";

	public double FontSize { get; init; } = 16;

	public int FontWeight { get; init; } = 400;

	public TextAnchor Anchor { get; init; } = TextAnchor.Start;

	public TextDecoration Decoration { get; init; } = TextDecoration.None;

	public bool Visible { get; init; } = true;
}

/// <summary>
/// Draws the elements of STM's attribute output onto a canvas that maps the root's user units to pixels.
/// <see cref="RasterSubset"/> lists what it draws.
/// </summary>
internal sealed partial class SvgDrawer
{
	private readonly MarkupNode _root;
	private readonly ViewBox _viewBox;
	private readonly RasterFonts _fonts;
	private readonly Dictionary<string, MarkupNode> _ids = new(StringComparer.Ordinal);

	public SvgDrawer(MarkupNode root, ViewBox viewBox, RasterFonts fonts)
	{
		_root = root;
		_viewBox = viewBox;
		_fonts = fonts;
		foreach (var node in root.DescendantsAndSelf())
		{
			if (node.Attribute("id")?.Value is { Length: > 0 } id)
			{
				_ids.TryAdd(id, node);
			}
		}
	}

	private double Diagonal => Math.Sqrt((_viewBox.Width * _viewBox.Width + _viewBox.Height * _viewBox.Height) / 2);

	/// <summary>The viewBox of <paramref name="root"/>, or its <c>width</c> and <c>height</c> from the origin, or <c>null</c>.</summary>
	public static ViewBox? ViewBox(MarkupNode root)
	{
		if (root.Attribute("viewBox")?.Value is { } text && SvgParse.Numbers(text) is [var x, var y, > 0 and var width, > 0 and var height])
		{
			return new ViewBox(x, y, width, height);
		}

		var w = root.Attribute("width") is { } a && !a.Value.Contains('%') ? SvgParse.Length(a.Value, 0, 16) : null;
		var h = root.Attribute("height") is { } b && !b.Value.Contains('%') ? SvgParse.Length(b.Value, 0, 16) : null;
		return w > 0 && h > 0 ? new ViewBox(0, 0, w.Value, h.Value) : null;
	}

	public void Draw(SKCanvas canvas)
	{
		var style = Inherit(DrawStyle.Initial, _root);
		if (Attribute(_root, "display") is not "none")
		{
			DrawChildren(canvas, _root, style);
		}
	}

	private static string? Attribute(MarkupNode node, string name) => node.Attribute(name)?.Value;

	private static bool IsSvg(MarkupNode node) => node.Kind == MarkupKind.Element && node.NamespaceName == SvgValues.SvgNamespace;

	private void DrawChildren(SKCanvas canvas, MarkupNode parent, DrawStyle style)
	{
		foreach (var child in parent.Children)
		{
			if (IsSvg(child))
			{
				DrawElement(canvas, child, style);
			}
		}
	}

	private void DrawElement(SKCanvas canvas, MarkupNode node, DrawStyle parentStyle)
	{
		var name = node.LocalName;
		if (name is not ("g" or "rect" or "circle" or "ellipse" or "polygon" or "polyline" or "line" or "path" or "text")
			|| Attribute(node, "display") is "none")
		{
			return;
		}

		var style = Inherit(parentStyle, node);
		var transform = Attribute(node, "transform") is { } t ? SvgParse.Transform(t) : null;
		var opacity = Attribute(node, "opacity") is { } o ? Opacity(o) : null;
		if (opacity == 0)
		{
			return;
		}

		var saved = canvas.Save();
		if (transform is { } matrix)
		{
			canvas.Concat(in matrix);
		}

		if (Attribute(node, "clip-path") is { } clip && ClipPath(clip) is { } clipPath)
		{
			canvas.ClipPath(clipPath, SKClipOperation.Intersect, antialias: true);
			clipPath.Dispose();
		}

		if (opacity is { } alpha && alpha < 1)
		{
			using var layer = new SKPaint { Color = SKColors.Black.WithAlpha(RasterImage.ToByte(alpha * 255)) };
			canvas.SaveLayer(layer);
		}

		switch (name)
		{
			case "g":
				DrawChildren(canvas, node, style);
				break;
			case "text":
				DrawText(canvas, node, style);
				break;
			default:
				if (style.Visible && Shape(node, style) is { } path)
				{
					DrawPath(canvas, path, style, fills: name != "line");
					path.Dispose();
				}

				break;
		}

		canvas.RestoreToCount(saved);
	}

	/// <summary>The style of <paramref name="node"/>: its parent's, with each presentation attribute it has.</summary>
	private DrawStyle Inherit(DrawStyle parent, MarkupNode node)
	{
		var style = parent;
		foreach (var attribute in node.Attributes)
		{
			if (attribute.IsNamespaceDeclaration || attribute.NamespaceName.Length > 0)
			{
				continue;
			}

			var value = attribute.Value;
			style = attribute.LocalName switch
			{
				"fill" => SvgParse.Paint(value) is { } fill ? style with { Fill = fill } : style,
				"stroke" => SvgParse.Paint(value) is { } stroke ? style with { Stroke = stroke } : style,
				"fill-opacity" => Opacity(value) is { } f ? style with { FillOpacity = f } : style,
				"stroke-opacity" => Opacity(value) is { } s ? style with { StrokeOpacity = s } : style,
				"fill-rule" => value.Trim() switch
				{
					"evenodd" => style with { FillRule = SKPathFillType.EvenOdd },
					"nonzero" => style with { FillRule = SKPathFillType.Winding },
					_ => style,
				},
				"stroke-width" => SvgParse.Length(value, Diagonal, style.FontSize) is >= 0 and var width ? style with { StrokeWidth = width } : style,
				"stroke-dasharray" => value.Trim() is "none" ? style with { Dashes = null } : Dashes(value, style) is { } dashes ? style with { Dashes = dashes } : style,
				"stroke-linecap" => value.Trim() switch
				{
					"butt" => style with { LineCap = SKStrokeCap.Butt },
					"round" => style with { LineCap = SKStrokeCap.Round },
					"square" => style with { LineCap = SKStrokeCap.Square },
					_ => style,
				},
				"stroke-linejoin" => value.Trim() switch
				{
					"miter" or "miter-clip" or "arcs" => style with { LineJoin = SKStrokeJoin.Miter },
					"round" => style with { LineJoin = SKStrokeJoin.Round },
					"bevel" => style with { LineJoin = SKStrokeJoin.Bevel },
					_ => style,
				},
				"stroke-miterlimit" => SvgParse.Number(value) is >= 1 and var limit ? style with { MiterLimit = limit } : style,
				"font-family" => style with { FontFamily = FirstFamily(value) },
				"font-size" => SvgParse.Length(value, style.FontSize, style.FontSize) is >= 0 and var size ? style with { FontSize = size } : style,
				"font-weight" => Weight(value, style.FontWeight) is { } weight ? style with { FontWeight = weight } : style,
				"text-anchor" => value.Trim() switch
				{
					"start" => style with { Anchor = TextAnchor.Start },
					"middle" => style with { Anchor = TextAnchor.Middle },
					"end" => style with { Anchor = TextAnchor.End },
					_ => style,
				},
				"text-decoration" => style with { Decoration = style.Decoration | Decoration(value) },
				"visibility" => value.Trim() switch
				{
					"visible" => style with { Visible = true },
					"hidden" or "collapse" => style with { Visible = false },
					_ => style,
				},
				_ => style,
			};
		}

		return style;
	}

	private static double? Opacity(string value)
	{
		var text = value.AsSpan().Trim();
		var number = text.EndsWith('%') ? SvgParse.Number(text[..^1]) / 100 : SvgParse.Number(text);
		return number is { } n ? Math.Clamp(n, 0, 1) : null;
	}

	private float[]? Dashes(string value, DrawStyle style)
	{
		var parts = new List<float>();
		var span = value.AsSpan();
		foreach (var range in span.SplitAny(" ,\t\n\r"))
		{
			if (span[range].IsEmpty)
			{
				continue;
			}

			if (SvgParse.Length(span[range], Diagonal, style.FontSize) is not { } length || length < 0)
			{
				return null;
			}

			parts.Add((float)length);
		}

		var total = 0f;
		foreach (var part in parts)
		{
			total += part;
		}

		if (parts.Count == 0 || total <= 0)
		{
			return null;
		}

		if (parts.Count % 2 == 1)
		{
			parts.AddRange(parts);
		}

		return [.. parts];
	}

	private static string FirstFamily(string value)
	{
		var first = value.AsSpan();
		var comma = first.IndexOf(',');
		if (comma >= 0)
		{
			first = first[..comma];
		}

		return first.Trim().Trim("'\"").Trim().ToString();
	}

	private static int? Weight(string value, int parent) => value.Trim() switch
	{
		"normal" => 400,
		"bold" => 700,
		"bolder" => parent < 350 ? 400 : parent < 550 ? 700 : 900,
		"lighter" => parent < 550 ? 100 : parent < 750 ? 400 : 700,
		var number => SvgParse.Number(number) is >= 1 and <= 1000 and var w ? (int)w : null,
	};

	private static TextDecoration Decoration(string value)
	{
		var decoration = TextDecoration.None;
		var span = value.AsSpan();
		foreach (var range in span.SplitAny(" \t\n\r"))
		{
			decoration |= span[range] switch
			{
				"underline" => TextDecoration.Underline,
				"overline" => TextDecoration.Overline,
				"line-through" => TextDecoration.LineThrough,
				_ => TextDecoration.None,
			};
		}

		return decoration;
	}

	private double LengthX(MarkupNode node, string name, double fontSize, double initial = 0) =>
		Attribute(node, name) is { } v ? SvgParse.Length(v, _viewBox.Width, fontSize) ?? initial : initial;

	private double LengthY(MarkupNode node, string name, double fontSize, double initial = 0) =>
		Attribute(node, name) is { } v ? SvgParse.Length(v, _viewBox.Height, fontSize) ?? initial : initial;

	/// <summary>The outline of a shape element in its own user units, or <c>null</c> when it draws nothing.</summary>
	private SKPath? Shape(MarkupNode node, DrawStyle style)
	{
		var size = style.FontSize;
		using var builder = new SKPathBuilder { FillType = style.FillRule };
		switch (node.LocalName)
		{
			case "rect":
				{
					var x = LengthX(node, "x", size);
					var y = LengthY(node, "y", size);
					var width = LengthX(node, "width", size);
					var height = LengthY(node, "height", size);
					if (!(width > 0 && height > 0))
					{
						return null;
					}

					double? rx = Attribute(node, "rx") is { } a ? SvgParse.Length(a, _viewBox.Width, size) : null;
					double? ry = Attribute(node, "ry") is { } b ? SvgParse.Length(b, _viewBox.Height, size) : null;
					var radiusX = Math.Min(Math.Max(rx ?? ry ?? 0, 0), width / 2);
					var radiusY = Math.Min(Math.Max(ry ?? rx ?? 0, 0), height / 2);
					var rect = SKRect.Create((float)x, (float)y, (float)width, (float)height);
					if (radiusX > 0 && radiusY > 0)
					{
						builder.AddRoundRect(rect, (float)radiusX, (float)radiusY);
					}
					else
					{
						builder.AddRect(rect);
					}

					break;
				}

			case "circle":
				{
					var r = Attribute(node, "r") is { } v ? SvgParse.Length(v, Diagonal, size) ?? 0 : 0;
					if (!(r > 0))
					{
						return null;
					}

					builder.AddCircle((float)LengthX(node, "cx", size), (float)LengthY(node, "cy", size), (float)r);
					break;
				}

			case "ellipse":
				{
					var rx = LengthX(node, "rx", size);
					var ry = LengthY(node, "ry", size);
					if (!(rx > 0 && ry > 0))
					{
						return null;
					}

					var cx = LengthX(node, "cx", size);
					var cy = LengthY(node, "cy", size);
					builder.AddOval(new SKRect((float)(cx - rx), (float)(cy - ry), (float)(cx + rx), (float)(cy + ry)));
					break;
				}

			case "line":
				builder.MoveTo((float)LengthX(node, "x1", size), (float)LengthY(node, "y1", size));
				builder.LineTo((float)LengthX(node, "x2", size), (float)LengthY(node, "y2", size));
				break;
			case "polygon" or "polyline":
				{
					if (Attribute(node, "points") is not { } text || PointList(text) is not { Count: >= 4 } points)
					{
						return null;
					}

					builder.MoveTo((float)points[0], (float)points[1]);
					for (var i = 2; i + 1 < points.Count; i += 2)
					{
						builder.LineTo((float)points[i], (float)points[i + 1]);
					}

					if (node.LocalName == "polygon")
					{
						builder.Close();
					}

					break;
				}

			case "path":
				var path = Attribute(node, "d") is { } d ? SKPath.ParseSvgPathData(d) : null;
				if (path is not null)
				{
					path.FillType = style.FillRule;
				}

				return path;
			default:
				return null;
		}

		return builder.Detach();
	}

	/// <summary>The numbers of a <c>points</c> list up to the first that does not parse, as Chromium draws a list with an error.</summary>
	private static List<double> PointList(string text)
	{
		var numbers = new List<double>();
		var span = text.AsSpan();
		foreach (var range in span.SplitAny(" ,\t\n\r"))
		{
			if (span[range].IsEmpty)
			{
				continue;
			}

			if (SvgParse.Number(span[range]) is not { } number)
			{
				break;
			}

			numbers.Add(number);
		}

		return numbers;
	}

	private void DrawPath(SKCanvas canvas, SKPath path, DrawStyle style, bool fills)
	{
		var bounds = path.TightBounds;
		if (fills && Paint(style.Fill, style.FillOpacity, bounds) is { } fill)
		{
			canvas.DrawPath(path, fill);
			fill.Dispose();
		}

		if (style.StrokeWidth > 0 && Paint(style.Stroke, style.StrokeOpacity, bounds) is { } stroke)
		{
			Stroke(stroke, style);
			canvas.DrawPath(path, stroke);
			stroke.PathEffect?.Dispose();
			stroke.Dispose();
		}
	}

	private static void Stroke(SKPaint paint, DrawStyle style)
	{
		paint.Style = SKPaintStyle.Stroke;
		paint.StrokeWidth = (float)style.StrokeWidth;
		paint.StrokeCap = style.LineCap;
		paint.StrokeJoin = style.LineJoin;
		paint.StrokeMiter = (float)style.MiterLimit;
		if (style.Dashes is { } dashes)
		{
			paint.PathEffect = SKPathEffect.CreateDash(dashes, 0);
		}
	}

	/// <summary>
	/// The paint of a fill or a stroke over <paramref name="bounds"/>, the box of what it paints, or <c>null</c> when it
	/// paints nothing.
	/// </summary>
	private SKPaint? Paint(Paint paint, double opacity, SKRect bounds)
	{
		switch (paint.Kind)
		{
			case PaintKind.Color:
				var alpha = paint.Color.Alpha * opacity;
				return alpha <= 0 ? null : new SKPaint { Color = paint.Color.WithAlpha(RasterImage.ToByte(alpha)), IsAntialias = true };
			case PaintKind.Server:
				if (!_ids.TryGetValue(paint.Id, out var server) || !IsSvg(server) || server.LocalName is not ("linearGradient" or "radialGradient"))
				{
					return paint.Fallback is { } fallback ? Paint(fallback, opacity, bounds) : null;
				}

				return Gradient(server, opacity, bounds);
			default:
				return null;
		}
	}

	private SKPaint? Gradient(MarkupNode gradient, double opacity, SKRect bounds)
	{
		var colors = new List<SKColor>();
		var offsets = new List<float>();
		foreach (var stop in gradient.Children)
		{
			if (!IsSvg(stop) || stop.LocalName != "stop")
			{
				continue;
			}

			var offset = Attribute(stop, "offset") is { } o ? Opacity(o) ?? 0 : 0;
			offset = Math.Max(offset, offsets.Count > 0 ? offsets[^1] : 0);
			var color = Attribute(stop, "stop-color") is { } c ? SvgParse.Color(c) ?? SKColors.Black : SKColors.Black;
			var stopOpacity = Attribute(stop, "stop-opacity") is { } so ? Opacity(so) ?? 1 : 1;
			colors.Add(color.WithAlpha(RasterImage.ToByte(color.Alpha * stopOpacity * opacity)));
			offsets.Add((float)offset);
		}

		if (colors.Count == 0)
		{
			return null;
		}

		if (colors.Count == 1)
		{
			return new SKPaint { Color = colors[0], IsAntialias = true };
		}

		var boxUnits = Attribute(gradient, "gradientUnits")?.Trim() is not "userSpaceOnUse";
		if (boxUnits && (bounds.Width <= 0 || bounds.Height <= 0))
		{
			return null;
		}

		var local = boxUnits ? SKMatrix.CreateScaleTranslation(bounds.Width, bounds.Height, bounds.Left, bounds.Top) : SKMatrix.Identity;
		var width = boxUnits ? 1 : _viewBox.Width;
		var height = boxUnits ? 1 : _viewBox.Height;
		double Coordinate(string name, double reference, string initial)
		{
			var text = Attribute(gradient, name) ?? initial;
			var value = boxUnits && !text.AsSpan().Trim().EndsWith('%') ? SvgParse.Number(text) : SvgParse.Length(text, reference, 16);
			return value ?? SvgParse.Length(initial, reference, 16)!.Value;
		}

		SKShader shader;
		if (gradient.LocalName == "linearGradient")
		{
			var start = new SKPoint((float)Coordinate("x1", width, "0%"), (float)Coordinate("y1", height, "0%"));
			var end = new SKPoint((float)Coordinate("x2", width, "100%"), (float)Coordinate("y2", height, "0%"));
			shader = SKShader.CreateLinearGradient(start, end, [.. colors], [.. offsets], SKShaderTileMode.Clamp, local);
		}
		else
		{
			var diagonal = boxUnits ? 1 : Diagonal;
			var center = new SKPoint((float)Coordinate("cx", width, "50%"), (float)Coordinate("cy", height, "50%"));
			var radius = (float)Coordinate("r", diagonal, "50%");
			if (!(radius > 0))
			{
				return new SKPaint { Color = colors[^1], IsAntialias = true };
			}

			shader = SKShader.CreateRadialGradient(center, radius, [.. colors], [.. offsets], SKShaderTileMode.Clamp, local);
		}

		return new SKPaint { Shader = shader, IsAntialias = true };
	}

	/// <summary>
	/// The region of the <c>clipPath</c> that <paramref name="reference"/> names, in the user units of the element that
	/// names it: the union of its shapes, without its texts. <c>null</c> when it names no <c>clipPath</c>, which then clips
	/// nothing.
	/// </summary>
	private SKPath? ClipPath(string reference)
	{
		if (SvgParse.Paint(reference) is not { Kind: PaintKind.Server } url || !_ids.TryGetValue(url.Id, out var clip) || !IsSvg(clip)
			|| clip.LocalName != "clipPath")
		{
			return null;
		}

		var style = Inherit(DrawStyle.Initial, clip);
		var region = new SKPath();
		foreach (var child in clip.Children)
		{
			if (!IsSvg(child) || Attribute(child, "display") is "none")
			{
				continue;
			}

			var childStyle = Inherit(style, child);
			using var shape = Shape(child, childStyle);
			if (shape is null || !childStyle.Visible)
			{
				continue;
			}

			if (Attribute(child, "transform") is { } t && SvgParse.Transform(t) is { } childMatrix)
			{
				shape.Transform(childMatrix);
			}

			using var union = region.Op(shape, SKPathOp.Union);
			if (union is not null)
			{
				region.Dispose();
				region = new SKPath(union);
			}
		}

		if (Attribute(clip, "transform") is { } own && SvgParse.Transform(own) is { } matrix)
		{
			region.Transform(matrix);
		}

		return region;
	}
}
