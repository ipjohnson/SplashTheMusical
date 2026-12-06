namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// Diagrams with edge labels, of each type the look options reach, which the tests draw in <see cref="TestLook"/>. The
/// conformance project compiles this file too, for the same-picture test.
/// </summary>
public static class LookCases
{
	/// <summary>The front matter that lays a graph diagram out with the dagre port.</summary>
	public const string Dagre = "---\nconfig:\n  layout: dagre\n---\n";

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

	/// <summary>The flowchart of ipjohnson/SplashTheMusical#268, <c>corpus/flowchart/issue-268-edge-labels</c>.</summary>
	public const string Issue268 =
		"flowchart LR\n"
		+ "    F[\"stdout of one run\"] -->|\"Seek, ReadExactly\"| B[\"byte#91;#93;<br/>256 KB\"]\n"
		+ "    B -->|\"Encoding.UTF8.GetString\"| S[\"one string<br/>512 KB\"]\n"
		+ "    S -->|\"Split on newlines\"| L[\"a string per line<br/>about 512 KB\"]\n"
		+ "    L -->|\"Reverse, Parse\"| J[\"the result line<br/>JsonDocument\"]\n"
		+ "    J --> R[\"the reply text<br/>a few KB\"]\n"
		+ "    classDef dropped stroke-dasharray: 5 5\n"
		+ "    class B,S,L dropped\n";

	public const string Class = "classDiagram\n  Order \"1\" --> \"*\" Line : holds\n  Order --> Order : replaces\n  Line --> Product : names\n";

	public const string Er = "erDiagram\n  CUSTOMER ||--o{ ORDER : places\n  ORDER ||--|{ LINE-ITEM : contains\n  CUSTOMER }|..|{ DELIVERY-ADDRESS : uses\n";

	public const string Requirement =
		"requirementDiagram\n  requirement r {\n    id: 1\n    text: the label stays readable\n  }\n  element e {\n    type: sim\n  }\n  element f {\n    type: word doc\n  }\n  e - satisfies -> r\n  f - verifies -> r\n";

	public const string Block = "block-beta\n  columns 3\n  A space B\n  space space space\n  C space D\n  A -- \"to B\" --> B\n  A -- \"down\" --> C\n  C -- \"across to B\" --> B\n";

	/// <summary>A C4 relation whose own line runs through its text.</summary>
	public const string C4 = "C4Context\n  Person(a, \"Customer\")\n  System(b, \"Banking System\")\n  Person(c, \"Clerk\")\n  Rel(b, a, \"Sends statements to the customer\")\n  Rel(c, b, \"Uses\", \"HTTPS\")\n  Rel(a, c, \"Calls\")\n";

	/// <summary>
	/// A sankey diagram with outlined labels. Its largest node is in the last column, so every label is outside the
	/// links, because the attribute output cannot blend a link onto a label as the stylesheet's <c>mix-blend-mode</c>
	/// does. It is wide, because the attribute output draws the nodes' edges without <c>shape-rendering: crispEdges</c>
	/// (#434).
	/// </summary>
	public const string Sankey = "---\nconfig:\n  sankey:\n    labelStyle: outlined\n    width: 1000\n---\nsankey\n  Solar,Grid,30\n  Wind,Grid,20\n  Wind,Storage,10\n";

	/// <summary>A treemap with nested sections, a cut section label, a hidden leaf label and a class on a section and a leaf.</summary>
	public const string Treemap = "treemap-beta\ntitle Budget\n\"Engineering and platform operations\"\n  \"Backend\": 40\n  \"Frontend\": 25:::hot\n  \"Tools\"\n    \"CI\": 6\n    \"A label too long for its leaf\": 1\n\"Sales\":::team\n  \"North\": 12\n  \"South\": 9\nclassDef hot fill:#f96,color:#000,stroke:#333,stroke-width:2px\nclassDef team stroke:#333,stroke-dasharray:5 5\n";

	/// <summary>Two lanes with a labelled edge across them and a node outside every lane.</summary>
	public const string Swimlane = "swimlane-beta TB\n  subgraph Sales\n    A[Order] --> B{Approved?}\n  end\n  subgraph Ops\n    C[Ship]\n  end\n  B -- yes --> C\n  C --> D[Invoice]\n";

	/// <summary>A packet whose blocks cross a row's end, with single bits and a title, which the look's corners round.</summary>
	public const string Packet = "packet\n  title TCP header\n  0-15: \"Source Port\"\n  16-31: \"Destination Port\"\n  32-63: \"Sequence Number\"\n  64-67: \"Offset\"\n  68-73: \"Reserved\"\n  74: \"URG\"\n  75: \"ACK\"\n  76-95: \"Window\"\n";

