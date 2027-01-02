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
			// Class with notes on its parts.
			"""
			%% @title A bakery's orders
			classDiagram
			  %% @note The shop's own part
			  namespace Shop {
			    %% @note Made once: A loaf is never changed.
			    %% @note Ask the baker for the recipe.
			    class Loaf {
			      %% @note In grams
			      +int weight
			      %% @note Counts the days
			      +isFresh() bool
			    }
			  }
			  %% @note One customer in nine has two open orders.
			  Customer "1" --> "0..*" Order : places
			  Order *-- Loaf
			  %% @note The same customer can recommend another.
			  Customer --> Customer : recommends
			  %% @note A box of its own
			  note for Order "Closed on Monday"
			  %% @note Nothing draws it
			  style Nowhere fill:#f00

			""",
			// Kanban with notes on its parts.
			"""
			%% @note The board is wiped on Sunday
			kanban
			  %% @note Nothing here has a baker yet
			  todo[To do]
			    %% @note Ask the mill first
			    %% @note Twelve sacks: no more
			    flour[Order flour]
			    [Clean the oven]
			    ::icon(mdi mdi-broom)
			  doing[In the oven]
			    %% @note The oven is full at six
			    rye[Rye loaf]@{ ticket: "BR-7", priority: "High" }
			  done[Sold]
			    %% @note Done twice a week
			    [Clean the oven]

			""",
			// Mindmap with notes on its parts.
			"""
			%% @note Every loaf of the shop
			mindmap
			  %% @note A loaf needs a day
			  root((Loaf))
			    %% @note Grown within ten miles
			    Flour
			      Rye
			      %% @note Milled on Tuesdays
			      [Wheat]
			    Water
			      %% @note Never above 30 degrees
			      ))Warm((
			    %% @note Fed each morning
			    %% @note Older: than the shop
			    )Starter(
			    Salt
			    :::small

			""",
			// Tree view with notes on its parts.
			"""
			%% @note The shop's own files
			treeView-beta
			title Recipes
			%% @note Every recipe of the shop
			recipes/
			    %% @note Kept cold
			    rye.md ## Three days
			    wheat.md
			    old/
			        %% @note From the last baker
			        %% @note Nobody: can read it
			        spelt.md

			""",
			// Ishikawa with notes on its parts.
			"""
			%% @note Counted in May
			ishikawa-beta
			  %% @note Five loaves of the last forty
			  Loaves too flat
			  %% @note Checked with a second scale
			  Oven
			    Door leaks
			    %% @note The thermometer is old
			    Runs cold
			  Flour
			    %% @note Since the new mill
			    %% @note Less: than twelve percent
			    Too little protein

			""",
			// Event model with notes on its parts.
			"""
			%% @note One week of orders
			eventmodeling
			    %% @note Sold only on market days
			    entity Loaf
			    entity Order
			    %% @note The customer picks the loaf
			    tf 01 ui OrderForm
			    tf 02 cmd PlaceOrder ->> 01
			    %% @note Kept for a year
			    %% @note Read: by the till
			    tf 03 evt Order ->> 02 [[order]]
			    rf 04 rmo OpenOrders
			    %% @note The fields of the form
			    data order {
			  "loaf": "rye"
			}
			    %% @note Asked at the till
			    note 02 {
			Asks the oven
			}
			    %% @note The rule of the shop
			    gwt 02
			        given evt Loaf
			        then evt Order

			""",
			// Zenuml with notes on its parts.
			"""
			%% @note One order of the morning
			zenuml
			  title The order of a loaf
			  %% @note Pays when the loaf is ready
			  @Actor Customer
			  %% @note The front room
			  group Shop {
			    %% @note Open from six
			    Till
			    Oven
			  }
			  %% @note Most orders come before eight
			  // rings the bell
			  Customer->Till.order(loaf) {
			    %% @note Skipped when one is left
			    if(none left) {
			      %% @note Forty minutes
			      %% @note Longer: on Monday
			      loaf = Oven.bake()
			    } else {
			      Till: count again
			    }
			    %% @note Still warm
			    return loaf
			  }
			  %% @note The shop closes here
			  == closed ==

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
			// Git graph with each comment, to scale and with an animation.
			"""
			---
			animation:
			  steps:
			    - play: commit:1..commit:3
			      badge: { at: Release 1, text: checked by two, as: ok }
			    - play: Fix is in..Search is in
			      count: { at: Fix is in, from: 1, to: 30, unit: users }
			      callout: { at: Fix is in, text: out in a day }
			    - travel: Accept long names -> Fix is in
			      note: { span: Accept long names..Fix is in, text: one day }
			---
			%% @subtitle The fix left from the released version.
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

			""",
			// Git graph in rows, whose lines are drawn row after row.
			"""
			---
			config:
			  gitGraph:
			    useWidth: 420
			animation: auto
			---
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

			""",
			// Git graph from top to bottom, with a mark, a badge and a count beside their commits.
			"""
			---
			animation:
			  steps:
			    - play: one..four
			      mark: { two: warn }
			      badge: { at: two, text: late, as: warn }
			    - count: { at: four, from: 1, to: 30 }
			---
			gitGraph TB:
			  commit id: "one"
			  branch side
			  commit id: "two" type: REVERSE
			  checkout main
			  commit id: "three" tag: "v1"
			  merge side id: "four"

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
			// Treemap as bars, with joined values, shares, a class and a wrapped name.
			"""
			---
			config:
			  treemap:
			    valueFormat: "$,.1f"
			---
			%% @view bars
			%% @subtitle What the library spent
			%% @source The accounts of 2027
			treemap-beta
			title Spending
			"Rooms"
			    "Rent": 1200.5
			    "Cleaning and repairs of the two reading rooms": 310:::hot
			    "Heating"
			        "Gas": 90
			        "Power": 0.2
			"Books"
			    "Novels": 90
			    "Maps": 80
			    "Comics": 70
			    "Poems": 60
			    "Plays": 50
			    "Atlases": 40
			    "Scores": 30
			    "Letters": 20
			    "Guides": 10
			    "Games": 5
			"Nothing": 0
			classDef hot fill:#f96,stroke:#333

			""",
			// Treemap as bars with an animation.
			"""
			---
			animation:
			  steps:
			    - show: [Phones, Laptops]
			    - mark: { Phones: ok }
			      badge: { at: Laptops, text: late, as: warn }
			    - count: { at: Services, from: 1, to: 9, unit: teams }
			---
			%% @view bars
			treemap-beta
			"Products"
			    "Phones": 50
			    "Laptops": 30
			"Services": 35

			""",
			// Flowchart as a matrix, with bands in bands, a cycle, labels, hollow cells and wrapped names.
			"""
			%% @view matrix
			%% @subtitle What the shop's parts ask of each other
			%% @source The code of 2027
			flowchart LR
			  subgraph front [What a visitor sees first]
			    web[The page that lists every room with its free days] -->|free days| rooms
			    subgraph desk [Desk]
			      staff --> web
			      staff --- rooms(Rooms)
			    end
			  end
			  subgraph back [Back]
			    mail --> queue --> store
			    store -->|asks again| mail
			    jobs <--> jobs
			  end
			  rooms --> mail
			  web & staff & rooms & mail & queue & store & jobs --> common
			  audit --> back
			  audit ~~~ jobs
			  common --o x1 --> x2 --> x3 --> x1
			  classDef hot fill:#f96,stroke:#333
			  class web hot

			""",
			// Flowchart as a matrix with an animation.
			"""
			---
			animation:
			  steps:
			    - travel: web -> orders
			      mark: { orders: ok }
			    - badge: { at: orders, text: late, as: warn }
			      fill: { at: orders, value: 6/8 }
			    - flow: mail -> orders
			---
			%% @view matrix
			flowchart LR
			  web --> orders --> mail --> orders
			  web -->|returns| orders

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
