namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// What the research code of ipjohnson/SplashTheMusical#824 gives for the graphs of <see cref="DreadLayersTests"/>, at
/// compaction 0, 0.5 and 1, in the text of <see cref="DreadLayersTests.Describe"/>.
/// </summary>
/// <remarks>
/// The texts were printed by <c>LayeredLayout.Layout</c> of the branch <c>research/layout-engine</c> at 44d8c4d3, run on
/// the same graphs with a print of its locals after the border items are made, in a copy of the research project
/// outside the repository. They change only when that is run again.
/// </remarks>
internal static class DreadLayersResearch
{
	public static string Of(string graph, double compaction) => (graph, compaction) switch
	{
		("mixed", 0) => MixedNone,
		("mixed", 0.5) => MixedHalf,
		("mixed", 1) => MixedFull,
		("fan", 0) => FanNone,
		("fan", 0.5) => FanHalf,
		("fan", 1) => FanFull,
		("steps", 0) => StepsNone,
		("steps", 0.5) => StepsHalf,
		("steps", 1) => StepsFull,
		_ => throw new ArgumentException($"No research text of {graph} at {compaction}."),
	};

	private const string MixedNone = """
		turned: 2
		skipped: 8
		ranks: 4
		rank: 0 1 2 1 2 3 2 1 3
		band: -1 -1 0 1 1 1 -1 -1 1
		band 0: side ranks 2 to 2 key 20
		band 1: outer ranks 1 to 3 key 30
		node item: 0 1 2 3 4 5 6 7 8
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 30 in [] out [0 2 4 7]
		item 1: kind 0 node 1 band -1 rank 1 key 10 breadth 32 in [0] out [1]
		item 2: kind 0 node 2 band 0 rank 2 key 20 breadth 34 in [1 3 11] out []
		item 3: kind 0 node 3 band 1 rank 1 key 30 breadth 36 in [4] out [5 12]
		item 4: kind 0 node 4 band 1 rank 2 key 40 breadth 38 in [5] out [6]
		item 5: kind 0 node 5 band 1 rank 3 key 50 breadth 40 in [6 9 10] out []
		item 6: kind 0 node 6 band -1 rank 2 key 1000000006 breadth 42 in [] out [10]
		item 7: kind 0 node 7 band -1 rank 1 key 5 breadth 44 in [] out [11]
		item 8: kind 0 node 8 band 1 rank 3 key 60 breadth 46 in [13] out []
		item 9: kind 1 node -1 band -1 rank 1 key 0.003 breadth 12 in [2] out [3]
		item 10: kind 1 node -1 band 1 rank 1 key 0.007 breadth 12 in [7] out [8]
		item 11: kind 1 node -1 band 1 rank 2 key 0.007 breadth 12 in [8] out [9]
		item 12: kind 1 node -1 band 1 rank 2 key 30.011 breadth 12 in [12] out [13]
		item 13: kind 2 node -1 band 1 rank 1 key 0 breadth 34 in [] out []
		item 14: kind 3 node -1 band 1 rank 1 key 0 breadth 12 in [] out []
		item 15: kind 2 node -1 band 0 rank 2 key 0 breadth 34 in [] out []
		item 16: kind 3 node -1 band 0 rank 2 key 0 breadth 12 in [] out []
		item 17: kind 2 node -1 band 1 rank 2 key 0 breadth 34 in [] out []
		item 18: kind 3 node -1 band 1 rank 2 key 0 breadth 12 in [] out []
		item 19: kind 2 node -1 band 1 rank 3 key 0 breadth 34 in [] out []
		item 20: kind 3 node -1 band 1 rank 3 key 0 breadth 12 in [] out []
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 0 to 9 edge 2 label 0 by 0
		seg 3: 9 to 2 edge 2 label 0 by 0
		seg 4: 0 to 3 edge 3 label 0 by 0
		seg 5: 3 to 4 edge 4 label 14 by 30
		seg 6: 4 to 5 edge 5 label 0 by 0
		seg 7: 0 to 10 edge 6 label 0 by 0
		seg 8: 10 to 11 edge 6 label 0 by 0
		seg 9: 11 to 5 edge 6 label 15 by 40
		seg 10: 6 to 5 edge 7 label 0 by 0
		seg 11: 7 to 2 edge 9 label 0 by 0
		seg 12: 3 to 12 edge 10 label 0 by 0
		seg 13: 12 to 8 edge 10 label 0 by 0
		joined:
		chain 0: 0
		chain 1: 1
		chain 2: 2 3
		chain 3: 4
		chain 4: 5
		chain 5: 6
		chain 6: 7 8 9
		chain 7: 10
		chain 9: 11
		chain 10: 12 13
		border 1 1: 13 14
		border 2 0: 15 16
		border 2 1: 17 18
		border 3 1: 19 20
		""";

