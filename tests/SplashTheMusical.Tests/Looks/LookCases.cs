namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// Diagrams with edge labels, of each type the look options reach, which the tests draw in <see cref="TestLook"/>. The
/// conformance project compiles this file and its <c>LookCases.&lt;Type&gt;.cs</c> files too, for the same-picture test.
/// </summary>
public static partial class LookCases
{
	/// <summary>The front matter that lays a graph diagram out with the dagre port.</summary>
	public const string Dagre = "---\nconfig:\n  layout: dagre\n---\n";

	/// <summary>Each case by a name, the state diagrams and the flowchart also with <see cref="Dagre"/>.</summary>
	public static readonly (string Name, string Source)[] All = Build();

	// A type adds its cases in LookCases.<Type>.cs, which implements its Add hook, so types added in parallel do not
	// change this file.
	private static (string Name, string Source)[] Build()
	{
		var cases = new List<(string Name, string Source)>();
		AddState(cases);
		AddFlowchart(cases);
		AddClass(cases);
		AddEr(cases);
		AddRequirement(cases);
		AddAgentflow(cases);
		AddBlock(cases);
		AddC4(cases);
		AddSankey(cases);
		AddSwimlane(cases);
		AddTreemap(cases);
		AddPacket(cases);
		AddArchitecture(cases);
		AddVenn(cases);
		AddRadar(cases);
		AddUsecase(cases);
		AddMindmap(cases);
		AddKanban(cases);
		AddJourney(cases);
		AddWardley(cases);
		AddTimeline(cases);
		AddIshikawa(cases);
		AddTreeView(cases);
		AddCynefin(cases);
		AddGit(cases);
		AddRailroad(cases);
		AddEventModeling(cases);
		AddMockup(cases);
		AddData(cases);
		AddJsonSchema(cases);
		AddFigure(cases);
		return [.. cases];
	}

	static partial void AddState(List<(string Name, string Source)> cases);

	static partial void AddFlowchart(List<(string Name, string Source)> cases);

	static partial void AddClass(List<(string Name, string Source)> cases);

	static partial void AddEr(List<(string Name, string Source)> cases);

	static partial void AddRequirement(List<(string Name, string Source)> cases);

	static partial void AddAgentflow(List<(string Name, string Source)> cases);

	static partial void AddBlock(List<(string Name, string Source)> cases);

	static partial void AddC4(List<(string Name, string Source)> cases);

	static partial void AddSankey(List<(string Name, string Source)> cases);

	static partial void AddSwimlane(List<(string Name, string Source)> cases);

	static partial void AddTreemap(List<(string Name, string Source)> cases);

	static partial void AddPacket(List<(string Name, string Source)> cases);

	static partial void AddArchitecture(List<(string Name, string Source)> cases);

	static partial void AddVenn(List<(string Name, string Source)> cases);

	static partial void AddRadar(List<(string Name, string Source)> cases);

	static partial void AddUsecase(List<(string Name, string Source)> cases);

	static partial void AddMindmap(List<(string Name, string Source)> cases);

	static partial void AddKanban(List<(string Name, string Source)> cases);

	static partial void AddJourney(List<(string Name, string Source)> cases);

	static partial void AddWardley(List<(string Name, string Source)> cases);

	static partial void AddTimeline(List<(string Name, string Source)> cases);

	static partial void AddIshikawa(List<(string Name, string Source)> cases);

	static partial void AddTreeView(List<(string Name, string Source)> cases);

	static partial void AddCynefin(List<(string Name, string Source)> cases);

	static partial void AddGit(List<(string Name, string Source)> cases);

	static partial void AddRailroad(List<(string Name, string Source)> cases);

	static partial void AddEventModeling(List<(string Name, string Source)> cases);

	static partial void AddMockup(List<(string Name, string Source)> cases);

	static partial void AddData(List<(string Name, string Source)> cases);

	static partial void AddJsonSchema(List<(string Name, string Source)> cases);

	static partial void AddFigure(List<(string Name, string Source)> cases);
}
