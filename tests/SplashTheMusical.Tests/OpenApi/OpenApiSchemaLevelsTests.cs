using CsCheck;
using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.OpenApi;

public class OpenApiSchemaLevelsTests
{
	private const string Step = "/steps/{id} > GET > 200 > Step";

	private static readonly FontTableTextMeasurer Measurer = new();

	[VerifyTest]
	public void ASchemaLevelHasARowForEachFieldWithItsCells()
	{
		var level = Focus("cells.yaml", Step);

		level.Title.Should().Be("Step");
		level.Note.Should().Be("One step of a plan, with a field of each kind");
		Describe(level.Rows).Should().Equal([
			"id type string <uuid> preview Set by the server required readOnly",
			"title type string preview What the step does required",
			"state chips planned ready running blocked done type State required refers to State",
			"priority chips 1 2 3 4 5 6 7 8 9 10 11 12 13 type integer",
			"owner type User preview Who runs the step nullable refers to User",
			"secret type string preview A token the server keeps writeOnly",
			"legacyId type integer preview The id of version 1 deprecated",
			"due type string <date-time> nullable",
			"tags type string[]",
			"checks type object[] preview The checks the step must pass drills",
			"meta type object preview Free notes on the step drills"]);
	}

	[VerifyTest]
	public void TheSwitchShowsTheRequiredFieldsAllFieldsAndTheFieldsOfARequestAndAResponse()
	{
		var level = Focus("cells.yaml", Step);

		level.Filters.Select(f => f.Name).Should().Equal(["required", "all", "request", "response"]);
		level.DefaultFilter.Should().Be(1);
		level.RowsOf(0).Select(r => r.Name).Should().Equal(["id", "title", "state"]);
		level.RowsOf(1).Should().HaveCount(11);
		level.RowsOf(2).Select(r => r.Name).Should().NotContain("id");
		level.RowsOf(2).Should().HaveCount(10);
		level.RowsOf(3).Select(r => r.Name).Should().NotContain("secret");
		level.RowsOf(3).Should().HaveCount(10);
	}

	[VerifyTest]
	public void AnEnumSchemaListsItsValuesAndAPrimitiveItsType()
	{
		Describe(Focus("cells.yaml", Step + " > state").Rows).Should().Equal(["planned", "ready", "running", "blocked", "done"]);
		Focus("cells.yaml", Step + " > state").Filters.Should().BeEmpty();
		var tree = Tree("openapi: 3.1.0\ncomponents:\n  schemas:\n    Id:\n      type: string\n      format: uuid\n");

		Describe(NotNull(tree.Definition("Id")).Rows).Should().Equal(["value type string <uuid>"]);
	}

	[VerifyTest]
	public void AnInlineObjectDrillsToALevelOfItsFieldsAndAnArrayOfThemToTheItems()
	{
		var checks = Focus("cells.yaml", Step + " > checks");
		var meta = Focus("cells.yaml", Step + " > meta");

		checks.Title.Should().Be("Step.checks");
		checks.CrumbText.Should().Be("checks");
		Describe(checks.Rows).Should().Equal(["name type string required", "passed type boolean"]);
		meta.Title.Should().Be("Step.meta");
		Describe(meta.Rows).Should().Equal(["source type string", "additionalProperties type string"]);
	}

	[VerifyTest]
	public void ANamedArraySchemaListsItsItems()
	{
		var tree = Tree("openapi: 3.1.0\ncomponents:\n  schemas:\n    Plans:\n      type: array\n      items:\n        $ref: '#/components/schemas/Plan'\n    Plan:\n      type: object\n");
		var plans = NotNull(tree.Definition("Plans"));

		Describe(plans.Rows).Should().Equal(["items type Plan refers to Plan"]);
		plans.Filters.Should().BeEmpty();
	}

	[VerifyTest]
	[Row("cells.yaml", Step, "owner", "User")]
	[Row("cells.yaml", Step, "due", "string <date-time>")]
	[Row("composition.yaml", "/shapes > GET > 200 > Shape > Circle > ShapeBase", "label", "string")]
	[Row("cycle.yaml", "/plans/{id} > GET > 200 > Plan > steps", "next", "Step")]
	public void EachWayOfWritingNullableIsMarked(string name, string focus, string field, string type)
	{
		var row = Focus(name, focus).Rows.Single(r => r.Name == field);

		(row.Flags & LevelRowFlags.Nullable).Should().Be(LevelRowFlags.Nullable);
		row.Type.Should().Be(type);
	}

	[VerifyTest]
	public void OneOfRowsReadOrWithTheValueTheDiscriminatorSelectsEachBy()
	{
		var level = Focus("composition.yaml", "/shapes > GET > 200 > Shape");

		Describe(level.Rows).Should().Equal([
			"or key Circle badges kind: circle type Circle refers to Circle",
			"or key Square badges kind: square type Square refers to Square",
			"or key Polygon badges kind: Polygon type Polygon refers to Polygon"]);
		level.Rows[0].Badges.Single().Tone.Should().Be(LevelTone.Teal);
		level.Filters.Should().BeEmpty();
	}

	[VerifyTest]
	public void AllOfReadsAndForAReferenceAndAddsTheFieldsOfAnInlineMember()
	{
		var level = Focus("composition.yaml", "/shapes > GET > 200 > Shape > Circle");

		Describe(level.Rows).Should().Equal([
			"and key ShapeBase type ShapeBase refers to ShapeBase",
			"radius type number required",
			"centre type Point refers to Point"]);
		level.RowsOf(0).Select(r => r.Name).Should().Equal(["and", "radius"]);
	}