	private const string MixedHalf = """
		turned: 2
		skipped: 8
		ranks: 4
		rank: 0 1 2 1 2 3 2 1 3
		band: -1 -1 0 1 1 1 -1 -1 1
		band 0: side ranks 2 to 2 key 20
		band 1: outer ranks 1 to 3 key 30
		node item: 0 1 2 3 4 5 6 7 8
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 30 in [] out [0 2 4]
		item 1: kind 0 node 1 band -1 rank 1 key 10 breadth 32 in [0] out [1]
		item 2: kind 0 node 2 band 0 rank 2 key 20 breadth 34 in [1 3 10] out []
		item 3: kind 0 node 3 band 1 rank 1 key 30 breadth 36 in [4] out [5 11]
		item 4: kind 0 node 4 band 1 rank 2 key 40 breadth 38 in [5] out [6]
		item 5: kind 0 node 5 band 1 rank 3 key 50 breadth 40 in [6 8 9] out []
		item 6: kind 0 node 6 band -1 rank 2 key 1000000006 breadth 42 in [] out [9]
		item 7: kind 0 node 7 band -1 rank 1 key 5 breadth 44 in [] out [10]
		item 8: kind 0 node 8 band 1 rank 3 key 60 breadth 46 in [12] out []
		item 9: kind 1 node -1 band -1 rank 1 key 0.003 breadth 12 in [2] out [3 7]
		item 10: kind 1 node -1 band 1 rank 2 key 0.007 breadth 12 in [7] out [8]
		item 11: kind 1 node -1 band 1 rank 2 key 30.011 breadth 12 in [11] out [12]
		item 12: kind 2 node -1 band 1 rank 1 key 0 breadth 34 in [] out []
		item 13: kind 3 node -1 band 1 rank 1 key 0 breadth 12 in [] out []
		item 14: kind 2 node -1 band 0 rank 2 key 0 breadth 34 in [] out []
		item 15: kind 3 node -1 band 0 rank 2 key 0 breadth 12 in [] out []
		item 16: kind 2 node -1 band 1 rank 2 key 0 breadth 34 in [] out []
		item 17: kind 3 node -1 band 1 rank 2 key 0 breadth 12 in [] out []
		item 18: kind 2 node -1 band 1 rank 3 key 0 breadth 34 in [] out []
		item 19: kind 3 node -1 band 1 rank 3 key 0 breadth 12 in [] out []
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 0 to 9 edge 2 label 0 by 0
		seg 3: 9 to 2 edge 2 label 0 by 0
		seg 4: 0 to 3 edge 3 label 0 by 0
		seg 5: 3 to 4 edge 4 label 14 by 30
		seg 6: 4 to 5 edge 5 label 0 by 0
		seg 7: 9 to 10 edge 6 label 0 by 0
		seg 8: 10 to 5 edge 6 label 15 by 40
		seg 9: 6 to 5 edge 7 label 0 by 0
		seg 10: 7 to 2 edge 9 label 0 by 0
		seg 11: 3 to 11 edge 10 label 0 by 0
		seg 12: 11 to 8 edge 10 label 0 by 0
		joined: 2 6
		chain 0: 0
		chain 1: 1
		chain 2: 2 3
		chain 3: 4
		chain 4: 5
		chain 5: 6
		chain 6: 2 7 8
		chain 7: 9
		chain 9: 10
		chain 10: 11 12
		border 1 1: 12 13
		border 2 0: 14 15
		border 2 1: 16 17
		border 3 1: 18 19
		""";

