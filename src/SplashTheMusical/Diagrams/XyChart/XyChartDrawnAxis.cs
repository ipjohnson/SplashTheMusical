// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/components/axis/baseAxis.ts
// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/components/axis/bandAxis.ts
// Upstream: packages/mermaid/src/diagrams/xychart/chartBuilder/components/axis/linearAxis.ts
using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// <c>BaseAxis</c>: an axis on the left, the bottom or the top of the plot, which takes the space its line, labels,
/// ticks and title need, each only when what is left holds it, and gives their drawable elements.
/// </summary>
internal abstract class XyChartDrawnAxis
{
	private const double BarWidthToTickWidthRatio = 0.7;
	private const double MaxOuterPaddingPercentForLabel = 0.2;

	private readonly XyChartAxisTheme _theme;
	private readonly string _title;
	private readonly double _rotation;
	private XyChartBounds _rect;
	private bool _showTitle;
	private bool _showLabel;
	private bool _showTick;
	private bool _showAxisLine;
	private double _titleTextHeight;

	protected XyChartDrawnAxis(XyChartAxisSettings settings, XyChartAxisTheme theme, string title, XyChartTextMeasure measure)
	{
		Settings = settings;
		_theme = theme;
		_title = title;
		Measure = measure;
		_rotation = settings.LabelRotation is >= -90 and <= 90 ? settings.LabelRotation * Math.PI / 180 : 0;
	}

	protected XyChartAxisSettings Settings { get; }

	protected XyChartTextMeasure Measure { get; }

	/// <summary><c>left</c>, <c>bottom</c> or <c>top</c>.</summary>
	public string Position { get; private set; } = "left";

	public double OuterPadding { get; private set; }

	protected double RangeStart { get; private set; }

	protected double RangeEnd { get; private set; } = 10;

	/// <summary>The labels of the ticks, as <c>tick.toString()</c> writes them.</summary>
	protected abstract IReadOnlyList<string> TickTexts { get; }

	/// <summary><c>getScaleValue</c> of the tick at <paramref name="index"/>.</summary>
	protected abstract double TickPosition(int index);

	/// <summary><c>getScaleValue</c> of a data point's category, the first value of its pair.</summary>
	public abstract double ScaleCategory(string category);

	/// <summary><c>getScaleValue</c> of a data point's value, which is NaN where it has none.</summary>
	public abstract double ScaleNumber(double? value);

	protected abstract void RecalculateScale();

	public void SetRange(double start, double end)
	{
		RangeStart = start;
		RangeEnd = end;
		if (Position is "left" or "right")
		{
			_rect.Height = end - start;
		}
		else
		{
			_rect.Width = end - start;
		}

		RecalculateScale();
	}

	protected (double Start, double End) GetRange() => (RangeStart + OuterPadding, RangeEnd - OuterPadding);

	public void SetAxisPosition(string position)
	{
		Position = position;
		SetRange(RangeStart, RangeEnd);
	}

	public double TickDistance()
	{
		var (start, end) = GetRange();
		return Math.Abs(start - end) / TickTexts.Count;
	}

	private (double Width, double Height) LabelDimension() => Measure.Max(TickTexts, Settings.LabelFontSize);

	public void RecalculateOuterPaddingToDrawBar()
	{
		if (BarWidthToTickWidthRatio * TickDistance() > OuterPadding * 2)
		{
			OuterPadding = Math.Floor(BarWidthToTickWidthRatio * TickDistance() / 2);
		}

		RecalculateScale();
	}

