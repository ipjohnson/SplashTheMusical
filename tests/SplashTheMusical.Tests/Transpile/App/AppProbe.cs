namespace SplashTheMusical.Tests.Transpile.App;

/// <summary>
/// Renders a diagram of each type through <see cref="Mermaid.Default"/> and gives each SVG as a line of text, so that
/// InauguralSwim's TypeScript and Dart of the core project can be held to .NET's lines. The probe calls only the public
/// API and keeps to InauguralSwim's subset: no LINQ, no file and no console. No diagram reads the clock: the gantt chart
/// turns its today marker off.
/// </summary>
internal static class AppProbe
{
	/// <summary>The SVG of each of <see cref="Sources"/>, in their order, with each line feed written as <c>\n</c>.</summary>
	public static List<string> Lines()
	{
		var lines = new List<string>();
		foreach (var source in Sources())
		{
			lines.Add(Mermaid.Default.RenderSvg(source).Replace("\n", "\\n"));
		}

		return lines;
	}

	/// <summary>The sources of the diagrams, one or more of each type the probe renders.</summary>
	public static List<string> Sources()
	{
		return
		[
			// Flowchart.
			"""
			flowchart TD
			  A[Start] --> B{Is it?}
			  B -->|Yes| C[OK]
			  B -->|No| D[End]
			  C --> D

			""",
			// Sequence.
			"""
			sequenceDiagram
			  Alice->>Bob: Hello Bob
			  Bob-->>Alice: Hi Alice
			  Note right of Bob: Thinking

			""",
			// Pie.
			"""
			pie title Pets
			  "Dogs" : 386
			  "Cats" : 85
			  "Rats" : 15

			""",
			// Class.
			"""
			classDiagram
			  class Animal {
			    +String name
			    +eat() void
			  }
			  class Dog
			  Animal <|-- Dog

			""",
			// State.
			"""
			stateDiagram-v2
			  [*] --> Idle
			  Idle --> Running : start
			  Running --> Idle : stop
			  Running --> [*]

			""",
			// Gantt.
			"""
			gantt
			  title Plan
			  dateFormat YYYY-MM-DD
			  todayMarker off
			  section One
			  Task A :a1, 2024-01-01, 10d
			  Task B :after a1, 5d

			""",
			// Er.
			"""
			erDiagram
			  CUSTOMER ||--o{ ORDER : places
			  ORDER ||--|{ LINE_ITEM : contains
			  CUSTOMER {
			    string name
			    int id PK
			  }

			""",
			// Journey.
			"""
			journey
			  title My day
			  section Work
			    Make tea: 5: Me
			    Do work: 1: Me, Cat
			  section Home
			    Sit down: 5: Me

			""",
			// Journey with each comment, in rows and with an animation.
			"""
			---
			animation:
			  steps:
			    - show: [task:1..task:6]
			    - show: [task:7..task:12]
			      callout: { at: task:2, text: the slow part }
			    - mark: { task:2: fail }
			      badge: { at: task:4, text: late, as: warn }
			      group: { nodes: [task:3, task:4], label: At the desk, as: info }
			---
			%% @subtitle The form nearly loses the reader.
			journey
			  title Joining the library
			  %% @note Forms: The library must see a proof of address.
			  section Join
			    %% @quote It is open when I finish work.
			    %% @lane Where: Phone
			    Look up the hours: 4: Dana
			    %% @quote Two pages, for one book?
			    %% @fix Ask for the address on the second visit.
			    Fill in the form: 1: Dana, Librarian
			    Get the card: 3.5: Dana, Librarian
			    Take a book home: 5: Dana
			  section Read
			    Read on the bus: 4: Dana
			    Lose the page: none: Dana
			    Find it again: 3: Dana
			    Finish the book: 5: Dana
			  section Join
			    Ask for another: 2: Librarian
			    Wait a week: 2: Dana
			    Pick it up: 4: Dana
			    Bring both back: 3: Dana

			""",
			// Git.
			"""
			gitGraph
			  commit
			  branch develop
			  checkout develop
			  commit
			  checkout main
			  merge develop
			  commit

			""",
			// Mindmap.
			"""
			mindmap
			  root((mindmap))
			    Origins
			      Long history
			    Tools
			      Pen and paper

			""",
			// Timeline.
			"""
			timeline
			  title History
			  2002 : LinkedIn
			  2004 : Facebook : Google
			  2005 : YouTube

			""",
			// Quadrant.
			"""
			quadrantChart
			  title Reach
			  x-axis Low --> High
			  y-axis Low --> High
			  quadrant-1 Expand
			  quadrant-2 Promote
			  quadrant-3 Re-evaluate
			  quadrant-4 Improve
			  A: [0.3, 0.6]
			  B: [0.45, 0.23]

			""",
			// Requirement.
			"""
			requirementDiagram
			  requirement test_req {
			    id: 1
			    text: the test text.
			    risk: high
			    verifymethod: test
			  }
			  element test_entity {
			    type: simulation
			  }
			  test_entity - satisfies -> test_req

			""",
			// Sankey.
			"""
			sankey-beta
			  A,B,10
			  A,C,5
			  B,D,8
			  C,D,4

			""",
			// Xychart.
			"""
			xychart-beta
			  title "Sales"
			  x-axis [jan, feb, mar]
			  y-axis "Revenue" 0 --> 100
			  bar [50, 60, 75]
			  line [50, 60, 75]

			""",
			// Block.
			"""
			block-beta
			  columns 3
			  a b c
			  d e f

			""",
			// Packet.
			"""
			packet-beta
			  0-15: "Source Port"
			  16-31: "Destination Port"
			  32-63: "Sequence Number"

			""",
			// Kanban.
			"""
			kanban
			  Todo
			    [Create Documentation]
			  Doing
			    [Write tests]

			""",
			// Architecture.
			"""
			architecture-beta
			  group api(cloud)[API]
			  service db(database)[Database] in api
			  service server(server)[Server] in api
			  db:L -- R:server

			""",
			// Radar.
			"""
			radar-beta
			  title Grades
			  axis m["Math"], s["Science"], e["English"]
			  curve a["Alice"]{85, 90, 80}
			  max 100
			  min 0

			""",
			// Treemap.
			"""
			treemap-beta
			"Products"
			    "Phones": 50
			    "Laptops": 30

			""",
			// C4.
			"""
			C4Context
			  title System Context
			  Person(customer, "Customer", "A customer")
			  System(system, "System", "The system")
			  Rel(customer, system, "Uses")

			""",
			// Info.
			"""
			info

			""",
			// Zenuml.
			"""
			zenuml
			  Alice->Bob: Hello
			  Bob->Alice: Hi

			""",
			// State with a composite state.
			"""
			stateDiagram-v2
			  state Active {
			    [*] --> Idle
			    Idle --> Busy : work
			  }
			  [*] --> Active
			  Active --> [*]

			""",
			// Flowchart with subgraphs, shapes and a class.
			"""
			flowchart LR
			  subgraph one [One]
			    a1(Round) --> a2([Stadium])
			  end
			  subgraph two [Two]
			    b1[[Sub]] -.-> b2[(DB)]
			  end
			  a2 ==> b1
			  classDef hot fill:#f96,stroke:#333
			  class a1 hot

			""",
			// Sequence with blocks, activations and numbers.
			"""
			sequenceDiagram
			  autonumber
			  participant A as Alice
			  actor B as Bob
			  A->>+B: Request
			  loop Every minute
			    B-->>A: Tick
			  end
			  alt ok
			    B-->>-A: Done
			  else failed
			    B--xA: Error
			  end

			""",
			// Data document drawn as an outline, with an anchor, an alias, a cut list and open rows.
			"""
			---
			config:
			  data:
			    open: [orders, "base", web]
			---
			yaml
			base: &base { replicas: 3, image: "shop:1.4" }
			web: *base
			orders: [1041, 1042, 1043, 1044, 1045, 1046, 1047, 1048, 1049]
			about: A shop's orders, with a text that is longer than the sixty characters a row shows.

			""",
			// Xychart with the comments of STM's own drawing, values on both sides of zero and an animation.
			"""
			---
			config:
			  xyChart:
			    showDataLabel: true
			animation:
			  steps:
			    - set: { bar: bar:2, value: 35 }
			      mark: { bar:1: ok }
			    - highlight: Plan
			      callout: { at: bar:5, text: The road was shut }
			---
			%% @subtitle Both barns were full before the snow.
			%% @target 40: Enough for the winter
			%% @event Nov: The road is shut
			xychart
			  title "Change in the wood store"
			  x-axis [Oct, Nov, Dec]
			  y-axis "Carts" -50 --> 50
			  %% @callout Dec: The saw was mended
			  bar "North barn" [10, -20, 30]
			  %% @note The south barn has a new roof.
			  bar "South barn" [-10, -35, 15.5]
			  %% @callout last
			  line "Plan" [5, 10, 20]

			""",
			// Horizontal xychart with long names.
			"""
			%% @target 400: Enough to keep the desk open
			xychart horizontal
			  title "Books lent by each branch"
			  x-axis ["Market Square", Harbour, "Mill Lane, upper floor"]
			  y-axis "Books"
			  %% @callout max: It lends to two schools
			  bar [610, 720, 180]
			  line "Last year" [500 "Flood", 650, 210]

			""",
		];
	}
}