	private const string MixedFull = """
		turned: 2
		skipped: 8
		ranks: 4
		rank: 0 1 2 1 2 3 2 1 3
		band: -1 -1 0 1 1 1 -1 -1 1
		band 0: side ranks 2 to 2 key 20
		band 1: outer ranks 1 to 3 key 30
		node item: 0 1 2 3 4 5 6 7 8
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 30 in [] out [0 2 4]
		item 1: kind 0 node 1 band -1 rank 1 key 10 breadth 32 in [0] out [1]
		item 2: kind 0 node 2 band 0 rank 2 key 20 breadth 34 in [1 3 10] out []
		item 3: kind 0 node 3 band 1 rank 1 key 30 breadth 36 in [4] out [5 11]
		item 4: kind 0 node 4 band 1 rank 2 key 40 breadth 38 in [5] out [6]
		item 5: kind 0 node 5 band 1 rank 3 key 50 breadth 40 in [6 8 9] out []
		item 6: kind 0 node 6 band -1 rank 2 key 1000000006 breadth 42 in [] out [9]
		item 7: kind 0 node 7 band -1 rank 1 key 5 breadth 44 in [] out [10]
		item 8: kind 0 node 8 band 1 rank 3 key 60 breadth 46 in [12] out []
		item 9: kind 1 node -1 band -1 rank 1 key 0.003 breadth 12 in [2] out [3 7]
		item 10: kind 1 node -1 band 1 rank 2 key 0.007 breadth 12 in [7] out [8]
		item 11: kind 1 node -1 band 1 rank 2 key 30.011 breadth 12 in [11] out [12]
		item 12: kind 2 node -1 band 1 rank 1 key 0 breadth 34 in [] out []
		item 13: kind 3 node -1 band 1 rank 1 key 0 breadth 12 in [] out []
		item 14: kind 2 node -1 band 0 rank 2 key 0 breadth 34 in [] out []
		item 15: kind 3 node -1 band 0 rank 2 key 0 breadth 12 in [] out []
		item 16: kind 2 node -1 band 1 rank 2 key 0 breadth 34 in [] out []
		item 17: kind 3 node -1 band 1 rank 2 key 0 breadth 12 in [] out []
		item 18: kind 2 node -1 band 1 rank 3 key 0 breadth 34 in [] out []
		item 19: kind 3 node -1 band 1 rank 3 key 0 breadth 12 in [] out []
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 0 to 9 edge 2 label 0 by 0
		seg 3: 9 to 2 edge 2 label 0 by 0
		seg 4: 0 to 3 edge 3 label 0 by 0
		seg 5: 3 to 4 edge 4 label 14 by 30
		seg 6: 4 to 5 edge 5 label 0 by 0
		seg 7: 9 to 10 edge 6 label 0 by 0
		seg 8: 10 to 5 edge 6 label 15 by 40
		seg 9: 6 to 5 edge 7 label 0 by 0
		seg 10: 7 to 2 edge 9 label 0 by 0
		seg 11: 3 to 11 edge 10 label 0 by 0
		seg 12: 11 to 8 edge 10 label 0 by 0
		joined: 2 6
		chain 0: 0
		chain 1: 1
		chain 2: 2 3
		chain 3: 4
		chain 4: 5
		chain 5: 6
		chain 6: 2 7 8
		chain 7: 9
		chain 9: 10
		chain 10: 11 12
		border 1 1: 12 13
		border 2 0: 14 15
		border 2 1: 16 17
		border 3 1: 18 19
		""";

	private const string FanNone = """
		turned:
		skipped:
		ranks: 5
		rank: 0 1 2 3 4
		band: -1 -1 -1 0 0
		band 0: end ranks 3 to 4 key 3
		node item: 0 1 2 3 4
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 50 in [] out [0 4 8 11 13]
		item 1: kind 0 node 1 band -1 rank 1 key 1 breadth 50 in [0] out [1 17]
		item 2: kind 0 node 2 band -1 rank 2 key 2 breadth 50 in [1 12] out [2]
		item 3: kind 0 node 3 band 0 rank 3 key 3 breadth 50 in [2 10] out [3]
		item 4: kind 0 node 4 band 0 rank 4 key 4 breadth 50 in [3 7 16 19] out []
		item 5: kind 1 node -1 band -1 rank 1 key 0.005 breadth 12 in [4] out [5]
		item 6: kind 1 node -1 band -1 rank 2 key 0.005 breadth 12 in [5] out [6]
		item 7: kind 1 node -1 band 0 rank 3 key 0.005 breadth 12 in [6] out [7]
		item 8: kind 1 node -1 band -1 rank 1 key 0.006 breadth 12 in [8] out [9]
		item 9: kind 1 node -1 band -1 rank 2 key 0.006 breadth 12 in [9] out [10]
		item 10: kind 1 node -1 band -1 rank 1 key 0.007 breadth 12 in [11] out [12]
		item 11: kind 1 node -1 band -1 rank 1 key 0.008 breadth 12 in [13] out [14]
		item 12: kind 1 node -1 band -1 rank 2 key 0.008 breadth 12 in [14] out [15]
		item 13: kind 1 node -1 band 0 rank 3 key 0.008 breadth 12 in [15] out [16]
		item 14: kind 1 node -1 band -1 rank 2 key 1.009 breadth 12 in [17] out [18]
		item 15: kind 1 node -1 band 0 rank 3 key 1.009 breadth 12 in [18] out [19]
		item 16: kind 2 node -1 band 0 rank 3 key 0 breadth 34 in [] out []
		item 17: kind 3 node -1 band 0 rank 3 key 0 breadth 12 in [] out []
		item 18: kind 2 node -1 band 0 rank 4 key 0 breadth 34 in [] out []
		item 19: kind 3 node -1 band 0 rank 4 key 0 breadth 12 in [] out []
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 2 to 3 edge 2 label 0 by 0
		seg 3: 3 to 4 edge 3 label 0 by 0
		seg 4: 0 to 5 edge 4 label 0 by 0
		seg 5: 5 to 6 edge 4 label 0 by 0
		seg 6: 6 to 7 edge 4 label 0 by 0
		seg 7: 7 to 4 edge 4 label 0 by 0
		seg 8: 0 to 8 edge 5 label 0 by 0
		seg 9: 8 to 9 edge 5 label 0 by 0
		seg 10: 9 to 3 edge 5 label 0 by 0
		seg 11: 0 to 10 edge 6 label 0 by 0
		seg 12: 10 to 2 edge 6 label 0 by 0
		seg 13: 0 to 11 edge 7 label 0 by 0
		seg 14: 11 to 12 edge 7 label 0 by 0
		seg 15: 12 to 13 edge 7 label 0 by 0
		seg 16: 13 to 4 edge 7 label 0 by 0
		seg 17: 1 to 14 edge 8 label 0 by 0
		seg 18: 14 to 15 edge 8 label 0 by 0
		seg 19: 15 to 4 edge 8 label 0 by 0
		joined:
		chain 0: 0
		chain 1: 1
		chain 2: 2
		chain 3: 3
		chain 4: 4 5 6 7
		chain 5: 8 9 10
		chain 6: 11 12
		chain 7: 13 14 15 16
		chain 8: 17 18 19
		border 3 0: 16 17
		border 4 0: 18 19
		""";