	/// <summary>A group with an icon, services with icons and with icon text, a junction, a labelled edge and arrowheads.</summary>
	public const string Architecture =
		"architecture-beta\n  group api(cloud)[API]\n  service db(database)[Database] in api\n  service web(internet)[Web] in api\n  service note \"Hi\"[Note]\n  junction j\n  db:L --> R:web\n  web:B -[calls]- T:j\n  j:R <-- L:note\n";

	/// <summary>Three sets with a title, labelled unions, text nodes and a style.</summary>
	public const string Venn =
		"venn-beta\n  title Skills\n  set Frontend\n    text React\n  set Backend\n    text \"Node.js and SQL\"\n  set DevOps\n"
		+ "  union Frontend, Backend[\"Fullstack\"]\n    text REST\n  union Backend, DevOps\n  union Frontend, Backend, DevOps[\"All\"]\n"
		+ "  style DevOps fill:#45b7d1\n";

	/// <summary>A radar chart with a title, labelled axes, three curves, one by axis name, and the circle graticule.</summary>
	public const string Radar =
		"radar-beta\n  title Skills\n  axis js[\"JavaScript\"], py[\"Python\"], go[\"Go\"], sql[\"SQL\"], ops[\"Ops\"]\n"
		+ "  curve a[\"Alice\"]{4, 3, 2, 5, 1}\n  curve b[\"Bob\"]{2, 5, 4, 3, 3}\n  curve c[\"Carol\"]{js 3, py 2, go 5, sql 2, ops 4}\n  max 5\n";

	/// <summary>An agentflow with a flow, a collapsed flow, labelled edges and every edge kind.</summary>
	public const string Agentflow =
		"agentflow-beta LR\n  flow review[\"Review\"]\n    check[\"Tests pass?\"]@{ shape: decision }\n    fix[\"Fix the build\"]@{ shape: task }\n  end\n"
		+ "  flow later[\"Later\"]\n    notes[\"Notes\"]\n  end\n  later@{ view: collapsed }\n"
		+ "  ship[\"Ship it\"]@{ shape: action }\n  logs[\"Build logs\"]@{ shape: refdoc }\n"
		+ "  check -- yes --> ship\n  check -- no --> fix\n  fix --x check\n  fix -.- logs\n  ship --> later\n";

	/// <summary>Two actors, a boundary of two use cases, a labelled association and an include.</summary>
	public const string Usecase =
		"usecase-beta\n  actor User\n  actor Admin@{ type: hollow }\n  systemBoundary shop[\"Shop\"]\n    Browse(\"Browse items\")\n    Pay(\"Pay\")\n  end\n"
		+ "  User --> Browse\n  User -- \"checks out\" --> Pay\n  Browse ..> : include Pay\n  Admin --> Pay\n";

	/// <summary>Three columns with a wrapping title, cards with tickets in links, assignees, every priority and a wrapping label.</summary>
	public const string Kanban =
		"---\nconfig:\n  kanban:\n    ticketBaseUrl: 'https://example.com/#TICKET#'\n---\nkanban\n  todo[To do]\n"
		+ "    a[Write the parser]@{ ticket: MC-1, assigned: 'knsv', priority: 'Very High' }\n    b[Measure the labels]@{ priority: 'Low' }\n"
		+ "  doing[In progress with a column title long enough to wrap]\n    c[Port the renderer so that it draws every card as mermaid.js does]@{ assigned: 'ana', priority: 'High' }\n"
		+ "  done[Done]\n    d[Ship]@{ ticket: MC-2, priority: 'Very Low' }\n";

	/// <summary>A mindmap with every node shape, a grandchild and a class.</summary>
	public const string Mindmap =
		"mindmap\n  root((Plan))\n    Design\n      Sketch\n    [Build]\n    :::done\n    (Test)\n    {{Ship}}\n    )Ideas(\n    ))Risks((\n";

	/// <summary>
	/// Six causes with causes below them on both sides of the spine, a wrapped effect, a line break and an entity code.
	/// </summary>
	public const string Ishikawa =
		"ishikawa-beta\n  Late #quot;release#quot; of the product\n  People\n    Too few reviewers\n      Hiring freeze\n  Process\n"
		+ "    No release checklist\n  Tools\n    Flaky tests<br>in CI\n    Slow builds\n  Environment\n    Holiday season\n"
		+ "  Materials\n  Measurement\n    No burndown\n";

	/// <summary>Two sections with a title, a task before the first section, a shared task, every face and a long legend name.</summary>
	public const string Journey =
		"journey\n  title My working day\n  Wake up: 4: Me\n  section Go to work\n    Make tea: 5: Me\n    Go upstairs: 3: Me\n"
		+ "    Do work: 1: Me, Cat, The neighbour's very talkative parrot\n  section Go home\n    Go downstairs: 5: Me\n";

