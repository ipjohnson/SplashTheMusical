using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.DeathRattleDazzle;
using SplashTheMusical.Tests.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Conformance.DeathRattleDazzle;

/// <summary>
/// Draws diagrams with <c>layout: dread</c> and measures each layout: <see cref="DreadGate"/>, the scores of
/// <see cref="DreadScore"/>, the stability and the time. Each layout call is one <see cref="DreadRow"/>.
/// </summary>
/// <remarks>
/// It lays out as <see cref="DreadCorpusTests"/> does, with <see cref="DreadCorpusTests.Lay"/>, and scores the drawing
/// STM draws, after <see cref="DreadRefinement"/>, or with <see cref="EngineAlone"/> the engine's result alone. A hard
/// fault is one no list of <see cref="DreadCorpusTests"/> may hold, and a soft fault one of
/// <see cref="DreadCorpusTests.Listable"/>.
/// </remarks>
internal sealed class DreadMeasure
{
	public const string Corpus = "corpus";

	public const string DataSet = "data set";

	/// <summary>The folder of the data set when no variable names one.</summary>
	public static string DefaultDataFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "layout-research-seed", "data");

	/// <summary>The most diagrams of one repository the data set gives.</summary>
	public const int PerRepository = 3;

	private static readonly ResourceLimits Limits = ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromSeconds(60) };

	private readonly Mermaid _mermaid;

	private readonly List<DreadRow> _layouts = [];

	private string _case = "";

	private string _source = "";

	private string _repo = "";

	public DreadMeasure(bool engineAlone)
	{
		EngineAlone = engineAlone;
		_mermaid = DreadCorpusTests.Dread(Limits, [new Named(this, GraphLayoutChoice.Dread), new Named(this, GraphLayoutChoice.Elk)]);
	}

	/// <summary>Whether the engine's result is scored in place of the drawing STM draws.</summary>
	public bool EngineAlone { get; }

	/// <summary>Sources that did not parse, or that the dagre port refuses too.</summary>
	public int Unparsed { get; private set; }

	/// <summary>
	/// The rows of one diagram, one per layout, each with <paramref name="name"/> and with its call's number after a #
	/// from the second on, and the SVG STM draws or null when it could not draw it.
	/// </summary>
	public List<DreadRow> Draw(string name, string source, string origin, string repo, out string? svg)
	{
		svg = null;
		_layouts.Clear();
		(_case, _source, _repo) = (name, origin, repo);
		if (!_mermaid.TryParse(source, out var document, out _))
		{
			Unparsed++;
			return [];
		}

		try
		{
			svg = _mermaid.RenderSvg(document!);
		}
		catch (MermaidParseException) when (DreadCorpusTests.Refused(document!))
		{
			Unparsed++;
			return [];
		}
		catch (Exception exception)
		{
			if (_layouts.Count == 0)
			{
				_layouts.Add(new DreadRow { Case = Name(), Source = origin, Repo = repo });
			}

			_layouts[^1].Outcome = DreadRow.Failed;
			_layouts[^1].Detail = $"{exception.GetType().Name}: {Flat(exception.Message)}";
		}

		return [.. _layouts];
	}

	/// <summary>The corpus's cases of the five types, as names and sources.</summary>
	public static IEnumerable<(string Name, string Source)> CorpusCases() =>
		DreadCorpusTests.Cases().Select(n => (n, CorpusComparison.Source(CorpusCheck.CorpusRoot, n)));

	/// <summary>
	/// The diagrams of the data set's <c>flowcharts-*.jsonl.gz</c> files in <paramref name="folder"/>, in file and line
	/// order, at most <paramref name="perRepository"/> of one repository and at most <paramref name="limit"/> in all, or
	/// only those whose id <paramref name="ids"/> holds.
	/// </summary>
	public static IEnumerable<(string Id, string Repo, string Source)> DataSetDiagrams(string folder, int perRepository, int limit, IReadOnlySet<string>? ids = null)
	{
		var counts = new Dictionary<string, int>(StringComparer.Ordinal);
		var given = 0;
		foreach (var file in Directory.EnumerateFiles(folder, "flowcharts-*.jsonl.gz").Order(StringComparer.Ordinal))
		{
			using var stream = new GZipStream(File.OpenRead(file), CompressionMode.Decompress);
			using var reader = new StreamReader(stream, Encoding.UTF8);
			while (reader.ReadLine() is { } line)
			{
				if (given >= limit)
				{
					yield break;
				}

				if (line.Length == 0)
				{
					continue;
				}

				using var json = JsonDocument.Parse(line);
				var root = json.RootElement;
				var id = root.GetProperty("id").GetString() ?? "";
				var repo = root.GetProperty("repo").GetString() ?? "";
				if (ids is not null ? !ids.Contains(id) : counts.GetValueOrDefault(repo) >= perRepository)
				{
					continue;
				}

				counts[repo] = counts.GetValueOrDefault(repo) + 1;
				given++;
				yield return (id, repo, root.GetProperty("source").GetString() ?? "");
			}
		}
	}

	/// <summary>Whether <paramref name="name"/> reads as an id of the data set, 20 lowercase hex digits.</summary>
	public static bool IsDataSetId(string name) => name.Length == 20 && name.All(c => char.IsAsciiDigit(c) || c is >= 'a' and <= 'f');

	private string Name() => _layouts.Count == 0 ? _case : $"{_case}#{_layouts.Count + 1}";

	private static string Flat(string text) => text.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');

	private void Layout(LayoutGraph graph, CancellationToken cancellationToken)
	{
		var row = new DreadRow
		{
			Case = Name(),
			Source = _source,
			Repo = _repo,
			Nodes = graph.Nodes.Count,
			Edges = graph.Edges.Count,
			Groups = graph.Groups.Count,
			Outcome = DreadRow.Drawn,
		};
		_layouts.Add(row);
		DreadCorpusTests.DreadLaidOut laid;
		try
		{
			laid = DreadCorpusTests.Lay(graph, cancellationToken);
		}
		catch (DreadTooLargeException)
		{
			row.Outcome = DreadRow.TooLarge;
			throw;
		}

		var result = EngineAlone ? laid.Engine : DreadCorpusTests.Drawn(graph, laid.Input, laid.Engine, laid.Slots);
		if (DreadCorpusTests.NotFinite(result) is { } what)
		{
			row.Outcome = DreadRow.Failed;
			row.Detail = $"{what} is not finite";
			return;
		}

		var listable = new HashSet<string>();
		var hard = DreadCorpusTests.Judge(laid.Input, result, laid.Scratch, listable, out var gate);
		var avoidable = gate.TracesThroughFrames > 0 && DreadFrameOracle.Avoidable(laid.Scratch) != false;
		var v = row.Values;
		v[DreadRow.Hard] = hard ? 1 : 0;
		v[DreadRow.Soft] = listable.Count > 0 ? 1 : 0;
		v[nameof(DreadGate.NodeOverlaps)] = gate.NodeOverlaps;
		v[nameof(DreadGate.TracesThroughNodes)] = gate.TracesThroughNodes;
		v[nameof(DreadGate.SlantedSegments)] = gate.SlantedSegments;
		v[nameof(DreadGate.NodesOutsideFrames)] = gate.NodesOutsideFrames;
		v[nameof(DreadGate.ForeignNodesInFrames)] = gate.ForeignNodesInFrames;
		v[nameof(DreadGate.FrameOverlaps)] = gate.FrameOverlaps;
		v[nameof(DreadGate.CrowdedFrames)] = gate.CrowdedFrames;
		v[nameof(DreadGate.EmptyFramesOffSize)] = gate.EmptyFramesOffSize;
		v[nameof(DreadGate.TracesThroughFrames)] = avoidable ? gate.TracesThroughFrames : 0;
		v[DreadRow.UnavoidableThroughFrames] = avoidable ? 0 : gate.TracesThroughFrames;
		v[nameof(DreadGate.LabelHits)] = gate.LabelHits;
		v[nameof(DreadGate.LabelsOnMarkers)] = gate.LabelsOnMarkers;
		v[nameof(DreadGate.TracesOnOneLine)] = gate.TracesOnOneLine;
		v[nameof(DreadGate.EndsOffBorder)] = gate.EndsOffBorder;

		var score = DreadScore.Measure(laid.Input, result);
		v[nameof(DreadScore.Edges)] = score.Edges;
		v[nameof(DreadScore.Crossings)] = score.Crossings;
		v[nameof(DreadScore.CrossingsDrawn)] = score.CrossingsDrawn;
		v[nameof(DreadScore.Bends)] = score.Bends;
		v[nameof(DreadScore.BendsDrawn)] = score.BendsDrawn;
		v[nameof(DreadScore.AgainstFlow)] = score.AgainstFlow;
		v[nameof(DreadScore.Length)] = score.Length;
		v[nameof(DreadScore.Ink)] = score.Ink;
		v[nameof(DreadScore.Width)] = score.Width;
		v[nameof(DreadScore.Height)] = score.Height;
		v[nameof(DreadScore.NodeArea)] = score.NodeArea;
		v[nameof(DreadScore.StraightEdges)] = score.StraightEdges;
		v[nameof(DreadScore.LabelledEdges)] = score.LabelledEdges;
		v[nameof(DreadScore.LabelsTouching)] = score.LabelsTouching;
		v[nameof(DreadScore.SiblingPairs)] = score.SiblingPairs;
		v[nameof(DreadScore.SiblingPairsInDeclaredOrder)] = score.SiblingPairsInDeclaredOrder;
		v[DreadRow.LayoutMs] = (EngineAlone ? laid.EngineTime : laid.LayoutTime).TotalMilliseconds;
		try
		{
			if (DreadScore.Stability(graph, g => DreadLayoutEngine.Instance.Layout(g, cancellationToken)) is { } moved)
			{
				v[DreadRow.MovedShare] = moved.Share;
				v[DreadRow.MovedPx] = moved.Mean;
			}
		}
		catch (Exception exception) when (exception is not OperationCanceledException)
		{
			row.Detail = $"stability: {exception.GetType().Name}: {Flat(exception.Message)}";
		}
	}

	private sealed class Named(DreadMeasure measure, string name) : ILayoutEngine
	{
		public string Name => name;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default) => measure.Layout(graph, cancellationToken);
	}
}

