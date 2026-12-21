using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// docs/mockup.md's Data: the sets of <c>data</c>, an element drawn for each row with <c>each</c>, <c>if</c>, and
/// <c>$field</c> in a text or an attribute, with the problems of each.
/// </summary>
public class MockupDataTests
{
	private static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [Mockup.Module]);

	private const string Plans = """
		mockup
		data:
		  plans:
		    - { name: Ship the editor, steps: 12 of 14, status: ok }
		    - { name: Delete version 1, steps: 3 of 20, status: warn }
		style: |
		  .warn td { color: #cc0000 }
		body:
		  - table:
		      - tr:
		          - th: Plan
		          - th: Steps
		      - tr:
		          each: plans
		          class: $status
		          children:
		            - td: $name
		            - td: $steps
		""";

	[VerifyTest]
	public void ATableRowWithEachDrawsARowForEachPlanWithItsNameAndItsStatusAsAClass()
	{
		var document = MockupParserTests.Parse(Plans);
		var rows = document.Drawn[0].Children;

		rows.Select(row => string.Join(' ', row.Classes)).Should().Equal(["", "ok", "warn"]);
		rows.Skip(1).Select(row => (row.Children[0].Text, row.Children[1].Text)).Should().Equal([("Ship the editor", "12 of 14"), ("Delete version 1", "3 of 20")]);
		document.Body[0].Children.Should().HaveCount(2);
		var svg = Stm.RenderSvg(Plans);
		svg.Should().Contain(">Ship the editor</text>");
		svg.Should().Contain(">Delete version 1</text>");
		svg.Should().Contain("rgb(204,0,0)");
	}

	[VerifyTest]
	[Row("Costs $40 a month", "Costs $40 a month")]
	[Row("Price: $$5", "Price: $5")]
	[Row("$", "$")]
	[Row("a $ b", "a $ b")]
	[Row("$name", "Ship")]
	[Row("${name}s and $name.", "Ships and Ship.")]
	[Row("$name_2", "two")]
	[Row("$$name", "$name")]
	public void ADollarThatNoLetterFollowsIsDrawnAsWritten(string text, string drawn)
	{
		var source = $"mockup\ndata:\n  plans:\n    - {{ name: Ship, name_2: two }}\nbody:\n  - p:\n      each: plans\n      text: \"{text}\"\n";

		MockupParserTests.Parse(source).Drawn[0].Text.Should().Be(drawn);
	}

	[VerifyTest]
	public void ADollarOutsideAnyRepeatIsDrawnAsWritten()
	{
		var svg = Stm.RenderSvg("mockup\nbody:\n  - p: Costs $40 or $$45\n");

		svg.Should().Contain(">Costs $40 or $45</text>");
	}

	[VerifyTest]
	[Row("mockup\ndata:\n  plans:\n    - { name: Ship, status: ok }\nbody:\n  - p: { each: plans, text: $nmae }\n", 6, 5, "UnknownField", "'$nmae' is not a field of the row. The row of 'plans' has name and status.")]
	[Row("mockup\nbody:\n  - p: Hello $name\n", 3, 5, "UnknownField", "'$name' is outside a repeat, so it has no row to read. Put it under an element with 'each', such as 'each: plans', or write '$$name' for a dollar sign and the word.")]
	[Row("mockup\nbody:\n  - p: { each: plans, text: x }\n", 3, 16, "UnknownSet", "'plans' is not a set, and the source has no 'data'. Write its rows under 'data', such as 'data:' with '  plans:' and '    - { name: Ship the editor }' under it.")]
	[Row("mockup\ndata:\n  plans: []\n  people: []\nbody:\n  - p: { each: plan, text: x }\n", 6, 16, "UnknownSet", "'plan' is not a set of 'data'. The sets are plans and people.")]
	[Row("mockup\ndata:\n  plans: []\nbody:\n  - ul:\n      - li#plan: { each: plans, text: x }\n", 6, 9, "InvalidElement", "The id 'plan' is on an element that a repeat draws for each row, and an id names one element. Write a class, such as 'li.plan'.")]
	[Row("mockup\ndata:\n  plans: []\nbody:\n  - div:\n      each: plans\n      children:\n        - p#name: x\n", 8, 11, "InvalidElement", "The id 'name' is on an element that a repeat draws for each row, and an id names one element. Write a class, such as 'p.name'.")]
	[Row("mockup\nbody:\n  - p: { if: late, text: x }\n", 3, 14, "UnknownField", "'if: late' reads a field of a row, and the element is under no repeat. Put it under an element with 'each', such as 'each: plans'.")]
	[Row("mockup\ndata:\n  plans:\n    - { name: Ship }\nbody:\n  - p: { each: plans, if: \"!late\", text: x }\n", 6, 27, "UnknownField", "'if: !late' names no field of the row. The row of 'plans' has name.")]
	[Row("mockup\nbody:\n  - p: { if: \"$late\", text: x }\n", 3, 14, "InvalidValue", "'if' names a field of the row, such as 'if: late', or the field with '!' before it to draw the element when the field has no value, as 'if: \"!late\"'.")]
	[Row("mockup\ndata:\n  people: many\nbody:\n  - p: x\n", 3, 11, "InvalidValue", "The set 'people' is a list of rows, such as '- { name: Ship the editor, status: ok }' under 'people:', one record, such as 'people: { name: Alex Morgan }', or a number of rows to make up, such as 'people: 5'.")]
	[Row("mockup\ndata:\n  people: 99999999999\nbody:\n  - p: x\n", 3, 11, "InvalidValue", "The set 'people' is 99999999999 rows to make up, and a mockup draws at most 5000 elements. Give it fewer rows.")]
	[Row("mockup\nbody:\n  - input: { value: $user.email }\n", 3, 5, "UnknownSet", "'$user.email' reads a field of the set 'user', and the source has no set of that name. The source has no set that is one record.")]
	[Row("mockup\ndata:\n  plans: [{ name: Ship }]\n  user: { name: Alex }\nbody:\n  - p: $plans.name\n", 6, 5, "UnknownField", "'$plans.name' reads a field of the set 'plans', which is a list of rows and not one record. Read a row's field under an element with 'each: plans', as '$name'. The sets that are one record are user.")]
	[Row("mockup\ndata:\n  people: 3\nbody:\n  - p: ${people.name}\n", 5, 5, "UnknownField", "'$people.name' reads a field of the set 'people', which is a number of rows to make up and not one record. Read a row's field under an element with 'each: people', as '$name'. The source has no set that is one record.")]
	[Row("mockup\ndata:\n  user: { name: Alex, email: a@example.com }\nbody:\n  - p: $user.phone\n", 5, 5, "UnknownField", "'$user.phone' is not a field of the set 'user'. Its fields are name and email.")]
	[Row("mockup\ndata:\n  user: { name: Alex }\nbody:\n  - p: { each: user, text: x }\n", 5, 16, "InvalidValue", "'user' is one record and not a list of rows, so 'each' has no rows to draw. Read its fields anywhere, such as '$user.name', or write it as a list of rows.")]
	[Row("mockup\nfill: sometimes\nbody:\n  - p: x\n", 2, 7, "InvalidValue", "'fill' is 'auto', which gives every input, select and textarea with no value a made-up value, or '{ seed: 2 }', which does the same with other values.")]
	[Row("mockup\nfill: { seed: 0 }\nbody:\n  - p: x\n", 2, 15, "InvalidValue", "A seed is a whole number from 1 to 1000000, such as 'fill: { seed: 2 }'.")]
	[Row("mockup\nfill: { seeds: 2 }\nbody:\n  - p: x\n", 2, 9, "UnknownKey", "'seeds' is not a key of 'fill'. Its one key is seed, as 'fill: { seed: 2 }'.")]
	[Row("mockup\ndata:\n  plans:\n    - [a, b]\nbody:\n  - p: x\n", 4, 7, "InvalidValue", "A row of the set 'plans' is a mapping of fields, such as '- { name: Ship the editor, status: ok }'.")]
	[Row("mockup\ndata:\n  plans:\n    - { name: [a] }\nbody:\n  - p: x\n", 4, 15, "InvalidValue", "A row's values are texts, and the field 'name' holds a list. Write it as a text, such as 'name: 12 of 14'.")]
	[Row("mockup\ndata:\n  plans:\n    - { due date: x }\nbody:\n  - p: x\n", 4, 9, "InvalidValue", "The field 'due date' cannot be read as $field. A field's name is letters, digits and '_', and starts with a letter or '_', such as 'due_date'.")]
	[Row("mockup\ndata: [a]\nbody:\n  - p: x\n", 2, 7, "InvalidValue", "'data' holds named sets, each a list of rows, such as 'data:' with '  plans:' and '    - { name: Ship the editor, status: ok }' under it.")]
	[Row("mockup\ndata:\n  plans:\n    - { name: Ship }\nbody:\n  - p: { each: plans, text: \"${name\" }\n", 6, 5, "InvalidValue", "The text '${name' has '${' with no field and '}' after it. Write ${field}, such as '${name}', or '$$' for a dollar sign.")]
	public void AProblemOfDataHasItsPlaceItsCodeAndWhatToWrite(string source, int line, int column, string code, string message)
	{
		Stm.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		var problem = diagnostics[0];
		(problem.Severity, problem.Code, problem.Line, problem.Column, problem.Message).Should().Be((DiagnosticSeverity.Error, code, line, column, message));
	}

	[VerifyTest]
	public void AFieldTheRowsLackIsOneProblemHoweverManyRowsDrawIt()
	{
		const string Source = "mockup\ndata:\n  plans:\n    - { name: a }\n    - { name: b }\n    - { name: c }\nbody:\n  - p: { each: plans, text: $title }\n";

		Stm.TryParse(Source, out _, out var diagnostics).Should().BeFalse();

		Single(diagnostics).Message.Should().Be("'$title' is not a field of the row. The row of 'plans' has name.");
	}

	[VerifyTest]
	public void ARepeatInsideARepeatReadsTheInnerRowFirstAndThenTheOuterOne()
	{
		const string Source = """
			mockup
			data:
			  teams:
			    - { name: Editor, lead: Ada }
			    - { name: Docs, lead: Grace }
			  people:
			    - { name: Lin }
			    - { name: Sam }
			body:
			  - ul:
			      - li:
			          each: teams
			          children:
			            - h3: $name
			            - ul:
			                - li: { each: people, text: $name with $lead }
			""";

		var teams = MockupParserTests.Parse(Source).Drawn[0].Children;

		teams.Select(team => team.Children[0].Text).Should().Equal(["Editor", "Docs"]);
		teams.SelectMany(team => team.Children[1].Children.Select(person => person.Text)).Should().Equal(["Lin with Ada", "Sam with Ada", "Lin with Grace", "Sam with Grace"]);
	}

	[VerifyTest]
	public void AnUnknownFieldInsideARepeatInsideARepeatListsTheFieldsOfBothRows()
	{
		const string Source = "mockup\ndata:\n  a:\n    - { x: 1 }\n  b:\n    - { y: 2, z: 3 }\nbody:\n  - div:\n      each: a\n      children:\n        - p: { each: b, text: $w }\n";

		Stm.TryParse(Source, out _, out var diagnostics).Should().BeFalse();

		diagnostics[0].Message.Should().Be("'$w' is not a field of the row. The row of 'b' has y and z, and the row of 'a' has x.");
	}

	[VerifyTest]
	public void ASetWithNoRowsDrawsNothing()
	{
		var document = MockupParserTests.Parse("mockup\ndata:\n  plans: []\n  none:\nbody:\n  - p: { each: plans, text: $name }\n  - p: { each: none, text: x }\n  - p: After\n");

		document.Drawn.Select(e => e.Text).Should().Equal(["After"]);
		document.Data.Select(set => (set.Name, set.Rows.Count)).Should().Equal([("plans", 0), ("none", 0)]);
	}

	[VerifyTest]
	public void IfDrawsAnElementOnlyWhenTheRowsFieldHasAValue()
	{
		const string Source = """
			mockup
			data:
			  plans:
			    - { name: a, late: yes }
			    - { name: b, late: false }
			    - { name: c, late: "" }
			    - { name: d, late: }
			    - { name: e, late: "0" }
			body:
			  - div:
			      each: plans
			      children:
			        - p: $name
			        - span: { if: late, text: Late }
			        - span: { if: "!late", text: On time }
			""";

		var plans = MockupParserTests.Parse(Source).Drawn;

		plans.Select(plan => string.Join(", ", plan.Children.Select(e => e.Text))).Should().Equal(["a, Late", "b, On time", "c, On time", "d, On time", "e, Late"]);
	}

	[VerifyTest]
	public void AFieldInAnAttributeIsReadForEachRow()
	{
		const string Source = """
			mockup
			data:
			  tasks:
			    - { title: Write, done: "true", width: 40px, icon: check, kind: checkbox, part: "0.5", span: "2", tip: Soon }
			    - { title: Ship, done: "false", width: 60px, icon: close, kind: radio, part: "1", span: "1", tip: Later }
			body:
			  - div:
			      each: tasks
			      children:
			        - input: { type: $kind, checked: $done }
			        - p: { text: $title, style: "width: $width" }
			        - icon: $icon
			        - progress: { value: $part }
			        - input: { placeholder: $tip, value: "$$${title}" }
			        - table:
			            - tr:
			                - td: { colspan: $span, text: x }
			""";

		var tasks = MockupParserTests.Parse(Source).Drawn;

		tasks.Select(task => (task.Children[0].Type, task.Children[0].Checked)).Should().Equal([("checkbox", true), ("radio", false)]);
		tasks.Select(task => task.Children[1].Style.Single().Value).Should().Equal(["40px", "60px"]);
		tasks.Select(task => task.Children[2].Name).Should().Equal(["check", "close"]);
		tasks.Select(task => task.Children[3].Filled).Should().Equal([0.5, 1]);
		tasks.Select(task => (task.Children[4].Placeholder, task.Children[4].Value)).Should().Equal([("Soon", "$Write"), ("Later", "$Ship")]);
		tasks.Select(task => task.Children[5].Children[0].Children[0].ColumnSpan).Should().Equal([2, 1]);
	}

	[VerifyTest]
	public void AnAttributesValueFromARowIsCheckedAsAWrittenOneIs()
	{
		const string Source = "mockup\ndata:\n  tasks:\n    - { kind: text }\n    - { kind: color }\nbody:\n  - input: { each: tasks, type: $kind }\n";

		Stm.TryParse(Source, out _, out var diagnostics).Should().BeFalse();

		var problem = Single(diagnostics);
		(problem.Code, problem.Line, problem.Column).Should().Be(("InvalidValue", 7, 33));
		problem.Message.Should().StartWith("'color' is not an input's type.");
	}

	[VerifyTest]
	public void ARunsTextReadsTheRow()
	{
		const string Source = "mockup\ndata:\n  plans:\n    - { name: Ship, due: Friday }\nbody:\n  - p:\n      each: plans\n      text:\n        - $name by\n        - strong: $due\n";

		var runs = NotNull(MockupParserTests.Parse(Source).Drawn[0].Runs);

		(runs[0].Text, runs[1].Element?.Text).Should().Be(("Ship by", "Friday"));
	}

	[VerifyTest]
	public void TheElementsOfEveryRepeatAreHeldToMaxElements()
	{
		const string Source = "mockup\ndata:\n  plans:\n    - { name: a }\n    - { name: b }\n    - { name: c }\nbody:\n  - ul:\n      - li: { each: plans, text: $name }\n";
		var limits = ResourceLimits.Default with { MaxElements = 3, RenderDeadline = null };

		var thrown = Throws<MermaidResourceLimitException>(() => Mockup.Default.Parse(Source, new ParseOptions { Limits = limits }));

		(thrown.LimitName, thrown.ObservedValue, thrown.LimitValue).Should().Be((nameof(ResourceLimits.MaxElements), 4L, 3L));
		Mockup.Default.Parse(Source, new ParseOptions { Limits = limits with { MaxElements = 4 } }).DiagramType.Should().Be("mockup");
	}

	[VerifyTest]
	public void AnIfThatLeavesADetailsWithoutItsSummaryIsAProblem()
	{
		const string Source = "mockup\ndata:\n  plans:\n    - { name: a, open: \"\" }\nbody:\n  - details:\n      each: plans\n      children:\n        - summary: { if: open, text: More }\n        - p: x\n";

		Stm.TryParse(Source, out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => (d.Code, d.Line)).Should().Equal([("InvalidElement", 6)]);
	}

	[VerifyTest]
	public void TheWriterWritesDataEachIfAndAFieldsAttributeBackAsWritten()
	{
		const string Source = """
			mockup
			data:
			  plans:
			    - { name: Ship the editor, status: ok, note: "a, b", w: 40px }
			    - name: Delete
			      status:
			      w: 50px
			  empty: []
			body:
			  - ul:
			      - li:
			          each: plans
			          if: "!status"
			          class: $status
			          style: "width: $w"
			          children:
			            - span: $name
			""";

		var written = Mockup.Default.Write(Mockup.Default.Parse(Source));

		LineAssert.Equal(
			written.Split('\n'),
			"mockup",
			"body:",
			"  - ul:",
			"      - li:",
			"          style: \"width: $w\"",
			"          class: $status",
			"          each: plans",
			"          if: \"!status\"",
			"          children:",
			"            - span: $name",
			"data:",
			"  plans:",
			"    - { name: Ship the editor, status: ok, note: \"a, b\", w: 40px }",
			"    - name: Delete",
			"      status:",
			"      w: 50px",
			"  empty: []",
			"");
		Mockup.Default.Write(Mockup.Default.Parse(written)).Should().Be(written);
	}
}
