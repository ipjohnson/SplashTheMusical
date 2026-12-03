namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// A flowchart with subgraphs, a sequence, a state, an ER, a class and a block diagram, which the tests draw in the
/// looks of <c>ColorSchemeLook</c>. The flowchart and the state diagram use the classes <c>idle</c>, <c>active</c>,
/// <c>done</c> and <c>blocked</c> without a <c>classDef</c>. The conformance project compiles this file too, for the
/// same-picture test.
/// </summary>
public static class SchemeCases
{
	public const string Flowchart =
		"flowchart TD\n"
		+ "  subgraph plan [Plan]\n"
		+ "    A[Write the step] --> B{Reviewed?}\n"
		+ "  end\n"
		+ "  subgraph ship [Ship]\n"
		+ "    C[Merge] --> D[(Release)]\n"
		+ "  end\n"
		+ "  B -->|yes| C\n"
		+ "  B -->|no| A\n"
		+ "  D -.-> E([Waiting on a fix])\n"
		+ "  class A done\n"
		+ "  class B active\n"
		+ "  class C idle\n"
		+ "  class E blocked\n";

	public const string Sequence =
		"sequenceDiagram\n"
		+ "  participant H as Host\n"
		+ "  participant S as STM\n"
		+ "  H->>+S: RenderSvg(source)\n"
		+ "  Note right of S: derives the colours\n"
		+ "  S-->>-H: svg\n"
		+ "  loop each diagram\n"
		+ "    H->>S: render\n"
		+ "  end\n";

	public const string State =
		"stateDiagram-v2\n"
		+ "  [*] --> Queued\n"
		+ "  Queued --> Running: start\n"
		+ "  state Running {\n"
		+ "    [*] --> Working\n"
		+ "    Working --> Waiting: blocked\n"
		+ "    Waiting --> Working: unblocked\n"
		+ "  }\n"
		+ "  Running --> Finished: done\n"
		+ "  Finished --> [*]\n"
		+ "  note right of Queued: waits for a slot\n"
		+ "  class Queued idle\n"
		+ "  class Waiting blocked\n"
		+ "  class Finished done\n";

	public const string Er =
		"erDiagram\n"
		+ "  CUSTOMER ||--o{ ORDER : places\n"
		+ "  ORDER ||--|{ LINE_ITEM : contains\n"
		+ "  CUSTOMER {\n"
		+ "    string name\n"
		+ "    string email\n"
		+ "  }\n"
		+ "  ORDER {\n"
		+ "    int id PK\n"
		+ "    date placed\n"
		+ "  }\n";

	public const string Class =
		"classDiagram\n"
		+ "  class Order {\n"
		+ "    +int id\n"
		+ "    +place() bool\n"
		+ "  }\n"
		+ "  class Line {\n"
		+ "    +int quantity\n"
		+ "  }\n"
		+ "  Order \"1\" --> \"*\" Line : holds\n"
		+ "  Order <|-- RushOrder\n"
		+ "  note for Order \"placed by a customer\"\n";

	public const string Block =
		"block-beta\n"
		+ "  columns 3\n"
		+ "  A[\"Parse\"] B[\"Lay out\"] C[\"Write\"]\n"
		+ "  space D[\"Cache\"] space\n"
		+ "  A --> B\n"
		+ "  B --> C\n"
		+ "  B --> D\n";

	/// <summary>Each diagram by a name for its file.</summary>
	public static readonly (string Name, string Source)[] All =
	[
		("flowchart", Flowchart),
		("sequence", Sequence),
		("state", State),
		("er", Er),
		("class", Class),
		("block", Block),
	];
}