	private const string FanHalf = """
		turned:
		skipped:
		ranks: 5
		rank: 0 1 2 3 4
		band: -1 -1 -1 0 0
		band 0: end ranks 3 to 4 key 3
		node item: 0 1 2 3 4
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 50 in [] out [0 4 9 11]
		item 1: kind 0 node 1 band -1 rank 1 key 1 breadth 50 in [0] out [1 15]
		item 2: kind 0 node 2 band -1 rank 2 key 2 breadth 50 in [1 10] out [2]
		item 3: kind 0 node 3 band 0 rank 3 key 3 breadth 50 in [2 8] out [3]
		item 4: kind 0 node 4 band 0 rank 4 key 4 breadth 50 in [3 7 14 17] out []
		item 5: kind 1 node -1 band -1 rank 1 key 0.005 breadth 12 in [4] out [5]
		item 6: kind 1 node -1 band -1 rank 2 key 0.005 breadth 12 in [5] out [6 8]
		item 7: kind 1 node -1 band 0 rank 3 key 0.005 breadth 12 in [6] out [7]
		item 8: kind 1 node -1 band -1 rank 1 key 0.007 breadth 12 in [9] out [10]
		item 9: kind 1 node -1 band -1 rank 1 key 0.008 breadth 12 in [11] out [12]
		item 10: kind 1 node -1 band -1 rank 2 key 0.008 breadth 12 in [12] out [13]
		item 11: kind 1 node -1 band 0 rank 3 key 0.008 breadth 12 in [13] out [14]
		item 12: kind 1 node -1 band -1 rank 2 key 1.009 breadth 12 in [15] out [16]
		item 13: kind 1 node -1 band 0 rank 3 key 1.009 breadth 12 in [16] out [17]
		item 14: kind 2 node -1 band 0 rank 3 key 0 breadth 34 in [] out []
		item 15: kind 3 node -1 band 0 rank 3 key 0 breadth 12 in [] out []
		item 16: kind 2 node -1 band 0 rank 4 key 0 breadth 34 in [] out []
		item 17: kind 3 node -1 band 0 rank 4 key 0 breadth 12 in [] out []
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 2 to 3 edge 2 label 0 by 0
		seg 3: 3 to 4 edge 3 label 0 by 0
		seg 4: 0 to 5 edge 4 label 0 by 0
		seg 5: 5 to 6 edge 4 label 0 by 0
		seg 6: 6 to 7 edge 4 label 0 by 0
		seg 7: 7 to 4 edge 4 label 0 by 0
		seg 8: 6 to 3 edge 5 label 0 by 0
		seg 9: 0 to 8 edge 6 label 0 by 0
		seg 10: 8 to 2 edge 6 label 0 by 0
		seg 11: 0 to 9 edge 7 label 0 by 0
		seg 12: 9 to 10 edge 7 label 0 by 0
		seg 13: 10 to 11 edge 7 label 0 by 0
		seg 14: 11 to 4 edge 7 label 0 by 0
		seg 15: 1 to 12 edge 8 label 0 by 0
		seg 16: 12 to 13 edge 8 label 0 by 0
		seg 17: 13 to 4 edge 8 label 0 by 0
		joined: 4 5
		chain 0: 0
		chain 1: 1
		chain 2: 2
		chain 3: 3
		chain 4: 4 5 6 7
		chain 5: 4 5 8
		chain 6: 9 10
		chain 7: 11 12 13 14
		chain 8: 15 16 17
		border 3 0: 14 15
		border 4 0: 16 17
		""";

