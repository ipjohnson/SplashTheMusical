using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// <see cref="Mockup.FromHtml"/> and <c>stm mockup --from-html</c>: a one-file HTML prototype converts to a mockup that
/// <c>stm mockup --check</c> passes, and each tag, attribute, rule, selector or declaration outside the subset is dropped
/// with a warning at its place in the HTML.
/// </summary>
public class MockupFromHtmlTests
{
	private const string Dashboard = """
		<!DOCTYPE html>
		<html lang="en">
		<head>
		  <meta charset="utf-8">
		  <meta name="viewport" content="width=device-width, initial-scale=1">
		  <title>Plans</title>
		  <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Inter">
		  <style>
		    :root { --brand: #2563eb; --muted: #6b7280; }
		    * { box-sizing: border-box; margin: 0; }
		    body { font-family: Arial, sans-serif; background: #f8fafc; color: #111827; }
		    .toolbar { display: flex; align-items: center; justify-content: space-between; padding: 12px 16px; background: white; border-bottom: 1px solid #e5e7eb; }
		    .btn { padding: 6px 12px; border-radius: 6px; border: 1px solid #d1d5db; background: white; cursor: pointer; }
		    .btn.primary { background: var(--brand); color: white; border-color: var(--brand); }
		    .btn:hover { background: #eff6ff; }
		    main { padding: 16px; display: flex; flex-direction: column; gap: 12px; }
		    table { width: 100%; border-collapse: collapse; background: white; }
		    th, td { text-align: left; padding: 8px 12px; border-bottom: 1px solid #e5e7eb; }
		    tr { border-bottom: 1px solid #e5e7eb; }
		    .badge { display: inline-block; padding: 2px 8px; border-radius: 999px; font-size: 12px; }
		    .badge.ok { background: #dcfce7; color: #166534; }
		    .muted { color: var(--muted); }
		    @media (max-width: 600px) { .toolbar { flex-direction: column; } }
		    .card::before { content: ""; }
		  </style>
		</head>
		<body>
		  <header class="toolbar">
		    <h2>Plans</h2>
		    <div>
		      <button class="btn" onclick="filter()">Filter</button>
		      <button id="new" class="btn primary" type="button">New plan</button>
		    </div>
		  </header>
		  <main>
		    <p class="muted">You have <strong>2 plans</strong> due this week. Read <a href="/help">the guide</a>.</p>
		    <table>
		      <thead><tr><th>Plan<th>Steps<th>Status</thead>
		      <tbody>
		        <tr data-id="1"><td>Ship the editor<td>12 of 14<td><span class="badge ok">On track</span>
		        <tr data-id="2"><td>Price at $40/month<td>3 of 9<td><span class="badge">Late</span>
		      </tbody>
		    </table>
		    <form>
		      <label for="name">Name</label>
		      <input id="name" type="text" placeholder="Plan name" required>
		      <label><input type="checkbox" checked> Notify me</label>
		      <select><option>Weekly<option selected>Monthly</select>
		    </form>
		  </main>
		  <script>function filter() {}</script>
		</body>
		</html>
		""";

	private const string SignIn = """
		<!doctype html>
		<html>
		<head>
		<style>
		  @import url("https://fonts.googleapis.com/css2?family=Inter&display=swap");
		  body { margin: 0; height: 100vh; display: flex; align-items: center; justify-content: center; background: #f1f5f9; font-family: Inter, system-ui, sans-serif; }
		  .card { width: 360px; padding: 32px; background: #fff; border-radius: 12px; box-shadow: 0 10px 25px rgba(0,0,0,.1); display: flex; flex-direction: column; gap: 16px; }
		  .card h1 { font-size: 24px; margin: 0; }
		  .field { display: flex; flex-direction: column; gap: 6px; }
		  .field input { padding: 10px 12px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 14px; transition: border-color .2s; }
		  .field input:focus { outline: none; border-color: #6366f1; }
		  .row { display: flex; justify-content: space-between; align-items: center; font-size: 14px; }
		  button.primary { padding: 12px; border: 0; border-radius: 8px; background: #6366f1; color: #fff; font-weight: 600; }
		  a { color: #6366f1; text-decoration: none; }
		</style>
		</head>
		<body>
		  <form class="card" onsubmit="return false">
		    <h1>Welcome back</h1>
		    <p class="muted">Sign in to continue to <b>Acme</b>.</p>
		    <div class="field">
		      <label for="email">Email</label>
		      <input id="email" type="email" placeholder="you@example.com" autocomplete="email">
		    </div>
		    <div class="field">
		      <label for="password">Password</label>
		      <input id="password" type="password" value="hunter22">
		    </div>
		    <div class="row">
		      <label><input type="checkbox" checked> Remember me</label>
		      <a href="#">Forgot password?</a>
		    </div>
		    <button class="primary" type="submit">Sign in</button>
		  </form>
		</body>
		</html>
		""";

