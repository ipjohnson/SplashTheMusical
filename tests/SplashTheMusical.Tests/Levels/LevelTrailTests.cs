using SplashTheMusical.Levels;

namespace SplashTheMusical.Tests.Levels;

public class LevelTrailTests
{
	[VerifyTest]
	[Row("/plans/{id}/steps > POST > 201 > Step")]
	[Row("/plans/{id}/steps>POST>201>Step")]
	[Row("  /plans/{id}/steps >  POST > 201 >   Step ")]
	[Row("/plans > /{id} > /steps > POST > 201 > Step")]
	[Row("/plans/{id} > /steps > POST > 201 > application/json")]
	public void AFocusResolvesToItsLevel(string focus)
	{
		var spec = new Spec();
		var diagnostics = new List<MermaidDiagnostic>();
		var trail = LevelTrail.Resolve(spec.Tree, focus, diagnostics);
		diagnostics.Should().BeEmpty();
		trail.Level.Title.Should().Be("Step");
		string.Join(" › ", trail.Crumbs()).Should().Be("Paths › /plans › {id} › /steps › POST › 201 › Step");
		trail.Depth.Should().Be(6);
		trail.RowAt(0).Name.Should().Be("/plans");
		trail.RowAt(5).Name.Should().Be("application/json");
	}

	[VerifyTest]
	public void ResolvingAFocusBuildsOnlyTheLevelsOnItsTrail()
	{
		var spec = new Spec();
		LevelTrail.Resolve(spec.Tree, "/plans/{id}/steps > POST", null);
		spec.Built.Should().Be("/plans {id} /steps POST");
	}

	[VerifyTest]
	public void TheFocusOfATrailJoinsTheKeysOfRowsThatContinue()
	{
		var spec = new Spec();
		var trail = LevelTrail.Resolve(spec.Tree, "/plans > /{id} > /steps > POST > 201 > Step", null);
		trail.Focus().Should().Be("/plans/{id}/steps > POST > 201 > application/json");
		trail.Up(3).Focus().Should().Be("/plans/{id}/steps");
		trail.Up(0).Focus().Should().Be("");
	}