/// <summary>One layout's measures: what it is, how it ended, and its values by name, which a TSV line holds.</summary>
internal sealed class DreadRow
{
	public const string Drawn = "drawn";

	public const string TooLarge = "dagre";

	public const string Failed = "failed";

	public const string Hard = "Hard";

	public const string Soft = "Soft";

	public const string UnavoidableThroughFrames = "UnavoidableThroughFrames";

	public const string MovedShare = "MovedShare";

	public const string MovedPx = "MovedPx";

	public const string LayoutMs = "LayoutMs";

	/// <summary>The gate's hard faults, which no list may hold, by their names in <see cref="DreadGate"/>.</summary>
	public static readonly string[] HardFaults =
	[
		nameof(DreadGate.NodeOverlaps), nameof(DreadGate.TracesThroughNodes), nameof(DreadGate.SlantedSegments),
		nameof(DreadGate.NodesOutsideFrames), nameof(DreadGate.ForeignNodesInFrames), nameof(DreadGate.FrameOverlaps),
		nameof(DreadGate.CrowdedFrames), nameof(DreadGate.EmptyFramesOffSize), nameof(DreadGate.TracesThroughFrames),
	];

	/// <summary>The gate's soft faults, which <see cref="DreadCorpusTests"/>'s list may hold.</summary>
	public static readonly string[] SoftFaults =
	[
		nameof(DreadGate.LabelHits), nameof(DreadGate.LabelsOnMarkers), nameof(DreadGate.TracesOnOneLine), nameof(DreadGate.EndsOffBorder),
	];