	[VerifyTest]
	public void TheFieldADiscriminatorNamesIsMarked() =>
		Describe(Focus("composition.yaml", "/shapes > GET > 200 > Shape > Circle > ShapeBase").Rows).Should().Equal([
			"kind badges discriminator type string required",
			"id type string required readOnly",
			"label type string nullable"]);

	[VerifyTest]
	public void AnyOfReadsAndOrAndAnInlineMemberDrillsByItsPlace()
	{
		var level = Focus("composition.yaml", "/shapes > POST > body > NewShape");
		var style = Focus("composition.yaml", "/shapes > POST > body > NewShape > and/or 3");

		Describe(level.Rows).Should().Equal([
			"and/or key Circle type Circle refers to Circle",
			"and/or key Square type Square refers to Square",
			"and/or key and/or 3 type object preview A style for the shape drills",
			"name type string"]);
		style.CrumbText.Should().Be("and/or 3");
		Describe(style.Rows).Should().Equal(["fill type string", "stroke type string"]);
	}

	[VerifyTest]
	public void ACycleOfReferencesIsOneMoreLevelOfTheSameDefinition()
	{
		var trail = Trail("cycle.yaml", "/plans/{id} > GET > 200 > Plan > steps > plan > steps > next > next");

		string.Join(" › ", trail.Crumbs()).Should().Be("Paths › /plans/{id} › GET › 200 › Plan › Step › Plan › Step › Step › Step");
		ReferenceEquals(trail.LevelAt(6), trail.LevelAt(4)).Should().BeTrue();
		ReferenceEquals(trail.Level, trail.LevelAt(5)).Should().BeTrue();
		Focus("plans.yaml", "/plans/{id}/steps > POST > 201 > Step > plan").Title.Should().Be("Plan");
	}

	[VerifyTest]
	public void EveryTrailOfTheSchemaCasesReadsBackFromItsFocus()
	{
		var problems = new List<string>();
		foreach (var name in (string[])["cells.yaml", "composition.yaml", "cycle.yaml"])
		{
			CheckFocus(LevelTrail.Top(Tree(OpenApiCorpus.Source(name))), 8, problems);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[AllowNoChecks]
	public void EveryLevelOfARandomSpecDrawsInItsFrame() =>
		OpenApiGenerator.Document.Sample(
			document =>
			{
				var tree = OpenApiLevels.Build(document);
				Draw(LevelTrail.Top(tree), 5);
			},
			iter: 200);

	private static void Draw(LevelTrail trail, int depth)
	{
		for (var filter = 0; filter < Math.Max(trail.Level.Filters.Count, 1); filter++)
		{
			var shown = filter;
			SvgDocuments.Write(svg =>
			{
				svg.StartElement("svg");
				LevelRenderer.Render(svg, trail, LevelFrame.Default, LevelStyle.Default, Measurer, "d", filter: shown);
				svg.EndElement();
			});
		}

		if (depth == 0)
		{
			return;
		}

		foreach (var row in trail.Level.Rows)
		{
			if (trail.Drill(row) is { } next)
			{
				Draw(next, depth - 1);
			}
		}
	}

	private static LevelTree Tree(string source) => OpenApiLevels.Build((OpenApiDocument)Mermaid.Default.Parse(source));

	private static LevelTrail Trail(string name, string focus)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var trail = LevelTrail.Resolve(Tree(OpenApiCorpus.Source(name)), focus, diagnostics);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return trail;
	}

	private static Level Focus(string name, string focus) => Trail(name, focus).Level;

	private static List<string> Describe(IReadOnlyList<LevelRow> rows) => [.. rows.Select(Describe)];

	private static string Describe(LevelRow row)
	{
		var parts = new List<string> { row.Name };
		if (row.Key is { } key)
		{
			parts.Add("key " + key);
		}

		if (row.Chips.Count > 0)
		{
			parts.Add("chips " + string.Join(' ', row.Chips.Select(c => c.Text)));
		}

		if (row.Badges.Count > 0)
		{
			parts.Add("badges " + string.Join(' ', row.Badges.Select(b => b.Text)));
		}

		if (row.Type is { } type)
		{
			parts.Add("type " + type);
		}

		if (row.Preview is { } preview)
		{
			parts.Add("preview " + preview);
		}

		foreach (var (flag, word) in (ReadOnlySpan<(LevelRowFlags, string)>)[(LevelRowFlags.Required, "required"), (LevelRowFlags.ReadOnly, "readOnly"), (LevelRowFlags.WriteOnly, "writeOnly"), (LevelRowFlags.Nullable, "nullable"), (LevelRowFlags.Deprecated, "deprecated")])
		{
			if ((row.Flags & flag) != 0)
			{
				parts.Add(word);
			}
		}

		parts.Add(row.Kind switch
		{
			LevelRowKind.Child => "drills",
			LevelRowKind.Reference => "refers to " + row.Reference,
			_ => "",
		});
		return string.Join(' ', parts).TrimEnd();
	}

	private static void CheckFocus(LevelTrail trail, int depth, List<string> problems)
	{
		var resolved = LevelTrail.Resolve(trail.Tree, trail.Focus(), null);
		if (!ReferenceEquals(resolved.Level, trail.Level) || resolved.Depth != trail.Depth)
		{
			problems.Add($"'{trail.Focus()}' resolves to {string.Join(" › ", resolved.Crumbs())}, not {string.Join(" › ", trail.Crumbs())}");
		}

		if (depth == 0)
		{
			return;
		}

		foreach (var row in trail.Level.Rows)
		{
			if (trail.Drill(row) is { } next)
			{
				CheckFocus(next, depth - 1, problems);
			}
		}
	}
}