	private const string Settings = """
		<html><head><style>
		:root { --accent: #0ea5e9; --line: #e2e8f0 }
		body { margin: 0; font-family: Helvetica, Arial, sans-serif; color: #0f172a }
		.layout { display: grid; grid-template-columns: 220px 1fr; min-height: 100vh }
		aside { background: #f8fafc; border-right: 1px solid var(--line); padding: 16px }
		aside ul { list-style: none; padding: 0; margin: 0 }
		aside li a { display: block; padding: 8px 12px; border-radius: 6px; color: inherit }
		aside li a.active { background: var(--accent); color: white }
		.content { padding: 24px; display: flex; flex-direction: column; gap: 20px }
		fieldset { border: 1px solid var(--line); border-radius: 8px }
		.switch { display: flex; gap: 8px; align-items: center }
		@media (prefers-color-scheme: dark) { body { background: #020617 } }
		</style></head>
		<body>
		<div class="layout">
		  <aside>
		    <ul>
		      <li><a class="active" href="#profile">Profile</a></li>
		      <li><a href="#billing" data-tab="billing">Billing</a></li>
		      <li><a href="#team">Team</a></li>
		    </ul>
		  </aside>
		  <main class="content">
		    <h2>Profile</h2>
		    <fieldset>
		      <legend>Notifications</legend>
		      <div class="switch"><input type="checkbox" id="n1" checked><label for="n1">Email me about plans</label></div>
		      <div class="switch"><input type="radio" name="freq" checked> Daily <input type="radio" name="freq"> Weekly</div>
		    </fieldset>
		    <label>Plan
		      <select aria-label="Plan">
		        <optgroup label="Monthly"><option>Starter</option><option selected>Team</option></optgroup>
		        <optgroup label="Yearly"><option>Enterprise</option></optgroup>
		      </select>
		    </label>
		    <details><summary>Advanced</summary><p>Delete the workspace and all its plans.</p><button class="danger" disabled>Delete</button></details>
		    <progress max="100" value="70">70%</progress>
		  </main>
		</div>
		</body></html>
		""";

	private const string Chat = """
		<!DOCTYPE html>
		<html>
		<head>
		<title>Chat</title>
		<style>
		  * { box-sizing: border-box }
		  body { margin: 0; font: 14px/1.5 sans-serif }
		  .chat { display: flex; flex-direction: column; height: 100vh }
		  .messages { flex: 1; overflow-y: auto; padding: 16px; display: flex; flex-direction: column; gap: 12px }
		  .msg { display: flex; gap: 8px; max-width: 70% }
		  .msg.me { align-self: flex-end; flex-direction: row-reverse }
		  .avatar { width: 32px; height: 32px; border-radius: 50%; flex-shrink: 0 }
		  .bubble { padding: 8px 12px; border-radius: 12px; background: #f1f5f9 }
		  .me .bubble { background: #2563eb !important; color: #fff }
		  .meta { font-size: 12px; color: #64748b }
		  pre { margin: 0; padding: 8px; background: #0f172a; color: #e2e8f0; border-radius: 6px }
		  .composer { display: flex; gap: 8px; padding: 12px; border-top: 1px solid #e2e8f0; position: sticky; bottom: 0 }
		  .composer textarea { flex: 1; resize: none; height: 40px }
		  textarea::placeholder { color: #94a3b8 }
		</style>
		</head>
		<body>
		<div class="chat">
		  <div class="messages">
		    <div class="msg">
		      <img class="avatar" src="https://example.com/ana.png" alt="Ana">
		      <div class="bubble">
		        <div class="meta">Ana · <time datetime="2026-12-23T10:00">10:00</time></div>
		        Can you run the deploy script?
		        <pre><code>mise run deploy --env staging</code></pre>
		      </div>
		    </div>
		    <div class="msg me">
		      <div class="bubble">Done &#x2714; it took 42&nbsp;s</div>
		    </div>
		  </div>
		  <div class="composer">
		    <textarea placeholder="Message #general" rows="1"></textarea>
		    <button title="Send"><svg width="16" height="16" viewBox="0 0 16 16"><path d="M0 0L16 8L0 16z"/></svg></button>
		  </div>
		</div>
		<script>document.querySelector('textarea').focus()</script>
		</body>
		</html>
		""";

