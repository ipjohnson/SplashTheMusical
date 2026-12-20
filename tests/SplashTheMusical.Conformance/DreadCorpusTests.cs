using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.DeathRattleDazzle;
using SplashTheMusical.Tests.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Every flowchart, state, class, ER and requirement case STM draws, laid out with <c>layout: dread</c> and held to
/// <see cref="DreadGate"/> on the <see cref="DreadInput"/> the DeathRattleDazzle engine was given and the
/// <see cref="DreadResult"/> it gave. The layout claims no parity with mermaid.js, so nothing is compared with the oracle.
/// </summary>
/// <remarks>
/// <para>
/// A case fails on an exception, a value that is not finite, a node overlap, a trace through a node, a slanted segment
/// or a frame fault. A trace through a foreign frame is no fault on a graph whose ranks <see cref="DreadFrameOracle"/>
/// finds no order for. A label that touches something, two traces on one line and an end off its border are faults
/// too, but <see cref="ListPath"/> may name a case with one of them as a known failure, with its cause and issue.
/// </para>
/// <para>
/// A graph over <see cref="DreadOptions.MostItems"/> is laid out with dagre with a warning, which the test accepts
/// and reports.
/// </para>
/// </remarks>
public class DreadCorpusTests
{
	/// <summary>The environment variable that names the folder <c>mise run death-rattle-dazzle-svg</c> writes to.</summary>
	public const string FolderVariable = "STM_DREAD_SVG_DIR";

	public const string LabelHits = "label hits";

	public const string LabelsOnMarkers = "labels on markers";

	public const string TracesOnOneLine = "traces on one line";

	public const string EndsOffBorder = "ends off border";

	/// <summary>The faults <see cref="ListPath"/> may hold a case to.</summary>
	public static readonly string[] Listable = [LabelHits, LabelsOnMarkers, TracesOnOneLine, EndsOffBorder];

	private static readonly string[] Types = ["flowchart", "state", "class", "er", "requirement"];