	/// <summary>
	/// A Wardley map with a title, custom stages, every sourcing, inertia, a pipeline, every link form, a trend, an
	/// annotations box, a note and both forces.
	/// </summary>
	public const string Wardley =
		"wardley-beta\ntitle Tea shop\nevolution Genesis@0.2 -> Custom@0.5 -> Product@0.8 -> Commodity@1.0\n"
		+ "anchor Business [0.95, 0.63]\ncomponent Cup of Tea [0.79, 0.61] label [-70, 4]\ncomponent Tea [0.63, 0.81] (buy)\n"
		+ "component Hot Water [0.52, 0.80] (build) (inertia)\ncomponent Kettle [0.43, 0.35] (outsource)\ncomponent Power [0.10, 0.70] (market)\n"
		+ "component Cups [0.30, 0.55]\npipeline Cups {\n  component Paper [0.25]\n  component Ceramic [0.60]\n}\n"
		+ "Business -> Cup of Tea\nCup of Tea -.-> Tea; dashed\nCup of Tea +'pours'> Hot Water\nHot Water +<> Kettle\nKettle +< Power\nCup of Tea -> Cups\n"
		+ "evolve Kettle 0.62\nannotations [0.05, 0.95]\nannotation 1,[0.48, 0.70] \"Standardise\"\nannotation 2,[0.20, 0.40] \"Outsource power\"\n"
		+ "note \"Kettles evolve faster\" [0.30, 0.49]\naccelerator \"Cloud\" [0.20, 0.15]\ndeaccelerator \"Habit\" [0.65, 0.15]\n";

	/// <summary>A timeline with a title, two sections, wrapped period and event text, and stacked events.</summary>
	public const string Timeline =
		"timeline\n  title Product history\n  section Early days\n    2019 : First release : Plugin system for third party extensions\n    2020 : Cloud sync\n"
		+ "  section Growth\n    2021 : Mobile apps\n         : Offline mode\n    2022 a year of many changes : Teams\n";

	/// <summary>A tree view with icons, a highlighted row and a descender in a directory's name. Its descriptions would be italic, which the attribute output draws upright.</summary>
	public const string TreeView = "---\nconfig:\n  treeView:\n    showIcons: true\n---\ntreeView-beta\n  my-project/\n    src/\n      index.ts\n      App.tsx :::highlight\n    package.json\n    README.md icon(none)\n";

	/// <summary>A title, items in every domain, confusion's items past the third, and labelled transitions.</summary>
	public const string Cynefin =
		"cynefin-beta\n  title Incident response\n  complex\n    \"Run experiments\"\n  complicated\n    \"Ask the experts\"\n    \"Profile the service\"\n"
		+ "  clear\n    \"Follow the runbook\"\n  chaotic\n    \"Stop the bleeding\"\n  confusion\n    \"Triage\"\n    \"Gather facts\"\n    \"Assign an owner\"\n    \"Wait\"\n"
		+ "  chaotic --> complex : \"Stabilised\"\n  complex --> complicated : \"Pattern found\"\n  complicated --> clear\n";

	/// <summary>Rules with every expression the EBNF notation draws: a choice, an optional, both repetitions, a special sequence and an exception.</summary>
	public const string Railroad =
		"railroad-ebnf-beta\n  title Numbers\n  number = [ \"-\" ] , digit , { digit } , [ \".\" , digit , { digit } ] ;\n"
		+ "  digit = \"0\" | \"1\" | \"2\" | \"3\" | \"4\" | \"5\" | \"6\" | \"7\" | \"8\" | \"9\" ;\n"
		+ "  word = ( letter | \"_\" ) , { letter | digit } - keyword ;\n  letter = ? any letter ? ;\n";

	/// <summary>Each case by a name, the state diagrams also with <see cref="Dagre"/>.</summary>
	public static readonly (string Name, string Source)[] All =
	[
		("state-issue-269", Issue269),
		("state-issue-269-dagre", Dagre + Issue269),
		("state-multiple-self-loops", MultipleSelfLoops),
		("state-multiple-self-loops-dagre", Dagre + MultipleSelfLoops),
		("flowchart-issue-268", Issue268),
		("flowchart-issue-268-dagre", Dagre + Issue268),
		("class", Class),
		("er", Er),
		("requirement", Requirement),
		("agentflow", Agentflow),
		("block", Block),
		("c4", C4),
		("sankey", Sankey),
		("swimlane", Swimlane),
		("treemap", Treemap),
		("packet", Packet),
		("architecture", Architecture),
		("venn", Venn),
		("radar", Radar),
		("usecase", Usecase),
		("mindmap", Mindmap),
		("kanban", Kanban),
		("journey", Journey),
		("wardley", Wardley),
		("timeline", Timeline),
		("ishikawa", Ishikawa),
		("treeView", TreeView),
		("cynefin", Cynefin),
		("railroad", Railroad),
	];
}
