namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// What the research code of ipjohnson/SplashTheMusical#824 gives for the graphs of <see cref="DreadOrderSpecs"/>, in
/// the text of <see cref="DreadOrderTests.Describe"/>: for each graph its name, then its items, its cost and counters,
/// and its lists and places, or their digest past 200 items.
/// </summary>
/// <remarks>
/// The text was printed by <c>LayeredLayout.Layout</c> of the branch <c>research/layout-engine</c> at 44d8c4d3, run on
/// each graph with its limits set in the static fields and a print of its locals at the comment that begins
/// "Everything after the order is fixed", in a copy of the research project outside the repository that compiles
/// <see cref="DreadOrderSpecs"/>. It changes only when that is run again.
/// </remarks>
internal static class DreadOrderResearch
{
	/// <summary>The names of the graphs, in the order of the text.</summary>
	public static string[] Names { get; } = NamesOf();

	/// <summary>The text of the graph named <paramref name="name"/>, from its <c>graph</c> line to the next.</summary>
	public static string Of(string name)
	{
		var start = Text.IndexOf($"graph {name}\n", StringComparison.Ordinal);
		if (start < 0)
		{
			throw new ArgumentException($"No research text of {name}.");
		}

		var end = Text.IndexOf("\ngraph ", start, StringComparison.Ordinal);
		return end < 0 ? Text[start..] + "\n" : Text[start..(end + 1)];
	}

	private static string[] NamesOf()
	{
		var names = new List<string>();
		foreach (var line in Text.Split('\n'))
		{
			if (line.StartsWith("graph ", StringComparison.Ordinal))
			{
				names.Add(line[6..]);
			}
		}

		return [.. names];
	}

