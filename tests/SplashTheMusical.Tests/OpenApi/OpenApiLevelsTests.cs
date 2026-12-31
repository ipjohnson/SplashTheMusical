using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Tests.OpenApi;

public class OpenApiLevelsTests
{
	[VerifyTest]
	public void ThePathsLevelListsTheFirstSegmentsAndMergesASegmentWithOneChildAndNoOperations()
	{
		var tree = Tree("plans.yaml");

		tree.Root.Title.Should().Be("Paths");
		tree.Root.Note.Should().Be("Plans API 1.4.0");
		Describe(tree.Root.Rows).Should().Equal([
			"/plans key /plans chips GET POST preview 2 operations · 4 below drills",
			"/teams/{id}/members key /teams/{id}/members pills {id} chips GET preview 1 operation drills"]);
		tree.Root.Rows.All(r => r.Continues).Should().BeTrue();
	}

	[VerifyTest]
	public void APathLevelListsTheSegmentsBelowItThenItsOperations()
	{
		var level = Focus("plans.yaml", "/plans");

		level.Title.Should().Be("/plans");
		Describe(level.Rows).Should().Equal([
			"{id} key /{id} pills {id} chips GET DELETE preview 2 operations · 2 below drills",
			"GET chips GET badges 200 type Plan[] preview List the plans drills",
			"POST chips POST badges 201 type Plan preview Start a plan drills"]);
		Focus("plans.yaml", "/plans/{id}").CrumbText.Should().Be("{id}");
		Focus("plans.yaml", "/plans/{id}").Title.Should().Be("/plans/{id}");
	}

	[VerifyTest]
	public void ADeprecatedOperationIsMarked() =>
		Focus("plans.yaml", "/plans/{id}").Rows.Single(r => r.Name == "DELETE").Flags.Should().Be(LevelRowFlags.Deprecated);

	[VerifyTest]
	public void TheOperationLevelListsParametersBodyAndResponsesAndFoldsErrorsOfOneSchema()
	{
		var level = Focus("plans.yaml", "/plans/{id}/steps > POST");

		level.Title.Should().Be("POST /plans/{id}/steps");
		level.CrumbText.Should().Be("POST");
		level.Note.Should().Be("Add a step");
		Describe(level.Rows).Should().Equal([
			"parameters chips id preview 1 path drills",
			"body type NewStep preview application/json required drills",
			"201 badges 201 type Step preview The step drills",
			"4xx badges 4xx type Problem preview 400 404 422, one schema drills",
			"500 badges 500 type Problem preview The server failed drills"]);
		level.Rows[3].Badges.Single().Tone.Should().Be(LevelTone.Amber);
	}

	[VerifyTest]
	public void AFoldedRowDrillsToItsCodes()
	{
		var level = Focus("plans.yaml", "/plans/{id}/steps > POST > 4xx");

		level.Title.Should().Be("4xx");
		Describe(level.Rows).Should().Equal([
			"400 badges 400 type Problem preview The request has a problem drills",
			"404 badges 404 type Problem preview The request has a problem drills",
			"422 badges 422 type Problem preview The request has a problem drills"]);
	}

	[VerifyTest]
	public void AResponseDrillsToItsMediaTypesWhichReferToTheirSchemas()
	{
		var trail = Trail("plans.yaml", "/plans/{id}/steps > POST > 201 > Step");

		string.Join(" › ", trail.Crumbs()).Should().Be("Paths › /plans › {id} › /steps › POST › 201 › Step");
		trail.Level.Title.Should().Be("Step");
		trail.Level.Note.Should().Be("One step of a plan");
		Describe(trail.Up(trail.Depth - 1).Level.Rows).Should().Equal(["application/json type Step refers to Step"]);
	}

	[VerifyTest]
	public void TheParametersOfThePathItemAndTheOperationAreListedTogether()
	{
		Describe(Focus("plans.yaml", "/plans > GET > parameters").Rows).Should().Equal([
			"limit badges query type integer",
			"status badges query type string"]);
		Describe(Focus("plans.yaml", "/plans/{id} > GET > parameters").Rows).Should().Equal(["id badges path type string required"]);
	}

	[VerifyTest]
	public void ABodyByReferenceDrillsToItsMediaTypes()
	{
		var level = Focus("plans.yaml", "/plans > POST > body");

		level.Title.Should().Be("Request body");
		Describe(level.Rows).Should().Equal(["application/json type NewPlan refers to NewPlan"]);
	}

	[VerifyTest]
	public void AnArrayOfASchemaRefersToTheSchemaAndAnInlineObjectDrillsToItsOwnLevel()
	{
		Describe(Focus("plans.yaml", "/plans > GET > 200").Rows).Should().Equal(["application/json type Plan[] refers to Plan"]);
		Describe(Focus("plans.yaml", "/teams/{id}/members > GET > 200").Rows).Should().Equal(["application/json type object drills"]);
		Focus("plans.yaml", "/teams/{id}/members > GET > 200 > application/json").Title.Should().Be("object");
	}

	[VerifyTest]
	public void AResponseWithNoContentIsALeaf() =>
		Describe(Focus("plans.yaml", "/plans/{id} > DELETE").Rows).Should().Equal([
			"parameters chips id preview 1 path drills",
			"204 badges 204 preview The plan is closed"]);