	private const string FanFull = """
		turned:
		skipped:
		ranks: 5
		rank: 0 1 2 3 4
		band: -1 -1 -1 0 0
		band 0: end ranks 3 to 4 key 3
		node item: 0 1 2 3 4
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 50 in [] out [0 4 10]
		item 1: kind 0 node 1 band -1 rank 1 key 1 breadth 50 in [0] out [1 14]
		item 2: kind 0 node 2 band -1 rank 2 key 2 breadth 50 in [1 9] out [2]
		item 3: kind 0 node 3 band 0 rank 3 key 3 breadth 50 in [2 8] out [3]
		item 4: kind 0 node 4 band 0 rank 4 key 4 breadth 50 in [3 7 13 16] out []
		item 5: kind 1 node -1 band -1 rank 1 key 0.005 breadth 12 in [4] out [5 9]
		item 6: kind 1 node -1 band -1 rank 2 key 0.005 breadth 12 in [5] out [6 8]
		item 7: kind 1 node -1 band 0 rank 3 key 0.005 breadth 12 in [6] out [7]
		item 8: kind 1 node -1 band -1 rank 1 key 0.008 breadth 12 in [10] out [11]
		item 9: kind 1 node -1 band -1 rank 2 key 0.008 breadth 12 in [11] out [12]
		item 10: kind 1 node -1 band 0 rank 3 key 0.008 breadth 12 in [12] out [13]
		item 11: kind 1 node -1 band -1 rank 2 key 1.009 breadth 12 in [14] out [15]
		item 12: kind 1 node -1 band 0 rank 3 key 1.009 breadth 12 in [15] out [16]
		item 13: kind 2 node -1 band 0 rank 3 key 0 breadth 34 in [] out []
		item 14: kind 3 node -1 band 0 rank 3 key 0 breadth 12 in [] out []
		item 15: kind 2 node -1 band 0 rank 4 key 0 breadth 34 in [] out []
		item 16: kind 3 node -1 band 0 rank 4 key 0 breadth 12 in [] out []
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 2 to 3 edge 2 label 0 by 0
		seg 3: 3 to 4 edge 3 label 0 by 0
		seg 4: 0 to 5 edge 4 label 0 by 0
		seg 5: 5 to 6 edge 4 label 0 by 0
		seg 6: 6 to 7 edge 4 label 0 by 0
		seg 7: 7 to 4 edge 4 label 0 by 0
		seg 8: 6 to 3 edge 5 label 0 by 0
		seg 9: 5 to 2 edge 6 label 0 by 0
		seg 10: 0 to 8 edge 7 label 0 by 0
		seg 11: 8 to 9 edge 7 label 0 by 0
		seg 12: 9 to 10 edge 7 label 0 by 0
		seg 13: 10 to 4 edge 7 label 0 by 0
		seg 14: 1 to 11 edge 8 label 0 by 0
		seg 15: 11 to 12 edge 8 label 0 by 0
		seg 16: 12 to 4 edge 8 label 0 by 0
		joined: 4 5 6
		chain 0: 0
		chain 1: 1
		chain 2: 2
		chain 3: 3
		chain 4: 4 5 6 7
		chain 5: 4 5 8
		chain 6: 4 9
		chain 7: 10 11 12 13
		chain 8: 14 15 16
		border 3 0: 13 14
		border 4 0: 15 16
		""";

