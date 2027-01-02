using System.Xml.Linq;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The numbered marks of the notes in the types of <see cref="NestedNoteParts"/> while an animation plays: each comes and fades
/// with its part, and the animation is the one without notes.
/// </summary>
public class NestedMarkAnimationTests
{
	private const string Suffix = "~marks";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	public static IEnumerable<(string Type, string Block)> Animations =>
		from type in NestedNoteSources.Types
		from block in new[] { "animation: auto", "animation: build", "animation: tour" }
		select (type, block);

	private static AnimatedSvg Animate(string source, string block) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{source}", Attributes).Animation, block);

	private static IEnumerable<XElement> Marks(string svg) => XDocument.Parse(SvgDocuments.Checked(svg)).Root!.Descendants().Where(e => (string?)e.Attribute("class") == "stm-mark");

	[VerifyTest]
	[RowSource(nameof(Animations))]
	public void AMarkComesAndFadesWithItsPart(string type, string block)
	{
		var animated = Animate(NestedNoteSources.Of(type), block);
		var layers = animated.Layers.ToList();
		var (followed, fading) = (0, 0);
		for (var mark = 0; mark < layers.Count; mark++)
		{
			if (!layers[mark].Id.EndsWith(Suffix, StringComparison.Ordinal))
			{
				continue;
			}

			followed++;
			var own = layers.FindIndex(l => l.Id == layers[mark].Id[..^Suffix.Length]);
			own.Should().BeGreaterThanOrEqualTo(0, layers[mark].Id);
			for (var i = 0; i <= 40; i++)
			{
				var state = animated.StateAt(animated.Animation.Duration * i / 40);
				state.Layers[mark].Opacity.Should().Be(state.Layers[own].Opacity, $"{layers[mark].Id} at {i}");
				state.Layers[mark].Transform.Should().BeNull("the mark stands still");
				fading += state.Layers[mark].Opacity < 1 ? 1 : 0;
			}
		}

		if (!(type == "kanban" && block == "animation: auto"))
		{
			// The auto of a board rings a column and fades nothing.
			followed.Should().BeGreaterThan(0);
			fading.Should().BeGreaterThan(0);
		}

		var problems = ManifestRules.Problems(animated.Manifest, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		Marks(animated.FrameAt(animated.Animation.Duration)).Count().Should().Be(Marks(Mermaid.Default.RenderSvg(NestedNoteSources.Of(type), Attributes)).Count());
	}

	[VerifyTest]
	[RowSource(nameof(Animations))]
	public void TheAnimationIsTheSameWithoutTheNotes(string type, string block)
	{
		var with = Animate(NestedNoteSources.Of(type), block).Animation;
		var without = Animate(NestedNoteSources.Plain(type), block).Animation;

		with.Duration.Should().Be(without.Duration);
		with.Steps.Select(s => (s.Label, s.Begin, s.End)).Should().Equal(without.Steps.Select(s => (s.Label, s.Begin, s.End)));
	}

	/// <summary>An animation names the first card of an id alone, so the number of a later one stays as its card does.</summary>
	[VerifyTest]
	public void TheMarkOfASecondCardWithTheSameTitleStaysWithItsCard()
	{
		var animated = Animate("kanban\n  a[A]\n    %% @note One\n    [Same]\n    %% @note Two\n    [Same]\n", "animation: build");

		var hidden = Marks(animated.FrameAt(TimeSpan.Zero))
			.Where(m => m.AncestorsAndSelf().Any(a => (string?)a.Attribute("opacity") == "0"))
			.Select(m => m.Value);

		hidden.Should().Equal(["1"]);
	}

	/// <summary>The sign of a <c>mark</c> and a badge stand where the number stands without them.</summary>
	[VerifyTest]
	[Row("kanban", "Rye loaf")]
	[Row("mindmap", "Flour")]
	[Row("treeView", "rye.md")]
	[Row("ishikawa", "Oven")]
	[Row("eventmodeling", "OrderForm")]
	[Row("zenuml", "Customer")]
	public void ANumberKeepsOffTheSignsOfTheAnimation(string type, string part)
	{
		foreach (var action in new[] { $"mark: {{ \"{part}\": ok }}", $"badge: {{ at: \"{part}\", text: done, as: ok }}" })
		{
			var picture = new MarkedPicture(Mermaid.Default.RenderSvg($"---\nanimation:\n  steps:\n    - {action}\n---\n{NestedNoteSources.Of(type)}", Attributes));
			var signs = picture.Signs();

			picture.Problems(picture.Marks.Count).Should().BeEmpty(action);
			picture.Marks.Should().NotBeEmpty();
			signs.Should().NotBeEmpty(action);
			foreach (var (number, box) in picture.Marks)
			{
				signs.Where(s => s.Meets(box)).Should().BeEmpty($"mark {number} in {action}");
			}
		}
	}
}
