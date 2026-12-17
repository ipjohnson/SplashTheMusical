namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// What the research code of ipjohnson/SplashTheMusical#824 draws for the graphs of <see cref="DreadLayeredSpecs"/> with
/// <c>slides: false</c>, in the text of <see cref="DreadLayeredTests.Describe"/>: for each graph its name, then its
/// size, nodes, routes, labels and frames, or for a seeded graph their digest.
/// </summary>
/// <remarks>
/// The text was printed by <c>LayeredLayout.Layout</c> of the branch <c>research/layout-engine</c> at 44d8c4d3, run on
/// each graph with <c>slides: false</c> and the graph's compaction, in a copy of the research project outside the
/// repository that compiles <see cref="DreadOrderSpecs"/> and <see cref="DreadLayeredSpecs"/>. A group's title is that
/// many characters, which the research code measures as 13 times 0.56 each. It changes only when that is run again.
/// </remarks>
internal static class DreadLayeredResearch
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
		graph hand chain
		size 100 190
		node 0 50 15 60 30
		node 1 50 100 100 40
		node 2 50 180 40 20
		route 0 0 50 30 50 80
		route 1 1 50 120 50 170
		graph hand chain BT
		size 100 190
		node 0 50 175 60 30
		node 1 50 90 100 40
		node 2 50 10 40 20
		route 0 0 50 160 50 110
		route 1 1 50 70 50 20
		graph hand chain LR
		size 300 40
		node 0 30 20 60 30
		node 1 160 20 100 40
		node 2 280 20 40 20
		route 0 0 60 20 110 20
		route 1 1 210 20 260 20
		graph hand chain RL
		size 300 40
		node 0 270 20 60 30
		node 1 140 20 100 40
		node 2 20 20 40 20
		route 0 0 240 20 190 20
		route 1 1 90 20 40 20
		graph hand diamond
		size 254 210
		node 0 64 15 80 30
		node 1 64 105 60 30
		node 2 194 105 120 50
		node 3 64 195 80 30
		route 0 0 64 30 64 90
		route 1 0 84 30 84 55 194 55 194 80
		route 2 1 64 120 64 180
		route 3 2 194 130 194 155 76 155 76 180
		route 4 0 44 30 44 55 6 55 6 155 52 155 52 180
		graph hand diamond BT
		size 254 210
		node 0 64 195 80 30
		node 1 64 105 60 30
		node 2 194 105 120 50
		node 3 64 15 80 30
		route 0 0 64 180 64 120
		route 1 0 84 180 84 155 194 155 194 130
		route 2 1 64 90 64 30
		route 3 2 194 80 194 55 76 55 76 30
		route 4 0 44 180 44 155 6 155 6 55 52 55 52 30
		graph hand diamond LR
		size 380 154
		node 0 40 49 80 40
		node 1 190 49 60 30
		node 2 190 129 120 50
		node 3 340 49 80 40
		route 0 0 80 49 160 49
		route 1 0 80 61 105 61 105 129 130 129
		route 2 1 220 49 300 49
		route 3 2 250 129 275 129 275 61 300 61
		route 4 0 80 37 105 37 105 6 275 6 275 37 300 37
		graph hand diamond RL
		size 380 154
		node 0 340 49 80 40
		node 1 190 49 60 30
		node 2 190 129 120 50
		node 3 40 49 80 40
		route 0 0 300 49 220 49
		route 1 0 300 61 275 61 275 129 250 129
		route 2 1 160 49 80 49
		route 3 2 130 129 105 129 105 61 80 61
		route 4 0 300 37 275 37 275 6 105 6 105 37 80 37
		graph hand cycle
		size 94 270
		node 0 35 15 60 30
		node 1 64 95 60 30
		node 2 35 175 60 30
		node 3 35 255 60 30
		route 0 0 45 30 45 55 64 55 64 80
		route 1 1 64 110 64 135 41 135 41 160
		route 2 2 29 160 29 135 6 135 6 55 25 55 25 30
		route 3 2 35 190 35 240
		graph hand cycle LR
		size 390 64
		node 0 30 27.5 60 30
		node 1 140 49 60 30
		node 2 250 27.5 60 30
		node 3 360 27.5 60 30
		route 0 0 60 34.5 85 34.5 85 49 110 49
		route 1 1 170 49 195 49 195 33.5 220 33.5
		route 2 2 220 21.5 195 21.5 195 6 85 6 85 20.5 60 20.5
		route 3 2 280 27.5 330 27.5
		graph hand group
		size 246 270
		node 0 115 15 60 30
		node 1 115 95 70 30
		node 2 115 175 70 30
		node 3 115 255 60 30
		node 4 221 95 50 30
		route 0 0 115 30 115 80
		route 1 1 115 110 115 160
		route 2 2 115 190 115 240
		route 3 0 135 30 135 55 221 55 221 80
		route 4 4 221 110 221 215 127 215 127 240
		route 5 0 95 30 95 55 6 55 6 215 103 215 103 240
		frame 0 42 64 124 142
		graph hand group BT
		size 246 270
		node 0 115 255 60 30
		node 1 115 175 70 30
		node 2 115 95 70 30
		node 3 115 15 60 30
		node 4 221 175 50 30
		route 0 0 115 240 115 190
		route 1 1 115 160 115 110
		route 2 2 115 80 115 30
		route 3 0 135 240 135 215 221 215 221 190
		route 4 4 221 160 221 55 127 55 127 30
		route 5 0 95 240 95 215 6 215 6 55 103 55 103 30
		frame 0 42 64 124 142
		graph hand group LR
		size 410 186
		node 0 30 95 60 40
		node 1 145 95 70 30
		node 2 265 95 70 30
		node 3 380 95 60 40
		node 4 145 171 50 30
		route 0 0 60 95 110 95
		route 1 1 180 95 230 95
		route 2 2 300 95 350 95
		route 3 0 60 107 85 107 85 171 120 171
		route 4 4 170 171 325 171 325 107 350 107
		route 5 0 60 83 85 83 85 6 325 6 325 83 350 83
		frame 0 94 42 222 84
		graph hand group RL
		size 410 186
		node 0 380 95 60 40
		node 1 265 95 70 30
		node 2 145 95 70 30
		node 3 30 95 60 40
		node 4 265 171 50 30
		route 0 0 350 95 300 95
		route 1 1 230 95 180 95
		route 2 2 110 95 60 95
		route 3 0 350 107 325 107 325 171 290 171
		route 4 4 240 171 85 171 85 107 60 107
		route 5 0 350 83 325 83 325 6 85 6 85 83 60 83
		frame 0 94 42 222 84
		graph hand title
		size 336.40000000000003 74
		node 0 30 48 60 30
		node 1 130 48 40 20
		route 0 0 60 48 110 48
		frame 0 94 0 242.40000000000003 74
		graph hand title RL
		size 150 74
		node 0 120 48 60 30
		node 1 20 48 40 20
		route 0 0 90 48 40 48
		frame 0 -16 0 72 74
		graph hand title TB
		size 94 116
		node 0 58 15 60 30
		node 1 58 90 40 20
		route 0 0 58 30 58 80
		frame 0 0 64 94 52
		graph hand labels
		size 402 134
		node 0 30 49 60 40
		node 1 178 49 60 30
		node 2 178 119 60 30
		node 3 362 45.5 80 56
		route 0 0 60 37 85 37 85 6 233 6 233 25.5 322 25.5
		route 1 1 208 49 322 49
		route 2 2 208 119 233 119 233 65.5 322 65.5
		route 3 0 60 49 148 49
		route 4 0 60 61 85 61 85 119 148 119
		label 0 292 25.5
		label 1 284 49
		label 4 123 119
		graph hand labels TB
		size 194 251
		node 0 64 15 60 30
		node 1 64 117 60 30
		node 2 164 117 60 30
		node 3 54 231 104 40
		route 0 0 44 30 44 55 6 55 6 157 10 157 10 211
		route 1 1 64 132 64 211
		route 2 2 164 132 164 157 98 157 98 211
		route 3 0 64 30 64 102
		route 4 0 84 30 84 55 164 55 164 102
		label 0 10 194
		label 1 64 190.5
		label 4 164 85
		graph hand fan TB 0
		size 260 362
		node 0 66 15 60 30
		node 1 136 95 60 30
		node 2 136 175 60 30
		node 3 136 255 60 30
		node 4 30 347 60 30
		node 5 130 347 60 30
		node 6 230 347 60 30
		route 0 0 88 30 88 55 136 55 136 80
		route 1 1 136 110 136 160
		route 2 2 136 190 136 240
		route 3 0 44 30 44 55 24 55 24 332
		route 4 0 58.666666666666664 30 58.666666666666664 55 54 55 54 307 124 307 124 332
		route 5 0 73.33333333333333 30 73.33333333333333 55 78 55 78 215 236 215 236 332
		route 6 3 116 270 116 295 36 295 36 332
		route 7 3 136 270 136 332
		route 8 3 156 270 156 295 224 295 224 332
		graph hand fan TB 0.5
		size 260 362
		node 0 78 15 60 30
		node 1 136 95 60 30
		node 2 136 175 60 30
		node 3 136 255 60 30
		node 4 30 347 60 30
		node 5 130 347 60 30
		node 6 230 347 60 30
		route 0 0 98 30 98 55 136 55 136 80
		route 1 1 136 110 136 160
		route 2 2 136 190 136 240
		route 3 0 58 30 58 55 54 55 54 295 24 295 24 332
		route 4 0 58 30 58 55 54 55 54 295 124 295 124 332
		route 5 0 78 30 78 215 236 215 236 332
		route 6 3 116 270 116 307 36 307 36 332
		route 7 3 136 270 136 332
		route 8 3 156 270 156 295 224 295 224 332
		graph hand fan TB 1
		size 260 362
		node 0 78 15 60 30
		node 1 136 95 60 30
		node 2 136 175 60 30
		node 3 136 255 60 30
		node 4 30 347 60 30
		node 5 130 347 60 30
		node 6 230 347 60 30
		route 0 0 98 30 98 55 136 55 136 80
		route 1 1 136 110 136 160
		route 2 2 136 190 136 240
		route 3 0 58 30 58 55 54 55 54 295 24 295 24 332
		route 4 0 58 30 58 55 54 55 54 295 124 295 124 332
		route 5 0 78 30 78 215 236 215 236 332
		route 6 3 116 270 116 307 36 307 36 332
		route 7 3 136 270 136 332
		route 8 3 156 270 156 295 224 295 224 332
		graph hand fan LR 1
		size 512 170
		node 0 30 48 60 40
		node 1 140 91 60 30
		node 2 250 91 60 30
		node 3 360 91 60 40
		node 4 482 15 60 30
		node 5 482 85 60 30
		node 6 482 155 60 30
		route 0 0 60 60 85 60 85 91 110 91
		route 1 1 170 91 220 91
		route 2 2 280 91 330 91
		route 3 0 60 36 85 36 85 24 415 24 415 9 452 9
		route 4 0 60 36 85 36 85 24 415 24 415 79 452 79
		route 5 0 60 48 305 48 305 161 452 161
		route 6 3 390 79 427 79 427 21 452 21
		route 7 3 390 91 452 91
		route 8 3 390 103 415 103 415 149 452 149
		graph hand twice
		size 118 212
		node 0 30 15 60 30
		node 1 30 197 60 30
		node 2 88 95 60 30
		route 0 0 10 30 10 55 6 55 6 135 9 135 9 182
		route 1 0 30 30 30 182
		route 2 0 50 30 50 55 88 55 88 80
		route 3 2 88 110 88 135 51 135 51 182
		label 1 30 165
		graph hand twice RL
		size 318 88
		node 0 288 30 60 40
		node 1 30 30 60 42
		node 2 178 73 60 30
		route 0 0 258 18 233 18 233 6 123 6 123 17 60 17
		route 1 0 258 30 60 30
		route 2 0 258 42 233 42 233 73 208 73
		route 3 2 148 73 123 73 123 43 60 43
		label 1 85 30
		graph random 1
		digest 059e4a80783cde7d
		graph random 2
		digest df8600ddc7a7b6da
		graph random 3
		digest 8cafaddbd2b059a0
		graph random 4
		digest a80bace7a98f099e
		graph random 5
		digest 49e741bca40b3e4e
		graph random 6
		digest b08842c15cfda4f7
		graph random 7
		digest b82373126cae101e
		graph random 8
		digest fc3415bb5572c345
		graph random 9
		digest c9fcf994395cc9ea
		graph random 10
		digest 4feba0bac1586c7a
		graph random 11
		digest a65c9169f70fa134
		graph random 12
		digest 67accb8ebb601498
		graph random 13
		digest 5b7e227299a0d61b
		graph random 14
		digest 85ef3445fb96e9fa
		graph random 15
		digest a9cdb5605f1e766d
		graph random 16
		digest 63394dca95fe0a28
		graph random 17
		digest 8fda3f8861103b0d
		graph random 18
		digest 2b332e05aad417a5
		graph random 19
		digest bfaa1ff64e12c039
		graph random 20
		digest 4d08d350fbb817f3
		graph random 21
		digest 9699c59aca9804a5
		graph random 22
		digest f12163950a8bef88
		graph random 23
		digest 1b23fab8bae2a9a0
		graph random 24
		digest b43d348a52ad0e5f
		graph random 25
		digest 21eb0709f4b52e61
		graph random 26
		digest 3c615dddeee91ae5
		graph random 27
		digest 588ed27fbfde64f1
		graph random 28
		digest 412c18b997773bc8
		graph random 29
		digest 73ab89a37f5fd24a
		graph random 30
		digest 1fbd3e53f0a95dff
		graph random 31
		digest 9eeb88474c9b579d
		graph random 32
		digest 529069eb49da4e58
		graph random 33
		digest e1b3e6178ac60304
		graph random 34
		digest 592eedcd2e774d9a
		graph random 35
		digest 7bc805cef764db8e
		graph random 36
		digest 383a640327cde3fe
		graph random 37
		digest b7dfc39e869b6514
		graph random 38
		digest cf04511ee04fc40f
		graph random 39
		digest 33c3625cd5d9725a
		graph random 40
		digest d84351803e90f3f0
		graph random 4 crowded
		digest 814c0daf75ec5999
		""";
}
