using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Icons;

public class IconTests
{
	private const string Pack = """
		{
		  "prefix": "test",
		  "info": { "name": "Test icons" },
		  "width": 24,
		  "height": 24,
		  "icons": {
		    "star": { "body": "<path d=\"M12 2l3 7h7l-6 4 2 7-6-4-6 4 2-7-6-4h7z\" fill=\"currentColor\"/>" },
		    "wide": { "body": "<rect width=\"32\" height=\"16\"/>", "width": 32, "height": 16, "left": 1 }
		  },
		  "aliases": {
		    "star-mirrored": { "parent": "star", "hFlip": true },
		    "star-again": { "parent": "star-mirrored" },
		    "loop": { "parent": "loop" },
		    "orphan": { "parent": "missing" }
		  }
		}
		""";

	[VerifyTest]
	public void AnIconifyPackIsReadWithItsDefaultsAndAliases()
	{
		var pack = IconPack.FromIconifyJson(Pack);

		pack.Prefix.Should().Be("test");
		pack.Names.Order(StringComparer.Ordinal).ToList().Should().Equal(["star", "star-again", "star-mirrored", "wide"]);
		var star = pack.GetIcon("star")!;
		(star.Width, star.Height, star.Left).Should().Be((24, 24, 0));
		star.Body.Should().Be("""<path d="M12 2l3 7h7l-6 4 2 7-6-4-6 4 2-7-6-4h7z" fill="currentColor"/>""");
		star.Removed.Should().BeEmpty();
		var wide = pack.GetIcon("wide")!;
		(wide.Width, wide.Height, wide.Left).Should().Be((32, 16, 1));
		pack.GetIcon("star-again")!.HorizontalFlip.Should().BeTrue();
		pack.GetIcon("star-again")!.Body.Should().Be(star.Body);
	}

	[VerifyTest]
	public void ARegisteredIconifyIconIsDrawnAsInlineSvgColouredByTheTheme()
	{
		var mermaid = new Mermaid(icons: IconRegistry.Default.With(IconPack.FromIconifyJson(Encoding.UTF8.GetBytes(Pack))));
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = SvgDocuments.Checked(mermaid.RenderSvg("""
			flowchart TD
			  A@{ icon: "test:star", label: "Star" }
			""", new RenderOptions { Diagnostics = diagnostics }));

		diagnostics.Should().BeEmpty();
		svg.Should().Contain("""<svg width="48" height="48" viewBox="0 0 24 24"><path d="M12 2l3 7h7l-6 4 2 7-6-4-6 4 2-7-6-4h7z" fill="currentColor"/></svg>""");
		svg.Should().Contain("""<g transform="translate(-24, -""");
		svg.Should().Contain("""color="#28253D"><svg width="48" """);
	}

	[VerifyTest]
	public void AFlippedAliasIsDrawnInAMirroringGroup()
	{
		var mermaid = new Mermaid(icons: new IconRegistry([IconPack.FromIconifyJson(Pack)]));

		var svg = SvgDocuments.Checked(mermaid.RenderSvg("flowchart TD\n  A@{ icon: \"test:star-mirrored\" }"));

		svg.Should().Contain("""viewBox="0 0 24 24"><g transform="translate(24 0) scale(-1 1)"><path""");
	}

	[VerifyTest]
	public void AScriptInAnIconIsStrippedWhenTheIconIsRegistered()
	{
		const string json = """
			{ "prefix": "bad", "icons": { "x": { "body": "<script>alert(1)</script><path d=\"M0 0h4v4z\" onclick=\"alert(2)\" style=\"fill: red; background: url(https://example.com/a.png)\"/><foreignObject><div>hi</div></foreignObject><a href=\"javascript:alert(3)\"><rect width=\"2\" height=\"2\"/></a>" } } }
			""";

		var icon = IconPack.FromIconifyJson(json).GetIcon("x")!;

		icon.Body.Should().Be("""<path d="M0 0h4v4z" fill="red"/>""");
		icon.Body.Should().NotContain("script").And.NotContain("alert").And.NotContain("url(");
		icon.Removed.Should().Contain(new SvgViolation("element", "script"));
		icon.Removed.Should().Contain(new SvgViolation("attribute", "onclick", "path"));
		icon.Removed.Should().Contain(new SvgViolation("element", "foreignObject"));

		var svg = SvgDocuments.Checked(new Mermaid(icons: new IconRegistry([IconPack.FromIconifyJson(json)])).RenderSvg("flowchart TD\n  A@{ icon: \"bad:x\" }"));
		svg.Should().NotContain("<script").And.NotContain("alert").And.Contain("""<path d="M0 0h4v4z" fill="red"/>""");
	}

