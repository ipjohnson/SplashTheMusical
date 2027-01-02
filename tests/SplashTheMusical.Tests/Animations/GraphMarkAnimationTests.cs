using System.Xml.Linq;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The numbered marks of the notes in a flowchart, a swimlane diagram, a state diagram and a requirement diagram that
/// plays an animation: each comes and fades with its part, and the texts under the picture stand still.
/// </summary>
public class GraphMarkAnimationTests
{
	private static readonly RenderOptions Attributes = MarkedPicture.Attributes;

	/// <summary>A source of each type, whose notes are about a box, a line and, but for the last, a group.</summary>
	private static readonly Dictionary<string, (string Source, int Notes)> Sources = new()
	{
		["flowchart"] = ("flowchart TD\n%% @note The node\nA --> B\n%% @note One\nA\n%% @note Group\nsubgraph S\nB --> C\nend\n", 3),
		["swimlane"] = ("swimlane-beta TD\nsubgraph S\nA\nend\n%% @note Lane\nsubgraph T\nB\nend\n%% @note One\nA\n%% @note Line\nA --> B\n", 3),
		["state"] = ("stateDiagram-v2\n%% @note Line\nA --> B\n%% @note One\nA\n%% @note Group\nstate S {\nC --> D\n}\nB --> S\n", 3),
		["requirement"] = ("requirementDiagram\n%% @note One\nrequirement A {\nid: 1\n}\nelement B {\ntype: part\n}\n%% @note Line\nB - satisfies -> A\n", 2),
	};

	private static IEnumerable<XElement> Marks(XElement root) => root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-mark");

	[VerifyTest]
	[Row("flowchart", "animation: build")]
	[Row("flowchart", "animation: walk")]
	[Row("flowchart", "animation:\n  steps:\n    - show: A\n    - travel: A -> B\n    - focus: C\n    - focus: all")]
	[Row("swimlane", "animation: build")]
	[Row("state", "animation: build")]
	[Row("requirement", "animation: build")]
	public void AMarkComesAndFadesWithItsPart(string type, string block)
	{
		var (source, notes) = Sources[type];
		var rendered = Mermaid.Default.Render($"---\n{block}\n---\n{source}", Attributes);
		var animated = NotNull(rendered.Animation);
		var layers = animated.Layers.ToList();
		var marks = layers.FindAll(l => l.Id.EndsWith("~marks", StringComparison.Ordinal));
		var fading = 0;
		foreach (var mark in marks)
		{
			var own = layers.FindIndex(l => l.Id == mark.Id[..^"~marks".Length]);
			own.Should().BeGreaterThanOrEqualTo(0, mark.Id);
			for (var i = 0; i <= 40; i++)
			{
				var state = animated.StateAt(animated.Animation.Duration * i / 40);
				state.Layers[layers.IndexOf(mark)].Opacity.Should().Be(state.Layers[own].Opacity, $"{mark.Id} at {i}");
				fading += state.Layers[own].Opacity < 1 ? 1 : 0;
			}
		}

		fading.Should().BeGreaterThan(0);
		new MarkedPicture(rendered.Svg).Problems(notes).Should().BeEmpty();
		Marks(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(animated.Animation.Duration))).Root!).Count().Should().Be(2 * notes);
		var problems = ManifestRules.Problems(animated.Manifest, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[Row("flowchart")]
	[Row("swimlane")]
	[Row("state")]
	[Row("requirement")]
	public void ABuildHasTheSameStepsWithoutTheNotes(string type)
	{
		var source = Sources[type].Source;
		var plain = string.Join('\n', source.Split('\n').Where(l => !l.StartsWith("%%", StringComparison.Ordinal)));
		var with = NotNull(Mermaid.Default.Render("---\nanimation: build\n---\n" + source, Attributes).Animation);
		var without = NotNull(Mermaid.Default.Render("---\nanimation: build\n---\n" + plain, Attributes).Animation);

		with.Animation.Duration.Should().Be(without.Animation.Duration);
		with.Animation.Steps.Select(s => (s.Label, s.Begin, s.End)).Should().Equal(without.Animation.Steps.Select(s => (s.Label, s.Begin, s.End)));
		with.Layers.Count(l => l.Id.EndsWith("~marks", StringComparison.Ordinal)).Should().Be(Sources[type].Notes, "each note is about a part the build shows");
	}

	/// <summary>The layers of a host that opens and closes a subgraph have the marks of what each state shows.</summary>
	[VerifyTest]
	public void AClosedGroupHidesTheMarksInItAndItsOwnStays()
	{
		const string Source = "flowchart LR\n%% @note Group\nsubgraph S\n%% @note Inside\nB --> C\nend\nA --> B\n";
		var closed = Mermaid.Default.RenderSvg(Source, Attributes with { CollapsedGroups = ["S"] });
		var open = Mermaid.Default.RenderSvg(Source, Attributes with { CollapsedGroups = [] });

		new MarkedPicture(closed).Problems(1).Should().BeEmpty();
		new MarkedPicture(open).Problems(2).Should().BeEmpty();
		foreach (var groups in new[] { Array.Empty<string>(), ["S"] })
		{
			var layered = NotNull(CollapseLayers.Render(Mermaid.Default, Source, Attributes with { CollapsedGroups = groups }));
			layered.FrameAt(layered.Animation!.Duration).Should().Be(groups.Length == 0 ? open : closed);
		}
	}
}
