// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupProperties {
	static final List<(String, List<String?>, String, String)?> Table = MockupProperties.buildTable();
	static final Set<String> Taken = MockupProperties.buildTaken();
	static final Set<String> GridOutside = MockupProperties.buildGridOutside();
	static final List<String?> Sides = MockupProperties.buildSides();
	static final List<String?> Corners = MockupProperties.buildCorners();
	static final Set<String> Motion = MockupProperties.buildMotion();
	static final List<String?> Gradients = MockupProperties.buildGradients();
	static final List<String?> Dropped = MockupProperties.buildDropped();

	static List<(String, List<String?>, String, String)?> buildTable() {
		return <(String, List<String?>, String, String)?>[("Flex container", <String?>["display"], "flex | block | inline-flex | inline-block | grid | none", "block is a column"), ("Flex container", <String?>["flex-direction"], "column | row", ""), ("Flex container", <String?>["flex-wrap"], "nowrap | wrap", ""), ("Flex container", <String?>["justify-content"], "flex-start | center | flex-end | space-between | space-around | space-evenly", ""), ("Flex container", <String?>["align-items"], "stretch | flex-start | center | flex-end", ""), ("Flex container", <String?>["gap"], "<length>{1,2}", ""), ("Flex container", <String?>["row-gap", "column-gap"], "<length>", ""), ("Flex item", <String?>["flex"], "<n> | none | auto | <n> <n> <length>", ""), ("Flex item", <String?>["flex-grow", "flex-shrink"], "<n>", ""), ("Flex item", <String?>["flex-basis"], "<length> | <%> | auto", ""), ("Flex item", <String?>["align-self"], "auto | stretch | flex-start | center | flex-end", ""), ("Grid", <String?>["grid-template-columns"], "200px 1fr | repeat(3, 1fr) | none", "tracks of <length>, <%> and fr"), ("Grid", <String?>["grid-column"], "span <n> | 1 / -1 | auto", "1 / -1 is every column"), ("Size", <String?>["width", "height", "min-width", "min-height"], "<length> | <%> | auto", ""), ("Size", <String?>["max-width", "max-height"], "<length> | <%> | none", ""), ("Space", <String?>["padding"], "<length>{1,4}", ""), ("Space", <String?>["padding-top", "padding-right", "padding-bottom", "padding-left"], "<length>", ""), ("Space", <String?>["margin"], "<length>{1,4} | 0 auto", "auto takes the free space"), ("Space", <String?>["margin-top", "margin-right", "margin-bottom", "margin-left"], "<length> | auto", ""), ("Position", <String?>["position"], "static | relative | absolute", ""), ("Position", <String?>["top", "right", "bottom", "left"], "<length> | <%> | auto", "may be below 0"), ("Position", <String?>["z-index"], "<n> | auto", ""), ("Position", <String?>["transform"], "none | translate(<length>, <%>) | translateX(<length>)", "rotate() is dropped"), ("Clip and hide", <String?>["overflow", "visibility"], "visible | hidden", ""), ("Paint", <String?>["background"], "<color> | none | linear-gradient(#fff, red) | url(a)", "a gradient as its first colour"), ("Paint", <String?>["background-color"], "<color>", ""), ("Paint", <String?>["background-image"], "none | linear-gradient(#fff, red) | url(a)", "url() is not drawn"), ("Paint", <String?>["opacity"], "<n>", "from 0 to 1"), ("Paint", <String?>["border", "border-top", "border-right", "border-bottom", "border-left"], "<length> <style> <color> | none", ""), ("Paint", <String?>["border-width"], "<length>{1,4}", ""), ("Paint", <String?>["border-style"], "<style>{1,4}", ""), ("Paint", <String?>["border-color"], "<color>{1,4}", ""), ("Paint", <String?>["border-top-width", "border-right-width", "border-bottom-width", "border-left-width"], "<length>", ""), ("Paint", <String?>["border-top-style", "border-right-style", "border-bottom-style", "border-left-style"], "<style>", ""), ("Paint", <String?>["border-top-color", "border-right-color", "border-bottom-color", "border-left-color"], "<color>", ""), ("Paint", <String?>["border-radius"], "<length>{1,4} | <%>{1,4}", "the corners from the top left"), ("Paint", <String?>["border-top-left-radius", "border-top-right-radius"], "<length> | <%>", ""), ("Paint", <String?>["border-bottom-right-radius", "border-bottom-left-radius"], "<length> | <%>", ""), ("Paint", <String?>["box-shadow"], "<length> <length> <color> | <length> <length> <length> <length> <color> | none", ""), ("Text", <String?>["color"], "<color>", "not currentColor"), ("Text", <String?>["font-family"], "sans-serif | monospace | Liberation Sans | Arial | Arimo | Helvetica", "one family"), ("Text", <String?>["font-size"], "<length>", ""), ("Text", <String?>["font-weight"], "normal | bold | 400 | 700", "or another of 100 to 900"), ("Text", <String?>["font-style"], "normal | italic", ""), ("Text", <String?>["line-height"], "normal | <n> | <length>", "<n> times the font size"), ("Text", <String?>["text-align"], "left | center | right", ""), ("Text", <String?>["white-space"], "normal | nowrap | pre", ""), ("Text", <String?>["text-overflow"], "clip | ellipsis", ""), ("Text", <String?>["text-transform"], "none | uppercase", ""), ("Text", <String?>["text-decoration"], "none | underline | line-through", ""), ("Text", <String?>["letter-spacing"], "normal | <length>", ""), ("List", <String?>["list-style", "list-style-type"], "disc | decimal | none", "on a ul, an ol or an li"), ("Table", <String?>["table-layout"], "auto | fixed", "fixed needs the table's width"), ("Table", <String?>["vertical-align"], "top | middle | bottom", "on a cell"), ("Not drawn", <String?>["text-shadow", "filter", "backdrop-filter", "cursor", "pointer-events", "user-select"], "<any>", ""), ("Not drawn", <String?>["-webkit-font-smoothing", "-moz-osx-font-smoothing", "text-rendering"], "<any>", ""), ("Not drawn", <String?>["transition", "transition-property", "transition-duration", "transition-delay", "will-change"], "<any>", ""), ("Not drawn", <String?>["transition-timing-function", "transition-behavior", "animation", "animation-name"], "<any>", ""), ("Not drawn", <String?>["animation-duration", "animation-timing-function", "animation-delay", "animation-direction"], "<any>", ""), ("Not drawn", <String?>["animation-iteration-count", "animation-fill-mode", "animation-play-state", "animation-composition"], "<any>", "")];
	}

	static Set<String> buildTaken() {
		List<String> names = <String>[];
		List<(String, List<String?>, String, String)?> t20449_a = MockupProperties.Table;
		int t20450_o = 0;
		int t20451_n = MockupProperties.Table.length;
		for (int t20452_i = 0; t20452_i < t20451_n; t20452_i++) {
			(String, List<String?>, String, String) t20453_e = t20449_a[t20450_o + t20452_i]!;
			String row_1 = t20453_e.$1;
			List<String?> row_2 = t20453_e.$2;
			String row_3 = t20453_e.$3;
			String row_4 = t20453_e.$4;
			{
				List<String?> t20454_a = row_2;
				int t20455_o = 0;
				int t20456_n = row_2.length;
				for (int t20457_i = 0; t20457_i < t20456_n; t20457_i++) {
					String name = t20454_a[t20455_o + t20457_i]!;
					{
						names.add(name);
					}
				}
			}
		}
		return <String>{...names};
	}

	static Set<String> buildGridOutside() {
		return <String>{"grid-template-rows", "grid-template-areas", "grid-template", "grid", "grid-area", "grid-row", "grid-row-start", "grid-row-end", "grid-column-start", "grid-column-end", "grid-auto-flow", "grid-auto-rows", "grid-auto-columns", "justify-items", "justify-self", "place-items", "place-self"};
	}

	static List<String?> buildSides() {
		return <String?>["top", "right", "bottom", "left"];
	}

	static List<String?> buildCorners() {
		return <String?>["border-top-left-radius", "border-top-right-radius", "border-bottom-right-radius", "border-bottom-left-radius"];
	}

	static Set<String> buildMotion() {
		return <String>{"transition", "transition-property", "transition-duration", "transition-timing-function", "transition-delay", "transition-behavior", "animation", "animation-name", "animation-duration", "animation-timing-function", "animation-delay", "animation-iteration-count", "animation-direction", "animation-fill-mode", "animation-play-state", "animation-composition", "will-change"};
	}

	static List<String?> buildGradients() {
		return <String?>["linear-gradient", "radial-gradient", "conic-gradient", "repeating-linear-gradient", "repeating-radial-gradient", "repeating-conic-gradient"];
	}

	static List<String?> buildDropped() {
		return <String?>["rotate", "rotateX", "rotateY", "rotateZ", "rotate3d", "scale", "scaleX", "scaleY", "scaleZ", "scale3d", "skew", "skewX", "skewY", "matrix", "matrix3d"];
	}

	static MermaidDiagnostic? check(MockupDeclaration declaration) {
		if (declaration.property.startsWith("--")) {
			return (declaration.property.length > 2) ? null : MockupProblems.error("UnknownProperty", "A custom property has a name after '--', such as --accent.", declaration.line, declaration.column, declaration.length, null);
		}
		String? value = declaration.value.contains("var(") ? null : declaration.value;
		(String, String)? t20458_p;
		return ((t20458_p = MockupProperties.applyMockupStyleStringString(MockupStyle(), declaration.property, value)) != null) ? MockupProblems.error(t20458_p!.$1, t20458_p!.$2, declaration.line, declaration.column, declaration.length, null) : null;
	}

	static (String, String)? applyMockupStyleStringString(MockupStyle style, String property, String? value) {
		return MockupProperties.applyMockupStyleStringStringOutString(style, property, value, List<String?>.filled(1, null));
	}

	static (String, String)? applyMockupStyleStringStringOutString(MockupStyle style, String property, String? value, List<String?> approximated) {
		approximated[0] = null;
		if (MockupProperties.GridOutside.contains(property)) {
			return ("InvalidValue", (value == null) ? "'${property}' is not supported. A grid's columns are lengths, percentages and fr, such as 'repeat(3, 1fr)' or '200px 1fr', and an item spans them with 'grid-column: span 2'. Its rows are as tall as their content." : "'${property}: ${value!}' is not supported. A grid's columns are lengths, percentages and fr, such as 'repeat(3, 1fr)' or '200px 1fr', and an item spans them with 'grid-column: span 2'. Its rows are as tall as their content.");
		}
		List<String?> expected = List<String?>.filled(1, null);
		List<String?> drawn = List<String?>.filled(1, null);
		if ((!MockupProperties.Taken.contains(property)) || (!MockupProperties.set(style, property, value ?? "", value == null, expected, drawn))) {
			return ("UnknownProperty", "'${property}' is not supported. ${MockupProperties.hint(property)}");
		}
		if ((expected[0] == null) || (value == null)) {
			approximated[0] = ((drawn[0] == null) || (value == null)) ? null : "'${property}: ${value!}' ${drawn[0]!}";
			return null;
		}
		return ("InvalidValue", "'${property}: ${value!}' is not supported. ${expected[0]!}");
	}

	static String hint(String property) {
		return ((property == "float") || (property == "clear")) ? "A box is a flex container: use flex-direction: row and justify-content." : (((property == "border-collapse") || (property == "border-spacing")) ? "A cell's borders are drawn as written with no space between cells, so a ruled table is a bottom border on each cell, such as 'td { border-bottom: 1px solid #ccc }'." : "The properties are those 'stm mockup --reference' lists: flex, grid, size, space, position, paint, text, list and table.");
	}

	static bool set(MockupStyle style, String property, String value, bool nameOnly, List<String?> expected, List<String?> drawn) {
		expected[0] = null;
		drawn[0] = null;
		String? reason = null;
		if ((reason = MockupProperties.approximate(property)) != null) {
			expected[0] = (nameOnly || (StringTrim.trimString(value).length > 0)) ? null : "${property} needs a value.";
			String t20460_p;
			drawn[0] = (nameOnly || (((t20460_p = StringTrim.trimString(value)) == "none") || (t20460_p == "auto"))) ? null : reason!;
			return true;
		}
		List<String?> parts = nameOnly ? (<String?>[]) : MockupProperties.split(value);
		String one = (parts.length == 1) ? parts[0]! : "";
		if (property == "display") {
			int? display = (one == "flex") ? 1 : ((one == "block") ? 2 : ((one == "inline-flex") ? 3 : ((one == "inline-block") ? 4 : ((one == "grid") ? 5 : ((one == "none") ? 6 : null)))));
			expected[0] = (display == null) ? "display is flex, block, inline-flex, inline-block, grid or none." : null;
			style.display = display ?? style.display;
			return true;
		} else if (property == "grid-template-columns") {
			expected[0] = MockupProperties.setTracks(style, parts) ? null : "A grid's columns are lengths, percentages and fr, such as 'repeat(3, 1fr)' or '200px 1fr', and an item spans them with 'grid-column: span 2'. Its rows are as tall as their content.";
			return true;
		} else if (property == "grid-column") {
			expected[0] = MockupProperties.setSpan(style, parts) ? null : "A grid's columns are lengths, percentages and fr, such as 'repeat(3, 1fr)' or '200px 1fr', and an item spans them with 'grid-column: span 2'. Its rows are as tall as their content.";
			return true;
		} else if (property == "position") {
			int? position = (one == "static") ? 0 : ((one == "relative") ? 1 : ((one == "absolute") ? 2 : null));
			expected[0] = (position == null) ? "position is static, relative or absolute. fixed and sticky are not supported." : null;
			style.position = position ?? style.position;
			return true;
		} else if ((((property == "top") || (property == "right")) || (property == "bottom")) || (property == "left")) {
			List<MockupLength?> offset = List<MockupLength?>.filled(1, null);
			offset[0] = MockupLength.auto;
			expected[0] = ((one == "auto") || MockupProperties.signed(one, style, offset)) ? null : "${property} is a length, a percentage or auto.";
			style.offsets[ArrayIndexOf.indexOfStringArrayString(MockupProperties.Sides, property)] = offset[0]!;
			return true;
		} else if (property == "z-index") {
			Int32List z = Int32List(1);
			z[0] = 0;
			bool auto = one == "auto";
			expected[0] = (auto || IntParse.tryParseStringIntOutInt(one, 4, z)) ? null : "z-index is a whole number or auto.";
			style.zIndex = (auto || (expected[0] != null)) ? null : z[0];
			return true;
		} else if (property == "flex-direction") {
			expected[0] = ((one == "row") || (one == "column")) ? null : "flex-direction is column or row.";
			style.row = one == "row";
			style.directionSet = expected[0] == null;
			return true;
		} else if (property == "flex-wrap") {
			expected[0] = ((one == "wrap") || (one == "nowrap")) ? null : "flex-wrap is nowrap or wrap.";
			style.wrap = one == "wrap";
			return true;
		} else if (property == "justify-content") {
			int? justify = (one == "flex-start") ? 0 : ((one == "center") ? 1 : ((one == "flex-end") ? 2 : ((one == "space-between") ? 3 : ((one == "space-around") ? 4 : ((one == "space-evenly") ? 5 : null)))));
			expected[0] = (justify == null) ? "justify-content is flex-start, center, flex-end, space-between, space-around or space-evenly." : null;
			style.justify = justify ?? style.justify;
			return true;
		} else if ((property == "align-items") || (property == "align-self")) {
			int? align = (one == "stretch") ? 1 : ((one == "flex-start") ? 2 : ((one == "center") ? 3 : ((one == "flex-end") ? 4 : (((one == "auto") && (property == "align-self")) ? 0 : null))));
			expected[0] = (align == null) ? "${property} is stretch, flex-start, center or flex-end." : null;
			if ((align != null) && (property == "align-items")) {
				style.alignItems = align!;
			} else if (align != null) {
				style.alignSelf = align!;
			}
			return true;
		} else if (property == "gap") {
			Float64List rowGap = Float64List(1);
			Float64List columnGap = Float64List(1);
			int t20461_p;
			if (((((((t20461_p = parts.length) == 1) || (t20461_p == 2)) && MockupProperties.pixels(parts[0]!, style, rowGap, false)) && MockupProperties.pixels(parts[parts.length - 1]!, style, columnGap, false)) && (rowGap[0] >= 0.0)) && (columnGap[0] >= 0.0)) {
				style.rowGap = rowGap[0];
				style.columnGap = columnGap[0];
			} else {
				expected[0] = "gap is one or two lengths, such as 8px or 1rem.";
			}
			return true;
		} else if ((property == "row-gap") || (property == "column-gap")) {
			Float64List gap = Float64List(1);
			if (MockupProperties.pixels(one, style, gap, false) && (gap[0] >= 0.0)) {
				if (property == "row-gap") {
					style.rowGap = gap[0];
				} else {
					style.columnGap = gap[0];
				}
			} else {
				expected[0] = "${property} is a length, such as 8px or 1rem.";
			}
			return true;
		} else if (property == "flex") {
			expected[0] = MockupProperties.setFlex(style, parts) ? null : "flex is a number, none, auto, or a grow factor, a shrink factor and a basis, such as 1 1 120px.";
			return true;
		} else if ((property == "flex-grow") || (property == "flex-shrink")) {
			Float64List factor = Float64List(1);
			if (MockupProperties.number(chars(one), 0, one.length, factor) && (factor[0] >= 0.0)) {
				if (property == "flex-grow") {
					style.grow = factor[0];
				} else {
					style.shrink = factor[0];
				}
			} else {
				expected[0] = "${property} is a number of 0 or more.";
			}
			return true;
		} else if (property == "flex-basis") {
			List<MockupLength?> basis = List<MockupLength?>.filled(1, null);
			expected[0] = MockupProperties.size(one, style, "auto", basis) ? null : "flex-basis is a length, a percentage or auto.";
			style.basis = basis[0]!;
			return true;
		} else if ((((property == "width") || (property == "height")) || (property == "min-width")) || (property == "min-height")) {
			List<MockupLength?> size = List<MockupLength?>.filled(1, null);
			expected[0] = MockupProperties.size(one, style, "auto", size) ? null : "${property} is a length, a percentage or auto. Viewport units and calc() are not supported.";
			if (property == "width") {
				style.width = size[0]!;
			} else if (property == "height") {
				style.height = size[0]!;
			} else if (property == "min-width") {
				style.minWidth = size[0]!;
			} else {
				style.minHeight = size[0]!;
			}
			return true;
		} else if ((property == "max-width") || (property == "max-height")) {
			List<MockupLength?> most = List<MockupLength?>.filled(1, null);
			expected[0] = MockupProperties.size(one, style, "none", most) ? null : "${property} is a length, a percentage or none.";
			if (property == "max-width") {
				style.maxWidth = most[0]!;
			} else {
				style.maxHeight = most[0]!;
			}
			return true;
		} else if ((property == "padding") || (property == "margin")) {
			expected[0] = MockupProperties.box(parts, style, property == "margin") ? null : ((property == "margin") ? "margin is one to four lengths or auto, such as 8px 12px or 0 auto." : "padding is one to four lengths, such as 8px 12px or 1.5rem.");
			return true;
		} else if (property == "overflow") {
			expected[0] = ((one == "visible") || (one == "hidden")) ? null : "overflow is visible or hidden.";
			style.overflowHidden = one == "hidden";
			return true;
		} else if (property == "visibility") {
			expected[0] = ((one == "visible") || (one == "hidden")) ? null : "visibility is visible or hidden.";
			style.visibilityHidden = one == "hidden";
			return true;
		} else if (property == "background-color") {
			List<MockupColor?> background = List<MockupColor?>.filled(1, null);
			expected[0] = MockupProperties.color(one, background) ? null : "${property} is a colour: hex, rgb(), rgba(), a CSS colour name, transparent or currentColor.";
			style.background = background[0]!;
			return true;
		} else if ((property == "background") || (property == "background-image")) {
			expected[0] = MockupProperties.setBackground(style, property == "background", parts, drawn) ? null : ((property == "background") ? "background is a colour: hex, rgb(), rgba(), a CSS colour name, transparent or currentColor. A gradient is drawn as its first colour." : "background-image is none or a gradient, which is drawn as its first colour.");
			return true;
		} else if (property == "opacity") {
			Float64List opacity = Float64List(1);
			double t20462_p = 0.0;
			expected[0] = (MockupProperties.number(chars(one), 0, one.length, opacity) && (((t20462_p = opacity[0]) >= 0.0) && (t20462_p <= 1.0))) ? null : "opacity is a number from 0 to 1.";
			style.opacity = (expected[0] == null) ? opacity[0] : style.opacity;
			return true;
		} else if (property == "border-radius") {
			expected[0] = MockupProperties.setRadii(style, parts) ? null : "border-radius is one to four lengths or percentages, such as 8px or 8px 8px 0 0.";
			return true;
		} else if ((((property == "border-top-left-radius") || (property == "border-top-right-radius")) || (property == "border-bottom-right-radius")) || (property == "border-bottom-left-radius")) {
			List<MockupLength?> corner = List<MockupLength?>.filled(1, null);
			if (MockupProperties.size(one, style, "", corner)) {
				style.radii[ArrayIndexOf.indexOfStringArrayString(MockupProperties.Corners, property)] = corner[0]!;
			} else {
				expected[0] = "${property} is a length or a percentage, such as 8px.";
			}
			return true;
		} else if (property == "box-shadow") {
			expected[0] = (nameOnly || MockupProperties.setShadow(style, value, drawn)) ? null : "box-shadow is none, or an x offset, a y offset, an optional blur and spread, and a colour, such as 0 2px rgba(0, 0, 0, 0.2). A blur is drawn as no blur.";
			return true;
		} else if (property == "transform") {
			expected[0] = (nameOnly || MockupProperties.setTransform(style, parts, drawn)) ? null : "transform is none, or translate(), translateX() and translateY() of lengths and percentages. rotate(), scale(), skew() and matrix() are drawn as if they were not there.";
			return true;
		} else if (property == "color") {
			List<MockupColor?> color = List<MockupColor?>.filled(1, null);
			expected[0] = (MockupProperties.color(one, color) && (!color[0]!.current)) ? null : "color is a colour: hex, rgb(), rgba(), a CSS colour name or transparent.";
			style.color = (expected[0] == null) ? color[0]! : style.color;
			return true;
		} else if (property == "font-family") {
			String family = StringTrim.trimStringCharSpan(StringTrim.trimString(value), Uint16List.fromList([34, 39]), 0, 2);
			expected[0] = (FontTables.findFamily(chars(family), 0, family.length) >= 0) ? null : "A font family is one STM measures: sans-serif, Liberation Sans, Arial, Arimo, Helvetica, monospace, Liberation Mono or Cousine.";
			style.fontFamily = (expected[0] == null) ? family : style.fontFamily;
			return true;
		} else if (property == "font-size") {
			Float64List fontSize = Float64List(1);
			expected[0] = (MockupProperties.pixels(one, style, fontSize, true) && (fontSize[0] > 0.0)) ? null : "font-size is a length, such as 14px or 1.25em.";
			style.fontSize = (expected[0] == null) ? fontSize[0] : style.fontSize;
			return true;
		} else if (property == "font-weight") {
			Int32List number = Int32List(1);
			int t20463_p = 0;
			int weight = (one == "normal") ? 400 : ((one == "bold") ? 700 : ((IntParse.tryParseStringIntOutInt(one, 0, number) && (((t20463_p = number[0]) >= 100) && (t20463_p <= 900))) ? number[0] : 0));
			expected[0] = (weight == 0) ? "font-weight is normal, bold or a number from 100 to 900." : null;
			style.fontWeight = (weight == 0) ? style.fontWeight : weight;
			return true;
		} else if (property == "font-style") {
			expected[0] = ((one == "normal") || (one == "italic")) ? null : "font-style is normal or italic.";
			style.italic = one == "italic";
			return true;
		} else if (property == "line-height") {
			if (one == "normal") {
				style.lineHeight = 0.0;
				style.lineHeightIsFactor = false;
			} else {
				Float64List lines = Float64List(1);
				if (MockupProperties.number(chars(one), 0, one.length, lines) && (lines[0] > 0.0)) {
					style.lineHeight = lines[0];
					style.lineHeightIsFactor = true;
				} else {
					Float64List height = Float64List(1);
					if (((one != "0") && MockupProperties.pixels(one, style, height, false)) && (height[0] > 0.0)) {
						style.lineHeight = height[0];
						style.lineHeightIsFactor = false;
					} else {
						expected[0] = "line-height is normal, a number such as 1.4, or a length such as 20px.";
					}
				}
			}
			return true;
		} else if (property == "text-align") {
			int? textAlign = (one == "left") ? 0 : ((one == "center") ? 1 : ((one == "right") ? 2 : null));
			expected[0] = (textAlign == null) ? "text-align is left, center or right." : null;
			style.textAlign = textAlign ?? style.textAlign;
			return true;
		} else if (property == "white-space") {
			expected[0] = (((one == "normal") || (one == "nowrap")) || (one == "pre")) ? null : "white-space is normal, nowrap or pre.";
			style.noWrap = (one == "nowrap") || (one == "pre");
			style.keepsSpaces = one == "pre";
			return true;
		} else if (property == "text-overflow") {
			expected[0] = ((one == "clip") || (one == "ellipsis")) ? null : "text-overflow is clip or ellipsis.";
			style.ellipsis = one == "ellipsis";
			return true;
		} else if (property == "letter-spacing") {
			if (one == "normal") {
				style.letterSpacing = 0.0;
			} else {
				Float64List spacing = Float64List(1);
				if (MockupProperties.pixels(one, style, spacing, false)) {
					style.letterSpacing = spacing[0];
				} else {
					expected[0] = "letter-spacing is normal or a length, such as 0.5px or 0.05em.";
				}
			}
			return true;
		} else if (property == "text-transform") {
			expected[0] = ((one == "none") || (one == "uppercase")) ? null : "text-transform is none or uppercase.";
			style.uppercase = one == "uppercase";
			return true;
		} else if (property == "table-layout") {
			expected[0] = ((one == "auto") || (one == "fixed")) ? null : "table-layout is auto or fixed.";
			style.fixedLayout = one == "fixed";
			return true;
		} else if (property == "vertical-align") {
			int? verticalAlign = (one == "top") ? 0 : ((one == "middle") ? 1 : ((one == "bottom") ? 2 : null));
			expected[0] = (verticalAlign == null) ? "vertical-align is top, middle or bottom, and places what a cell holds in its row." : null;
			style.verticalAlign = verticalAlign ?? style.verticalAlign;
			return true;
		} else if (property == "text-decoration") {
			int? decoration = (one == "none") ? 0 : ((one == "underline") ? 1 : ((one == "line-through") ? 2 : null));
			expected[0] = (decoration == null) ? "text-decoration is none, underline or line-through." : null;
			style.decoration = decoration ?? style.decoration;
			return true;
		} else if ((property == "list-style") || (property == "list-style-type")) {
			int? listStyle = (one == "disc") ? 0 : ((one == "decimal") ? 1 : ((one == "none") ? 2 : null));
			expected[0] = (listStyle == null) ? "${property} is disc, decimal or none." : null;
			style.listStyle = listStyle ?? style.listStyle;
			return true;
		}
		return MockupProperties.setBorder(style, property, parts, expected) || MockupProperties.setSide(style, property, one, expected);
	}

	static String? approximate(String property) {
		return (property == "text-shadow") ? "is not drawn, because a text has no shadow in a mockup." : (((property == "filter") || (property == "backdrop-filter")) ? "is not drawn, because flutter_svg draws no filter." : ((((property == "cursor") || (property == "pointer-events")) || (property == "user-select")) ? "is not drawn, because a picture has no pointer." : ((((property == "-webkit-font-smoothing") || (property == "-moz-osx-font-smoothing")) || (property == "text-rendering")) ? "is not drawn, because the viewer draws the text its own way." : (MockupProperties.Motion.contains(property) ? "is not drawn. A mockup moves only through its front matter's animation block." : null))));
	}

	static bool setSide(MockupStyle style, String property, String one, List<String?> expected) {
		expected[0] = null;
		bool margin = property.startsWith("margin-");
		if ((!margin) && (!property.startsWith("padding-"))) {
			return false;
		}
		int t20464_s = margin ? 7 : 8;
		int side = ArrayIndexOf.indexOfStringArrayString(MockupProperties.Sides, property.substring(t20464_s, property.length));
		if (side < 0) {
			return false;
		}
		if (margin && (one == "auto")) {
			style.margin[side] = 0.0;
			style.marginAuto[side] = true;
		} else {
			Float64List pixels = Float64List(1);
			if (MockupProperties.pixels(one, style, pixels, false) && (margin || (pixels[0] >= 0.0))) {
				(margin ? style.margin : style.padding)[side] = pixels[0];
				if (margin) {
					style.marginAuto[side] = false;
				}
			} else {
				expected[0] = margin ? "${property} is a length or auto, such as 8px." : "${property} is a length, such as 8px or 1rem.";
			}
		}
		return true;
	}

	static bool setBorder(MockupStyle style, String property, List<String?> parts, List<String?> expected) {
		expected[0] = null;
		if ((property != "border") && (!property.startsWith("border-"))) {
			return false;
		}
		String rest = (property.length > 7) ? property.substring(7, property.length) : "";
		int first = 0;
		int last = 3;
		List<String?> t20465_a = MockupProperties.Sides;
		int t20466_o = 0;
		int t20467_n = MockupProperties.Sides.length;
		for (int t20468_i = 0; t20468_i < t20467_n; t20468_i++) {
			String side = t20465_a[t20466_o + t20468_i]!;
			{
				if (rest.startsWith(side) && ((rest.length == side.length) || (rest.codeUnitAt(side.length) == 45))) {
					first = last = ArrayIndexOf.indexOfStringArrayString(MockupProperties.Sides, side);
					rest = (rest.length > side.length) ? rest.substring(side.length + 1, rest.length) : "";
				}
			}
		}
		String t20469_p;
		if (!(((((t20469_p = rest) == "") || (t20469_p == "width")) || (t20469_p == "style")) || (t20469_p == "color"))) {
			return false;
		}
		int t20470_p = 0;
		if (((rest.length > 0) && (first != last)) && (((t20470_p = parts.length) > 1) && (t20470_p <= 4))) {
			for (int side = 0; side < 4; side++) {
				String? part_ = parts[(side < parts.length) ? side : (((side == 3) && (parts.length == 3)) ? 1 : (side - 2))];
				if (!MockupProperties.setBorderPart(style, rest, part_!, side, side)) {
					expected[0] = MockupProperties.borderExpected(property, rest);
				}
			}
			return true;
		}
		if (rest.length > 0) {
			if ((parts.length != 1) || (!MockupProperties.setBorderPart(style, rest, parts[0]!, first, last))) {
				expected[0] = MockupProperties.borderExpected(property, rest);
			}
			return true;
		}
		int t20471_p;
		if (((t20471_p = parts.length) == 0) || (t20471_p > 3)) {
			expected[0] = MockupProperties.borderExpected(property, rest);
			return true;
		}
		for (int side = first; side <= last; side++) {
			style.borderWidth[side] = 3.0;
			style.borderStyle[side] = 0;
			style.borderColor[side] = MockupColor.currentColor;
		}
		List<String?> t20472_a = parts;
		int t20473_o = 0;
		int t20474_n = parts.length;
		for (int t20475_i = 0; t20475_i < t20474_n; t20475_i++) {
			String part_ = t20472_a[t20473_o + t20475_i]!;
			{
				if (((!MockupProperties.setBorderPart(style, "width", part_, first, last)) && (!MockupProperties.setBorderPart(style, "style", part_, first, last))) && (!MockupProperties.setBorderPart(style, "color", part_, first, last))) {
					expected[0] = MockupProperties.borderExpected(property, rest);
				}
			}
		}
		return true;
	}

	static String borderExpected(String property, String part_) {
		return (part_ == "width") ? "${property} is a length, such as 1px." : ((part_ == "style") ? "${property} is solid, dashed, dotted or none." : ((part_ == "color") ? "${property} is a colour: hex, rgb(), rgba(), a CSS colour name, transparent or currentColor." : "${property} is a width, a style of solid, dashed, dotted or none, and a colour, such as 1px solid #ccc."));
	}

	static bool setBorderPart(MockupStyle style, String part_, String value, int first, int last) {
		Float64List width = Float64List(1);
		width[0] = 0.0;
		List<MockupColor?> color = List<MockupColor?>.filled(1, null);
		color[0] = MockupColor();
		int? line = (value == "none") ? 0 : ((value == "solid") ? 1 : ((value == "dashed") ? 2 : ((value == "dotted") ? 3 : null)));
		if ((part_ == "width") ? (!(MockupProperties.pixels(value, style, width, false) && (width[0] >= 0.0))) : ((part_ == "style") ? (line == null) : (!MockupProperties.color(value, color)))) {
			return false;
		}
		for (int side = first; side <= last; side++) {
			if (part_ == "width") {
				style.borderWidth[side] = width[0];
			} else if (part_ == "style") {
				style.borderStyle[side] = line ?? 0;
			} else {
				style.borderColor[side] = color[0]!;
			}
		}
		return true;
	}

	static bool setFlex(MockupStyle style, List<String?> parts) {
		if ((parts.length == 1) && (parts[0]! == "none")) {
			MockupLength t20476_d = MockupLength.auto;
			style.grow = 0.0;
			style.shrink = 0.0;
			style.basis = t20476_d;
			return true;
		}
		if ((parts.length == 1) && (parts[0]! == "auto")) {
			MockupLength t20477_d = MockupLength.auto;
			style.grow = 1.0;
			style.shrink = 1.0;
			style.basis = t20477_d;
			return true;
		}
		Float64List grow = Float64List(1);
		if (((parts.length == 1) && MockupProperties.number(chars(parts[0]!), 0, parts[0]!.length, grow)) && (grow[0] >= 0.0)) {
			double t20478_d = grow[0];
			MockupLength t20479_d = MockupLength.ofPwtUnitDouble(1, 0.0);
			style.grow = t20478_d;
			style.shrink = 1.0;
			style.basis = t20479_d;
			return true;
		}
		Float64List shrink = Float64List(1);
		List<MockupLength?> basis = List<MockupLength?>.filled(1, null);
		if ((((((parts.length == 3) && MockupProperties.number(chars(parts[0]!), 0, parts[0]!.length, grow)) && (grow[0] >= 0.0)) && MockupProperties.number(chars(parts[1]!), 0, parts[1]!.length, shrink)) && (shrink[0] >= 0.0)) && MockupProperties.size(parts[2]!, style, "auto", basis)) {
			double t20480_d = grow[0];
			double t20481_d = shrink[0];
			MockupLength t20482_d = basis[0]!;
			style.grow = t20480_d;
			style.shrink = t20481_d;
			style.basis = t20482_d;
			return true;
		}
		return false;
	}

	static bool setShadow(MockupStyle style, String value, List<String?> drawn) {
		drawn[0] = null;
		List<String> shadows = MockupProperties.splitCommas(value);
		if ((shadows.length == 1) && (shadows[0] == "none")) {
			style.hasShadow = false;
			return true;
		}
		bool inset = false;
		bool blurred = false;
		String shown = "";
		int lengths_n = 4;
		int lengths_o = stack.allocF64(lengths_n);
		Float64List lengths_a = stack.f64;
		final lengths_ma = lengths_a;
		final lengths_mo = lengths_o;
		try {
			for (int i = 0; i < shadows.length; i++) {
				List<String?> parts = MockupProperties.split(shadows[i]);
				int count = 0;
				bool hasColor = false;
				List<MockupColor?> color = List<MockupColor?>.filled(1, null);
				color[0] = MockupColor.currentColor;
				bool isInset = false;
				int blur = -1;
				for (int p = 0; p < parts.length; p++) {
					if ((parts[p]! == "inset") && (!isInset)) {
						isInset = true;
					} else {
						bool t20487_b = count < 4;
						if (t20487_b) {
							int t20483_b = lengths_o + count;
							Float64List t20484_r = Float64List(1);
							t20484_r[0] = lengths_a[t20483_b];
							bool t20485_v;
							try {
								t20485_v = MockupProperties.pixels(parts[p]!, style, t20484_r, false);
							} finally {
								lengths_a[t20483_b] = t20484_r[0];
							}
							t20487_b = t20485_v;
						}
						if (t20487_b) {
							blur = (count == 2) ? p : blur;
							count++;
						} else if ((!hasColor) && MockupProperties.color(parts[p]!, color)) {
							hasColor = true;
						} else {
							return false;
						}
					}
				}
				if ((count < 2) || ((count > 2) && (lengths_a[lengths_o + 2] < 0.0))) {
					return false;
				}
				if (i > 0) {
					continue;
				}
				inset = isInset;
				blurred = (count > 2) && (lengths_a[lengths_o + 2] != 0.0);
				List<String> kept = <String>[];
				for (int p = 0; p < parts.length; p++) {
					if ((parts[p]! != "inset") && ((p != blur) || (!blurred))) {
						kept.add(parts[p]!);
					}
				}
				shown = StringJoin.joinCharIEnumerable(32, kept);
				style.hasShadow = !isInset;
				style.shadowX = lengths_a[lengths_o];
				style.shadowY = lengths_a[lengths_o + 1];
				style.shadowSpread = (count > 3) ? lengths_a[lengths_o + 3] : 0.0;
				style.shadowColor = color[0]!;
			}
			bool several = shadows.length > 1;
			drawn[0] = inset ? "is not drawn, because a mockup draws no inset shadow." : (several ? (blurred ? "is drawn as its first shadow without its blur, as ${shown}." : "is drawn as its first shadow, ${shown}.") : (blurred ? "is drawn without its blur, as ${shown}." : null));
			return true;
		} finally {
			stack.freeF64(lengths_ma, lengths_mo);
		}
	}

	static bool setBackground(MockupStyle style, bool shorthand, List<String?> parts, List<String?> drawn) {
		drawn[0] = null;
		if (parts.length != 1) {
			return false;
		}
		String? one = parts[0];
		if (one! == "none") {
			style.background = shorthand ? MockupColor.transparent : style.background;
			return true;
		}
		List<MockupColor?> color = List<MockupColor?>.filled(1, null);
		if (shorthand && MockupProperties.color(one!, color)) {
			style.background = color[0]!;
			return true;
		}
		int open = one!.indexOf(String.fromCharCode(40));
		if ((open < 0) || (!one!.endsWith(String.fromCharCode(41)))) {
			return false;
		}
		String name = one!.substring(0, open);
		if (name == "url") {
			style.background = shorthand ? MockupColor.transparent : style.background;
			drawn[0] = "is not drawn, because STM fetches no image.";
			return true;
		}
		if (ArrayIndexOf.indexOfStringArrayString(MockupProperties.Gradients, name) < 0) {
			return false;
		}
		List<String> t20488_l = MockupProperties.splitCommas(one!.substring(open + 1, one!.length - 1));
		int t20489_n = t20488_l.length;
		for (int t20490_i = 0; t20490_i < t20489_n; t20490_i++) {
			String argument = t20488_l[t20490_i];
			{
				List<String?> t20491_a = MockupProperties.split(argument);
				int t20492_o = 0;
				int t20493_n = t20491_a.length;
				for (int t20494_i = 0; t20494_i < t20493_n; t20494_i++) {
					String part_ = t20491_a[t20492_o + t20494_i]!;
					{
						List<MockupColor?> first = List<MockupColor?>.filled(1, null);
						if (MockupProperties.color(part_, first)) {
							style.background = first[0]!;
							drawn[0] = "is drawn as its first colour, ${part_}.";
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	static bool setTransform(MockupStyle style, List<String?> parts, List<String?> drawn) {
		drawn[0] = null;
		List<MockupLength?> x = List<MockupLength?>.filled(1, null);
		x[0] = MockupLength.ofPwtUnitDouble(1, 0.0);
		List<MockupLength?> y = List<MockupLength?>.filled(1, null);
		y[0] = MockupLength.ofPwtUnitDouble(1, 0.0);
		if ((parts.length == 1) && (parts[0]! == "none")) {
			MockupLength t20495_d = x[0]!;
			MockupLength t20496_d = y[0]!;
			style.translateX = t20495_d;
			style.translateY = t20496_d;
			return true;
		}
		if (parts.length == 0) {
			return false;
		}
		List<String> dropped = <String>[];
		List<String> kept = <String>[];
		List<String?> t20497_a = parts;
		int t20498_o = 0;
		int t20499_n = parts.length;
		for (int t20500_i = 0; t20500_i < t20499_n; t20500_i++) {
			String part_ = t20497_a[t20498_o + t20500_i]!;
			{
				int open = part_.indexOf(String.fromCharCode(40));
				if ((open <= 0) || (!part_.endsWith(String.fromCharCode(41)))) {
					return false;
				}
				String name = part_.substring(0, open);
				List<String> arguments_ = MockupProperties.splitCommas(part_.substring(open + 1, part_.length - 1));
				if (ArrayIndexOf.indexOfStringArrayString(MockupProperties.Dropped, name) >= 0) {
					dropped.add(part_);
					continue;
				}
				int t20501_p = 0;
				bool ok = (name == "translate") ? (((((t20501_p = arguments_.length) == 1) || (t20501_p == 2)) && MockupProperties.move(x, arguments_[0], style)) && ((arguments_.length == 1) || MockupProperties.move(y, arguments_[1], style))) : ((name == "translateX") ? ((arguments_.length == 1) && MockupProperties.move(x, arguments_[0], style)) : ((name == "translateY") ? ((arguments_.length == 1) && MockupProperties.move(y, arguments_[0], style)) : false));
				if (!ok) {
					return false;
				}
				kept.add(part_);
			}
		}
		MockupLength t20502_d = x[0]!;
		MockupLength t20503_d = y[0]!;
		style.translateX = t20502_d;
		style.translateY = t20503_d;
		if (dropped.length > 0) {
			String t20506_c;
			if (kept.length > 0) {
				List<String?> t20504_a = List<String?>.of(<String?>[...dropped], growable: false);
				t20506_c = "is drawn without ${MockupProblems.list(t20504_a, 0, t20504_a.length, "and")}, as ${StringJoin.joinCharIEnumerable(32, kept)}.";
			} else {
				List<String?> t20505_a = List<String?>.of(<String?>[...dropped], growable: false);
				t20506_c = "is drawn without ${MockupProblems.list(t20505_a, 0, t20505_a.length, "and")}.";
			}
			drawn[0] = t20506_c;
		}
		return true;
	}

	static bool move(List<MockupLength?> total, String text, MockupStyle style) {
		List<MockupLength?> length = List<MockupLength?>.filled(1, null);
		if (!MockupProperties.signed(text, style, length)) {
			return false;
		}
		if (length[0]!.value == 0.0) {
			return true;
		}
		if ((total[0]!.value != 0.0) && (total[0]!.unit != length[0]!.unit)) {
			return false;
		}
		total[0] = MockupLength.ofPwtUnitDouble(length[0]!.unit, total[0]!.value + length[0]!.value);
		return true;
	}

	static bool setRadii(MockupStyle style, List<String?> parts) {
		int t20507_p;
		if (((t20507_p = parts.length) == 0) || (t20507_p > 4)) {
			return false;
		}
		List<MockupLength?> t20508_a = List<MockupLength?>.filled(4, null);
		List<MockupLength?> values_a = t20508_a;
		int values_o = 0;
		int values_n = t20508_a.length;
		for (int i = 0; i < parts.length; i++) {
			int t20509_b = values_o + i;
			List<MockupLength?> t20510_r = List<MockupLength?>.filled(1, null);
			t20510_r[0] = values_a[t20509_b];
			bool t20511_v;
			try {
				t20511_v = MockupProperties.size(parts[i]!, style, "", t20510_r);
			} finally {
				values_a[t20509_b] = t20510_r[0];
			}
			if (!t20511_v) {
				return false;
			}
		}
		style.radii[0] = values_a[values_o]!;
		style.radii[1] = (parts.length > 1) ? values_a[values_o + 1]! : values_a[values_o]!;
		style.radii[2] = (parts.length > 2) ? values_a[values_o + 2]! : values_a[values_o]!;
		style.radii[3] = (parts.length > 3) ? values_a[values_o + 3]! : style.radii[1]!;
		return true;
	}

	static bool box(List<String?> parts, MockupStyle style, bool margin) {
		int t20513_p;
		if (((t20513_p = parts.length) == 0) || (t20513_p > 4)) {
			return false;
		}
		int values_n = 4;
		int values_o = stack.allocF64(values_n);
		Float64List values_a = stack.f64;
		final values_ma = values_a;
		final values_mo = values_o;
		try {
			List<bool> t20514_a = List<bool>.filled(4, false);
			List<bool> autos_a = t20514_a;
			int autos_o = 0;
			int autos_n = t20514_a.length;
			for (int i = 0; i < parts.length; i++) {
				autos_a[autos_o + i] = margin && (parts[i]! == "auto");
				bool t20519_b = !autos_a[autos_o + i];
				if (t20519_b) {
					int t20515_b = values_o + i;
					Float64List t20516_r = Float64List(1);
					t20516_r[0] = values_a[t20515_b];
					bool t20517_v;
					try {
						t20517_v = MockupProperties.pixels(parts[i]!, style, t20516_r, false);
					} finally {
						values_a[t20515_b] = t20516_r[0];
					}
					t20519_b = (!t20517_v) || ((!margin) && (values_a[values_o + i] < 0.0));
				}
				if (t20519_b) {
					return false;
				}
			}
			Float64List sides = margin ? style.margin : style.padding;
			for (int side = 0; side < 4; side++) {
				int from = (side < parts.length) ? side : (((side == 3) && (parts.length > 1)) ? 1 : ((((side - 2) >= 0) && ((side - 2) < parts.length)) ? (side - 2) : 0));
				sides[side] = values_a[values_o + from];
				if (margin) {
					style.marginAuto[side] = autos_a[autos_o + from];
				}
			}
			return true;
		} finally {
			stack.freeF64(values_ma, values_mo);
		}
	}

	static bool setTracks(MockupStyle style, List<String?> parts) {
		if ((parts.length == 1) && (parts[0]! == "none")) {
			style.gridColumns = <MockupLength?>[];
			return true;
		}
		List<MockupLength> tracks = <MockupLength>[];
		List<String?> t20520_a = parts;
		int t20521_o = 0;
		int t20522_n = parts.length;
		for (int t20523_i = 0; t20523_i < t20522_n; t20523_i++) {
			String part_ = t20520_a[t20521_o + t20523_i]!;
			{
				if (part_.startsWith("repeat(") && part_.endsWith(String.fromCharCode(41))) {
					String inner = part_.substring(7, part_.length - 1);
					int comma = inner.indexOf(String.fromCharCode(44));
					Int32List times = Int32List(1);
					bool t20528_b = comma < 0;
					if (!t20528_b) {
						Uint16List t20524_a = chars(inner);
						int t20525_p = CharSpan.trimCharSpan(t20524_a, 0, comma);
						int t20526_o = t20525_p ~/ 67108864;
						int t20527_n = t20525_p % 67108864;
						t20528_b = !IntParse.tryParseCharSpanIntOutInt(t20524_a, t20526_o, t20527_n, 0, times);
					}
					if (t20528_b || (times[0] < 1)) {
						return false;
					}
					List<String?> repeated = MockupProperties.split(inner.substring(comma + 1, inner.length));
					if (repeated.length == 0) {
						return false;
					}
					for (int n = 0; n < times[0]; n++) {
						List<String?> t20529_a = repeated;
						int t20530_o = 0;
						int t20531_n = repeated.length;
						for (int t20532_i = 0; t20532_i < t20531_n; t20532_i++) {
							String one = t20529_a[t20530_o + t20532_i]!;
							{
								List<MockupLength?> track = List<MockupLength?>.filled(1, null);
								if (!MockupProperties.track(one, style, track)) {
									return false;
								}
								tracks.add(track[0]!);
							}
						}
					}
				} else {
					List<MockupLength?> track = List<MockupLength?>.filled(1, null);
					if (MockupProperties.track(part_, style, track)) {
						tracks.add(track[0]!);
					} else {
						return false;
					}
				}
			}
		}
		if (tracks.length == 0) {
			return false;
		}
		style.gridColumns = List<MockupLength?>.of(<MockupLength?>[...tracks], growable: false);
		return true;
	}

	static bool track(String text, MockupStyle style, List<MockupLength?> track) {
		Float64List fraction = Float64List(1);
		if ((text.endsWith("fr") && MockupProperties.number(chars(text), 0, text.length - 2, fraction)) && (fraction[0] >= 0.0)) {
			track[0] = MockupLength.ofPwtUnitDouble(3, fraction[0]);
			return true;
		}
		return MockupProperties.size(text, style, "", track);
	}

	static bool setSpan(MockupStyle style, List<String?> parts) {
		String joined = StringJoin.joinStringStringArray("", parts);
		if (joined == "auto") {
			style.gridColumnSpan = 1;
			return true;
		}
		if (joined == "1/-1") {
			style.gridColumnSpan = 0;
			return true;
		}
		Int32List span = Int32List(1);
		if ((((parts.length == 2) && (parts[0]! == "span")) && IntParse.tryParseStringIntOutInt(parts[1]!, 0, span)) && (span[0] >= 1)) {
			style.gridColumnSpan = span[0];
			return true;
		}
		return false;
	}

	static bool size(String text, MockupStyle style, String keyword, List<MockupLength?> length) {
		length[0] = MockupLength.auto;
		if ((text == keyword) && (keyword.length > 0)) {
			return true;
		}
		Float64List percent = Float64List(1);
		if ((text.endsWith(String.fromCharCode(37)) && MockupProperties.number(chars(text), 0, text.length - 1, percent)) && (percent[0] >= 0.0)) {
			length[0] = MockupLength.ofPwtUnitDouble(2, percent[0]);
			return true;
		}
		Float64List pixels = Float64List(1);
		if (MockupProperties.pixels(text, style, pixels, false) && (pixels[0] >= 0.0)) {
			length[0] = MockupLength.ofPwtUnitDouble(1, pixels[0]);
			return true;
		}
		return false;
	}

	static bool signed(String text, MockupStyle style, List<MockupLength?> length) {
		bool negative = text.startsWith(String.fromCharCode(45));
		if (!MockupProperties.size(negative ? text.substring(1, text.length) : text, style, "", length)) {
			return false;
		}
		length[0] = negative ? (MockupLength.ofPwtUnitDouble(length[0]!.unit, -length[0]!.value)) : length[0]!;
		return true;
	}

	static bool pixels(String text, MockupStyle style, Float64List pixels, bool ofParent) {
		pixels[0] = 0.0;
		if (text == "0") {
			return true;
		}
		if (text.endsWith("rem")) {
			Float64List rem = Float64List(1);
			if (!MockupProperties.number(chars(text), 0, text.length - 3, rem)) {
				return false;
			}
			pixels[0] = rem[0] * style.rootFontSize;
			return true;
		}
		if (text.endsWith("em")) {
			Float64List em = Float64List(1);
			if (!MockupProperties.number(chars(text), 0, text.length - 2, em)) {
				return false;
			}
			pixels[0] = em[0] * (ofParent ? style.parentFontSize : style.fontSize);
			return true;
		}
		return text.endsWith("px") && MockupProperties.number(chars(text), 0, text.length - 2, pixels);
	}

	static bool number(Uint16List text_a, int text_o, int text_n, Float64List number) {
		return (doubleTryParseSpan(text_a, text_o, text_n, 36, number)) && number[0].isFinite;
	}

	static bool tryColor(String text, List<MockupColor?> color) {
		return MockupProperties.color(StringTrim.trimString(text), color);
	}

	static bool color(String text, List<MockupColor?> color) {
		color[0] = MockupColor.transparent;
		if (text.length == 0) {
			return false;
		}
		if (StringIgnoreCase.equalsIgnoreCase(text, "currentColor")) {
			color[0] = MockupColor.currentColor;
			return true;
		}
		if (text == "transparent") {
			return true;
		}
		Float64List r = Float64List(1);
		Float64List g = Float64List(1);
		Float64List b = Float64List(1);
		Float64List a = Float64List(1);
		if (StringIgnoreCase.startsWithIgnoreCase(text, "hsl") || (!Khroma.tryRgba(text, r, g, b, a))) {
			return false;
		}
		color[0] = MockupColor.ofDoubleDoubleDoubleDoubleBool(r[0], g[0], b[0], a[0], false);
		return true;
	}

	static List<String?> split(String value) {
		if ((value.length > 0) && (!MockupProperties.hasSpace(value))) {
			return <String?>[value];
		}
		List<String> parts = <String>[];
		int depth = 0;
		int start = -1;
		for (int i = 0; i <= value.length; i++) {
			int c = (i < value.length) ? value.codeUnitAt(i) : 32;
			depth += (c == 40) ? 1 : ((c == 41) ? (-1) : 0);
			if (CharIsWhiteSpace.isWhiteSpace(c) && (depth <= 0)) {
				if (start >= 0) {
					parts.add(value.substring(start, i));
					start = -1;
				}
			} else if (start < 0) {
				start = i;
			}
		}
		return List<String?>.of(<String?>[...parts], growable: false);
	}

	static bool hasSpace(String value) {
		String t20533_l = value;
		int t20534_n = t20533_l.length;
		for (int t20535_i = 0; t20535_i < t20534_n; t20535_i++) {
			int c = t20533_l.codeUnitAt(t20535_i);
			{
				if (CharIsWhiteSpace.isWhiteSpace(c)) {
					return true;
				}
			}
		}
		return false;
	}

	static List<String> splitCommas(String value) {
		List<String> parts = <String>[];
		int depth = 0;
		int start = 0;
		for (int i = 0; i <= value.length; i++) {
			int c = (i < value.length) ? value.codeUnitAt(i) : 44;
			depth += (c == 40) ? 1 : ((c == 41) ? (-1) : 0);
			if ((c == 44) && (depth <= 0)) {
				parts.add(StringTrim.trimString(value.substring(start, i)));
				start = i + 1;
			}
		}
		return parts;
	}
}
