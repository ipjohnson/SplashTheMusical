namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>The state diagram of ipjohnson/SplashTheMusical#269, <c>corpus/state/issue-269-self-transition</c>.</summary>
	public const string Issue269 =
		"stateDiagram-v2\n"
		+ "  [*] --> Cataloged: container build copies keys into DriverServiceCatalog\n"
		+ "  Cataloged --> Disabled: config.json off, or owns no repository\n"
		+ "  Cataloged --> Scoped: enabled\n"
		+ "  Scoped --> Running: StartAsync(IServiceScopeContext)\n"
		+ "  Running --> Running: wake or event in an owned repository\n"
		+ "  Running --> Disposing: POST /api/services/{name}/disable\n"
		+ "  Disposing --> Disabled: scope.Token cancelled, registrations disposed in reverse, own handlers awaited\n"
		+ "  Disabled --> Scoped: POST /api/services/{name}/enable builds a new instance\n"
		+ "  Running --> Disposing: serve stops\n"
		+ "  Disposing --> [*]: serve stopped\n";

	/// <summary><c>corpus/state/mermaider-compat-state-multiple-self-loops</c>: four loops on one state.</summary>
	public const string MultipleSelfLoops =
		"stateDiagram-v2\n"
		+ "  [*] --> WaitingForIP: Actor created\n"
		+ "  WaitingForIP --> WaitingForInit: InspectedData(ip)\n"
		+ "  WaitingForInit --> Ready: ContainerInitialised\n"
		+ "  Ready --> Ready: ClusterEndpoints\n"
		+ "  Ready --> Ready: AclData\n"
		+ "  Ready --> Ready: TreeCacheEvent\n"
		+ "  Ready --> Ready: InspectedData\n"
		+ "  Ready --> Stopped: RemoveRules\n";

	static partial void AddState(List<(string Name, string Source)> cases)
	{
		cases.Add(("state-issue-269", Issue269));
		cases.Add(("state-issue-269-dagre", Dagre + Issue269));
		cases.Add(("state-multiple-self-loops", MultipleSelfLoops));
		cases.Add(("state-multiple-self-loops-dagre", Dagre + MultipleSelfLoops));
	}
}