	private static readonly Dictionary<string, (string Html, string[] Warnings)> Written = new()
	{
		[nameof(Dashboard)] = (Dashboard, ["7:3 UnknownTag", "10:5 UnknownSelector", "11:12 Approximated", "17:26 UnknownProperty", "19:10 InvalidValue", "23:5 UnknownSelector", "24:5 UnknownSelector", "31:27 UnknownAttribute", "32:44 InvalidElement", "40:13 UnknownAttribute", "41:13 UnknownAttribute", "45:14 UnknownAttribute", "46:60 UnknownAttribute", "51:3 UnknownTag"]),
		[nameof(SignIn)] = (SignIn, ["5:3 UnknownSelector", "6:21 InvalidValue", "6:118 Approximated", "11:24 UnknownProperty", "18:22 UnknownAttribute", "22:14 UnknownAttribute", "23:68 UnknownAttribute", "26:14 UnknownAttribute", "33:29 InvalidElement"]),
		[nameof(Settings)] = (Settings, ["3:19 Approximated", "4:60 InvalidValue", "7:69 InvalidValue", "12:1 UnknownSelector", "19:30 UnknownAttribute", "27:73 UnknownAttribute", "28:47 InvalidElement", "28:94 InvalidElement", "31:15 UnknownAttribute", "32:9 UnknownTag", "33:9 UnknownTag", "36:110 UnknownAttribute"]),
		[nameof(Chat)] = (Chat, ["6:3 UnknownSelector", "7:21 UnknownProperty", "8:50 InvalidValue", "9:24 UnknownProperty", "11:35 InvalidValue", "14:17 InvalidValue", "17:86 InvalidValue", "18:33 UnknownProperty", "19:3 UnknownSelector", "26:27 UnknownAttribute", "28:33 UnknownTag", "28:39 InvalidElement", "38:46 UnknownAttribute", "39:13 UnknownAttribute", "39:26 UnknownTag", "42:1 UnknownTag"]),
	};

	public static IEnumerable<string> Prototypes() => Written.Keys;

	[VerifyTest]
	[RowSource(nameof(Prototypes))]
	public void APrototypeConvertsToAMockupThatPassesTheCheckWithItsWarnings(string name)
	{
		var (html, warnings) = Written[name];
		var host = new MemoryHost { Files = { [$"{name}.html"] = html } };

		var code = Commands.StmCommand.Run(["mockup", "--from-html", $"{name}.html"], host);

		code.Should().Be(0);
		var printed = host.Stderr.ToString().TrimEnd('\n').Split('\n');
		var places = new List<string>();
		foreach (var line in printed)
		{
			line.Should().StartWith($"{name}.html:");
			var parts = line.Split(':', 4);
			var severity = parts[3].TrimStart().Split(' ');
			severity[0].Should().Be("warning");
			places.Add($"{parts[1]}:{parts[2]} {severity[1].TrimEnd(':')}");
		}

		VerifyEquivalent(places, warnings);
		host.Files[$"{name}.mockup"] = host.Stdout.ToString();
		host.Stdout.Clear();
		var check = Commands.StmCommand.Run(["mockup", "--check", $"{name}.mockup"], host);

		check.Should().Be(0, host.Stdout.ToString());
		host.Stdout.ToString().Should().NotContain(" error ");
	}

	[VerifyTest]
	public void TheTreeMapsOneToOneAndTheStyleBlockBecomesTheStyle()
	{
		var (mockup, warnings) = Convert("""
			<style>
			  .card { padding: 12px; gap: 8px }
			</style>
			<section class="card" id="plan">
			  <h3>Ship the editor</h3>
			  <p>Due <strong>Friday</strong>, then read <a href="/notes">the notes</a>.</p>
			  <ul><li>One<li>Two</ul>
			  <input type="search" placeholder="Find" value="plans">
			</section>
			""");

		warnings.Should().BeEmpty();
		LineAssert.Equal(
			mockup.Split('\n'),
			"mockup",
			"body:",
			"  - section#plan.card:",
			"      - h3: Ship the editor",
			"      - p:",
			"          - Due",
			"          - strong: Friday",
			"          - \", then read\"",
			"          - a: { text: the notes, href: /notes }",
			"          - .",
			"      - ul:",
			"          - li: One",
			"          - li: Two",
			"      - input: { value: plans, placeholder: Find, type: search }",
			"style: |",
			"  input { display: inline-block }",
			"  .card { padding: 12px; gap: 8px }",
			"preset: none",
			"");
	}

