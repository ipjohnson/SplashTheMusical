using InauguralSwim;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// The names of the categories under a chart. They wrap in their own room, turn when they do not fit there, and are left
/// out at even steps when there is no room for a turned one either.
/// </summary>
internal sealed class XyChartNames
{
	/// <summary>The room between two names beside each other.</summary>
	private const double Gap = 8;

	/// <summary>The room between the lines of two turned names.</summary>
	private const double TurnedGap = 3;
	private const double WidestTurned = 180;
	private const int MostLines = 3;
	private const int MostLinesBeforeTurning = 6;

	/// <summary>The fewest names that stand level when others are left out. Under it the names turn.</summary>
	private const int FewestLevel = 5;

	private XyChartNames(List<List<string>> lines, int every, double angle)
	{
		Lines = lines;
		Every = every;
		Angle = angle;
	}

	/// <summary>The lines of each name, which has none when it is blank or left out.</summary>
	public List<List<string>> Lines { get; }

	/// <summary>1 when every name is drawn, 2 for every second one, and so on.</summary>
	public int Every { get; }

	/// <summary>The turn in degrees, clockwise, or 0. A name turned to the left ends under its category, and one turned to the right starts there.</summary>
	public double Angle { get; }

	/// <summary>How far the names reach down from their top.</summary>
	public double Height { get; private set; }

	/// <summary>How far they reach left of the axis.</summary>
	public double Left { get; private set; }

	/// <summary>How far they reach right of the axis.</summary>
	public double Right { get; private set; }

	/// <param name="first">The place of the first category on an axis of <paramref name="length"/>.</param>
	/// <param name="spacing">The room between two categories.</param>
	/// <param name="rotation">The turn the config asks for, or 0.</param>
	public static XyChartNames Of(List<string> names, double first, double spacing, double length, double rotation, in FontSpec font, double lineHeight, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		var fitted = new Fitter(names, spacing, font, lineHeight, measurer, checkpoint).Fit(rotation);
		fitted.Measure(first, spacing, length, font, lineHeight, measurer);
		return fitted;
	}

	/// <summary>The box of a turned or level name around its place at the top of the names.</summary>
	/// <param name="height">The height of the name's lines.</param>
	private (double Left, double Right, double Bottom) Reach(double width, double height)
	{
		if (Angle == 0)
		{
			return (width / 2, width / 2, height);
		}

		var radians = Angle * Math.PI / 180;
		var (sin, cos) = (Math.Abs(JsMath.Sin(radians)), JsMath.Cos(radians));
		var (along, across) = ((width * cos) + (height / 2 * sin), height / 2 * sin);
		return Angle < 0 ? (along, across, (width * sin) + (height * cos)) : (across, along, (width * sin) + (height * cos));
	}

	private void Measure(double first, double spacing, double length, in FontSpec font, double lineHeight, ITextMeasurer measurer)
	{
		for (var i = 0; i < Lines.Count; i++)
		{
			if (Lines[i].Count == 0)
			{
				continue;
			}

			var (left, right, bottom) = Reach(WrappedText.Widest(Lines[i], font, measurer), Lines[i].Count * lineHeight);
			var at = first + (i * spacing);
			Left = Math.Max(Left, left - at);
			Right = Math.Max(Right, at + right - length);
			Height = Math.Max(Height, bottom);
		}
	}

	private sealed class Fitter
	{
		private readonly List<string> _names;
		private readonly double _spacing;
		private readonly FontSpec _font;
		private readonly double _lineHeight;
		private readonly ITextMeasurer _measurer;
		private readonly Checkpoint _checkpoint;

		/// <summary>The width of the widest name on one line.</summary>
		private readonly double _widest;

		/// <summary>The width of the widest word.</summary>
		private readonly double _widestWord;

		public Fitter(List<string> names, double spacing, in FontSpec font, double lineHeight, ITextMeasurer measurer, Checkpoint checkpoint)
		{
			_names = names;
			_spacing = spacing;
			_font = font;
			_lineHeight = lineHeight;
			_measurer = measurer;
			_checkpoint = checkpoint;
			foreach (var name in names)
			{
				checkpoint.Check();
				foreach (var line in WrappedText.Lines(name, double.PositiveInfinity, font, measurer, checkpoint))
				{
					_widest = Math.Max(_widest, measurer.Measure(line, font).Width);
				}

				foreach (var word in name.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries))
				{
					_widestWord = Math.Max(_widestWord, measurer.Measure(word, font).Width);
				}
			}
		}

		public XyChartNames Fit(double rotation)
		{
			if (rotation != 0)
			{
				return Turned(rotation, Wrapped(WidestTurned), true)!;
			}

			var room = _spacing - Gap;
			if (_widestWord <= room)
			{
				var wrapped = Wrapped(room);
				var lines = Most(wrapped);
				if (lines <= MostLines)
				{
					return new XyChartNames(wrapped, 1, 0);
				}

				if (_widest > WidestTurned && lines <= MostLinesBeforeTurning)
				{
					return new XyChartNames(wrapped, 1, 0);
				}
			}

			var narrow = Wrapped(WidestTurned);
			if (Turned(-45, narrow, false) is { } turned)
			{
				return turned;
			}

			if (Turned(-90, narrow, false) is { } upright)
			{
				return upright;
			}

			var every = (int)Math.Ceiling((_widest + Gap) / _spacing);
			if (_widest <= WidestTurned && (_names.Count + every - 1) / every >= FewestLevel)
			{
				return new XyChartNames(Kept(narrow, every), every, 0);
			}

			return Turned(-45, narrow, true)!;
		}

		/// <summary>The names turned, or <c>null</c> when they do not fit beside each other and none may be left out.</summary>
		private XyChartNames? Turned(double angle, List<List<string>> lines, bool thin)
		{
			var room = _spacing * Math.Abs(JsMath.Sin(angle * Math.PI / 180));
			var need = (Most(lines) * _lineHeight) + TurnedGap;

			// Names that are hardly turned stand beside each other as level ones do.
			var level = _spacing * JsMath.Cos(angle * Math.PI / 180);
			if (need <= room || _widest + Gap <= level)
			{
				return new XyChartNames(lines, 1, angle);
			}

			if (!thin)
			{
				return null;
			}

			var every = (int)Math.Ceiling(Math.Min(need / room, (_widest + Gap) / Math.Max(level, 1e-6)));
			return new XyChartNames(Kept(lines, every), every, angle);
		}

		private List<List<string>> Wrapped(double width)
		{
			var wrapped = new List<List<string>>(_names.Count);
			foreach (var name in _names)
			{
				_checkpoint.Check();
				wrapped.Add(WrappedText.Lines(name, width, _font, _measurer, _checkpoint));
			}

			return wrapped;
		}

		private static int Most(List<List<string>> lines)
		{
			var most = 1;
			foreach (var name in lines)
			{
				most = Math.Max(most, name.Count);
			}

			return most;
		}

		private static List<List<string>> Kept(List<List<string>> lines, int every)
		{
			var kept = new List<List<string>>(lines.Count);
			for (var i = 0; i < lines.Count; i++)
			{
				kept.Add(i % every == 0 ? lines[i] : []);
			}

			return kept;
		}
	}
}
