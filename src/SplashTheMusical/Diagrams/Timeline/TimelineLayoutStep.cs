// Upstream: packages/mermaid/src/diagrams/timeline/timelineRenderer.ts
// Upstream: packages/mermaid/src/diagrams/timeline/timelineRendererVertical.ts
// Upstream: packages/mermaid/src/diagrams/timeline/svgDraw.js
using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// The arithmetic of <c>draw</c>, <c>drawTasks</c> and <c>drawEvents</c> in <c>timelineRenderer.ts</c> for <c>LR</c>
/// and in <c>timelineRendererVertical.ts</c> for <c>TD</c>, with <c>drawNode</c> and <c>getVirtualNodeHeight</c> of
/// <c>svgDraw.js</c>, and the viewBox of <c>setupGraphViewbox</c>.
/// </summary>
/// <remarks>
/// <para>
/// Both renderers size the periods from <c>getVirtualNodeHeight</c> of the period's task object rather than its text,
/// so every period is at least as high as the text <c>[object Object]</c>. A node is as high as its text's box, half a
/// line of <c>fontSize</c> and its padding, and no lower than the height it is given.
/// </para>
/// <para>
/// The node text is measured in the root font, and in a redux theme's <c>fontWeight</c> once the node has its section
/// class, which <c>getVirtualNodeHeight</c>'s text does not have. The <c>TD</c> renderer calls <c>initGraphics</c>
/// without the SVG's id and its lines name <c>url(#arrowhead)</c>, so its lines have no arrowheads and STM writes no
/// marker for them.
/// </para>
/// </remarks>
internal static class TimelineLayoutStep
{
	private const string TaskObjectText = "[object Object]";
	private const string DefaultFamily = "\"trebuchet ms\", verdana, arial, sans-serif";

