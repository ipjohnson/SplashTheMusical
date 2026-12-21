using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>The selectors, the cascade and the properties of a mockup's CSS subset, and STM's own presets.</summary>
public class MockupStyleTests
{
	[VerifyTest]
	[Row("p", 0x000001)]
	[Row(".card", 0x000100)]
	[Row("#main", 0x010000)]
	[Row("button.primary", 0x000101)]
	[Row(".board .card", 0x000200)]
	[Row(".toolbar > button", 0x000101)]
	[Row(":root", 0x000100)]
	[Row("tr:nth-child(even) td", 0x000102)]
	[Row(".item:not(.selected)", 0x000200)]
	[Row("p:first-child:last-child", 0x000201)]
	[Row("input[type=checkbox]", 0x000101)]
	[Row("input[type=\"radio\"][checked]", 0x000201)]
	[Row(":not([type=text])", 0x000100)]
	[Row("a:hover", 0x000101)]
	public void ASelectorHasCsssSpecificity(string text, int specificity)
	{
		MockupSelector.TryParse(text, out var selector, out var error).Should().BeTrue(error);

		selector.Specificity.Should().Be(specificity);
	}

	[VerifyTest]
	[Row("*")]
	[Row("a + b")]
	[Row("a ~ b")]
	[Row("[type=color]")]
	[Row("[value=x]")]
	[Row("[checked=true]")]
	[Row("[type=text")]
	[Row("p::before")]
	[Row("li:nth-child(3)")]
	[Row(":not(.a .b)")]
	[Row("> p")]
	[Row("p >")]
	[Row(":scope")]
	[Row("")]
	public void ASelectorOutsideTheSubsetIsRefused(string text)
	{
		MockupSelector.TryParse(text, out _, out var error).Should().BeFalse();

		error.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void SelectorsMatchByTagClassIdPlaceAndAncestors()
	{
		var styles = Styles(
			"""
			.list > p { width: 1px }
			.list p { height: 2px }
			p:first-child { min-width: 3px }
			p:last-child { min-height: 4px }
			p:nth-child(odd) { max-width: 5px }
			p:nth-child(even) { max-height: 6px }
			p:not(.b) { row-gap: 7px }
			#deep { column-gap: 8px }
			:root > div { flex-grow: 9 }
			""",
			"""
			  - .list:
			      - p.a: one
			      - p.b: two
			      - div:
			          - p#deep: three
			""");

		var (one, two, deep) = (styles["one"], styles["two"], styles["three"]);
		(one.Width.Value, one.Height.Value, one.MinWidth.Value, one.MinHeight.Value, one.MaxWidth.Value, one.MaxHeight.Value, one.RowGap).Should().Be((1, 2, 3, 0, 5, 0, 7));
		(two.Width.Value, two.MinWidth.Value, two.MaxWidth.Value, two.MaxHeight.Value, two.RowGap).Should().Be((1, 0, 0, 6, 0));
		(deep.Width.Value, deep.Height.Value, deep.MinWidth.Value, deep.MinHeight.Value, deep.ColumnGap).Should().Be((0, 2, 3, 4, 8));
		styles[".list"].Grow.Should().Be(9);
	}

	[VerifyTest]
	public void TheCascadeOrdersBySpecificityThenByOrderAndTheStyleAttributeWins()
	{
		var styles = Styles(
			"""
			p.a { font-size: 20px; width: 20px; height: 20px }
			p { font-size: 10px }
			.a { width: 30px; height: 30px }
			.a { width: 40px }
			""",
			"""
			  - p.a: { text: one, style: "height: 50px" }
			""");

		var one = styles["one"];
		(one.FontSize, one.Width.Value, one.Height.Value).Should().Be((20, 20, 50));
	}

	[VerifyTest]
	[Row("8px", "8 8 8 8")]
	[Row("8px 4px", "8 4 8 4")]
	[Row("8px 4px 2px", "8 4 2 4")]
	[Row("8px 4px 2px 1px", "8 4 2 1")]
	[Row("50% 0", "50% 0 50% 0")]
	public void ABorderRadiusTakesOneToFourCornersAsPaddingTakesItsSides(string value, string corners)
	{
		var style = new MockupStyle();

		MockupProperties.Apply(style, "border-radius", value).Should().BeNull();
		string.Join(' ', style.Radii.Select(r => $"{r.Value}{(r.Unit == SplashTheMusical.Layout.PickwickTriplets.PwtUnit.Percent ? "%" : "")}")).Should().Be(corners);
	}

	[VerifyTest]
	public void ACornersOwnRadiusSetsThatCornerAlone()
	{
		var styles = Styles(".a { border-radius: 2px; border-bottom-right-radius: 9px; border-top-left-radius: 10% }", "  - .a: x\n");

		styles["x"].Radii.Select(r => r.Value).Should().Equal([10, 2, 9, 2]);
	}

	[VerifyTest]
	public void LetterSpacingInheritsAndNormalIsNone()
	{
		var styles = Styles(".a { letter-spacing: 1.5px }\n.b { letter-spacing: normal }\n.c { letter-spacing: -1px }", "  - .a:\n      - p: inner\n      - p.b: normal\n  - p.c: tight\n");

		(styles["inner"].LetterSpacing, styles["normal"].LetterSpacing, styles["tight"].LetterSpacing).Should().Be((1.5, 0.0, -1.0));
	}

	[VerifyTest]
	public void TheSourcesRulesComeAfterThePresets()
	{
		var styles = Styles(".card { padding: 3px }", "  - .card: one\n", preset: "wireframe");

		styles["one"].Padding.Should().Equal([3.0, 3, 3, 3]);
		styles["one"].RowGap.Should().Be(6);
	}

	[VerifyTest]
	public void TextPropertiesAndCustomPropertiesInheritAndTheOthersDoNot()
	{
		var styles = Styles(
			"""
			.outer { color: #ff0000; font-size: 20px; font-weight: bold; text-align: center; padding: 8px; --gap: 12px; --tone: var(--missing, #00ff00) }
			.inner { gap: var(--gap); background: var(--tone); border: 2px solid currentColor }
			.reset { --gap: 4px }
			.reset p { gap: var(--gap) }
			""",
			"""
			  - .outer:
			      - .inner: one
			      - .reset:
			          - p: two
			""");

		var one = styles["one"];
		(one.Color, one.FontSize, one.FontWeight, one.TextAlign).Should().Be((new MockupColor(255, 0, 0, 1), 20, 700, MockupTextAlign.Center));
		(one.Padding[0], one.RowGap, one.Background, one.Resolve(one.BorderColor[0])).Should().Be((0, 12, new MockupColor(0, 255, 0, 1), new MockupColor(255, 0, 0, 1)));
		styles["two"].RowGap.Should().Be(4);
	}

	[VerifyTest]
	public void ACustomPropertyThatIsNotSetIsAProblemAtTheDeclaration()
	{
		var document = MockupParserTests.Parse("mockup\nstyle: |\n  p { color: var(--brand) }\nbody:\n  - p: one\n");

		var problem = Throws<MermaidParseException>(() => Mockup.Default.RenderSvg(document)).Diagnostics[0];

		(problem.Line, problem.Column, problem.Code).Should().Be((3, 7, "InvalidValue"));
		problem.Message.Should().Contain("'--brand' is not set");
	}

	[VerifyTest]
	public void TheHabitTagsHaveHtmlsDefaultStyles()
	{
		var styles = Styles(
			":root { font-size: 16px }",
			"  - b: bold\n  - i: italic\n  - u: under\n  - s: struck\n  - mark: marked\n  - kbd: key\n  - code: mono\n  - blockquote: quote\n  - figure: fig\n  - figcaption: caption\n  - form: form\n");

		styles["bold"].FontWeight.Should().Be(700);
		styles["italic"].Italic.Should().BeTrue();
		styles["under"].Decoration.Should().Be(MockupDecoration.Underline);
		styles["struck"].Decoration.Should().Be(MockupDecoration.LineThrough);
		(styles["marked"].Background, styles["marked"].Color).Should().Be((new MockupColor(255, 255, 0, 1), new MockupColor(0, 0, 0, 1)));
		styles["key"].FontFamily.Should().Be(styles["mono"].FontFamily);
		styles["key"].FontFamily.Should().NotBe(styles["form"].FontFamily);
		styles["quote"].Margin.Should().Equal([16.0, 40, 16, 40]);
		styles["fig"].Margin.Should().Equal([16.0, 40, 16, 40]);
		styles["caption"].Margin.Should().Equal([0.0, 0, 0, 0]);
	}

	[VerifyTest]
	public void APreIsInTheMonospacedFontAndKeepsItsSpacesAndLineBreaks()
	{
		var styles = Styles(":root { font-size: 16px }", "  - pre: code\n  - code: mono\n  - div: box\n");

		styles["code"].FontFamily.Should().Be(styles["mono"].FontFamily);
		(styles["code"].NoWrap, styles["code"].KeepsSpaces).Should().Be((true, true));
		(styles["box"].NoWrap, styles["box"].KeepsSpaces).Should().Be((false, false));
	}

	[VerifyTest]
	[Row("normal", false, false)]
	[Row("nowrap", true, false)]
	[Row("pre", true, true)]
	public void WhiteSpaceSetsWhetherATextWrapsAndKeepsItsSpaces(string value, bool noWrap, bool keeps)
	{
		var style = new MockupStyle { NoWrap = true, KeepsSpaces = true };

		MockupProperties.Apply(style, "white-space", value).Should().BeNull();
		(style.NoWrap, style.KeepsSpaces).Should().Be((noWrap, keeps));
		style.Inherit().KeepsSpaces.Should().Be(keeps);
	}

	[VerifyTest]
	[Row("pre-wrap")]
	[Row("pre-line")]
	[Row("break-spaces")]
	public void AWhiteSpaceOutsideTheSubsetIsAProblemThatListsTheValues(string value) =>
		MockupProperties.Apply(new MockupStyle(), "white-space", value)?.Message.Should().Contain("white-space is normal, nowrap or pre.");

	[VerifyTest]
	public void TheWidgetTagsHaveHtmlsDefaultStyles()
	{
		var styles = Styles(
			":root { font-size: 16px }",
			"  - fieldset.f:\n      - legend: legend\n  - table:\n      - caption: caption\n      - tr:\n          - td: cell\n  - details:\n      - summary: summary\n  - progress.bar:\n");

		var fieldset = styles[".f"];
		(fieldset.BorderUsed(0), fieldset.BorderUsed(1), fieldset.BorderUsed(2), fieldset.BorderUsed(3)).Should().Be((2, 2, 2, 2));
		(Math.Round(fieldset.Padding[0], 9), fieldset.Padding[1], fieldset.Padding[2], fieldset.Padding[3]).Should().Be((5.6, 12, 10, 12));
		fieldset.Margin.Should().Equal([0.0, 2, 0, 2]);
		styles["legend"].Padding.Should().Equal([0.0, 2, 0, 2]);
		styles["caption"].TextAlign.Should().Be(MockupTextAlign.Center);
		styles["summary"].Padding[3].Should().Be(16);
		var bar = styles[".bar"];
		(bar.Width.Value, bar.Height.Value).Should().Be((160, 16));
		(bar.Background, bar.Color).Should().Be((new MockupColor(194, 194, 194, 1), new MockupColor(68, 68, 68, 1)));
	}

	[VerifyTest]
	public void AClosedDialogAndWhatAClosedDetailsHoldsAreNotDisplayedWhateverTheRulesSay()
	{
		var styles = Styles(
			"p, dialog { display: flex }",
			"  - details:\n      - summary: closed summary\n      - p: hidden\n  - details:\n      open: true\n      children:\n        - summary: open summary\n        - p: shown\n  - dialog: closed\n  - dialog: { open: true, text: open }\n");

		(styles["closed summary"].DisplayNone, styles["hidden"].DisplayNone).Should().Be((false, true));
		(styles["open summary"].DisplayNone, styles["shown"].DisplayNone).Should().Be((false, false));
		(styles["closed"].DisplayNone, styles["open"].DisplayNone).Should().Be((true, false));
	}

	[VerifyTest]
	[Row("wireframe")]
	[Row("clean")]
	public void ADialogHasThePresetsDialogLook(string preset)
	{
		var styles = Styles("", "  - dialog: { open: true, text: tag }\n  - .dialog: class\n", preset);

		styles["tag"].Padding.Should().Equal(styles["class"].Padding);
		(styles["tag"].Background, styles["tag"].ShadowY).Should().Be((styles["class"].Background, styles["class"].ShadowY));
	}

	[VerifyTest]
	public void ShorthandsSetTheirSides()
	{
		var styles = Styles(
			"""
			.a { padding: 1px 2px; margin: 1px 2px 3px; border: 1px dashed #000000; border-left: 4px solid #ffffff; border-width: 1px 2px 3px 4px; flex: 2 }
			.b { border-style: solid; border-top-width: 7px; border-bottom-color: #0000ff; flex: 1 0 40px; gap: 3px 5px }
			.c { flex: none; border-bottom: 2px solid }
			""",
			"  - .a: one\n  - .b: two\n  - .c: three\n");

		var (a, b, c) = (styles["one"], styles["two"], styles["three"]);
		a.Padding.Should().Equal([1.0, 2, 1, 2]);
		a.Margin.Should().Equal([1.0, 2, 3, 2]);
		a.BorderWidth.Should().Equal([1.0, 2, 3, 4]);
		a.BorderStyle.Should().Equal([MockupBorderStyle.Dashed, MockupBorderStyle.Dashed, MockupBorderStyle.Dashed, MockupBorderStyle.Solid]);
		(a.Grow, a.Shrink, a.Basis).Should().Be((2, 1, new MockupLength(PwtUnit.Px, 0)));
		(b.BorderUsed(0), b.BorderUsed(1), b.BorderColor[2], b.RowGap, b.ColumnGap).Should().Be((7, 3, new MockupColor(0, 0, 255, 1), 3, 5));
		(b.Grow, b.Shrink, b.Basis).Should().Be((1, 0, new MockupLength(PwtUnit.Px, 40)));
		(c.Grow, c.Shrink, c.Basis.Unit, c.BorderUsed(2), c.BorderUsed(0)).Should().Be((0, 0, PwtUnit.Auto, 2, 0));
	}

	[VerifyTest]
	public void PositionItsOffsetsAndZIndexAreRead()
	{
		var styles = Styles(
			"""
			.a { position: absolute; top: 4px; right: 10%; bottom: -6px; left: auto; z-index: 3 }
			.b { position: relative; left: 0; z-index: auto }
			""",
			"  - .a: one\n  - .b: two\n  - p: three\n");

		var (a, b) = (styles["one"], styles["two"]);
		(a.Position, a.ZIndex, b.Position, b.ZIndex, styles["three"].Position).Should().Be((PwtPosition.Absolute, (int?)3, PwtPosition.Relative, (int?)null, PwtPosition.Static));
		a.Offsets.Should().Equal([new MockupLength(PwtUnit.Px, 4), new MockupLength(PwtUnit.Percent, 10), new MockupLength(PwtUnit.Px, -6), MockupLength.Auto]);
		b.Offsets[3].Should().Be(new MockupLength(PwtUnit.Px, 0));
	}

	[VerifyTest]
	public void TheCanvasHasItsStatesClassAndInLeavesAnElementOut()
	{
		var document = MockupParserTests.Parse("""
			mockup
			preset: none
			states: [Empty, List]
			style: |
			  .state-empty .rows { display: none }
			  .state-list p { font-weight: bold }
			body:
			  - .rows: rows
			  - p: { text: note, in: Empty }
			""");
		var cascade = new MockupCascade(document);

		var empty = cascade.Root(document, dark: false, document.States[0]);
		var list = cascade.Root(document, dark: false, document.States[1]);

		empty.Classes.Should().Equal(["state-empty"]);
		(empty.Children[0].Style.DisplayNone, empty.Children[1].Style.DisplayNone, empty.Children[1].Style.FontWeight).Should().Be((true, false, 400));
		(list.Children[0].Style.DisplayNone, list.Children[1].Style.DisplayNone, list.Children[1].Style.FontWeight).Should().Be((false, true, 700));
	}

	[VerifyTest]
	[Row("width", "2vw")]
	[Row("width", "calc(100% - 2px)")]
	[Row("padding", "-1px")]
	[Row("color", "hsl(0, 100%, 50%)")]
	[Row("color", "inherit")]
	[Row("font-family", "Comic Sans MS")]
	[Row("border-radius", "4px / 8px")]
	[Row("border-radius", "1px 2px 3px 4px 5px")]
	[Row("border-radius", "-4px")]
	[Row("border-top-left-radius", "4px 8px")]
	[Row("letter-spacing", "0.1ch")]
	[Row("box-shadow", "0 2px -4px #000000")]
	[Row("box-shadow", "2px #000000")]
	[Row("box-shadow", "0 1px 2px 3px 4px #000000")]
	[Row("box-shadow", "0 2px #000000 #ffffff")]
	[Row("box-shadow", "0 2px #000000, wide")]
	[Row("background", "linear-gradient(to right)")]
	[Row("background", "#ffffff url(hero.png)")]
	[Row("background", "image(#ffffff)")]
	[Row("background-image", "#ffffff")]
	[Row("transform", "perspective(100px)")]
	[Row("transform", "translate(1vw)")]
	[Row("transform", "translate(10px, 5%) translateX(10%)")]
	[Row("transform", "rotate(45deg")]
	[Row("cursor", "")]
	[Row("justify-content", "stretch")]
	[Row("opacity", "2")]
	[Row("line-height", "1.5ex")]
	[Row("flex", "1 1")]
	[Row("top", "1vh")]
	[Row("z-index", "1.5")]
	[Row("display", "inline")]
	[Row("margin", "auto auto auto auto auto")]
	[Row("padding", "auto")]
	[Row("padding-left", "auto")]
	[Row("grid-template-columns", "repeat(auto-fit, 100px)")]
	[Row("grid-template-columns", "auto 1fr")]
	[Row("grid-template-columns", "minmax(100px, 1fr)")]
	[Row("grid-template-columns", "repeat(0, 1fr)")]
	[Row("grid-template-columns", "-1fr")]
	[Row("grid-column", "2 / 4")]
	[Row("grid-column", "span 0")]
	[Row("grid-area", "main")]
	[Row("justify-items", "center")]
	public void AValueOutsideAPropertysGrammarIsRefused(string property, string value)
	{
		var problem = MockupProperties.Apply(new MockupStyle(), property, value);

		NotNull(problem);
		problem.Value.Code.Should().Be("InvalidValue");
	}

	[VerifyTest]
	[Row("box-shadow", "0 4px 12px rgba(0, 0, 0, 0.2)", "is drawn without its blur, as 0 4px rgba(0, 0, 0, 0.2).")]
	[Row("box-shadow", "#000000 0 2px 6px", "is drawn without its blur, as #000000 0 2px.")]
	[Row("box-shadow", "0 0.25rem 1rem rgba(0,0,0,.1)", "is drawn without its blur, as 0 0.25rem rgba(0,0,0,.1).")]
	[Row("transform", "translateY(-0.25rem) rotate(2deg)", "is drawn without rotate(2deg), as translateY(-0.25rem).")]
	[Row("box-shadow", "0 1px 3px 0 #000000, 0 1px 2px -1px #000000", "is drawn as its first shadow without its blur, as 0 1px 0 #000000.")]
	[Row("box-shadow", "0 1px #000000, 0 2px #000000", "is drawn as its first shadow, 0 1px #000000.")]
	[Row("box-shadow", "inset 0 1px 2px #000000", "is not drawn, because a mockup draws no inset shadow.")]
	[Row("text-shadow", "0 1px 2px #000000", "is not drawn, because a text has no shadow in a mockup.")]
	[Row("background", "linear-gradient(to right, #ff0000 0%, #0000ff 100%)", "is drawn as its first colour, #ff0000.")]
	[Row("background", "conic-gradient(from 90deg, rgba(0, 0, 255, 0.5), #ff0000)", "is drawn as its first colour, rgba(0, 0, 255, 0.5).")]
	[Row("background-image", "radial-gradient(circle at center, #00ff00, #000000)", "is drawn as its first colour, #00ff00.")]
	[Row("background", "repeating-linear-gradient(45deg, #ff0000 0 4px, #ffffff 4px 8px)", "is drawn as its first colour, #ff0000.")]
	[Row("background", "url(hero.png)", "is not drawn, because STM fetches no image.")]
	[Row("background-image", "url(\"hero.png\")", "is not drawn, because STM fetches no image.")]
	[Row("transform", "rotate(45deg)", "is drawn without rotate(45deg).")]
	[Row("transform", "translate(-50%, -50%) scale(1.1) skewX(5deg)", "is drawn without scale(1.1) and skewX(5deg), as translate(-50%, -50%).")]
	[Row("filter", "blur(4px)", "is not drawn, because flutter_svg draws no filter.")]
	[Row("backdrop-filter", "blur(8px) saturate(1.5)", "is not drawn, because flutter_svg draws no filter.")]
	[Row("cursor", "pointer", "is not drawn, because a picture has no pointer.")]
	[Row("pointer-events", "all", "is not drawn, because a picture has no pointer.")]
	[Row("user-select", "text", "is not drawn, because a picture has no pointer.")]
	[Row("transition", "background 0.2s ease, color 0.2s", "is not drawn. A mockup moves only through its front matter's animation block.")]
	[Row("transition-duration", "200ms", "is not drawn. A mockup moves only through its front matter's animation block.")]
	[Row("animation", "spin 1s linear infinite", "is not drawn. A mockup moves only through its front matter's animation block.")]
	[Row("will-change", "transform", "is not drawn. A mockup moves only through its front matter's animation block.")]
	[Row("-webkit-font-smoothing", "antialiased", "is not drawn, because the viewer draws the text its own way.")]
	[Row("-moz-osx-font-smoothing", "grayscale", "is not drawn, because the viewer draws the text its own way.")]
	[Row("text-rendering", "optimizeLegibility", "is not drawn, because the viewer draws the text its own way.")]
	public void APropertyThatChangesNoBoxIsApproximatedWithWhatIsDrawn(string property, string value, string drawn)
	{
		var problem = MockupProperties.Apply(new MockupStyle(), property, value, out var approximated);

		problem.Should().BeNull();
		approximated.Should().Be($"'{property}: {value}' {drawn}");
	}

	[VerifyTest]
	[Row("box-shadow", "0 2px #000000")]
	[Row("box-shadow", "0 0 0 2px #000000")]
	[Row("box-shadow", "none")]
	[Row("background", "none")]
	[Row("background-image", "none")]
	[Row("transform", "none")]
	[Row("transform", "translateY(-4px)")]
	[Row("filter", "none")]
	[Row("transition", "none")]
	[Row("cursor", "auto")]
	public void APropertyDrawnAsWrittenIsNoWarning(string property, string value)
	{
		var problem = MockupProperties.Apply(new MockupStyle(), property, value, out var approximated);

		problem.Should().BeNull();
		approximated.Should().BeNull();
	}

	[VerifyTest]
	[Row("float", "left")]
	[Row("clear", "both")]
	[Row("columns", "2")]
	[Row("column-count", "2")]
	[Row("shape-outside", "circle(50%)")]
	[Row("colour", "red")]
	public void ALayoutPropertyOutsideTheSubsetAndAnUnknownPropertyStayErrors(string property, string value)
	{
		var problem = MockupProperties.Apply(new MockupStyle(), property, value, out var approximated);

		NotNull(problem);
		(problem.Value.Code, approximated).Should().Be(("UnknownProperty", (string?)null));
	}

	[VerifyTest]
	public void AnApproximatedPropertyKeepsWhatTheSubsetDraws()
	{
		var styles = Styles(
			"""
			.a { box-shadow: 2px 4px 12px -1px #ff0000, 0 8px #000000; background: linear-gradient(90deg, #00ff00, #0000ff); transform: translateX(-50%) rotate(3deg) translateY(6px) }
			.b { box-shadow: inset 0 1px #000000; background-color: #0000ff; background-image: url(a.png) }
			.c { background: #ff0000; background-image: conic-gradient(#00ff00, #0000ff); transform: translate(4px) }
			.d { background: #ff0000; background: url(a.png) }
			.e { font-size: 20px; box-shadow: 0 0.25rem 1rem 0.5em #000000; transform: translate(1rem, -0.5em) }
			""",
			"  - .a: one\n  - .b: two\n  - .c: three\n  - .d: four\n  - .e: five\n");

		var (a, b, c, d, e) = (styles["one"], styles["two"], styles["three"], styles["four"], styles["five"]);
		(a.HasShadow, a.ShadowX, a.ShadowY, a.ShadowSpread, a.ShadowColor).Should().Be((true, 2, 4, -1, new MockupColor(255, 0, 0, 1)));
		a.Background.Should().Be(new MockupColor(0, 255, 0, 1));
		(a.TranslateX, a.TranslateY).Should().Be((new MockupLength(PwtUnit.Percent, -50), new MockupLength(PwtUnit.Px, 6)));
		(b.HasShadow, b.Background).Should().Be((false, new MockupColor(0, 0, 255, 1)));
		(c.Background, c.TranslateX, c.TranslateY).Should().Be((new MockupColor(0, 255, 0, 1), new MockupLength(PwtUnit.Px, 4), new MockupLength(PwtUnit.Px, 0)));
		d.Background.Should().Be(MockupColor.Transparent);
		(e.HasShadow, e.ShadowX, e.ShadowY, e.ShadowSpread).Should().Be((true, 0, 4, 10));
		(e.TranslateX, e.TranslateY).Should().Be((new MockupLength(PwtUnit.Px, 16), new MockupLength(PwtUnit.Px, -10)));
	}

	[VerifyTest]
	public void ARuleOfAMomentMatchesNoElementAndNotOfOneMatchesEvery()
	{
		var styles = Styles(
			"p { width: 1px }\np:hover, .a:focus-visible { width: 2px }\np:not(:active) { height: 3px }\n.list:visited > p { min-width: 4px }",
			"  - .list:\n      - p.a: one\n");

		var one = styles["one"];
		(one.Width.Value, one.Height.Value, one.MinWidth.Unit).Should().Be((1, 3, PwtUnit.Auto));
	}

	[VerifyTest]
	[Row("sans-serif", "sans-serif")]
	[Row("Arimo", "Arimo")]
	[Row("monospace", "monospace")]
	[Row("\"Liberation Mono\"", "Liberation Mono")]
	[Row("Cousine", "Cousine")]
	public void AFamilyStmMeasuresIsTheTextsFamily(string value, string family)
	{
		var style = new MockupStyle();

		MockupProperties.Apply(style, "font-family", value).Should().BeNull();
		style.FontFamily.Should().Be(family);
	}

	[VerifyTest]
	public void AttributeSelectorsMatchAnInputsTypeAndWhetherItIsChecked()
	{
		var styles = Styles(
			"input { width: 1px }\ninput[type=checkbox] { width: 2px }\ninput[checked] { width: 3px }\ninput:not([type=radio]) { height: 5px }",
			"  - input.a: { placeholder: x }\n  - input.b: { type: checkbox }\n  - input.c: { type: checkbox, checked: true }\n  - input.d: { type: radio, checked: true }\n  - input.e: { type: text }\n");

		new[] { ".a", ".b", ".c", ".d", ".e" }.Select(key => (styles[key].Width.Value, styles[key].Height.Value)).Should().Equal([(1, 5), (2, 5), (3, 5), (3, 16), (1, 5)]);
	}

	[VerifyTest]
	public void AListsMarkerTypeInheritsToItsItemsAndAnItemsRuleWins()
	{
		var styles = Styles(
			"""
			.plain { list-style: none }
			li.own { list-style-type: decimal }
			""",
			"""
			  - ul.dots:
			      - li: dot
			      - li.own: own
			  - ol.numbers:
			      - li: number
			  - ul.plain:
			      - li: plain
			""");

		(styles[".dots"].Padding[3], styles[".numbers"].Padding[3], styles[".dots"].Padding[1]).Should().Be((24, 24, 0));
		(styles["dot"].ListStyle, styles["own"].ListStyle, styles["number"].ListStyle, styles["plain"].ListStyle)
			.Should().Be((MockupListStyle.Disc, MockupListStyle.Decimal, MockupListStyle.Decimal, MockupListStyle.None));
	}

	[VerifyTest]
	public void TheTagsDefaultsSizeEveryControlImgAndIcon()
	{
		var styles = Styles(
			"",
			"  - input.a:\n  - input.b: { type: checkbox }\n  - input.c: { type: radio }\n  - select.d:\n  - textarea.e:\n  - img.f:\n  - icon.g: x:y\n");

		new[] { ".a", ".b", ".c", ".d", ".e", ".f", ".g" }.Select(key => (styles[key].Width.Value, styles[key].Height.Value)).Should().Equal(
			[(200, 32), (16, 16), (16, 16), (200, 32), (300, 80), (160, 120), (20, 20)]);
		(styles[".b"].Shrink, styles[".g"].Shrink, styles[".a"].MinWidth.Unit).Should().Be((0, 0, PwtUnit.Px));
	}

	[VerifyTest]
	public void StmsOwnPresetsAreWrittenInTheSubset()
	{
		MockupPresets.TagRules.Should().NotBeEmpty();
		MockupPresets.Rules("wireframe").Should().NotBeEmpty();
		MockupPresets.Rules("clean").Should().NotBeEmpty();
		MockupPresets.Rules("none").Should().BeEmpty();
		MockupPresets.Text("none").Should().BeEmpty();
	}

	[VerifyTest]
	[Row("wireframe")]
	[Row("clean")]
	public void APresetGivesEveryClassOfThePresetsTable(string preset)
	{
		string[] classes =
		[
			"row", "grow", "spacer", "window", "panel", "card", "dialog", "overlay", "toolbar", "sidebar", "tabs", "tab", "list", "item", "chip", "badge",
			"avatar", "selected", "disabled", "primary", "danger", "muted", "ok", "warn", "fail", "info",
		];
		var text = MockupPresets.Text(preset);
		var missing = new List<string>();
		foreach (var name in classes)
		{
			if (!text.Contains($".{name} ", StringComparison.Ordinal) && !text.Contains($".{name},", StringComparison.Ordinal))
			{
				missing.Add(name);
			}
		}

		missing.Should().BeEmpty($"{string.Join(", ", missing)}");
	}

	[VerifyTest]
	public void EveryPresetSetsTheSameCustomPropertiesInBothLooks()
	{
		var names = MockupPresets.Variables("wireframe", dark: false).Keys.ToHashSet();
		foreach (var preset in MockupPresets.Names)
		{
			VerifyEquivalent(MockupPresets.Variables(preset, dark: false).Keys.ToHashSet(), names);
			VerifyEquivalent(MockupPresets.Variables(preset, dark: true).Keys.ToHashSet(), names);
		}

		MockupPresets.Variables("clean", dark: false)["--accent"].Should().NotBe(MockupPresets.Variables("wireframe", dark: false)["--accent"]);
		MockupPresets.Variables("clean", dark: true)["--bg"].Should().NotBe(MockupPresets.Variables("clean", dark: false)["--bg"]);
	}

	[VerifyTest]
	public void ASourcesCustomPropertyWinsOverThePresetsInBothLooks()
	{
		foreach (var dark in new[] { false, true })
		{
			var document = MockupParserTests.Parse("mockup\npreset: clean\nstyle: |\n  :root { --accent: #ff0000 }\nbody:\n  - button.primary: Save\n");
			var button = new MockupCascade(document).Root(document, dark).Children[0].Style;
			(button.Background.R, button.Background.G, button.Background.B).Should().Be((255, 0, 0));
		}
	}

	[VerifyTest]
	public void TheLastItemOfAListHasNoRule()
	{
		foreach (var preset in new[] { "wireframe", "clean" })
		{
			var styles = Styles("", "  - .list:\n      - .item: one\n      - .item: two\n", preset);
			(styles["one"].BorderStyle[2], styles["two"].BorderStyle[2]).Should().Be((MockupBorderStyle.Solid, MockupBorderStyle.None));
		}
	}

	[VerifyTest]
	public void AnEmIsTheElementsFontSizeAndARemTheCanvass()
	{
		var styles = Styles(
			":root { font-size: 10px }\n.a { font-size: 2em; padding: 1.5rem 1em; margin-left: 0.5em }\n.b { font-size: 1.5rem; letter-spacing: 0.5em; line-height: 2em; width: 3em }\n.c { padding: 1em; font-size: 20px }",
			"  - .a:\n      - p.b: inner\n  - p.c: late\n");

		var (a, inner, late) = (styles[".a"], styles["inner"], styles["late"]);
		(a.FontSize, a.Padding[0], a.Padding[1], a.Margin[3]).Should().Be((20, 15, 20, 10));
		(inner.FontSize, inner.LetterSpacing, inner.LineHeight, inner.Width.Value).Should().Be((15, 7.5, 30, 45));
		late.Padding[0].Should().Be(20);
	}

	[VerifyTest]
	[Row("wireframe", 21)]
	[Row("clean", 21)]
	[Row("none", 24)]
	public void ARemIsOfThePresetsFontSize(string preset, double padding)
	{
		Styles(".box { padding: 1.5rem }", "  - .box: x\n", preset)["x"].Padding[0].Should().Be(padding);
	}

	[VerifyTest]
	public void DisplayTakesTheValuesAnHtmlAuthorWrites()
	{
		var styles = Styles(
			".a { display: block }\n.b { display: inline-flex }\n.c { display: inline-block; flex-direction: column }\n.d { display: flex }\n.e { display: grid }",
			"  - p.a: block\n  - p.b: inline\n  - p.c: column\n  - p.d: flex\n  - p.e: grid\n  - p: plain\n");

		new[] { "block", "inline", "column", "flex", "grid", "plain" }.Select(key => (styles[key].Display, styles[key].Inline, styles[key].DirectionSet)).Should().Equal(
			[(MockupDisplay.Block, false, false), (MockupDisplay.InlineFlex, true, false), (MockupDisplay.InlineBlock, true, true), (MockupDisplay.Flex, false, false), (MockupDisplay.Grid, false, false), (MockupDisplay.Default, false, false)]);
	}

	[VerifyTest]
	public void AGridTakesTracksAndAnItemTakesASpan()
	{
		var styles = Styles(
			".g { display: grid; grid-template-columns: 100px repeat(2, 1fr 2.5fr) 10% 1em }\n.s { grid-column: span 2 }\n.all { grid-column: 1 / -1 }\n.auto { grid-column: span 3; grid-column: auto }",
			"  - .g:\n      - p.s: two\n      - p.all: every\n      - p.auto: one\n");

		styles[".g"].GridColumns.Select(t => $"{t.Value}{t.Unit}").Should().Equal(["100Px", "1Fr", "2.5Fr", "1Fr", "2.5Fr", "10Percent", "16Px"]);
		(styles["two"].GridColumnSpan, styles["every"].GridColumnSpan, styles["one"].GridColumnSpan).Should().Be((2, 0, 1));
	}

	[VerifyTest]
	public void AMarginOfAutoIsMarkedAndALaterLengthClearsIt()
	{
		var styles = Styles(".a { margin: 0 auto }\n.b { margin: auto; margin-top: 4px }\n.c { margin-left: auto }", "  - p.a: a\n  - p.b: b\n  - p.c: c\n");

		styles["a"].MarginAuto.Should().Equal([false, true, false, true]);
		styles["b"].MarginAuto.Should().Equal([false, true, true, true]);
		(styles["b"].Margin[0], styles["b"].Margin[1]).Should().Be((4, 0));
		styles["c"].MarginAuto.Should().Equal([false, false, false, true]);
	}

	/// <summary>The computed style of each element of <paramref name="body"/> by its text, and of each element without text by its key.</summary>
	private static Dictionary<string, MockupStyle> Styles(string css, string body, string preset = "none")
	{
		var style = string.Join('\n', css.Split('\n').Select(line => "  " + line));
		var document = MockupParserTests.Parse($"mockup\npreset: {preset}\nstyle: |\n{style}\nbody:\n{body}");
		var styles = new Dictionary<string, MockupStyle>();
		void Add(MockupNode node)
		{
			if (node.Element is { } element)
			{
				styles[element.Text ?? "." + string.Join('.', element.Classes)] = node.Style;
			}

			foreach (var child in node.Children)
			{
				Add(child);
			}
		}

		Add(new MockupCascade(document).Root(document, dark: false));
		return styles;
	}
}
