using System.Xml.Linq;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The sequence renderer: the elements, classes and markers <c>svgDraw.js</c> and <c>drawMessage</c> write, their
/// order, and the stylesheet of each theme. Every document goes through <see cref="SvgDocuments.Checked"/>.
/// </summary>
public class SequenceRenderTests
{
	private static readonly string[] ThemeNames =
		["base", "dark", "default", "forest", "neutral", "neo", "neo-dark", "redux", "redux-dark", "redux-color", "redux-dark-color"];

	[VerifyTest]
	public void EachParticipantTypeDrawsItsShapeAndLifeline()
	{
		var svg = Render("""
			sequenceDiagram
			participant P
			actor A
			participant B@{ "type": "boundary" }
			participant C@{ "type": "control" }
			participant E@{ "type": "entity" }
			participant D@{ "type": "database" }
			participant S@{ "type": "collections" }
			participant Q@{ "type": "queue" }
			P->>Q: hi
			""", look: "classic");

		// One lifeline per participant, numbered in order.
		for (var i = 0; i < 8; i++)
		{
			svg.Should().Contain($"<line id=\"actor{i}\"", $"lifeline {i}");
		}

		foreach (var type in new[] { "participant", "actor", "boundary", "control", "entity", "database", "collections", "queue" })
		{
			svg.Should().Contain($"data-type=\"{type}\"", $"{type}");
		}

		Count(svg, "class=\"actor actor-top\"").Should().BeGreaterThanOrEqualTo(2);
		Count(svg, "class=\"actor actor-bottom\"").Should().BeGreaterThanOrEqualTo(2);
		svg.Should().Contain("id=\"actor-man-torso1\"");
		svg.Should().Contain("id=\"actor-man-arms2\"");
		svg.Should().Contain("id=\"mermaid-filled-head-control\"");
		svg.Should().Contain(" a ", $"the cylinders are arcs");

		// Classic draws the entity and boundary figures moved down, and the stacked rect of collections.
		svg.Should().Contain("transform=\"translate(0, 21)\"");
		svg.Should().Contain("transform=\"translate(0, 6)\"");
		svg.Should().Contain("class=\"actor\"");
		var drawing = svg[svg.IndexOf("</style>", StringComparison.Ordinal)..];
		drawing.Should().NotContain("data-look");
		drawing.Should().NotContain("drop-shadow");
	}

