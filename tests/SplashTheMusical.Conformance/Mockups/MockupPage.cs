using System.Net;
using System.Text;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Conformance.Mockups;

/// <summary>
/// A mockup as the HTML page Chromium lays out for the comparison: the same tree, with the look's custom properties,
/// STM's own stylesheets and the source's <c>style</c> as CSS text, so the cascade, the layout and the paint are
/// Chromium's.
/// </summary>
/// <remarks>
/// <para>
/// The reset gives every tag what a mockup's box starts with: a flex column that sizes as a border box, with none of
/// the browser's own margins, borders and fonts. It is in <c>:where()</c>, so it has no specificity and every rule of a
/// preset or a source wins over it. A control is the browser's own, with <c>appearance: none</c>, and an icon is an
/// element the browser does not know, an empty box. tools/oracle/mockup.mjs lists nothing inside a control, an img or an
/// icon, because a mockup's has nothing inside. A select holds one option, the text the mockup's select shows.
/// </para>
/// <para>
/// A dialog is a box in the flow, as the mockup draws it, and a closed one is not displayed. A details lays out its
/// children as its own items, with <c>display: contents</c> on its <c>::details-content</c>, and a closed one displays
/// only its summary. A summary's disclosure triangle is a <c>::before</c> of CSS borders, out of the flow, where STM
/// draws its triangle. A progress bar's track is transparent and its value is in its text colour, as STM fills it.
/// </para>
/// <para>
/// A table, a row and a cell are the browser's <c>display: table</c>, <c>table-row</c> and <c>table-cell</c>, with no
/// space between cells and a cell's content in the middle. The page's script takes out the <c>tbody</c> the HTML
/// parser puts around the rows, so a row's parent is its table, as in the mockup. A <c>tbody</c> of the mockup has the
/// attribute <c>data-group</c>, which keeps it.
/// </para>
/// <para>
/// A page is the mockup in one state: the canvas has the state's class, and a rule hides each element whose
/// <c>in</c> leaves the state out. The canvas is the <c>html</c> element, which <c>:root</c> selects. The page's script moves the elements out of
/// <c>body</c> to it and removes <c>head</c> and <c>body</c>, so an element's place among its siblings and its parent
/// are the mockup's, and it keeps the stylesheet as an adopted one.
/// </para>
/// <para>
/// Chromium draws no ellipsis on the text of a flex container, because the text is an anonymous flex item as wide as
/// itself. So the script wraps the text of an element that cuts it with an ellipsis, one with <c>text-overflow:
/// ellipsis</c>, <c>overflow: hidden</c> and <c>white-space: nowrap</c> or <c>pre</c>, in a <c>mockup-text</c> block. The block is at
/// most as wide as the element's content box, and cuts its text there with an ellipsis, as STM draws it.
/// tools/oracle/mockup.mjs lists the block's text as its element's.
/// </para>
/// <para>
/// A text of runs is a <c>mockup-line</c> block inside its element, which holds the text and the runs as HTML's inline
/// elements, because each element child of a flex container would be a flex item of its own. The block is the text's
/// anonymous item, as STM lays it out. tools/oracle/mockup.mjs lists what the block holds as its element's. A selector
/// such as <c>p &gt; strong</c> does not match the run on the page, so a case selects a run without <c>&gt;</c>.
/// </para>
/// <para>
/// A box that no rule gives a <c>display</c> puts its inline boxes in lines, as an HTML block does, where the reset's
/// flex column would make each an item. So such a box that holds an inline box is <c>display: block</c> on the page,
/// with the attribute <c>data-lines</c>, and STM's cascade says which boxes those are.
/// </para>
/// <para>
/// The root of each use of a component has the attribute <c>data-component</c> with the names of the components it is
/// the root of, and the rules of each component's <c>style</c> are in a block <c>@scope ([data-component~="Name"])</c>
/// after the source's, in the order of <c>components</c>, so Chromium's scope proximity gives the order of STM's.
/// </para>
/// </remarks>
internal static class MockupPage
{
	/// <summary>The font of the page, the oracle's bundled one, which STM measures <c>sans-serif</c> with.</summary>
	public const string Font = "\"Liberation Sans\"";

	/// <summary>The monospaced font of the page, the oracle's bundled one, which STM measures <c>monospace</c> with.</summary>
	public const string Mono = "\"Liberation Mono\"";