	private static readonly string[] Fixed = ["case", "source", "repo", "outcome", "nodes", "edges", "groups"];

	/// <summary>The value columns of a TSV file, in their order.</summary>
	public static readonly string[] Columns =
	[
		Hard, Soft, .. HardFaults, UnavoidableThroughFrames, .. SoftFaults,
		nameof(DreadScore.Edges), nameof(DreadScore.Crossings), nameof(DreadScore.CrossingsDrawn), nameof(DreadScore.Bends),
		nameof(DreadScore.BendsDrawn), nameof(DreadScore.AgainstFlow), nameof(DreadScore.Length), nameof(DreadScore.Ink),
		nameof(DreadScore.Width), nameof(DreadScore.Height), nameof(DreadScore.NodeArea), nameof(DreadScore.StraightEdges),
		nameof(DreadScore.LabelledEdges), nameof(DreadScore.LabelsTouching), nameof(DreadScore.SiblingPairs),
		nameof(DreadScore.SiblingPairsInDeclaredOrder), MovedShare, MovedPx, LayoutMs,
	];

	public string Case { get; set; } = "";

	/// <summary><see cref="DreadMeasure.Corpus"/> or <see cref="DreadMeasure.DataSet"/>.</summary>
	public string Source { get; set; } = "";

	public string Repo { get; set; } = "";