	[VerifyTest]
	public void EveryTrailReadsBackFromItsFocus()
	{
		var spec = new Spec();
		var problems = new List<string>();
		Walk(LevelTrail.Top(spec.Tree), 7, problems);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void AKeyWithTheSeparatorIsEscaped()
	{
		var tree = new LevelTree(new Level
		{
			Title = "root",
			Rows =
			[
				new LevelRow { Name = "a>b", Child = () => new Level { Title = "a>b", Rows = [new LevelRow { Name = "c\\d", Child = () => new Level { Title = "c\\d" } }] } },
			],
		});
		var trail = LevelTrail.Top(tree).Drill(tree.Root.Rows[0])!.Drill(tree.Root.Rows[0].ChildLevel()!.Rows[0])!;
		trail.Focus().Should().Be("a\\>b > c\\\\d");
		var diagnostics = new List<MermaidDiagnostic>();
		var resolved = LevelTrail.Resolve(tree, trail.Focus(), diagnostics);
		diagnostics.Should().BeEmpty();
		ReferenceEquals(resolved.Level, trail.Level).Should().BeTrue();
	}

	[VerifyTest]
	public void TheLongestKeyASegmentBeginsWithIsTaken()
	{
		var tree = new LevelTree(new Level
		{
			Title = "Paths",
			Rows =
			[
				new LevelRow { Name = "/a", Continues = true, Child = () => new Level { Title = "/a", Rows = [new LevelRow { Name = "/b/c", Continues = true, Child = () => new Level { Title = "/a /b/c" } }] } },
				new LevelRow { Name = "/a/b", Continues = true, Child = () => new Level { Title = "/a/b", Rows = [new LevelRow { Name = "/c", Continues = true, Child = () => new Level { Title = "/a/b /c" } }] } },
			],
		});
		LevelTrail.Resolve(tree, "/a/b/c", null).Level.Title.Should().Be("/a/b /c");
	}

	[VerifyTest]
	[Row(null)]
	[Row("")]
	[Row("   ")]
	public void NoFocusIsTheTopLevel(string? focus)
	{
		var spec = new Spec();
		var diagnostics = new List<MermaidDiagnostic>();
		var trail = LevelTrail.Resolve(spec.Tree, focus, diagnostics);
		diagnostics.Should().BeEmpty();
		trail.Depth.Should().Be(0);
		ReferenceEquals(trail.Level, spec.Tree.Root).Should().BeTrue();
	}

	[VerifyTest]
	[Row("/plans/{id}/nope > POST", "Paths has no row '/plans/{id}/nope'.")]
	[Row("/plans/{id}/steps > PUT", "/steps has no row 'PUT'.")]
	[Row("/plans/{id}/steps > POST > 201 > Step > id", "The row 'id' of Step opens no level.")]
	[Row("/plans/{id}/steps > POST > 422 > Problem", "The row 'application/problem+json' of 422 refers to 'Problem', which is not defined.")]
	[Row("/plans/{id}/steps > > POST", "It has an empty segment after '/steps'.")]
	[Row("/plans/{id}/steps >", "It has an empty segment after '/steps'.")]
	[Row("/teamsx", "Paths has no row '/teamsx'.")]
	public void AnUnknownFocusWarnsAndGivesTheTopLevel(string focus, string why)
	{
		var spec = new Spec();
		var diagnostics = new List<MermaidDiagnostic>();
		var trail = LevelTrail.Resolve(spec.Tree, focus, diagnostics);
		trail.Depth.Should().Be(0);
		ReferenceEquals(trail.Level, spec.Tree.Root).Should().BeTrue();
		var warning = Single(diagnostics);
		warning.Severity.Should().Be(DiagnosticSeverity.Warning);
		warning.Message.Should().Be($"The focus '{focus}' names no level, so the top level is shown. {why}");
	}

	[VerifyTest]
	public void AKeyThatOnlyBeginsASegmentDoesNotNameARowThatDoesNotContinue()
	{
		var tree = new LevelTree(new Level
		{
			Title = "root",
			Rows = [new LevelRow { Name = "bin", Child = () => new Level { Title = "bin", Rows = [new LevelRow { Name = "ary", Child = () => new Level { Title = "ary" } }] } }],
		});
		var diagnostics = new List<MermaidDiagnostic>();
		LevelTrail.Resolve(tree, "binary", diagnostics).Depth.Should().Be(0);
		Single(diagnostics).Message.Should().Be("The focus 'binary' names no level, so the top level is shown. root has no row 'binary'.");
		LevelTrail.Resolve(tree, "bin > ary", null).Level.Title.Should().Be("ary");
	}

	[VerifyTest]
	public void AnUnknownFocusWithoutACollectionGivesTheTopLevel()
	{
		var spec = new Spec();
		LevelTrail.Resolve(spec.Tree, "/nowhere", null).Depth.Should().Be(0);
	}

	[VerifyTest]
	public void ADrillOnALeafOpensNothing()
	{
		var spec = new Spec();
		var trail = LevelTrail.Resolve(spec.Tree, "/plans/{id}/steps > POST > 201 > Step", null);
		trail.Drill(trail.Level.Rows[0]).Should().BeNull();
	}

	[VerifyTest]
	public void ADrillOnARowOfAnotherLevelThrows()
	{
		var spec = new Spec();
		var trail = LevelTrail.Top(spec.Tree);
		Throws<ArgumentException>(() => trail.Drill(new LevelRow { Name = "/plans" }));
	}

	[VerifyTest]
	public void UpCutsTheTrailBackToACrumb()
	{
		var spec = new Spec();
		var trail = LevelTrail.Resolve(spec.Tree, "/plans/{id}/steps > POST > 201 > Step", null);
		var up = trail.Up(4);
		up.Depth.Should().Be(4);
		up.Level.Title.Should().Be("POST /plans/{id}/steps");
		string.Join(" › ", up.Crumbs()).Should().Be("Paths › /plans › {id} › /steps › POST");
		ReferenceEquals(trail.Up(trail.Depth), trail).Should().BeTrue();
		ReferenceEquals(trail.Up(0).Level, spec.Tree.Root).Should().BeTrue();
		trail.Depth.Should().Be(6);
		Throws<ArgumentOutOfRangeException>(() => trail.Up(-1));
		Throws<ArgumentOutOfRangeException>(() => trail.Up(7));
	}

	[VerifyTest]
	public void AReferenceCycleCanBeNamedByAFocus()
	{
		var spec = new Spec();
		var trail = LevelTrail.Resolve(spec.Tree, "/plans/{id}/steps > POST > 201 > Step > Plan > Step > plan", null);
		trail.Level.Title.Should().Be("Plan");
		string.Join(" › ", trail.Crumbs()).Should().Be("Paths › /plans › {id} › /steps › POST › 201 › Step › Plan › Step › Plan");
	}

	[VerifyTest]
	public void DepthOfGivesTheDeepestLevelOnTheTrailThatARowsDefinitionIs()
	{
		var spec = new Spec();
		var plan = LevelTrail.Resolve(spec.Tree, "/plans/{id}/steps > POST > 201 > Step > plan", null);
		var step = plan.Up(6);
		var again = LevelTrail.Resolve(spec.Tree, "/plans/{id}/steps > POST > 201 > Step > plan > steps > plan", null);

		plan.DepthOf(plan.Level.Rows[0]).Should().Be(6);
		step.DepthOf(step.Level.Rows[1]).Should().Be(-1);
		step.DepthOf(step.Level.Rows[0]).Should().Be(-1);
		again.DepthOf(again.Level.Rows[0]).Should().Be(8);
		LevelTrail.Top(spec.Tree).DepthOf(spec.Tree.Root.Rows[0]).Should().Be(-1);
	}

	[VerifyTest]
	public void DepthOfARowThatRefersToTheLevelShownIsTheTrailsDepth()
	{
		var tree = new LevelTree(new Level { Title = "root", Rows = [new LevelRow { Name = "node", Reference = "Node" }] });
		tree.Define("Node", () => new Level { Title = "Node", Rows = [new LevelRow { Name = "children", Reference = "Node" }] });
		var node = NotNull(LevelTrail.Top(tree).Drill(tree.Root.Rows[0]));

		node.DepthOf(node.Level.Rows[0]).Should().Be(node.Depth);
	}

	private static void Walk(LevelTrail trail, int depth, List<string> problems)
	{
		var resolved = LevelTrail.Resolve(trail.Tree, trail.Focus(), null);
		if (resolved.Depth != trail.Depth || !ReferenceEquals(resolved.Level, trail.Level))
		{
			problems.Add($"'{trail.Focus()}' resolves to {string.Join(" › ", resolved.Crumbs())}, not {string.Join(" › ", trail.Crumbs())}");
		}
		if (depth == 0)
		{
			return;
		}
		for (var i = 0; i < trail.Level.Rows.Count; i++)
		{
			var next = trail.Drill(trail.Level.Rows[i]);
			if (next is not null)
			{
				Walk(next, depth - 1, problems);
			}
		}
	}

	// A tree in the shape the OpenAPI mapping gives: path levels whose rows continue one another, operations, responses
	// and schemas that refer to one another.
	private sealed class Spec
	{
		private readonly List<string> _built = [];

		public Spec()
		{
			Tree = new LevelTree(new Level
			{
				Title = "Paths",
				Rows =
				[
					new LevelRow { Name = "/plans", Continues = true, Chips = [new LevelMark("GET", LevelTone.Blue)], Preview = "1 operation · 3 below", Child = () => Build("/plans", Plans) },
					new LevelRow { Name = "/teams/{id}/members", Pills = ["{id}"], Continues = true, Child = () => Build("/teams/{id}/members", Members) },
				],
			});
			Tree.Define("Step", () => Build("Step", () => new Level
			{
				Title = "Step",
				Rows =
				[
					new LevelRow { Name = "id", Type = "string", Flags = LevelRowFlags.Required | LevelRowFlags.ReadOnly },
					new LevelRow { Name = "plan", Type = "Plan", Reference = "Plan", Flags = LevelRowFlags.Nullable },
				],
			}));
			Tree.Define("Plan", () => Build("Plan", () => new Level
			{
				Title = "Plan",
				Rows = [new LevelRow { Name = "steps", Type = "Step[]", Reference = "Step" }],
			}));
		}

		public LevelTree Tree { get; }

		public string Built => string.Join(' ', _built);

		private Level Build(string name, Func<Level> build)
		{
			_built.Add(name);
			return build();
		}

		private Level Plans() => new()
		{
			Title = "/plans",
			Rows =
			[
				new LevelRow { Name = "{id}", Key = "/{id}", Pills = ["{id}"], Continues = true, Child = () => Build("{id}", PlanId) },
				Operation("GET", LevelTone.Blue, "/plans"),
			],
		};

		private Level PlanId() => new()
		{
			Title = "{id}",
			Rows = [new LevelRow { Name = "/steps", Continues = true, Child = () => Build("/steps", Steps) }],
		};

		private Level Steps() => new()
		{
			Title = "/steps",
			Rows = [Operation("GET", LevelTone.Blue, "/plans/{id}/steps"), Operation("POST", LevelTone.Green, "/plans/{id}/steps")],
		};

		private Level Members() => new()
		{
			Title = "/teams/{id}/members",
			Rows = [Operation("GET", LevelTone.Blue, "/teams/{id}/members")],
		};

		private LevelRow Operation(string method, LevelTone tone, string path) => new()
		{
			Name = method,
			Chips = [new LevelMark(method, tone)],
			Preview = "Add a step",
			Child = () => Build(method, () => new Level
			{
				Title = $"{method} {path}",
				Crumb = method,
				Rows =
				[
					new LevelRow { Name = "201", Badges = [new LevelMark("201", LevelTone.Green)], Type = "Step", Child = () => Response("201", "application/json", "Step") },
					new LevelRow { Name = "422", Badges = [new LevelMark("422", LevelTone.Amber)], Type = "Problem", Child = () => Response("422", "application/problem+json", "Problem") },
				],
			}),
		};

		private static Level Response(string status, string mediaType, string schema) => new()
		{
			Title = status,
			Rows = [new LevelRow { Name = mediaType, Type = schema, Reference = schema }],
		};
	}
}