	public static TimelineLayout Run(TimelineDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	/// <summary>The task of <c>timelineDb.getTasks</c>: a period with the section before it.</summary>
	private readonly struct Task(string section, TimelinePeriod period)
	{
		public string Section { get; } = section;

		public TimelinePeriod Period { get; } = period;
	}

	private sealed class Step
	{
		private readonly TimelineDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly MermaidConfig _config;
		private readonly ITextMeasurer _measurer;
		private readonly FontSpec _font;
		private readonly FontSpec _nodeFont;
		private readonly double _configFontSize;
		private readonly double _leftMargin;
		private readonly bool _redux;
		private readonly bool _neo;
		private readonly double _colorLimit;
		private readonly List<string> _sections;
		private readonly List<Task> _tasks = [];
		private readonly List<TimelinePart> _parts = [];
		private int _nodeCount;
		private int _titleAt;

		public Step(TimelineDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_config = context.Config;
			_measurer = context.TextMeasurer;
			var family = (ThemeString(_config, "fontFamily") ?? _config.FontFamily ?? DefaultFamily).TrimEnd(';');
			var size = ParseFontSize(ThemeString(_config, "fontSize")) ?? _config.FontSize ?? 16;
			_font = new FontSpec(family, size);
			_redux = _config.Theme is not null && _config.Theme.Contains("redux", StringComparison.Ordinal);
			_neo = _config.Look == "neo";
			_nodeFont = _font;
			if (_redux)
			{
				_nodeFont = _font with { Weight = FontWeight(ThemeValue(_config, "fontWeight")) };
			}

			_configFontSize = _config.FontSize ?? 16;
			_leftMargin = _config.Timeline.LeftMargin ?? 50;
			_colorLimit = ThemeValue(_config, "THEME_COLOR_LIMIT") is { Kind: MermaidValueKind.Number } limit ? limit.Number : 12;
			_sections = new List<string>(document.Sections.Count);
			foreach (var section in document.Sections)
			{
				_sections.Add(section.Text);
			}

			foreach (var period in document.Periods)
			{
				_tasks.Add(new Task("", period));
			}

			foreach (var section in document.Sections)
			{
				foreach (var period in section.Periods)
				{
					_tasks.Add(new Task(section.Text, period));
				}
			}
		}

		public TimelineLayout Run()
		{
			var vertical = _document.Direction.HasValue && _document.Direction.Value == TimelineDirection.TopDown;
			var title = Title();
			var titleBox = vertical ? Vertical(title) : Horizontal(title);
			var bounds = Bounds(_parts);
			if (titleBox is { } box)
			{
				bounds = bounds.Union(box.Left, box.Top, box.Right, box.Bottom);
			}

			var padding = _config.Timeline.Padding ?? 50;
			var useMaxWidth = _config.Timeline.UseMaxWidth ?? false;
			var (x, y, width, height) = bounds.Box;
			var theme = _config.Theme;
			var gradient = _neo && ThemeValue(_config, "useGradient") is { Kind: MermaidValueKind.Boolean, Boolean: true } && theme != "neutral"
				? (ThemeString(_config, "gradientStart") ?? "undefined", ThemeString(_config, "gradientStop") ?? "undefined")
				: ((string, string)?)null;
			var dark = theme is not null && theme.Contains("dark", StringComparison.Ordinal);
			return new TimelineLayout(width + (padding * 2), useMaxWidth ? null : height + (padding * 2), new SvgViewBox(x - padding, y - padding, width + (2 * padding), height + (2 * padding)))
			{
				Parts = _parts,
				HasMarker = !vertical,
				Gradient = gradient,
				DropShadow = _neo && _redux && _parts.Exists(p => p is TimelineNode) ? (dark ? "#FFFFFF" : "#000000", dark ? "0.2" : "0.06") : null,
				Title = titleBox,
				TitleAt = _titleAt,
			};
		}

		/// <summary><c>timelineRenderer.ts</c>'s <c>draw</c>, up to the title; then the title and the axis.</summary>
		private TimelineTitle? Horizontal(string title)
		{
			var masterX = 50 + _leftMargin;
			var masterY = 50.0;
			const double SectionBeginY = 50;
			var maxSectionHeight = 0.0;
			foreach (var section in _sections)
			{
				maxSectionHeight = Math.Max(maxSectionHeight, VirtualHeight(section, 150, 20) + 20);
			}

			var maxTaskHeight = 0.0;
			var maxEventLineLength = 0.0;
			foreach (var task in _tasks)
			{
				maxTaskHeight = Math.Max(maxTaskHeight, VirtualHeight(TaskObjectText, 150, 20) + 20);
				var length = 0.0;
				foreach (var e in task.Period.Events)
				{
					length += VirtualHeight(e, 150, 20);
				}

				if (task.Period.Events.Count > 0)
				{
					length += (task.Period.Events.Count - 1) * 10;
				}

				maxEventLineLength = Math.Max(maxEventLineLength, length);
			}

			var hasSections = _sections.Count > 0;
			if (hasSections)
			{
				for (var sectionNumber = 0; sectionNumber < _sections.Count; sectionNumber++)
				{
					var section = _sections[sectionNumber];
					var tasks = _tasks.FindAll(t => t.Section == section);
					Node(TimelineNodeKind.Section, section, section, sectionNumber, (200 * Math.Max(tasks.Count, 1)) - 50, 20, maxSectionHeight, false, null, masterX, SectionBeginY).Owner = TimelineAnimation.SectionId(sectionNumber);
					masterY += maxSectionHeight + 50;
					if (tasks.Count > 0)
					{
						HorizontalTasks(tasks, sectionNumber, masterX, masterY, maxTaskHeight, maxEventLineLength, false);
					}

					masterX += 200 * Math.Max(tasks.Count, 1);
					masterY = SectionBeginY;
				}
			}
			else
			{
				HorizontalTasks(_tasks, 0, masterX, masterY, maxTaskHeight, maxEventLineLength, true);
			}

			var box = Bounds(_parts).Box;
			TimelineTitle? drawn = null;
			if (title.Length > 0)
			{
				drawn = TitleText(title, _neo ? (box.X * 2) + _leftMargin : (box.Width / 2) - _leftMargin);
			}

			var depthY = hasSections ? maxSectionHeight + maxTaskHeight + 150 : maxTaskHeight + 100;
			_titleAt = _parts.Count;
			_parts.Add(new TimelineLine { X1 = _leftMargin, Y1 = depthY, X2 = box.Width + (3 * _leftMargin), Y2 = depthY, StrokeWidth = 4, Arrow = true });
			return drawn;
		}

		private void HorizontalTasks(List<Task> tasks, int sectionColor, double masterX, double masterY, double maxTaskHeight, double maxEventLineLength, bool withoutSections)
		{
			foreach (var task in tasks)
			{
				var first = _parts.Count;
				var node = Node(TimelineNodeKind.Period, task.Period.Text, task.Period.Text, sectionColor, 150, 20, maxTaskHeight, false, "taskWrapper", masterX, masterY);
				maxTaskHeight = Math.Max(maxTaskHeight, node.Height);
				_parts.Add(new TimelineLine
				{
					X1 = masterX + (190 / 2),
					Y1 = masterY + maxTaskHeight,
					X2 = masterX + (190 / 2),
					Y2 = masterY + maxTaskHeight + 100 + maxEventLineLength + 100,
					StrokeWidth = 2,
					Dashed = true,
					Arrow = true,
				});
				var eventY = masterY + 200;
				foreach (var e in task.Period.Events)
				{
					var drawn = Node(TimelineNodeKind.Event, e, e, sectionColor, 150, 20, 50, true, "eventWrapper", masterX, eventY);
					eventY += 10 + drawn.Height;
				}

				Own(first, task);

				masterX += 200;
				if (withoutSections && !(_config.Timeline.DisableMulticolor ?? false))
				{
					sectionColor++;
				}
			}
		}

		/// <summary><c>timelineRendererVertical.ts</c>'s <c>draw</c>, with the axis first, as <c>lower</c> moves it.</summary>
		private TimelineTitle? Vertical(string title)
		{
			const double NodeWidth = 200;
			const double NodePadding = 5;
			const double EventWidth = NodeWidth + 100;
			const double EventSpacing = 10;
			const double SectionTaskGap = 20;
			const double TaskAxisGap = 20;
			const double TaskVerticalGap = 30;
			const double EventAxisGap = 50;
			const double LeftWidth = NodeWidth + (NodePadding * 2) + TaskAxisGap;
			const double RightWidth = EventWidth + (NodePadding * 2) + EventAxisGap;

			var masterX = 50 + _leftMargin;
			var masterY = 50.0;
			const double ContentTopY = 50;
			var hasSections = _sections.Count > 0;
			var timelineX = masterX + LeftWidth;
			var sectionWidth = Math.Max(50, LeftWidth + RightWidth - (NodePadding * 2));
			var maxSectionHeight = 0.0;
			foreach (var section in _sections)
			{
				maxSectionHeight = Math.Max(maxSectionHeight, VirtualHeight(section, sectionWidth, NodePadding));
			}

			var maxTaskHeight = 0.0;
			var maxEventStackHeight = 0.0;
			foreach (var task in _tasks)
			{
				maxTaskHeight = Math.Max(maxTaskHeight, VirtualHeight(TaskObjectText, NodeWidth, NodePadding));
				var stack = 0.0;
				foreach (var e in task.Period.Events)
				{
					stack += VirtualHeight(e, EventWidth, NodePadding);
				}

				if (task.Period.Events.Count > 0)
				{
					stack += (task.Period.Events.Count - 1) * EventSpacing;
				}

				maxEventStackHeight = Math.Max(maxEventStackHeight, stack);
			}

			var axis = new TimelineLine { X1 = timelineX, Y1 = 0, X2 = timelineX, Y2 = 0, StrokeWidth = 4 };
			_parts.Add(axis);
			var taskSpacing = Math.Max(maxTaskHeight, maxEventStackHeight) + TaskVerticalGap;

			void Tasks(List<Task> tasks, int sectionColor, double y, bool withoutSections)
			{
				var taskHeight = maxTaskHeight;
				foreach (var task in tasks)
				{
					var first = _parts.Count;
					var node = Node(TimelineNodeKind.Period, task.Period.Text, task.Period.Text, sectionColor, NodeWidth, NodePadding, taskHeight, false, "taskWrapper", 0, y);
					node.X = timelineX - TaskAxisGap - node.Width;
					taskHeight = Math.Max(taskHeight, node.Height);
					var currentY = y;
					var eventsX = timelineX + EventAxisGap;
					foreach (var e in task.Period.Events)
					{
						var drawn = Node(TimelineNodeKind.Event, e, e, sectionColor, EventWidth, NodePadding, 0, false, "eventWrapper", eventsX, currentY);
						var lineY = currentY + (drawn.Height / 2);
						_parts.Add(new TimelineLine { X1 = timelineX, Y1 = lineY, X2 = eventsX, Y2 = lineY, StrokeWidth = 2, Dashed = true });
						currentY += drawn.Height + EventSpacing;
					}

					Own(first, task);
					y += taskSpacing;
					if (withoutSections && !(_config.Timeline.DisableMulticolor ?? false))
					{
						sectionColor++;
					}
				}
			}

			if (hasSections)
			{
				for (var sectionNumber = 0; sectionNumber < _sections.Count; sectionNumber++)
				{
					var section = _sections[sectionNumber];
					var tasks = _tasks.FindAll(t => t.Section == section);
					var node = Node(TimelineNodeKind.Section, section, section, sectionNumber, sectionWidth, NodePadding, maxSectionHeight, false, null, timelineX - LeftWidth, masterY);
					node.Owner = TimelineAnimation.SectionId(sectionNumber);
					if (tasks.Count > 0)
					{
						Tasks(tasks, sectionNumber, masterY + node.Height + SectionTaskGap, false);
					}

					masterY += node.Height + SectionTaskGap + (taskSpacing * Math.Max(tasks.Count, 1)) - (tasks.Count > 0 ? TaskVerticalGap * 2 : 0);
				}
			}
			else
			{
				Tasks(_tasks, 0, masterY, true);
			}

			var bounds = Bounds(_parts, axis);
			_titleAt = _parts.Count;
			TimelineTitle? drawn = null;
			if (title.Length > 0)
			{
				drawn = TitleText(title, (bounds.Box.Width / 2) - _leftMargin);
				bounds = bounds.Union(drawn.Left, drawn.Top, drawn.Right, drawn.Bottom);
			}

			var box = bounds.Box;
			axis.Y1 = ContentTopY - (_configFontSize * 2);
			axis.Y2 = box.Y + box.Height + ((_configFontSize * 0.5) + 20);
			return drawn;
		}

		/// <summary>Gives the parts from <paramref name="first"/> on, a period's node, its events and its lines, the period's animation id.</summary>
		private void Own(int first, Task task)
		{
			var at = 0;
			while (_tasks[at].Period != task.Period || _tasks[at].Section != task.Section)
			{
				at++;
			}

			var owner = TimelineAnimation.PeriodId(at - TimelineAnimation.Undrawn(_document));
			for (var i = first; i < _parts.Count; i++)
			{
				_parts[i].Owner = owner;
			}
		}

		/// <summary><c>drawNode</c>: the node, which the caller's wrapper places at <paramref name="x"/> and <paramref name="y"/>.</summary>
		private TimelineNode Node(TimelineNodeKind kind, string label, string text, int fullSection, double width, double padding, double maxHeight, bool isEvent, string? wrapper, double x, double y)
		{
			var measured = TimelineText.Of(text, width, _measurer, _nodeFont, _context.Checkpoint);
			var height = Math.Max(measured.Height + (_configFontSize * 1.1 * 0.5) + padding, maxHeight);
			var nodeWidth = width + (2 * padding);
			var node = new TimelineNode
			{
				Kind = kind,
				Label = label,
				WrapperClass = wrapper,
				X = x,
				Y = y,
				Section = JsNumber.ToString((fullSection % _colorLimit) - 1),
				Number = _nodeCount++,
				Width = nodeWidth,
				Height = height,
				Square = _redux,
				Neo = _neo,
				TextX = nodeWidth / 2,
				TextY = _redux ? (isEvent ? (padding / 2) + 3 : padding) : padding / 2,
				Text = measured,
			};
			_parts.Add(node);
			return node;
		}

		/// <summary><c>getVirtualNodeHeight</c>: the height of the text without the node's section class, its half line and its padding.</summary>
		private double VirtualHeight(string text, double width, double padding) =>
			TimelineText.Of(text, width, _measurer, _font, _context.Checkpoint).Height + (_configFontSize * 1.1 * 0.5) + padding;

		/// <summary>The title text at <c>y="20"</c>, <c>font-size: 4ex</c> of the root font, in bold, and its box.</summary>
		private TimelineTitle TitleText(string title, double x)
		{
			var xHeight = _measurer.Measure("x", _font).XHeight;
			var size = 4 * (xHeight > 0 ? xHeight : _font.Size / 2);
			var font = _font with { Size = size, Weight = 700 };
			var width = TimelineText.Width(title, _measurer, font);
			var metrics = _measurer.Measure("x", font);
			var ink = 0.0;
			foreach (var c in title)
			{
				ink = Math.Max(ink, TimelineText.InkDescent(c) * size);
			}

			const double Y = 20;
			return new TimelineTitle(TimelineText.Shown(title), x, Y, size, x, Y - JsMath.Round(metrics.Ascent), x + width, Y + Math.Max(JsMath.Round(metrics.Descent), ink));
		}

		/// <summary>The title of the db: the <c>title</c> statement's text after <c>setDiagramTitle</c>'s <c>sanitizeText</c>.</summary>
		private string Title() =>
			_context.OwnTitle(_document.DiagramTitle) is { Length: > 0 } title ? FlowchartLabels.Sanitized(title) : "";

		/// <summary>The <c>getBBox</c> of the parts: each node's background and text, and each line, but <paramref name="skip"/>.</summary>
		private static TimelineBounds Bounds(List<TimelinePart> parts, TimelinePart? skip = null)
		{
			var bounds = default(TimelineBounds);
			foreach (var part in parts)
			{
				if (ReferenceEquals(part, skip))
				{
					continue;
				}

				switch (part)
				{
					case TimelineNode node:
						bounds = bounds.Union(node.X, node.Y, node.X + node.Width, node.Y + node.Height);
						if (!node.Text.IsEmpty)
						{
							var left = node.X + node.TextX;
							var top = node.Y + node.TextY;
							bounds = bounds.Union(left + node.Text.Left, top + node.Text.Top, left + node.Text.Right, top + node.Text.Bottom);
						}

						break;
					case TimelineLine line:
						bounds = bounds.Union(Math.Min(line.X1, line.X2), Math.Min(line.Y1, line.Y2), Math.Max(line.X1, line.X2), Math.Max(line.Y1, line.Y2));
						break;
				}
			}

			return bounds;
		}
	}

	/// <summary>A box that grows by each box it is given, from none.</summary>
	private readonly struct TimelineBounds(bool any, double left, double top, double right, double bottom)
	{
		public bool Any { get; } = any;

		public double Left { get; } = left;

		public double Top { get; } = top;

		public double Right { get; } = right;

		public double Bottom { get; } = bottom;

		public (double X, double Y, double Width, double Height) Box => Any ? (Left, Top, Right - Left, Bottom - Top) : (0, 0, 0, 0);

		public TimelineBounds Union(double left, double top, double right, double bottom) => Any
			? new(true, Math.Min(Left, left), Math.Min(Top, top), Math.Max(Right, right), Math.Max(Bottom, bottom))
			: new(true, left, top, right, bottom);
	}

	/// <summary>A CSS <c>font-weight</c> of the theme: a number, <c>bold</c> or <c>normal</c>.</summary>
	private static int FontWeight(MermaidValue? value) => value switch
	{
		{ Kind: MermaidValueKind.Number } number when number.Number is >= 1 and <= 1000 => (int)number.Number,
		{ Kind: MermaidValueKind.String } text when text.String.Trim() == "bold" => 700,
		{ Kind: MermaidValueKind.String } text when int.TryParse(text.String.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var weight) && weight is >= 1 and <= 1000 => weight,
		_ => 400,
	};

	internal static MermaidValue? ThemeValue(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables.Entries.TryGetValue(name, out var value) ? value : null;

	internal static string? ThemeString(MermaidConfig config, string name)
	{
		var themed = ThemeValue(config, name);
		return themed switch
		{
			{ Kind: MermaidValueKind.String } value => value.String,
			{ Kind: MermaidValueKind.Number } value => JsNumber.ToString(value.Number),
			_ => null,
		};
	}

	/// <summary>The number at the start of a size such as <c>16px</c>.</summary>
	private static double? ParseFontSize(string? text)
	{
		if (text is null)
		{
			return null;
		}

		var span = text.AsSpan().Trim();
		var end = 0;
		while (end < span.Length && (char.IsAsciiDigit(span[end]) || span[end] == '.'))
		{
			end++;
		}

		return end > 0 && double.TryParse(span[..end], NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;
	}
}
