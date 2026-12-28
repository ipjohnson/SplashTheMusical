using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary><see cref="DreadArena"/>: what one layout was handed is handed to the next by its place in the order.</summary>
public class DreadArenaTests
{
	[VerifyTest]
	public void ALayoutThatAsksForTheSameSizesIsHandedTheSameArraysCleared()
	{
		var arena = new DreadArena();
		var first = arena.Doubles(3);
		var second = arena.Ints(5);
		var third = arena.Bools(2);
		first[1] = 7;
		second[4] = 9;
		third[0] = true;

		arena.Reset();

		ReferenceEquals(arena.Doubles(3), first).Should().BeTrue();
		ReferenceEquals(arena.Ints(5), second).Should().BeTrue();
		ReferenceEquals(arena.Bools(2), third).Should().BeTrue();
		first[1].Should().Be(0);
		second[4].Should().Be(0);
		third[0].Should().BeFalse();
	}

	[VerifyTest]
	public void AnArrayIsNotHandedOutTwiceInOneLayout()
	{
		var arena = new DreadArena();
		var first = arena.Doubles(4);

		ReferenceEquals(arena.Doubles(4), first).Should().BeFalse();
	}

	[VerifyTest]
	public void AnotherSizeAtAPlaceMakesANewArrayAndLeavesTheLaterPlacesAsTheyWere()
	{
		var arena = new DreadArena();
		var first = arena.Ints(3);
		var second = arena.Ints(6);

		arena.Reset();
		var other = arena.Ints(4);

		other.Should().HaveCount(4);
		ReferenceEquals(other, first).Should().BeFalse();
		ReferenceEquals(arena.Ints(6), second).Should().BeTrue();
	}

	[VerifyTest]
	public void ARouteAndALevelAreHandedOutAgainAsNewOnes()
	{
		var arena = new DreadArena();
		var route = arena.Route();
		route.Push(1, 2, 0);
		var level = arena.Level(2, 1);
		level.NodeWidth[1] = 40;
		level.NodeKey[0] = 3;
		level.EdgeMinLen[0] = 2;
		level.EdgeHeads[0] = 3;
		level.EdgeTurned[0] = true;
		level.Width = 100;

		arena.Reset();

		var again = arena.Route();
		ReferenceEquals(again, route).Should().BeTrue();
		again.Count.Should().Be(0);
		var same = arena.Level(2, 1);
		ReferenceEquals(same, level).Should().BeTrue();
		same.NodeWidth[1].Should().Be(0);
		double.IsNaN(same.NodeKey[0]).Should().BeTrue();
		same.EdgeMinLen[0].Should().Be(1);
		same.EdgeHeads[0].Should().Be(1);
		same.EdgeTurned[0].Should().BeFalse();
		same.Width.Should().Be(0);
		ReferenceEquals(arena.Level(3, 1), level).Should().BeFalse();
	}

	[VerifyTest]
	public void ALevelHandedOutAgainIsAsItsConstructorLeavesIt()
	{
		var arena = new DreadArena();
		var level = arena.Level(3, 2);
		foreach (var array in new[] { level.NodeWidth, level.NodeHeight, level.NodeHint, level.NodeKey, level.NodeSpan, level.NodeBias, level.NodeX, level.NodeY, level.EdgeMinLen, level.EdgeLabelWidth, level.EdgeLabelHeight, level.EdgeTailOffset, level.EdgeHeadOffset, level.EdgeTailEnd, level.EdgeHeadEnd, level.EdgeLabelX, level.EdgeLabelY })
		{
			Array.Fill(array, 5.5);
		}

		foreach (var array in new[] { level.NodeKind, level.NodePin, level.NodeRank, level.EdgeTail, level.EdgeHead, level.EdgeHeads, level.EdgePointStart })
		{
			Array.Fill(array, 4);
		}

		foreach (var array in new[] { level.EdgeTailHeld, level.EdgeHeadHeld, level.EdgeTailShared, level.EdgeHeadShared, level.EdgePort, level.EdgeTurned })
		{
			Array.Fill(array, true);
		}

		level.Width = 9;
		level.Height = 9;
		arena.Reset();

		var again = arena.Level(3, 2);
		var made = new DreadLevel(3, 2);
		VerifyEquivalent(again.NodeWidth, made.NodeWidth);
		VerifyEquivalent(again.NodeHeight, made.NodeHeight);
		VerifyEquivalent(again.NodeKind, made.NodeKind);
		VerifyEquivalent(again.NodePin, made.NodePin);
		again.NodeHint.All(double.IsNaN).Should().BeTrue();
		again.NodeKey.All(double.IsNaN).Should().BeTrue();
		VerifyEquivalent(again.NodeSpan, made.NodeSpan);
		VerifyEquivalent(again.NodeBias, made.NodeBias);
		VerifyEquivalent(again.NodeX, made.NodeX);
		VerifyEquivalent(again.NodeY, made.NodeY);
		VerifyEquivalent(again.NodeRank, made.NodeRank);
		VerifyEquivalent(again.EdgeTail, made.EdgeTail);
		VerifyEquivalent(again.EdgeHead, made.EdgeHead);
		VerifyEquivalent(again.EdgeMinLen, made.EdgeMinLen);
		VerifyEquivalent(again.EdgeLabelWidth, made.EdgeLabelWidth);
		VerifyEquivalent(again.EdgeLabelHeight, made.EdgeLabelHeight);
		VerifyEquivalent(again.EdgeTailOffset, made.EdgeTailOffset);
		VerifyEquivalent(again.EdgeHeadOffset, made.EdgeHeadOffset);
		VerifyEquivalent(again.EdgeTailHeld, made.EdgeTailHeld);
		VerifyEquivalent(again.EdgeHeadHeld, made.EdgeHeadHeld);
		VerifyEquivalent(again.EdgeTailShared, made.EdgeTailShared);
		VerifyEquivalent(again.EdgeHeadShared, made.EdgeHeadShared);
		VerifyEquivalent(again.EdgeTailEnd, made.EdgeTailEnd);
		VerifyEquivalent(again.EdgeHeadEnd, made.EdgeHeadEnd);
		VerifyEquivalent(again.EdgeHeads, made.EdgeHeads);
		VerifyEquivalent(again.EdgePort, made.EdgePort);
		VerifyEquivalent(again.EdgeTurned, made.EdgeTurned);
		VerifyEquivalent(again.EdgeLabelX, made.EdgeLabelX);
		VerifyEquivalent(again.EdgeLabelY, made.EdgeLabelY);
		VerifyEquivalent(again.EdgePointStart, made.EdgePointStart);
		again.Width.Should().Be(0);
		again.Height.Should().Be(0);
	}
}