	[VerifyTest]
	public void TextBesideABoxIsWrappedInASpanAndOneInlineElementIsABox()
	{
		var (mockup, _) = Convert("<div>Name <input> and more</div><td-free><span class=\"badge\">Late</span></td-free>");

		mockup.Should().Contain("  - div:\n      - span: Name\n      - input:\n      - span: and more\n");
		mockup.Should().Contain("  - div:\n      - span.badge: Late\n");
	}

	[VerifyTest]
	public void AFlexContainerIsARowAndAnInlineTagUsedAsARunGetsNoDisplay()
	{
		var (mockup, _) = Convert("""
			<style>.bar { display: flex } .stack { display: flex; flex-direction: column }</style>
			<div class="bar"><button>A</button><span>B</span></div>
			<div class="stack" style="display: flex">x</div>
			<p>A <span>run</span></p>
			""");

		mockup.Should().Contain("  button { display: inline-block }\n  .bar { flex-direction: row }\n  .bar { display: flex }\n");
		mockup.Should().NotContain(".stack { flex-direction: row }");
		mockup.Should().Contain("style: \"flex-direction: row; display: flex\"");
	}

	[VerifyTest]
	public void ASelectorOfHtmlOrBodyIsTheCanvasAndTheBodysStyleIsARuleForIt()
	{
		var (mockup, _) = Convert("<html><style>html, body { margin: 0 } html body > main { gap: 4px }</style><body style=\"background: #eee\"><main>x</main></body></html>");

		mockup.Should().Contain("  :root { margin: 0 }\n  :root > main { gap: 4px }\n  :root { background: #eee }\n");
	}

	[VerifyTest]
	public void ADollarThatAMockupReadsAsAFieldIsDoubledAndDrawnAsWritten()
	{
		var (mockup, _) = Convert("<p>Costs $40 or $price</p><input value=\"$total\">");

		mockup.Should().Contain("- p: Costs $40 or $$price");
		mockup.Should().Contain("value: $$total");
		Mockup.Default.RenderSvg(mockup).Should().Contain(">Costs $40 or $price<");
	}

	[VerifyTest]
	public void WhatTheSubsetRefusesIsDroppedWithAWarningAtItsPlace()
	{
		var (mockup, warnings) = Convert("""
			<style>
			  @media (max-width: 600px) { .a { gap: 0 } }
			  .a::after, .b { float: left; color: red !important }
			</style>
			<div class="a b 2col" data-x="1" onclick="go()">x</div>
			<script>go()</script><template><p>t</p></template><noscript>no</noscript>
			<link rel="stylesheet" href="x.css">
			<p id="a">one</p><p id="a">two</p>
			""");

		Lines(warnings).Should().Equal(
			["2:3 warning UnknownSelector: The at-rule '@media' is dropped with what it holds. A mockup draws one canvas of one size, so it takes no media query, and STM fetches no import or font.",
			"3:3 warning UnknownSelector: The selector '.a::after' is dropped. ':' is not supported. A selector is a tag, a .class, an #id, [type=...], [checked], :root, :first-child, :last-child, :nth-child(odd), :nth-child(even) or :not(), joined by a space or '>', and in a component's style :scope.",
			"3:19 warning UnknownProperty: 'float: left' is dropped. 'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.",
			"3:32 warning InvalidValue: '!important' is dropped from 'color: red !important', and the declaration is kept. A rule wins by its selector's specificity or by coming later.",
			"5:13 warning InvalidValue: '2col' is not a class name.",
			"5:23 warning UnknownAttribute: 'data-x' is not an attribute. The attributes are text, children, style, class, in, each, if, slot, colspan, value, placeholder, type, checked, selected, max, open, name, alt and href.",
			"5:34 warning UnknownAttribute: 'onclick' is not an attribute. The attributes are text, children, style, class, in, each, if, slot, colspan, value, placeholder, type, checked, selected, max, open, name, alt and href.",
			"6:1 warning UnknownTag: '<script>' is dropped, because a mockup runs no script. Write the screen as the script would leave it.",
			"6:22 warning UnknownTag: '<template>' is dropped, because a browser draws it only once a script uses it.",
			"6:51 warning UnknownTag: '<noscript>' is dropped with what it holds, because a browser that runs scripts does not draw it.",
			"7:1 warning UnknownTag: '<link>' is dropped, because STM fetches no file. Put the rules in a '<style>' block.",
			"8:25 warning DuplicateId: The id 'a' is used twice. An id names one element, so use a class for several."]);
		mockup.Should().Contain("  .b { color: red }\n");
		mockup.Should().Contain("  - .a.b: x\n");
	}