	private void CalculateSpaceIfDrawnHorizontally(double width, double height)
	{
		var availableHeight = height;
		if (Settings.ShowAxisLine && availableHeight > Settings.AxisLineWidth)
		{
			availableHeight -= Settings.AxisLineWidth;
			_showAxisLine = true;
		}

		if (Settings.ShowLabel)
		{
			var spaceRequired = LabelDimension();
			OuterPadding = Math.Min(spaceRequired.Width / 2, MaxOuterPaddingPercentForLabel * width);
			var heightRequired = spaceRequired.Height;
			if (Position == "bottom" && _rotation != 0)
			{
				heightRequired = Math.Max(
					heightRequired,
					Math.Abs(JsMath.Sin(_rotation) * spaceRequired.Width) + Math.Abs(JsMath.Cos(_rotation) * spaceRequired.Height));
			}

			heightRequired += Settings.LabelPadding * 2;
			if (heightRequired <= availableHeight)
			{
				availableHeight -= heightRequired;
				_showLabel = true;
			}
		}

		if (Settings.ShowTick && availableHeight >= Settings.TickLength)
		{
			_showTick = true;
			availableHeight -= Settings.TickLength;
		}

		if (Settings.ShowTitle && _title.Length > 0)
		{
			var spaceRequired = Measure.Max([_title], Settings.TitleFontSize);
			var heightRequired = spaceRequired.Height + (Settings.TitlePadding * 2);
			_titleTextHeight = spaceRequired.Height;
			if (heightRequired <= availableHeight)
			{
				availableHeight -= heightRequired;
				_showTitle = true;
			}
		}

		_rect.Width = width;
		_rect.Height = height - availableHeight;
	}

	private void CalculateSpaceIfDrawnVertical(double width, double height)
	{
		var availableWidth = width;
		if (Settings.ShowAxisLine && availableWidth > Settings.AxisLineWidth)
		{
			availableWidth -= Settings.AxisLineWidth;
			_showAxisLine = true;
		}

		if (Settings.ShowLabel)
		{
			var spaceRequired = LabelDimension();
			OuterPadding = Math.Min(spaceRequired.Height / 2, MaxOuterPaddingPercentForLabel * height);
			var widthRequired = spaceRequired.Width + (Settings.LabelPadding * 2);
			if (widthRequired <= availableWidth)
			{
				availableWidth -= widthRequired;
				_showLabel = true;
			}
		}

		if (Settings.ShowTick && availableWidth >= Settings.TickLength)
		{
			_showTick = true;
			availableWidth -= Settings.TickLength;
		}

		if (Settings.ShowTitle && _title.Length > 0)
		{
			var spaceRequired = Measure.Max([_title], Settings.TitleFontSize);
			var widthRequired = spaceRequired.Height + (Settings.TitlePadding * 2);
			_titleTextHeight = spaceRequired.Height;
			if (widthRequired <= availableWidth)
			{
				availableWidth -= widthRequired;
				_showTitle = true;
			}
		}

		_rect.Width = width - availableWidth;
		_rect.Height = height;
	}

	public (double Width, double Height) CalculateSpace(double width, double height)
	{
		if (Position is "left" or "right")
		{
			CalculateSpaceIfDrawnVertical(width, height);
		}
		else
		{
			CalculateSpaceIfDrawnHorizontally(width, height);
		}

		RecalculateScale();
		return (_rect.Width, _rect.Height);
	}

	public void SetBoundingBoxXY(double x, double y)
	{
		_rect.X = x;
		_rect.Y = y;
	}

	private double OffsetByRotation(bool height)
	{
		if (_rotation == 0)
		{
			return 0;
		}

		var dimension = LabelDimension();
		return JsMath.Sin(_rotation) * (height ? dimension.Height : dimension.Width) / 2;
	}

	public IEnumerable<XyChartShape> Drawables() =>
		Position switch
		{
			"left" => LeftAxis(),
			"bottom" => BottomAxis(),
			"top" => TopAxis(),
			_ => [],
		};

