using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The gantt layout and renderer: the bars, texts, bands, axes, excluded days, today marker and title that
/// <c>ganttRenderer.js</c> draws. The places are mermaid.js 12.3.0's for the same sources on the oracle's 784 pixel
/// page, which the look <c>mermaid</c> draws. Every document goes through <see cref="SvgDocuments.Checked"/>.
/// </summary>
public class GanttRenderTests
{
	private const string Basic = """
		gantt
		    title A Gantt Diagram
		    dateFormat YYYY-MM-DD
		    section Section
		        A task          :a1, 2014-01-01, 30d
		        Another task    :after a1, 20d
		    section Another
		        Task in Another :2014-01-12, 12d
		        another task    :24d
		""";

	private static readonly DateTimeOffset Day = new(2014, 1, 11, 0, 0, 0, TimeSpan.Zero);

	[VerifyTest]
	public void DrawsTheBarsWhereMermaidPutsThem()
	{
		var svg = Render(Basic);
		svg.Should().Contain("viewBox=\"0 0 784 196\"");
		svg.Should().Contain("<rect id=\"mermaid-a1\" rx=\"3\" ry=\"3\" x=\"75\" y=\"50\" width=\"380\" height=\"20\" class=\"task task0 \"/>");
		svg.Should().Contain("<rect id=\"mermaid-task1\" rx=\"3\" ry=\"3\" x=\"455\" y=\"74\" width=\"254\" height=\"20\"");
		svg.Should().Contain("<rect id=\"mermaid-task3\" rx=\"3\" ry=\"3\" x=\"367\" y=\"122\" width=\"304\"");
		svg.Should().Contain("x=\"0\" y=\"48\" width=\"746.5\" height=\"24\" class=\"section section0\"");
		svg.Should().Contain("class=\"section section1\"");
		svg.Should().Contain("<text id=\"mermaid-a1-text\" font-size=\"11\" x=\"265\" y=\"63.5\" class=\" taskText taskText0  width-");
		svg.Should().Contain("<text x=\"392\" y=\"25\" class=\"titleText\">A Gantt Diagram</text>");
		svg.Should().Contain("class=\"sectionTitle sectionTitle0\"><tspan alignment-baseline=\"central\" x=\"10\">Section</tspan>");
	}

	[VerifyTest]
	public void DrawsTheAxisTicksD3Picks()
	{
		var svg = Render(Basic);
		svg.Should().Contain("<g class=\"grid\" transform=\"translate(75, 146)\"");
		svg.Should().Contain("d=\"M0.5,-111V0.5H634.5V-111\"");
		svg.Should().Contain("transform=\"translate(51.5,0)\"><line stroke=\"currentColor\" y2=\"-111\"/><text fill=\"#000\" y=\"3\" dy=\"1em\"");
		svg.Should().Contain(">2014-01-05</text>");
		svg.Should().Contain(">2014-02-16</text>");
		Count(svg, "class=\"tick\"").Should().Be(7);

		var formatted = Render(Basic.Replace("dateFormat YYYY-MM-DD", "dateFormat YYYY-MM-DD\n    axisFormat %d/%m\n    tickInterval 2week", StringComparison.Ordinal));
		formatted.Should().Contain(">12/01</text>");
		formatted.Should().Contain(">26/01</text>");
		formatted.Should().Contain(">09/02</text>");
		Count(formatted, "class=\"tick\"").Should().Be(3);
	}

	[VerifyTest]
	public void TheTodayMarkerComesFromTheRenderOptions()
	{
		var svg = Render(Basic);
		svg.Should().Contain("<line x1=\"202\" x2=\"202\" y1=\"25\" y2=\"171\" class=\"today\"/>");
		svg.Should().Be(Render(Basic), $"the same time draws the same chart");
		var later = Render(Basic, new DateTimeOffset(2014, 2, 10, 0, 0, 0, TimeSpan.Zero));
		later.Should().Contain("<line x1=\"582\" x2=\"582\"");

		var off = Render(Basic.Replace("dateFormat YYYY-MM-DD", "dateFormat YYYY-MM-DD\n    todayMarker off", StringComparison.Ordinal));
		off.Should().NotContain("class=\"today\"");

		var styled = Render(Basic.Replace("dateFormat YYYY-MM-DD", "dateFormat YYYY-MM-DD\n    todayMarker stroke-width:5px,stroke:#0f0", StringComparison.Ordinal));
		styled.Should().Contain("class=\"today stm-style-0\"");
		styled.Should().Contain("#mermaid line.stm-style-0{stroke-width:5px;stroke:rgb(0, 255, 0);}");
	}

	[VerifyTest]
	public void TurnsAMilestoneAndDrawsAVerticalMarker()
	{
		var svg = Render("""
			gantt
			    dateFormat YYYY-MM-DD
			    section S
			        Work      :w1, 2014-01-01, 10d
			        Done      :milestone, m1, 2014-01-11, 0d
			        Freeze    :vert, v1, 2014-01-05, 0d
			""");
		svg.Should().Contain("class=\"task milestone  task0 \"");
		svg.Should().Contain("rotate(45) scale(0.8,0.8)");
		svg.Should().Contain("milestoneText");
		svg.Should().Contain("class=\"task vert  task0 \"");
		svg.Should().Contain("y=\"35\" width=\"1.6\" height=\"88\"");
		svg.Should().Contain("vertText");
	}

	[VerifyTest]
	public void CompactModeSharesRowsAndExcludedDaysAreShaded()
	{
		var compact = Render("""
			---
			displayMode: compact
			---
			gantt
			    dateFormat YYYY-MM-DD
			    section Section
			    A task           :a1, 2014-01-01, 30d
			    Another task     :a2, 2014-01-20, 25d
			    Another one      :a3, 2014-02-10, 20d
			""");
		compact.Should().Contain("viewBox=\"0 0 784 148\"");
		compact.Should().Contain("id=\"mermaid-a3\" rx=\"3\" ry=\"3\" x=\"498\" y=\"50\" width=\"211\"");
		compact.Should().Contain("id=\"mermaid-a2\" rx=\"3\" ry=\"3\" x=\"276\" y=\"74\"");

		var excluded = Render("""
			gantt
			    dateFormat YYYY-MM-DD
			    excludes weekends
			    section S
			        Work :w1, 2014-01-01, 10d
			        More :w2, after w1, 3d
			""");
		excluded.Should().Contain("id=\"mermaid-exclude-2014-01-04\"");
		Count(excluded, "class=\"exclude-range\"").Should().BeGreaterThanOrEqualTo(2);
	}

	[VerifyTest]
	public void AnExcludedDayInAFormatDayjsCannotWriteRefusesTheChart()
	{
		// mermaid.js's drawExcludeDays formats each day in the dateFormat, and dayjs throws on its w token.
		const string Source = """
			gantt
			  dateFormat  YYYY-MM-DD HH:with:ss
			  excludes    weekends
			  weekend friday
			  section     Section
			  A task      :a1, 2025-07-04 20:30:30, 2025-07-08 10:30:30
			  Another task:after a1, 20h
			""";
		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(Source, new RenderOptions { Look = "mermaid", Now = Day }));
	}

	private static string Render(string source, DateTimeOffset? now = null) =>
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid", Now = now ?? Day }));

	private static int Count(string text, string part)
	{
		var count = 0;
		for (var at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
		{
			count++;
		}

		return count;
	}
}