	[VerifyTest]
	public void TheJsonTwinGivesTheSameLevels()
	{
		var yaml = new List<string>();
		var json = new List<string>();
		Walk(LevelTrail.Top(Tree("plans.yaml")), 7, yaml);
		Walk(LevelTrail.Top(Tree("plans.json")), 7, json);

		json.Should().Equal(yaml);
		yaml.Count.Should().BeGreaterThan(30);
	}

	[VerifyTest]
	public void EveryTrailReadsBackFromItsFocus()
	{
		var problems = new List<string>();
		foreach (var name in (string[])["plans.yaml", "long-lists.yaml"])
		{
			CheckFocus(LevelTrail.Top(Tree(name)), 7, problems);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ErrorsOfEachClassFoldApartAndAResponseAloneDoesNotFold()
	{
		var level = Focus("long-lists.yaml", "/search > GET");

		Describe(level.Rows).Should().Equal([
			"parameters chips q page size sort order brand category minPrice maxPrice inStock X-Request-Id session preview 10 query, 1 header, 1 cookie drills",
			"200 badges 200 type Results preview The results drills",
			"4xx badges 4xx type Problem preview 400 401 403 404 409 422 429, one schema drills",
			"500 badges 500 preview The server failed",
			"5xx badges 5xx type Problem preview 502 503, one schema drills"]);
		level.Rows[4].Badges.Single().Tone.Should().Be(LevelTone.Red);
		Focus("long-lists.yaml", "/search > GET > parameters").Rows.Count.Should().Be(12);
	}

	[VerifyTest]
	public void TwoFoldsOfOneClassHaveKeysOfTheirSchemas()
	{
		const string Spec = """
			openapi: 3.1.0
			paths:
			  /plans:
			    get:
			      responses:
			        '400': { $ref: '#/components/responses/A' }
			        '404': { $ref: '#/components/responses/B' }
			        '409': { $ref: '#/components/responses/B' }
			        '422': { $ref: '#/components/responses/A' }
			components:
			  responses:
			    A:
			      description: A
			      content: { application/json: { schema: { $ref: '#/components/schemas/A' } } }
			    B:
			      description: B
			      content: { application/json: { schema: { $ref: '#/components/schemas/B' } } }
			  schemas:
			    A: { type: object }
			    B: { type: object }
			""";
		var tree = OpenApiLevels.Build((OpenApiDocument)Mermaid.Default.Parse(Spec));
		var level = LevelTrail.Resolve(tree, "/plans > GET", null).Level;

		level.Rows.Select(r => $"{r.Name} {r.TrailKey} {r.Preview}").Should().Equal(["4xx 4xx A 400 422, one schema", "4xx 4xx B 404 409, one schema"]);
		LevelTrail.Resolve(tree, "/plans > GET > 4xx B > 409 > B", null).Level.Title.Should().Be("B");
	}

	[VerifyTest]
	public void APathAtTheTopListsItsOperationsOnThePathsLevel()
	{
		var tree = OpenApiLevels.Build((OpenApiDocument)Mermaid.Default.Parse("openapi: 3.1.0\npaths:\n  /:\n    get:\n      summary: The index\n      responses: {}\n  /{tenant}/plans:\n    get: {}\n"));

		Describe(tree.Root.Rows).Should().Equal([
			"{tenant}/plans key /{tenant}/plans pills {tenant} chips GET preview 1 operation drills",
			"GET chips GET preview The index drills"]);
	}

	[VerifyTest]
	public void ASpecWithNoPathsHasAnEmptyPathsLevel() =>
		OpenApiLevels.Build((OpenApiDocument)Mermaid.Default.Parse("openapi: 3.1.0\n")).Root.Rows.Should().BeEmpty();

	private static LevelTree Tree(string name) => OpenApiLevels.Build((OpenApiDocument)Mermaid.Default.Parse(OpenApiCorpus.Source(name)));

	private static LevelTrail Trail(string name, string focus)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var trail = LevelTrail.Resolve(Tree(name), focus, diagnostics);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return trail;
	}

	private static Level Focus(string name, string focus) => Trail(name, focus).Level;

	internal static List<string> Describe(IReadOnlyList<LevelRow> rows) => [.. rows.Select(Describe)];

	private static string Describe(LevelRow row)
	{
		var parts = new List<string> { row.Name };
		if (row.Key is { } key)
		{
			parts.Add("key " + key);
		}

		if (row.Pills.Count > 0)
		{
			parts.Add("pills " + string.Join(' ', row.Pills));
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

		if ((row.Flags & LevelRowFlags.Required) != 0)
		{
			parts.Add("required");
		}

		parts.Add(row.Kind switch
		{
			LevelRowKind.Child => "drills",
			LevelRowKind.Reference => "refers to " + row.Reference,
			_ => "",
		});
		return string.Join(' ', parts).TrimEnd();
	}

	internal static void Walk(LevelTrail trail, int depth, List<string> lines)
	{
		lines.Add($"{string.Join(" › ", trail.Crumbs())}: {trail.Level.Title} | {trail.Level.Note} | {string.Join(" | ", Describe(trail.Level.Rows))}");
		if (depth == 0)
		{
			return;
		}

		foreach (var row in trail.Level.Rows)
		{
			if (row.Kind == LevelRowKind.Child && trail.Drill(row) is { } next)
			{
				Walk(next, depth - 1, lines);
			}
		}
	}

	internal static void CheckFocus(LevelTrail trail, int depth, List<string> problems)
	{
		var resolved = LevelTrail.Resolve(trail.Tree, trail.Focus(), null);
		if (!ReferenceEquals(resolved.Level, trail.Level))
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
