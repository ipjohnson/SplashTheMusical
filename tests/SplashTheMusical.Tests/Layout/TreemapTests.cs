using System.Globalization;
using SplashTheMusical.Layout.Treemaps;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The port of d3-hierarchy's treemap. The expected boxes are d3-hierarchy 3.1.3's own. TreemapTests in the
/// conformance project holds the port to the treemaps of corpus/treemaps.txt.
/// </summary>
public class TreemapTests
{
	private static readonly TreemapPadding NoPadding = new(0, 0, 0, 0, 0);

	private static (TreemapNode Root, TreemapNode[] Leaves) Flat(params double[] values)
	{
		var root = new TreemapNode(0);
		var leaves = values.Select(value => new TreemapNode(value)).ToArray();
		foreach (var leaf in leaves)
		{
			root.Add(leaf);
		}

		Treemap.Sum(root);
		Treemap.SortByValue(root);
		return (root, leaves);
	}

	private static string Box(TreemapNode node) =>
		string.Create(CultureInfo.InvariantCulture, $"{node.X0},{node.Y0},{node.X1},{node.Y1}");

	[VerifyTest]
	public void SquarifyGrowsARowWhileItsAspectRatioImproves()
	{
		var (root, leaves) = Flat(1, 6, 2, 3);
		Treemap.Layout(root, 300, 100, NoPadding, round: false);
		Box(leaves[1]).Should().Be("0,0,150,100");
		Box(leaves[3]).Should().Be("150,0,275,60");
		Box(leaves[2]).Should().Be("150,60,275,100");
		Box(leaves[0]).Should().Be("275,0,300,100");
	}

	[VerifyTest]
	public void ARatioUnderOneCountsAsOne()
	{
		var (root, leaves) = Flat(1, 6, 2, 3);
		Treemap.Layout(root, 300, 100, NoPadding, round: false, ratio: 0.5);
		var half = leaves.Select(Box).ToArray();
		Treemap.Layout(root, 300, 100, NoPadding, round: false, ratio: 1);
		string.Join(' ', leaves.Select(Box)).Should().Be(string.Join(' ', half));
		Box(leaves[3]).Should().Be("150,0,225,100");
		Box(leaves[0]).Should().Be("225,66.66666666666667,300,100");
	}

	[VerifyTest]
	public void SortingKeepsTiesInOrder()
	{
		var (root, leaves) = Flat(2, 5, 2, 5, 2);
		root.Children.Should().Equal(new[] { leaves[1], leaves[3], leaves[0], leaves[2], leaves[4] });
	}

	[VerifyTest]
	public void SumCountsANaNValueAsZeroAndAddsTheChildren()
	{
		var root = new TreemapNode(0);
		var section = new TreemapNode(0);
		root.Add(section);
		section.Add(new TreemapNode(1));
		section.Add(new TreemapNode(double.NaN));
		root.Add(new TreemapNode(1));
		Treemap.Sum(root);
		root.Value.Should().Be(2);
		section.Value.Should().Be(1);
	}

	[VerifyTest]
	public void PaddingWiderThanTheNodeCollapsesItToItsMiddle()
	{
		var (root, leaves) = Flat(1, 1);
		Treemap.Layout(root, 10, 10, new TreemapPadding(4, 20, 0, 0, 0), round: true);
		Box(leaves[0]).Should().Be("0,15,10,15");
		Box(leaves[1]).Should().Be("0,15,10,15");
	}

	[VerifyTest]
	public void AddingASubtreeSetsItsDepths()
	{
		var section = new TreemapNode(0);
		var leaf = new TreemapNode(1);
		section.Add(leaf);
		var root = new TreemapNode(0);
		root.Add(section);
		section.Depth.Should().Be(1);
		leaf.Depth.Should().Be(2);
		leaf.Parent.Should().BeSameAs(section);
	}

	[VerifyTest]
	public void ANodeHasOneParent()
	{
		var root = new TreemapNode(0);
		var child = new TreemapNode(1);
		root.Add(child);
		Throws<InvalidOperationException>(() => new TreemapNode(0).Add(child));
		Throws<InvalidOperationException>(() => child.Add(root));
		Throws<ArgumentException>(() => Treemap.Layout(child, 10, 10, NoPadding, round: false));
	}

	[VerifyTest]
	public void TheOrdersAreBreadthFirstAndDepthFirst()
	{
		var root = new TreemapNode(0);
		var a = new TreemapNode(0);
		var b = new TreemapNode(4);
		var a1 = new TreemapNode(1);
		var a2 = new TreemapNode(2);
		root.Add(a);
		root.Add(b);
		a.Add(a1);
		a.Add(a2);
		Treemap.Descendants(root).Should().Equal(new[] { root, a, b, a1, a2 });
		Treemap.Leaves(root).Should().Equal(new[] { a1, a2, b });
	}
}
