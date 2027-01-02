using SplashTheMusical.Animations;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Writes STM's stylesheet output of animated diagrams, with
/// <see cref="AnimatedSvg.FrameAt"/> at sampled times and <see cref="AnimatedSvg.FrameAtStep"/> at each step, for
/// <c>tools/oracle/same-picture-animation.mjs</c>, which holds Chromium's paused animation to them. Each case is a folder
/// with <c>stylesheet.svg</c>, <c>time-&lt;ms&gt;.svg</c> per sampled time and <c>step-&lt;n&gt;.svg</c> per step.
/// </summary>
public class AnimationSvgsTests
{
	/// <summary>The environment variable that names the folder <c>mise run same-picture-animation</c> writes to.</summary>
	public const string FolderVariable = "STM_ANIMATION_SVG_DIR";

	private static readonly Mermaid Stm = new(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true });

	private static readonly RenderOptions Refusing = new() { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } };

	private const string Flowchart = """
		flowchart LR
		  A[Start] e1@--> B[Check]
		  A e2@--> C
		  B e3@-->|ok| D[Done]
		  C --> D
		""";

	private const string Sequence = """
		sequenceDiagram
		  participant C as Client
		  C->>S: Hello
		  S-->>C: Hi
		  C->>C: Think
		  Note over C,S: Done
		""";

	private const string Nested = """
		%%{init: {"layout": "dagre"}}%%
		flowchart TD
		  subgraph one[One]
		    subgraph inner[Inner]
		      A[Inside] e1@--> B[Also inside]
		    end
		    X[In one]
		  end
		  X --> C[Outside]
		  C --> D[Last]
		""";

	private const string Tracks = """
		animation:
		  duration: 3s
		  tracks:
		    - target: A
		      scale:
		        - { at: 0s, value: 1 }
		        - { at: 1s, value: 1.5, ease: ease-in-out }
		    - target: B
		      fill:
		        - { at: 0s, value: "#ff0000" }
		        - { at: 2s, value: inherit }
		    - target: B
		      translate:
		        - { at: 0s, value: [0, -10] }
		        - { at: 1s, value: [0, 0] }
		    - target: D
		      opacity:
		        - { at: 0s, value: 0 }
		        - { at: 2s, value: 1 }
		    - target: e1
		      dash:
		        - { at: 0s, value: { pattern: [9, 5], offset: 0 } }
		        - { at: 3s, value: { pattern: [9, 5], offset: -42 } }
		    - target: e1
		      stroke-width:
		        - { at: 0s, value: 4 }
		        - { at: 1s, value: 1 }
		    - target: e3
		      stroke:
		        - { at: 0s, value: "#0000ff" }
		        - { at: 3s, value: inherit }
		""";

	/// <summary>Every case, by the name of its folder.</summary>
	public static readonly (string Name, string Source)[] Cases =
	[
		("fixture/request-flow", Fixture("request-flow.mmd")),
		("fixture/request-sequence", Fixture("request-sequence.mmd")),
		.. new[] { "auto", "build", "walk", "flow", "tour" }.SelectMany(preset => new[]
		{
			($"flowchart/{preset}", $"---\nanimation: {preset}\n---\n{Flowchart}"),
			($"sequence/{preset}", $"---\nanimation: {preset}\n---\n{Sequence}"),
		}),
		("flowchart/path-loop", $"---\nanimation:\n  preset: build\n  path: [A, B, D]\n  loop: true\n---\n{Flowchart}"),
		("flowchart/tracks", $"---\n{Tracks}\n---\n{Flowchart}"),
		("flowchart/nested-build", $"---\nanimation: build\n---\n{Nested}"),
		("flowchart/nested-steps", $"---\nanimation:\n  steps:\n    - show: [inner, one]\n    - travel: e1\n    - travel: C-->D\n    - show: [D]\n---\n{Nested}"),
		("sequence/steps", $"---\nanimation:\n  steps:\n    - show: [C, S]\n    - travel: msg:2\n      label: The reply\n    - show: [msg:1, msg:3]\n---\n{Sequence}"),
		("flowchart/routes", $"---\nanimation:\n  steps:\n    - travel: Start -> Check -> Done \"request\"\n    - travel: Done -> C -> Start\n    - highlight: D -> Check |ok|\n      flow: C -> A\n---\n{Flowchart}"),
		("sequence/replies", "---\nanimation:\n  steps:\n    - travel: Client -> S -> Client\n    - travel: S -> Client\n---\nsequenceDiagram\n  participant C as Client\n  C->>S: Hello\n"),
		("flowchart/states", $"---\n{States}\n---\n{Flowchart}"),
		("flowchart/state-tracks", $"---\n{StateTracks}\n---\n{Nested}"),
		("sequence/states", $"---\n{SequenceStates}\n---\n{Sequence}"),
		("flowchart/attention", $"---\n{Attention}\n---\n{AttentionFlowchart}"),
		("flowchart/attention-tracks", $"---\n{AttentionTracks}\n---\n{Flowchart}"),
		("sequence/attention", $"---\n{SequenceAttention}\n---\n{Sequence}"),
		("flowchart/endings", $"---\n{Endings(HappyPath, TimesOut)}\n---\n{EndingsFlowchart}"),
		("flowchart/endings-timeout", $"---\n{Endings(TimesOut, HappyPath)}\n---\n{EndingsFlowchart}"),
		("flowchart/failure", $"---\n{Failure}\n---\n{Flowchart}"),
		("sequence/failure", $"---\n{SequenceFailure}\n---\n{Sequence}"),
		("flowchart/messages", $"---\n{Messages}\n---\n{Flowchart}"),
		("sequence/messages", $"---\n{SequenceMessages}\n---\n{Sequence}"),
		("flowchart/message-tracks", $"---\n{MessageTracks}\n---\n{Nested}"),
		("flowchart/highlights", $"---\nanimation:\n  highlights:\n    - flow: Start -> Check -> Done\n    - node: C\n      as: fail\n    - path: Start -> C -> D\n      as: ok\n---\n{Flowchart}"),
		("flowchart/highlights-steps", $"---\nanimation:\n  steps:\n    - show: [B]\n    - travel: Start -> Check\n      label: Checked\n    - highlight: Done\n  highlights:\n    - node: Check\n    - path: Start -> Check -> Done\n---\n{Flowchart}"),
		("sequence/highlights", $"---\nanimation:\n  highlights:\n    - node: S\n      as: warn\n    - path: Client -> S\n    - flow: S -> Client\n---\n{Sequence}"),
		("state/run-try", $"---\n{Machine}\n---\n{StateMachine}"),
		("state/auto", $"---\nanimation: auto\n---\n{StateMachine}"),
		("state/composite-build", $"---\nanimation: build\n---\n{CompositeMachine}"),
		("state/composite-run", $"---\n{CompositeRun}\n---\n{CompositeMachine}"),
		.. new[] { "auto", "build", "walk", "tour" }.SelectMany(preset => new[]
		{
			($"class/{preset}", $"---\nanimation: {preset}\n---\n{ClassDiagram}"),
			($"er/{preset}", $"---\nanimation: {preset}\n---\n{ErDiagram}"),
			($"requirement/{preset}", $"---\nanimation: {preset}\n---\n{RequirementDiagram}"),
		}),
		("class/steps", $"---\nanimation:\n  steps:\n    - travel: Customer -> Order |places|\n      mark: {{ Order: ok }}\n    - travel: Payment -> Order\n      focus: [Order, Payment]\n  highlights:\n    - node: LineItem\n      as: warn\n---\n{ClassDiagram}"),
		("er/highlights", $"---\nanimation:\n  highlights:\n    - node: ORDER\n    - path: CUSTOMER -> ORDER |places|\n      as: ok\n    - flow: ORDER -> LINE-ITEM\n---\n{ErDiagram}"),
		("requirement/steps", $"---\nanimation:\n  steps:\n    - show: [checkout_req]\n    - travel: checkout_service -> payment_req |satisfies|\n      badge: {{ at: payment_req, text: verified, as: ok }}\n---\n{RequirementDiagram}"),
		("sequence/play-note", $"---\n{SequencePlay}\n---\n{SequenceNotes}"),
		("zenuml/play", $"---\n{ZenUmlPlay}\n---\n{ZenUml}"),
		("zenuml/auto", $"---\nanimation: auto\n---\n{ZenUml}"),
		("block/steps", $"---\nanimation:\n  steps:\n    - travel: Client -> API -> Queue\n    - mark: {{ Worker: fail }}\n      highlight: Database\n    - travel: Worker -> DB |write|\n---\n{Block}"),
		("block/auto", $"---\nanimation: auto\n---\n{Block}"),
		("usecase/steps", $"---\nanimation:\n  steps:\n    - travel: Customer -> Checkout\n    - travel: Checkout -> Browse |include|\n    - mark: {{ Track delivery: ok, Support -> Track: ok }}\n---\n{Usecase}"),
		("usecase/build", $"---\nanimation: build\n---\n{Usecase}"),
		("agentflow/steps", $"---\nanimation:\n  steps:\n    - travel: Brief -> Draft copy -> spell_check\n    - highlight: Style guide\n      flow: Draft copy -> Style guide\n    - fail: spell_check\n---\n{AgentflowLine}"),
		// The walk of corpus/agentflow/docs-agentflow-002.mmd puts a dot beside an arrowhead the attribute output clips a
		// quarter pixel off Chromium's, #763.
		("agentflow/auto", $"---\nanimation: auto\n---\n{AgentflowLine}"),
		("gantt/auto", $"---\nanimation: auto\n---\n{GanttChart}"),
		("gantt/sweep", $"---\nanimation:\n  steps:\n    - label: Design starts the release\n      sweep: 2024-01-06\n    - label: The UI is built early\n      sweep: 2024-01-16\n      badge: {{ at: Build UI, text: early, as: ok }}\n    - label: Launch\n      sweep: end\n      note: {{ span: task:1..task:2, text: two weeks }}\n---\n{GanttChart}"),
		("timeline/auto", $"---\nanimation: auto\n---\n{TimelineChart}"),
		("timeline/note", $"---\nanimation:\n  steps:\n    - show: \"2020\"\n    - show: \"2021\"\n      note: {{ span: period:1..period:2, text: the first two years }}\n---\n{TimelineChart}"),
		("journey/auto", $"---\nanimation: auto\n---\n{JourneyChart}"),
		("journey/steps", $"---\nanimation:\n  steps:\n    - mark: {{ Make tea: ok }}\n    - mark: {{ Do work: fail }}\n      note: {{ span: task:1..task:2, text: the morning }}\n---\n{JourneyChart}"),
		("pie/auto", $"---\nanimation: auto\n---\n{PieChart}"),
		("pie/build", $"---\nanimation: build\n---\n{PieChart}"),
		("quadrant/auto", $"---\nanimation: auto\n---\n{QuadrantChart}"),
		("quadrant/steps", $"---\nanimation:\n  steps:\n    - show: Campaign B\n    - focus: Campaign A\n      mark: {{ Campaign B: fail }}\n---\n{QuadrantChart}"),
		("radar/auto", $"---\nanimation: auto\n---\n{RadarChart}"),
		("radar/build", $"---\nanimation: build\n---\n{RadarChart}"),
		("xychart/auto", $"---\nanimation: auto\n---\n{XyChart}"),
		("xychart/build", $"---\nanimation: build\n---\n{XyChart}"),
		("xychart/set", $"---\nanimation:\n  steps:\n    - label: Q3 falls short\n      set: {{ bar: Q3, value: 45 }}\n      mark: {{ Q3: fail }}\n    - label: Q3 recovers\n      set: {{ bar: Q3, value: 75 }}\n---\n{XyChart}"),
		.. new[] { "auto", "build", "walk" }.Select(preset => ($"architecture/{preset}", $"---\nanimation: {preset}\n---\n{Architecture}")),
		("architecture/steps", $"---\n{ArchitectureSteps}\n---\n{Architecture}"),
		("architecture/highlights", $"---\nanimation:\n  highlights:\n    - node: Server\n      as: fail\n    - path: Gateway -> hub -> Server\n    - flow: Server -> Database\n      as: warn\n---\n{Architecture}"),
		("c4/context-steps", $"---\n{C4ContextSteps}\n---\n{C4Context}"),
		.. new[] { "auto", "build", "tour" }.Select(preset => ($"git/{preset}", $"---\nanimation: {preset}\n---\n{GitGraph}")),
		("git/steps", $"---\n{GitSteps}\n---\n{GitGraph}"),
		("kanban/auto", $"---\nanimation: auto\n---\n{KanbanBoard}"),
		("kanban/move", $"---\nanimation:\n  steps:\n    - label: Review picks up the login fix\n      move: {{ cards: [Fix login], to: Review }}\n    - move: {{ cards: [Write docs, Add tests], to: Done }}\n---\n{KanbanBoard}"),
		("mindmap/auto", $"---\nanimation: auto\n---\n{MindmapTree}"),
		("mindmap/expand", $"---\nanimation:\n  steps:\n    - expand: Origins\n    - expand: Research\n      focus: Research\n---\n{MindmapTree}"),
		("treeview/auto", $"---\nanimation: auto\n---\n{TreeViewFiles}"),
		("treeview/expand", $"---\nanimation:\n  steps:\n    - expand: /\n    - focus: src\n---\n{TreeViewFiles}"),
		("treemap/steps", $"---\nanimation:\n  steps:\n    - show: Electronics\n      highlight: Phones\n    - mark: {{ tile:3: ok }}\n      focus: Clothing\n    - badge: {{ at: Services, text: flat, as: info }}\n---\n{Treemap}"),
		("treemap/auto", $"---\nanimation: auto\n---\n{Treemap}"),
		("venn/focus", $"---\nanimation:\n  steps:\n    - highlight: Viable\n    - focus: Buildable\n    - mark: {{ Viable: warn }}\n      focus: Desirable&Viable\n---\n{Venn}"),
		("venn/build", $"---\nanimation: build\n---\n{Venn}"),
		("packet/steps", $"---\nanimation:\n  steps:\n    - highlight: Source Port\n    - mark: {{ field:2: fail }}\n      focus: Checksum\n    - badge: {{ at: Length, text: 16 bits }}\n---\n{Packet}"),
		("ishikawa/auto", $"---\nanimation: auto\n---\n{Fishbone}"),
		("ishikawa/steps", $"---\nanimation:\n  steps:\n    - show: Blurry Photo\n    - expand: Equipment\n      mark: {{ Lens: warn }}\n    - highlight: Dirty lens\n      callout: {{ at: Dirty lens, text: clean it }}\n    - focus: Process\n      badge: {{ at: User, text: often, as: fail }}\n---\n{Fishbone}"),
		("cynefin/auto", $"---\nanimation: auto\n---\n{Cynefin}"),
		("cynefin/steps", $"---\nanimation:\n  steps:\n    - travel: complex -> complicated \"Pattern identified\"\n      mark: {{ Complex: warn }}\n    - highlight: Competitive analysis\n      badge: {{ at: clear, text: next }}\n    - callout: {{ at: Standard pricing, text: cheap }}\n      focus: [chaotic, Crisis management]\n---\n{Cynefin}"),
		("cynefin/highlights", $"---\nanimation:\n  highlights:\n    - path: complex -> complicated -> clear\n      as: ok\n    - flow: clear -> chaotic\n---\n{Cynefin}"),
		("wardley/auto", $"---\nanimation: auto\n---\n{Wardley}"),
		("wardley/build", $"---\nanimation: build\n---\n{Wardley}"),
		("wardley/steps", $"---\nanimation:\n  steps:\n    - travel: Business -> Cup of Tea -> Hot Water -> Kettle\n      mark: {{ Kettle: warn }}\n    - travel: evolve:Kettle\n      badge: {{ at: Kettle, text: commodity }}\n    - highlight: Power\n      callout: {{ at: Power, text: grid }}\n    - cut: Kettle -> Power\n---\n{Wardley}"),
		("swimlane/auto", $"---\nanimation: auto\n---\n{Swimlane}"),
		("swimlane/steps", $"---\nanimation:\n  steps:\n    - travel: Browse -> Pay -> Pick\n    - focus: Warehouse\n      highlight: Ship\n---\n{Swimlane}"),
		("railroad/auto", $"---\nanimation: auto\n---\n{RailroadGrammar}"),
		("railroad/steps", $"---\nanimation:\n  steps:\n    - show: number\n      mark: {{ number/sign: warn }}\n    - highlight: number/digit\n      callout: {{ at: \"+\", text: plus }}\n    - expand: digit\n      focus: digit\n      badge: {{ at: \"9\", text: last, as: ok }}\n---\n{RailroadGrammar}"),
		("eventmodeling/auto", $"---\nanimation: auto\n---\n{EventModel}"),
		("eventmodeling/steps", $"---\nanimation:\n  steps:\n    - travel: 01 -> 02 -> 03\n      mark: {{ ItemAdded: ok }}\n    - travel: 04 -> 05 -> 06 -> 07\n      badge: {{ at: ChangeInventory, text: retry, as: warn }}\n    - focus: \"Stream: Cart\"\n      callout: {{ at: Events, text: the stream }}\n    - cut: 05 -> 06\n---\n{EventModel}"),
	];

	// corpus/railroad/docs-railroad-005.mmd
	private const string RailroadGrammar = """
		railroad-ebnf-beta
		title "Optional Sign"

		sign = "+" | "-" ;
		number = sign? digit+ ;
		digit = "0" | "1" | "2" | "3" | "4" | "5" | "6" | "7" | "8" | "9" ;
		""";

	// corpus/eventmodeling/docs-eventmodeling-006.mmd
	private const string EventModel = """
		eventmodeling

		tf 01 ui CartUI
		tf 02 cmd AddItem
		tf 03 evt ItemAdded

		rf 04 evt External.InventoryChanged
		tf 05 pcr InventoryProcessor
		tf 06 cmd ChangeInventory
		tf 07 evt Cart.InventoryChanged
		""";

	// corpus/ishikawa/docs-ishikawa-001.mmd, shortened
	private const string Fishbone = """
		ishikawa-beta
		    Blurry Photo
		    Process
		        Out of focus
		        Shutter speed too slow
		    User
		        Shaky hands
		    Equipment
		        Lens
		            Dirty lens
		        Sensor
		    Environment
		        Too dark
		""";

	// corpus/cynefin/docs-cynefin-002.mmd
	private const string Cynefin = """
		cynefin-beta
		  title Strategy Categorization
		  complex
		    "Market research"
		  complicated
		    "Competitive analysis"
		  clear
		    "Standard pricing"
		  chaotic
		    "Crisis management"
		  complex --> complicated : "Pattern identified"
		  complicated --> clear : "Best practice codified"
		  clear --> chaotic : "Complacency"
		  chaotic --> complex : "Stabilized"
		""";

	// corpus/wardley/docs-wardley-001.mmd
	private const string Wardley = """
		wardley-beta
		title Tea Shop Value Chain
		anchor Business [0.95, 0.63]
		component Cup of Tea [0.79, 0.61]
		component Tea [0.63, 0.81]
		component Hot Water [0.52, 0.80]
		component Kettle [0.43, 0.35]
		component Power [0.10, 0.70]
		Business -> Cup of Tea
		Cup of Tea -> Tea
		Cup of Tea -> Hot Water
		Hot Water -> Kettle
		Kettle -> Power
		evolve Kettle 0.62
		evolve Power 0.89
		note "Standardising power allows Kettles to evolve faster" [0.30, 0.49]
		""";

	// corpus/swimlanes/docs-swimlanes-001.mmd
	private const string Swimlane = """
		swimlane-beta LR
		  subgraph Customer
		    Browse[Browse catalogue]
		    Pay[Pay]
		  end
		  subgraph Warehouse
		    Pick[Pick items]
		    Ship[Ship order]
		  end
		  subgraph Finance
		    Invoice[Raise invoice]
		  end
		  Browse --> Pay
		  Pay --> Pick
		  Pick --> Ship
		  Pay --> Invoice
		""";

	private const string KanbanBoard = """
		kanban
		  todo[Todo]
		    login[Fix login]
		    docs[Write docs]
		    tests[Add tests]
		  review[Review]
		    api[API review]
		  done[Done]
		""";

	private const string MindmapTree = """
		mindmap
		  root((Ideas))
		    Origins
		      History
		      Popularisation
		    Research
		      Effects
		""";

	private const string TreeViewFiles = """
		treeView-beta
		  src/
		    app.ts
		    lib/
		      util.ts
		  README.md
		""";

	private const string Treemap = """
		treemap-beta
		"Products"
		    "Electronics"
		        "Phones": 50
		        "Computers": 30
		    "Clothing"
		        "Men's": 40
		        "Women's": 20
		"Services": 35
		""";

	// corpus/venn/docs-venn-001.mmd, with an overlap without a label
	private const string Venn = """
		venn-beta
		  title What makes a good feature
		  set Desirable
		  set Feasible
		  set Viable
		  union Desirable,Feasible["Buildable"]
		  union Feasible,Viable["Sustainable"]
		  union Desirable,Viable
		""";

	// corpus/packet/mermaider-packet-udp.mmd
	private const string Packet = """
		packet-beta
		title UDP Header
		0-15: "Source Port"
		16-31: "Destination Port"
		32-47: "Length"
		48-63: "Checksum"
		""";

	// corpus/agentflow/docs-agentflow-004.mmd
	private const string AgentflowLine = """
		agentflow-beta LR
		  brief["Brief"]@{ shape: input }
		  draft["Draft copy"]@{ shape: task }
		  spellcheck["spell_check"]@{ shape: tool }
		  guide["Style guide"]@{ shape: refdoc }
		  publish["Publish"]@{ shape: action }

		  brief --> draft --> spellcheck --> publish
		  draft -.- guide
		""";

	// corpus/block/mermaider-block-labelled-edges.mmd
	private const string Block = """
		block-beta
		columns 3
		  Client["Client"] space API["API"]
		  space space space
		  Queue["Queue"] Worker["Worker"] DB["Database"]
		  Client -- "request" --> API
		  API -- "enqueue" --> Queue
		  Queue -- "pull" --> Worker
		  Worker -- "write" --> DB
		""";

	// corpus/usecase/docs-usecase-002.mmd
	private const string Usecase = """
		usecase-beta
		direction LR
		actor Customer
		actor Support
		systemBoundary Storefront
		  Browse("Browse catalogue")
		  Checkout("Checkout")
		end
		systemBoundary Fulfilment
		  Track("Track delivery")
		end
		Customer --> Browse
		Customer --> Checkout
		Customer --> Track
		Support --> Track
		Checkout ..> : include Browse
		""";

	private const string GitGraph = """
		gitGraph
		  commit id: "init"
		  commit id: "api"
		  branch feature
		  checkout feature
		  commit id: "ui"
		  commit id: "fix"
		  checkout main
		  merge feature id: "release" tag: "v1.0"
		""";

	private const string GitSteps = """
		animation:
		  steps:
		    - label: The API lands on main
		      play: commit:1..commit:2
		    - play: ui..fix
		      mark: { fix: warn }
		      note: { span: ui..fix, text: 2 days }
		    - label: The release merges the feature
		      play: release
		      badge: { at: release, text: v1.0, as: ok }
		    - travel: api -> release
		""";

	private const string GanttChart = """
		gantt
		  dateFormat YYYY-MM-DD
		  title Release
		  section Design
		  Design the API :des1, 2024-01-01, 7d
		  Build UI :ui, after des1, 10d
		  section Launch
		  Ship :milestone, ship, after ui, 0d
		""";

	private const string TimelineChart = """
		timeline
		  title History
		  2020 : Founded
		  2021 : First release : Second office
		  2022 : IPO
		""";

	private const string PieChart = """
		pie title Pets adopted by volunteers
		  "Dogs" : 386
		  "Cats" : 85
		  "Rats" : 15
		""";

	private const string QuadrantChart = """
		quadrantChart
		  title Reach and engagement
		  x-axis Low Reach --> High Reach
		  y-axis Low Engagement --> High Engagement
		  Campaign A: [0.3, 0.6]
		  Campaign B: [0.45, 0.23]
		  Campaign C: [0.57, 0.69]
		""";

	private const string RadarChart = """
		radar-beta
		  axis food["Food"], service["Service"], price["Price"], ambiance["Ambiance"]
		  curve a["Restaurant A"]{4, 3, 2, 4}
		  curve c["Restaurant C"]{2, 3, 4, 2}
		  max 5
		""";

	private const string XyChart = """
		xychart
		  x-axis [Q1, Q2, Q3, Q4]
		  y-axis "Sales" 0 --> 100
		  bar [40, 55, 75, 60]
		  line [30, 45, 70, 65]
		""";

	private const string JourneyChart = """
		journey
		  title My day
		  section Go to work
		    Make tea: 5: Me
		    Go upstairs: 3: Me
		  section Work
		    Do work: 1: Me, Cat
		""";

	// Without a group, the view box starts on a whole pixel. Chromium draws a group it animates at an offset of its own, so
	// an animated line on a half pixel is drawn a pixel wider than FrameAt draws it. AnimationArchitectureC4Tests holds groups.
	// pulse is left out: Chromium draws the title of a service it scales a little softer than FrameAt does.
	private const string Architecture = """
		architecture-beta
		  service db(database)[Database]
		  service server(server)[Server]
		  service gateway(internet)[Gateway]
		  junction hub
		  gateway:R --> L:hub
		  hub:R -[requests]- L:server
		  server:R --> L:db
		""";

	private const string ArchitectureSteps = """
		animation:
		  steps:
		    - label: A request reaches the server
		      travel: Gateway -> hub -> Server "GET /orders"
		    - highlight: Database
		      mark: { Server: ok, server -> db: warn }
		      badge: { at: Database, text: slow, as: warn }
		    - label: The answer comes back
		      travel: Database -> Server -> hub -> Gateway
		      callout: { at: Database, text: one region }
		      focus: [Server, Database]
		    - hide: [gateway]
		      draw: hub -> server
		""";

	// The attribute output places a C4 label up to a pixel from where Chromium draws it, so only a case whose motion
	// crosses no label is held here. AnimationArchitectureC4Tests holds the dynamic diagram, auto, flows and highlights.
	private const string C4Context = """
		C4Context
		  title Internet banking
		  Person(customer, "Customer", "A bank customer")
		  System(banking, "Banking System", "Views accounts")
		  System_Ext(mail, "E-mail system", "Sends e-mails")
		  SystemDb_Ext(mainframe, "Mainframe", "Stores accounts")
		  Rel(customer, banking, "Uses")
		  Rel(banking, mail, "Sends e-mail")
		  Rel(banking, mainframe, "Reads from")
		  Rel(mail, customer, "Sends e-mails to")
		""";

	private const string C4ContextSteps = """
		animation:
		  steps:
		    - label: The customer signs in
		      travel: Customer -> Banking System |Uses|
		      highlight: customer
		    - mark: { mainframe: fail, banking -> mainframe: fail }
		      badge: { at: Mainframe, text: down, as: fail }
		      focus: [banking, mainframe]
		    - travel: banking -> mail -> customer
		      group: { nodes: [mail, customer], label: Notified }
		    - hide: mainframe
		""";

	private const string ClassDiagram = """
		classDiagram
		  class Customer {
		    +String name
		  }
		  class Order {
		    +total() Money
		  }
		  Customer "1" --> "*" Order : places
		  Order "1" *-- "*" LineItem : contains
		  Order --> Payment : settled by
		""";

	private const string ErDiagram = """
		erDiagram
		  CUSTOMER ||--o{ ORDER : places
		  ORDER ||--|{ LINE-ITEM : contains
		  CUSTOMER }|..|{ DELIVERY-ADDRESS : uses
		""";

	private const string RequirementDiagram = """
		requirementDiagram
		  requirement checkout_req {
		    id: 1
		    risk: high
		  }
		  functionalRequirement payment_req {
		    id: 1.1
		  }
		  element checkout_service {
		    type: service
		  }
		  checkout_req - contains -> payment_req
		  checkout_service - satisfies -> payment_req
		""";

	private const string SequenceNotes = """
		sequenceDiagram
		  participant B as Browser
		  participant A as API
		  participant D as DB
		  B->>+A: GET /orders
		  Note right of A: checks the token
		  A->>D: SELECT orders
		  D-->>A: rows
		  A-->>-B: 200 OK
		""";

	private const string SequencePlay = """
		animation:
		  steps:
		    - label: The request reaches the database
		      play: msg:1..msg:2
		      mark: { "msg:2": warn }
		    - label: The answer comes back
		      play: msg:3..msg:4
		      note: { span: msg:2..msg:3, text: 38 ms, as: warn }
		    - show: [note:1, activation:1]
		      highlight: note:1
		""";

	private const string ZenUml = """
		zenuml
		  Client
		  API
		  DB
		  Client->API.getOrders() {
		    rows = DB.query()
		    return rows
		  }
		  Client->API: thanks
		""";

	private const string ZenUmlPlay = """
		animation:
		  steps:
		    - play: msg:1..msg:2
		      mark: { "msg:2": warn }
		    - play: msg:3..msg:5
		      note: { span: msg:2..msg:3, text: 38 ms }
		      callout: { at: msg:1, text: a sync call }
		""";

	private const string StateMachine = """
		stateDiagram-v2
		  [*] --> Idle
		  Idle --> Loading : fetch
		  Loading --> Ready : ok
		  Loading --> Error : timeout
		  Error --> Idle : retry
		""";

	private const string Machine = """
		animation:
		  steps:
		    - label: A fetch that times out
		      run: "[*] -> Idle -> Loading -> Error"
		    - label: Retry, and this time it loads
		      run: Error -> Idle -> Loading -> Ready
		    - label: Ready cannot go straight to Error
		      try: { route: Ready -> Error, reason: no transition }
		    - try: { route: Idle -> Loading, reason: offline }
		""";

	private const string CompositeMachine = """
		%%{init: {"layout": "dagre"}}%%
		stateDiagram-v2
		  [*] --> Idle
		  Idle --> Active : start
		  state Active {
		    [*] --> Working
		    Working --> Paused : pause
		    Paused --> Working : resume
		    Working --> [*] : finish
		  }
		  Active --> Done : close
		  Done --> [*]
		""";

	private const string CompositeRun = """
		animation:
		  steps:
		    - run: "[*] -> Idle -> Active -> Working -> Paused"
		    - run: Paused -> Working -> [*] -> Done
		    - try: { route: Done -> Idle, reason: final }
		""";

	/// <summary>Cases drawn in a look whose nodes and participants cast shadows, by the name of its folder.</summary>
	public static readonly (string Name, string Look, string Source)[] LookCases =
	[
		("look/neon-steps", "neon", "---\nanimation:\n  steps:\n    - show: [A]\n    - show: [B, e1]\n      travel: e1\n---\nflowchart LR\n  A e1@--> B\n  class A active\n"),
		("look/midnight-tracks", "midnight", $"---\n{Tracks}\n---\n{Flowchart}"),
		("look/midnight-tracks-every-shadow-first", "midnight", $"---\nconfig:\n  layout: dagre\n  flowchart:\n    nodeSpacing: 2\n    rankSpacing: 2\n{Tracks}\n---\n{Flowchart}"),
		("look/lift-sequence-steps", "lift", $"---\nanimation:\n  steps:\n    - show: [C]\n    - show: [S]\n    - travel: msg:2\n---\n{Sequence}"),
	];

	/// <summary>Cases drawn in an enhanced layout of STM's own, in the look <c>stm</c>, by the name of its folder.</summary>
	public static readonly (string Name, string Source)[] EnhancedCases =
	[
		.. new[] { "auto", "build", "tour" }.Select(preset => ($"enhanced/gantt-{preset}", $"---\nanimation: {preset}\n---\n{EnhancedGanttChart}")),
		("enhanced/gantt-steps", $"---\nanimation:\n  steps:\n    - highlight: Build UI\n      badge: {{ at: Design the API, text: late, as: warn }}\n    - mark: {{ des1: ok, ship: fail }}\n    - highlight: Launch\n      callout: {{ at: ui, text: Waits for the texts }}\n    - highlight: freeze\n      focus: {{ at: ui, close: true }}\n    - note: {{ span: task:1..task:2, text: two weeks }}\n---\n{EnhancedGanttChart}"),
		("enhanced/gantt-compact-sweep", $"---\ndisplayMode: compact\nanimation:\n  steps:\n    - sweep: 2024-01-06\n    - sweep: 2024-01-16\n      badge: {{ at: Build UI, text: early, as: ok }}\n    - sweep: end\n---\n{EnhancedGanttChart}"),
		.. new[] { "auto", "build", "walk", "flow", "tour" }.Select(preset => ($"enhanced/sequence-{preset}", $"---\nanimation: {preset}\n---\n{EnhancedSequence}")),
		.. new[] { "auto", "build", "walk", "tour", "point" }.Select(preset => ($"enhanced/journey-{preset}", $"---\nanimation: {preset}\n---\n{EnhancedJourney}")),
		("enhanced/journey-steps", $"---\nanimation:\n  steps:\n    - mark: {{ Fill in the form: fail }}\n      badge: {{ at: Take a book home, text: two days late, as: warn }}\n    - callout: {{ at: Fill in the form, text: the slow part of the visit }}\n      note: {{ span: task:1..task:3, text: 11 minutes }}\n    - group: {{ nodes: [Get the card, Take a book home], label: At the desk, as: info }}\n    - callout: {{ at: Look up the hours, text: open late on Thursday }}\n    - focus: {{ at: Fill in the form, close: true }}\n    - focus: all\n---\n{EnhancedJourney}"),
		("enhanced/journey-rows-paint", $"---\nanimation:\n  duration: 2s\n  tracks:\n    - target: section:1\n      fill:\n        - {{ at: 0s, value: inherit }}\n        - {{ at: 1s, value: \"#ffd166\" }}\n    - target: task:5\n      fill:\n        - {{ at: 0s, value: inherit }}\n        - {{ at: 2s, value: \"#118ab2\" }}\n---\n{EnhancedJourneyInRows}"),
		.. new[] { "auto", "build", "walk", "flow", "tour" }.Select(preset => ($"enhanced/git-{preset}", $"---\nanimation: {preset}\n---\n{EnhancedGit}")),
		("enhanced/git-steps", $"---\nanimation:\n  steps:\n    - play: commit:1..commit:3\n      mark: {{ Accept long names: warn }}\n    - play: Fix is in..Search is in\n      badge: {{ at: Release 1, text: checked, as: ok }}\n      count: {{ at: Fix is in, from: 1, to: 30, unit: users }}\n    - travel: {{ route: Accept long names -> Fix is in, token: fix }}\n      callout: {{ at: Fix is in, text: out in a day }}\n    - focus: {{ at: fix-login, close: true }}\n      note: {{ span: Accept long names..Fix is in, text: one day }}\n    - focus: all\n      group: {{ nodes: [Release 1, Search index], label: The first week, as: info }}\n---\n{EnhancedGit}"),
		("enhanced/git-tracks", $"---\nanimation:\n  duration: 2s\n  tracks:\n    - target: Release 1\n      fill: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#ffd166\" }}]\n    - target: Fix is in\n      stroke: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#b35900\" }}]\n    - target: Release 1 -> Search index\n      stroke: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#b35900\" }}]\n    - target: Accept long names\n      scale: [{{ at: 0s, value: 1 }}, {{ at: 2s, value: 1.2 }}]\n    - target: search\n      fill: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#e0f2e9\" }}]\n    - target: search\n      opacity: [{{ at: 0s, value: 0.4 }}, {{ at: 2s, value: 1 }}]\n---\n{EnhancedGit}"),
		.. new[] { "auto", "build" }.Select(preset => ($"enhanced/git-rows-{preset}", $"---\nconfig:\n  gitGraph:\n    useWidth: 420\nanimation: {preset}\n---\n{EnhancedGitInRows}")),
		("enhanced/git-upright", $"---\nanimation:\n  steps:\n    - play: commit:1..commit:3\n      badge: {{ at: Release 1, text: checked, as: ok }}\n    - play: Fix is in..Search is in\n      count: {{ at: Accept long names, from: 1, to: 30, unit: users }}\n      mark: {{ Fix is in: ok }}\n---\n{EnhancedGit.Replace("gitGraph", "gitGraph TB:", StringComparison.Ordinal)}"),
		.. new[] { "build", "tour" }.Select(preset => ($"enhanced/journey-rows-{preset}", $"---\nanimation: {preset}\n---\n{EnhancedJourneyInRows}")),
		("enhanced/sequence-steps", $"---\nanimation:\n  steps:\n    - travel: Browser -> API\n      mark: {{ msg:2: ok, D: warn }}\n    - travel: {{ route: API -> API, token: token }}\n      badge: {{ at: D, text: busy, as: warn }}\n    - focus: {{ at: msg:3, close: true }}\n      callout: {{ at: msg:3, text: the slow part }}\n    - play: msg:3..msg:5\n      note: {{ span: msg:3..msg:4, text: 38 ms }}\n    - because: {{ route: D -> API, text: the index is missing }}\n      group: {{ nodes: [API, D], label: Backend, as: info }}\n---\n{EnhancedSequence}"),
		.. new[] { "auto", "build", "walk", "flow", "tour" }.Select(preset => ($"enhanced/er-{preset}", $"---\nanimation: {preset}\n---\n{EnhancedEr}")),
		("enhanced/er-steps", $"---\nanimation:\n  steps:\n    - highlight: ORDER\n      badge: {{ at: CUSTOMER, text: new, as: ok }}\n    - travel: {{ route: CUSTOMER -> ORDER, token: basket }}\n      mark: {{ LINE_ITEM: warn }}\n    - focus: {{ at: ORDER -> LINE_ITEM, close: true }}\n      callout: {{ at: ORDER -> LINE_ITEM, text: one or more }}\n    - travel: CLERK -> CLERK\n      group: {{ nodes: [ORDER, LINE_ITEM], label: Kept ten years, as: info }}\n---\n{EnhancedEr}"),
		("enhanced/er-tracks", $"---\nanimation:\n  duration: 2s\n  tracks:\n    - target: ORDER\n      fill: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#ffd166\" }}]\n    - target: ORDER\n      stroke: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#b35900\" }}]\n    - target: CUSTOMER -> ORDER\n      stroke: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#b35900\" }}]\n    - target: CUSTOMER -> ORDER\n      scale: [{{ at: 0s, value: 1 }}, {{ at: 2s, value: 1.1 }}]\n    - target: sales\n      fill: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#e0f2e9\" }}]\n    - target: sales\n      opacity: [{{ at: 0s, value: 0.4 }}, {{ at: 2s, value: 1 }}]\n---\n{EnhancedEr}"),
		.. new[] { "auto", "build", "tour" }.Select(preset => ($"enhanced/xychart-{preset}", $"---\nanimation: {preset}\n---\n{EnhancedXyChart}")),
		("enhanced/xychart-steps", $"---\nanimation:\n  steps:\n    - set: {{ bar: bar:3, value: -30 }}\n      mark: {{ bar:1: ok }}\n    - set: {{ bar: bar:6, value: 45 }}\n      badge: {{ at: bar:2, text: checked, as: info }}\n    - focus: bar:4\n      callout: {{ at: bar:5, text: The road was shut }}\n    - highlight: Plan\n    - set: {{ bar: bar:3, value: 20 }}\n      count: {{ at: bar:4, from: 1, to: 9, unit: carts }}\n---\n{EnhancedXyChart}"),
		.. new[] { "auto", "build", "tour" }.Select(preset => ($"enhanced/treemap-{preset}", $"---\nanimation: {preset}\n---\n%% @view bars\n{Treemap}")),
		("enhanced/treemap-steps", $"---\nanimation:\n  steps:\n    - show: Electronics\n      highlight: Phones\n    - mark: {{ tile:3: ok }}\n      callout: {{ at: Phones, text: the most }}\n    - badge: {{ at: Services, text: flat, as: info }}\n      count: {{ at: Services, from: 1, to: 9, unit: teams }}\n---\n%% @view bars\n{Treemap}"),
		.. new[] { "auto", "build", "walk", "flow", "tour" }.Select(preset => ($"enhanced/matrix-{preset}", $"---\nanimation: {preset}\n---\n%% @view matrix\n{Matrix}")),
		("enhanced/matrix-steps", $"---\nanimation:\n  steps:\n    - travel: {{ route: Web shop -> Orders, token: basket }}\n      mark: {{ Orders: ok, Stock: fail, Mail -> Queue: warn }}\n    - badge: {{ at: Stock, text: late, as: warn }}\n      count: {{ at: Stock, from: 1, to: 120, unit: ms }}\n      fill: {{ at: Orders, value: 6/8 }}\n      scale: {{ Orders: 3 }}\n    - cut: Orders -> Stock\n      ghost: Report\n    - focus: {{ at: [Mail, Queue], close: true }}\n      callout: {{ at: Mail, text: Asks again }}\n    - retry: Orders -> Mail\n      highlight: Stock\n    - draw: Stock -> Report\n---\n%% @view matrix\n{Matrix}"),
		("enhanced/matrix-tracks", $"---\nanimation:\n  duration: 2s\n  tracks:\n    - target: Orders\n      scale: [{{ at: 0s, value: 1 }}, {{ at: 2s, value: 1.2 }}]\n    - target: Mail\n      fill: [{{ at: 0s, value: \"#ffd166\" }}, {{ at: 2s, value: \"#e0f2e9\" }}]\n    - target: shop\n      fill: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#ffd166\" }}]\n    - target: shop\n      scale: [{{ at: 0s, value: 1 }}, {{ at: 2s, value: 1.05 }}]\n    - target: Orders -> Stock\n      stroke: [{{ at: 0s, value: inherit }}, {{ at: 2s, value: \"#b35900\" }}]\n    - target: Orders -> Stock\n      stroke-width: [{{ at: 0s, value: 1.5 }}, {{ at: 2s, value: 4 }}]\n    - target: Mail -> Queue\n      opacity: [{{ at: 0s, value: 0.2 }}, {{ at: 2s, value: 1 }}]\n---\n%% @view matrix\n{Matrix}"),
		("enhanced/matrix-subgraphs", "---\nanimation:\n  steps:\n    - highlight: parted\n    - highlight: own\n      show: own\n    - focus: own\n---\n%% @view matrix\nflowchart LR\nsubgraph parted [Both ends of the line]\nA\nC\nend\nsubgraph own [A row of its own]\nD --> E\nend\nA --> B --> C\nB --> own\nC --> D\n"),
		("enhanced/matrix-edge-steps", $"%% @view matrix\n{Matrix}\n  e1@{{ step: 1 }}\n  e2@{{ step: 2 }}\n  e3@{{ step: 2 }}"),
	];

	private const string Matrix = """
		flowchart LR
		  subgraph shop [Shop]
		    Web[Web shop] e1@-->|orders| Orders
		    Orders --> Stock
		    Orders --> Mail
		  end
		  Mail e2@--> Queue --> Mail
		  Stock e3@<--> Report
		  Web -->|returns| Orders
		  Kiosk --- Web
		""";

	private const string FrameWords = """
		%% @title What the garden gave this year
		%% @subtitle Every basket is weighed at the gate before it goes to the kitchen.
		%% @note Weights: Each basket was weighed twice.
		%% @source The garden book
		""";

	/// <summary>Cases of types without an enhanced layout inside the frame of their comments, in the look <c>stm</c>, by the name of its folder.</summary>
	public static readonly (string Name, string Source)[] FramedCases =
	[
		.. new[] { "auto", "build", "walk", "flow", "tour" }.Select(preset => ($"framed/flowchart-{preset}", $"---\nanimation: {preset}\n---\n{FrameWords}\n{Flowchart}")),
		("framed/flowchart-attention", $"---\n{Attention}\n---\n{FrameWords}\n{AttentionFlowchart}"),
		("framed/flowchart-messages", $"---\n{Messages}\n---\n{FrameWords}\n{Flowchart}"),
		("framed/flowchart-states", $"---\n{States}\n---\n{FrameWords}\n{Flowchart}"),
		("framed/flowchart-tracks", $"---\n{Tracks}\n---\n{FrameWords}\n{Flowchart}"),
		.. new[] { "auto", "walk" }.Select(preset => ($"framed/class-{preset}", $"---\nanimation: {preset}\n---\n{FrameWords}\n{ClassDiagram}")),
		.. new[] { "auto", "build" }.Select(preset => ($"framed/pie-{preset}", $"---\nanimation: {preset}\n---\n{FrameWords}\n{PieChart}")),
		.. new[] { "auto", "build" }.Select(preset => ($"framed/timeline-{preset}", $"---\nanimation: {preset}\n---\n{FrameWords}\n{TimelineChart}")),
	];

	private const string EnhancedGanttChart = """
		gantt
		  dateFormat YYYY-MM-DD
		  title Release
		  section Design
		  Design the API :done, des1, 2024-01-01, 7d
		  %% @owner Ada
		  %% @progress 40%
		  %% @planned 7d
		  %% @note The texts are late.
		  Build UI :active, ui, after des1, 10d
		  section Launch
		  Freeze :vert, freeze, 2024-01-12, 0d
		  Ship :crit, milestone, ship, after ui, 0d
		""";

	private const string EnhancedGit = """
		%% @about What customers run
		gitGraph
		  %% @date 2027-02-01
		  commit id: "Release 1" tag: "v1.0"
		  %% @about New search
		  branch search
		  %% @date 2027-02-03
		  commit id: "Search index"
		  checkout main
		  branch fix-login
		  %% @date 2027-02-09
		  %% @note Reported by nine customers in one morning.
		  commit id: "Accept long names"
		  checkout main
		  %% @date 2027-02-10
		  merge fix-login id: "Fix is in" tag: "v1.0.1"
		  checkout search
		  %% @date 2027-02-11
		  cherry-pick id: "Accept long names"
		  checkout main
		  %% @date 2027-12-01
		  merge search id: "Search is in" type: HIGHLIGHT
		""";

	// The lanes of main and search go on in the second row.
	private const string EnhancedGitInRows = """
		gitGraph
		  commit id: "Release 1"
		  branch search
		  commit id: "Search index"
		  checkout main
		  commit id: "Texts"
		  branch fix-login
		  commit id: "Accept long names"
		  checkout main
		  merge fix-login id: "Fix is in" tag: "v1.0.1"
		  checkout search
		  commit id: "Search page"
		  checkout main
		  commit id: "More"
		  merge search id: "Search is in" tag: "v1.1"
		""";

	private const string EnhancedJourney = """
		journey
		    title Joining the town library
		    section Find it
		        %% @quote It is open when I finish work.
		        %% @lane Where: Phone
		        Look up the hours: 4: Dana
		    %% @note The library must see a proof of address by law.
		    section Join
		        %% @quote Two pages, for one book?
		        %% @fix Ask for the address on the second visit.
		        %% @lane Where: Front desk
		        Fill in the form: 1: Dana, Librarian
		        %% @note It is printed in two minutes.
		        Get the card: 3: Dana, Librarian
		    section Borrow
		        %% @quote I found two more on the way.
		        %% @lane Where: Second floor
		        Take a book home: 5: Dana
		""";

	/// <summary>A journey of two rows, with a section in both, one that is written twice and a task without a score.</summary>
	private const string EnhancedJourneyInRows = """
		journey
		    section Morning
		        Wake up: 2: Ada
		        Make tea: 4: Ada
		        Walk to the bus: 3: Ada, Ben
		    section Work
		        Read the post: 3: Ben
		        Write the report: 1: Ada
		        Talk it over: none: Ada, Ben
		        Eat lunch: 5: Ada, Ben
		        Send the report: 4: Ada
		    section Morning
		        Plan the next day: 3: Ada
		        Water the plants: 4: Ben
		        Lock the door: 2: Ben
		""";

	private const string EnhancedSequence = """
		sequenceDiagram
		  participant B as Browser
		  participant API
		  participant D as Orders DB
		  B->>+API: GET /orders
		  API->>API: check the token
		  Note right of API: The token lives for an hour.
		  API->>D: SELECT orders
		  D-->>API: 12 rows
		  API-->>-B: 200 OK
		""";

	private const string EnhancedEr = """
		%% @group People: CUSTOMER, CLERK
		erDiagram
		  CUSTOMER {
		    int id PK
		    string name
		  }
		  subgraph sales [Sales]
		    %% @about One purchase.
		    ORDER {
		      int id PK
		      int customer_id FK
		    }
		    LINE_ITEM {
		      int order_id PK, FK
		      int quantity
		    }
		  end
		  CUSTOMER ||--o{ ORDER : places
		  ORDER ||--|{ LINE_ITEM : holds
		  CLERK |o..o{ CLERK : trains
		""";

	private const string EnhancedXyChart = """
		%% @target 40: Enough for the winter
		xychart
		  title "Change in the wood store"
		  x-axis [Oct, Nov, Dec]
		  y-axis "Carts" -50 --> 50
		  %% @callout Nov: The saw broke
		  bar "North barn" [30, -20, 20]
		  bar "South barn" [-10, -35, 15]
		  %% @callout last
		  line "Plan" [20, 10, 30]
		""";

	private static IEnumerable<(string Name, string Source, RenderOptions Options)> All() =>
		Cases.Select(c => (c.Name, c.Source, Refusing))
			.Concat(LookCases.Select(c => (c.Name, c.Source, Refusing with { Look = c.Look })))
			.Concat(EnhancedCases.Concat(FramedCases).Select(c => (c.Name, c.Source, Refusing with { Look = "stm" })));

	private const string EndingsFlowchart = """
		flowchart LR
		  Client --> Balancer --> a1[API 1]
		  a1 --> db[(Orders DB)]
		  db --> a1
		  a1 --> Balancer
		  Balancer --> Client
		""";

	private const string HappyPath = """
		    - name: Happy path
		      as: ok
		      steps:
		        - travel: API 1 -> Orders DB "query"
		        - travel: Orders DB -> API 1 -> Balancer -> Client "200 OK"
		""";

	private const string TimesOut = """
		    - name: API 1 times out
		      as: fail
		      steps:
		        - label: API 1 hangs
		          highlight: API 1
		        - mark: { API 1: fail, Balancer -> API 1: fail }
		          badge: { at: API 1, text: timeout, as: fail }
		""";

	// The block whose first ending the SVG plays.
	private static string Endings(string first, string second) =>
		$"animation:\n  steps:\n    - label: A request reaches API 1\n      travel: Client -> Balancer -> API 1 \"GET /orders\"\n  endings:\n{first}\n{second}";

	private const string Messages = """
		animation:
		  tokens:
		    request: "GET /orders"
		  steps:
		    - label: Requests stream in
		      stream: { route: Start -> Check, rate: busy, always: true }
		    - label: One fans out
		      travel: { from: Start, to: [Check, C], token: request, each: true }
		    - label: Check rejects it
		      travel: { route: Check -> Done, token: request, becomes: rejected, as: fail }
		    - ping: { route: C -> Done, request: ask, reply: "no" }
		    - travel: { route: Start -> C, ends: lost, speed: fast }
		    - travel: { route: Start -> Check -> Done, ends: stall, as: warn }
		    - draw: C -> Done
		    - erase: Start -> C
		      stream: { route: Check -> Done, rate: trickle }
		""";

	private const string SequenceMessages = """
		animation:
		  steps:
		    - stream: { route: Client -> S, rate: steady }
		    - travel: { route: Client -> S, token: Hello, becomes: hi, as: ok }
		    - ping: { route: Client -> S, request: ping, reply: pong }
		    - travel: { from: Client, to: [S, Client], ends: lost, each: true }
		    - travel: { route: Client -> Client, ends: stall, speed: slow }
		    - draw: Client -> S
		    - erase: S -> Client
		""";

	private const string MessageTracks = """
		animation:
		  duration: 3s
		  tracks:
		    - target: e1
		      travel: { begin: 0s, dur: 2s, ease: ease-in-out, token: { text: inside, as: info }, highlight: true }
		    - target: X --> C
		      travel: { begin: 0.5s, dur: 1s, draw: true, dot: true }
		    - target: C --> D
		      travel: { begin: 1s, dur: 2s, stream: busy }
		  marks:
		    - { at: 1.5s, label: Half }
		""";

	private const string Failure = """
		animation:
		  steps:
		    - label: Check stops answering
		      hang: Check
		    - label: It times out
		      fail: Check
		    - label: Done's disk fills
		      cascade: { route: Done -> Check -> Start, reason: disk full }
		    - label: Start retries
		      retry: { route: Start -> C, times: 3, backoff: true, succeeds: true }
		    - label: C scales out and its link drops
		      scale: { C: 3 }
		      cut: C -> Done
		      ghost: [e3]
		    - label: Everything recovers
		      recover: [Check, Done, Start]
		      restore: C -> Done
		      ghost: { e3: clear }
		      scale: { C: 1 }
		""";

	private const string SequenceFailure = """
		animation:
		  steps:
		    - hang: S
		    - fail: { S: timeout }
		      ghost: [Hello]
		    - retry: { route: Client -> S, times: 2, succeeds: true }
		    - recover: S
		      ghost: { Hello: clear }
		""";

	private const string AttentionFlowchart = """
		flowchart LR
		  Client --> API --> Orders[(Orders DB)]
		  API --> Billing --> Ledger
		  Cron --> Ledger
		""";

	private const string Attention = """
		animation:
		  steps:
		    - label: The pool runs out
		      focus: [API, Orders DB]
		      callout: { at: Orders DB, text: pool exhausted after 30 s of waiting for a connection, as: fail }
		    - label: Billing and the ledger belong together
		      group: { nodes: [Billing, Ledger], label: Payments }
		      because: { route: Cron -> Orders DB, text: table locks }
		    - label: Close in
		      focus: { at: [Billing, Ledger], close: true }
		      callout: [{ at: Billing, text: charges the card }, { at: Ledger, text: writes the entry, as: ok }, { at: Billing -> Ledger, text: one transaction }]
		    - focus: all
		      travel: Client -> API
		""";

	private const string AttentionTracks = """
		animation:
		  duration: 3s
		  tracks:
		    - target: D
		      opacity:
		        - { at: 0s, value: 0 }
		        - { at: 1s, value: 1, ease: ease-in-out }
		    - target: [B, D]
		      focus:
		        - { at: 0.5s, value: close }
		        - { at: 2s, value: none }
		    - target: [A, C]
		      group:
		        - { at: 0s, value: none }
		        - { at: 1s, value: { label: Left side, as: info } }
		    - target: B -> C
		      because:
		        - { at: 0s, value: { text: shared cache, as: warn } }
		        - { at: 2.5s, value: none }
		  marks:
		    - { at: 1.5s, label: Close }
		""";

	private const string SequenceAttention = """
		animation:
		  steps:
		    - focus: { at: msg:1, close: true }
		      callout: { at: msg:1, text: the first request }
		    - group: { nodes: [Client, S], label: Both ends, as: info }
		      callout: { at: S, text: answers at once, as: ok }
		    - because: { route: S -> Client, text: it was asked }
		      focus: [Client]
		""";

	private const string States = """
		animation:
		  steps:
		    - label: The check slows down
		      count: { at: Check, from: 38, to: 1200, unit: ms, as: warn }
		      fill: { at: Done, value: 6/8 }
		    - label: It stops answering
		      mark: { Check: fail, e1: fail }
		      badge: { at: Check, text: timeout, as: fail }
		      count: { at: Check, to: 5000 }
		    - label: It recovers
		      clear: [Check, e1]
		      mark: { Check: ok, C: info, D -> Check |ok|: warn }
		      fill: { at: Done, value: 2 }
		""";

	private const string StateTracks = """
		animation:
		  duration: 2s
		  tracks:
		    - target: A
		      role:
		        - { at: 0s, value: none }
		        - { at: 0.5s, value: warn }
		        - { at: 1.5s, value: none }
		    - target: B
		      badge:
		        - { at: 0s, value: none }
		        - { at: 1s, value: { text: done, as: ok } }
		    - target: X
		      meter:
		        - { at: 0s, value: 8/8 }
		        - { at: 1s, value: 0/8, ease: linear }
		    - target: C
		      count:
		        - { at: 0s, value: 0.5 }
		        - { at: 2s, value: { value: 2.5, unit: "%" } }
		  marks:
		    - { at: 1s, label: Half }
		""";

	private const string SequenceStates = """
		animation:
		  steps:
		    - mark: { Client: info, msg:1: ok }
		      count: { at: S, to: 3, unit: requests }
		    - badge: { at: Client, text: waiting }
		      fill: { at: S, value: 3/4 }
		      mark: { S -> Client: fail }
		    - clear: Client
		""";

	/// <summary>
	/// The times a case's stylesheet output is drawn at, in milliseconds: each eighth of the cycle and the quarters of each
	/// step. The step ends are drawn through the <c>metadata</c> element's steps.
	/// </summary>
	public static IReadOnlyList<int> SampledTimes(DiagramAnimation animation)
	{
		var duration = animation.Duration.TotalMilliseconds;
		var eighths = Enumerable.Range(0, 9).Select(k => duration * k / 8);
		var quarters = animation.Steps.SelectMany(s => new[] { 0.25, 0.5, 0.75 }.Select(f => s.Begin.TotalMilliseconds + ((s.End - s.Begin).TotalMilliseconds * f)));
		return [.. eighths.Concat(quarters).Select(t => (int)Math.Round(t)).Distinct().Order()];
	}

	[VerifyTest]
	public void EveryCaseAnimates()
	{
		foreach (var (name, source, options) in All())
		{
			var rendered = Stm.Render(source, options);
			rendered.IsAnimated.Should().BeTrue(name);
			rendered.Animation!.Animation.Steps.Count.Should().BeGreaterThan(0, name);
			rendered.Svg.Should().Contain("class=\"stm-animation\"", $"{name} has no metadata element");
		}

		foreach (var (name, look, source) in LookCases)
		{
			var svg = Stm.Render(source, Refusing with { Look = look }).Svg;
			svg.Should().Contain("class=\"stm-shadow\"", $"{name} has no shadow");
			var everyShadowFirst = svg.Contains("class=\"stm-shadows\"", StringComparison.Ordinal);
			everyShadowFirst.Should().Be(name.EndsWith("every-shadow-first", StringComparison.Ordinal), $"{name} writes its shadows in the other order");
		}
	}

	/// <summary><c>mise run same-picture-animation</c> runs this with <see cref="FolderVariable"/> set. Otherwise it writes nothing.</summary>
	[VerifyTest]
	public void WritesTheAnimationsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		var files = 0;
		foreach (var (name, source, options) in All())
		{
			var rendered = Stm.Render(source, options);
			var animated = rendered.Animation!;
			var animation = animated.Animation;
			var caseFolder = Path.Combine(folder, name);
			Write(Path.Combine(caseFolder, "stylesheet.svg"), rendered.Svg);
			foreach (var ms in SampledTimes(animation))
			{
				Write(Path.Combine(caseFolder, $"time-{ms}.svg"), animated.FrameAt(TimeSpan.FromMilliseconds(ms)));
				files++;
			}

			for (var step = 0; step < animation.Steps.Count; step++)
			{
				Write(Path.Combine(caseFolder, $"step-{step}.svg"), animated.FrameAtStep(step));
				files++;
			}

			files++;
		}

		Directory.GetFiles(folder, "*.svg", SearchOption.AllDirectories).Should().HaveCount(files);
	}

	private static string Fixture(string name) =>
		File.ReadAllText(Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Tests", "Fixtures", "Animation", name));

	private static void Write(string path, string text)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllText(path, text);
	}
}