	private static readonly MermaidValue DreadSite = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["startOnLoad"] = MermaidValue.False,
		["securityLevel"] = MermaidValue.FromString("strict"),
		["layout"] = MermaidValue.FromString(GraphLayoutChoice.Dread),
	});

	/// <summary>
	/// The known failures: a case, a tab, a fault of <see cref="Listable"/>, a tab, its cause, a tab and its issue as
	/// #&lt;number&gt;. A line that starts with # is a comment.
	/// </summary>
	public static string ListPath => Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "death-rattle-dazzle-gate.txt");

	[VerifyTest]
	public void EveryCasePassesTheGateOrIsAKnownFailure()
	{
		var listed = Known(File.ReadAllText(ListPath), out var listProblems);
		var gated = new GatedDread();
		var mermaid = Dread(ResourceLimits.Unlimited, [gated.As(GraphLayoutChoice.Dread), gated.As(GraphLayoutChoice.Elk)]);
		var problems = new List<string>(listProblems);
		var seen = new HashSet<(string Case, string Fault)>();
		var drawn = 0;
		var clean = 0;
		var tooLarge = new List<string>();
		foreach (var name in Cases())
		{
			if (!mermaid.TryParse(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), out var document, out _))
			{
				continue;
			}

			gated.Start(name);
			try
			{
				mermaid.RenderSvg(document!);
			}
			catch (MermaidParseException) when (Refused(document!))
			{
				continue;
			}
			catch (Exception exception)
			{
				problems.Add($"{name}: {exception.GetType().Name}: {exception.Message}");
			}

			drawn++;
			if (gated.Calls == 0)
			{
				problems.Add($"{name}: not laid out with {GraphLayoutChoice.Dread}");
			}

			if (gated.TooLarge is { } message)
			{
				tooLarge.Add($"{name}: {message}");
			}

			problems.AddRange(gated.Faults);
			foreach (var fault in gated.Listable)
			{
				seen.Add((name, fault));
				if (!listed.Contains((name, fault)))
				{
					problems.Add($"{name}: {fault}, which {Path.GetFileName(ListPath)} does not list: {gated.Gate}");
				}
			}

			if (gated.Faults.Count == 0 && gated.Listable.Count == 0)
			{
				clean++;
			}
		}

		foreach (var (name, fault) in listed)
		{
			if (!seen.Contains((name, fault)))
			{
				problems.Add($"{name}: no {fault} now, so its entry in {Path.GetFileName(ListPath)} goes");
			}
		}

		Console.WriteLine($"{drawn} cases drawn with layout: {GraphLayoutChoice.Dread}, {clean} pass the gate, {tooLarge.Count} laid out with dagre as too large");
		foreach (var fault in Listable)
		{
			Console.WriteLine($"{fault}: {seen.Count(s => s.Fault == fault)} cases");
		}

		foreach (var line in tooLarge)
		{
			Console.WriteLine(line);
		}

		drawn.Should().BeGreaterThan(50);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>Every case STM draws with <c>layout: dread</c> renders inside <see cref="ResourceLimits.Default"/>'s deadline.</summary>
	[VerifyTest]
	[Trait("Category", "Deadline")]
	public void EveryCaseRendersInsideTheDeadline()
	{
		var mermaid = Dread(ResourceLimits.Default, []);
		var problems = new List<string>();
		var drawn = 0;
		foreach (var name in Cases())
		{
			if (!mermaid.TryParse(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), out var document, out _))
			{
				continue;
			}

			try
			{
				mermaid.RenderSvg(document!);
				drawn++;
			}
			catch (MermaidParseException) when (Refused(document!))
			{
			}
			catch (Exception exception)
			{
				problems.Add($"{name}: {exception.GetType().Name}: {exception.Message}");
			}
		}

		drawn.Should().BeGreaterThan(50);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>
	/// Writes the SVG of every case with <c>layout: dread</c> to <c>&lt;folder&gt;/&lt;case&gt;.svg</c> when
	/// <see cref="FolderVariable"/> names a folder, as <c>mise run death-rattle-dazzle-svg</c> does. Otherwise it writes
	/// nothing.
	/// </summary>
	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheSvgsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var mermaid = Dread(ResourceLimits.Unlimited, []);
		var written = 0;
		foreach (var name in Cases())
		{
			if (!mermaid.TryParse(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), out var document, out _))
			{
				continue;
			}

			string svg;
			try
			{
				svg = mermaid.RenderSvg(document!);
			}
			catch (MermaidParseException)
			{
				continue;
			}

			var path = Path.Combine(folder, name + ".svg");
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			File.WriteAllText(path, svg);
			written++;
		}

		Console.WriteLine($"wrote {written} SVGs to {folder}");
	}

	[VerifyTest]
	public void AListLineNeedsACaseAFaultACauseAndAnIssue()
	{
		Known("flowchart/a\tlabel hits\ta cause\t#1\n# a comment\n\nflowchart/b\tlabel hits\t\t#1\nflowchart/c\tbent\tc\t#1\nflowchart/d\tlabel hits\td\t1\nflowchart/a\tlabel hits\te\t#2", out var problems);

		problems.Should().HaveCount(4);
	}

	private static IEnumerable<string> Cases() =>
		CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => Array.IndexOf(Types, n[..Math.Max(0, n.IndexOf('/', StringComparison.Ordinal))]) >= 0);

	/// <summary>A <see cref="Mermaid"/> whose site config locks <c>layout: dread</c>, so a case's own layout key does not choose another engine.</summary>
	private static Mermaid Dread(ResourceLimits limits, ILayoutEngine[] engines) =>
		new(new MermaidOptions { SiteConfig = DreadSite, LockedKeys = ["layout"], Limits = limits }, layoutEngines: engines);

	/// <summary>Whether the dagre port refuses the case too, as mermaid.js refuses it.</summary>
	private static bool Refused(MermaidDocument document)
	{
		try
		{
			new Mermaid(new MermaidOptions { DagreForElk = true, SiteConfig = StmFactsProvider.OracleDagreSite, Limits = ResourceLimits.Unlimited }).RenderSvg(document);
			return false;
		}
		catch (MermaidParseException)
		{
			return true;
		}
	}

	/// <summary>The (case, fault) pairs of the list's text, and a problem for each line that is not one.</summary>
	private static HashSet<(string Case, string Fault)> Known(string text, out List<string> problems)
	{
		problems = [];
		var known = new HashSet<(string, string)>();
		foreach (var raw in text.Split('\n'))
		{
			var line = raw.TrimEnd('\r');
			if (line.Length == 0 || line.StartsWith('#'))
			{
				continue;
			}

			var parts = line.Split('\t');
			if (parts.Length != 4 || parts[0].Length == 0 || Array.IndexOf(Listable, parts[1]) < 0 || parts[2].Length == 0
				|| parts[3].Length < 2 || parts[3][0] != '#' || !parts[3][1..].All(char.IsAsciiDigit))
			{
				problems.Add($"not a case, a fault, a cause and an issue: {line}");
			}
			else if (!known.Add((parts[0], parts[1])))
			{
				problems.Add($"listed twice: {parts[0]} {parts[1]}");
			}
		}

		return known;
	}

	/// <summary>
	/// The layout <c>dread</c>, which measures <see cref="DreadGate"/> on each graph it lays out and then lays it out with
	/// <see cref="DreadLayoutEngine"/>, which runs the engine again to write the graph.
	/// </summary>
	private sealed class GatedDread
	{
		private string _case = "";

		public int Calls { get; private set; }

		public string? TooLarge { get; private set; }

		/// <summary>The faults no list may hold, each a line.</summary>
		public List<string> Faults { get; } = [];

		/// <summary>The faults of <see cref="DreadCorpusTests.Listable"/> the case has.</summary>
		public HashSet<string> Listable { get; } = [];

		/// <summary>The gate of the last graph with a fault of <see cref="Listable"/>.</summary>
		public DreadGate? Gate { get; private set; }

		public ILayoutEngine As(string name) => new Named(this, name);

		public void Start(string name)
		{
			_case = name;
			Calls = 0;
			TooLarge = null;
			Faults.Clear();
			Listable.Clear();
			Gate = null;
		}

		private void Layout(LayoutGraph graph, CancellationToken cancellationToken)
		{
			Calls++;
			var input = DreadLayoutEngine.Input(graph, out _);
			var scratch = new DreadScratch();
			DreadResult result;
			try
			{
				result = DreadLayout.Run(input, scratch, new DreadOptions());
			}
			catch (DreadTooLargeException exception)
			{
				TooLarge = DreadLayoutEngine.TooLarge(exception).Message;
				throw;
			}

			if (NotFinite(result) is { } what)
			{
				Faults.Add($"{_case}: {what} is not finite");
			}
			else
			{
				Judge(input, result, scratch);
			}

			DreadLayoutEngine.Instance.Layout(graph, cancellationToken);
		}

		private void Judge(DreadInput input, DreadResult result, DreadScratch scratch)
		{
			var gate = DreadGate.Measure(input, result);
			var throughFrames = gate.TracesThroughFrames > 0 && DreadFrameOracle.Avoidable(scratch) != false;
			if (gate.NodeOverlaps + gate.TracesThroughNodes + gate.SlantedSegments + gate.NodesOutsideFrames + gate.ForeignNodesInFrames
				+ gate.FrameOverlaps + gate.CrowdedFrames + gate.EmptyFramesOffSize > 0 || throughFrames)
			{
				Faults.Add($"{_case}: {gate}");
			}

			var before = Listable.Count;
			Note(gate.LabelHits, DreadCorpusTests.LabelHits);
			Note(gate.LabelsOnMarkers, DreadCorpusTests.LabelsOnMarkers);
			Note(gate.TracesOnOneLine, DreadCorpusTests.TracesOnOneLine);
			Note(gate.EndsOffBorder, DreadCorpusTests.EndsOffBorder);
			if (Listable.Count > before)
			{
				Gate = gate;
			}
		}

		private void Note(int count, string fault)
		{
			if (count > 0)
			{
				Listable.Add(fault);
			}
		}

		/// <summary>The first value of the result that is not finite, by its name, or null.</summary>
		private static string? NotFinite(DreadResult r)
		{
			if (!double.IsFinite(r.Width) || !double.IsFinite(r.Height))
			{
				return "the size";
			}

			for (var v = 0; v < r.NodeCount; v++)
			{
				if (!double.IsFinite(r.NodeX[v]) || !double.IsFinite(r.NodeY[v]) || !double.IsFinite(r.NodeWidth[v]) || !double.IsFinite(r.NodeHeight[v]))
				{
					return $"node {v}";
				}
			}

			for (var g = 0; g < r.GroupCount; g++)
			{
				if (r.GroupFramed[g] && (!double.IsFinite(r.GroupLeft[g]) || !double.IsFinite(r.GroupTop[g]) || !double.IsFinite(r.GroupWidth[g]) || !double.IsFinite(r.GroupHeight[g])))
				{
					return $"group {g}";
				}
			}

			for (var i = 0; i < 2 * r.PointCount; i++)
			{
				if (!double.IsFinite(r.Points[i]))
				{
					return $"route point {i / 2}";
				}
			}

			for (var l = 0; l < r.EdgeCount * DreadInput.LabelSlots; l++)
			{
				if (r.LabelPlaced[l] && (!double.IsFinite(r.LabelX[l]) || !double.IsFinite(r.LabelY[l])))
				{
					return $"label {l}";
				}
			}

			return null;
		}

		private sealed class Named(GatedDread gated, string name) : ILayoutEngine
		{
			public string Name => name;

			public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default) => gated.Layout(graph, cancellationToken);
		}
	}
}