	private const string Reset = """
		:where(html, body, div, p, pre, h1, h2, h3, h4, h5, h6, button, hr, input, select, textarea, img, icon, header, nav, main,
			section, aside, footer, article, ul, ol, li, label, span, a, strong, em, small, b, i, u, s, mark, kbd, code, blockquote,
			figure, figcaption, form, table, caption, thead, tbody, tfoot, tr, th, td, fieldset, legend, progress, details, summary, dialog) {
			display: flex; flex-direction: column; box-sizing: border-box; margin: 0; padding: 0;
			border: medium none currentColor; border-radius: 0; background: transparent; overflow: visible;
			color: inherit; font: inherit; text-align: inherit; text-transform: inherit; letter-spacing: inherit;
			appearance: none; resize: none;
		}
		:where(table) { display: table; border-collapse: separate; border-spacing: 0 }
		:where(caption) { display: table-caption }
		:where(thead) { display: table-header-group }
		:where(tbody) { display: table-row-group }
		:where(tfoot) { display: table-footer-group }
		:where(tr) { display: table-row }
		:where(th, td) { display: table-cell; vertical-align: middle }
		::placeholder { color: currentColor; opacity: 0.5 }
		:where(dialog) { position: static; inset: auto; width: auto; height: auto; max-width: none; max-height: none }
		dialog:not([open]) { display: none !important }
		details::details-content { display: contents }
		details:not([open]) > :not(summary:first-child) { display: none !important }
		summary::before {
			content: ""; position: absolute; align-self: flex-start; box-sizing: border-box; width: 0.5em; height: 0.5em;
			margin-top: calc((1lh - 0.5em) / 2); transform: translateX(calc(-100% - 0.3em)); border-style: solid;
			border-width: 0.25em 0 0.25em 0.5em; border-color: transparent transparent transparent currentColor;
		}
		details[open] > summary::before { border-width: 0.5em 0.25em 0 0.25em; border-color: currentColor transparent transparent transparent }
		:where(progress) { overflow: hidden }
		progress::-webkit-progress-bar { background: transparent }
		progress::-webkit-progress-value { background: currentColor }
		ul, ol { counter-reset: mockup-item }
		li { counter-increment: mockup-item }
		li[data-marker]::before { position: absolute; align-self: flex-start; transform: translateX(-100%); white-space: pre }
		li[data-marker=disc]::before { content: "• " }
		li[data-marker=decimal]::before { content: counter(mockup-item) ". " }
		:where([data-lines]) { display: block }
		mockup-text { display: block; max-width: 100%; overflow: hidden; white-space: nowrap; text-overflow: ellipsis }
		mockup-line { display: block }
		mockup-line * { display: inline !important }
		""";

	private const string Script = """
		{
		const sheet = new CSSStyleSheet();
		sheet.replaceSync([...document.querySelectorAll('style')].map(s => s.textContent).join('\n'));
		document.adoptedStyleSheets = [sheet];
		for (const section of [...document.querySelectorAll('tbody:not([data-group])')]) section.replaceWith(...section.childNodes);
		const root = document.documentElement;
		for (const child of [...document.body.children]) if (child.tagName !== 'SCRIPT') root.appendChild(child);
		document.head.remove();
		document.body.remove();
		for (const element of root.querySelectorAll('*')) {
			const style = getComputedStyle(element);
			if (style.textOverflow !== 'ellipsis' || style.overflowX === 'visible' || !['nowrap', 'pre'].includes(style.whiteSpace)) continue;
			for (const node of [...element.childNodes]) {
				if (node.nodeName === 'MOCKUP-LINE') {
					node.style.cssText = 'max-width: 100%; overflow: hidden; white-space: nowrap; text-overflow: ellipsis';
					continue;
				}
				if (node.nodeType !== Node.TEXT_NODE || !node.textContent.trim()) continue;
				const wrapper = document.createElement('mockup-text');
				node.replaceWith(wrapper);
				wrapper.appendChild(node);
			}
		}
		for (const item of root.querySelectorAll('li')) item.dataset.marker = getComputedStyle(item).listStyleType;
		}
		""";

	public static string Html(MockupDocument document, bool dark, MockupState? state = null)
	{
		var html = new StringBuilder("<!doctype html>\n<html");
		if (dark || state is not null)
		{
			html.Append(" class=\"").Append(dark ? "dark" : "").Append(dark && state is not null ? " " : "").Append(state?.Class).Append('"');
		}

		html.Append("><head><meta charset=\"utf-8\">\n<style>\n:root {");
		foreach (var (name, value) in MockupPresets.Variables(document.Preset, dark))
		{
			html.Append(' ').Append(name).Append(": ").Append(name switch { "--font" => Font, "--mono" => Mono, _ => value }).Append(';');
		}

		// The canvas holds the absolute boxes that no positioned box is above.
		html.Append($" position: relative; width: {Number(document.CanvasWidth)}px;");
		if (document.CanvasHeight is { } height)
		{
			html.Append($" height: {Number(height)}px;");
		}

		html.Append(" }\n").Append(Reset).Append('\n');
		html.Append(MockupPresets.TagsText).Append('\n');
		html.Append(MockupPresets.Text(document.Preset)).Append('\n');
		html.Append(document.StyleText).Append('\n');
		foreach (var component in document.Components)
		{
			if (component.StyleText is { Length: > 0 } css)
			{
				html.Append($"@scope ([data-component~=\"{component.Name}\"]) {{\n").Append(css).Append("\n}\n");
			}
		}

		if (state is not null)
		{
			// in: an element that names states is not displayed in the others, whatever its rules say.
			html.Append($"[data-in]:not([data-in~=\"{state.Slug}\"]) {{ display: none !important }}\n");
		}

		html.Append("</style></head><body>");
		var lines = new HashSet<MockupElement>(ReferenceEqualityComparer.Instance);
		Lines(new MockupCascade(document).Root(document, dark, state), lines);
		foreach (var element in document.Drawn)
		{
			Append(html, element, lines);
		}

		return html.Append("<script>\n").Append(Script).Append("\n</script></body></html>\n").ToString();
	}