	[VerifyTest]
	public void AFontStackIsKeptAsItsFirstMeasuredFamilyWithOrWithoutImportant()
	{
		var (mockup, warnings) = Convert("<style>.a{font-family:Arial, sans-serif}.b{font-family:Arial, sans-serif !important}</style><div class=\"a\">x</div><div class=\"b\">y</div>");

		Lines(warnings).Should().Equal(
			["1:11 warning Approximated: 'font-family:Arial, sans-serif' is kept as 'font-family: Arial', the first of its families STM measures, because a mockup's font-family is one family.",
			"1:44 warning Approximated: 'font-family: Arial, sans-serif !important' is kept as 'font-family: Arial', without '!important' and as the first of its families STM measures, because a mockup's font-family is one family. A rule wins by its selector's specificity or by coming later."]);
		mockup.Should().Contain("  .a { font-family: Arial }\n  .b { font-family: Arial }\n");
	}

	[VerifyTest]
	public void ATagTheSubsetDoesNotHaveIsADivASpanOrAnImg()
	{
		var (mockup, warnings) = Convert("<dl><dt>Term</dt><dd>Said <abbr>so</abbr></dd></dl><svg width=\"24\" height=\"24\" viewBox=\"0 0 24 24\" aria-label=\"Logo\"><path d=\"M0 0\"/></svg>");

		mockup.Should().Contain("  - div:\n      - div: Term\n      - div:\n          - Said\n          - span: so\n");
		mockup.Should().Contain("  - img: { style: \"width: 24px; height: 24px\", alt: Logo }\n");
		VerifyEquivalent(Codes(warnings), ["1:1 UnknownTag", "1:5 UnknownTag", "1:18 UnknownTag", "1:27 UnknownTag", "1:52 UnknownTag"]);
	}

	[VerifyTest]
	public void TableParts_ListItems_DetailsAndOptionsStandWhereTheSubsetPutsThem()
	{
		var (mockup, warnings) = Convert("""
			<table><tfoot><tr><td>Sum</td></tr></tfoot><tbody><tr><td>1</td></tr></tbody><thead><tr><th>N</th></tr></thead><caption>Totals</caption></table>
			<ul><li>One</li><p>Loose</p></ul>
			<details><p>Body</p><summary>More</summary></details>
			<details>Only text</details>
			<select><optgroup label="g"><option>A<option selected>B<option selected>C</optgroup></select>
			<td>Stray</td>
			""");

		mockup.Should().Contain("  - table:\n      - caption: Totals\n      - thead:\n          - tr:\n              - th: N\n      - tbody:\n          - tr:\n              - td: 1\n      - tfoot:\n");
		mockup.Should().Contain("      - li:\n          style: \"list-style-type: none\"\n          children:\n            - p: Loose\n");
		mockup.Should().Contain("  - details:\n      - summary: More\n      - p: Body\n");
		mockup.Should().Contain("  - details:\n      - summary: Details\n      - span: Only text\n");
		mockup.Should().Contain("  - select:\n      - option: A\n      - option: { text: B, selected: true }\n      - option: C\n");
		mockup.Should().Contain("  - div: Stray\n");
		VerifyEquivalent(Codes(warnings), ["5:9 UnknownTag", "5:56 InvalidElement", "6:1 InvalidElement"]);
	}

	[VerifyTest]
	public void PreKeepsItsTextAndACodeUnderIt()
	{
		var (mockup, _) = Convert("<pre><code class=\"js\">if (a) {\n  run();\n}</code></pre><pre>\n  two  spaces</pre>");

		mockup.Should().Contain("  - pre:\n      - code.js: |-\n          if (a) {\n            run();\n          }\n");
		mockup.Should().Contain("  - pre: \"  two  spaces\"\n");
	}

