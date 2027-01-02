using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Rendering;

/// <summary>Where <see cref="PartMarks"/> puts its marks and how it numbers them, on boxes that a test gives.</summary>
public class PartMarksTests
{
	private static ShapeBounds Box(double x, double y, double width, double height) => new(x, y, x + width, y + height);

	private static PartMarks Of(Boxes module, params string[] notes)
	{
		var context = new DiagramRenderContext(new MermaidConfig(), "marks", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return PartMarks.Of([.. notes.Select(id => new PartNote(new AnimationElement(id, AnimationElementKind.Node), "About " + id, id))], module, new DiagramLayout(100), context);
	}

	private static List<string> Order(PartMarks marks) => [.. marks.Texts.Select(t => t.Text["About ".Length..])];

	[VerifyTest]
	public void AMarkStandsHalfOverTheTopRightCorner()
	{
		var marks = Of(new Boxes { ["a"] = Box(0, 0, 100, 50) }, "a");

		marks.Bounds.Should().Be(new ShapeBounds(91, -9, 109, 9));
		marks.Texts.Should().HaveCount(1);
		marks.Texts[0].Heading.Should().Be("a");
	}

	[VerifyTest]
	public void AMarkMovesAlongTheEdgeOffATextAndOffAnotherPart()
	{
		var module = new Boxes { ["a"] = Box(0, 0, 100, 50) };
		module.Around.Texts.Add(Box(80, -20, 40, 40));
		var moved = Of(module, "a").Bounds;

		moved.MaxX.Should().BeLessThanOrEqualTo(80);
		moved.MinX.Should().BeGreaterThan(50);
		moved.MinY.Should().Be(-9);

		module.Around.Texts.Clear();
		module.Around.Shapes.Add(("b", Box(80, -20, 40, 40)));
		Of(module, "a").Bounds.Should().Be(moved);

		// The part's own shape and the texts far away hold no mark back.
		module.Around.Shapes.Clear();
		module.Around.Shapes.Add(("a", Box(0, 0, 100, 50)));
		module.Around.Texts.Add(Box(300, 300, 40, 40));
		Of(module, "a").Bounds.Should().Be(new ShapeBounds(91, -9, 109, 9));
	}

	[VerifyTest]
	public void AMarkGoesDownTheRightEdgeWhenTheTopIsFull()
	{
		var module = new Boxes { ["a"] = Box(0, 0, 100, 80) };
		module.Around.Texts.Add(Box(-50, -20, 200, 40));
		var bounds = Of(module, "a").Bounds;

		((bounds.MinX + bounds.MaxX) / 2).Should().Be(100);
		bounds.MinY.Should().BeGreaterThanOrEqualTo(20);
	}

	[VerifyTest]
	public void AMarkWithNoFreePlaceCoversAShapeBeforeAText()
	{
		var module = new Boxes { ["a"] = Box(0, 0, 20, 20) };
		module.Around.Shapes.Add(("b", Box(-100, -100, 300, 300)));
		module.Around.Texts.Add(Box(0, -20, 40, 40));
		var bounds = Of(module, "a").Bounds;

		(bounds.MaxX <= 0 || bounds.MinY >= 20).Should().BeTrue($"{bounds}");
	}

	[VerifyTest]
	public void TheMarksOfTwoPartsAtOneCornerDoNotMeet()
	{
		var module = new Boxes { ["a"] = Box(0, 0, 100, 50), ["b"] = Box(0, 0, 100, 50) };
		var bounds = Of(module, "a", "b").Bounds;

		(bounds.MaxX - bounds.MinX).Should().BeGreaterThanOrEqualTo(38);
	}

	[VerifyTest]
	public void TheMarksOfOnePartStandSideBySideWithTheLastAtTheCorner()
	{
		var marks = Of(new Boxes { ["a"] = Box(0, 0, 100, 50) }, "a", "a", "a");

		marks.Bounds.Should().Be(new ShapeBounds(109 - 58, -9, 109, 9));
	}

	/// <summary>Two rows of two, a part beside both, and parts whose tops differ a little in one row.</summary>
	[VerifyTest]
	public void TheNumbersFollowTheRowsFromTheLeft()
	{
		var grid = new Boxes { ["4"] = Box(200, 100, 50, 50), ["3"] = Box(0, 100, 50, 50), ["2"] = Box(200, 0, 50, 50), ["1"] = Box(0, 10, 50, 50) };
		Order(Of(grid, "4", "3", "2", "1")).Should().Equal(["1", "2", "3", "4"]);

		var beside = new Boxes { ["3"] = Box(100, 0, 50, 200), ["2"] = Box(0, 150, 50, 50), ["1"] = Box(0, 0, 50, 50) };
		Order(Of(beside, "3", "2", "1")).Should().Equal(["1", "2", "3"]);

		var same = new Boxes { ["a"] = Box(0, 0, 50, 50), ["b"] = Box(0, 0, 50, 50) };
		Order(Of(same, "b", "a")).Should().Equal(["b", "a"]);
	}

	[VerifyTest]
	public void ANoteAboutNoDrawnPartHasNoNumber()
	{
		var marks = Of(new Boxes { ["a"] = Box(0, 0, 50, 50) }, "gone", "a");

		Order(marks).Should().Equal(["a"]);
		marks.Unplaced.Should().HaveCount(1);
		(marks.Unplaced[0].Heading, marks.Unplaced[0].Text).Should().Be(("gone", "About gone"));
		Of(new Boxes(), "gone").Bounds.IsEmpty.Should().BeTrue();
	}

	[VerifyTest]
	public void ManyPartsInALineAreNumberedInTheirOrder()
	{
		var module = new Boxes();
		var ids = Enumerable.Range(0, 500).Select(i => i.ToString("000", System.Globalization.CultureInfo.InvariantCulture)).ToArray();
		foreach (var id in ids)
		{
			// Each overlaps the next one, so no line parts them.
			module[id] = Box(ids.ToList().IndexOf(id) * 30, ids.ToList().IndexOf(id) * 30, 50, 50);
		}

		Order(Of(module, [.. ids.Reverse()])).Should().Equal(ids);
	}

	/// <summary>A type whose parts are boxes with names.</summary>
	private sealed class Boxes : DiagramModuleBase, System.Collections.IEnumerable
	{
		private readonly Dictionary<string, ShapeBounds> _boxes = [];

		public MarkSurroundings Around { get; } = new();

		public ShapeBounds this[string id]
		{
			set => _boxes[id] = value;
		}

		public override string DiagramType => "boxes";

		public override bool Detect(ReadOnlySpan<char> text) => false;

		public override MermaidDocument? ParseDocument(ReadOnlySpan<char> source, DiagramParseContext context) => null;

		public override void WriteDocument(MermaidDocument document, StringBuilder output) => throw new NotSupportedException();

		public override DiagramLayout LayoutDocument(MermaidDocument document, DiagramRenderContext context) => throw new NotSupportedException();

		public override void RenderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context) => throw new NotSupportedException();

		internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) =>
			_boxes.TryGetValue(element.Id, out var box) ? new AttentionPlace(box, box) : null;

		internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context) => Around;

		public System.Collections.IEnumerator GetEnumerator() => _boxes.GetEnumerator();
	}
}
