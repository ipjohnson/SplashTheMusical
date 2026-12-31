using SplashTheMusical.Levels;

namespace SplashTheMusical.Tests.Levels;

public class LevelTests
{
	[VerifyTest]
	public void AFilterKeepsItsRowsInOrder()
	{
		var id = Field("id", LevelRowFlags.Required | LevelRowFlags.ReadOnly);
		var note = Field("note", LevelRowFlags.None);
		var secret = Field("secret", LevelRowFlags.Required | LevelRowFlags.WriteOnly);
		var level = new Level
		{
			Title = "Step",
			Rows = [id, note, secret],
			Filters =
			[
				new LevelFilter("required", row => (row.Flags & LevelRowFlags.Required) != 0),
				new LevelFilter("all", _ => true),
				new LevelFilter("request", row => (row.Flags & LevelRowFlags.ReadOnly) == 0),
				new LevelFilter("response", row => (row.Flags & LevelRowFlags.WriteOnly) == 0),
			],
			DefaultFilter = 1,
		};
		Names(level.RowsOf(0)).Should().Be("id secret");
		Names(level.RowsOf(level.DefaultFilter)).Should().Be("id note secret");
		Names(level.RowsOf(2)).Should().Be("note secret");
		Names(level.RowsOf(3)).Should().Be("id note");
	}

	[VerifyTest]
	public void ALevelWithoutFiltersShowsEveryRow()
	{
		var level = new Level { Title = "root", Rows = [Field("a", LevelRowFlags.None), Field("b", LevelRowFlags.None)] };
		Names(level.RowsOf(0)).Should().Be("a b");
		Names(level.RowsOf(5)).Should().Be("a b");
	}

	[VerifyTest]
	[Row(-1)]
	[Row(2)]
	public void AFilterIndexOutsideTheSwitchThrows(int filter)
	{
		var level = new Level
		{
			Title = "Step",
			Rows = [Field("a", LevelRowFlags.None)],
			Filters = [new LevelFilter("required", _ => false), new LevelFilter("all", _ => true)],
		};
		Throws<ArgumentOutOfRangeException>(() => level.RowsOf(filter));
	}

	[VerifyTest]
	public void TheCrumbIsTheTitleUnlessSet()
	{
		new Level { Title = "POST /plans/{id}/steps" }.CrumbText.Should().Be("POST /plans/{id}/steps");
		new Level { Title = "POST /plans/{id}/steps", Crumb = "POST" }.CrumbText.Should().Be("POST");
	}

	[VerifyTest]
	public void ARowIsALeafAChildOrAReference()
	{
		var leaf = new LevelRow { Name = "name" };
		var child = new LevelRow { Name = "items", Child = () => new Level { Title = "items" } };
		var reference = new LevelRow { Name = "plan", Reference = "Plan" };
		leaf.Kind.Should().Be(LevelRowKind.Leaf);
		child.Kind.Should().Be(LevelRowKind.Child);
		reference.Kind.Should().Be(LevelRowKind.Reference);
		leaf.ChildLevel().Should().BeNull();
		reference.ChildLevel().Should().BeNull();
	}

	[VerifyTest]
	public void ARowCannotBothDrillAndRefer()
	{
		Throws<InvalidOperationException>(() => new LevelRow { Name = "plan", Reference = "Plan", Child = () => new Level { Title = "plan" } });
		Throws<InvalidOperationException>(() => new LevelRow { Name = "plan", Child = () => new Level { Title = "plan" }, Reference = "Plan" });
	}

	[VerifyTest]
	public void TheKeyIsTheNameUnlessSet()
	{
		new LevelRow { Name = "{id}" }.TrailKey.Should().Be("{id}");
		new LevelRow { Name = "{id}", Key = "/{id}" }.TrailKey.Should().Be("/{id}");
	}

	[VerifyTest]
	public void AChildLevelIsBuiltOnItsFirstUseAndKept()
	{
		var builds = 0;
		var row = new LevelRow
		{
			Name = "items",
			Child = () =>
			{
				builds++;
				return new Level { Title = "items" };
			},
		};
		builds.Should().Be(0);
		var first = row.ChildLevel();
		var second = row.ChildLevel();
		builds.Should().Be(1);
		ReferenceEquals(first, second).Should().BeTrue();
	}

	[VerifyTest]
	public void ATreeBuildsADefinitionOnceAndOpensReferencesToIt()
	{
		var builds = 0;
		var tree = new LevelTree(new Level { Title = "root" });
		tree.Define("Plan", () =>
		{
			builds++;
			return new Level { Title = "Plan" };
		});
		builds.Should().Be(0);
		tree.Defines("Plan").Should().BeTrue();
		tree.Defines("Step").Should().BeFalse();
		var opened = tree.Open(new LevelRow { Name = "plan", Reference = "Plan" });
		var again = tree.Definition("Plan");
		builds.Should().Be(1);
		NotNull(opened);
		opened.Title.Should().Be("Plan");
		ReferenceEquals(opened, again).Should().BeTrue();
		tree.Definition("Step").Should().BeNull();
		tree.Open(new LevelRow { Name = "step", Reference = "Step" }).Should().BeNull();
		tree.Open(new LevelRow { Name = "name" }).Should().BeNull();
	}

	[VerifyTest]
	public void ATreeRefusesADefinitionTwice()
	{
		var tree = new LevelTree(new Level { Title = "root" });
		tree.Define("Plan", () => new Level { Title = "Plan" });
		Throws<ArgumentException>(() => tree.Define("Plan", () => new Level { Title = "Plan" }));
	}

	[VerifyTest]
	public void ACycleOfReferencesIsOneMoreLevelPerDrill()
	{
		var builds = 0;
		var tree = new LevelTree(new Level { Title = "Schemas", Rows = [new LevelRow { Name = "Step", Reference = "Step" }] });
		tree.Define("Step", () =>
		{
			builds++;
			return new Level { Title = "Step", Rows = [new LevelRow { Name = "id" }, new LevelRow { Name = "plan", Reference = "Plan" }] };
		});
		tree.Define("Plan", () =>
		{
			builds++;
			return new Level { Title = "Plan", Rows = [new LevelRow { Name = "step", Reference = "Step" }] };
		});
		var trail = LevelTrail.Top(tree);
		for (var i = 0; i < 40; i++)
		{
			var next = trail.Drill(trail.Level.Rows[trail.Level.Rows.Count - 1]);
			NotNull(next);
			trail = next;
		}
		trail.Depth.Should().Be(40);
		builds.Should().Be(2);
		trail.Level.Title.Should().Be("Plan");
		var crumbs = trail.Crumbs();
		crumbs[0].Should().Be("Schemas");
		crumbs[1].Should().Be("Step");
		crumbs[2].Should().Be("Plan");
		crumbs[3].Should().Be("Step");
		ReferenceEquals(trail.LevelAt(1), trail.LevelAt(3)).Should().BeTrue();
	}

	[VerifyTest]
	public void TheDefaultFrameIs640By360With8Rows()
	{
		(LevelFrame.Default.Width, LevelFrame.Default.Height, LevelFrame.Default.Rows).Should().Be((640, 360, 8));
	}

	internal static LevelRow Field(string name, LevelRowFlags flags) => new() { Name = name, Type = "string", Flags = flags };

	internal static string Names(IReadOnlyList<LevelRow> rows)
	{
		var names = new string[rows.Count];
		for (var i = 0; i < rows.Count; i++)
		{
			names[i] = rows[i].Name;
		}
		return string.Join(' ', names);
	}
}
