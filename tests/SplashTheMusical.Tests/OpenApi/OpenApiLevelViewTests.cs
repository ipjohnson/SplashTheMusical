using SplashTheMusical.Diagrams.OpenApi;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Tests.OpenApi;

/// <summary><see cref="Mermaid.Level"/>, <see cref="RenderOptions.LevelPage"/> and <see cref="RenderOptions.LevelFilter"/> over the OpenAPI corpus.</summary>
public class OpenApiLevelViewTests
{
	private const string Schema = "/steps/{id} > PATCH > 200 > application/json";

	private static MermaidDocument Spec(string name) => Mermaid.Default.Parse(OpenApiCorpus.Source(name));

	[VerifyTest]
	public void TheTopLevelGivesItsRowsWithTheFocusEachOpens()
	{
		var level = NotNull(Mermaid.Default.Level(Spec("plans.yaml"), new RenderOptions { SvgId = "spec" }));

		level.SvgId.Should().Be("spec");
		level.Focus.Should().Be("");
		level.Crumbs.Should().HaveCount(1);
		level.Crumbs[0].Should().Be(new DiagramCrumb("Paths", "", 0));
		level.Rows[0].Should().Be(new DiagramLevelRow("/plans", "/plans"));
		level.Filters.Should().BeEmpty();
		level.Filter.Should().Be(-1);
		(level.Page, level.Pages, level.RowsPerPage).Should().Be((0, 1, 8));
		(level.Width, level.Height, level.BarHeight).Should().Be((640.0, 360.0, LevelRenderer.CrumbHeight));
	}

	[VerifyTest]
	public void ADiagramOfAnotherTypeHasNoLevel() => Mermaid.Default.Level(Mermaid.Default.Parse("flowchart LR\n  a --> b\n")).Should().BeNull();

	[VerifyTest]
	public void AFocusGivesItsCrumbsEachWithItsTrail()
	{
		var level = NotNull(Mermaid.Default.Level(Spec("cells.yaml"), new RenderOptions { Focus = Schema }));

		level.Focus.Should().Be(Schema);
		VerifyEquivalent(Crumbs(level), new[] { "", "/steps/{id}", "/steps/{id} > PATCH", "/steps/{id} > PATCH > 200", Schema });
		VerifyEquivalent(FilterNames(level), new[] { "required", "all", "request", "response" });
		level.Filter.Should().Be(1);
		level.Filters[1].Rows.Should().HaveCount(level.Rows.Count);
		level.Filters[0].Rows.Count.Should().BeLessThan(level.Rows.Count);
	}

	[VerifyTest]
	public void ThePageAndFilterOfTheOptionsAreDrawnAndGiven()
	{
		var document = Spec("cells.yaml");
		var options = new RenderOptions { Focus = Schema, LevelFilter = "request", LevelPage = 1 };

		var level = NotNull(Mermaid.Default.Level(document, options));
		var svg = Mermaid.Default.RenderSvg(document, options);

		level.Filter.Should().Be(2);
		level.Page.Should().Be(1);
		svg.Should().Contain("stm-level-filter stm-level-filter-on\" id=\"mermaid-filter-2\"");
		svg.Should().Contain($"9–{level.Filters[2].Rows.Count} of {level.Filters[2].Rows.Count}");
	}

	[VerifyTest]
	[Row(99, 2, "17–19 of 19")]
	[Row(-4, 0, "1–8 of 19")]
	[Row(1, 1, "9–16 of 19")]
	public void APageOutsideTheRowsDrawsTheNearestEnd(int asked, int drawn, string label)
	{
		var document = Spec("long-lists.yaml");
		var options = new RenderOptions { LevelPage = asked };

		NotNull(Mermaid.Default.Level(document, options)).Page.Should().Be(drawn);
		Mermaid.Default.RenderSvg(document, options).Should().Contain(label);
	}

	[VerifyTest]
	[Row(Schema, "required1", "The switch of Step has no filter 'required1', so the filter it shows first is drawn.")]
	[Row("", "all", "Paths has no switch, so the filter it shows first is drawn.")]
	public void AFilterTheLevelHasNotIsAWarning(string focus, string filter, string warning)
	{
		var document = Spec("cells.yaml");
		var drawn = new List<MermaidDiagnostic>();
		var given = new List<MermaidDiagnostic>();

		var svg = Mermaid.Default.RenderSvg(document, new RenderOptions { Focus = focus, LevelFilter = filter, Diagnostics = drawn });
		var level = NotNull(Mermaid.Default.Level(document, new RenderOptions { Focus = focus, LevelFilter = filter, Diagnostics = given }));

		svg.Should().Be(Mermaid.Default.RenderSvg(document, new RenderOptions { Focus = focus }));
		Single(drawn).Message.Should().Be(warning);
		Single(given).Message.Should().Be(warning);
		level.Filter.Should().Be(focus.Length == 0 ? -1 : 1);
	}