	/// <summary><see cref="Drawn"/>, <see cref="TooLarge"/> or <see cref="Failed"/>.</summary>
	public string Outcome { get; set; } = "";

	public string Detail { get; set; } = "";

	public int Nodes { get; set; }

	public int Edges { get; set; }

	public int Groups { get; set; }

	/// <summary>The measures by their column, and none for a layout that was not drawn or a measure that does not apply.</summary>
	public Dictionary<string, double> Values { get; } = new(StringComparer.Ordinal);

	public double this[string column] => Values.GetValueOrDefault(column);

	public bool Passes => Outcome == Drawn && this[Hard] == 0 && this[Soft] == 0;

	public static string Header => string.Join('\t', [.. Fixed, .. Columns, "detail"]);

	public string Line()
	{
		var cells = new List<string> { Case, Source, Repo, Outcome, Num(Nodes), Num(Edges), Num(Groups) };
		foreach (var column in Columns)
		{
			cells.Add(Values.TryGetValue(column, out var value) ? value.ToString("R", CultureInfo.InvariantCulture) : "");
		}

		cells.Add(Detail);
		return string.Join('\t', cells);
	}

	public static void Write(string path, IEnumerable<DreadRow> rows)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		var text = new StringBuilder(Header).Append('\n');
		foreach (var row in rows)
		{
			text.Append(row.Line()).Append('\n');
		}

		File.WriteAllText(path, text.ToString());
	}

	/// <summary>The rows of a TSV file <see cref="Write"/> wrote, by the names of its header.</summary>
	public static List<DreadRow> Read(string path)
	{
		var lines = File.ReadAllLines(path);
		var header = lines[0].Split('\t');
		var rows = new List<DreadRow>();
		foreach (var line in lines.Skip(1))
		{
			if (line.Length == 0)
			{
				continue;
			}

			var cells = line.Split('\t');
			var row = new DreadRow();
			for (var i = 0; i < header.Length && i < cells.Length; i++)
			{
				var cell = cells[i];
				switch (header[i])
				{
					case "case": row.Case = cell; break;
					case "source": row.Source = cell; break;
					case "repo": row.Repo = cell; break;
					case "outcome": row.Outcome = cell; break;
					case "detail": row.Detail = cell; break;
					case "nodes": row.Nodes = int.Parse(cell, CultureInfo.InvariantCulture); break;
					case "edges": row.Edges = int.Parse(cell, CultureInfo.InvariantCulture); break;
					case "groups": row.Groups = int.Parse(cell, CultureInfo.InvariantCulture); break;
					default:
						if (cell.Length > 0)
						{
							row.Values[header[i]] = double.Parse(cell, CultureInfo.InvariantCulture);
						}

						break;
				}
			}

			rows.Add(row);
		}

		return rows;
	}

	private static string Num(int value) => value.ToString(CultureInfo.InvariantCulture);
}
