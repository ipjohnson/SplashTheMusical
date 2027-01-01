using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The curve a right-angle route of <see cref="DreadLayoutEngine"/> is drawn with: level and upright runs with rounded
/// corners, unless the author chose <c>linear</c> or a step curve.
/// </summary>
public class DreadStraightRunsTests
{
	/// <summary>The flowchart of ipjohnson/SplashTheMusical#1115.</summary>
	private const string Diamond = """
		flowchart TB
		A --> B
		A --> C
		B --> D
		C --> D
		""";

	private const string Flowchart = """
		flowchart TD
		  A[Start] -->|go| B{Choice}
		  subgraph G [Group]
		    C[Inside] --> D((Round))
		    C --> E[(Store)]
		  end
		  B -->|yes| C
		  B -- no --> G
		  B --> F>Flag]
		  D -.-> A
		  F <==> F
		""";

	private const string State = """
		stateDiagram-v2
		  [*] --> Idle
		  Idle --> Busy : start
		  Idle --> Broken : fail
		  state Busy {
		    [*] --> Working
		    Working --> Done
		    Working --> Stopped
		  }
		  Busy --> [*]
		  Broken --> [*]
		""";

	private const string Class = """
		classDiagram
		  Animal <|-- Dog : is
		  Animal <|-- Cat
		  Animal "1" --> "*" Leg : has
		  Dog ..> Leg
		  Dog --> Dog : follows
		  class Dog {
		    +bark()
		  }
		""";

	private const string Er = """
		erDiagram
		  CUSTOMER ||--o{ ORDER : places
		  CUSTOMER ||--o{ ADDRESS : has
		  ORDER ||--|{ LINE-ITEM : contains
		  ORDER }o--|| ADDRESS : ships
		""";

	private const string Requirement = """
		requirementDiagram
		  requirement test_req {
		    id: 1
		    text: the test text.
		    risk: high
		    verifymethod: test
		  }
		  element test_entity {
		    type: simulation
		  }
		  element other_entity {
		    type: document
		  }
		  test_entity - satisfies -> test_req
		  other_entity - traces -> test_req
		""";

	private const string Agentflow = """
		agentflow-beta LR
		  brief["Brief"]@{ shape: input }
		  flow review["Review"]
		    draft["Draft copy"]@{ shape: task }
		    ok["Clean?"]@{ shape: decision }
		    draft --> ok
		  end
		  guide["Style guide"]@{ shape: refdoc }
		  publish["Publish"]@{ shape: action }
		  brief --> draft
		  brief --> guide
		  ok -->|yes| publish
		  ok --> guide
		""";

	/// <summary>The curves drawn as <c>rounded</c>.</summary>
	private static readonly string[] Smooth = ["basis", "bumpX", "bumpY", "cardinal", "catmullRom", "monotoneX", "monotoneY", "natural", "rounded"];

	private static IEnumerable<(string Type, string Body)> Bodies() =>
		[("diamond", Diamond), ("flowchart", Flowchart), ("state", State), ("class", Class), ("er", Er), ("requirement", Requirement), ("agentflow", Agentflow)];

	/// <summary>Each diagram with no config, and with each layout name the engine answers to, in the default curve, <c>basis</c> and <c>natural</c>.</summary>
	public static IEnumerable<(string Name, string Source)> Sources()
	{
		foreach (var (type, body) in Bodies())
		{
			yield return (type, body);
			foreach (var layout in new[] { "elk", "dread", "dread.levels" })
			{
				yield return ($"{type}, {layout}", DreadLayoutTests.WithLayout(layout, body));
			}

			foreach (var curve in new[] { "basis", "natural" })
			{
				yield return ($"{type}, {curve}", DreadLayoutTests.WithLayout("elk", body, Curve(curve)));
			}
		}
	}