	/// <summary>
	/// <c>drawRect</c> writes <c>name</c> on the top and bottom rect of a participant and on both rects of a collections.
	/// A queue and a database draw no rect, and the figures put their name on a group.
	/// </summary>
	[VerifyTest]
	[Row("")]
	[Row("classic")]
	[Row("neo")]
	public void AParticipantsTopAndBottomRectsCarryItsName(string look)
	{
		const string Source = """
			sequenceDiagram
			participant Alice
			participant S@{ "type": "collections" }
			participant Q@{ "type": "queue" }
			participant D@{ "type": "database" }
			actor A
			Alice->>S: hi
			""";
		string[] expected = ["Alice actor-bottom", "Alice actor-top", "S actor-bottom", "S actor-top", "S stacked", "S stacked"];
		var attributes = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes });
		var text = look.Length == 0 ? Source : $"%%{{init: {{\"look\": \"{look}\", \"theme\": \"default\"}}}}%%\n" + Source;
		foreach (var svg in new[] { Render(Source, look.Length == 0 ? null : look), SvgDocuments.Checked(attributes.RenderSvg(text, new RenderOptions { Look = "mermaid" })) })
		{
			var named = XDocument.Parse(svg).Descendants()
				.Where(e => e.Name.LocalName == "rect" && e.Attribute("name") is not null)
				.Select(e => $"{(string?)e.Attribute("name")} {Position((string?)e.Attribute("class"))}")
				.Order(StringComparer.Ordinal)
				.ToList();
			VerifyEquivalent(named, expected.ToList());
		}
	}

	[VerifyTest]
	public void TheGroupsMermaidLowersComeFirst()
	{
		var svg = Render("""
			sequenceDiagram
			box Aqua Team
			participant A
			end
			participant B
			rect rgb(200, 150, 255)
			A->>B: hi
			end
			""");
		var box = svg.IndexOf("fill=\"Aqua\"", StringComparison.Ordinal);
		var background = svg.IndexOf("fill=\"rgb(200, 150, 255)\"", StringComparison.Ordinal);
		var footer = svg.IndexOf("actor actor-bottom", StringComparison.Ordinal);
		var top = svg.IndexOf("actor actor-top", StringComparison.Ordinal);
		var markers = svg.IndexOf("id=\"mermaid-arrowhead\"", StringComparison.Ordinal);
		var message = svg.IndexOf("class=\"messageLine0\"", StringComparison.Ordinal);
		box.Should().BeLessThan(background);
		background.Should().BeLessThan(footer);
		footer.Should().BeLessThan(top);
		top.Should().BeLessThan(markers);
		markers.Should().BeLessThan(message);

		// The last participant is lowered last, so it comes first.
		svg.IndexOf("id=\"actor1\"", StringComparison.Ordinal).Should().BeLessThan(svg.IndexOf("id=\"actor0\"", StringComparison.Ordinal));
		svg.Should().Contain(">Team</tspan>");
	}

	[VerifyTest]
	[Row("->>", "messageLine0", null, "arrowhead")]
	[Row("-->>", "messageLine1", null, "arrowhead")]
	[Row("-x", "messageLine0", null, "crosshead")]
	[Row("--x", "messageLine1", null, "crosshead")]
	[Row("-)", "messageLine0", null, "filled-head")]
	[Row("--)", "messageLine1", null, "filled-head")]
	[Row("->", "messageLine0", null, null)]
	[Row("-->", "messageLine1", null, null)]
	[Row("<<->>", "messageLine0", "arrowhead", "arrowhead")]
	[Row("<<-->>", "messageLine1", "arrowhead", "arrowhead")]
	[Row("-|\\", "messageLine0", null, "solidTopArrowHead")]
	[Row("--|/", "messageLine1", null, "solidBottomArrowHead")]
	[Row("-\\\\", "messageLine0", null, "stickTopArrowHead")]
	[Row("--//", "messageLine1", null, "stickBottomArrowHead")]
	[Row("/|-", "messageLine0", "solidBottomArrowHead", null)]
	[Row("\\|--", "messageLine1", "solidTopArrowHead", null)]
	[Row("//-", "messageLine0", "stickBottomArrowHead", null)]
	[Row("\\\\--", "messageLine1", "stickTopArrowHead", null)]
	public void EachArrowDrawsItsLineAndMarkers(string arrow, string cls, string? start, string? end)
	{
		var svg = Render($"sequenceDiagram\nA{arrow}B: m\n");
		var line = Element(svg, "data-et=\"message\"");
		line.Should().Contain($"class=\"{cls}\"", $"{line}");
		(start is null ? !line.Contains("marker-start", StringComparison.Ordinal) : line.Contains($"marker-start=\"url(#mermaid-{start})\"", StringComparison.Ordinal)).Should().BeTrue($"{line}");
		(end is null ? !line.Contains("marker-end", StringComparison.Ordinal) : line.Contains($"marker-end=\"url(#mermaid-{end})\"", StringComparison.Ordinal)).Should().BeTrue($"{line}");
		svg.Should().Contain($"id=\"mermaid-{start ?? end ?? "arrowhead"}\"");
	}

	[VerifyTest]
	public void MessageNumbersSelfMessagesAndCentralConnections()
	{
		var svg = Render("""
			sequenceDiagram
			autonumber 10 5
			A->>B: one
			B->>B: self
			A->>()B: central
			""");
		svg.Should().Contain("class=\"sequenceNumber\">10</text>");
		svg.Should().Contain(">15</text>");
		svg.Should().Contain(">20</text>");
		Count(svg, "marker-start=\"url(#mermaid-sequencenumber)\"").Should().Be(3);
		var self = Element(svg, "data-id=\"i2\"");
		self.Should().StartWith("<path d=\"M ", $"{self}");
		self.Should().Contain(" C ", $"{self}");
		svg.Should().Contain("r=\"5\" width=\"10\" height=\"10\"");
	}

	[VerifyTest]
	public void NotesActivationsAndBlocks()
	{
		var svg = Render("""
			sequenceDiagram
			A->>+B: go
			Note right of B: thinking
			alt yes
			B-->>A: ok
			else no
			B-->>A: not ok
			end
			B->>-A: done
			""", look: "neo");
		svg.Should().Contain("class=\"note\"");
		svg.Should().Contain("<tspan x=");
		svg.Should().Contain(">thinking</tspan>");
		svg.Should().Contain("class=\"activation0\" data-look=\"neo\"");
		svg.Should().Contain("data-et=\"control-structure\"");
		Count(svg, "class=\"loopLine\"").Should().Be(5);
		svg.Should().Contain("class=\"labelBox\"");
		svg.Should().Contain("class=\"labelText\">alt</text>");
		svg.Should().Contain(">[yes]</tspan>");
		svg.Should().Contain("class=\"sectionTitle\">[no]</text>");

		// The activation's group is added at its start, before the note, and the block after both.
		var activation = svg.IndexOf("activation0", StringComparison.Ordinal);
		activation.Should().BeLessThan(svg.IndexOf("class=\"note\"", StringComparison.Ordinal));
		activation.Should().BeLessThan(svg.IndexOf("control-structure", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void CreatedAndDestroyedParticipants()
	{
		var svg = Render("""
			sequenceDiagram
			A->>B: hi
			create participant C
			A->>C: make
			destroy B
			A-xB: bye
			""");
		var layout = SequenceLayoutTests.Layout("sequenceDiagram\nA->>B: hi\ncreate participant C\nA->>C: make\ndestroy B\nA-xB: bye\n");
		var c = layout.Actors.Single(a => a.Name == "C");
		var b = layout.Actors.Single(a => a.Name == "B");
		c.StartY.Should().BeGreaterThan(layout.Actors[0].StartY);
		(b.LifelineEndY == b.StopY).Should().BeTrue();
		svg.Should().Contain(FormattableString.Invariant($"y2=\"{b.StopY}\" class=\"actor-line 200\""), $"{svg}");
	}

	[VerifyTest]
	public void TheTitleIsAText()
	{
		var svg = Render("---\ntitle: Hello\n---\nsequenceDiagram\nA->>B: hi\n");
		svg.Should().Contain("y=\"-25\">Hello</text>");
	}

	[VerifyTest]
	public void TheColourThemesPaintEachParticipantFromThePalette()
	{
		var svg = Render("%%{init: {\"theme\": \"redux-color\"}}%%\nsequenceDiagram\nA->>+B: hi\nB->>-A: ok\n");
		svg.Should().Contain("class=\"actor actor-top stm-style-");
		svg.Should().Contain("class=\"activation0 stm-style-");
		svg.Should().Contain(".stm-style-0{stroke:");

		var plain = Render("%%{init: {\"theme\": \"default\"}}%%\nsequenceDiagram\nA->>B: hi\n");
		plain.Should().NotContain("stm-style");
	}

	[VerifyTest]
	public void EveryThemeAndLookWritesItsStylesheetThroughTheTypedRules()
	{
		foreach (var theme in ThemeNames)
		{
			foreach (var look in new[] { "classic", "neo" })
			{
				var svg = Render($"%%{{init: {{\"theme\": \"{theme}\", \"look\": \"{look}\"}}}}%%\nsequenceDiagram\nactor A\nparticipant B@{{ \"type\": \"queue\" }}\nA->>B: hi\nNote over A: n\nloop x\nB-->>A: y\nend\n");
				svg.Should().Contain("#mermaid .messageLine1{", $"{theme} {look}");
				svg.Should().Contain("#mermaid [id$=\"-arrowhead\"] path{", $"{theme} {look}");
				(look == "neo").Should().Be(svg.Contains("id=\"mermaid-drop-shadow\"", StringComparison.Ordinal), $"{theme} {look}");
			}
		}
	}

	[VerifyTest]
	public void AnEndsWithAttributeSelectorIsAllowed()
	{
		CssSelector.Parse("[id$=\"-arrowhead\"] path").Text.Should().Be("[id$=\"-arrowhead\"] path");
		Throws<ArgumentException>(() => CssSelector.Parse("[id^=\"x\"]"));
		Throws<ArgumentException>(() => CssSelector.Parse("[id$=x]"));
	}

	private static string Render(string source, string? look = null)
	{
		var text = look is null ? source : $"%%{{init: {{\"look\": \"{look}\", \"theme\": \"default\"}}}}%%\n" + source;
		return SvgDocuments.Checked(Mermaid.Default.RenderSvg(text, new RenderOptions { Look = "mermaid" }));
	}

	private static string Position(string? classes)
	{
		var tokens = (classes ?? "").Split(' ');
		return tokens.Contains("actor-top") ? "actor-top" : tokens.Contains("actor-bottom") ? "actor-bottom" : "stacked";
	}

	private static int Count(string text, string part)
	{
		var count = 0;
		for (var at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
		{
			count++;
		}

		return count;
	}

	/// <summary>The start tag of the first element holding <paramref name="part"/>.</summary>
	private static string Element(string svg, string part)
	{
		var at = svg.IndexOf(part, StringComparison.Ordinal);
		var start = svg.LastIndexOf('<', at);
		return svg[start..(svg.IndexOf('>', at) + 1)];
	}
}