	private const string StepsNone = """
		turned:
		skipped:
		ranks: 6
		rank: 0 1 2 3 4 5
		band: -1 -1 -1 -1 -1 -1
		node item: 0 1 2 3 4 5
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 40 in [] out [0 5 7 11 21 26]
		item 1: kind 0 node 1 band -1 rank 1 key 1 breadth 40 in [0] out [1 14 18]
		item 2: kind 0 node 2 band -1 rank 2 key 2 breadth 40 in [1 6] out [2]
		item 3: kind 0 node 3 band -1 rank 3 key 3 breadth 40 in [2 13] out [3]
		item 4: kind 0 node 4 band -1 rank 4 key 4 breadth 40 in [3 10 20] out [4]
		item 5: kind 0 node 5 band -1 rank 5 key 5 breadth 40 in [4 17 25 30] out []
		item 6: kind 1 node -1 band -1 rank 1 key 0.006 breadth 12 in [5] out [6]
		item 7: kind 1 node -1 band -1 rank 1 key 0.007 breadth 12 in [7] out [8]
		item 8: kind 1 node -1 band -1 rank 2 key 0.007 breadth 12 in [8] out [9]
		item 9: kind 1 node -1 band -1 rank 3 key 0.007 breadth 12 in [9] out [10]
		item 10: kind 1 node -1 band -1 rank 1 key 0.008 breadth 12 in [11] out [12]
		item 11: kind 1 node -1 band -1 rank 2 key 0.008 breadth 12 in [12] out [13]
		item 12: kind 1 node -1 band -1 rank 2 key 1.009 breadth 12 in [14] out [15]
		item 13: kind 1 node -1 band -1 rank 3 key 1.009 breadth 12 in [15] out [16]
		item 14: kind 1 node -1 band -1 rank 4 key 1.009 breadth 12 in [16] out [17]
		item 15: kind 1 node -1 band -1 rank 2 key 1.01 breadth 12 in [18] out [19]
		item 16: kind 1 node -1 band -1 rank 3 key 1.01 breadth 12 in [19] out [20]
		item 17: kind 1 node -1 band -1 rank 1 key 0.011 breadth 12 in [21] out [22]
		item 18: kind 1 node -1 band -1 rank 2 key 0.011 breadth 12 in [22] out [23]
		item 19: kind 1 node -1 band -1 rank 3 key 0.011 breadth 12 in [23] out [24]
		item 20: kind 1 node -1 band -1 rank 4 key 0.011 breadth 12 in [24] out [25]
		item 21: kind 1 node -1 band -1 rank 1 key 0.012 breadth 12 in [26] out [27]
		item 22: kind 1 node -1 band -1 rank 2 key 0.012 breadth 12 in [27] out [28]
		item 23: kind 1 node -1 band -1 rank 3 key 0.012 breadth 12 in [28] out [29]
		item 24: kind 1 node -1 band -1 rank 4 key 0.012 breadth 12 in [29] out [30]
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 2 to 3 edge 2 label 0 by 0
		seg 3: 3 to 4 edge 3 label 0 by 0
		seg 4: 4 to 5 edge 4 label 0 by 0
		seg 5: 0 to 6 edge 5 label 0 by 0
		seg 6: 6 to 2 edge 5 label 0 by 0
		seg 7: 0 to 7 edge 6 label 0 by 0
		seg 8: 7 to 8 edge 6 label 0 by 0
		seg 9: 8 to 9 edge 6 label 0 by 0
		seg 10: 9 to 4 edge 6 label 24 by 12
		seg 11: 0 to 10 edge 7 label 0 by 0
		seg 12: 10 to 11 edge 7 label 0 by 0
		seg 13: 11 to 3 edge 7 label 0 by 0
		seg 14: 1 to 12 edge 8 label 0 by 0
		seg 15: 12 to 13 edge 8 label 0 by 0
		seg 16: 13 to 14 edge 8 label 0 by 0
		seg 17: 14 to 5 edge 8 label 0 by 0
		seg 18: 1 to 15 edge 9 label 0 by 0
		seg 19: 15 to 16 edge 9 label 0 by 0
		seg 20: 16 to 4 edge 9 label 0 by 0
		seg 21: 0 to 17 edge 10 label 0 by 0
		seg 22: 17 to 18 edge 10 label 0 by 0
		seg 23: 18 to 19 edge 10 label 0 by 0
		seg 24: 19 to 20 edge 10 label 0 by 0
		seg 25: 20 to 5 edge 10 label 0 by 0
		seg 26: 0 to 21 edge 11 label 0 by 0
		seg 27: 21 to 22 edge 11 label 0 by 0
		seg 28: 22 to 23 edge 11 label 0 by 0
		seg 29: 23 to 24 edge 11 label 0 by 0
		seg 30: 24 to 5 edge 11 label 0 by 0
		joined:
		chain 0: 0
		chain 1: 1
		chain 2: 2
		chain 3: 3
		chain 4: 4
		chain 5: 5 6
		chain 6: 7 8 9 10
		chain 7: 11 12 13
		chain 8: 14 15 16 17
		chain 9: 18 19 20
		chain 10: 21 22 23 24 25
		chain 11: 26 27 28 29 30
		""";