	private List<XyChartShape> LeftAxis()
	{
		var shapes = new List<XyChartShape>();
		var s = Settings;
		if (_showAxisLine)
		{
			var x = _rect.X + _rect.Width - (s.AxisLineWidth / 2);
			shapes.Add(XyChartShape.OfPaths(["left-axis", "axisl-line"], [Line(x, _rect.Y, x, _rect.Y + _rect.Height, " ", _theme.AxisLineColor, s.AxisLineWidth)]));
		}

		if (_showLabel)
		{
			var x = _rect.X + _rect.Width - (_showLabel ? s.LabelPadding : 0) - (_showTick ? s.TickLength : 0) - (_showAxisLine ? s.AxisLineWidth : 0);
			shapes.Add(XyChartShape.OfTexts(["left-axis", "label"], Ticks((text, position) => new XyChartText(text, x, position, _theme.LabelColor, s.LabelFontSize, 0, "middle", "right"))));
		}

		if (_showTick)
		{
			var x = _rect.X + _rect.Width - (_showAxisLine ? s.AxisLineWidth : 0);
			shapes.Add(XyChartShape.OfPaths(["left-axis", "ticks"], Ticks((_, position) => Line(x, position, x - s.TickLength, position, "", _theme.TickColor, s.TickWidth))));
		}

		if (_showTitle)
		{
			shapes.Add(XyChartShape.OfTexts(
				["left-axis", "title"],
				[new XyChartText(_title, _rect.X + s.TitlePadding, _rect.Y + (_rect.Height / 2), _theme.TitleColor, s.TitleFontSize, 270, "top", "center")]));
		}

		return shapes;
	}

	private List<XyChartShape> BottomAxis()
	{
		var shapes = new List<XyChartShape>();
		var s = Settings;
		if (_showAxisLine)
		{
			var y = _rect.Y + (s.AxisLineWidth / 2);
			shapes.Add(XyChartShape.OfPaths(["bottom-axis", "axis-line"], [Line(_rect.X, y, _rect.X + _rect.Width, y, "", _theme.AxisLineColor, s.AxisLineWidth)]));
		}

		if (_showLabel)
		{
			var dx = OffsetByRotation(true);
			var y = _rect.Y + s.LabelPadding + (_showTick ? s.TickLength : 0) + (_showAxisLine ? s.AxisLineWidth : 0) + Math.Abs(OffsetByRotation(false));
			var rotation = _rotation * 180 / Math.PI;
			shapes.Add(XyChartShape.OfTexts(["bottom-axis", "label"], Ticks((text, position) => new XyChartText(text, position + dx, y, _theme.LabelColor, s.LabelFontSize, rotation, "top", "center"))));
		}

		if (_showTick)
		{
			var y = _rect.Y + (_showAxisLine ? s.AxisLineWidth : 0);
			shapes.Add(XyChartShape.OfPaths(["bottom-axis", "ticks"], Ticks((_, position) => Line(position, y, position, y + s.TickLength, "", _theme.TickColor, s.TickWidth))));
		}

		if (_showTitle)
		{
			shapes.Add(XyChartShape.OfTexts(
				["bottom-axis", "title"],
				[new XyChartText(_title, RangeStart + ((RangeEnd - RangeStart) / 2), _rect.Y + _rect.Height - s.TitlePadding - _titleTextHeight, _theme.TitleColor, s.TitleFontSize, 0, "top", "center")]));
		}

		return shapes;
	}

	private List<XyChartShape> TopAxis()
	{
		var shapes = new List<XyChartShape>();
		var s = Settings;
		if (_showAxisLine)
		{
			var y = _rect.Y + _rect.Height - (s.AxisLineWidth / 2);
			shapes.Add(XyChartShape.OfPaths(["top-axis", "axis-line"], [Line(_rect.X, y, _rect.X + _rect.Width, y, "", _theme.AxisLineColor, s.AxisLineWidth)]));
		}

		if (_showLabel)
		{
			var y = _rect.Y + (_showTitle ? _titleTextHeight + (s.TitlePadding * 2) : 0) + s.LabelPadding;
			shapes.Add(XyChartShape.OfTexts(["top-axis", "label"], Ticks((text, position) => new XyChartText(text, position, y, _theme.LabelColor, s.LabelFontSize, 0, "top", "center"))));
		}

		if (_showTick)
		{
			var y = _rect.Y;
			var line = _showAxisLine ? s.AxisLineWidth : 0;
			shapes.Add(XyChartShape.OfPaths(
				["top-axis", "ticks"],
				Ticks((_, position) => Line(position, y + _rect.Height - line, position, y + _rect.Height - s.TickLength - line, "", _theme.TickColor, s.TickWidth))));
		}

		if (_showTitle)
		{
			shapes.Add(XyChartShape.OfTexts(
				["top-axis", "title"],
				[new XyChartText(_title, _rect.X + (_rect.Width / 2), _rect.Y + s.TitlePadding, _theme.TitleColor, s.TitleFontSize, 0, "top", "center")]));
		}

		return shapes;
	}

