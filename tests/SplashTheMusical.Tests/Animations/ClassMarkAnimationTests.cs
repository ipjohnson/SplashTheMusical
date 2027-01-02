using System.Xml.Linq;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The numbered marks of the notes in a class diagram that plays an animation: each comes and fades with its part, in the
/// stylesheet, the layers and the stills, and the texts under the picture stand still.
/// </summary>
public class ClassMarkAnimationTests
{
	private const string Bakery = """
		classDiagram
		  %% @note The shop's own part
		  namespace Shop {
		    class Loaf
		  }
		  %% @note Paid first
		  class Order {
		    %% @note In cents
		    +int total
		  }
		  %% @note One in nine
		  Order --> Loaf : holds
		  Loaf --> Baker
		  %% @note A box of its own
		  note "Closed on Monday"

		""";

	private const string Steps = "animation:\n  steps:\n    - show: Order\n    - travel: Order -> Loaf\n    - focus: Baker\n    - highlight: Order\n    - focus: all";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	/// <summary>The parts that an animation can name and that have a note, by the start of their id.</summary>
	private static readonly string[] Marked = ["Order", "Shop", "id_Order_Loaf"];

	private static AnimatedSvg Animate(string block) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{Bakery}", Attributes).Animation, block);

	private static IEnumerable<XElement> Marks(XElement root) => root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-mark");

	[VerifyTest]
	[Row("animation: auto")]
	[Row("animation: build")]
	[Row("animation: walk")]
	[Row("animation: tour")]
	[Row(Steps)]
	public void AMarkComesAndFadesWithItsPart(string block)
	{
		var animated = Animate(block);
		var layers = animated.Layers.ToList();
		var fading = 0;
		foreach (var part in Marked)
		{
			var mark = layers.FindIndex(l => l.Id.StartsWith(part, StringComparison.Ordinal) && l.Id.EndsWith("~marks", StringComparison.Ordinal));
			var own = layers.FindIndex(l => l.Id.StartsWith(part, StringComparison.Ordinal) && !l.Id.Contains('~', StringComparison.Ordinal));
			if (own < 0)
			{
				// Nothing of the part changes, so its mark does not either.
				mark.Should().BeLessThan(0, part);
				continue;
			}

			for (var i = 0; i <= 60; i++)
			{
				var state = animated.StateAt(animated.Animation.Duration * i / 60);
				if (mark < 0)
				{
					state.Layers[own].Opacity.Should().Be(1, $"{part} at {i}");
					continue;
				}

				state.Layers[mark].Opacity.Should().Be(state.Layers[own].Opacity, $"{part} at {i}");
				state.Layers[mark].Transform.Should().BeNull("the mark stands still");
				fading += state.Layers[mark].Opacity < 1 ? 1 : 0;
			}
		}

		fading.Should().BeGreaterThan(0);
		var problems = ManifestRules.Problems(animated.Manifest, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheLayersStackToTheStillWithEveryMark()
	{
		var rendered = Mermaid.Default.Render("---\nanimation: build\n---\n" + Bakery, Attributes);
		var animated = NotNull(rendered.Animation);

		new MarkedPicture(rendered.Svg).Problems(5).Should().BeEmpty();
		Marks(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(animated.Animation.Duration))).Root!).Count().Should().Be(10);
		animated.Layers.Sum(l => Marks(XDocument.Parse(l.Svg).Root!).Count()).Should().BeGreaterThanOrEqualTo(4);
	}

	/// <summary>No animation names Mermaid's own note, and the texts under the picture are the frame's.</summary>
	[VerifyTest]
	public void TheMarkOfABoxThatNoAnimationNamesAndTheTextsAreAlwaysShown()
	{
		var animated = Animate("animation: build");
		var root = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero))).Root!;
		var shown = Marks(root).Where(m => !m.AncestorsAndSelf().Any(a => (string?)a.Attribute("opacity") == "0")).Select(m => m.Value).ToList();

		shown.Should().HaveCount(6);
		shown.GroupBy(n => n).Count(g => g.Count() == 2).Should().Be(1);
	}

	/// <summary>The sign of a <c>mark</c> stands at the corner where the number stands without it.</summary>
	[VerifyTest]
	[Row("mark: { Order: ok }")]
	[Row("badge: { at: Order, text: a badge that is as wide as its class, as: ok }")]
	[Row("count: { at: Order, from: 1, to: 9, unit: loaves }")]
	[Row("fill: { at: Order, value: 2/4 }")]
	[Row("fill: { at: Loaf, value: 30/40 }")]
	[Row("cut: Order -> Loaf")]
	[Row("scale: { Order: 3 }")]
	public void ANumberKeepsOffTheSignsOfTheAnimation(string action)
	{
		var svg = Mermaid.Default.RenderSvg($"---\nanimation:\n  steps:\n    - {action}\n---\n{Bakery}", Attributes);
		var picture = new MarkedPicture(svg);
		var signs = picture.Signs();

		picture.Problems(5).Should().BeEmpty();
		signs.Should().NotBeEmpty();
		foreach (var (number, box) in picture.Marks)
		{
			signs.Where(s => s.Meets(box)).Should().BeEmpty($"mark {number} in {action}");
		}
	}

	[VerifyTest]
	public void TheManifestNamesAMarksLayerAsItsPart()
	{
		using var manifest = System.Text.Json.JsonDocument.Parse(Animate("animation: build").Manifest);

		manifest.RootElement.GetProperty("names").GetProperty("Order~marks").GetString().Should().Be("Order");
	}

	[VerifyTest]
	public void TheStylesheetFadesTheGroupOfEachMark()
	{
		foreach (var block in new[] { "animation: build", Steps })
		{
			var root = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg($"---\n{block}\n---\n{Bakery}"))).Root!;
			var picture = root.Elements().Single(e => (string?)e.Attribute("class") == "stm-framed-picture");
			var played = Marks(picture).Count(m => ((string?)m.Parent!.Attribute("class"))?.StartsWith("stm-anim ", StringComparison.Ordinal) == true);

			Marks(picture).Count().Should().Be(5);
			played.Should().Be(4, block);
			Marks(root).Except(Marks(picture)).Any(m => m.Ancestors().Any(a => ((string?)a.Attribute("class"))?.Contains("stm-anim", StringComparison.Ordinal) == true)).Should().BeFalse();
		}
	}

	[VerifyTest]
	public void TheWholeAnimationIsTheSameWithoutTheNotes()
	{
		var plain = string.Join('\n', Bakery.Split('\n').Where(l => !l.TrimStart().StartsWith("%%", StringComparison.Ordinal)));
		var with = Animate(Steps).Animation;
		var without = NotNull(Mermaid.Default.Render($"---\n{Steps}\n---\n{plain}", Attributes).Animation).Animation;

		with.Duration.Should().Be(without.Duration);
		with.Steps.Select(s => (s.Label, s.Begin, s.End)).Should().Equal(without.Steps.Select(s => (s.Label, s.Begin, s.End)));
	}

	[VerifyTest]
	public void WithTheAnimationOffTheMarksAreThoseOfTheStill()
	{
		var off = Mermaid.Default.RenderSvg("---\nanimation: build\n---\n" + Bakery, Attributes with { Animation = new AnimationOptions { Enabled = false } });

		off.Should().Be(Mermaid.Default.RenderSvg(Bakery, Attributes));
	}
}