	private const string StepsHalf = """
		turned:
		skipped:
		ranks: 6
		rank: 0 1 2 3 4 5
		band: -1 -1 -1 -1 -1 -1
		node item: 0 1 2 3 4 5
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 40 in [] out [0 5 7 17 22]
		item 1: kind 0 node 1 band -1 rank 1 key 1 breadth 40 in [0] out [1 12]
		item 2: kind 0 node 2 band -1 rank 2 key 2 breadth 40 in [1 6] out [2]
		item 3: kind 0 node 3 band -1 rank 3 key 3 breadth 40 in [2 11] out [3]
		item 4: kind 0 node 4 band -1 rank 4 key 4 breadth 40 in [3 10 16] out [4]
		item 5: kind 0 node 5 band -1 rank 5 key 5 breadth 40 in [4 15 21 26] out []
		item 6: kind 1 node -1 band -1 rank 1 key 0.006 breadth 12 in [5] out [6]
		item 7: kind 1 node -1 band -1 rank 1 key 0.007 breadth 12 in [7] out [8]
		item 8: kind 1 node -1 band -1 rank 2 key 0.007 breadth 12 in [8] out [9 11]
		item 9: kind 1 node -1 band -1 rank 3 key 0.007 breadth 12 in [9] out [10]
		item 10: kind 1 node -1 band -1 rank 2 key 1.009 breadth 12 in [12] out [13]
		item 11: kind 1 node -1 band -1 rank 3 key 1.009 breadth 12 in [13] out [14 16]
		item 12: kind 1 node -1 band -1 rank 4 key 1.009 breadth 12 in [14] out [15]
		item 13: kind 1 node -1 band -1 rank 1 key 0.011 breadth 12 in [17] out [18]
		item 14: kind 1 node -1 band -1 rank 2 key 0.011 breadth 12 in [18] out [19]
		item 15: kind 1 node -1 band -1 rank 3 key 0.011 breadth 12 in [19] out [20]
		item 16: kind 1 node -1 band -1 rank 4 key 0.011 breadth 12 in [20] out [21]
		item 17: kind 1 node -1 band -1 rank 1 key 0.012 breadth 12 in [22] out [23]
		item 18: kind 1 node -1 band -1 rank 2 key 0.012 breadth 12 in [23] out [24]
		item 19: kind 1 node -1 band -1 rank 3 key 0.012 breadth 12 in [24] out [25]
		item 20: kind 1 node -1 band -1 rank 4 key 0.012 breadth 12 in [25] out [26]
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 2 to 3 edge 2 label 0 by 0
		seg 3: 3 to 4 edge 3 label 0 by 0
		seg 4: 4 to 5 edge 4 label 0 by 0
		seg 5: 0 to 6 edge 5 label 0 by 0
		seg 6: 6 to 2 edge 5 label 0 by 0
		seg 7: 0 to 7 edge 6 label 0 by 0
		seg 8: 7 to 8 edge 6 label 0 by 0
		seg 9: 8 to 9 edge 6 label 0 by 0
		seg 10: 9 to 4 edge 6 label 24 by 12
		seg 11: 8 to 3 edge 7 label 0 by 0
		seg 12: 1 to 10 edge 8 label 0 by 0
		seg 13: 10 to 11 edge 8 label 0 by 0
		seg 14: 11 to 12 edge 8 label 0 by 0
		seg 15: 12 to 5 edge 8 label 0 by 0
		seg 16: 11 to 4 edge 9 label 0 by 0
		seg 17: 0 to 13 edge 10 label 0 by 0
		seg 18: 13 to 14 edge 10 label 0 by 0
		seg 19: 14 to 15 edge 10 label 0 by 0
		seg 20: 15 to 16 edge 10 label 0 by 0
		seg 21: 16 to 5 edge 10 label 0 by 0
		seg 22: 0 to 17 edge 11 label 0 by 0
		seg 23: 17 to 18 edge 11 label 0 by 0
		seg 24: 18 to 19 edge 11 label 0 by 0
		seg 25: 19 to 20 edge 11 label 0 by 0
		seg 26: 20 to 5 edge 11 label 0 by 0
		joined: 6 7 8 9
		chain 0: 0
		chain 1: 1
		chain 2: 2
		chain 3: 3
		chain 4: 4
		chain 5: 5 6
		chain 6: 7 8 9 10
		chain 7: 7 8 11
		chain 8: 12 13 14 15
		chain 9: 12 13 16
		chain 10: 17 18 19 20 21
		chain 11: 22 23 24 25 26
		""";