	[VerifyTest]
	[RowSource(nameof(Sources))]
	public void EveryRunIsLevelOrUprightAndEveryCornerIsRounded(string name, string source)
	{
		var problems = new List<string>();
		var corners = 0;
		foreach (var (id, path) in Paths(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "mermaid" })))
		{
			corners += Check(id, path, problems);
		}

		problems.Should().BeEmpty($"{name}\n{string.Join('\n', problems)}");
		corners.Should().BeGreaterThan(1);
	}

	[VerifyTest]
	public void TheFlowchartOfTheIssueIsDrawnAsWithTheRoundedCurve()
	{
		var rounded = Mermaid.Default.RenderSvg(DreadLayoutTests.WithLayout("dread", Diamond, Curve("rounded")));

		Paths(rounded)["L_A_B_0"].Should().Be("M153,45L153,62.928932188134524Q153,70 145.92893218813452,70L83.07106781186548,70Q76,70 76,77.07106781186548L76,91");
		foreach (var curve in Smooth)
		{
			VerifyEquivalent(Paths(Mermaid.Default.RenderSvg(DreadLayoutTests.WithLayout("dread", Diamond, Curve(curve)))), Paths(rounded));
		}
	}

	[VerifyTest]
	public void AnEdgesOwnSmoothCurveIsDrawnRoundedAndItsOwnLinearCurveIsKept()
	{
		const string Own = """
			flowchart TB
			A e1@--> B
			A e2@--> C
			e1@{ curve: natural }
			e2@{ curve: linear }
			""";

		var paths = Paths(Mermaid.Default.RenderSvg(Own));

		paths["e1"].Should().Contain("Q");
		paths["e2"].Should().NotContain("Q");
		paths["e2"].Should().NotContain("C");
	}

	[VerifyTest]
	[Row("linear", "M153,45L153,65L150.828,67.828L148,70L81,70L78.172,72.172L76,75L76,91")]
	[Row("step", "M153,45L153,45L153,65L151.914,65L151.914,67.828L149.414,67.828L149.414,70L114.5,70L114.5,70L79.586,70L79.586,72.172L77.086,72.172L77.086,75L76,75L76,91L76,91")]
	[Row("stepBefore", "M153,45L153,65L153,65L153,67.828L150.828,67.828L150.828,70L148,70L148,70L81,70L81,72.172L78.172,72.172L78.172,75L76,75L76,91L76,91")]
	[Row("stepAfter", "M153,45L153,45L153,65L150.828,65L150.828,67.828L148,67.828L148,70L81,70L81,70L78.172,70L78.172,72.172L76,72.172L76,75L76,75L76,91")]
	public void TheAuthorsLinearAndStepCurvesAreKept(string curve, string path)
	{
		var paths = Paths(Mermaid.Default.RenderSvg(DreadLayoutTests.WithLayout("dread", Diamond, Curve(curve))));

		paths["L_A_B_0"].Should().Be(path);
	}

	/// <summary>A host's engine whose routes are the right-angle routes of <see cref="DreadLayoutEngine"/>.</summary>
	[VerifyTest]
	[Row("right-angles")]
	[Row("dread")]
	[Row("elk")]
	public void AnotherEnginesRightAngleRouteKeepsItsEdgesBasisCurve(string name)
	{
		var mermaid = new Mermaid(layoutEngines: [new RightAngleEngine(name)]);

		var paths = Paths(mermaid.RenderSvg(DreadLayoutTests.WithLayout(name, Diamond)));

		paths["L_A_B_0"].Should().Be("M153,45L153,48.333C153,51.667,153,58.333,152.638,62.138C152.276,65.943,151.552,66.886,150.719,67.719C149.886,68.552,148.943,69.276,137.305,69.638C125.667,70,103.333,70,91.695,70.362C80.057,70.724,79.114,71.448,78.281,72.281C77.448,73.114,76.724,74.057,76.362,77.195C76,80.333,76,85.667,76,88.333L76,91");
	}

	[VerifyTest]
	public void AStraightEdgeShorterThanItsArrowheadStillPointsAtItsTarget()
	{
		const string Groups = """
			flowchart LR
			  X --> Y
			  subgraph X
			    A
			  end
			  subgraph Y
			    B
			  end
			""";

		var path = Paths(Mermaid.Default.RenderSvg(DreadLayoutTests.WithLayout("dread", Groups, "  flowchart:\n    rankSpacing: 1\n")))["L_X_Y_0"];

		var commands = Commands(path);
		commands[^1].Numbers[0].Should().BeGreaterThan(commands[0].Numbers[0], path);
		commands[^1].Numbers[1].Should().Be(commands[0].Numbers[1], path);
	}

	[VerifyTest]
	[RowSource(nameof(Labelled))]
	public void EachLabelAndEachEndIsOnTheLine(string name, string body)
	{
		// The same routes in the diagram's own basis curve, which starts and ends where every curve does. The ER default
		// of a host's engine is not that of STM's own, so the source sets it for both.
		var source = DreadLayoutTests.WithLayout("dread", body, "  er:\n    nodeSpacing: 50\n");
		var basis = HostLayoutEngineTests.Root(source, new RightAngleEngine("dread")).Edges.ToDictionary(edge => edge.Id);
		var labels = 0;
		var problems = new List<string>();
		foreach (var edge in HostLayoutEngineTests.Root(source).Edges)
		{
			var points = FlowchartLabelSeparation.PathPoints(edge.PathData);
			if (edge.Label is { HasText: true })
			{
				labels++;
				var off = Distance(points, new ShapePoint(edge.LabelX, edge.LabelY));
				// The engine puts a self loop's label beside the loop.
				if (off > 0.01 && edge.Start != edge.End)
				{
					problems.Add($"{edge.Id}: the label at ({edge.LabelX}, {edge.LabelY}) is {off} from {edge.PathData}");
				}
			}

			var other = basis[edge.Id];
			if (edge.LabelX != other.LabelX || edge.LabelY != other.LabelY)
			{
				problems.Add($"{edge.Id}: the label moved from ({other.LabelX}, {other.LabelY}) to ({edge.LabelX}, {edge.LabelY})");
			}

			for (var i = 0; i < edge.Terminals.Count; i++)
			{
				if (edge.Terminals[i].X != other.Terminals[i].X || edge.Terminals[i].Y != other.Terminals[i].Y)
				{
					problems.Add($"{edge.Id}: the terminal label {i} moved");
				}
			}

			var others = FlowchartLabelSeparation.PathPoints(other.PathData);
			foreach (var (end, was) in new[] { (points[0], others[0]), (points[^1], others[^1]) })
			{
				if (Math.Abs(end.X - was.X) > 0.01 || Math.Abs(end.Y - was.Y) > 0.01)
				{
					problems.Add($"{edge.Id}: ends at {end}, and at {was} in the basis curve");
				}
			}
		}

		problems.Should().BeEmpty($"{name}\n{string.Join('\n', problems)}");
		labels.Should().BeGreaterThan(0);
	}

	public static IEnumerable<(string Name, string Body)> Labelled() =>
		[("flowchart", Flowchart), ("state", State), ("class", Class), ("er", Er), ("requirement", Requirement), ("agentflow", Agentflow)];

	private static string Curve(string name) => $"  flowchart:\n    curve: {name}\n";

	/// <summary>The path data of each edge of the SVG by the edge's id.</summary>
	private static Dictionary<string, string> Paths(string svg)
	{
		var paths = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var path in XDocument.Parse(svg).Descendants().Where(e => e.Name.LocalName == "path" && (string?)e.Attribute("data-edge") == "true"))
		{
			paths.Add(path.Attribute("data-id")!.Value, path.Attribute("d")!.Value);
		}

		return paths;
	}

	/// <summary>
	/// Adds a problem for each line of <paramref name="path"/> that is neither level nor upright, and for each command
	/// that is not a line or a corner between a level and an upright line. Returns the number of corners.
	/// </summary>
	private static int Check(string id, string path, List<string> problems)
	{
		var corners = 0;
		(double X, double Y) at = default;
		foreach (var (command, n) in Commands(path))
		{
			switch (command)
			{
				case 'M':
					break;
				case 'L' when Along(at.X, at.Y, n[0], n[1]):
					break;
				case 'Q' when Along(at.X, at.Y, n[0], n[1]) && Along(n[0], n[1], n[2], n[3]) && Math.Abs(at.X - n[2]) < 8 && Math.Abs(at.Y - n[3]) < 8:
					corners++;
					break;
				default:
					problems.Add($"{id}: {command}{string.Join(',', n)} from {at} in {path}");
					break;
			}

			at = (n[^2], n[^1]);
		}

		return corners;
	}

	private static bool Along(double ax, double ay, double bx, double by) => Math.Abs(ax - bx) < 1e-6 || Math.Abs(ay - by) < 1e-6;

	private static List<(char Command, double[] Numbers)> Commands(string path)
	{
		var commands = new List<(char, double[])>();
		for (var i = 0; i < path.Length;)
		{
			var end = path.AsSpan(i + 1).IndexOfAny("MLQCHVAZ") is var next and >= 0 ? i + 1 + next : path.Length;
			var numbers = path[(i + 1)..end].Split([',', ' '], StringSplitOptions.RemoveEmptyEntries);
			commands.Add((path[i], [.. numbers.Select(number => double.Parse(number, CultureInfo.InvariantCulture))]));
			i = end;
		}

		return commands;
	}

	private static double Distance(List<ShapePoint> points, ShapePoint p)
	{
		var least = double.PositiveInfinity;
		for (var i = 1; i < points.Count; i++)
		{
			var (a, b) = (points[i - 1], points[i]);
			var (dx, dy) = (b.X - a.X, b.Y - a.Y);
			var length = (dx * dx) + (dy * dy);
			var t = length == 0 ? 0 : Math.Clamp((((p.X - a.X) * dx) + ((p.Y - a.Y) * dy)) / length, 0, 1);
			least = Math.Min(least, Math.Sqrt(Math.Pow(p.X - a.X - (t * dx), 2) + Math.Pow(p.Y - a.Y - (t * dy), 2)));
		}

		return least;
	}

	private sealed class RightAngleEngine(string name) : ILayoutEngine
	{
		public string Name => name;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default) => DreadLayoutEngine.Instance.Layout(graph, cancellationToken);
	}
}
