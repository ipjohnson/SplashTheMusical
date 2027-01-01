using System.Reflection;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using SplashTheMusical.Parsing;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class SourceClassifierTests
{
	/// <summary>A flowchart with shapes, arrows, edge text, a pipe label, a class, an edge id, a shape block and each statement with a reader of its own.</summary>
	internal const string Flowchart = """
		flowchart LR
		  A[Start] --> B{Is it?}
		  B -->|Yes| C(("Done"))
		  B -. maybe .-> D>Flag]:::warn
		  C e1@==> E@{ shape: rect, label: "End", w: 60 }
		  %% a comment
		  subgraph one [Group]
		    direction TB
		    D & E --- F
		  end
		  classDef warn fill:#f96,stroke-width:2px
		  style F color:red
		  linkStyle 0 stroke:#333
		  click A href "https://example.com" _blank
		""";

	/// <summary>A mockup with flow collections, a style block, selectors, attributes, runs of text and a component.</summary>
	internal const string Mockup = """
		mockup
		canvas: { width: 480 }
		states: [Empty, List]
		style: |
		  .card { padding: 8px; color: var(--muted) }
		  button.primary > span:first-child { gap: 1.5rem !important }
		body:
		  - div#main.card: Draft the plan   # a note
		  - input: { placeholder: Search }
		  - p:
		      - Hello
		      - strong: "bold: yes"
		components:
		  PlanCard:
		    props:
		      title:
		    body:
		      - .card: $title
		""";

	/// <summary>A flowchart after front matter with an animation: block, whose keys the block reads are keywords, a directive and a comment.</summary>
	internal const string FrontMatter = """
		---
		title: Request flow
		config:
		  theme: dark
		animation:
		  autoplay: true
		  steps:
		    - label: The client asks
		      show: [A, e1]  # first
		---
		%%{init: {"flowchart": {"curve": "basis"}}}%%
		%% before the type
		flowchart LR
		  A --> B
		""";

	/// <summary>A type without a table of its own.</summary>
	internal const string Fallback = """
		sketch title Pets
		  "Dogs" : 386
		  %% the rest
		  "Cats" : 85.5
		""";

	/// <summary>Each span as its start, its length, its kind's name and its text, with a line break written <c>\n</c>.</summary>
	internal static List<string> Spans(string source)
	{
		var lines = new List<string>();
		foreach (var span in SourceClassifier.Classify(source))
		{
			lines.Add($"{span.Start} {span.Length} {SourceClassifier.KindName(span.Kind)} {source.Substring(span.Start, span.Length).Replace("\n", "\\n")}");
		}

		return lines;
	}

	[VerifyTest]
	public void AFlowchartGivesItsStatementsShapesArrowsAndLabels()
	{
		LineAssert.Equal(Spans(Flowchart),
		[
			"0 9 diagram-type flowchart",
			"10 2 keyword LR",
			"15 1 id A",
			"16 1 punctuation [",
			"17 5 text Start",
			"22 1 punctuation ]",
			"24 3 operator -->",
			"28 1 id B",
			"29 1 punctuation {",
			"30 6 text Is it?",
			"36 1 punctuation }",
			"40 1 id B",
			"42 3 operator -->",
			"45 1 punctuation |",
			"46 3 text Yes",
			"49 1 punctuation |",
			"51 1 id C",
			"52 2 punctuation ((",
			"54 6 string \"Done\"",
			"60 2 punctuation ))",
			"65 1 id B",
			"67 2 operator -.",
			"70 5 text maybe",
			"76 3 operator .->",
			"80 1 id D",
			"81 1 punctuation >",
			"82 4 text Flag",
			"86 1 punctuation ]",
			"87 3 operator :::",
			"90 4 class-name warn",
			"97 1 id C",
			"99 2 id e1",
			"101 1 operator @",
			"102 3 operator ==>",
			"106 1 id E",
			"107 2 operator @{",
			"110 5 property shape",
			"115 1 punctuation :",
			"117 4 text rect",
			"121 1 punctuation ,",
			"123 5 property label",
			"128 1 punctuation :",
			"130 5 string \"End\"",
			"135 1 punctuation ,",
			"137 1 property w",
			"138 1 punctuation :",
			"140 2 number 60",
			"143 1 punctuation }",
			"147 12 comment %% a comment",
			"162 8 keyword subgraph",
			"171 3 id one",
			"175 1 punctuation [",
			"176 5 text Group",
			"181 1 punctuation ]",
			"187 9 keyword direction",
			"197 2 keyword TB",
			"204 1 id D",
			"206 1 operator &",
			"208 1 id E",
			"210 3 operator ---",
			"214 1 id F",
			"218 3 keyword end",
			"224 8 keyword classDef",
			"233 4 class-name warn",
			"238 4 property fill",
			"242 1 punctuation :",
			"243 4 text #f96",
			"247 1 punctuation ,",
			"248 12 property stroke-width",
			"260 1 punctuation :",
			"261 3 number 2px",
			"267 5 keyword style",
			"273 1 id F",
			"275 5 property color",
			"280 1 punctuation :",
			"281 3 text red",
			"287 9 keyword linkStyle",
			"297 1 number 0",
			"299 6 property stroke",
			"305 1 punctuation :",
			"306 4 text #333",
			"313 5 keyword click",
			"319 1 id A",
			"321 4 keyword href",
			"326 21 string \"https://example.com\"",
			"348 6 keyword _blank",
		]);
	}

	[VerifyTest]
	public void AMockupGivesItsKeysSelectorsValuesAndCss()
	{
		LineAssert.Equal(Spans(Mockup),
		[
			"0 6 diagram-type mockup",
			"7 6 keyword canvas",
			"13 1 punctuation :",
			"15 1 punctuation {",
			"17 5 property width",
			"22 1 punctuation :",
			"24 3 number 480",
			"28 1 punctuation }",
			"30 6 keyword states",
			"36 1 punctuation :",
			"38 1 punctuation [",
			"39 5 text Empty",
			"44 1 punctuation ,",
			"46 4 text List",
			"50 1 punctuation ]",
			"52 5 keyword style",
			"57 1 punctuation :",
			"59 1 punctuation |",
			"63 5 class-name .card",
			"69 1 punctuation {",
			"71 7 property padding",
			"78 1 punctuation :",
			"80 3 number 8px",
			"83 1 punctuation ;",
			"85 5 property color",
			"90 1 punctuation :",
			"92 3 text var",
			"95 1 punctuation (",
			"96 7 text --muted",
			"103 1 punctuation )",
			"105 1 punctuation }",
			"109 6 keyword button",
			"115 8 class-name .primary",
			"124 1 operator >",
			"126 4 keyword span",
			"130 12 keyword :first-child",
			"143 1 punctuation {",
			"145 3 property gap",
			"148 1 punctuation :",
			"150 6 number 1.5rem",
			"157 10 keyword !important",
			"168 1 punctuation }",
			"170 4 keyword body",
			"174 1 punctuation :",
			"178 1 punctuation -",
			"180 3 keyword div",
			"183 5 id #main",
			"188 5 class-name .card",
			"193 1 punctuation :",
			"195 14 text Draft the plan",
			"212 8 comment # a note",
			"223 1 punctuation -",
			"225 5 keyword input",
			"230 1 punctuation :",
			"232 1 punctuation {",
			"234 11 property placeholder",
			"245 1 punctuation :",
			"247 6 text Search",
			"254 1 punctuation }",
			"258 1 punctuation -",
			"260 1 keyword p",
			"261 1 punctuation :",
			"269 1 punctuation -",
			"271 5 text Hello",
			"283 1 punctuation -",
			"285 6 keyword strong",
			"291 1 punctuation :",
			"293 11 string \"bold: yes\"",
			"305 10 keyword components",
			"315 1 punctuation :",
			"319 8 keyword PlanCard",
			"327 1 punctuation :",
			"333 5 property props",
			"338 1 punctuation :",
			"346 5 property title",
			"351 1 punctuation :",
			"357 4 property body",
			"361 1 punctuation :",
			"369 1 punctuation -",
			"371 5 class-name .card",
			"376 1 punctuation :",
			"378 6 text $title",
		]);
	}

	[VerifyTest]
	public void FrontMatterADirectiveAndACommentComeBeforeTheTypeLine()
	{
		LineAssert.Equal(Spans(FrontMatter),
		[
			"0 3 punctuation ---",
			"4 5 front-matter-key title",
			"9 1 punctuation :",
			"11 12 front-matter-value Request flow",
			"24 6 front-matter-key config",
			"30 1 punctuation :",
			"34 5 front-matter-key theme",
			"39 1 punctuation :",
			"41 4 front-matter-value dark",
			"46 9 front-matter-key animation",
			"55 1 punctuation :",
			"59 8 front-matter-key autoplay",
			"67 1 punctuation :",
			"69 4 front-matter-value true",
			"76 5 keyword steps",
			"81 1 punctuation :",
			"87 1 punctuation -",
			"89 5 keyword label",
			"94 1 punctuation :",
			"96 15 front-matter-value The client asks",
			"118 4 keyword show",
			"122 1 punctuation :",
			"124 1 punctuation [",
			"125 1 front-matter-value A",
			"126 1 punctuation ,",
			"128 2 front-matter-value e1",
			"130 1 punctuation ]",
			"133 7 comment # first",
			"141 3 punctuation ---",
			"145 45 directive %%{init: {\"flowchart\": {\"curve\": \"basis\"}}}%%",
			"191 18 comment %% before the type",
			"210 9 diagram-type flowchart",
			"220 2 keyword LR",
			"225 1 id A",
			"227 3 operator -->",
			"231 1 id B",
		]);
	}

	[VerifyTest]
	public void ATypeWithoutATableGivesItsStringsNumbersAndComments()
	{
		LineAssert.Equal(Spans(Fallback),
		[
			"0 6 diagram-type sketch",
			"20 6 string \"Dogs\"",
			"29 3 number 386",
			"35 11 comment %% the rest",
			"49 6 string \"Cats\"",
			"58 4 number 85.5",
		]);
	}

	/// <summary>A short source of each diagram type besides the flowchart and the mockup, by the name of its table's lexer.</summary>
	internal static readonly Dictionary<string, string> TypeSources = new()
	{
		["sequence"] = "sequenceDiagram\n  participant A as Alice\n  A->>+B: Hello there\n  loop Every minute\n    B--xA: Bye\n  end\n  Note right of A: Done",
		["class"] = "classDiagram\n  class Animal {\n    +int age\n  }\n  Animal <|-- Duck : extends\n  Duck : +swim()\n  class Duck:::warm",
		["state"] = "stateDiagram-v2\n  [*] --> Still\n  Still --> Moving : push\n  state Moving {\n    direction LR\n  }\n  Moving --> [*] # done",
		["er"] = "erDiagram\n  CUSTOMER ||--o{ ORDER : places\n  ORDER {\n    string id PK \"the key\"\n  }",
		["requirement"] = "requirementDiagram\n  requirement test_req {\n    id: 1\n    text: \"the text\"\n    risk: high\n  }\n  test_req - satisfies -> test_entity",
		["c4"] = "C4Context\n  title System Context\n  Person(customer, \"Customer\", \"A user\")\n  Rel(customer, bank, \"Uses\")",
		["block"] = "block-beta\n  columns 3\n  a[\"A\"] b:2\n  a --> b",
		["architecture"] = "architecture-beta\n  group api(cloud)[API]\n  service db(database)[Database] in api\n  db:R -- L:server",
		["agentflow"] = "agentflow-beta LR\n  A[Plan] --> B(Act)\n  flow Loop\n    B --> A\n  end",
		["zenuml"] = "zenuml\n  title Orders\n  // a comment\n  A.method() {\n    if (x == 1) { return true }\n  }",
		["usecase"] = "usecase-beta\n  actor User\n  User --> (Login)\n  (Login) ..> (Auth): include",
		["gantt"] = "gantt\n  title Plan\n  dateFormat YYYY-MM-DD\n  section Build\n  Design : done, d1, 2024-01-01, 3d\n  Code : active, after d1, 5d",
		["git"] = "gitGraph\n  commit id: \"one\" tag: \"v1\"\n  branch dev\n  checkout dev\n  commit type: HIGHLIGHT\n  checkout main\n  merge dev",
		["journey"] = "journey\n  title My day\n  section Work\n    Make tea: 5: Me, Cat # tea",
		["timeline"] = "timeline\n  title History\n  2002 : LinkedIn\n  2004 : Facebook : Google",
		["mindmap"] = "mindmap\n  root((Root))\n    A[Square]\n      ::icon(fa fa-book)\n    B:::urgent",
		["kanban"] = "kanban\n  Todo\n    task1[Write docs]@{ ticket: 42, priority: \"High\" }",
		["treeView"] = "treeView-beta\n  title Files\n  src\n    main.rs ## entry :::code",
		["info"] = "info showInfo",
		["pie"] = "pie showData title Pets\n  \"Dogs\" : 386\n  %% the rest\n  \"Cats\" : 85.5",
		["packet"] = "packet-beta\n  title TCP\n  0-15: \"Source Port\"\n  +8: \"Flags\"",
		["quadrant"] = "quadrantChart\n  title Reach\n  x-axis Low --> High\n  quadrant-1 Expand\n  Campaign A: [0.3, 0.6] radius: 10",
		["xychart"] = "xychart-beta horizontal\n  title \"Sales\"\n  x-axis [jan, feb]\n  y-axis \"Revenue\" 0 --> 100\n  bar [5, 7.5]",
		["radar"] = "radar-beta\n  axis A, B\n  curve c1{1, 2}\n  max 10\n  graticule polygon",
		["sankey"] = "sankey-beta\n  Farm,\"Waste, wet\",12.5\n  Farm,Bio,7",
		["treemap"] = "treemap-beta\n  \"Root\"\n    \"Leaf\": 10:::hot\n  classDef hot fill:#f00",
		["venn"] = "venn-beta\n  title Sets\n  set A: 10\n  union A, B: 4\n  style A fill: red",
		["ishikawa"] = "ishikawa\n  Late delivery\n    Process\n      Slow review",
		["cynefin"] = "cynefin-beta\n  title Domains\n  complex \"Probe\"\n  complex --> clear : \"learn\"",
		["wardley"] = "wardley-beta\n  title Tea\n  anchor Business [0.95, 0.63]\n  component Cup [0.73, 0.78] label [-10, 5]\n  Business -> Cup\n  evolve Cup 0.8",
		["railroad"] = "railroad-beta\n  title Number\n  digit = choice(\"0\", '1') ;\n  /* digits */",
		["railroadEbnf"] = "railroad-ebnf-beta\n  digit ::= \"0\" | \"1\" ; (* a digit *)\n  number = digit, { digit } ;",
		["railroadAbnf"] = "railroad-abnf-beta\n  rule = \"a\" / 2*3 other ; a comment",
		["railroadPeg"] = "railroad-peg-beta\n  Sum <- Term ('+' Term)* # sums",
		["eventmodeling"] = "eventmodeling\n  tf 01 cmd Order ->> evt Placed\n  // a comment\n  data Order { \"id\": 1 }",
		["swimlane"] = "swimlane-beta LR\n  subgraph Lane\n    A --> B\n  end",
		["jsonSchema"] = "jsonschema\ntitle: Shelf # the top\nrequired: [books]\nproperties:\n  books: { type: array, maxItems: 40 }\n  code:\n    description: |\n      On the side\n    pattern: \"^[A-Z]: [0-9]+$\"\n  style:\n    - enum",
		["avro"] = "avro\n{\n  \"type\": \"record\",\n  \"fields\": [{\"name\": \"count\", \"default\": 0}]\n}",
		["graphql"] = "graphql\n\"\"\"\nA shop, with \"quotes\"\ntype\n\"\"\"\ntype Query @a {\n  order(id: ID! = 1): [Order] # one\n}\nunion U = A | \"\"",
		["protobuf"] = "protobuf\nsyntax = \"proto3\"; // The newest\n/* An\n order */\nmessage Order {\n  map<string, a.B> by = 1000 [x = 'a'];\n}",
		["sql"] = "sql\n-- The shop\nCreate TABLE `order` (\n  id INT NOT NULL, /* two\nlines */\n  \"to\" numeric(10,2) DEFAULT -1.5 COMMENT 'it''s',\n  x int REFERENCES s.a\n);",
		["xsd"] = "xsd\n<?xml version=\"1.0\"?>\n<!-- The\n shop -->\n<xs:schema xmlns:xs=\"urn:x\">\n  <xs:element name='order' type=\"Order\"/>\n</xs:schema>",
		["wsdl"] = "wsdl\n<!-- The\n shop -->\n<wsdl:definitions xmlns:wsdl=\"urn:x\">\n  <wsdl:part name='body' element=\"Order\"/>\n</wsdl:definitions>",
		["json"] = "json\n{\n  \"name\": \"Oak: 2\",\n  \"count\" : -3.5,\n  \"open\":true,\n  \"tags\": [\"a\", null]\n}",
		["jsonSchemaJson"] = "{\n  \"$schema\": \"https://json-schema.org/draft/2020-12/schema\",\n  \"properties\": {\n    \"age\": { \"type\": \"integer\", \"minimum\": 18 }\n  }\n}",
		["openapi"] = "# The shop\nopenapi: 3.1.0\ninfo:\n  title: Shop\npaths:\n  /orders/{id}:\n    get: {}",
	};

	/// <summary>The spans of each source of <see cref="TypeSources"/>, as <see cref="Spans"/> writes them.</summary>
	private static readonly Dictionary<string, string[]> TypeSpans = new()
	{
		["sequence"] =
		[
			"0 15 diagram-type sequenceDiagram",
			"18 11 keyword participant",
			"30 1 id A",
			"32 2 keyword as",
			"35 5 id Alice",
			"43 1 id A",
			"44 3 operator ->>",
			"47 1 operator +",
			"48 1 id B",
			"49 1 punctuation :",
			"51 11 text Hello there",
			"65 4 keyword loop",
			"70 12 text Every minute",
			"87 1 id B",
			"88 3 operator --x",
			"91 1 id A",
			"92 1 punctuation :",
			"94 3 text Bye",
			"100 3 keyword end",
			"106 4 keyword Note",
			"111 5 keyword right",
			"117 2 keyword of",
			"120 1 id A",
			"121 1 punctuation :",
			"123 4 text Done",
		],
		["class"] =
		[
			"0 12 diagram-type classDiagram",
			"15 5 keyword class",
			"21 6 id Animal",
			"28 1 punctuation {",
			"34 1 punctuation +",
			"35 3 id int",
			"39 3 id age",
			"45 1 punctuation }",
			"49 6 id Animal",
			"56 4 operator <|--",
			"61 4 id Duck",
			"66 1 punctuation :",
			"68 7 text extends",
			"78 4 id Duck",
			"83 1 punctuation :",
			"85 7 text +swim()",
			"95 5 keyword class",
			"101 4 id Duck",
			"105 3 operator :::",
			"108 4 id warm",
		],
		["state"] =
		[
			"0 15 diagram-type stateDiagram-v2",
			"18 3 operator [*]",
			"22 3 operator -->",
			"26 5 id Still",
			"34 5 id Still",
			"40 3 operator -->",
			"44 6 id Moving",
			"51 1 punctuation :",
			"53 4 text push",
			"60 5 keyword state",
			"66 6 id Moving",
			"73 1 punctuation {",
			"79 9 keyword direction",
			"89 2 keyword LR",
			"94 1 punctuation }",
			"98 6 id Moving",
			"105 3 operator -->",
			"109 3 operator [*]",
			"113 6 comment # done",
		],
		["er"] =
		[
			"0 9 diagram-type erDiagram",
			"12 8 id CUSTOMER",
			"21 2 operator ||",
			"23 2 operator --",
			"25 2 operator o{",
			"28 5 id ORDER",
			"34 1 punctuation :",
			"36 6 text places",
			"45 5 id ORDER",
			"51 1 punctuation {",
			"57 6 id string",
			"64 2 id id",
			"67 2 keyword PK",
			"70 9 string \"the key\"",
			"82 1 punctuation }",
		],
		["requirement"] =
		[
			"0 18 diagram-type requirementDiagram",
			"21 11 keyword requirement",
			"33 8 id test_req",
			"42 1 punctuation {",
			"48 2 keyword id",
			"50 1 punctuation :",
			"52 1 number 1",
			"58 4 keyword text",
			"62 1 punctuation :",
			"64 10 string \"the text\"",
			"79 4 keyword risk",
			"83 1 punctuation :",
			"85 4 keyword high",
			"92 1 punctuation }",
			"96 8 id test_req",
			"105 1 operator -",
			"107 9 keyword satisfies",
			"117 2 operator ->",
			"120 11 id test_entity",
		],
		["c4"] =
		[
			"0 9 diagram-type C4Context",
			"12 5 keyword title",
			"18 14 text System Context",
			"35 6 keyword Person",
			"41 1 punctuation (",
			"42 8 id customer",
			"50 1 punctuation ,",
			"52 10 string \"Customer\"",
			"62 1 punctuation ,",
			"64 8 string \"A user\"",
			"72 1 punctuation )",
			"76 3 keyword Rel",
			"79 1 punctuation (",
			"80 8 id customer",
			"88 1 punctuation ,",
			"90 4 id bank",
			"94 1 punctuation ,",
			"96 6 string \"Uses\"",
			"102 1 punctuation )",
		],
		["block"] =
		[
			"0 10 diagram-type block-beta",
			"13 7 keyword columns",
			"21 1 number 3",
			"25 1 id a",
			"26 1 punctuation [",
			"27 3 string \"A\"",
			"30 1 punctuation ]",
			"32 1 id b",
			"34 1 number 2",
			"38 1 id a",
			"40 3 operator -->",
			"44 1 id b",
		],
		["architecture"] =
		[
			"0 17 diagram-type architecture-beta",
			"20 5 keyword group",
			"26 3 id api",
			"29 1 punctuation (",
			"30 5 id cloud",
			"35 1 punctuation )",
			"36 1 punctuation [",
			"37 3 id API",
			"40 1 punctuation ]",
			"44 7 keyword service",
			"52 2 id db",
			"54 1 punctuation (",
			"55 8 id database",
			"63 1 punctuation )",
			"64 1 punctuation [",
			"65 8 id Database",
			"73 1 punctuation ]",
			"75 2 keyword in",
			"78 3 id api",
			"84 2 id db",
			"86 1 punctuation :",
			"87 1 keyword R",
			"89 2 operator --",
			"92 1 keyword L",
			"93 1 punctuation :",
			"94 6 id server",
		],
		["agentflow"] =
		[
			"0 14 diagram-type agentflow-beta",
			"15 2 keyword LR",
			"20 1 id A",
			"21 1 punctuation [",
			"22 4 text Plan",
			"26 1 punctuation ]",
			"28 3 operator -->",
			"32 1 id B",
			"33 1 punctuation (",
			"34 3 text Act",
			"37 1 punctuation )",
			"41 4 keyword flow",
			"46 4 id Loop",
			"55 1 id B",
			"57 3 operator -->",
			"61 1 id A",
			"65 3 keyword end",
		],
		["zenuml"] =
		[
			"0 6 diagram-type zenuml",
			"9 5 keyword title",
			"15 6 text Orders",
			"24 12 comment // a comment",
			"39 1 id A",
			"40 1 punctuation .",
			"41 6 id method",
			"47 1 punctuation (",
			"48 1 punctuation )",
			"50 1 punctuation {",
			"56 2 keyword if",
			"59 1 punctuation (",
			"60 1 id x",
			"62 2 operator ==",
			"65 1 number 1",
			"66 1 punctuation )",
			"68 1 punctuation {",
			"70 6 keyword return",
			"77 4 keyword true",
			"82 1 punctuation }",
			"86 1 punctuation }",
		],
		["usecase"] =
		[
			"0 12 diagram-type usecase-beta",
			"15 5 keyword actor",
			"21 4 id User",
			"28 4 id User",
			"33 3 operator -->",
			"37 1 punctuation (",
			"38 5 id Login",
			"43 1 punctuation )",
			"47 1 punctuation (",
			"48 5 id Login",
			"53 1 punctuation )",
			"55 3 operator ..>",
			"59 1 punctuation (",
			"60 4 id Auth",
			"64 1 punctuation )",
			"65 1 punctuation :",
			"67 7 keyword include",
		],
		["gantt"] =
		[
			"0 5 diagram-type gantt",
			"8 5 keyword title",
			"14 4 text Plan",
			"21 10 keyword dateFormat",
			"32 10 text YYYY-MM-DD",
			"45 7 keyword section",
			"53 5 text Build",
			"68 1 punctuation :",
			"70 4 keyword done",
			"74 1 punctuation ,",
			"78 1 punctuation ,",
			"80 4 number 2024",
			"85 2 number 01",
			"88 2 number 01",
			"90 1 punctuation ,",
			"102 1 punctuation :",
			"104 6 keyword active",
			"110 1 punctuation ,",
			"112 5 keyword after",
			"120 1 punctuation ,",
		],
		["git"] =
		[
			"0 8 diagram-type gitGraph",
			"11 6 keyword commit",
			"18 2 keyword id",
			"20 1 punctuation :",
			"22 5 string \"one\"",
			"28 3 keyword tag",
			"31 1 punctuation :",
			"33 4 string \"v1\"",
			"40 6 keyword branch",
			"47 3 id dev",
			"53 8 keyword checkout",
			"62 3 id dev",
			"68 6 keyword commit",
			"75 4 keyword type",
			"79 1 punctuation :",
			"81 9 keyword HIGHLIGHT",
			"93 8 keyword checkout",
			"102 4 id main",
			"109 5 keyword merge",
			"115 3 id dev",
		],
		["journey"] =
		[
			"0 7 diagram-type journey",
			"10 5 keyword title",
			"16 6 text My day",
			"25 7 keyword section",
			"33 4 text Work",
			"50 1 punctuation :",
			"52 1 number 5",
			"53 1 punctuation :",
			"57 1 punctuation ,",
			"63 5 comment # tea",
		],
		["timeline"] =
		[
			"0 8 diagram-type timeline",
			"11 5 keyword title",
			"17 7 text History",
			"27 4 number 2002",
			"32 1 punctuation :",
			"34 8 text LinkedIn",
			"45 4 number 2004",
			"50 1 punctuation :",
			"52 17 text Facebook : Google",
		],
		["mindmap"] =
		[
			"0 7 diagram-type mindmap",
			"14 1 punctuation (",
			"15 1 punctuation (",
			"20 1 punctuation )",
			"21 1 punctuation )",
			"28 1 punctuation [",
			"35 1 punctuation ]",
			"43 6 operator ::icon",
			"49 1 punctuation (",
			"60 1 punctuation )",
			"67 3 operator :::",
		],
		["kanban"] =
		[
			"0 6 diagram-type kanban",
			"23 1 punctuation [",
			"34 1 punctuation ]",
			"35 2 operator @{",
			"38 6 keyword ticket",
			"44 1 punctuation :",
			"46 2 number 42",
			"48 1 punctuation ,",
			"50 8 keyword priority",
			"58 1 punctuation :",
			"60 6 string \"High\"",
			"67 1 punctuation }",
		],
		["treeView"] =
		[
			"0 13 diagram-type treeView-beta",
			"16 5 keyword title",
			"22 5 text Files",
			"46 2 operator ##",
			"55 3 operator :::",
		],
		["info"] =
		[
			"0 4 diagram-type info",
			"5 8 keyword showInfo",
		],
		["pie"] =
		[
			"0 3 diagram-type pie",
			"4 8 keyword showData",
			"13 5 keyword title",
			"19 4 text Pets",
			"26 6 string \"Dogs\"",
			"33 1 punctuation :",
			"35 3 number 386",
			"41 11 comment %% the rest",
			"55 6 string \"Cats\"",
			"62 1 punctuation :",
			"64 4 number 85.5",
		],
		["packet"] =
		[
			"0 11 diagram-type packet-beta",
			"14 5 keyword title",
			"20 3 text TCP",
			"26 1 number 0",
			"27 1 punctuation -",
			"28 2 number 15",
			"30 1 punctuation :",
			"32 13 string \"Source Port\"",
			"48 1 punctuation +",
			"49 1 number 8",
			"50 1 punctuation :",
			"52 7 string \"Flags\"",
		],
		["quadrant"] =
		[
			"0 13 diagram-type quadrantChart",
			"16 5 keyword title",
			"22 5 text Reach",
			"30 6 keyword x-axis",
			"41 3 operator -->",
			"52 10 keyword quadrant-1",
			"63 6 text Expand",
			"82 1 punctuation :",
			"84 1 punctuation [",
			"85 3 number 0.3",
			"88 1 punctuation ,",
			"90 3 number 0.6",
			"93 1 punctuation ]",
			"95 6 keyword radius",
			"101 1 punctuation :",
			"103 2 number 10",
		],
		["xychart"] =
		[
			"0 12 diagram-type xychart-beta",
			"13 10 keyword horizontal",
			"26 5 keyword title",
			"32 7 string \"Sales\"",
			"42 6 keyword x-axis",
			"49 1 punctuation [",
			"53 1 punctuation ,",
			"58 1 punctuation ]",
			"62 6 keyword y-axis",
			"69 9 string \"Revenue\"",
			"79 1 number 0",
			"81 3 operator -->",
			"85 3 number 100",
			"91 3 keyword bar",
			"95 1 punctuation [",
			"96 1 number 5",
			"97 1 punctuation ,",
			"99 3 number 7.5",
			"102 1 punctuation ]",
		],
		["radar"] =
		[
			"0 10 diagram-type radar-beta",
			"13 4 keyword axis",
			"18 1 id A",
			"19 1 punctuation ,",
			"21 1 id B",
			"25 5 keyword curve",
			"31 2 id c1",
			"33 1 punctuation {",
			"34 1 number 1",
			"35 1 punctuation ,",
			"37 1 number 2",
			"38 1 punctuation }",
			"42 3 keyword max",
			"46 2 number 10",
			"51 9 keyword graticule",
			"61 7 keyword polygon",
		],
		["sankey"] =
		[
			"0 11 diagram-type sankey-beta",
			"18 1 punctuation ,",
			"19 12 string \"Waste, wet\"",
			"31 1 punctuation ,",
			"32 4 number 12.5",
			"43 1 punctuation ,",
			"47 1 punctuation ,",
			"48 1 number 7",
		],
		["treemap"] =
		[
			"0 12 diagram-type treemap-beta",
			"15 6 string \"Root\"",
			"26 6 string \"Leaf\"",
			"32 1 punctuation :",
			"34 2 number 10",
			"36 3 operator :::",
			"39 3 id hot",
			"45 8 keyword classDef",
			"54 3 id hot",
			"58 4 id fill",
			"62 1 punctuation :",
			"64 3 id f00",
		],
		["venn"] =
		[
			"0 9 diagram-type venn-beta",
			"12 5 keyword title",
			"18 4 text Sets",
			"25 3 keyword set",
			"29 1 id A",
			"30 1 punctuation :",
			"32 2 number 10",
			"37 5 keyword union",
			"43 1 id A",
			"44 1 punctuation ,",
			"46 1 id B",
			"47 1 punctuation :",
			"49 1 number 4",
			"53 5 keyword style",
			"59 1 id A",
			"61 4 id fill",
			"65 1 punctuation :",
			"67 3 id red",
		],
		["ishikawa"] =
		[
			"0 8 diagram-type ishikawa",
		],
		["cynefin"] =
		[
			"0 12 diagram-type cynefin-beta",
			"15 5 keyword title",
			"21 7 text Domains",
			"31 7 keyword complex",
			"39 7 string \"Probe\"",
			"49 7 keyword complex",
			"57 3 operator -->",
			"61 5 keyword clear",
			"67 1 punctuation :",
			"69 7 string \"learn\"",
		],
		["wardley"] =
		[
			"0 12 diagram-type wardley-beta",
			"15 5 keyword title",
			"21 3 text Tea",
			"27 6 keyword anchor",
			"34 8 id Business",
			"43 1 punctuation [",
			"44 4 number 0.95",
			"48 1 punctuation ,",
			"50 4 number 0.63",
			"54 1 punctuation ]",
			"58 9 keyword component",
			"68 3 id Cup",
			"72 1 punctuation [",
			"73 4 number 0.73",
			"77 1 punctuation ,",
			"79 4 number 0.78",
			"83 1 punctuation ]",
			"85 5 keyword label",
			"91 1 punctuation [",
			"93 2 number 10",
			"95 1 punctuation ,",
			"97 1 number 5",
			"98 1 punctuation ]",
			"102 8 id Business",
			"111 2 operator ->",
			"114 3 id Cup",
			"120 6 keyword evolve",
			"127 3 id Cup",
			"131 3 number 0.8",
		],
		["railroad"] =
		[
			"0 13 diagram-type railroad-beta",
			"16 5 keyword title",
			"22 6 text Number",
			"31 5 id digit",
			"37 1 punctuation =",
			"39 6 keyword choice",
			"45 1 punctuation (",
			"46 3 string \"0\"",
			"49 1 punctuation ,",
			"51 3 string '1'",
			"54 1 punctuation )",
			"56 1 punctuation ;",
			"60 12 comment /* digits */",
		],
		["railroadEbnf"] =
		[
			"0 18 diagram-type railroad-ebnf-beta",
			"21 5 id digit",
			"27 3 operator ::=",
			"31 3 string \"0\"",
			"35 1 punctuation |",
			"37 3 string \"1\"",
			"41 1 punctuation ;",
			"43 13 comment (* a digit *)",
			"59 6 id number",
			"66 1 operator =",
			"68 5 id digit",
			"73 1 punctuation ,",
			"75 1 punctuation {",
			"77 5 id digit",
			"83 1 punctuation }",
			"85 1 punctuation ;",
		],
		["railroadAbnf"] =
		[
			"0 18 diagram-type railroad-abnf-beta",
			"21 4 id rule",
			"26 1 operator =",
			"28 3 string \"a\"",
			"32 1 operator /",
			"34 1 number 2",
			"35 1 punctuation *",
			"36 1 number 3",
			"38 5 id other",
			"44 11 comment ; a comment",
		],
		["railroadPeg"] =
		[
			"0 17 diagram-type railroad-peg-beta",
			"20 3 id Sum",
			"24 2 operator <-",
			"27 4 id Term",
			"32 1 punctuation (",
			"33 3 string '+'",
			"37 4 id Term",
			"41 1 punctuation )",
			"42 1 punctuation *",
			"44 6 comment # sums",
		],
		["eventmodeling"] =
		[
			"0 13 diagram-type eventmodeling",
			"16 2 keyword tf",
			"19 2 number 01",
			"22 3 keyword cmd",
			"26 5 id Order",
			"32 3 operator ->>",
			"36 3 keyword evt",
			"40 6 id Placed",
			"49 12 comment // a comment",
			"64 4 keyword data",
			"69 5 id Order",
			"75 1 punctuation {",
			"77 4 string \"id\"",
			"83 1 number 1",
			"85 1 punctuation }",
		],
		["swimlane"] =
		[
			"0 13 diagram-type swimlane-beta",
			"14 2 keyword LR",
			"19 8 keyword subgraph",
			"28 4 id Lane",
			"37 1 id A",
			"39 3 operator -->",
			"43 1 id B",
			"47 3 keyword end",
		],
		["avro"] =
		[
			"0 4 diagram-type avro",
			"5 1 punctuation {",
			"9 6 property \"type\"",
			"15 1 punctuation :",
			"17 8 string \"record\"",
			"25 1 punctuation ,",
			"29 8 property \"fields\"",
			"37 1 punctuation :",
			"39 1 punctuation [",
			"40 1 punctuation {",
			"41 6 property \"name\"",
			"47 1 punctuation :",
			"49 7 string \"count\"",
			"56 1 punctuation ,",
			"58 9 property \"default\"",
			"67 1 punctuation :",
			"69 1 number 0",
			"70 1 punctuation }",
			"71 1 punctuation ]",
			"73 1 punctuation }",
		],
		["sql"] =
		[
			"0 3 diagram-type sql",
			"4 11 comment -- The shop",
			"16 6 keyword Create",
			"23 5 keyword TABLE",
			"29 7 string `order`",
			"37 1 punctuation (",
			"41 2 id id",
			"44 3 id INT",
			"48 3 keyword NOT",
			"52 4 keyword NULL",
			"56 1 punctuation ,",
			"58 15 comment /* two\\nlines */",
			"76 4 string \"to\"",
			"81 7 id numeric",
			"88 1 punctuation (",
			"89 2 number 10",
			"91 1 punctuation ,",
			"92 1 number 2",
			"93 1 punctuation )",
			"95 7 keyword DEFAULT",
			"103 1 operator -",
			"104 3 number 1.5",
			"108 7 keyword COMMENT",
			"116 4 string 'it'",
			"120 3 string 's'",
			"123 1 punctuation ,",
			"127 1 id x",
			"129 3 id int",
			"133 10 keyword REFERENCES",
			"144 1 id s",
			"145 1 punctuation .",
			"146 1 id a",
			"148 1 punctuation )",
			"149 1 punctuation ;",
		],
		["graphql"] =
		[
			"0 7 diagram-type graphql",
			"8 34 string \"\"\"\\nA shop, with \"quotes\"\\ntype\\n\"\"\"",
			"43 4 keyword type",
			"48 5 id Query",
			"54 1 operator @",
			"55 1 id a",
			"57 1 punctuation {",
			"61 5 id order",
			"66 1 punctuation (",
			"67 2 id id",
			"69 1 punctuation :",
			"71 2 id ID",
			"73 1 operator !",
			"75 1 operator =",
			"77 1 number 1",
			"78 1 punctuation )",
			"79 1 punctuation :",
			"81 1 punctuation [",
			"82 5 id Order",
			"87 1 punctuation ]",
			"89 5 comment # one",
			"95 1 punctuation }",
			"97 5 keyword union",
			"103 1 id U",
			"105 1 operator =",
			"107 1 id A",
			"109 1 operator |",
			"111 2 string \"\"",
		],
		["protobuf"] =
		[
			"0 8 diagram-type protobuf",
			"9 6 keyword syntax",
			"16 1 operator =",
			"18 8 string \"proto3\"",
			"26 1 punctuation ;",
			"28 13 comment // The newest",
			"42 15 comment /* An\\n order */",
			"58 7 keyword message",
			"66 5 id Order",
			"72 1 punctuation {",
			"76 3 keyword map",
			"79 1 punctuation <",
			"80 6 keyword string",
			"86 1 punctuation ,",
			"88 1 id a",
			"89 1 punctuation .",
			"90 1 id B",
			"91 1 punctuation >",
			"93 2 id by",
			"96 1 operator =",
			"98 4 number 1000",
			"103 1 punctuation [",
			"104 1 id x",
			"106 1 operator =",
			"108 3 string 'a'",
			"111 1 punctuation ]",
			"112 1 punctuation ;",
			"114 1 punctuation }",
		],
		["xsd"] =
		[
			"0 3 diagram-type xsd",
			"4 2 operator <?",
			"6 3 id xml",
			"10 7 id version",
			"17 1 operator =",
			"18 5 string \"1.0\"",
			"23 2 operator ?>",
			"26 18 comment <!-- The\\n shop -->",
			"45 1 operator <",
			"46 2 id xs",
			"48 1 punctuation :",
			"49 6 keyword schema",
			"56 5 id xmlns",
			"61 1 punctuation :",
			"62 2 id xs",
			"64 1 operator =",
			"65 7 string \"urn:x\"",
			"72 1 operator >",
			"76 1 operator <",
			"77 2 id xs",
			"79 1 punctuation :",
			"80 7 keyword element",
			"88 4 id name",
			"92 1 operator =",
			"93 7 string 'order'",
			"101 4 id type",
			"105 1 operator =",
			"106 7 string \"Order\"",
			"113 2 operator />",
			"116 2 operator </",
			"118 2 id xs",
			"120 1 punctuation :",
			"121 6 keyword schema",
			"127 1 operator >",
		],
		["wsdl"] =
		[
			"0 4 diagram-type wsdl",
			"5 18 comment <!-- The\\n shop -->",
			"24 1 operator <",
			"25 4 id wsdl",
			"29 1 punctuation :",
			"30 11 keyword definitions",
			"42 5 id xmlns",
			"47 1 punctuation :",
			"48 4 id wsdl",
			"52 1 operator =",
			"53 7 string \"urn:x\"",
			"60 1 operator >",
			"64 1 operator <",
			"65 4 id wsdl",
			"69 1 punctuation :",
			"70 4 keyword part",
			"75 4 id name",
			"79 1 operator =",
			"80 6 string 'body'",
			"87 7 keyword element",
			"94 1 operator =",
			"95 7 string \"Order\"",
			"102 2 operator />",
			"105 2 operator </",
			"107 4 id wsdl",
			"111 1 punctuation :",
			"112 11 keyword definitions",
			"123 1 operator >",
		],
		["jsonSchema"] =
		[
			"0 10 diagram-type jsonschema",
			"11 5 property title",
			"16 1 punctuation :",
			"18 5 text Shelf",
			"24 9 comment # the top",
			"34 8 property required",
			"42 1 punctuation :",
			"44 1 punctuation [",
			"45 5 text books",
			"50 1 punctuation ]",
			"52 10 property properties",
			"62 1 punctuation :",
			"66 5 property books",
			"71 1 punctuation :",
			"73 1 punctuation {",
			"75 4 property type",
			"79 1 punctuation :",
			"81 5 text array",
			"86 1 punctuation ,",
			"88 8 property maxItems",
			"96 1 punctuation :",
			"98 2 number 40",
			"101 1 punctuation }",
			"105 4 property code",
			"109 1 punctuation :",
			"115 11 property description",
			"126 1 punctuation :",
			"128 1 punctuation |",
			"136 11 text On the side",
			"152 7 property pattern",
			"159 1 punctuation :",
			"161 17 string \"^[A-Z]: [0-9]+$\"",
			"181 5 property style",
			"186 1 punctuation :",
			"192 1 punctuation -",
			"194 4 text enum",
		],
		["json"] =
		[
			"0 4 diagram-type json",
			"5 1 punctuation {",
			"9 6 property \"name\"",
			"15 1 punctuation :",
			"17 8 string \"Oak: 2\"",
			"25 1 punctuation ,",
			"29 7 property \"count\"",
			"37 1 punctuation :",
			"39 4 number -3.5",
			"43 1 punctuation ,",
			"47 6 property \"open\"",
			"53 1 punctuation :",
			"54 4 text true",
			"58 1 punctuation ,",
			"62 6 property \"tags\"",
			"68 1 punctuation :",
			"70 1 punctuation [",
			"71 3 string \"a\"",
			"74 1 punctuation ,",
			"76 4 text null",
			"80 1 punctuation ]",
			"82 1 punctuation }",
		],
		["jsonSchemaJson"] =
		[
			"0 1 punctuation {",
			"4 9 property \"$schema\"",
			"13 1 punctuation :",
			"15 46 string \"https://json-schema.org/draft/2020-12/schema\"",
			"61 1 punctuation ,",
			"65 12 property \"properties\"",
			"77 1 punctuation :",
			"79 1 punctuation {",
			"85 5 property \"age\"",
			"90 1 punctuation :",
			"92 1 punctuation {",
			"94 6 property \"type\"",
			"100 1 punctuation :",
			"102 9 string \"integer\"",
			"111 1 punctuation ,",
			"113 9 property \"minimum\"",
			"122 1 punctuation :",
			"124 2 number 18",
			"127 1 punctuation }",
			"131 1 punctuation }",
			"133 1 punctuation }",
		],
		["openapi"] =
		[
			"0 10 comment # The shop",
			"11 7 property openapi",
			"18 1 punctuation :",
			"20 5 text 3.1.0",
			"26 4 property info",
			"30 1 punctuation :",
			"34 5 property title",
			"39 1 punctuation :",
			"41 4 text Shop",
			"46 5 property paths",
			"51 1 punctuation :",
			"55 12 property /orders/{id}",
			"67 1 punctuation :",
			"73 3 property get",
			"76 1 punctuation :",
			"78 1 punctuation {",
			"79 1 punctuation }",
		],
	};

	public static IEnumerable<string> Types() => TypeSources.Keys;

	[VerifyTest]
	[RowSource(nameof(Types))]
	public void EachTypeGivesTheSpansOfItsTable(string type)
	{
		LineAssert.Equal(Spans(TypeSources[type]), TypeSpans[type]);
	}

	[VerifyTest]
	public void EveryTableHasASourceOfItsOwn()
	{
		var problems = new List<string>();
		foreach (var table in SourceTables.All)
		{
			var covered = false;
			foreach (var source in (string[])[.. TypeSources.Values, Flowchart, Mockup])
			{
				var type = SourceClassifier.Classify(source)[0];
				covered |= SourceTables.For(source, type.Start, type.Length) == table;
			}

			if (!covered)
			{
				problems.Add($"No source of SourceClassifierTests is of the table of {table.Types[0]}.");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[Row("-->", "operator -->")]
	[Row("---", "operator ---")]
	[Row("----->", "operator ----->")]
	[Row("==>", "operator ==>")]
	[Row("===", "operator ===")]
	[Row("-.->", "operator -.->")]
	[Row("-.-", "operator -.-")]
	[Row("-..->", "operator -..->")]
	[Row("~~~", "operator ~~~")]
	[Row("--o", "operator --o")]
	[Row("--x", "operator --x")]
	[Row("<-->", "operator <-->")]
	[Row("o--o", "operator o--o")]
	[Row("x--x", "operator x--x")]
	[Row("<==>", "operator <==>")]
	[Row("-- text -->", "operator --|text text|operator -->")]
	[Row("== two words ==>", "operator ==|text two words|operator ==>")]
	[Row("-. text .->", "operator -.|text text|operator .->")]
	[Row("-- \"quoted\" -->", "operator --|string \"quoted\"|operator -->")]
	[Row("-->|a label|", "operator -->|punctuation ||text a label|punctuation |")]
	[Row("e1@-->", "id e1|operator @|operator -->")]
	public void EachArrowIsOneOperator(string arrow, string expected)
	{
		var spans = Spans($"flowchart LR\nA {arrow} B");

		var middle = new List<string>();
		for (var i = 3; i < spans.Count - 1; i++)
		{
			middle.Add(spans[i][(spans[i].IndexOf(' ', spans[i].IndexOf(' ') + 1) + 1)..]);
		}

		string.Join('|', middle).Should().Be(expected);
		spans[^1].Should().EndWith(" id B");
	}

	[VerifyTest]
	[Row("[", "]")]
	[Row("(", ")")]
	[Row("((", "))")]
	[Row("(((", ")))")]
	[Row("([", "])")]
	[Row("[[", "]]")]
	[Row("[(", ")]")]
	[Row("[/", "/]")]
	[Row("[\\", "\\]")]
	[Row("[/", "\\]")]
	[Row("[\\", "/]")]
	[Row("{", "}")]
	[Row("{{", "}}")]
	[Row("(-", "-)")]
	[Row(">", "]")]
	public void AShapesBracketsArePunctuationAndItsLabelText(string opener, string closer)
	{
		var source = $"flowchart LR\nA{opener}A label{closer}";

		LineAssert.Equal(Spans(source),
		[
			"0 9 diagram-type flowchart",
			"10 2 keyword LR",
			"13 1 id A",
			$"14 {opener.Length} punctuation {opener}",
			$"{14 + opener.Length} 7 text A label",
			$"{21 + opener.Length} {closer.Length} punctuation {closer}",
		]);
	}

	[VerifyTest]
	public void TheAnimationTablesHoldEveryKeyAndValueOfTheAnimationReader()
	{
		var values = new HashSet<string>(["RoleNames", "FocusValues", "EndNames", "RateNames", "Presets", "EaseNames"]);
		var problems = new List<string>();
		var lists = 0;
		foreach (var field in typeof(AnimationReader).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (field.FieldType != typeof(string[]))
			{
				continue;
			}

			lists++;
			var table = values.Contains(field.Name) ? SourceTables.AnimationValues : SourceTables.AnimationKeys;
			foreach (var word in (string[])NotNull(field.GetValue(null)))
			{
				if (Array.IndexOf(table, word) < 0)
				{
					problems.Add($"{word} of AnimationReader.{field.Name} is not in {(values.Contains(field.Name) ? "AnimationValues" : "AnimationKeys")}.");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		lists.Should().BeGreaterThan(values.Count);
	}

	[VerifyTest]
	public void OnlyTheAnimationBlockGivesItsKeysAndValuesAMeaning()
	{
		LineAssert.Equal(Spans("---\ntitle: walk\nanimation: { preset: walk, loops: 2 }\nsteps: tour\n---\npie"),
		[
			"0 3 punctuation ---",
			"4 5 front-matter-key title",
			"9 1 punctuation :",
			"11 4 front-matter-value walk",
			"16 9 front-matter-key animation",
			"25 1 punctuation :",
			"27 1 punctuation {",
			"29 6 keyword preset",
			"35 1 punctuation :",
			"37 4 keyword walk",
			"41 1 punctuation ,",
			"43 5 front-matter-key loops",
			"48 1 punctuation :",
			"50 1 front-matter-value 2",
			"52 1 punctuation }",
			"54 5 front-matter-key steps",
			"59 1 punctuation :",
			"61 4 front-matter-value tour",
			"66 3 punctuation ---",
			"70 3 diagram-type pie",
		]);
	}

	[VerifyTest]
	[Row("flowchart-maxsize", "flowchart")]
	[Row("packet-diagram", "packet")]
	[Row("stateDiagram-v2", "stateDiagram")]
	[Row("RAILROAD-EBNF-BETA", "railroad-ebnf-beta")]
	[Row("Wardley-Beta", "wardley-beta")]
	[Row("ISHIKAWA", "ishikawa")]
	[Row("Flowchart", "-")]
	[Row("SequenceDiagram", "-")]
	[Row("sketch", "-")]
	public void TheTypeLineChoosesATableAsDiagramDetectorDoes(string word, string expected)
	{
		var source = word + "\nA";
		var span = SourceClassifier.Classify(source)[0];
		var table = SourceTables.For(source, span.Start, span.Length);

		span.Kind.Should().Be(SourceKind.DiagramType);
		span.Length.Should().Be(word.Length);
		(table == SourceTables.Fallback ? "-" : table.Types[0]).Should().Be(expected);
	}

	[VerifyTest]
	public void AKeywordOfATypeWhoseLexerIgnoresCaseMatchesInAnyCase()
	{
		LineAssert.Equal(Spans("sequenceDiagram\nLOOP every day\nEND\nPARTICIPANT A"),
		[
			"0 15 diagram-type sequenceDiagram",
			"16 4 keyword LOOP",
			"21 9 text every day",
			"31 3 keyword END",
			"35 11 keyword PARTICIPANT",
			"47 1 id A",
		]);
		LineAssert.Equal(Spans("gitGraph\nCOMMIT"), ["0 8 diagram-type gitGraph", "9 6 id COMMIT"]);
	}

	[VerifyTest]
	public void ABlockCommentWithoutItsCloseRunsToTheEnd()
	{
		LineAssert.Equal(Spans("railroad-ebnf-beta\na = (* open\nb ;"),
		[
			"0 18 diagram-type railroad-ebnf-beta",
			"19 1 id a",
			"21 1 operator =",
			"23 11 comment (* open\\nb ;",
		]);
	}

	[VerifyTest]
	public void AnAccessibilityBlockOfALinesTypeRunsOverItsLines()
	{
		LineAssert.Equal(Spans("pie\naccDescr {\n  Two lines\n  of text\n}\naccTitle: Pets\n\"Dogs\" : 3"),
		[
			"0 3 diagram-type pie",
			"4 8 keyword accDescr",
			"13 1 punctuation {",
			"17 9 text Two lines",
			"29 7 text of text",
			"37 1 punctuation }",
			"39 8 keyword accTitle",
			"47 1 punctuation :",
			"49 4 text Pets",
			"54 6 string \"Dogs\"",
			"61 1 punctuation :",
			"63 1 number 3",
		]);
	}

	[VerifyTest]
	[Row("{", "punctuation {")]
	[Row("# a note\n$schema: x", "comment # a note")]
	[Row("$schema: x", "property $schema")]
	[Row("\"openapi\": 3", "property \"openapi\"")]
	[Row("title:", "property title")]
	[Row("---\na: b\n---\n---\nopenapi: 3.1.0", "punctuation ---")]
	[Row("yaml\na: 1", "diagram-type yaml")]
	[Row("toml\na = 1", "diagram-type toml")]
	[Row("sketch a: b", "diagram-type sketch")]
	[Row("gantt: a", "diagram-type gantt")]
	[Row("openapi", "diagram-type openapi")]
	public void ASourceWithNoTypeLineThatStartsAsADocumentIsReadAsYaml(string source, string first)
	{
		var body = source.StartsWith("---\n", StringComparison.Ordinal) ? 5 : 0;

		string.Join(' ', Spans(source)[body].Split(' ').Skip(2)).Should().Be(first);
	}

	[VerifyTest]
	public void TheKeysOfEverySchemaOfTheCorpusAreProperties()
	{
		var problems = new List<string>();
		var read = 0;
		foreach (var folder in (string[])["jsonschema", "openapi"])
		{
			foreach (var path in Directory.EnumerateFiles(Repository.Resolve("corpus/" + folder)).Where(f => !f.EndsWith(".md", StringComparison.Ordinal)))
			{
				var source = File.ReadAllText(path);
				var name = Path.GetFileName(path);
				var spans = SourceClassifier.Classify(source);
				var end = 0;
				foreach (var span in spans)
				{
					if (span.Start < end)
					{
						problems.Add($"{name}: the span at {span.Start} starts before {end}.");
					}

					end = span.Start + span.Length;
				}

				var keys = spans.Where(s => s.Kind == SourceKind.Property).Select(s => source.Substring(s.Start, s.Length).Trim('"')).ToHashSet();
				if (!keys.Contains("properties") && !keys.Contains("$defs") && !keys.Contains("paths"))
				{
					problems.Add($"{name}: no key of the document is a property.");
				}

				read++;
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		read.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void AnEmptySourceGivesNoSpans()
	{
		SourceClassifier.Classify("").Should().BeEmpty();
		SourceClassifier.Classify(" \n\t\n").Should().BeEmpty();
	}

	[VerifyTest]
	public void FrontMatterWithoutAClosingLineRunsToTheEnd()
	{
		LineAssert.Equal(Spans("---\ntitle: Draft\nflowchart LR"),
		[
			"0 3 punctuation ---",
			"4 5 front-matter-key title",
			"9 1 punctuation :",
			"11 5 front-matter-value Draft",
			"17 12 front-matter-value flowchart LR",
		]);
	}

	[VerifyTest]
	public void AStringOrADirectiveWithoutItsCloseEndsWithItsLine()
	{
		LineAssert.Equal(Spans("%%{init: {\nflowchart LR\nA[\"open] --> B"),
		[
			"0 10 directive %%{init: {",
			"11 9 diagram-type flowchart",
			"21 2 keyword LR",
			"24 1 id A",
			"25 1 punctuation [",
			"26 12 string \"open] --> B",
		]);
	}

	[VerifyTest]
	public void LineBreaksOfCarriageReturnsGiveTheSameKinds()
	{
		var unix = SourceClassifier.Classify(Mockup);
		var windows = SourceClassifier.Classify(Mockup.Replace("\n", "\r\n"));

		var kinds = new List<SourceKind>();
		foreach (var span in unix)
		{
			kinds.Add(span.Kind);
		}

		var windowsKinds = new List<SourceKind>();
		foreach (var span in windows)
		{
			windowsKinds.Add(span.Kind);
		}

		VerifyEquivalent(windowsKinds, kinds);
	}

	[VerifyTest]
	public void EveryKeyOfAMockupsBodyIsAKeyword()
	{
		var problems = new List<string>();
		foreach (var (key, _, _) in MockupParser.BodyKeyTable)
		{
			var spans = SourceClassifier.Classify($"mockup\n{key}: x");
			if (spans.Count < 2 || spans[1].Kind != SourceKind.Keyword || spans[1].Length != key.Length)
			{
				problems.Add($"The body key {key} is not a keyword.");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EachKindHasANameOfItsOwn()
	{
		var names = new HashSet<string>();
		foreach (var kind in Enum.GetValues<SourceKind>())
		{
			names.Add(SourceClassifier.KindName(kind));
		}

		names.Should().HaveCount(Enum.GetValues<SourceKind>().Length);
	}

	[VerifyTest]
	public void TheSpansOfEveryCorpusCaseAreInOrderApartAndClassifyItsTypeLine()
	{
		var problems = new List<string>();
		var typed = 0;
		foreach (var path in Directory.EnumerateFiles(Repository.Resolve("corpus"), "*", SearchOption.AllDirectories))
		{
			if (!path.EndsWith(".mmd", StringComparison.Ordinal) && !path.EndsWith(".mockup", StringComparison.Ordinal))
			{
				continue;
			}

			var source = File.ReadAllText(path);
			var name = Path.GetRelativePath(Repository.Root(), path);
			var end = 0;
			SourceSpan? type = null;
			foreach (var span in SourceClassifier.Classify(source))
			{
				if (span.Start < end || span.Length <= 0 || span.Start + span.Length > source.Length)
				{
					problems.Add($"{name}: the span at {span.Start} of length {span.Length} starts before {end}, is empty or ends after {source.Length}.");
					break;
				}

				type ??= span.Kind == SourceKind.DiagramType ? span : null;
				end = span.Start + span.Length;
			}

			var bodyStart = PreambleParser.TryParse(source, new Preamble(), [], ResourceLimits.Unlimited, out var start) ? start : 0;
			var detected = Mermaid.Default.DetectType(source, bodyStart, out var keyword);
			if (detected is null or "error" or "---")
			{
				continue;
			}

			typed++;
			if (type is null || type.Start != keyword)
			{
				problems.Add($"{name}: mermaid detects {detected} at {keyword}, and the diagram type span starts at {type?.Start.ToString() ?? "none"}.");
			}
			else if (SourceTables.For(source, type.Start, type.Length) == SourceTables.Fallback)
			{
				problems.Add($"{name}: the type {source.Substring(type.Start, type.Length)} of {detected} has no table.");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		typed.Should().BeGreaterThan(0);
	}

	private sealed class Preamble : MermaidDocument
	{
		public override string DiagramType => "";
	}
}