	[VerifyTest]
	public void AnEmptyFocusDrawsTheTopLevelOverTheFocusOfTheConfig()
	{
		var source = "---\nconfig:\n  openapi:\n    focus: /plans\n---\n" + OpenApiCorpus.Source("plans.yaml");
		var document = Mermaid.Default.Parse(source);

		NotNull(Mermaid.Default.Level(document)).Focus.Should().Be("/plans");
		NotNull(Mermaid.Default.Level(document, new RenderOptions { Focus = "" })).Focus.Should().Be("");
	}

	[VerifyTest]
	public void ACrumbGivesThePageThatHoldsTheRowTheTrailWentThrough()
	{
		var document = Spec("long-lists.yaml");
		var top = NotNull(Mermaid.Default.Level(document, new RenderOptions { LevelPage = 1 }));
		var row = NotNull(top.Rows[9].Focus);

		var below = NotNull(Mermaid.Default.Level(document, new RenderOptions { Focus = row }));

		below.Crumbs[0].Should().Be(new DiagramCrumb("Paths", "", 1));
		below.Crumbs[1].Focus.Should().Be(row);
	}

	[VerifyTest]
	public void ARowThatRefersToALevelAboveGivesItsCrumbsFocus()
	{
		var document = Spec("cycle.yaml");
		var options = new RenderOptions { Focus = "/plans/{id} > GET > 200 > Plan > steps" };

		var level = NotNull(Mermaid.Default.Level(document, options));
		var svg = Mermaid.Default.RenderSvg(document, options);

		level.Crumbs[4].Text.Should().Be("Plan");
		level.Rows[2].Should().Be(new DiagramLevelRow("plan", level.Crumbs[4].Focus));
		level.Rows[3].Should().Be(new DiagramLevelRow("next", null));
		level.Rows[0].Focus.Should().BeNull();
		svg.Should().Contain("class=\"stm-level-row stm-level-opens stm-level-up\" id=\"mermaid-row-2\"");
		svg.Should().Contain("class=\"stm-level-row\" id=\"mermaid-row-3\"");
		svg.Should().Contain("stm-level-up-mark");
	}

	[VerifyTest]
	public void ARowThatRefersToTheLevelShownOpensNone()
	{
		var level = NotNull(Mermaid.Default.Level(Spec("cycle.yaml"), new RenderOptions { Focus = "/plans/{id} > GET > 200 > Plan > team" }));

		level.Rows[1].Should().Be(new DiagramLevelRow("parent", null));
	}

	[VerifyTest]
	public void TheFocusThroughARowIsTheFocusOfTheTrailItOpens()
	{
		var problems = new List<string>();
		foreach (var name in OpenApiCorpus.Cases())
		{
			var tree = OpenApiLevels.Build((OpenApiDocument)Spec(name));
			Walk(LevelTrail.Top(tree), 5, problems);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	private static void Walk(LevelTrail trail, int depth, List<string> problems)
	{
		foreach (var row in trail.Level.Rows)
		{
			var next = trail.Drill(row);
			if (trail.Tree.Opens(row) != next is not null)
			{
				problems.Add($"{trail.Focus()}: Opens says {trail.Tree.Opens(row)} of the row '{row.Name}'");
			}

			if (next is null)
			{
				continue;
			}

			if (trail.FocusThrough(row) != next.Focus())
			{
				problems.Add($"{trail.FocusThrough(row)} is not {next.Focus()}");
			}

			if (depth > 0)
			{
				Walk(next, depth - 1, problems);
			}
		}
	}

	private static List<string> Crumbs(DiagramLevel level)
	{
		var focuses = new List<string>();
		foreach (var crumb in level.Crumbs)
		{
			focuses.Add(crumb.Focus);
		}

		return focuses;
	}

	private static List<string> FilterNames(DiagramLevel level)
	{
		var names = new List<string>();
		foreach (var filter in level.Filters)
		{
			names.Add(filter.Name);
		}

		return names;
	}
}