	[VerifyTest]
	public void AnIconMadeDirectlyIsSanitizedToo()
	{
		var icon = new MermaidIcon("<g><script>alert(1)</script><circle r=\"3\" fill=\"currentColor\"/></g>", 8, 8);

		icon.Body.Should().Be("""<g><circle r="3" fill="currentColor"/></g>""");
		icon.Removed.Should().Equal([new SvgViolation("element", "script")]);
	}

	[VerifyTest]
	public void AMissingIconDrawsMermaidsUnknownIconAndGivesAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("flowchart TD\n  A@{ icon: \"fa:user\", label: \"User\" }", new RenderOptions { Diagnostics = diagnostics }));

		diagnostics.Should().ContainSingle().Which.Should().Be(new MermaidDiagnostic(
			DiagnosticSeverity.Warning,
			"The icon 'fa:user' of node 'A' is in no registered icon pack, so it is drawn as mermaid's unknown icon.",
			0,
			0));
		svg.Should().Contain("""viewBox="0 0 80 80"><g><rect width="80" height="80" fill="#087ebf" stroke-width="0px"/><text transform="translate(21.16 64.67)" fill="#fff" font-family="ArialMT, Arial" font-size="67.75px"><tspan x="0" y="0">?</tspan></text></g></svg>""");
	}

	// The attribute output resolves the stylesheet into each element's paints, as Chromium's cascade does, so the paints it
	// writes are those a browser draws. The markup alone cannot show that a .node rule paints over the icon's own fill.
	[VerifyTest]
	[Row("")]
	[Row(", form: \"square\"")]
	[Row(", form: \"circle\"")]
	[Row(", form: \"rounded\"")]
	public void TheUnknownIconsPlaceholderIsDrawnBlueWithAWhiteQuestionMark(string form)
	{
		var svg = Mermaid.Default.RenderSvg(
			$"flowchart TD\n  A@{{ icon: \"aws:arch-amazon-cloudwatch\", label: \"Watch\"{form} }}",
			new RenderOptions { Output = SvgOutput.Attributes, Diagnostics = [] });

		var document = XDocument.Parse(svg);
		var placeholder = document.Descendants().Single(e => e.Name.LocalName == "rect" && e.Parent?.Name.LocalName != "clipPath" && (string?)e.Attribute("width") == "80" && (string?)e.Attribute("height") == "80");
		var mark = document.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == "?");
		Effective(placeholder, "fill").Should().Be("#087ebf");
		Effective(placeholder, "stroke").Should().Be("none");
		Effective(mark, "fill").Should().Be("#ffffff");
	}

	[VerifyTest]
	[Row("icon: \"fa:user\", form: \"square\"", "icon-shape default")]
	[Row("img: \"https://example.com/a.svg\"", "image-shape default")]
	public void TheLabelOfAnIconOrImageNodeHasMermaidsGreyBackground(string picture, string classes)
	{
		var svg = Mermaid.Default.RenderSvg($"flowchart TD\n  A@{{ {picture}, label: \"User\", pos: \"t\" }}", new RenderOptions { Output = SvgOutput.Attributes, Diagnostics = [] });

		var document = XDocument.Parse(svg);
		var node = document.Descendants().Single(e => (string?)e.Attribute("data-id") == "A");
		((string?)node.Attribute("class")).Should().Be(classes);
		var label = node.Elements().Single(e => (string?)e.Attribute("class") == "label");
		var boxes = label.Elements().Where(e => e.Name.LocalName == "path").ToList();
		boxes.Select(b => $"{Effective(b, "fill")} {Effective(b, "fill-opacity")}").ToList().Should().Equal(["#cccccc 0.5", "#cccccc 1"]);
		label.Elements().Last().Name.LocalName.Should().Be("text");
	}

	[VerifyTest]
	public void AnSvgLabelOfAnIconNodeHasTheHalfOpaqueBackgroundRect()
	{
		var svg = Mermaid.Default.RenderSvg(
			"---\nconfig:\n  htmlLabels: false\n---\nflowchart TD\n  A@{ icon: \"fa:user\", form: \"square\", label: \"User\" }",
			new RenderOptions { Output = SvgOutput.Attributes, Diagnostics = [] });

		var document = XDocument.Parse(svg);
		var label = document.Descendants().Single(e => (string?)e.Attribute("data-id") == "A").Elements().Single(e => (string?)e.Attribute("class") == "label");
		var background = label.Elements().First();
		background.Name.LocalName.Should().Be("rect");
		Effective(background, "fill").Should().Be("#cccccc");
		Effective(background, "opacity").Should().Be("0.5");
	}

	// The value a viewer without CSS takes: the element's attribute, an ancestor's for an inherited property, or the
	// initial value.
	private static string Effective(XElement element, string property)
	{
		for (var e = element; e is not null; e = property is "opacity" ? null : e.Parent)
		{
			if (e.Attribute(property) is { } attribute)
			{
				return attribute.Value;
			}
		}

		return property switch
		{
			"fill" => "#000000",
			"stroke" => "none",
			_ => "1",
		};
	}

	[VerifyTest]
	public void TheBuiltInArchitectureIconsAreRegisteredByDefault()
	{
		IconRegistry.Default.Prefixes.Should().Equal(["mermaid-architecture"]);
		var database = IconRegistry.Default.GetIcon("mermaid-architecture:database")!;

		database.Removed.Should().BeEmpty();
		database.Body.Should().StartWith("""<g><rect width="80" height="80" fill="#087ebf" stroke-width="0px"/><path id="b" data-name="4" d="m20,57.86c0,3.94,8.95,7.14,20,7.14s20-3.2,20-7.14" fill="none" stroke="#fff" stroke-miterlimit="10" stroke-width="2px"/>""");
	}

	[VerifyTest]
	public void IconIdsArePrefixedPerDrawnIcon()
	{
		var pack = new IconPack("g", [new("grad", new MermaidIcon("""<linearGradient id="a"><stop offset="0" stop-color="red"/></linearGradient><rect width="4" height="4" fill="url(#a)"/>""", 4, 4))]);

		var svg = SvgDocuments.Checked(new Mermaid(icons: new IconRegistry([pack])).RenderSvg("flowchart TD\n  A@{ icon: \"g:grad\" }\n  B@{ icon: \"g:grad\" }"));

		svg.Should().Contain("""<linearGradient id="mermaid-icon0-a">""").And.Contain("""fill="url(#mermaid-icon0-a)""");
		svg.Should().Contain("""<linearGradient id="mermaid-icon1-a">""").And.Contain("""fill="url(#mermaid-icon1-a)""");
	}

	[VerifyTest]
	[Row("g:x", "g", "x")]
	[Row("@local:g:x", "g", "x")]
	[Row("g-x-y", "g", "x-y")]
	[Row("x", null, null)]
	[Row("a:b:c:d", null, null)]
	[Row(":x", null, null)]
	public void NamesAreSplitAsIconifyDoes(string name, string? prefix, string? icon)
	{
		var split = IconRegistry.Split(name);

		(split?.Prefix, split?.Name).Should().Be((prefix, icon));
	}

	[VerifyTest]
	[Row("not json")]
	[Row("[]")]
	[Row("""{ "icons": {} }""")]
	public void AMalformedPackIsAFormatException(string json)
	{
		Action read = () => IconPack.FromIconifyJson(json);

		read.Should().Throw<FormatException>();
	}

	[VerifyTest]
	public void APackWithoutAPrefixTakesTheRegisteredName()
	{
		IconPack.FromIconifyJson("""{ "icons": { "a": { "body": "<path d=\"M0 0\"/>" } } }""", "named").Prefix.Should().Be("named");
	}
}
