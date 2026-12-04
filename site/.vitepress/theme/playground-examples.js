// The playground's examples, one per diagram type both STM and the page's mermaid.js draw.
export const examples = [
	{
		name: 'Flowchart',
		source: `flowchart LR
  source[Mermaid source] --> pick{Which renderer?}
  pick -->|.NET| stm[STM]
  pick -->|JavaScript| mermaid[mermaid.js]
  stm --> svg([The same SVG])
  mermaid --> svg
`,
	},
	{
		name: 'Animated request flow',
		source: `---
title: Login request
animation:
  stepDuration: 0.8s
  steps:
    - show: [Client]
    - show: [API, e1]
      travel: e1
      label: The browser posts the login form
    - show: [Auth, e2]
      travel: e2
    - show: [DB, e3]
      travel: e3
      label: Find the user
    - travel: e4
      show: [e4]
    - show: [e5]
      travel: e5
      label: Token issued
    - show: [e6]
      travel: e6
      duration: 1.2s
      label: 200 OK with the token
---
flowchart LR
  Client[Browser] e1@-->|POST /login| API[API gateway]
  API e2@-->|check password| Auth[Auth service]
  Auth e3@-->|SELECT user| DB[(Users DB)]
  DB e4@-.->|user row| Auth
  Auth e5@-.->|token| API
  API e6@-.->|200 OK| Client
`,
	},
	{
		name: 'Sequence',
		source: `sequenceDiagram
  participant Page
  participant Worker
  participant STM
  Page->>Worker: source
  Worker->>STM: Render(source)
  STM-->>Worker: SVG
  Worker-->>Page: SVG and timings
  Note over Page,STM: No server takes part
`,
	},
	{
		name: 'Class',
		source: `classDiagram
  class IMermaid {
    <<interface>>
    +Parse(source) MermaidDocument
    +RenderSvg(source) string
    +Write(document) string
  }
  class Mermaid {
    +CoreModules$
    +Default$
  }
  class IDiagramModule {
    <<interface>>
    +DiagramType string
  }
  IMermaid <|.. Mermaid
  Mermaid o-- "1..*" IDiagramModule
`,
	},
	{
		name: 'State',
		source: `stateDiagram-v2
  [*] --> Editing
  Editing --> Parsing: key press
  Parsing --> Drawing: accepted
  Parsing --> Editing: refused
  Drawing --> Editing
  Drawing --> [*]
`,
	},
	{
		name: 'ER',
		source: `erDiagram
  CORPUS ||--|{ CASE : holds
  CASE ||--o{ SNAPSHOT : "drawn in"
  CASE {
    string name
    string source
  }
  SNAPSHOT {
    string commit
    float score
  }
`,
	},
	{
		name: 'C4',
		source: `C4Context
  title A site that draws diagrams
  Person(author, "Author", "Writes Mermaid in a document")
  System(site, "Documentation site", "Draws each diagram with STM")
  System_Ext(browser, "Browser", "Shows the SVG")
  Rel(author, site, "Publishes to")
  Rel(site, browser, "Serves SVG to")
`,
	},
	{
		name: 'Requirement',
		source: `requirementDiagram
  requirement parity {
    id: 1
    text: Draw what mermaid.js draws
    risk: high
    verifymethod: test
  }
  element corpus {
    type: simulation
  }
  corpus - verifies -> parity
`,
	},
	{
		name: 'Block',
		source: `block-beta
  columns 3
  source["Source"] space svg["SVG"]
  space stm(("STM")) space
  source --> stm
  stm --> svg
`,
	},
]