	private const string Text = """
		graph hand cross
		items 4 best 0 steps 8 trades 0 compared 4 checked 0 swaps 0
		list 0: 1 0
		list 1: 2 3
		place: 1 0 0 1
		graph hand weave
		items 8 best 0.06000000000000005 steps 28 trades 0 compared 24 checked 4 swaps 0
		list 0: 2 1 0
		list 1: 3 4 5
		list 2: 7 6
		place: 2 1 0 0 1 2 1 0
		graph hand long
		items 8 best 0.040000000000000036 steps 16 trades 0 compared 20 checked 4 swaps 0
		list 0: 4 0
		list 1: 6 1
		list 2: 7 2
		list 3: 5 3
		place: 1 1 1 1 0 0 0 0
		graph hand bands
		items 15 best 1.2899999999999991 steps 30 trades 0 compared 44 checked 11 swaps 0
		list 0: 0
		list 1: 5 -2 -1
		list 1: 1 6
		list 1: 3
		list 2: -2 -1
		list 2: 2
		list 2: 4
		place: 0 5 4 2 1 0 6 4 7 1 3 3 5 0 2
		graph hand swap
		items 14 best 1.2000000000000002 steps 120 trades 1 compared 84 checked 6 swaps 1
		list 0: 1 0 2
		list 1: 12 10 9 3 5
		list 2: 13 11 4 6
		list 3: 7 8
		place: 1 0 2 3 2 4 3 0 1 2 1 1 0 0
		graph hand swap SwapRule=0
		items 14 best 2.2 steps 120 trades 0 compared 56 checked 0 swaps 0
		list 0: 1 0 2
		list 1: 10 12 9 3 5
		list 2: 11 13 4 6
		list 3: 7 8
		place: 1 0 2 3 2 4 3 0 1 2 0 0 1 1
		graph hand weave StepLimit=5
		items 8 best 2.08 steps 6 trades 0 compared 24 checked 4 swaps 0
		list 0: 2 1 0
		list 1: 3 4 5
		list 2: 6 7
		place: 2 1 0 0 1 2 0 1
		graph random 4 crowded
		items 3617 best 2332.510000000008 steps 300018 trades 16 compared 993894 checked 5236 swaps 16
		digest 96dc0386878a4a32
		graph random 1
		items 10 best 0.08000000000000007 steps 24 trades 0 compared 24 checked 7 swaps 0
		list 0: 4 3 0
		list 1: 6 2
		list 2: 7 8
		list 3: 1 9
		list 4: 5
		place: 2 0 1 1 0 0 0 0 1 1
		graph random 2
		items 45 best 11.309999999999999 steps 318 trades 0 compared 364 checked 46 swaps 0
		list 0: 9
		list 1: 17 25 32 11 -2
		list 1: 12 27
		list 2: 18 -1 3 2 -2
		list 2: 26 16 1
		list 2: 28 13
		list 3: 19 -1 29 -2
		list 3: 0
		list 3: 23 7 14
		list 4: 20 24 30 -2 8
		list 4: 5 22 15
		list 5: 21 31 6 4
		list 6: 10
		place: 2 4 7 6 3 4 2 7 8 0 0 3 5 10 8 6 3 0 0 0 0 0 5 6 1 1 2 6 9 4 2 1 2 4 7 1 5 8 11 1 3 5 9 3 7
		graph random 3
		items 21 best 1.4299999999999917 steps 432 trades 0 compared 168 checked 20 swaps 0
		list 0: 14 3 6 8 16
		list 1: 17 7 0 20 18 4 2 10
		list 2: 13 12 11 19 15 5
		list 3: 1 9
		place: 2 0 6 1 5 5 2 1 3 1 7 2 1 0 0 4 4 0 4 3 3
		graph random 4
		items 217 best 179.27999999999938 steps 19578 trades 11 compared 18232 checked 1537 swaps 11
		digest 40f9e32612a61acc
		graph random 5
		items 3 best 0.03 steps 2 trades 0 compared 8 checked 4 swaps 0
		list 0: 2 0
		list 1: 1
		place: 1 0 0
		graph random 6
		items 19 best 11.839999999999996 steps 126 trades 0 compared 236 checked 54 swaps 0
		list 0: 3
		list 1: 1 -1 7 10
		list 1: 13 0
		list 2: 12 14 -1 8 11
		list 2: 4 2 9
		list 3: 5 6
		place: 3 0 4 0 3 0 1 5 7 5 6 8 0 2 1 1 4 2 6
		graph random 7
		items 16 best 8.540000000000001 steps 198 trades 0 compared 156 checked 34 swaps 0
		list 0: 3 9 0 6
		list 1: 5 12 4 14 11 13 1
		list 2: 8 15 2 10
		list 3: 7
		place: 2 6 2 0 2 0 3 0 0 1 3 4 1 5 3 1
		graph random 8
		items 93 best 35.61 steps 3192 trades 2 compared 2034 checked 198 swaps 2
		list 0: 4
		list 1: 0 60
		list 2: 81 17 35 31 77 53 6 61
		list 3: 82 18 36 -1 1 62 72
		list 3: 11 78
		list 4: 83 19 37 14 -1 46 25 63 73
		list 4: 39 9 47
		list 5: 84 20 38 45 54 10 40 48 13 26 64 74
		list 6: 85 21 12 55 15 32 41 49 69 27 65 75
		list 7: 86 22 57 7 79 33 42 50 70 28 66 76
		list 8: 87 23 58 80 5 34 43 51 2 71 29 67
		list 9: 88 24 59 8 44 52 16 56 30 68
		list 10: 3
		place: 0 7 8 0 0 4 6 3 3 6 5 4 2 8 3 4 6 1 1 1 1 1 1 1 1 10 9 9 9 10 8 3 5 5 5 2 2 2 2 5 6 6 6 6 4 3 9 7 7 7 7 7 5 5 4 3 7 2 2 2 1 7 8 11 10 10 10 11 9 8 8 9 9 12 11 11 11 4 5 4 3 0 0 0 0 0 0 0 0 3 6 4 8
		graph random 9
		items 55 best 18.120000000000005 steps 500 trades 0 compared 440 checked 33 swaps 0
		list 0: 8 -2 14
		list 0: 5
		list 1: 7 18 22
		list 2: 2 -1 45 3 23
		list 2: 16 0
		list 3: 6 40 35 36 46 19 24
		list 4: 29 15 13 41 47 37 20 25
		list 5: 30 12 32 48 42 38 21 26
		list 6: 31 9 33 43 39 27
		list 7: 10 1 34 44 4 28
		list 8: -3
		list 8: 17 11
		place: 3 1 0 6 4 2 0 0 0 1 0 2 1 2 4 1 2 1 1 5 6 6 2 7 6 7 7 5 5 0 0 0 2 2 2 2 3 5 5 4 1 3 4 3 3 5 4 4 3 1 3 1 4 0 3
		graph random 10
		items 58 best 23.699999999999978 steps 1416 trades 1 compared 786 checked 52 swaps 0
		list 0: 3 19 17 6 4
		list 1: 28 41 22 -1 34 47 38 8 39
		list 1: 25 14
		list 2: 29 42 -1 35 5 10 40
		list 2: 26 23 46
		list 3: 30 43 -1 20 7 24 15
		list 3: 27 36 9
		list 4: 31 44 -1 21 11 1
		list 4: 37 2
		list 5: 32 45 -1
		list 5: 12 13 18
		list 6: 33 0
		list 7: 16
		place: 1 8 4 0 4 8 3 8 10 5 9 7 3 4 5 10 0 2 5 1 7 6 2 4 9 4 3 3 0 0 0 0 0 0 7 7 4 3 9 11 10 1 1 1 1 1 5 8 3 6 2 6 2 6 2 5 2 6
		graph random 11
		items 9 best 0.04 steps 4 trades 0 compared 4 checked 1 swaps 0
		list 0: -1
		list 0: 2 1
		list 1: -1 0
		list 1: 3
		list 2: 4
		place: 3 2 1 1 0 0 3 0 2
		graph random 12
		items 25 best 4.420000000000001 steps 264 trades 0 compared 192 checked 25 swaps 0
		list 0: 3
		list 1: 13 18 7
		list 2: 14 19 9 4 6
		list 3: 15 20 10 8 23
		list 4: 16 21 11 5 22 24
		list 5: 17 12 0 1
		list 6: 2
		place: 2 3 0 0 3 3 4 2 3 2 2 2 1 0 0 0 0 0 1 1 1 1 4 4 5
		graph random 13 CrowdedItems=20
		items 62 best 19.710000000000004 steps 570 trades 1 compared 5052 checked 95 swaps 1
		list 0: -1
		list 0: 12
		list 1: 10 -1
		list 1: 13 37
		list 2: 18 25 -1
		list 2: 30 7 14 38
		list 3: 19 26 -1
		list 3: 32 11 31 23 1 15 39
		list 4: 20 27 -1
		list 4: 33 36 43 6 8 16 40
		list 5: 9 -1 3
		list 5: 34 44 45 17 28 41
		list 6: -1 21
		list 6: 22 35 24 5 42 29
		list 7: -1 0
		list 7: 2 4
		place: 4 7 1 9 2 4 6 4 7 0 0 4 1 2 5 8 8 5 0 0 0 8 1 6 3 1 1 1 6 6 3 5 3 3 2 2 4 3 6 9 9 7 5 5 3 4 0 2 1 4 2 7 2 10 2 10 1 8 0 7 0 3
		graph random 14 CrowdedItems=20
		items 38 best 3.5899999999999994 steps 260 trades 0 compared 1890 checked 33 swaps 0
		list 0: 4 6 2 8
		list 1: 29 7
		list 2: 16 11 25
		list 3: 33 15 22 26
		list 4: 34 17 3 27
		list 5: 35 18 30 12 1 28
		list 6: 36 19 31 10 0
		list 7: 37 20 32 23 13 24
		list 8: 21 14 9
		list 9: 5
		place: 4 4 2 2 0 0 1 1 3 2 3 1 3 4 1 1 0 1 1 1 1 0 2 3 5 2 3 3 5 0 2 2 2 0 0 0 0 0
		graph random 15 StepLimit=30
		items 197 best 155.53999999999994 steps 32 trades 22 compared 15116 checked 697 swaps 9
		list 0: -2 12
		list 0: 10
		list 1: -2 79 57
		list 1: 63 121 13 114
		list 2: -2 3 80 58
		list 2: 122 64 104 147 36 115
		list 3: -2 162 89 81 59 157
		list 3: 123 65 8 105 148 37
		list 4: -2 20 90 60 82 158
		list 4: 124 66 132 48 116 106 149 38
		list 5: -2 29 91 61 83 159 2 6
		list 5: 125 71 133 49 117 107 150 39
		list 6: -2 30 92 1 62 84 160 55 21 67
		list 6: 126 72 134 50 108 151 40 11
		list 7: -2 31 93 98 -1 85 161 56 22
		list 7: 15 141 68
		list 7: 127 73 135 51 109 152 41 44
		list 8: -2 32 94 99 -1 86 14 23
		list 8: 144 142 69
		list 8: 128 74 136 52 110 153 42 45
		list 9: -2 33 95 100 -1 87 16 139 24
		list 9: 145 143 70
		list 9: 129 75 137 53 111 154 43 46
		list 10: -2 34 96 101 -1 17 88 140 25
		list 10: 146 7
		list 10: 130 76 138 54 112 155 47
		list 11: -2 19 35 5 97 102 26
		list 11: 77 131 118 113 156
		list 12: -2 4 103 27
		list 12: 78 18 119
		list 13: 120 9 28
		list 14: 0
		place: 0 12 15 8 5 9 16 14 3 1 1 8 3 3 19 14 19 16 2 7 10 17 21 20 21 19 12 7 2 10 10 10 10 10 9 8 5 6 8 8 7 7 7 7 8 8 8 7 4 4 4 4 4 4 4 16 20 7 10 11 12 12 13 1 2 2 2 18 16 16 16 2 2 2 2 2 2 1 1 6 9 10 13 13 14 18 18 18 17 9 11 11 11 11 11 11 10 10 12 12 12 11 11 6 3 4 6 6 5 5 5 5 5 4 4 6 5 5 3 3 0 2 1 1 1 1 1 1 1 1 1 2 3 3 3 3 3 3 3 20 18 15 15 15 14 14 13 4 5 7 7 6 6 6 6 6 5 12 14 14 15 19 8 0 2 0 5 0 7 0 7 0 9 0 9 0 9 13 17 0 9 13 17 0 9 13 17 0 9 12 15 0 8 0 6 0 4
		graph random 16 Reach=1
		items 4 best 0.07 steps 2 trades 0 compared 24 checked 13 swaps 0
		list 0: 1
		list 1: 3 0
		list 2: 2
		place: 1 0 0 0
		graph random 17 TradeLimit=1
		items 8 best 0.05 steps 20 trades 0 compared 20 checked 5 swaps 0
		list 0: 2 6 4
		list 1: 3 0
		list 2: 7 1
		list 3: 5
		place: 1 1 0 0 2 0 1 0
		graph random 18 CheckLimit=10
		items 12 best 1.1999999999999993 steps 76 trades 0 compared 72 checked 11 swaps 0
		list 0: 3 7 1 4
		list 1: 11 9 10 5 6
		list 2: 0 2 8
		place: 0 2 1 0 3 3 4 1 2 1 2 0
		graph random 19 CompareLimit=300
		items 53 best 18.51999999999999 steps 486 trades 0 compared 484 checked 1 swaps 0
		list 0: 1 14
		list 1: 18 23 30 -1
		list 1: 33 39 6
		list 2: 19 24 31 -1 12
		list 2: 34 40 27
		list 3: 20 25 32 -1 2 15 37
		list 3: 41 35 28 22
		list 4: 21 26 3 -1 16 38
		list 4: 42 36 29 10
		list 5: 4 13 -1 17
		list 5: 11 8 5
		list 6: 0 7
		list 7: 9
		place: 0 0 9 2 0 5 6 1 4 0 7 3 8 1 1 10 9 7 0 0 0 0 7 1 1 1 1 6 6 6 2 2 2 4 4 5 5 11 10 5 5 4 4 3 7 3 7 3 8 3 8 2 6
		graph random 20 SwapRule=0
		items 81 best 14.690000000000005 steps 672 trades 0 compared 560 checked 0 swaps 0
		list 0: 8
		list 1: -1 40
		list 1: 5 12
		list 2: -1 -2 11 41
		list 2: 26 31 52
		list 2: 18
		list 3: -1 17 39 42
		list 3: 27 32 53
		list 4: -1 61 1 43
		list 4: 28 33 10
		list 5: -1 62 14 4 19 44
		list 5: 29 34
		list 6: -1 13 48 15 20 45
		list 6: 30 35
		list 7: -1 49 21 46
		list 7: 36 9
		list 8: -1 2 50 47 22
		list 8: 37 54 0 59
		list 9: 38 55 6 60 57 51 23
		list 10: 56 3 58 24
		list 11: 16 25
		list 12: 7
		place: 3 6 6 1 6 1 2 0 0 2 3 8 2 4 5 6 0 5 6 7 7 5 9 6 3 1 1 1 1 1 1 2 2 2 2 2 1 1 0 6 4 9 7 7 8 8 6 8 5 4 7 5 3 3 2 1 0 4 2 4 3 5 4 0 3 0 4 5 7 0 4 0 4 0 3 0 3 0 3 0 5
		""";
}