	private const string StepsFull = """
		turned:
		skipped:
		ranks: 6
		rank: 0 1 2 3 4 5
		band: -1 -1 -1 -1 -1 -1
		node item: 0 1 2 3 4 5
		item 0: kind 0 node 0 band -1 rank 0 key 0 breadth 40 in [] out [0 5 16 21]
		item 1: kind 0 node 1 band -1 rank 1 key 1 breadth 40 in [0] out [1 11]
		item 2: kind 0 node 2 band -1 rank 2 key 2 breadth 40 in [1 6] out [2]
		item 3: kind 0 node 3 band -1 rank 3 key 3 breadth 40 in [2 10] out [3]
		item 4: kind 0 node 4 band -1 rank 4 key 4 breadth 40 in [3 9 15] out [4]
		item 5: kind 0 node 5 band -1 rank 5 key 5 breadth 40 in [4 14 20 25] out []
		item 6: kind 1 node -1 band -1 rank 1 key 0.006 breadth 12 in [5] out [6 7]
		item 7: kind 1 node -1 band -1 rank 2 key 0.007 breadth 12 in [7] out [8 10]
		item 8: kind 1 node -1 band -1 rank 3 key 0.007 breadth 12 in [8] out [9]
		item 9: kind 1 node -1 band -1 rank 2 key 1.009 breadth 12 in [11] out [12]
		item 10: kind 1 node -1 band -1 rank 3 key 1.009 breadth 12 in [12] out [13 15]
		item 11: kind 1 node -1 band -1 rank 4 key 1.009 breadth 12 in [13] out [14]
		item 12: kind 1 node -1 band -1 rank 1 key 0.011 breadth 12 in [16] out [17]
		item 13: kind 1 node -1 band -1 rank 2 key 0.011 breadth 12 in [17] out [18]
		item 14: kind 1 node -1 band -1 rank 3 key 0.011 breadth 12 in [18] out [19]
		item 15: kind 1 node -1 band -1 rank 4 key 0.011 breadth 12 in [19] out [20]
		item 16: kind 1 node -1 band -1 rank 1 key 0.012 breadth 12 in [21] out [22]
		item 17: kind 1 node -1 band -1 rank 2 key 0.012 breadth 12 in [22] out [23]
		item 18: kind 1 node -1 band -1 rank 3 key 0.012 breadth 12 in [23] out [24]
		item 19: kind 1 node -1 band -1 rank 4 key 0.012 breadth 12 in [24] out [25]
		seg 0: 0 to 1 edge 0 label 0 by 0
		seg 1: 1 to 2 edge 1 label 0 by 0
		seg 2: 2 to 3 edge 2 label 0 by 0
		seg 3: 3 to 4 edge 3 label 0 by 0
		seg 4: 4 to 5 edge 4 label 0 by 0
		seg 5: 0 to 6 edge 5 label 0 by 0
		seg 6: 6 to 2 edge 5 label 0 by 0
		seg 7: 6 to 7 edge 6 label 0 by 0
		seg 8: 7 to 8 edge 6 label 0 by 0
		seg 9: 8 to 4 edge 6 label 24 by 12
		seg 10: 7 to 3 edge 7 label 0 by 0
		seg 11: 1 to 9 edge 8 label 0 by 0
		seg 12: 9 to 10 edge 8 label 0 by 0
		seg 13: 10 to 11 edge 8 label 0 by 0
		seg 14: 11 to 5 edge 8 label 0 by 0
		seg 15: 10 to 4 edge 9 label 0 by 0
		seg 16: 0 to 12 edge 10 label 0 by 0
		seg 17: 12 to 13 edge 10 label 0 by 0
		seg 18: 13 to 14 edge 10 label 0 by 0
		seg 19: 14 to 15 edge 10 label 0 by 0
		seg 20: 15 to 5 edge 10 label 0 by 0
		seg 21: 0 to 16 edge 11 label 0 by 0
		seg 22: 16 to 17 edge 11 label 0 by 0
		seg 23: 17 to 18 edge 11 label 0 by 0
		seg 24: 18 to 19 edge 11 label 0 by 0
		seg 25: 19 to 5 edge 11 label 0 by 0
		joined: 5 6 7 8 9
		chain 0: 0
		chain 1: 1
		chain 2: 2
		chain 3: 3
		chain 4: 4
		chain 5: 5 6
		chain 6: 5 7 8 9
		chain 7: 5 7 10
		chain 8: 11 12 13 14
		chain 9: 11 12 15
		chain 10: 16 17 18 19 20
		chain 11: 21 22 23 24 25
		""";
}