	/// <summary>The elements that no rule gives a <c>display</c> and that hold an inline box.</summary>
	private static void Lines(MockupNode node, HashSet<MockupElement> lines)
	{
		foreach (var child in node.Children)
		{
			if (child.Style.Inline && node.Element is { } element && node.Style.Display == MockupDisplay.Default)
			{
				lines.Add(element);
			}

			Lines(child, lines);
		}
	}

	private static void Append(StringBuilder html, MockupElement element, HashSet<MockupElement> lines)
	{
		html.Append('<').Append(element.Tag);
		if (element.Id is { } id)
		{
			html.Append(" id=\"").Append(id).Append('"');
		}

		if (element.Classes.Count > 0)
		{
			html.Append(" class=\"").AppendJoin(' ', element.Classes).Append('"');
		}

		if (element.Components is { } components)
		{
			html.Append(" data-component=\"").AppendJoin(' ', components.ConvertAll(static component => component.Name)).Append('"');
		}

		if (element.In is { } shown)
		{
			html.Append(" data-in=\"").AppendJoin(' ', shown).Append('"');
		}

		if (element.Tag == "tbody")
		{
			html.Append(" data-group");
		}

		if (lines.Contains(element))
		{
			html.Append(" data-lines");
		}

		if (element.StyleText is { } style)
		{
			html.Append(" style=\"").Append(WebUtility.HtmlEncode(style)).Append('"');
		}

		Attribute(html, "colspan", element.ColumnSpan?.ToString(System.Globalization.CultureInfo.InvariantCulture));
		Attribute(html, "type", element.Type);
		Attribute(html, "value", element.Tag is "input" or "progress" ? element.Value : null);
		Attribute(html, "max", element.Max);
		Attribute(html, "placeholder", element.Placeholder);
		Attribute(html, "name", element.Name);
		Attribute(html, "alt", element.Alt);
		Attribute(html, "href", element.Href);
		if (element.Checked)
		{
			html.Append(" checked");
		}

		if (element.Open)
		{
			html.Append(" open");
		}

		html.Append('>');
		switch (element.Tag)
		{
			case "hr" or "input" or "img":
				return;
			case "progress":
				html.Append("</progress>");
				return;
			case "textarea":
				html.Append(WebUtility.HtmlEncode(element.Value ?? "")).Append("</textarea>");
				return;
			case "select":
				html.Append("<option>").Append(WebUtility.HtmlEncode(MockupRenderer.ShownText(element) ?? "")).Append("</option></select>");
				return;
		}

		// The HTML parser drops a line break right after <pre>, so one that the text starts with is written twice.
		if (element.Tag == "pre" && element.Text is ['\n', ..])
		{
			html.Append('\n');
		}

		html.Append(WebUtility.HtmlEncode(element.Text ?? ""));
		if (element.Runs is { } runs)
		{
			html.Append("<mockup-line>");
			AppendRuns(html, runs);
			html.Append("</mockup-line>");
		}

		foreach (var child in element.Children)
		{
			Append(html, child, lines);
		}

		html.Append("</").Append(element.Tag).Append('>');
	}

	/// <summary>The runs of a line as HTML's inline elements, with a space between two runs where STM joins them with one, and a <c>br</c> as HTML's.</summary>
	private static void AppendRuns(StringBuilder html, List<MockupRun> runs)
	{
		MockupRun? previous = null;
		foreach (var run in runs)
		{
			if (run.IsBreak)
			{
				html.Append("<br>");
				previous = null;
				continue;
			}

			if (MockupRun.First(run) == '\0')
			{
				continue;
			}

			if (previous is not null && MockupRun.Spaced(previous, run))
			{
				html.Append(' ');
			}

			if (run.Element is not { } element)
			{
				html.Append(WebUtility.HtmlEncode(run.Text));
			}
			else
			{
				html.Append('<').Append(element.Tag);
				if (element.Classes.Count > 0)
				{
					html.Append(" class=\"").AppendJoin(' ', element.Classes).Append('"');
				}

				Attribute(html, "href", element.Href);
				html.Append('>').Append(WebUtility.HtmlEncode(element.Text ?? ""));
				if (element.Runs is { } inner)
				{
					AppendRuns(html, inner);
				}

				html.Append("</").Append(element.Tag).Append('>');
			}

			previous = run;
		}
	}

	private static void Attribute(StringBuilder html, string name, string? value)
	{
		if (value is not null)
		{
			html.Append(' ').Append(name).Append("=\"").Append(WebUtility.HtmlEncode(value)).Append('"');
		}
	}

	private static string Number(double value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
