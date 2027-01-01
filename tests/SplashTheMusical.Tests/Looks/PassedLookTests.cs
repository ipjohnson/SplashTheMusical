using System.Collections.Concurrent;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Looks;

// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class PassedLookTests
{
	private const string Flowchart = "flowchart TD\n  A[Start] --> B[Done]\n  B --> C[Ship]\n  class A done\n  class C active\n";

	private const string Sequence = "sequenceDiagram\n  Alice->>Bob: Hello\n  Note over Bob: Thinks\n";

	private const string AcmeNode = "#fff7ed";

	private static readonly string[] Sources = [Flowchart, Sequence];

	private static readonly RenderOptions[] Outputs = [new(), new() { Output = SvgOutput.Attributes }];

	/// <summary>A look of a design no <see cref="Mermaid"/> knows, with a shadow and a sheen.</summary>
	private static LookDesign Acme(string name = "acme") => StmLook.Lift.Design with
	{
		Name = name,
		Palette = StmLook.Lift.Design.Palette with { Node = new LookPaint(AcmeNode, "#fdba74"), Line = "#9a3412" },
		Shadow = new LookShadow(0, 4, 10, "#7c2d12", 0.18) { ActiveColor = "#f97316" },
		Sheen = new LookSheen(0.7, 0),
	};

	[VerifyTest]
	public void ALookPassedOnTheRenderDrawsAsTheSameLookGivenAndNamed()
	{
		foreach (var look in new IDiagramLook[] { TestLook.Instance, Acme().ToLook() })
		{
			var named = new Mermaid(looks: [look]);
			var passed = new Mermaid();
			foreach (var source in Sources)
			{
				foreach (var output in Outputs)
				{
					var expected = named.RenderSvg(source, output with { Look = look.Name });
					var svg = SvgDocuments.Checked(passed.RenderSvg(source, output with { DiagramLook = look }));
					svg.Should().Be(expected, $"{look.Name} {output.Output} {source}");
					svg.Should().NotBe(Mermaid.Default.RenderSvg(source, output), $"{look.Name} {output.Output} {source}");
				}
			}
		}
	}

	[VerifyTest]
	public void APassedDesignDrawsItsColoursShadowAndSheen()
	{
		var svg = SvgDocuments.Checked(new Mermaid().RenderSvg(Flowchart, new RenderOptions { DiagramLook = Acme().ToLook(), Output = SvgOutput.Attributes }));
		var named = new Mermaid(looks: [Acme().ToLook()]).RenderSvg(Flowchart, new RenderOptions { Look = "acme", Output = SvgOutput.Attributes });

		svg.Should().Contain(AcmeNode);
		svg.Should().Contain("#7c2d12");
		svg.Should().Contain("linearGradient");
		svg.Should().Be(named);
	}

	[VerifyTest]
	public void TheInstancesDiagramLookDrawsAsTheNamedLook()
	{
		var look = Acme().ToLook();
		var given = new Mermaid(new MermaidOptions { DiagramLook = look });
		var named = new Mermaid(new MermaidOptions { Look = look.Name }, looks: [look]);

		given.RenderSvg(Flowchart).Should().Be(named.RenderSvg(Flowchart));
		given.RenderSvg(Flowchart, new RenderOptions { Look = "calm" }).Should().Be(named.RenderSvg(Flowchart, new RenderOptions { Look = "calm" }));
		given.RenderSvg(Flowchart, new RenderOptions { DiagramLook = MermaidJsLook.Default }).Should().Be(Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Look = "mermaid" }));
		given.PassedLooks.Count.Should().Be(0);
	}

	[VerifyTest]
	public void ARendersLookWinsOverTheInstances()
	{
		var mermaid = new Mermaid(new MermaidOptions { Look = "calm" });

		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = StmLook.Neon }).Should().Be(Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Look = "neon" }));
		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = TestLook.Instance }).Should().Be(new Mermaid(looks: [TestLook.Instance]).RenderSvg(Flowchart, new RenderOptions { Look = TestLook.LookName }));
	}

	[VerifyTest]
	public void EqualDesignsShareOneEntry()
	{
		var styles = new MermaidStyleCache();
		var mermaid = new Mermaid(styleCache: styles);
		var first = mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = Acme().ToLook() });
		var stylesAfterFirst = styles.Count;
		var second = mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = Acme().ToLook() });

		second.Should().Be(first);
		mermaid.PassedLooks.Count.Should().Be(1);
		styles.Count.Should().Be(stylesAfterFirst);

		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = Acme("acme-2").ToLook() });
		mermaid.PassedLooks.Count.Should().Be(2);
	}

	[VerifyTest]
	public void EqualColourSchemeLooksShareOneEntry()
	{
		var mermaid = new Mermaid();
		var scheme = new ColorScheme("#101418", "#e6edf3") { Accent = "#58a6ff" };
		var first = mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = new ColorSchemeLook("host", scheme) });
		var second = mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = new ColorSchemeLook("host", scheme with { }) });

		second.Should().Be(first);
		mermaid.PassedLooks.Count.Should().Be(1);

		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = new ColorSchemeLook("host", scheme) { Options = new LookOptions { CompactOutput = true } } });
		mermaid.PassedLooks.Count.Should().Be(2);
	}

	[VerifyTest]
	public void ColourSchemeLooksAreComparedByTheTypesTheyEnhance()
	{
		var mermaid = new Mermaid();
		ColorSchemeLook Scheme(params string[] types) =>
			new("host", new ColorScheme("#101418", "#e6edf3")) { Options = new LookOptions { EnhancedTypes = [.. types] } };

		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = Scheme("pie", "gantt") });
		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = Scheme("pie", "gantt") });
		mermaid.PassedLooks.Count.Should().Be(1);

		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = Scheme("pie") });
		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = Scheme("pie", "er") });
		mermaid.PassedLooks.Count.Should().Be(3);
	}

	[VerifyTest]
	public void ALookTheInstanceKnowsTakesNoEntry()
	{
		var mermaid = new Mermaid(looks: [TestLook.Instance]);
		var scheme = ColorSchemeLook.BuiltIn[3];

		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = StmLook.Lift }).Should().Be(mermaid.RenderSvg(Flowchart, new RenderOptions { Look = "lift" }));
		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = StmLook.Lift.Design.ToLook() }).Should().Be(mermaid.RenderSvg(Flowchart, new RenderOptions { Look = "lift" }));
		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = TestLook.Instance }).Should().Be(mermaid.RenderSvg(Flowchart, new RenderOptions { Look = TestLook.LookName }));
		mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = scheme }).Should().Be(mermaid.RenderSvg(Flowchart, new RenderOptions { Look = scheme.Name }));
		mermaid.PassedLooks.Count.Should().Be(0);
		mermaid.ResolveStyles("flowchart-v2", new RenderOptions { DiagramLook = StmLook.Lift }).Key.HasCallConfig.Should().BeFalse();
	}

	[VerifyTest]
	public void ALookOfAKnownNameThatDrawsOtherwiseIsItsOwn()
	{
		var mermaid = new Mermaid();
		var lift = StmLook.Lift.Design with { Palette = StmLook.Lift.Design.Palette with { Node = new LookPaint(AcmeNode, "#fdba74") } };

		var svg = mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = lift.ToLook() });

		svg.Should().Contain(AcmeNode);
		svg.Should().NotBe(mermaid.RenderSvg(Flowchart, new RenderOptions { Look = "lift" }));
		mermaid.PassedLooks.Count.Should().Be(1);
	}

	[VerifyTest]
	public void APassedLooksStylesAreKeptAsACallsConfig()
	{
		var mermaid = new Mermaid();

		mermaid.ResolveStyles("flowchart-v2", new RenderOptions { DiagramLook = TestLook.Instance }).Key.HasCallConfig.Should().BeTrue();
		mermaid.ResolveStyles("flowchart-v2", new RenderOptions { Look = "calm" }).Key.HasCallConfig.Should().BeFalse();
	}

	[VerifyTest]
	public void BothALookNameAndALookThrow()
	{
		var both = new RenderOptions { Look = "calm", DiagramLook = StmLook.Calm };

		Throws<ArgumentException>(() => Mermaid.Default.RenderSvg(Flowchart, both));
		Throws<ArgumentException>(() => Mermaid.Default.ResolveStyles("flowchart-v2", both));
		Throws<ArgumentException>(() => new Mermaid(new MermaidOptions { Look = "calm", DiagramLook = StmLook.Calm }));
	}

	[VerifyTest]
	public void ALookWithoutANameThrowsAndIsNotKept()
	{
		var mermaid = new Mermaid();

		Throws<ArgumentException>(() => mermaid.RenderSvg(Flowchart, new RenderOptions { DiagramLook = new NamelessLook() }));
		Throws<ArgumentException>(() => new Mermaid(new MermaidOptions { DiagramLook = new NamelessLook() }));
		mermaid.PassedLooks.Count.Should().Be(0);
		mermaid.RenderSvg(Flowchart).Should().Be(Mermaid.Default.RenderSvg(Flowchart));
	}

	[VerifyTest]
	public void TheCacheEvictsTheLookUsedLongestAgo()
	{
		var cache = new ResolvedLookCache(Themes.MermaidThemes.Default, null, capacity: 2);
		var (a, b, c) = (Acme("a").ToLook(), Acme("b").ToLook(), Acme("c").ToLook());
		var resolvedA = cache.GetOrAdd(a);
		var resolvedB = cache.GetOrAdd(b);
		cache.GetOrAdd(Acme("a").ToLook()).Should().BeSameAs(resolvedA);

		cache.GetOrAdd(c);

		cache.Count.Should().Be(2);
		cache.GetOrAdd(a).Should().BeSameAs(resolvedA);
		cache.GetOrAdd(b).Should().NotBeSameAs(resolvedB);
		Throws<ArgumentOutOfRangeException>(() => new ResolvedLookCache(Themes.MermaidThemes.Default, null, capacity: 0));
	}

	[VerifyTest]
	public async Task RendersFromManyThreadsWithPassedLooksAgree()
	{
		IDiagramLook[] Looks() => [Acme("one").ToLook(), Acme("two").ToLook(), TestLook.Instance, StmLook.Neon, new ColorSchemeLook("host", new ColorScheme("#ffffff", "#111827"))];
		var looks = Looks();
		var expected = looks.Select(look => Sources.Select(source => new Mermaid(looks: [look]).RenderSvg(source, new RenderOptions { Look = look.Name })).ToArray()).ToArray();
		var mermaid = new Mermaid();
		var failures = new ConcurrentBag<string>();

		await Parallel.ForAsync(0, 400, new ParallelOptions { MaxDegreeOfParallelism = 16 }, (i, _) =>
		{
			var index = i % looks.Length;
			var look = i % 2 == 0 ? looks[index] : Looks()[index];
			var source = (i / looks.Length) % Sources.Length;
			if (mermaid.RenderSvg(Sources[source], new RenderOptions { DiagramLook = look }) != expected[index][source])
			{
				failures.Add($"render {i} in {look.Name} of source {source} differs");
			}

			return ValueTask.CompletedTask;
		});

		failures.IsEmpty.Should().BeTrue($"{string.Join('\n', failures.Take(10))}");
		// Neon is a core look. The two designs, the scheme and TestLook, which this instance was not given, take an entry each.
		mermaid.PassedLooks.Count.Should().Be(4);
	}

	[VerifyTest]
	public void ARenderWithAPassedLookAllocatesNoMoreThanWithTheLookNamed()
	{
		foreach (var source in Sources)
		{
			foreach (var output in Outputs)
			{
				var look = Acme().ToLook();
				var named = new Mermaid(looks: [look]);
				var namedOptions = output with { Look = look.Name };
				var passed = new Mermaid();
				var same = output with { DiagramLook = look };
				var equal = new[] { output with { DiagramLook = Acme().ToLook() }, output with { DiagramLook = Acme().ToLook() } };
				var next = 0;

				var namedBytes = Allocations.Measure(() => named.RenderSvg(source, namedOptions));
				var sameBytes = Allocations.Measure(() => passed.RenderSvg(source, same));
				var equalBytes = Allocations.Measure(() => passed.RenderSvg(source, equal[next++ % 2]));

				sameBytes.Should().BeLessThanOrEqualTo(namedBytes, $"{output.Output} {source} named {namedBytes}, same {sameBytes}, equal {equalBytes}");
				equalBytes.Should().BeLessThanOrEqualTo(namedBytes, $"{output.Output} {source} named {namedBytes}, same {sameBytes}, equal {equalBytes}");
			}
		}
	}

	private sealed class NamelessLook : IDiagramLook
	{
		public string Name => null!;

		public MermaidValue? ConfigDefaults => null;
	}
}