	[VerifyTest]
	public void ControlsTakeTheirTypeValueAndState()
	{
		var (mockup, warnings) = Convert("""
			<input type="submit" value="Save"><input type="hidden" value="x"><input type="range">
			<input type="checkbox" value="on" checked><textarea placeholder="Notes">Typed</textarea>
			<progress value="3" max="10"></progress><details open><summary>S</summary></details>
			<img src="a.png" alt="Logo" width="40" height="30">
			""");

		mockup.Should().Contain("  - button: Save\n");
		mockup.Should().NotContain("hidden");
		mockup.Should().Contain("  - input:\n");
		mockup.Should().Contain("  - input: { type: checkbox, checked: true }\n");
		mockup.Should().Contain("  - textarea: { value: Typed, placeholder: Notes }\n");
		mockup.Should().Contain("  - progress: { value: 3, max: 10 }\n");
		mockup.Should().Contain("open: true");
		mockup.Should().Contain("  - img: { style: \"width: 40px; height: 30px\", alt: Logo }\n");
		VerifyEquivalent(Codes(warnings), ["1:35 UnknownTag", "1:79 InvalidValue", "2:24 InvalidElement", "4:6 UnknownAttribute"]);
	}

	[VerifyTest]
	public void ADeclarationTheRenderRefusesIsDroppedAtItsPlaceInTheHtml()
	{
		var (mockup, warnings) = Convert("""
			<style>
			  .a { gap: var(--space) }
			  .ruled { border-bottom: 1px solid red; color: blue }
			</style>
			<div class="a">x</div>
			<table><tr class="ruled"><td>Cell</td></tr></table>
			""");

		Lines(warnings).Should().Equal(
			["2:8 warning InvalidValue: 'gap: var(--space)' is dropped. The custom property '--space' is not set. Set it in a rule, such as ':root { --space: ... }', or give a fallback: var(--space, ...).",
			"3:12 warning InvalidValue: 'border-bottom: 1px solid red' is dropped, because a table's row draws no border and has no padding or margin. Put it on the row's cells, such as 'tr td { border-bottom: 1px solid red }'."]);
		mockup.Should().Contain("  .ruled { color: blue }\n");
		mockup.Should().NotContain(".a {");
	}

	[VerifyTest]
	public void WhereTheHtmlFormGivesAnErrorTheConverterGivesItAsAWarningAndDropsWhatItIsOn()
	{
		const string Html = "<div data-x=\"1\" class=\"a 2b\">x</div><p>Say <b id=\"k\" style=\"color: red\">hi</b></p><input type=\"checkbox\" placeholder=\"No\" value=\"on\"><span checked>s</span>";

		Mockup.Default.TryParse($"mockup\nhtml: |\n  {Html}\n", out _, out var errors).Should().BeFalse();
		var (mockup, warnings) = Convert(Html);

		errors.Should().NotBeEmpty();
		VerifyEquivalent(
			warnings.ConvertAll(d => $"{d.Line}:{d.Column} {d.Code}: {d.Message}"),
			[.. errors.Select(d => $"{d.Line - 2}:{d.Column - 2} {d.Code}: {d.Message}")]);
		LineAssert.Equal(
			mockup.Split('\n'),
			"mockup",
			"body:",
			"  - .a: x",
			"  - p:",
			"      - Say",
			"      - b: hi",
			"  - input: { type: checkbox }",
			"  - span: s",
			"style: |",
			"  span, input { display: inline-block }",
			"preset: none",
			"");
	}

	[VerifyTest]
	public void TheAttributesOfStatesDataAndComponentsAreDroppedAndADollarIsNotAField()
	{
		var (mockup, warnings) = Convert("<div in=\"List\" each=\"plans\" if=\"late\" slot=\"a\" class=\"$x b\" style=\"width: 10px\">x</div>");

		mockup.Should().Contain("  - .b: { text: x, style: \"width: 10px\" }\n");
		VerifyEquivalent(Codes(warnings), ["1:6 UnknownAttribute", "1:16 UnknownAttribute", "1:29 UnknownAttribute", "1:39 UnknownAttribute", "1:55 InvalidValue"]);
	}

	[VerifyTest]
	public void TheCanvasTakesItsWidth()
	{
		var (mockup, _) = Convert("<p>x</p>", 480);

		mockup.Should().Contain("canvas: { width: 480 }\n");
		Throws<ArgumentOutOfRangeException>(() => Mockup.FromHtml("<p>x</p>", [], 0));
	}

