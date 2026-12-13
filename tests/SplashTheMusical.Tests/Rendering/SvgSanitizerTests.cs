using System.Collections.Frozen;
using System.Text;
using System.Xml.Linq;

namespace SplashTheMusical.Tests.Rendering;

// Ported from ipjohnson/mermaider's tests/Mermaider.Tests/Rendering/SvgSanitizerTests.cs. Its tests of the render
// pipeline, RenderOptions and mermaider's own stylesheet have no counterpart here.
public class SvgSanitizerTests
{
	private const string Empty = "<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>";

	[VerifyTest]
	public void Strips_script_element()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><script>alert(1)</script><rect x="0" y="0" width="10" height="10"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<script");
		result.Svg.Should().NotContain("alert");
		result.Svg.Should().Contain("<rect");
		result.Violations.Any(v => v.Kind == "element" && v.Name == "script").Should().BeTrue();
	}

	[VerifyTest]
	public void Strips_foreignObject_element()
	{
		var svg =
			"""<svg xmlns="http://www.w3.org/2000/svg"><foreignObject><body xmlns="http://www.w3.org/1999/xhtml"><div>hack</div></body></foreignObject><rect x="0" y="0" width="10" height="10"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("foreignObject");
		result.Svg.Should().NotContain("hack");
	}

	[VerifyTest]
	public void Strips_onclick_attribute()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><rect x="0" y="0" width="10" height="10" onclick="alert(1)"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("onclick");
		result.Svg.Should().NotContain("alert");
		result.Svg.Should().Contain("<rect");
		result.Violations.Any(v => v.Kind == "attribute" && v.Name == "onclick").Should().BeTrue();
	}

	[VerifyTest]
	public void Strips_onload_attribute()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><rect x="0" y="0" width="10" height="10" onload="fetch('http://evil.com')"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("onload");
	}

	[VerifyTest]
	public void Strips_href_attribute()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink"><use xlink:href="javascript:alert(1)"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("javascript");
	}

	[VerifyTest]
	public void Strips_unsafe_href_from_image_element_but_keeps_the_element()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><image href="http://evil.com/tracker.png"/><rect x="0" y="0" width="10" height="10"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().Contain("<image");
		result.Svg.Should().NotContain("evil.com");
		result.Svg.Should().NotContain("href");
	}

	[VerifyTest]
	public void Strips_animate_element()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><rect x="0" y="0" width="10" height="10"><animate attributeName="x" to="100"/></rect></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<animate");
	}

	[VerifyTest]
	public void Keeps_a_step_dot_whose_animations_change_only_its_transform()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><circle class="edge-step-dot" r="4" transform="translate(1,2) scale(0)"><animateMotion id="step_s" path="M1,2L3,4" dur="1s" begin="0s;step_s.end+1s" fill="remove"/><animateTransform attributeName="transform" type="scale" values="1;1" dur="1s" begin="step_s.begin" fill="remove"/></circle></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeFalse();
		ReferenceEquals(result.Svg, svg).Should().BeTrue();
	}

	[VerifyTest]
	[Row("href")]
	[Row("x")]
	[Row("Transform")]
	public void Strips_an_animated_attribute_other_than_transform(string attribute)
	{
		var svg = $"""<svg xmlns="http://www.w3.org/2000/svg"><rect width="10" height="10"><animateTransform attributeName="{attribute}" type="scale" values="1;1" dur="1s"/></rect></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("attributeName");
	}

	[VerifyTest]
	public void Preserves_allowed_elements_and_attributes()
	{
		var svg =
			"""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100"><g class="node" data-id="A"><rect x="0" y="0" width="50" height="30" rx="6" fill="#fff" stroke="#000" stroke-width="1.5"/><text x="25" y="15" text-anchor="middle" font-size="14">Hello</text></g></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeFalse();
		ReferenceEquals(result.Svg, svg).Should().BeTrue();
	}

	[VerifyTest]
	public void Returns_original_string_when_clean()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><rect x="0" y="0" width="10" height="10"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeFalse();
		ReferenceEquals(result.Svg, svg).Should().BeTrue();
	}

	[VerifyTest]
	public void Preserves_data_attributes()
	{
		var svg =
			"""<svg xmlns="http://www.w3.org/2000/svg"><g data-id="A" data-label="hello" data-shape="rectangle"><rect x="0" y="0" width="10" height="10"/></g></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeFalse();
		result.Svg.Should().Contain("data-id");
		result.Svg.Should().Contain("data-label");
	}

	[VerifyTest]
	public void Preserves_marker_elements()
	{
		var svg =
			"""<svg xmlns="http://www.w3.org/2000/svg"><defs><marker id="arrow" markerWidth="12" markerHeight="12" refX="12" refY="6" orient="auto" markerUnits="userSpaceOnUse"><polygon points="0 0, 12 6, 0 12" fill="#000"/></marker></defs></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeFalse();
		result.Svg.Should().Contain("<marker");
	}

	[VerifyTest]
	public void Strips_style_element_from_standalone_untrusted_svg()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><style>text { font-family: Inter; }</style><rect x="0" y="0" width="10" height="10"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<style");
		result.Svg.Should().Contain("<rect");
	}

	[VerifyTest]
	public void Violations_list_contains_all_issues()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><script>x</script><rect onclick="y" onload="z" x="0" y="0" width="10" height="10"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.Violations.Count.Should().BeGreaterThanOrEqualTo(3);
	}

	[VerifyTest]
	public void Custom_allowlists_restrict_further()
	{
		var onlyRect = FrozenSet.Create(StringComparer.Ordinal, "svg", "rect");
		var onlyBasic = FrozenSet.Create(StringComparer.Ordinal, "xmlns", "x", "y", "width", "height");

		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><rect x="0" y="0" width="10" height="10" fill="#f00"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg, onlyRect, onlyBasic);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("fill");
		result.Svg.Should().Contain("<rect");
		result.Violations.Any(v => v.Kind == "attribute" && v.Name == "fill").Should().BeTrue();
	}

	[VerifyTest]
	public void Custom_allowlists_strip_disallowed_elements()
	{
		var noText = FrozenSet.Create(StringComparer.Ordinal, "svg", "rect");

		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><rect x="0" y="0" width="10" height="10"/><text x="5" y="5">no</text></svg>""";
		var result = SvgSanitizer.Sanitize(svg, noText, SvgSanitizer.DefaultAllowedAttributes);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<text");
		result.Svg.Should().Contain("<rect");
	}

	[VerifyTest]
	public void Custom_allowlists_cannot_expand_the_default_safety_ceiling()
	{
		var expandedElements = SvgSanitizer.DefaultAllowedElements.Append("script").ToFrozenSet(StringComparer.Ordinal);
		var expandedAttributes = SvgSanitizer.DefaultAllowedAttributes.Append("onclick").ToFrozenSet(StringComparer.Ordinal);
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><script>alert(1)</script><rect width="10" height="10" onclick="alert(2)"/></svg>""";

		var result = SvgSanitizer.Sanitize(svg, expandedElements, expandedAttributes);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<script");
		result.Svg.Should().NotContain("onclick");
		result.Svg.Should().NotContain("alert");
		result.Svg.Should().Contain("<rect");
	}

	[VerifyTest]
	public void Block_throws_on_script_element()
	{
		Action act = () => SvgSanitizer.Sanitize("""<svg xmlns="http://www.w3.org/2000/svg"><script>alert(1)</script></svg>""", SanitizeMode.Block);

		var failure = ThrowsExactly<MermaidSvgException>(act);
		failure.Message.Should().Contain("disallowed", $"{failure.Message}");
		failure.Message.Should().Contain("script", $"{failure.Message}");
	}

	[VerifyTest]
	public void Block_throws_on_event_handler()
	{
		Action act = () => SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg"><rect x="0" y="0" width="10" height="10" onmouseover="alert(1)"/></svg>""",
			SanitizeMode.Block);

		var failure = ThrowsExactly<MermaidSvgException>(act);
		failure.Message.Should().Contain("disallowed", $"{failure.Message}");
		failure.Message.Should().Contain("onmouseover", $"{failure.Message}");
	}

	[VerifyTest]
	public void Block_throws_on_foreignObject()
	{
		Action act = () => SvgSanitizer.Sanitize("""<svg xmlns="http://www.w3.org/2000/svg"><foreignObject width="100" height="100"/></svg>""", SanitizeMode.Block);

		var failure = ThrowsExactly<MermaidSvgException>(act);
		failure.Message.Should().Contain("disallowed", $"{failure.Message}");
		failure.Message.Should().Contain("foreignObject", $"{failure.Message}");
	}

	[VerifyTest]
	public void Block_returns_original_when_clean()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><g><rect x="0" y="0" width="10" height="10" fill="#fff"/><text x="5" y="5">ok</text></g></svg>""";

		ReferenceEquals(SvgSanitizer.Sanitize(svg, SanitizeMode.Block).Svg, svg).Should().BeTrue();
	}

	[VerifyTest]
	public void Strip_returns_cleaned_svg_when_the_input_is_rejected()
	{
		var result = SvgSanitizer.Sanitize("<svg xmlns=\"http://www.w3.org/2000/svg\"><script>attack</script></svg>", SanitizeMode.Strip).Svg;

		XDocument.Parse(result).Root!.Elements().Should().BeEmpty();
	}

	[VerifyTest]
	public void Strip_preserves_safe_siblings_while_removing_a_violation()
	{
		var result = SvgSanitizer.Sanitize("<svg xmlns=\"http://www.w3.org/2000/svg\"><script>attack</script><text>Safe</text></svg>", SanitizeMode.Strip).Svg;

		result.Should().NotContain("<script");
		result.Should().NotContain("attack");
		result.Should().Contain("Safe");
	}

	[VerifyTest]
	public void The_empty_document_is_clean() =>
		SvgSanitizer.Sanitize(Empty).HasViolations.Should().BeFalse();

	[VerifyTest]
	public void Allows_image_element_with_safe_base64_svg_data_uri()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><image x="0" y="0" width="10" height="10" href="data:image/svg+xml;base64,PHN2ZyAvPg=="/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeFalse();
		result.Svg.Should().Contain("<image");
		result.Svg.Should().Contain("data:image/svg+xml;base64,");
	}

	[VerifyTest]
	public void Allows_image_element_with_safe_base64_png_data_uri()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"><image x="0" y="0" width="10" height="10" href="data:image/png;base64,iVBORw0KGgo="/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeFalse();
		result.Svg.Should().Contain("data:image/png;base64,");
	}

	[VerifyTest]
	public void Strips_http_href_on_image_element()
	{
		var result = SvgSanitizer.Sanitize("""<svg xmlns="http://www.w3.org/2000/svg"><image x="0" y="0" width="10" height="10" href="http://evil.example/x.png"/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("evil.example");
	}

	[VerifyTest]
	public void Strips_javascript_href_on_image_element()
	{
		var result = SvgSanitizer.Sanitize("""<svg xmlns="http://www.w3.org/2000/svg"><image x="0" y="0" width="10" height="10" href="javascript:alert(1)"/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("javascript:");
	}

	[VerifyTest]
	public void Strips_non_image_data_uri_on_image_element()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg"><image x="0" y="0" width="10" height="10" href="data:text/html;base64,PHNjcmlwdD5hbGVydCgxKTwvc2NyaXB0Pg=="/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("data:text/html");
	}

	[VerifyTest]
	[Row("data:image/png;base64,")]
	[Row("data:image/png;base64,iVBORw0KGgo")]
	[Row("data:image/png;base64,iVBO=w0KGgo=")]
	[Row("data:image/png;base64,iVBORw0KGgo===")]
	[Row("data:image/png;base64,iVBORw0K Ggo=")]
	[Row("DATA:image/png;base64,iVBORw0KGgo=")]
	public void Strips_an_image_data_uri_that_is_not_canonical_base64(string href)
	{
		var result = SvgSanitizer.Sanitize($"<svg xmlns=\"http://www.w3.org/2000/svg\"><image href=\"{href}\"/></svg>");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("href=");
	}

	[VerifyTest]
	public void Strips_children_of_image_element_even_when_individually_allowlisted()
	{
		var svg =
			"""<svg xmlns="http://www.w3.org/2000/svg"><image href="data:image/svg+xml;base64,PHN2ZyAvPg=="><rect x="0" y="0" width="4" height="4"/></image></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().Contain("<image");
		result.Svg.Should().NotContain("<rect");
		result.Violations.Any(v => v.Kind == "element" && v.Name == "rect" && v.ParentElement == "image").Should().BeTrue();
	}

	[VerifyTest]
	public void Strips_href_on_non_image_element_even_if_it_looks_like_a_safe_data_uri()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink"><rect xlink:href="data:image/svg+xml;base64,PHN2ZyAvPg==" x="0" y="0" width="10" height="10"/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("xlink:href");
	}

	[VerifyTest]
	public void Rejects_non_svg_root_without_throwing()
	{
		var result = SvgSanitizer.Sanitize("<html><svg/></html>");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().Be(Empty);
		result.Violations.Any(v => v.Kind == "element" && v.Name == "html").Should().BeTrue();
	}

	[VerifyTest]
	public void Rejects_prefixed_svg_root_that_would_not_enter_svg_mode_in_html()
	{
		var result = SvgSanitizer.Sanitize("""<s:svg xmlns:s="http://www.w3.org/2000/svg"><s:rect/></s:svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().Be(Empty);
	}

	[VerifyTest]
	public void Strips_allowlisted_local_name_from_a_foreign_namespace()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg" xmlns:e="https://attacker.invalid/ns"><e:rect width="10" height="10"/><circle cx="5" cy="5" r="5"/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("e:rect");
		result.Svg.Should().Contain("<circle");
	}

	[VerifyTest]
	public void Strips_unapproved_namespace_declarations_and_namespaced_data_attributes()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg" xmlns:e="https://attacker.invalid/ns"><rect e:data-value="x" width="10" height="10"/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("attacker.invalid");
		result.Svg.Should().NotContain("data-value");
	}

	[VerifyTest]
	public void Allows_exact_xlink_namespace_for_a_validated_image_data_uri()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink"><image xlink:href="data:image/svg+xml;base64,PHN2ZyAvPg=="/></svg>""");

		result.HasViolations.Should().BeFalse();
		result.Svg.Should().Contain("xlink:href");
	}

	[VerifyTest]
	public void Strips_external_paint_server_urls()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg"><rect fill="url(https://attacker.invalid/paint.svg#x)" stroke="url(data:image/svg+xml;base64,AAAA)"/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("attacker.invalid");
		result.Svg.Should().NotContain("data:image");
	}

	[VerifyTest]
	public void Allows_only_same_document_fragment_paint_urls()
	{
		var svg =
			"""<svg xmlns="http://www.w3.org/2000/svg"><defs><linearGradient id="safe-gradient"><stop offset="0" stop-color="#fff"/></linearGradient></defs><rect fill="url(#safe-gradient)"/></svg>""";
		var result = SvgSanitizer.Sanitize(svg);

		result.HasViolations.Should().BeFalse();
		ReferenceEquals(result.Svg, svg).Should().BeTrue();
	}

	[VerifyTest]
	[Row("#fff")]
	[Row("#ffff")]
	[Row("#ffffff")]
	[Row("#ffffff80")]
	[Row("rebeccapurple")]
	[Row(" red ")]
	[Row("rgb(1, 2, 3)")]
	[Row("HSLA(1 2% 3% / 50%)")]
	[Row("none")]
	public void Keeps_a_paint_of_the_colour_grammar(string paint) =>
		SvgSanitizer.Sanitize($"<svg xmlns=\"http://www.w3.org/2000/svg\"><rect fill=\"{paint}\"/></svg>").HasViolations.Should().BeFalse();

	[VerifyTest]
	[Row("#ff")]
	[Row("#fffff")]
	[Row("#ggg")]
	[Row("red;position:fixed")]
	[Row("u\\72l(https://attacker.invalid/x)")]
	[Row("expression(alert(1))")]
	[Row("rgb()")]
	[Row("rgb(1, 2, (3))")]
	[Row("url(#1a)")]
	[Row("url(#a b)")]
	[Row("")]
	public void Strips_a_paint_outside_the_colour_grammar(string paint) =>
		SvgSanitizer.Sanitize($"<svg xmlns=\"http://www.w3.org/2000/svg\"><rect fill=\"{paint}\"/></svg>").HasViolations.Should().BeTrue();

	[VerifyTest]
	public void Strips_external_marker_reference()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg"><path d="M0 0L1 1" marker-end="url(https://attacker.invalid/m.svg#x)"/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("marker-end");
	}

	[VerifyTest]
	public void Allows_same_document_marker_reference()
	{
		var svg =
			"""<svg xmlns="http://www.w3.org/2000/svg"><defs><marker id="arrow"><path d="M0 0L1 1"/></marker></defs><path d="M0 0L1 1" marker-end="url(#arrow)"/></svg>""";

		SvgSanitizer.Sanitize(svg).HasViolations.Should().BeFalse();
	}

	[VerifyTest]
	public void Strips_style_attribute_even_if_a_custom_name_allowlist_includes_it()
	{
		var attributes = SvgSanitizer.DefaultAllowedAttributes.Append("style").ToFrozenSet(StringComparer.Ordinal);
		var result = SvgSanitizer.Sanitize("""<svg xmlns="http://www.w3.org/2000/svg"><rect style="fill:red"/></svg>""", SvgSanitizer.DefaultAllowedElements, attributes);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("style=");
	}

	[VerifyTest]
	public void Strips_style_element_even_if_a_custom_name_allowlist_includes_it()
	{
		var elements = SvgSanitizer.DefaultAllowedElements.Append("style").ToFrozenSet(StringComparer.Ordinal);
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg"><style>body { display: none; }</style></svg>""", elements, SvgSanitizer.DefaultAllowedAttributes);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<style");
	}

	[VerifyTest]
	public void Strips_processing_instructions_and_xml_declaration()
	{
		var result = SvgSanitizer.Sanitize(
			"""<?xml version="1.0"?><?xml-stylesheet href="https://attacker.invalid/x.css"?><svg xmlns="http://www.w3.org/2000/svg"><rect/></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<?xml");
		result.Svg.Should().NotContain("attacker.invalid");
	}

	[VerifyTest]
	public void Strip_returns_empty_svg_for_document_type_declarations()
	{
		var result = SvgSanitizer.Sanitize("""<!DOCTYPE svg [<!ENTITY x "payload">]><svg xmlns="http://www.w3.org/2000/svg"><text>&x;</text></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().Be(Empty);
		result.Violations.Count(v => v.Kind == "document" && v.Name == "malformed-xml").Should().Be(1);
	}

	[VerifyTest]
	public void Strip_returns_empty_svg_for_an_external_entity()
	{
		var result = SvgSanitizer.Sanitize(
			"""<!DOCTYPE svg [<!ENTITY x SYSTEM "file:///etc/passwd">]><svg xmlns="http://www.w3.org/2000/svg"><text>&x;</text></svg>""");

		result.Svg.Should().Be(Empty);
		result.Violations.Count(v => v.Kind == "document" && v.Name == "malformed-xml").Should().Be(1);
	}

	[VerifyTest]
	public void Strip_returns_empty_svg_for_malformed_xml()
	{
		var result = SvgSanitizer.Sanitize("<svg><g></svg>", SanitizeMode.Strip);

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().Be(Empty);
		result.Violations.Count(v => v.Kind == "document" && v.Name == "malformed-xml").Should().Be(1);
	}

	[VerifyTest]
	public void Block_overload_throws_for_malformed_xml()
	{
		Action act = () => SvgSanitizer.Sanitize("<svg><g></svg>", SanitizeMode.Block);

		var failure = ThrowsExactly<MermaidSvgException>(act);
		failure.Message.Should().Contain("not well-formed SVG/XML", $"{failure.Message}");
	}

	[VerifyTest]
	public void Block_overload_throws_for_well_formed_policy_violation()
	{
		Action act = () => SvgSanitizer.Sanitize("<svg xmlns=\"http://www.w3.org/2000/svg\"><script>attack</script></svg>", SanitizeMode.Block);

		var failure = ThrowsExactly<MermaidSvgException>(act);
		failure.Message.Should().Contain("disallowed", $"{failure.Message}");
		failure.Message.Should().Contain("script", $"{failure.Message}");
	}

	[VerifyTest]
	public void Mode_overload_rejects_unknown_enum_values()
	{
		Action act = () => SvgSanitizer.Sanitize("<svg xmlns=\"http://www.w3.org/2000/svg\"/>", (SanitizeMode)int.MaxValue);

		ThrowsExactly<ArgumentOutOfRangeException>(act);
	}

	[VerifyTest]
	public void MermaidSvgException_keeps_an_immutable_snapshot_of_all_violations()
	{
		var source = new List<SvgViolation> { new("element", "script"), new("attribute", "onclick", "rect") };
		var exception = new MermaidSvgException(source);

		source.Clear();

		exception.Violations.Count().Should().Be(2);
		exception.Violations.Should().Contain(new SvgViolation("element", "script"));
		var collection = (IList<SvgViolation>)exception.Violations;
		Action act = () => collection[0] = new SvgViolation("element", "changed");
		ThrowsExactly<NotSupportedException>(act);
	}

	[VerifyTest]
	public void Strips_nested_elements_from_title_and_description()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg"><title>safe<text>nested</text></title><desc><image href="data:image/svg+xml;base64,PHN2ZyAvPg=="/></desc></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<text");
		result.Svg.Should().NotContain("<image");
	}

	[VerifyTest]
	public void Metadata_elements_retain_text_nodes_only()
	{
		var result = SvgSanitizer.Sanitize(
			"""<svg xmlns="http://www.w3.org/2000/svg"><title>safe<!-- hidden --><![CDATA[ text]]></title><desc>description<!-- hidden --></desc></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<!--");
		XDocument.Parse(result.Svg).Descendants()
			.Where(element => element.Name.LocalName is "title" or "desc")
			.SelectMany(element => element.Nodes()).All(node => node is XText).Should().BeTrue();
	}

	[VerifyTest]
	public void Strips_svg_image_data_uri_when_nested_svg_contains_active_content()
	{
		var data = Convert.ToBase64String(Encoding.UTF8.GetBytes("""<svg xmlns="http://www.w3.org/2000/svg"><script>alert(1)</script></svg>"""));
		var result = SvgSanitizer.Sanitize($"<svg xmlns=\"http://www.w3.org/2000/svg\"><image href=\"data:image/svg+xml;base64,{data}\"/></svg>");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("href=");
	}

	[VerifyTest]
	public void Strips_svg_image_data_uri_when_nested_svg_contains_css()
	{
		var data = Convert.ToBase64String(Encoding.UTF8.GetBytes("""<svg xmlns="http://www.w3.org/2000/svg"><style>body{display:none}</style><rect/></svg>"""));
		var result = SvgSanitizer.Sanitize($"<svg xmlns=\"http://www.w3.org/2000/svg\"><image href=\"data:image/svg+xml;base64,{data}\"/></svg>");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("href=");
	}

	[VerifyTest]
	public void Strips_svg_image_data_uri_nested_deeper_than_the_limit()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg"/>""";
		for (var i = 0; i < 6; i++)
		{
			svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\"><image href=\"data:image/svg+xml;base64,{Convert.ToBase64String(Encoding.UTF8.GetBytes(svg))}\"/></svg>";
		}

		SvgSanitizer.Sanitize(svg).HasViolations.Should().BeTrue();
	}

	[VerifyTest]
	public void Strips_png_data_uri_without_png_signature()
	{
		var fakePng = Convert.ToBase64String(Encoding.UTF8.GetBytes("<script>alert(1)</script>"));
		var result = SvgSanitizer.Sanitize($"<svg xmlns=\"http://www.w3.org/2000/svg\"><image href=\"data:image/png;base64,{fakePng}\"/></svg>");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("href=");
	}

	[VerifyTest]
	public void Renderer_output_keeps_a_style_element_scoped_to_the_root()
	{
		var svg = """<svg xmlns="http://www.w3.org/2000/svg" id="m"><style>#m .a&gt;*{fill:red;stroke:rgb(1, 2, 3)!important;}#m{filter:url(#m-drop-shadow);}@keyframes dash{from{stroke-dashoffset:0;}50.5%{opacity:0.5;}}@media (prefers-reduced-motion: reduce){#m .b,#m .c{display:none;}#m .d{opacity:0;}}@media print{#m .b{animation-play-state:paused!important;}}</style></svg>""";
		var result = SvgSanitizer.SanitizeRendererOutput(svg);

		result.HasViolations.Should().BeFalse();
		ReferenceEquals(result.Svg, svg).Should().BeTrue();
	}

	[VerifyTest]
	[Row("#m{fill:red;}#n{fill:red;}")]
	[Row(".a{fill:red;}")]
	[Row("#m .a,.b{fill:red;}")]
	[Row("#mm{fill:red;}")]
	[Row("#m{fill:red}")]
	[Row("#m{fill:url(https://attacker.invalid/x);}")]
	[Row("#m{filter:url(#n-drop-shadow);}")]
	[Row("#m{fill:u\\72l(https://attacker.invalid/x);}")]
	[Row("#m{background-image:red;}")]
	[Row("#m .a:has(.b){fill:red;}")]
	[Row("#m .a:not([href]){fill:red;}")]
	[Row("#m .a:nth-of-type(odd){fill:red;}")]
	[Row("#m{fill:expression(alert(1));}")]
	[Row("#m{fill:red;/* x */}")]
	[Row("@import url(https://attacker.invalid/x.css);#m{fill:red;}")]
	[Row("@media screen{#m{fill:red;}}")]
	[Row("@keyframes dash{-1%{opacity:0;}}")]
	[Row("#m{font-family:\"a;b\";}")]
	[Row("#m{fill:red;")]
	[Row("@media print{.b{display:none;}}")]
	[Row("@media print {#m .b{display:none;}}")]
	[Row("@media (prefers-reduced-motion: reduce){.b{display:none;}}")]
	[Row("@media (prefers-reduced-motion: reduce){#m .b{display:none;}")]
	[Row("@media (prefers-reduced-motion: reduce){@keyframes x{from{opacity:0;}}}")]
	public void Renderer_output_strips_a_style_element_outside_the_writers_grammar(string css)
	{
		var result = SvgSanitizer.SanitizeRendererOutput($"<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"m\"><style>{css}</style></svg>");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().NotContain("<style");
	}

	[VerifyTest]
	public void Renderer_output_strips_a_style_element_with_attributes_or_markup_or_no_root_id()
	{
		SvgSanitizer.SanitizeRendererOutput("""<svg xmlns="http://www.w3.org/2000/svg" id="m"><style media="x">#m{fill:red;}</style></svg>""").HasViolations.Should().BeTrue();
		SvgSanitizer.SanitizeRendererOutput("""<svg xmlns="http://www.w3.org/2000/svg" id="m"><style>#m{fill:red;}<!-- x --></style></svg>""").HasViolations.Should().BeTrue();
		SvgSanitizer.SanitizeRendererOutput("""<svg xmlns="http://www.w3.org/2000/svg"><style>#m{fill:red;}</style></svg>""").HasViolations.Should().BeTrue();
		SvgSanitizer.SanitizeRendererOutput("""<svg xmlns="http://www.w3.org/2000/svg" id="m"><g><style>#m{fill:red;}</style></g></svg>""").HasViolations.Should().BeTrue();
	}

	[VerifyTest]
	public void Renderer_output_keeps_only_one_style_element()
	{
		var result = SvgSanitizer.SanitizeRendererOutput("""<svg xmlns="http://www.w3.org/2000/svg" id="m"><style>#m{fill:red;}</style><style>#m{fill:blue;}</style></svg>""");

		result.HasViolations.Should().BeTrue();
		result.Svg.Should().Contain("red");
		result.Svg.Should().NotContain("blue");
	}
}