	private List<T> Ticks<T>(Func<string, double, T> element)
	{
		var texts = TickTexts;
		var list = new List<T>(texts.Count);
		for (var i = 0; i < texts.Count; i++)
		{
			list.Add(element(texts[i], TickPosition(i)));
		}

		return list;
	}

	/// <summary>A path <c>M x1,y1 L x2,y2</c>, with the numbers as JavaScript writes them and <paramref name="end"/> after.</summary>
	internal static XyChartPath Line(double x1, double y1, double x2, double y2, string end, string? stroke, double strokeWidth) =>
		new(
			"M " + JsNumber.ToString(x1) + "," + JsNumber.ToString(y1) + " L " + JsNumber.ToString(x2) + "," + JsNumber.ToString(y2) + end,
			null,
			stroke,
			strokeWidth,
			[new PathPoint(x1, y1), new PathPoint(x2, y2)]);
}

/// <summary><c>BandAxis</c>: an axis of categories, a tick at each.</summary>
internal sealed class XyChartBandAxis(XyChartAxisSettings settings, XyChartAxisTheme theme, IReadOnlyList<string> categories, string title, XyChartTextMeasure measure)
	: XyChartDrawnAxis(settings, theme, title, measure)
{
	private XyChartBandScale? _scale;

	protected override IReadOnlyList<string> TickTexts => categories;

	protected override void RecalculateScale()
	{
		var (start, end) = GetRange();
		_scale = new XyChartBandScale(categories, start, end);
	}

	protected override double TickPosition(int index) => ScaleCategory(categories[index]);

	public override double ScaleCategory(string category) => _scale!.Map(category) ?? GetRange().Start;

	public override double ScaleNumber(double? value) => double.NaN;
}

/// <summary><c>LinearAxis</c>: an axis of numbers, with d3's ticks. On the left the domain runs from the top down.</summary>
internal sealed class XyChartLinearAxis : XyChartDrawnAxis
{
	private readonly double _min;
	private readonly double _max;
	private XyChartLinearScale _scale;
	private List<double> _ticks;
	private string[] _tickTexts;

	public XyChartLinearAxis(XyChartAxisSettings settings, XyChartAxisTheme theme, double min, double max, string title, XyChartTextMeasure measure)
		: base(settings, theme, title, measure)
	{
		_min = min;
		_max = max;
		var (start, end) = GetRange();
		_scale = new XyChartLinearScale(min, max, start, end);
		_ticks = _scale.Ticks();
		_tickTexts = TickTextsOf(_ticks);
	}

	protected override IReadOnlyList<string> TickTexts => _tickTexts;

	protected override void RecalculateScale()
	{
		var (start, end) = GetRange();
		_scale = Position == "left" ? new XyChartLinearScale(_max, _min, start, end) : new XyChartLinearScale(_min, _max, start, end);
		_ticks = _scale.Ticks();
		_tickTexts = TickTextsOf(_ticks);
	}

	protected override double TickPosition(int index) => _scale.Map(_ticks[index]);

	public override double ScaleCategory(string category) => _scale.Map(Number(category));

	public override double ScaleNumber(double? value) => value is { } v ? _scale.Map(v) : double.NaN;

	/// <summary>JavaScript's <c>Number</c> of a category the db wrote from a number.</summary>
	private static double Number(string text) =>
		text switch
		{
			"Infinity" => double.PositiveInfinity,
			"-Infinity" => double.NegativeInfinity,
			_ => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : double.NaN,
		};

	private static string[] TickTextsOf(List<double> ticks)
	{
		var texts = new string[ticks.Count];
		for (var i = 0; i < ticks.Count; i++)
		{
			texts[i] = JsNumber.ToString(ticks[i]);
		}

		return texts;
	}
}