	[VerifyTest]
	public void HtmlWithNoElementIsAnError()
	{
		foreach (var html in (string[])["", "just words", "mockup\nbody:\n  - p: x\n", "<!doctype html><html><head><title>T</title><style>p { gap: 0 }</style></head><body></body></html>"])
		{
			var diagnostics = new List<MermaidDiagnostic>();

			Mockup.FromHtml(html, diagnostics).Should().BeNull();
			var error = Single(diagnostics.FindAll(d => d.Severity == DiagnosticSeverity.Error));
			(error.Code, error.Line).Should().Be(("Html", 0));
		}
	}

	[VerifyTest]
	public void AProblemOfTheHtmlIsAWarningAndTheTreeIsReadAsABrowserRecovers()
	{
		var (mockup, warnings) = Convert("<div><p>open\n<span>x</div></main>");

		mockup.Should().Contain("  - div:\n      - p:\n");
		Codes(warnings).Should().Contain("2:1 Html");
		Codes(warnings).Should().Contain("2:14 Html");
	}

	[VerifyTest]
	public void FromHtmlWritesTheMockupOnStdoutAndTheWarningsOnStderr()
	{
		var host = new MemoryHost { Stdin = "<main><h1>Plans</h1><blink>new</blink></main>" };

		var code = Commands.StmCommand.Run(["mockup", "--from-html", "--width", "640"], host);

		code.Should().Be(0);
		host.Stdout.ToString().Should().Be("mockup\nbody:\n  - main:\n      - h1: Plans\n      - div: new\npreset: none\ncanvas: { width: 640 }\n");
		host.Stderr.ToString().Should().Be("<stdin>:1:21: warning UnknownTag: '<blink>' is drawn as a div, because a mockup has no tag 'blink'. stm mockup --reference lists the tags.\n");
	}

	[VerifyTest]
	public void FromHtmlOfAFileWithNoElementExitsWith1()
	{
		var host = new MemoryHost { Files = { ["notes.txt"] = "no markup here" } };

		var code = Commands.StmCommand.Run(["mockup", "--from-html", "notes.txt"], host);

		code.Should().Be(1);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().StartWith("notes.txt: error Html: The file holds no HTML element to draw.");
	}

	[VerifyTest]
	[Row("mockup --from-html --json", "--json applies only to mockup --check and --components")]
	[Row("mockup --check --width 400", "--width applies only to mockup --from-html and --from-schema")]
	[Row("mockup --from-html --width wide", "--width needs a number of pixels above 0 and at most 100000, not 'wide'")]
	[Row("mockup --from-html --width 0", "--width needs a number of pixels above 0 and at most 100000, not '0'")]
	[Row("mockup --from-html --width", "--width needs a value")]
	[Row("mockup --from-html --width 400 --width 500", "--width is given twice")]
	[Row("mockup --from-html a.html b.html", "mockup takes one input")]
	[Row("mockup --from-html --library app=app.mockup", "--library does not apply to mockup --from-html")]
	[Row("mockup --from-html --check", "mockup takes one of --reference, --check, --components, --from-html and --from-schema")]
	public void FromHtmlRefusesAMistakeInItsArgumentsWith2(string args, string message)
	{
		var host = new MemoryHost();

		var code = Commands.StmCommand.Run(args.Split(' '), host);

		code.Should().Be(2);
		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().StartWith($"stm: {message}\n");
	}

	private static (string Mockup, List<MermaidDiagnostic> Warnings) Convert(string html, double width = 800)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var mockup = NotNull(Mockup.FromHtml(html, diagnostics, width));
		foreach (var diagnostic in diagnostics)
		{
			diagnostic.Severity.Should().Be(DiagnosticSeverity.Warning, diagnostic.Message);
		}

		Mockup.Default.TryParse(mockup, out _, out var problems).Should().BeTrue(string.Join('\n', problems));
		return (mockup, diagnostics);
	}

	private static List<string> Lines(List<MermaidDiagnostic> diagnostics) =>
		diagnostics.ConvertAll(d => $"{d.Line}:{d.Column} {(d.Severity == DiagnosticSeverity.Error ? "error" : "warning")} {d.Code}: {d.Message}");

	private static List<string> Codes(List<MermaidDiagnostic> diagnostics) => diagnostics.ConvertAll(d => $"{d.Line}:{d.Column} {d.Code}");
}
