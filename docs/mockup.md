# The mockup diagram type

Dec 16, 2026, brought in line with the code at `8311f716` on Dec 23, 2026. This is the type's design: its syntax,
what its engine lays out and what its renderer draws.

Nearly all of it is built. `Mermaid.Default` reads every key of [The body](#the-body) and draws every tag of
[Elements](#elements) with the selectors and properties of [Styles](#styles), in the presets `wireframe`, `clean` and
`none`, in every look and in both SVG outputs. States, the animation's actions and presets, data, components, libraries,
the registry and the built-in components are built, and so are the commands an agent is given. [What is
built](#what-is-built) goes through the design section by section, and its list [Not built yet](#not-built-yet) names
each part that is left with its issue. ipjohnson/SplashTheMusical#847 tracks the work. `Mockup` carries
`[Experimental]` with the id `STM0001`, so its syntax and API may still change.

What is built is held to Chromium. Each case of `corpus/mockup` is laid out by Chromium as an HTML page of the same
tree and styles, and a test fails when one of STM's boxes is off. [corpus/mockup/README.md](../corpus/mockup/README.md)
describes the cases and `mise run mockup-oracle`.

The keyword, key, class and option names here are the ones the code reads. While the type is experimental, any of
them that [Decisions](#decisions) does not mark as the owner's may change.

## Summary

A `mockup` is a picture of a screen, written as text. An agent or a person writes a tree of HTML-like elements in
YAML and styles it with a subset of CSS. STM lays the tree out with a box layout engine named `mockup` and draws it
as SVG, in both SVG outputs and in every look.

- **It is a diagram type of STM's own.** mermaid.js has no such type, so it has no upstream grammar and no oracle
  case. It has a file type and a fence name of its own. `Mermaid.Default` also draws it in a `mermaid` fence, and so
  does a mermaid.js host that registers STM's npm package.
- **The file has Mermaid's shape.** A YAML front matter with `title`, `config` and `animation`, then the keyword
  `mockup`, then the body.
- **The body is YAML.** `style` holds CSS as text, and `body` holds the element tree. An element is one line:
  `- div.card: Draft the plan`.
- **The CSS is a closed subset.** Flexbox, simple grids, a restricted table, the box model, paint and text
  properties. A property that changes layout outside it is an error with its line. A property that changes only
  how a box looks is drawn as near as the subset can, with a warning. No property is silently dropped.
- **An agent's habits draw.** HTML's semantic tags, `em` and `rem`, `margin: auto`, `repeat(3, 1fr)` and a bold
  word inside a sentence are part of the language, because an agent writes them without being asked.
- **States are named, and a host shows them as tabs.** A state is a class on the root, so the stylesheet says what
  each state shows.
- **Animation is the front matter's `animation:` block, as every type has.** One new action, `state`, flips to a
  state. `focus`, `callout` and `highlight` point at elements. `walk` goes through the screen's controls in the order
  a person would use them, moving a pointer, typing each value and pressing the primary button at a person's pace.
- **Data fills a repeat.** A `data` block holds rows, an element repeats over them, and `$field` puts a value in a
  text. `value: auto` and a set given as a number of rows make up plausible values, and a host gives its own sets
  by name.
- **Components carry a project's own names.** A source or a library defines `PlanCard` once, with props and slots,
  and the tree uses it as a tag. A host gives a project's libraries by name. STM has a built-in set with the
  names of Material Design 3, which a project reskins or replaces.

## Contents

- [What an author and a host get](#what-an-author-and-a-host-get)
- [What is built](#what-is-built)
- [Decisions](#decisions)
- [An example](#an-example)
- [The file](#the-file)
- [The body](#the-body)
- [Elements](#elements)
- [The html form](#the-html-form)
- [Styles](#styles)
- [Presets](#presets)
- [States](#states)
- [Animation](#animation)
- [Data](#data)
- [Components](#components)
- [What a host gives a render](#what-a-host-gives-a-render)
- [In mermaid.js](#in-mermaidjs)
- [Problems](#problems)
- [What an agent is given](#what-an-agent-is-given)
- [From an HTML prototype](#from-an-html-prototype)
- [From a schema](#from-a-schema)
- [The engine](#the-engine)
- [Cost](#cost)
- [What stays out](#what-stays-out)
- [Open questions](#open-questions)
- [Sources](#sources)

## What an author and a host get

- An author writes a screen in about twenty lines, with the tags, classes and CSS properties they already know from
  HTML. An author or an agent who thinks in HTML writes the tree as HTML and gets the same picture.
- A screen with no `style` block still looks finished, because the preset styles every element and a set of classes
  such as `.card`, `.toolbar` and `.selected`.
- An author names the states of a screen, such as Empty, List and Dialog, and writes one tree for all of them.
- An author writes `PlanCard` and `AppShell`, the names of the project's own components. A project keeps a library
  that says how each is drawn, and every source of the project uses it.
- A host gives a render its own preset and libraries as files, so every mockup of a project is drawn in that
  project's styles and with its components.
- A host draws the source as SVG in its light or dark look. A host that can flip shows the states as tabs. A host
  that cannot, such as a Markdown file on GitHub, draws every state in a row with its name under it.
- A source with an `animation:` block plays as a tour through its states, with a caption for each step and a
  highlight on what the step is about.
- A form with `animation: walk` plays as a person filling it in: the pointer moves to each field, the value is typed
  one character at a time, and the primary button is pressed. A viewer can follow it, because each step takes the
  time a person would take.
- An author writes `value: auto` and gets a plausible value for the field, and writes `data: { people: 5 }` and gets
  five plausible rows. The same source always gets the same values.
- A host or a script renders one source with different data, such as a test user's details, by giving data sets by
  name, and does not edit the source.
- A bold word, a link or a piece of code inside a sentence is drawn in the sentence's line.
- A property, a tag or a selector outside the subset is reported with its line and column and with what is
  supported in its place. A shadow's blur or a gradient is drawn as near as the subset can, and the warning says
  what was drawn.
- The same source gives the same SVG in .NET, Dart and TypeScript, because the type is written in the subset
  InauguralSwim transpiles.

## What is built

Each section of this design and what of it the code does, as of the date above.

| Section | Built |
|---|---|
| [The file](#the-file) | The front matter's `title`, `config` and `animation`, the keyword, the file type `.mockup`, and the module that `Mermaid.CoreModules` lists. `stm render`, `parse`, `format` and `animate` read a mockup from any file, and `stm mockup` and the registry's options read a file named `.mockup` |
| [The body](#the-body) | Every key of the table |
| [Elements](#elements) | Every tag and attribute of the tables, the controls, images and icons, text in YAML, a fieldset's legend, text inside a line, kept spaces, and the canonical form, which `MockupWriter` writes |
| [Styles](#styles) | Every selector and property of the tables, `display`, auto margins, grids, the approximated properties, custom properties from the preset and the look, and tables |
| [Presets](#presets) | `wireframe`, `clean` and `none`, each with every class, a host's own preset, and the hand-drawn look through `MockupSketch` |
| [States](#states) | `states`, `in`, `RenderOptions.State`, `RenderedSvg.States` and `stm render --state` |
| [Animation](#animation) | Every action and preset of its tables, the frames of the states and their crossfade, a walk with its options, the pace, and the drawing of a control's text, caret and focus ring and of the pointer |
| [Data](#data) | Sets as rows, records and numbers of rows, `each`, `if`, `$field`, `$set.field`, `value: auto`, `fill`, `RenderOptions.Data` and `stm render --data` |
| [Components](#components) | A source's own components, libraries and `use`, and the library `standard` of every component [docs/mockup-components.md](mockup-components.md) designs, in `wireframe` and `clean` |
| [What a host gives a render](#what-a-host-gives-a-render) | `MockupRegistry` with `Build`, `With`, `Version` and `Components`, `Mockup.ModuleWith`, the registry of `ParseOptions` and `RenderOptions`, and the command's `--preset`, `--library`, `--default-preset` and `--default-library` |
| [In mermaid.js](#in-mermaidjs) | The npm package `splash-the-musical-mermaid` of `tools/mermaid-mockup`, which registers the type with mermaid.js's `registerExternalDiagrams`, held to .NET's SVG of every mockup case of the corpus in a `mermaid` fence of the oracle's mermaid.js by CI's `mermaid-mockup` job |
| [Problems](#problems) | Every error, warning and limit of the section |
| [What an agent is given](#what-an-agent-is-given) | `stm mockup --reference`, `Mockup.Reference`, `stm mockup --components` and `stm mockup --check` |
| [From an HTML prototype](#from-an-html-prototype) | `stm mockup --from-html` and `Mockup.FromHtml` |
| [From a schema](#from-a-schema) | `stm mockup --from-schema` and `Mockup.FromSchema`, for a JSON Schema and for a body or a schema of an OpenAPI spec |
| [The engine](#the-engine) | PickwickTriplets, with flex layout, tables, simple grids and a fieldset's legend, held to Chromium by `corpus/mockup` and to InauguralSwim's subset by CI's `swim-mockup` job |

### Not built yet

- **The cost goal.** A large mockup does not load and render in under 5 ms under AOT yet, as [Cost](#cost) gives.
  ipjohnson/SplashTheMusical#847.
- **A walk's `type` with `text: auto`.** It is the error `STM-A005`, which says to write the text.
  ipjohnson/SplashTheMusical#1067.
- **`wireframe`'s `--warn` on its background.** Its text has a contrast of 4.2 to 1 on white, so a `.warn` text gets
  the warning `LowContrast`, as the [example](#an-example)'s second row does. ipjohnson/SplashTheMusical#1068.
- **A monospaced family in the attribute output.** That output names one family on every text, so a `code` run or a
  `pre` is drawn in it at the places measured in Liberation Mono. ipjohnson/SplashTheMusical#957.
- **`splash-the-musical-mermaid` on npm.** The package of [In mermaid.js](#in-mermaidjs) is built and tested and not
  published. Publishing needs an npm account, a package name and a token, which the owner sets up.
  ipjohnson/SplashTheMusical#941.

These issues of ipjohnson/SplashTheMusical add to the design and are not part of it:

- A select drawn open with its options, #910.
- Disabled, invalid and mixed controls, #911.
- A host's images in `img`, #912.
- A diagram inside a mockup, #913.

## Decisions

The owner's decisions are quoted as the owner gave them on Dec 16, 2026, with the time in UTC, and those of Dec 17
say so. The others are this document's, and a review of it can change any of them.

| # | Decision | Choice | Whose |
|---|---|---|---|
| 1 | The source format | YAML, with elements as in HTML and styles as in CSS, drawn as SVG | The owner's, 21:13: "it needs to be yaml but with almost an html syntax with div etc and then apply css styles to generate good looking svg" |
| 2 | The type and the engine | The diagram type `mockup`, laid out by an engine named `mockup` | The owner's, Dec 17, 00:09: "there wasn't a good reason to call it prototype. So we can call it mockup". It replaces the name of Dec 16, 22:38, "we'll use a new diagram type of 'prototype' and engine type of prototype", whose engine took the type's name, as it does here |
| 3 | Where the animation is written | The front matter's `animation:` block | The owner's, 22:38: "we'll put animations in the header like mermaid syntax" |
| 4 | The file type | One of its own, not Mermaid's | The owner's, 21:09: "name it a different file type and then people can adopt" |
| 5 | The layout modes | Flexbox, tables, simple grids and runs of text inside a line | The owner's, 21:57, of tables: "This one feels like we'd need it, grid and rich text we can skip". The owner's choice of Dec 17 in decision 26 added simple grids and runs of text |
| 6 | States and motion | States a reader flips as tabs, and an animation that flips between them with highlights | The owner's, 21:05: "different states which can be show as tabs that the user can flip and we could have allow animation just flip between the tabs (maybe even highlights)" |
| 7 | Behaviour and data actions | Out. A mockup shows a screen, and the running app is where a screen behaves | This document's, from the owner's direction at 22:18 that prototypes with behaviour run "with the real app" |
| 8 | An element's spelling | A YAML key of the tag, the id and the classes, as `div#main.card`, whose value is the text or the children | This document's. It is one line for each element |
| 9 | Where the CSS is written | As CSS text in a block scalar, not as YAML mappings | This document's. In YAML, `color: #fff` is a key with a comment, and CSS text has no such trap |
| 10 | A property outside the subset | An error when it changes a box's size or place, and when the property or its value is unknown. A property that changes only how a box looks is drawn as near as the subset can, with the warning `Approximated` that says what was drawn instead, as [Approximated properties](#approximated-properties) lists | The owner's, Dec 17, as part of "All four" in decision 26. It replaces this document's first choice, which made every such property an error. The warning keeps that choice's reason: an agent cannot see the picture, so a property drawn differently is reported |
| 11 | The default layout of a box | A flex column | This document's. It stacks as a block does, and needs no block layout and no collapsing margins |
| 12 | What a state is | A class on the root, `state-<name>` | This document's. The cascade then gives each state its layout, as an HTML author would write it |
| 13 | A value from data | `$field` | This document's. `{field}` opens a YAML flow mapping, so it would need quotes every time |
| 14 | The type's own settings | Keys of the body, not of `config` | This document's. `MermaidConfig` is generated from mermaid's schema, and this leaves it as it is |
| 15 | Custom components | Defined in the source or in a library the host gives by name, with props and slots, and drawn from that definition | This document's, from the owner's comment at 22:52 that components be "defined in the file or separately (think a workspace has a set of components that are predefined)". STM runs no JavaScript, so it cannot draw the project's real component |
| 16 | Styles and components from the host | A render takes the host's presets and libraries as files, by name, and STM opens none itself | The owner's, 23:00: "when sTM renders we should be able to provide additional files to help render styles + components" |
| 17 | How far a style reaches | A top-level `style` reaches everything. A component's `style` reaches the component and what is under it, and nothing above or beside it | The owner's, 23:03: "Styles defined in the library top level would apply everywhere, styles in a component apply to it and any sub component. styles in a compoent do NOT apply above to parents or peers" |
| 18 | Which state a render draws | The state `RenderOptions.State` names, and every state in a row without it | This document's. `AnimationOptions.Ending` chooses an ending the same way, and `FrameAtStep` counts animation steps, which a source without an `animation:` block has none of |
| 19 | A scalar's source text | A mode of `YamlReader` that keeps every plain scalar as its text | This document's. `YamlReader.ResolvePlain` makes values of `1.50`, `true`, `null` and `~`, and a text is shown as written |
| 20 | Where the type's code lives | In the core, in a folder of its own outside `Diagrams`, with a module that `Mermaid.CoreModules` lists, as decision 29 has it | This document's. The animation's hooks on `DiagramModuleBase` and `DiagramRenderContext` are internal, so a module in another project cannot animate |
| 21 | A dimmed layer | An element of its own, `.overlay`, which holds the dialog | This document's. A box paints only its own area, and the subset has no pseudo-element |
| 22 | The file extension | `.mockup` | This document's. It is the type's name, and `.proto`, the placeholder before it, is Protocol Buffers' |
| 23 | The engine's code name | PickwickTriplets, with the class prefix `Pwt` | The owner's, Dec 17: the name at 00:22, chosen from four on a card, and the prefix after it, as "PwtBox PwtFlex PwtTable". `config.layout` stays `mockup`, as decision 2 has it |
| 24 | Built-in components | A library of about twenty, with Material Design 3's names and parts, drawn by STM's own presets | The owner's, Dec 17, 02:42, chosen from three on a card as "Material names, STM looks" |
| 25 | A mockup in mermaid.js | A mermaid.js host that registers STM's npm package draws a mockup in a `mermaid` fence, as STM's own entry points do since decision 29. The `.mockup` file type and the `mockup` fence stay | The owner's, Dec 17: "When the mockup engine is complete, will I be able to emit just that as a library so it can be pulled into mermaid.js and a user that wanted to could use it?", and then "Can you write up an issue for this and queue it." The package is ipjohnson/SplashTheMusical#851 |
| 26 | What an agent writes by habit | Four kinds of it are part of the language: HTML's semantic tags, familiar CSS (`display: block` and `inline-flex`, `em` and `rem`, `margin: auto` and simple grids), looks-only properties drawn as near as the subset can with a warning, and runs of text inside a line | The owner's, Dec 17, "All four" on a card. A trial of that day wrote two screens from this design, and each drew on the first try, but its agents wrote these four from habit and the subset refused them. `margin: auto` closes the open question of auto margins |
| 27 | Filling a screen in | `walk` plays the controls in the order a person uses them and types their values, at a person's pace. `value: auto` and a set given as a number of rows make up values, and a host gives data sets by name | The owner's, Dec 20, 2026. Shown that `walk` refused a settings form, 12:26: "It seems like there is a clear flow. Let's chat about how we can make things easy to automate and fill data, or even have it pick values and populate for you", then "All four, folded into the plan" on a card, and after it: "make sure that we have a plan for text entry, navigation and highlighting at human pace not agent speed". The parts of [A walk](#a-walk), [Pace](#pace) and [Values STM makes up](#values-stm-makes-up) are this document's. Decision 7 stands: typing and pressing are drawn, and nothing behaves |
| 28 | A second way to write the tree | `html`, a block of HTML in place of `body`, read into the same elements, and written back in the form the source chose | The owner's, Dec 23, 2026: "we can write yaml now but we should be able to do raw html". The parts of [The html form](#the-html-form) are this document's, from ipjohnson/SplashTheMusical#1053 |
| 29 | A mockup in a `mermaid` fence | `Mermaid.CoreModules` lists the type's module, so `Mermaid.Default` and every host of it draw a mockup in a `mermaid` fence, as they draw an OpenAPI spec. `Mockup.Default` is `Mermaid.Default` | The owner's, Dec 27, 2026, "Add it to CoreModules" on a card, after a mockup in a chat's `mermaid` fence was refused with "No diagram type detected" and the owner called that wrong. Decision 4's file type stays. Until then this document had read decision 4 as keeping the type out of `Mermaid.Default`, which the owner had not said |

## An example

```yaml
---
title: Plans
animation:
  steps:
    - label: The list is empty at first
      state: Empty
      callout: { at: new, text: The only action on the page }
    - label: New plan opens a dialog over the list
      state: Dialog
      focus: dialog
    - label: The plan joins the list
      state: List
---
mockup
canvas: { width: 720 }
states: [Empty, Dialog, List]
data:
  plans:
    - { name: Ship the editor, steps: 12 of 14, status: ok }
    - { name: Delete version 1, steps: 3 of 20, status: warn }
style: |
  .board { padding: 16px; gap: 12px }
  .num { text-align: right; color: var(--muted) }
  .state-empty table { display: none }
  .state-list .empty, .state-dialog .empty { display: none }
body:
  - .toolbar:
      - h2: Plans
      - .spacer:
      - button#new.primary: New plan
  - .board:
      - p.empty.muted: No plans yet. Start one with New plan.
      - table:
          - tr:
              - th: Plan
              - th.num: Steps
          - tr:
              each: plans
              class: $status
              children:
                - td: $name
                - td.num: $steps
  - .overlay:
      in: Dialog
      children:
        - div#dialog.dialog:
            - h3: New plan
            - input: { placeholder: Name }
            - .row:
                - .spacer:
                - button: Cancel
                - button.primary: Create
```

The source has three states. The table is hidden in Empty, the note is hidden in the other two, and the overlay with
its dialog is drawn only in Dialog. The animation plays the three as a tour.

Drawn by `stm render --state` in `wireframe`, the three states are these. Each picture is the canvas at 720 px wide,
drawn at twice its size, and all three have the same height. They are drawn from the body without the front matter,
as a reader who flips the tabs sees each state.

**Empty**

![The Plans screen in the state Empty: a toolbar with the title Plans and the button New plan, and under it the note "No plans yet. Start one with New plan."](mockup/empty.png)

**Dialog**

![The Plans screen in the state Dialog: the list of two plans under a dimmed layer, and over it a dialog titled New plan with a Name field and the buttons Cancel and Create](mockup/dialog.png)

**List**

![The Plans screen in the state List: the toolbar, and a table of two plans, Ship the editor in green with 12 of 14 steps, and Delete version 1 in amber with 3 of 20 steps](mockup/list.png)

`stm mockup --check` of the example gives one warning, `LowContrast` on the amber text of Delete version 1, which
ipjohnson/SplashTheMusical#1068 tracks.

## The file

A file has three parts, in Mermaid's order:

1. **The front matter**, optional, between two `---` lines. It is YAML, read as every type's is.
2. **The keyword line**, `mockup`. It is the type's detector, as `kanban` is a kanban board's.
3. **The body**, which is one YAML mapping to the end of the file.

| Front matter key | Meaning |
|---|---|
| `title` | The picture's title, as for every type. It is drawn centred over the canvas in 18 px text of the canvas's font and colour, in a band 32 px tall above it |
| `config` | The config keys every type takes, such as `layout`, `fontFamily` and `themeVariables`. `layout` is `mockup` when it is left out, and no other value is accepted for this type |
| `animation` | The animation block of [docs/animation.md](animation.md), with the additions under [Animation](#animation) |

Other front matter keys are dropped without an error, as today.

**The file type.** A mockup is not one of mermaid.js's diagram types, and STM reads it as one of its own, as it reads
an OpenAPI spec. `Mermaid.Default` detects the keyword, so a mockup draws in a `mermaid` fence of any host of STM, as
decision 29 has it. The type also has the file extension `.mockup`, and `stm mockup` and the registry's options of
`stm render` read only a file of that name. STM reads no Markdown, so the fence name is a host's. The name this design
gives a host is `mockup`, besides `mermaid`. `Mockup.Default` is `Mermaid.Default`, kept for the hosts that name it.

**In mermaid.js.** A mermaid.js host that registers the npm package `splash-the-musical-mermaid` draws a mockup in a
`mermaid` fence, as decision 25 has it. It is a second way to draw the same source, so the `.mockup` file type and the
`mockup` fence stay. [In mermaid.js](#in-mermaidjs) says how a host registers it and what differs there.

**Where the code lives.** The type's parser, styles and renderer are in the core, in a folder of their own outside
`src/SplashTheMusical/Diagrams`. Its module is an `IDiagramModule` that `Mermaid.CoreModules` lists, so
`Mermaid.Default` detects the keyword. `Mockup.ModuleWith` gives a module with a host's registry, which a host adds to
its own `Mermaid`.

- The module is in the core because it animates. The hooks an animated type overrides on `DiagramModuleBase`, and
  the drawings it reaches through `DiagramRenderContext`, are internal.
- `GrammarHeaderTests` reads the parsers under `src/SplashTheMusical/Diagrams` only, so this parser needs no
  upstream grammar line and the test needs no exception.
- `tools/swim/mockup.swim.json` holds the type to InauguralSwim's subset in TypeScript and Dart. Its units are the
  layout project, the core and the probe `tests/SplashTheMusical.Tests/Transpile/Mockup`. The core is whole because
  `Mockup.Default` is a `Mermaid`, and `Mermaid.CoreModules` names every diagram type.
- CI's `swim-mockup` job runs `mise run swim-mockup`, which is `tools/swim/mockup.sh`. It runs `swim check`, writes the
  TypeScript, compiles it with tsc, and renders each case of `corpus/mockup` and each of its states through the
  TypeScript with node. Each SVG must be the one in `tests/SplashTheMusical.Tests/Transpile/mockup-probe.txt`, byte
  for byte. `MockupProbeTests` holds that file to .NET, and `mise run probe` rewrites it. The Dart is checked and not
  run.

## The body

| Key | Holds | Needed |
|---|---|---|
| `body` | The element tree, a list of [elements](#elements) | Yes, or `html`, except in a [library](#libraries) |
| `html` | The element tree as HTML, usually a `\|` block scalar, as [The html form](#the-html-form) gives. A source has `body` or `html`, and both are a problem | In place of `body` |
| `style` | CSS text, usually a `\|` block scalar, as [Styles](#styles) gives | No |
| `preset` | The name of the [preset](#presets). `wireframe` when left out | No |
| `canvas` | `width` in pixels, 800 when left out, and `height`, which is the content's height when left out | No |
| `states` | The names of the [states](#states), in tab order. The first is the default | No |
| `data` | Named data sets, each a list of mappings, a mapping or a number of rows to make up, as [Data](#data) gives | No |
| `fill` | `auto`, which gives every `input`, `select` and `textarea` with no `value` a value STM makes up, or `{ seed: 3 }`, which does the same with another set of values, as [Values STM makes up](#values-stm-makes-up) gives | No |
| `components` | The source's own components, as [Components](#components) gives | No |
| `use` | The names of the component libraries the source uses, as [Libraries](#libraries) gives | No |

A key outside this table is a problem.

The root box is the canvas. It is a flex column as wide as `canvas.width`, it holds the elements of `body` or `html`,
and `:root` selects it.

## Elements

An element is one entry of a list: a mapping with a single key.

```yaml
- div.card: Draft the plan          # text
- div#main.board.wide:              # children
    - h2: Backlog
    - div.card: Draft the plan
- input: { placeholder: Search }    # attributes
- hr:                               # nothing
```

**The key** is `tag#id.class.class`. The tag comes first, then at most one `#id`, then any number of `.class`. A key
that starts with `.` has the tag `div`, so `.card` is `div.card`. A key with an id writes its tag, because YAML reads
a `#` after a space as a comment. An id is unique in the source. An element that repeats takes no id, because each
copy would carry it: an id under an `each` or in a component's `body` is a problem that says to write a class. A tag,
an id and a class are CSS identifiers.

**The value** is one of four forms:

| Value | Meaning |
|---|---|
| A scalar | The element's text |
| A list | The element's children, or its text as runs, as [Text inside a line](#text-inside-a-line) gives |
| A mapping | The element's attributes, from the table below |
| Nothing | An empty element |

An element has text or children, never both. A text with a bold word in it is a list of runs.

| Attribute | On | Meaning |
|---|---|---|
| `text` | Any element that takes text | The text, when the element also needs another attribute |
| `children` | Any element that takes children | The children, when the element also needs another attribute |
| `style` | Any | Declarations for this element alone, as HTML's `style` attribute |
| `class` | Any | More classes, separated by spaces. It may hold `$field` |
| `in` | Any | The states the element is drawn in, a name or a list. It is short for a `display: none` rule in every other state |
| `each`, `if` | Any | A repeat and a condition, as [Data](#data) gives |
| `slot` | A child of a component's use | The name of the slot the child goes to, as [Components](#components) gives |
| `colspan` | `th`, `td` | The number of columns the cell spans |
| `value`, `placeholder` | `input`, `select`, `textarea` | The text the control shows, and the text it shows dimmed when it has no value. `value: auto` is a value STM makes up, as [Values STM makes up](#values-stm-makes-up) gives. A select with `option` children takes neither, and shows its selected option |
| `type`, `checked` | `input` | `text`, the default, `email`, `tel`, `number`, `date`, `password`, `search`, `url`, `checkbox` or `radio`, and whether a checkbox or a radio is on. `email`, `tel`, `number`, `date`, `search` and `url` draw as `text`, and the first four tell `value: auto` what to make up. `password` draws its value as one dot for each character |
| `selected` | `option` | `true` on the option its select shows. Without it the select shows its first option. Two selected options of one select are a problem |
| `value`, `max` | `progress` | How far the bar is filled: `value` over `max`, held between 0 and 1. Each is a number, `value` from 0 and `max` above 0. `max` is 1 when left out, as in HTML, and a bar without `value` is empty |
| `open` | `details`, `dialog` | `true` or `false`. An open details shows its children, and a closed one only its `summary`. A dialog is drawn only when it is open |
| `name` | `icon` | The icon's name, as the host's `IIconProvider` knows it. A scalar value is the name too: `- icon: search` |
| `alt` | `img` | The words the placeholder shows |
| `href` | `a` | Where the link goes. It is kept and written back, and draws nothing, because a mockup follows no link |

**The tags.** A tag is a name with a default style and one of the behaviours below. An unknown tag is a problem
that lists the tags. A name that starts with a capital letter or holds a hyphen is not a tag. It is a
[component](#components), which a source or a library defines.

HTML's semantic tags are tags here because an agent writes them by habit, as decision 26 has it. Each behaves as
`div` or `p` does, with the default style HTML gives it. None adds a layout rule.

| Tag | Behaviour | Drawn as |
|---|---|---|
| `div` | A box. It holds text or children | Nothing of its own |
| `p`, `h1` to `h6` | A box that holds text, as runs or as one scalar | The text, wrapped to the box's width. A heading is bold, at 28, 22, 17, 15, 14 and 12 px from `h1` to `h6` |
| `pre` | A box that holds text or children, as `div`. Its text is written as a `\|` block scalar | Its text in `--mono` with `white-space: pre`: each line where it is written, with its spaces kept, and no line wrapped. A `code` under it inherits both |
| `header`, `nav`, `main`, `section`, `aside`, `footer`, `article` | A box, as `div` | Nothing of its own |
| `label`, `span`, `a`, `strong`, `b`, `em`, `i`, `u`, `s`, `mark`, `small`, `code`, `kbd` | A box that holds text or children, as `div`. Inside a line of runs, a run and not a box | Its text in HTML's default style: bold for `strong` and `b`, italic for `em` and `i`, underlined for `u`, struck through for `s`, black on yellow for `mark`, 12 px for `small`, `--mono` for `code` and `kbd`, and underlined in `--accent` for `a` |
| `blockquote`, `figure` | A box, as `div` | Nothing of its own, with HTML's margin of `1em 40px` |
| `figcaption`, `form` | A box, as `div` | Nothing of its own. A `form` submits nothing |
| `fieldset` | A box, as `div` | HTML's frame: a border of 2 px in `--border`, the margin `0 2px` and the padding `0.35em 0.75em 0.625em`. Its legend stands on its top border, as [A fieldset's legend](#a-fieldsets-legend) gives |
| `legend` | The title of a fieldset, a box that holds text or children. Only as the first child of a `fieldset` | HTML's padding of `0 2px`, on the fieldset's top border, which is broken behind it |
| `details` | A box, as `div`, whose first child is a `summary`. A details without one is a problem | Its summary, and its other children only when it has `open: true`. A closed details draws them in no state, whatever its rules say |
| `summary` | The line a details always shows, a box that holds text or children. Only as the first child of a `details` | A triangle before its first line, in its text colour and half its font size wide and tall, that points right when its details is closed and down when it is open. It ends 0.3 em before the content box, in the left padding of 1 em the summary has |
| `dialog` | A box, as `div`, where it stands in the tree. Only with `open: true` is it drawn | The preset's `.dialog`. Put it in an `.overlay` to draw it over the screen |
| `ul`, `ol` | A list, a box as `div` whose children are `li`. It holds no text | Its items, with a left padding of 24 px in which their markers stand |
| `li` | An item of a list, a box that holds text or children, as `div`. Only in a `ul` or an `ol` | A bullet before its first line, or in an `ol` its number and a full stop, in the padding of its list. `list-style-type` sets the marker. The marker and a space after it end at the top left of the item's content box, in the item's font and colour and never underlined. An item that is not displayed takes no number |
| `button` | A box that holds text or children | The preset's button |
| `input`, `select`, `textarea` | A control. It holds no text. A select may hold `option` children and the others hold none | The preset's field, check box, radio or select, with its `value` or `placeholder`, or a select's selected option |
| `option` | A choice of a select, which holds its text alone. Only in a `select` | Nothing of its own. Its text is the value the select shows when it is the selected option, or the first |
| `progress` | A progress bar. It holds neither | A track in `--border`, filled from the left to `value` over `max` in its text colour, `--accent` |
| `img` | A placeholder. It holds neither | A box with crossed lines and its `alt`. STM never fetches an image |
| `icon` | An icon. It holds neither | The host's icon of that name, in the text's colour |
| `hr` | A rule. It holds neither | A line across its parent |
| `br` | A line break. It holds neither. Only inside a line of runs, as [Text inside a line](#text-inside-a-line) gives | The end of its line |
| `table`, `caption`, `thead`, `tbody`, `tfoot`, `tr`, `th`, `td` | The parts of a [table](#tables) | A caption, row groups, rows and cells. A caption's text is centred |
| `slot` | A place for the children of a use. Only in a component's `body`, as [Components](#components) gives | What the use gives it |

**Controls, images and icons.** Each has a size of its own, which the tags' defaults under every preset give and a
rule may change. Neither its value nor its alt sizes it.

| Element | Width and height | Drawn inside the box |
|---|---|---|
| `input`, `select` | 200 by 32 px | The value, or the placeholder at half the text's opacity, on one line in the middle, cut with an ellipsis. A select has a chevron at its right. An input of type `password` shows a dot for each character of its value. The other text types show their value as written |
| `input` of type `checkbox` or `radio` | 16 by 16 px, with `flex: none` | A check mark, or a dot, in the text's colour when it is checked |
| `textarea` | 300 by 80 px | The value or the placeholder, wrapped from the top, as many lines as fit |
| `progress` | 160 by 16 px, with a radius of 8 px | Its content box filled from the left to `value` over `max` in the text's colour, inside the content box's corners |
| `img` | 160 by 120 px | Its two diagonals and its alt in the middle, in the text's colour |
| `icon` | 20 by 20 px, with `flex: none` | The icon, fitted to the content box, in the text's colour |

A control and an img have `min-width: 0` and `min-height: 0`, so a row that is too narrow shrinks them as it shrinks
a box. `wireframe` gives the fields a border and a padding, a check box and a radio their outline, a checked one the
accent's fill, and an img the surface's background and the muted colour. An icon's name is the one the host's
`IIconProvider` knows, such as `mdi:magnify` for an Iconify pack. A name without a colon that the host does not know
is looked up again in Material Symbols, so `add` is `material-symbols:add`, which the `stm` command carries. A name the
host lacks either way draws mermaid's unknown icon, and is the warning `UnknownIcon` with the element's line.

**Text in YAML.** A text is shown as it is written in the source, so `1.50` shows `1.50` and `true` shows `true`.
The body is read in a mode of `YamlReader` that keeps every plain scalar as its text, where the front matter's mode
resolves it with `ResolvePlain`. So `null` and `~` are texts too, and only a key with no value is an empty element.
The parser reads the numbers and the booleans it expects, such as `canvas.width`, `colspan` and `checked`, from
their text. Four cases need quotes:

- A text with `: ` in it, such as `"Due: tomorrow"`, or that ends in `:`.
- A text with ` #` in it, because YAML starts a comment there.
- A text that starts with one of `[ ] { } , * & ! | > % @` or a backtick, or with `- `, `? `, `: ` or a quote.
- A text that is empty, written `""`.

The first and the third, left unquoted, are a problem that names the text and gives it quoted, such as `The text
'Due: tomorrow' has ': ' in it, which YAML reads as a key and its value, so it needs quotes. Write "Due: tomorrow".`
A value that starts with `[` or `{` and closes at its end is the list or the mapping it looks like. The other two are
not problems: YAML reads ` #` and what follows as a comment, which a source may write after any value, and an
element with nothing after its key is empty.

### A fieldset's legend

A fieldset's first child may be a `legend`, which stands on the fieldset's top border as a browser draws it. The
corpus holds STM's boxes to Chromium's.

- **Its place.** The legend is as wide as its content, up to the width of the fieldset's content box, and stands at
  the start of that box. Its top edge is the fieldset's top edge, and a legend shorter than the top border is centred
  on the border. Its top margin is not used, as in Chromium.
- **The content.** What follows the legend starts below the legend and its bottom margin, or below the top border
  when that is taller, and then below the fieldset's top padding. The legend is not one of the fieldset's items, so
  `gap` and `flex-direction` place the others alone.
- **The border.** The fieldset's background and border start halfway down the legend, and the top border is not
  drawn behind the legend's border box. A fieldset is never narrower than its legend with its frame.
- **Problems.** A `legend` that is not the first child of a `fieldset`.

### Text inside a line

A text with a bold word, an italic word, a link, code, a key or small text in it is a list of runs. A scalar of the
list is a run of the element's own text. An element of the list is a run in its tag's style, and a `br` ends the line.

```yaml
- p:
    - Ship the editor by
    - strong: Friday
    - ", then read"
    - a: { href: /notes, text: the notes }
    - .
- li:
    - Run
    - code: mise run check
    - before you push.
- p: [Press, kbd: Ctrl+S, to save., br:, mark: Unsaved, changes are lost.]
```

The first draws "Ship the editor by **Friday**, then read the notes." as one wrapped paragraph, with "the notes" as a
link. The last draws "Press Ctrl+S to save." on one line and "Unsaved changes are lost." on the next, with "Unsaved"
on yellow.

- **When a list is runs.** The list of a `p` or a heading is always runs. The list of any other element is runs when
  one of its items is a scalar, and its children otherwise. So an `li` of a scalar and a `code` is one line, and a
  `.row` of two `span` elements is still a row of two boxes.
- **A run is never a box.** It has no size, no padding, no border, no margin and no background. A line breaks inside
  a run at a space, and between two runs where a space joins them.
- **A run's key** is `span`, `strong`, `b`, `em`, `i`, `u`, `s`, `mark`, `a`, `small`, `code` or `kbd`, with any
  number of classes, as `strong.warn: late`. Each has the style the tags' defaults give it as a box. A run has no id,
  because an animation's target is a box. Another tag in a line is a problem that says a box is not drawn inside a
  line, and to give it a line of its own or to make the parent a `.row`.
- **A `br`** is a run with no value, `- br:`. The line ends there and the next run starts a line, with no space
  on either side. Two make an empty line between them, as tall as the element's line. A `br` at the end starts no
  line. A `br` takes no text, and a `br` outside a list of runs is a problem that gives the list it goes in.
- **A run's value** is its text, or a list of runs for a run inside a run, as `- a: [Read, { strong: more }]`. An
  `a` also takes the mapping of `text` and `href`. A run takes no other attribute. `$field` reads a row or a prop in
  a run's text, as in any text.
- **A run takes seven properties**, from the cascade and from the element and the run around it: `color`,
  `font-family`, `font-size`, `font-weight`, `font-style`, `text-decoration` and `background`. A run's background
  is not inherited. It is drawn behind the run's glyphs on each line, as wide as they are and as tall as its font's
  ascent and descent, as CSS paints an inline box, so a `mark` is black on yellow behind its words alone. A rule that gives a run another
  property, such as a preset's `.badge` with its padding, is drawn without it, with the warning `Approximated`. The
  element's `line-height`, `text-align`, `white-space`, `text-overflow`, `text-transform` and `letter-spacing` hold
  for the whole line.
- **Runs are joined with one space**, because YAML drops the spaces at either end of a plain scalar. No space goes
  before a run that starts with `.`, `,`, `;`, `:`, `!`, `?` or `)`, and none after a run that ends with `(`. A word
  is not split between two runs. A run that starts with `,` or `!` is quoted, as Text in YAML under
  [Elements](#elements) says, and the problem of an unquoted one gives it quoted.
- **A line is as tall as CSS's line box.** A run with a larger `font-size` makes its line taller, as Chromium does,
  and the corpus holds it to Chromium's.
- **It is drawn as one `text` for each line**, with a `tspan` for each part of a run on that line, so both SVG outputs
  and flutter_svg draw it. An `a` is underlined for each part. A run's background is a `rect` for each line, drawn
  before the line's `text`.

The block list above needs no quotes but for a run that starts with a comma. The same list in the flow style,
`- li: [Run, code: mise run check, before you push.]`, holds a single-pair mapping inside a flow sequence, which
`YamlReader` reads as js-yaml does.

`MockupTexts` measures a text of runs as segments, each in its run's font, and breaks it at the spaces of the whole
line, so a line ends inside any run and a word that spans two runs stays whole. A `br` is a line break in the text,
in no segment, and the text wraps between two of them as it wraps a text without one, so `white-space: nowrap` keeps
its breaks. A line's height is CSS's line box:
the most that the element's own font and each run on the line, with the runs around it, need over and under the
baseline, each with its own `line-height`. Chromium's page writes the runs as inline elements in a block of their own
inside the element, which is the line's anonymous flex item.

### Kept spaces

`white-space: pre`, which a `pre` has, keeps a text's spaces and line breaks, and wraps no line. A `|` block scalar
gives a text its lines as written, with the indentation past the block's first line kept:

```yaml
- pre: |
    def deploy(plan):
        if plan.ready:
            ship(plan)   # now

        return plan
```

- **Each line break is a line.** One at the end of the text starts no line, as in CSS, so the line break a `|` block
  ends with draws nothing. Two in a row make an empty line, as tall as the element's line.
- **Each space is kept**, at either end of a line too, and takes its width. A tab is spaces up to the next column of 8,
  which is CSS's `tab-size` in a monospaced font. A carriage return is dropped.
- **No line wraps.** The text's box is as wide as its widest line, and a line wider than its parent overflows it, as
  `nowrap` does. An ellipsis cuts a line as it cuts a `nowrap` text.
- **A text of runs keeps its spaces too.** The element's `white-space` holds for the whole line, as the other text
  properties do, and a `br` keeps the spaces on either side.
- **It is drawn without a space in any `text`.** Each part of a line that a run of two spaces or more, or the line's
  start, comes before is a `tspan` at its own `x`, so no viewer collapses the spaces.

`MockupTexts` keeps the spaces when it adds the text, and a kept line break is a break inside its part's segment.
Chromium gives each kept line break a box of no width, which the oracle does not list.

### The canonical form

`Mermaid.Write` and `stm parse` write a mockup as one canonical source, and `MockupWriter` is its code:

- The keyword line, then the body's keys in the order of the table under [The body](#the-body). A key that holds its
  default, such as `preset: wireframe` or a canvas 800 px wide, is left out.
- A source that wrote `html` is written in the html form, as [The html form](#the-html-form) gives, and one that wrote
  `body` in the YAML form. A reader of their own source finds the form they chose.
- `style` is a `|` block scalar, with `|-` or `|+` where the text ends in no line break or in more than one. A text
  that a block scalar would not give back, such as one whose first line starts with a space, is double-quoted.
- An element without children is one line: `- hr:`, `- p: Text`, `- icon: search`, or its attributes in the flow
  style, as `- input: { placeholder: Name }`. A text with a line break that is its element's one attribute is a `|`
  block scalar under its key, as `style` is, so a `pre` is written as its lines. An element with children has its attributes on the lines under its key,
  then `children:`. Its classes are all in the key, and the attributes follow the order of the table of attributes.
- A text of runs is a list in the block style, one run on each line, with a run written as a text or an element
  without children is.
- A text is plain where YAML reads it back as written, and double-quoted otherwise. That is the four cases above, a
  text with a space at either end or a control character, and in the flow style a text with `,`, `[`, `]`, `{` or `}`.
- Comments are not kept.

## The html form

The tree may be written as HTML, under the key `html` in place of `body`, as decision 28 has it. The other keys stay
YAML. The HTML holds the same elements, attributes and styles as the YAML tree, and draws the same boxes.

```yaml
mockup
canvas: { width: 720 }
states: [Empty, List]
data:
  plans:
    - { name: Ship the editor, steps: 12 of 14, status: ok }
html: |
  <style>
    .board { padding: 16px; gap: 12px }
  </style>
  <header class="toolbar">
    <h2>Plans</h2>
    <button id="new" class="primary">New plan</button>
  </header>
  <main class="board">
    <p class="empty muted" in="Empty">No plans yet. Start one with <strong>New plan</strong>.</p>
    <table in="List">
      <tr><th>Plan</th><th class="num">Steps</th></tr>
      <tr each="plans" class="$status"><td>$name</td><td class="num">$steps</td></tr>
    </table>
  </main>
```

- **The reader.** `HtmlReader` reads what an author writes by hand: void elements, quoted, unquoted and valueless
  attributes, the end tags HTML lets an author leave out, such as those of `p`, `li`, `td`, `th`, `tr` and `option`,
  comments and character references. A problem of the HTML itself, such as an element with no end tag, has the code
  `Html`.
- **Tags.** The tags are those of [Elements](#elements). A tag's name is read in any case, so `<DIV>` is a `div`. A
  name that starts with a capital letter or holds a hyphen is a [component](#components) and keeps its case, as
  `<PlanCard>`, so `<Button>` is the component Button and `<button>` the tag. A tag written all in capitals, as
  `<BUTTON>`, is the tag. A name with a `#` or a `.` is a problem, because an id and classes are attributes.
  `<script>`, `<template>` and `<noscript>` are a problem, because a mockup runs no script, as decision 7 has it.
- **Attributes.** `id` and `class` give the id and the classes. The others are those of the table under
  [Elements](#elements), with their names in any case: `style`, `in`, `each`, `if`, `slot`, `value` and the rest. A
  flag, `checked`, `selected` or `open`, written alone, empty or as its own name, is `true`. `in` holds the names of
  states separated by spaces, as `in="List Dialog"`. A state whose name has a space is named by the slug of its
  class, as `in-review` for In review. `text` and `children` are not attributes here, because an element's content
  is between its tags.
- **Styles.** Each `<style>` block joins the source's `style`: its rules come after those of the key `style`, in the
  order the blocks are written. A line break after `<style>` and the spaces before `</style>` are not part of the
  text. A `style` attribute is read as the YAML form's.
- **Text.** Each run of white space is one space, and a text has none at either end, as HTML shows it. A `pre` keeps
  its text as written, but for a line break just after `<pre>`, which HTML drops too. A text beside inline tags,
  `span`, `strong`, `b`, `em`, `i`, `u`, `s`, `mark`, `a`, `small`, `code`, `kbd` and `br`, is a line of runs, as
  [Text inside a line](#text-inside-a-line) gives, and so is every tag of a `p` or a heading. Two runs are joined as
  the YAML form joins them: with one space unless the second starts with punctuation, whether or not the HTML has a
  space there. A text beside boxes is wrapped in a `span`, with the inline tags beside it. Tags with no text beside
  them are boxes, so a `.row` of two `span` elements is a row of two boxes.
- **Controls.** A `textarea`'s text is its value, and an `icon`'s text its name, as `<icon>search</icon>`. A text and
  the attribute too are a problem. A `select` holds `option` elements, and the others of
  [Controls, images and icons](#elements) hold nothing.
- **Components.** A use's attributes are its props, but for `id`, `class`, `style`, `in`, `each`, `if` and `slot`,
  as in the YAML form. A prop's name keeps its case. A use's text is the prop `text`, as `<Chip>Blocked</Chip>`, and
  its elements are its children, which `slot` sends to a slot. A component's definition under `components` stays
  YAML.
- **Problems** are at their place in the HTML, the line and the column of the `<` of a tag or of the first character
  of an attribute, its value or a text, with the code the YAML form gives the same problem.
- **Writing it back.** `Mermaid.Write` writes the html form: `html` as a `|` block with a `<style>` block of the
  source's `style` first, then each element on a line of its own, its children one step in, and its text or its runs
  on its line. A `style` whose text holds `</style>` is written as the key `style`. Comments, the case of a tag and
  the end tags left out are not kept.
- **Left out.** A whole file of HTML with no YAML around it, with the settings in `<meta>` tags and the data in a
  `<script type="application/json">` block, is not read.

`corpus/mockup/html` holds the html twin of a set of the corpus's cases, and `MockupCorpusTests` holds each to the
boxes and the SVG of its case.

## Styles

`style` holds CSS as CSS is written: rules of selectors and declarations, and `/* comments */`. The rules apply after
the preset's, so a rule of the source wins over a rule of the preset with the same specificity. Specificity, the
cascade and inheritance are CSS's.

### Selectors

| Selector | Example |
|---|---|
| A tag, a class, an id, and any compound of them | `td`, `.card`, `#main`, `button.primary` |
| A descendant and a child | `.board .card`, `.toolbar > button` |
| `:root` | The canvas, which carries the state's class |
| `:scope` | In a component's `style`, the root of the component. It compounds, so `:scope.selected` is the root of a use with that class |
| `:first-child`, `:last-child`, `:nth-child(odd)`, `:nth-child(even)` | `tr:nth-child(even) td` |
| `:not()` of a compound selector | `.item:not(.selected)` |
| An input's type, and whether it is checked | `input[type=checkbox]`, `input[type=password]`, `input[type=radio][checked]`, `input:not([type=radio])` |
| A list | `.a, .b` |

A selector with `:hover`, `:focus`, `:focus-visible`, `:active` or `:visited` names a moment a picture does not show.
Its rule matches nothing, with the warning `Approximated`. Every other selector, every at-rule and `!important` is a
problem.

`MockupCssReader` reads the CSS text into rules of `MockupSelector`, and `MockupCascade` matches them, with the rule of
a component's reach. They are apart from `CssSelector` and `CssMatcher`, which hold the selectors STM writes into an
SVG. None of the source's CSS is written to the SVG as text: it is resolved to boxes and paint, so `CssDeclaration`'s
allowlist stays as it is.

### Properties

Every box is a flex container, and its default is a column. A box sizes as `box-sizing: border-box`.
These defaults sit below every rule of the preset and of the source, as a browser's own stylesheet does, so `.row`
alone makes a box a row.

| Group | Properties | Values |
|---|---|---|
| Flex container | `display`, `flex-direction`, `flex-wrap`, `justify-content`, `align-items`, `gap`, `row-gap`, `column-gap` | `display` is `flex`, `block`, `inline-flex`, `inline-block`, `grid` or `none`, as [Display](#display) gives. `flex-direction` is `column`, the default, or `row`. `flex-wrap` is `nowrap` or `wrap`. `justify-content` is `flex-start`, `center`, `flex-end`, `space-between`, `space-around` or `space-evenly`. `align-items` is `stretch`, `flex-start`, `center` or `flex-end` |
| Flex item | `flex`, `flex-grow`, `flex-shrink`, `flex-basis`, `align-self` | As CSS, with `flex` as a number, `none`, `auto` or the three values |
| Grid | `grid-template-columns`, `grid-column` | As [Grids](#grids) gives. A grid takes `gap`, `row-gap`, `column-gap` and `align-items` as a flex container does |
| Size | `width`, `height`, `min-width`, `min-height`, `max-width`, `max-height` | A length, a percentage or `auto` |
| Space | `padding` and `margin`, with their four sides | A length, one to four values. A margin may also be `auto`, as [Auto margins](#auto-margins) gives. Margins do not collapse |
| Box model | `box-sizing` | `border-box`, which every box is. `content-box` is a problem |
| Position | `position`, `top`, `right`, `bottom`, `left`, `inset`, `z-index`, `transform` | `position` is `static`, `relative` or `absolute`. An offset is a length or a percentage, and `inset` takes one to four of them for the sides, as `padding` does. `transform` is `none`, or `translate()`, `translateX()` and `translateY()` of lengths and percentages of the box's own size, which move the box where it is drawn and move no other box. Every other transform function is approximated |
| Clip and hide | `overflow`, `visibility` | `visible` or `hidden` |
| Paint | `background`, `background-color`, `opacity`, `border` with its sides and its `-width`, `-style` and `-color`, `border-radius` and the four corners' `border-top-left-radius` to `border-bottom-left-radius`, `box-shadow`, `outline` with its `-width`, `-style` and `-color`, `outline-offset` | A colour. A border's style is `solid`, `dashed`, `dotted` or `none`. A radius is a length or a percentage, and `border-radius` takes one to four of them for the corners from the top left, as `padding` takes its sides. A percentage is of the width across and of the height down. A shadow is an x offset, a y offset, an optional spread that grows the outline, and a colour. A blur, `inset` and a second shadow are approximated. An outline is a border's value, drawn outside the border box at `outline-offset` with the box's radii, and it moves no box |
| Text | `color`, `font-family`, `font-size`, `font-weight`, `font-style`, `line-height`, `text-align`, `white-space`, `text-overflow`, `text-transform`, `text-decoration`, `letter-spacing` | `white-space` is `normal`, `nowrap` or `pre`, as [Kept spaces](#kept-spaces) gives. `text-overflow` is `clip` or `ellipsis`. `text-transform` is `none` or `uppercase`. `text-decoration` is `none`, `underline` or `line-through`. `letter-spacing` is `normal` or a length, which may be below 0 |
| List | `list-style`, `list-style-type` | `disc`, the default of a `ul`, `decimal`, the default of an `ol`, or `none`. It is read on the `li` and inherits from its list, as CSS's does |
| Table | `table-layout`, `vertical-align` | `auto` or `fixed`, and `top`, `middle` or `bottom` on a cell |

- **Lengths** are `px`, `em` and `rem`, and `0` needs no unit. An `em` is the element's `font-size`, and in
  `font-size` itself the parent's. A `rem` is the canvas's `font-size`, which is 16 px unless a rule sets it, and
  `wireframe` and `clean` set it to 14 px. Both are resolved to pixels before layout, as CSS resolves them, so
  `padding: 1.5rem` is 21 px under `wireframe`. Percentages are of the parent, where the table allows them.
  Viewport units and `calc()` are problems.
- **Colours** are hex, `rgb()` and `rgba()` with commas or with spaces and a `/` before the alpha, as
  `rgb(0 0 0 / 0.1)`, `hsl()` and `hsla()` in the same two forms, the CSS colour names, `transparent` and
  `currentColor`.
- **A font family** is one the host's `ITextMeasurer` has a table for. STM's own tables are Liberation Sans, which
  measures `sans-serif`, Arial, Arimo and Helvetica, and Liberation Mono, which measures `monospace` and Cousine. Text
  is measured from the table, so a family without one is a problem that lists the families.
- **A shadow has no blur**, because flutter_svg draws no `filter`. It is drawn as a look's shadow is, as a copy of the
  outline under the box. A blur is dropped with a warning, as [Approximated properties](#approximated-properties)
  lists.
- **An ellipsis needs three properties** on the element that holds the text: `text-overflow: ellipsis`,
  `overflow: hidden` and `white-space: nowrap` or `pre`. The text is then at most as wide as the element's content box, and an
  ellipsis ends it there. A browser draws no ellipsis on the text of a flex container, so the corpus's page wraps such
  a text in a block, which cuts it as STM does. An element as wide as its text, such as one in a column with
  `align-items: center` and no `width`, cuts nothing.
- **A positioned box is painted as CSS stacks it.** The canvas, a positioned box with a `z-index` and a box with an
  `opacity` under 1 each root a stacking context, which holds the positioned boxes inside it. A context paints its own
  box, then the boxes it holds whose `z-index` is under 0, then its flow, then the others, each in the order of its
  `z-index` and of the tree among equals. A box whose `z-index` is `auto` holds none, so the boxes positioned inside
  it are painted by the context it is in. A box with an `opacity` is painted in the order of the tree among its
  siblings, where CSS paints it after them as a positioned box with `z-index: 0`, which shows only where it overlaps
  one of them.
- **A positioned box is clipped as its containing block's content is.** A relative box is clipped by each box above
  it with `overflow: hidden`. An absolute box is clipped by its containing block when that clips, and by each box
  that clips its containing block, and not by a box that clips between them, as Chromium paints it.
- **A line wider than its box starts at the box's start**, whatever its `text-align`, as CSS places it.
- **A rounded border whose sides differ** is the ring between the box's outline and the inside of its border. Each
  side paints its part of the ring, cut along the line from the box's corner through the border's inner corner, as a
  browser joins two sides. A dashed or dotted side of such a border is drawn along its straight part only.
- **Letter spacing is drawn with `dx`.** Each character after a line's first is a `tspan` moved by the spacing, so
  both outputs and flutter_svg draw it.
- **A text never wraps in the viewer.** STM breaks the lines and writes each as its own positioned text, so a viewer
  with another font moves no line.

### Display

`display` takes the values an HTML author writes. Each but `none` is a flex container or a grid.

| Value | Is |
|---|---|
| `flex` | A flex container, a column unless `flex-direction` makes it a row, as every box is |
| `block` | A flex column. It stacks its children as a block does, with no block layout and no collapsing margins |
| `inline-flex`, `inline-block` | A flex row that sizes to its content. In a column whose `align-items` is `stretch`, it is placed at the start and not stretched |
| `grid` | A grid of columns, as [Grids](#grids) gives |
| `none` | Not drawn, and it takes no space |

An inline box is one whose `display` is `inline-flex` or `inline-block`. A `span` or an `a` is a box as `div` is
until a rule says so, as the table of tags gives. In a column that no rule makes `display: flex`, two or
more inline boxes beside each other share one row that wraps, as an HTML line holds them. So
`nav a { display: inline-block }` puts a nav's links in a line. In a box that a rule makes `display: flex`, and in a
row or a grid, an inline box is an item as any box is, as CSS's flex layout makes it one. `inline-grid` is a problem.

### Auto margins

A margin of `auto` takes free space, as CSS gives it in a flex container.

- **Along a row or a column**, the auto margins of the items share the free space before `justify-content` does. So
  `margin-left: auto` pushes an item and those after it to a row's far end, as `.spacer` does.
- **Across a row or a column**, an item with an auto margin is not stretched, and its auto margins share the space
  beside it. So `margin: 0 auto` with a `max-width` centres a box in a column.
- **In a grid's cell**, an auto margin places the item in its cell as it does across a flex container.
- **On a box with `position: absolute`** an auto margin is a problem that says to place the box with its offsets.

### Grids

`display: grid` makes a box a grid of columns. It is the shape an agent writes for a row of cards or a form of
labels and fields, and nothing more of CSS's grid.

- **Columns.** `grid-template-columns` is a list of tracks. A track is a length, a percentage or a number of `fr`,
  such as `200px 1fr` or `1fr 2fr`. `repeat(n, track)` writes n tracks, as `repeat(3, 1fr)`, and may stand in the
  list beside others.
- **Widths.** The fixed tracks take their width and the gaps take theirs. The `fr` tracks share the rest in
  proportion. An `fr` track is never narrower than the narrowest its items can be, as CSS's `1fr` is
  `minmax(auto, 1fr)`. An item that spans several tracks, one of them `fr`, adds only its own `width` or `min-width`
  to their minimum, because CSS gives such an item an automatic minimum width of 0, and Chromium sizes it so.
- **Placement.** The children fill the cells in order, row by row. `grid-column: span n` gives an item n columns, and
  `grid-column: 1 / -1` gives it every column. An item that does not fit in the rest of its row starts the next row,
  and the cells it leaves are empty, as CSS's placement leaves them.
- **Rows.** A row is as tall as its tallest item. `row-gap` or `gap` separates the rows. `align-items` and
  `align-self` place an item in its row, and `stretch` is the default.

A grid outside that shape is a problem that names the supported form:
`'grid-template-columns: repeat(auto-fill, minmax(200px, 1fr))' is not supported. A grid's columns are lengths,
percentages and fr, such as 'repeat(3, 1fr)' or '200px 1fr', and an item spans them with 'grid-column: span 2'. Its
rows are as tall as their content.` The forms outside it are `grid-template-rows`, `grid-template-areas`, `grid`,
`grid-area`, `grid-row`, `grid-column` with other line numbers, `grid-auto-flow`, `grid-auto-rows`,
`grid-auto-columns`, `justify-items`, `justify-self`, `place-items`, and the tracks `auto`, `min-content`,
`max-content`, `minmax()`, `fit-content()`, `auto-fill` and `auto-fit`.

### Approximated properties

A property in this table changes no box's size or place. It is drawn as near as the subset can, with the warning
`Approximated` that names the declaration and says what was drawn instead, once for each declaration however many
elements it matches. Decision 10 gives the reason. A property that changes layout outside the subset, an unknown
property and an unknown value stay errors.

| Property or value | Drawn instead |
|---|---|
| A `box-shadow` with a blur | The shadow without its blur, a copy of the outline at its offsets |
| A `box-shadow` of several shadows | The first, approximated as above |
| A `box-shadow` with `inset` | Nothing |
| `text-shadow` | Nothing |
| `linear-gradient()`, `radial-gradient()` or `conic-gradient()`, or its `repeating-` form, in `background` or `background-image` | The gradient's first colour |
| `url()` in `background` or `background-image` | Nothing, because STM fetches no image |
| `transform` with `rotate()`, `scale()`, `skew()` or `matrix()` | The box as if the function were not there, with any `translate()` of the same value kept |
| `filter`, `backdrop-filter` | Nothing, because flutter_svg draws no `filter` |
| `cursor`, `pointer-events`, `user-select` | Nothing, because a picture has no pointer |
| `transition`, `animation`, `will-change` and their longhands | Nothing. A mockup moves only through its front matter's `animation:` block |
| `-webkit-font-smoothing`, `-moz-osx-font-smoothing`, `text-rendering` | Nothing, because the viewer draws the text its own way |
| A selector with `:hover`, `:focus`, `:focus-visible`, `:active` or `:visited` | Nothing. The rule matches no element |
| A property other than a run's seven on a [run](#text-inside-a-line) | The run without it |

`outline` and a `translate()` are not in the table, because they are drawn as CSS draws them, as the table of
properties gives. A value of `none` or `auto` of a property the table drops, such as `transition: none`, drops nothing
and is no warning. The cascade gives the warnings with the render, in `RenderOptions.Diagnostics`, and a parse gives
none.

### Custom properties

A rule may declare a custom property, `--name`, which inherits, and a value may read one with `var(--name)` or
`var(--name, fallback)`. The look gives the canvas these, so a source that uses them follows the host's light or dark
look:

| Property | Is |
|---|---|
| `--bg`, `--surface` | The canvas's background, and the background of a raised box such as a card |
| `--text`, `--muted` | The text's colour, and the colour of secondary text |
| `--border` | The colour of rules and outlines |
| `--accent`, `--on-accent` | The colour of the primary action, and of text on it |
| `--ok`, `--warn`, `--fail`, `--info` | The colours of the four roles the animation's `as` takes |
| `--radius` | The look's corner radius |
| `--font`, `--mono` | The look's font family, and its monospaced one |

A colour written as a literal is drawn as written in every look.

Each of STM's presets gives these a light and a dark value of its own. `wireframe` and `none` give greys, and `clean`
gives a blue accent and a radius of 8 px. A dark look, one whose theme sets `darkMode` or has a dark `background`,
takes the dark values and puts the class `dark` on the canvas.

A look whose theme is not one of mermaid's gives its own values over the preset's. That is each of STM's looks, each
colour scheme, and a host's look with a theme of its own, such as one a `LookDesign` makes. `MockupLook` reads them
from the look's theme variables, its roles and its options:

| Property | From the look |
|---|---|
| `--bg`, `--surface` | `background`, and the node fill `mainBkg` |
| `--text`, `--muted` | `textColor`, and the text mixed 60% into the background, each moved until it has a contrast of 4.5 to 1 on both fills |
| `--border` | The node outline `nodeBorder` |
| `--accent`, `--on-accent` | The colour of the role `info` and the text on it, as the animation's roles take them from the look |
| `--ok`, `--warn`, `--fail`, `--info` | The colours of the four roles |
| `--radius` | `LookOptions.CornerRadius` |
| `--font` | The first family of the config's `fontFamily` that STM measures |

A value the look does not give, such as `--mono`, stays the preset's. mermaid's own themes, such as `default`, `dark`
and `forest`, give no accent and no roles, so in the mermaid.js look a mockup keeps the preset's colours, in its light
or dark values. A source's `:root` rule wins over the preset and the look.

### Tables

A `table` holds `tr` rows, and a `tr` holds `th` and `td` cells. A cell holds text or children, as a `div` does.
A table's first child may be a `caption`, a box that holds text or children. It stands above the table's border, as
wide as the table's border box, and its margins count. The table's background and border are drawn under the rows
only, and the table is never narrower than the caption's min-content width, as in Chromium.
A table may group its rows in a `thead`, `tbody` and `tfoot`, which hold `tr` rows only. A group is as wide as the
table's content box and as tall as its rows, and draws no border, padding or margin. A `thead` comes before the
table's other rows and groups and a `tfoot` after them, because a browser draws them there whatever their order.

- **Column widths.** With `table-layout: fixed`, a column is as wide as the `width` of its cell in the first row,
  and the columns without one share the rest. As in Chromium, a table follows `fixed` only when it has a `width`.
  With `auto`, the default, each column is measured for its narrowest and its widest content over every row.
  The table's width is shared between those two bounds in proportion, and text wraps when the table is narrower than
  its widest content.
- **Rows.** A row is as tall as its tallest cell. `vertical-align` places a cell's content in it.
- **Spans.** `colspan` spans columns. `rowspan` is a problem.
- **Borders.** A cell's borders are drawn as written, with no space between cells. `border-collapse` and
  `border-spacing` are problems, so a ruled table is a bottom border on each cell. A row draws no border and has no
  padding, and a row and a cell have no margin, so each of those is a problem too.
- **Defaults.** A `th` is bold under every preset. `wireframe` and `clean` give each cell a padding and a bottom
  border, and a `th` the surface's background or the muted colour.
- **Problems.** A percentage width beside a column with no width, a percentage width on a cell that spans columns,
  a table inside a cell of an automatic column, a frame on a row group, and a `tr`, `th`, `td` or row group outside its parent, a `caption` that is not the table's first child, or a `thead` or `tfoot` out of its place. A column is automatic
  when the table's layout is automatic and no cell gives the column a width. The parser finds a tag outside its
  parent. The others depend on the cascade, so the render finds them, as it finds a `var()` that is not set.

## Presets

A preset is a stylesheet that applies before the source's `style`. It styles the tags, and it gives a fixed set of
classes, so a source with no `style` block is a finished picture. Every preset gives the same class names, so a
source changes its preset without changing its tree.

| Classes | Are |
|---|---|
| `.row`, `.grow`, `.spacer` | A flex row, a box that takes the free space, and an empty box that takes it |
| `.window`, `.panel`, `.card`, `.dialog` | Surfaces |
| `.overlay` | A dimmed layer over the whole canvas, which centres what it holds, such as a `.dialog` |
| `.toolbar`, `.sidebar`, `.tabs`, `.tab`, `.list`, `.item` | Navigation and lists |
| `.chip`, `.badge`, `.avatar` | Small parts |
| `.selected`, `.disabled`, `.primary`, `.danger`, `.muted` | States of a part |
| `.ok`, `.warn`, `.fail`, `.info` | The four roles |

| Preset | Look |
|---|---|
| `wireframe`, the default | Grey, flat and low in detail. It says the screen is a sketch |
| `clean` | A neutral finished interface |
| `none` | The tags' layout defaults only, for a source that styles everything itself |
| A host's own | A host gives a preset by name, as a file, such as a consumer's with its own colours and parts. [What a host gives a render](#what-a-host-gives-a-render) sets it out |

Every class of a preset is written in the subset, so a host's preset draws all of them. `.overlay` is
`position: absolute` with its four offsets at 0, a translucent `background`, and `justify-content: center` with
`align-items: center`. The dialog is a second element inside it, because a box paints only its own area. The tag `dialog` has the look of `.dialog` too.

The hand-drawn look is not a preset. It is the host's look, as for every type, and it applies to any preset. With
`look: handDrawn` in the config each border, each line of a side and an img's diagonals are a rough stroke of STM's
port of roughjs, with the render's `handDrawnSeed` and in the detail `LookOptions.HandDrawnDetail` asks. A box's fill,
its shadow and its text are drawn as in any other look, and no box moves.

## States

`states` lists the names of the screen's states. A source without it has one state.

- **A state is a class on the root.** The state `Empty` puts the class `state-empty` on the canvas. The class is the
  name in lower case with each run of other characters as one `-`. So `.state-empty table { display: none }` hides
  the table in that state.
- **`in` is the short form.** `in: Dialog` on an element draws it only in that state, and `in: [List, Dialog]` in
  both.
- **Each state is laid out on its own.** An element with `display: none` takes no space, so the rest of the screen
  moves as it would in a browser.
- **Every state has the same canvas.** The canvas is as tall as the tallest state, so a flip does not move the
  picture. A positioned box, such as an `.overlay`, adds nothing to the height, and one the canvas cuts is the
  warning of a box drawn outside the canvas.
- **A render draws one state or all of them.** `RenderOptions.State` names the state a render draws, as
  `AnimationOptions.Ending` names an ending. Without it, a render draws every state side by side in the order of
  `states`, each with its name under it. The result's `RenderedSvg.States` lists the states' names in that order, and
  is empty for a source without `states`. `stm render plans.mockup --state Dialog` draws the state Dialog.
- **A host that can flip shows a tab for each state**, from that list, and opens on the first. It renders each
  state by its name.
- **A host that cannot flip**, such as a Markdown file on GitHub, shows the render without `State`.

`FrameAtStep` is not how a host gets a state. It counts the steps of an animation, and a source without an
`animation:` block has none.

A state name that names no state, in `in`, in a `state` action, in `RenderOptions.State` or as a selector's `state-`
class, is a problem that lists the states. Two names that give the same class, such as `In Review` and `in-review`,
are a problem too.

## Animation

The front matter's `animation:` block is the one [docs/animation.md](animation.md) designs, with what follows for
this type.

**A new action, `state`.** A step with `state: Dialog` shows that state from the step's begin. A step without one
keeps the state of the step before it, and the first step starts in the default state. The change is a crossfade.

- **`state` is not one of the state actions** of [docs/animation.md](animation.md). Those, `mark`, `badge`, `count`
  and `fill`, set how a target stands. `state` names a state of `states`.
- **The crossfade is `opacity` tracks** on the layers of the two states, which the manifest already holds. So
  `docs/animation/manifest.schema.json` does not change for it.
- **A render that does not play draws no step.** With `AnimationOptions.Enabled` false, the render draws what a
  source without the block draws: the state `RenderOptions.State` names, or every state in a row. It does not draw
  the animation's final state, as a Mermaid type does.
- **A render that plays draws the states it shows over each other.** Without `RenderOptions.State`, the stylesheet
  output and the layers draw the default state and each state a step names, each at the canvas's place and without
  its name. The still attribute output draws only the state the animation ends in, as it draws the final state of a
  state action. A render that names a state draws that state alone.
- **The frame of a state is a layer.** The canvas's own drawing in the state `Dialog` has the animation id
  `state:dialog`, `state:` and the state's class without `state-`, and the manifest names it `Dialog`. A box of a
  state other than the default has the frame's id and `/` before its own, such as `state:dialog/confirm` or
  `state:dialog/button@3.2`. A box of the default state keeps its own id. A step's `state` gives the two frames
  `opacity` tracks, and the renderer and the players multiply a frame's opacity into the opacity of each box of its
  state and of each overlay on one, because a player does not nest one layer in another. The crossfade takes
  0.3 s, or the step when it is shorter, as [Pace](#pace) times the state after a press.

**The actions a mockup takes** are `state`, `show`, `hide`, `highlight`, `focus`, `callout`, `badge`, `mark`,
`clear`, `type` and `press`. An action that needs a link, such as `travel` and `flow`, is `PropertyNotApplicable`.
`show` and `hide` fade an element where it stands and move nothing. `in` and `display: none` lay the state out
without the element.

| Action | Takes | What plays |
|---|---|---|
| `type` | `{ at, text }`, where `at` is an `input` or a `textarea`, and `text` is the value, `auto` or left out for the control's `value`. `auto` is not built yet, as ipjohnson/SplashTheMusical#1067 gives | The pointer moves to the control and clicks it. The control takes the focus ring and a caret, its placeholder goes, and the text appears one character at a time, as [Pace](#pace) times it. A `password` shows a dot for each character |
| `press` | A target, which is a `button`, an `a`, a checkbox, a radio or a `select` | The pointer moves to the target and clicks it. A button or a link shows its pressed look for the click. A checkbox or a radio turns on. A `select` shows its `value` after the click, and its list of options is not drawn |

`type` and `press` are drawn and run nothing, as decision 7 has it. A press that should lead to another state is
followed by a step with `state:`, so the author says what the press does. `fill` is not taken for typing, because
[docs/animation.md](animation.md) gives it to the meter.

**Targets.** A plain name is the element with that id, and otherwise the one element whose text it is. For a
control, its text is its label's text, so `Display name` names the field under that label. A control's label is a
`label` that holds it, or else the `label` just before it among its parent's children. `class:<name>` is every
element with the class. A name that names nothing, or the text of several elements, is `UnknownTarget`, as on every
type.

A box without an id is named in the manifest by its tag, `@` and its place in the tree from 1, such as `button@2.1`
for the first child of the canvas's second box. An id is a CSS identifier, so it never holds an `@`. A target can
name that form too, and a problem's message names such a box by its tag and line instead. A box's own text is its
text or its runs. A box without one takes the first text inside it as its caption, so a tour's step on a `header`
reads its heading. A label whose text a control takes keeps it only as its caption, so the text names the control.

**What a box holds.** An animation fades and focuses a box's own drawing: its surface, its part and its text. Each box
inside it is a layer and a group of its own. A `show` or a `hide` of a box takes each box inside it that no `show` or
`hide` of the block names itself, so `show: profile` fades the form in with its fields, and a later `show: Save` still
shows the button in its own step. A focus lights a box with every box inside it.

A target is found in the step's state, which is the default state, the first of `states`, until a step names another.
One that its `in` keeps out of that state is `UnknownTarget`, with the states that draw it in the message. One that a
rule hides there is known only at the render, where the host's presets are, so its action draws nothing and is the
warning `HiddenTarget` with the picture. A track the block writes itself names a box of another state by its whole
id, as `stm animate --expand` writes it.

**The presets.**

| Preset | On a mockup |
|---|---|
| `walk` | The screen filled in by a person, as [A walk](#a-walk) gives |
| `tour` | One step for each state, in the order of `states`, with the state's name as the caption. Each step takes the time to read its state's text. On a source with one state, one step for each child of the canvas, with a `focus` on it. With `only`, one step for each box it names in the default state, in document order |
| `build` | Starts empty and shows each child of the canvas in order, then each of their children in order, each with what it holds |
| `point` | A standing highlight on what `only` names |
| `auto` | `walk` when the walk would type at least one value, and otherwise `tour` |
| `flow` | `OptionNotApplicable` |

A step action outside the list above is `PropertyNotApplicable`.

**A step's label** is its `label`, and otherwise its state's name, and otherwise the label of its action, such as
"Type Alex Morgan in Display name" and "Press Save changes", and otherwise its first target's text.

A source with states and no `animation:` block does not move. The reader flips its tabs.

### A walk

`walk` answers "what does a person do on this screen?". It visits the controls of the default state in the order a
browser's Tab key would: the `input`, `select`, `textarea`, `button` and `a` elements in document order, leaving
out one with the class `disabled`.

- **An `input` or a `textarea`** with a `value`, or with `value: auto` or `fill: auto`, is a `type` of that value.
  One with no value is left out, so a field the author leaves empty stays empty. A value STM makes up is typed as
  [Values STM makes up](#values-stm-makes-up) gives it.
- **A checkbox or a radio** that is `checked` is a `press`. A `select` with a `value` is a `press`.
- **One button is pressed, and it ends the walk.** It is the first `button` or `a` with the class `primary`, or
  else the last `button` in document order. It is pressed after every other control the walk visits, wherever it
  stands. The other buttons and links are left out, so the walk presses Save and not Cancel.
- **The walk starts by reading.** The first step begins with the time a person takes to read the text before the
  first control, as [Pace](#pace) gives, before the pointer moves.
- **A source with states** walks its default state. The option `then: Saved` adds a step after the press that
  shows the state Saved, so the walk shows what the press led to. A block has a preset or steps and not both, so
  `then` is how a walk goes on.
- **The options.** `path` and `only` name the controls to visit, by id or label, as `path: [Display name, Save
  changes]`, and `path` gives their order and presses each button and link it names where it stands. `from` names the
  control the walk starts at. `pointer: false` moves the
  focus with the Tab key and presses with Enter, with no pointer drawn. `pace` multiplies every time of
  [Pace](#pace): `pace: 2` takes twice as long, and `pace: 0.5` half as long. It is 1 when left out. `reveal` is
  `OptionNotApplicable`, and `then`, `pointer` and `pace` are `OptionNotApplicable` on another preset or type.

**Where the controls are.** Fitts's law reads the distance to a control and its width, and the pointer moves to its
centre, so a walk lays the source out when it is read: in STM's default text measure, with every state stacked as an
animated render draws them. A host that measures text otherwise, or a look that changes the font, draws the controls a
little elsewhere, and the pointer still moves to where that layout put them.

The settings form of decision 27 walks in three steps: "Type Alex Morgan in Display name", "Type alex@example.com in
Email address" and "Press Save changes".

### Pace

A walk is drawn at the speed a person works, so a viewer can follow each step. The times below are this document's,
taken from common measures of reading, pointing and typing, and `pace` multiplies all of them.

| Part | Time |
|---|---|
| Reading | 0.25 s for each word of the headings, paragraphs and labels before the first control, about 240 words a minute. At least 0.8 s and at most 4 s |
| Moving the pointer | By Fitts's law, 0.25 s + 0.15 s × log2(1 + d / w), where d is the distance to the target's centre and w is the target's width. At least 0.3 s and at most 1.2 s, eased in and out |
| Settling | 0.15 s between the pointer's arrival and the click |
| The click | The focus ring fades in over 0.12 s. A button's pressed look holds for 0.12 s |
| Before typing | 0.3 s after the click |
| Typing | A mean of 0.18 s between characters, about 65 words a minute. Each gap is between 0.1 s and 0.26 s, chosen in pairs by the walk's seed, 1, as one gap 0.18 s plus a share of 0.08 s and the next 0.18 s less it, so a text keeps the mean. A space or a punctuation mark adds 0.12 s to the gap after it |
| After typing | 0.3 s before the pointer moves on |
| A select | 0.4 s between the click and its value |
| Tab, with `pointer: false` | 0.35 s for each control the focus moves through |
| After the press | 0.3 s, and then the state `then` names crossfades in over 0.3 s |

- **A step's duration is the sum of its parts.** A step of the walk does not take `stepDuration`. A step with
  `duration` is stretched or squeezed to it, with every part in the same proportion.
- **A highlight holds long enough to see.** On a mockup, a step of `tour`, `build` or the author's own steps that
  names no `duration` and no `stepDuration` takes the time to read what it lights: 0.25 s for each word of its
  targets' text, at least 1.2 s and at most 5 s. A focus, a callout or a highlight holds for its step and fades
  over 0.15 s.
- **The pointer** is drawn above the canvas. It fades in at the canvas's bottom right corner at the walk's start and
  fades out after the press. With `pointer: false` it is not drawn.
- **The caret** is drawn at the end of the typed text while the control has the focus. It stays on while the text is
  typed, and blinks at 0.5 s on and 0.5 s off once the typing stops.

**How it is drawn.** Each part is a track the players already have, so the manifest's track kinds do not change.

- **What a control shows** is the state property `text`, which `AnimationStates` lowers as it lowers a `count`: each
  text is a layer `<element id>~text-<n>`, `n` counting the texts from 0 in the order they show, stepped in and out by
  `opacity`. The empty text is the placeholder, a checked toggle's text is `on`, and a select's is its option. While a
  control has a `text` track its own drawing leaves its text, its option or its check mark out. A pressed toggle is
  drawn off in the preset's `--bg` and `--muted`, and on in its `--accent` and `--on-accent`.
- **The caret** is the state property `caret`, a number of characters. Each number is a layer
  `<element id>~caret-<n>`, a line after the first `n` characters of the text the control shows at the end, so the
  caret moves by `opacity` alone. A blink steps it to `none` and back.
- **The focus ring** is a layer `<element id>~ring-0` of each control, 2 units outside its box in the `--accent`
  colour, which an `opacity` track fades in over 0.12 s and out when the focus leaves.
- **The pointer** is a layer `pointer`, an arrow with its tip at the origin, moved by a `translate` track to the centre
  of each control and shown by an `opacity` track.
- **A pressed button** is a `scale` of 0.96 for 0.12 s.

The ids `<element id>~text-<n>`, `<element id>~caret-<n>`, `<element id>~ring-0` and `pointer` are new kinds of id, so
the id's description in `docs/animation/manifest.schema.json` names them. The scope finds the ring and the pointer by
their exact ids alone, so `stm animate --expand` writes them and reads them back. A long text makes many layers, and
`MaxAnimationKeyframes` bounds them, as it bounds every animation.

## Data

`data` holds named sets. A set is a list of mappings, a mapping, or a number of rows for STM to make up. The values
are scalars, shown as written.

```yaml
data:
  plans:                           # rows as written
    - { name: Ship the editor, steps: 12 of 14, status: ok }
  user: { name: Alex Morgan, email: alex@example.com }   # one record
  people: 5                        # five rows made up
```

| Attribute | Meaning |
|---|---|
| `each: plans` | Draws the element once for each row of the set `plans`, in order. A set with no rows draws nothing |
| `$field` | In a text or in the value of any attribute, such as `class`, `style`, `value` or an icon's `name`, the row's value of that field. `${field}` is the same where a letter follows, and `$$` is a dollar sign. A `$` that no letter, `_` or `{` follows is a dollar sign too, so `$40` is text |
| `$set.field` | Anywhere, the value of `field` in the set `set`, which is a mapping. `value: $user.email` fills a field from the record `user` |
| `if: field` | Draws the element only when the row's field has a value other than nothing, `false` or `""`. `if: "!field"` is the opposite |

- A `$field` outside a repeat, or one the row lacks, is a problem that lists the fields. A `$set.field` whose set is
  not a mapping, or lacks the field, is a problem that lists them too. `${set.field}` is the same where a letter
  follows. `$set.field` reads the set even where a row has a field of the set's name.
- `each` on a set that is one record is a problem, because a record has no rows.
- A field's name is letters, digits and `_`, and starts with a letter or `_`. A row's field of another name is a
  problem, because no `$` could read it.
- A repeat inside a repeat reads the inner row first and then the outer one.
- A row's value is put in as written, and a `$` in it is not read again, so a price of `$40` in the data draws `$40`.
- An attribute whose value holds a `$`, such as `checked: $done` or `colspan: $span`, is checked for each row as a
  written value is, and a value a row makes wrong is a problem at the attribute.
- The drawn copies are checked as the tree is, so an `if` that leaves a details without its summary is a problem.
- A value is never formatted. A number that should read `1,204` or `42%` is written that way in the data. Formatting
  is left out until InauguralSwim's subset lowers it.
- `class: $status` gives each row a class from its data, which the stylesheet then styles, as `.warn` in the example.
- **A host gives sets by name.** `RenderOptions.Data` holds sets by name as YAML text, which JSON is too, and
  `stm render screen.mockup --data user=user.json` gives one from a file. A set the host gives replaces the
  source's set of that name, and is checked as the source's would be. A name the source does not define is a
  warning that lists its sets. A host that keeps drawings keys them by the sets it gave too. So a script renders one
  screen for each test user without editing the source. A problem in a set the host gives is placed in that set's
  text, and its message starts with `In the set 'user' the host gives:`. It refuses the render with
  `MermaidParseException`, as a state the source lacks does. The tree is drawn again with the host's sets, and the
  animation block is read again, so a walk types the host's values.

### Values STM makes up

`value: auto`, `fill: auto` and a set given as a number of rows ask STM for plausible values. STM picks each from
read-only tables in the core by the kind of the field.

**The kind of a field** comes from the first of these that names one: the `input`'s `type`, then the words of its
id and classes, then its label's text, then its placeholder. In a set of made-up rows, a field's kind comes from
its name, as `$email` gives an email. The words are matched in English, as `email`, `e-mail` and `Email address`.
A word ends at a character that is not a letter or a digit and before a capital letter after a small one, so
`first_name` and `firstName` both name a first name. The kinds are tried in the order of the table, so `Email
address` is an email and `Company name` a company. A control's label is the nearest `label` before it among its
siblings, with no other control between them, or else the `label` it is inside.

| Kind | Words | Made up as |
|---|---|---|
| Name | `name`, `full name`, `display name` | Alex Morgan |
| First name, last name | `first`, `given`, `last`, `family`, `surname` | Alex, Morgan |
| User name | `user`, `username`, `handle` | alexm |
| Email | `type: email`, `email`, `e-mail` | alex.morgan@example.com |
| Phone | `type: tel`, `phone`, `mobile` | +1 555 0142, from the numbers 555 0100 to 0199 kept for fiction |
| Company | `company`, `organisation`, `organization`, `team` | Northwind Labs |
| Address, city, country | `address`, `street`, `city`, `country` | 12 Elm Street, Portland, Canada |
| Web address | `type: url`, `url`, `website`, `link` | https://example.com/alexm |
| Date | `type: date`, `date`, `due`, `birthday` | Mar 14, 2027 |
| Number | `type: number`, `count`, `quantity`, `age` | 42 |
| Amount | `price`, `amount`, `total`, `cost` | $1,204.00 |
| Status | `status`, `state` | Active, Pending or Paused |
| Password | `type: password`, `password` | Ten characters, drawn as dots |
| Title, text | `title`, `subject`, `description`, `notes`, `message` | A short sentence of plain words |
| Anything else | | The label's text, or the placeholder, and the person's number, as Favourite colour 1. A control with neither is Field 1. A made-up row's field is its name, as Steps 3 |

- **One person for each form and each row.** The made-up values of one row, or of the controls of a source outside
  any repeat, belong to one made-up person, so Alex Morgan's email is alex.morgan@example.com.
- **The same source gets the same values.** Each value is chosen by the field's kind, the person's number and the
  seed, which is 1 unless `fill` gives another. A seed is a whole number from 1 to 1,000,000, and it changes every
  made-up value of the source, also those of `value: auto` and of made-up rows. The person outside any repeat is
  number 1, and a row's is its place in its set, from 1. Nothing is random, so a test and the Chromium oracle see the same
  picture. A made-up value is written in one fixed form, which is not a formatting of a number or a date.
- **The values are plainly made up.** Emails and web addresses are at `example.com`, phone numbers are the ones kept
  for fiction, and the tables hold no real person's name with their details.
- **A made-up row** has an `id` from 1, and every field the repeat's `$field` names. `data: { people: 5 }` with
  `- tr: { each: people, children: [ { td: $name }, { td: $email }, { td: $status } ] }` draws five rows of names,
  emails and statuses.
- **The tables are small.** Fifty first names, fifty last names, twenty of each other list and the three statuses,
  as static read-only data in `MockupMadeUp`. A field of no kind gets the label's text and a number, with no problem, because a made-up value
  never stops a drawing.
- `stm parse` writes `auto` and a number of rows back as written, and does not write the values it made up.
  `fill: { seed: 1 }` is written as `fill: auto`.
- `fill` gives a value to an `input`, a `select` and a `textarea` with no `value`, and not to a check box, a radio or
  a select with options. `value: auto` on any of them is a value STM makes up without `fill`.

## Components

A component is a named subtree that the tree uses as a tag. With components a source says `PlanCard` and `AppShell`,
the names the project's React, Vue or web components have, in place of the boxes each is made of. The mockup then
reads as the code that will be written from it.

STM runs no JavaScript and reads no project code. A component here is a stand-in for the real one, drawn in this
language. Keeping it like the real one is the work of whoever keeps the library, and the running app is where the
real one is seen.

### A component's name

A name starts with a capital letter, as `PlanCard`, or holds a hyphen, as `plan-card`. No tag does either, so a
component never meets a tag, and both React's names and a custom element's names are taken as they are.

### Defining one

```yaml
components:
  PlanCard:
    props:
      title:
      steps: ""
      status: info
    style: |
      :scope { gap: 8px }
      h3 { font-size: 15px }
    body:
      - .card:
          class: $status
          children:
            - .row:
                - h3: $title
                - .spacer:
                - slot: actions
            - p.muted: $steps
            - slot:
  Chip:
    props:
      text:
    body:
      - .chip: $text
```

| Key | Holds |
|---|---|
| `props` | The component's props, each with its default. A prop with no default must be given |
| `style` | CSS text that reaches only this component, as [Styles of a component](#styles-of-a-component) gives |
| `body` | One element, the component's root, written as an element of the tree is |

- **`$name` reads a prop**, in a text and in the value of any attribute, so `style: "width: $value"` sizes a bar
  from a prop and `- icon: $icon` names an icon from one. A component sees its props and nothing else: no data set
  and no prop of the component around it.
- **`slot` is where the children of a use go.** `- slot:` is the default slot, and `- slot: actions` is a slot named
  `actions`. A slot that is given nothing draws nothing.
- **A component may use components.** One that uses itself, directly or through another, is a problem.
- **A prop's name is a field's name**, letters, digits and `_`, so that `$name` reads it. None of the seven
  attributes that keep their meaning on a use is a prop. A default is a text.
- **`if` in a body reads a prop**, and draws its element when the prop has a value other than nothing, `false` or
  `""`, as it reads a row's field. `each` and an id in a body are problems, and so is a `$set.field`, because a body
  sees no data set.
- **The body is one element, its root**, and not a slot. Each slot's name is in the body once.

### Using one

```yaml
body:
  - PlanCard:
      title: Ship the editor
      steps: 12 of 14
      status: ok
      children:
        - p: Two steps wait for review.
        - button: { slot: actions, text: Open }
  - PlanCard.wide: { title: Delete version 1 }
  - Chip: Blocked
```

- **An attribute is a prop.** `title: Ship the editor` gives the prop `title`. A prop the component does not have is
  a problem that lists its props.
- **A scalar value is the prop `text`**, so `- Chip: Blocked` reads as `- button: Save` does.
- **Children go to the default slot.** A child with `slot: actions` goes to that slot.
- **The key's classes and id go on the root**, so `PlanCard.wide` adds `wide` beside `card`.
- **`class`, `style`, `in`, `each`, `if`, `children` and `slot` keep their meaning on a use** and are never props.
  Inside a repeat, a prop takes a row's value as any text does: `title: $name`.
- **A use is drawn as its component's root.** The drawn tree holds no use and no slot, so the cascade, the layout and
  Chromium's page see only tags. The use's `style` comes after the root's own, and with `in` on both the root is drawn
  in the states both name.
- **What a slot draws is read where the use stands**, with the rows of the repeats around the use and the props of
  the component whose body holds it.
- **A prop given nothing**, as `title:`, is the empty text.
- **Where a use may stand is checked in the drawn tree.** A component whose root is a `tr` is used under a `table`,
  and a problem of its place is at the root's line in the body.

### Styles of a component

A component may have a `style` of its own, and where a rule is written decides how far it reaches:

| Where the rule is written | What it reaches |
|---|---|
| The `style` at the top of a source, a library or a preset | Every element of the drawing |
| The `style` of a component | The component's root and everything under it: its own elements, the components it uses, and the children a use gives its slots |

- **A component's rule never reaches up or sideways.** It matches no parent of the component, no element beside it
  and no other component that is not under it.
- **`:scope` is the component's root.** `:scope { gap: 8px }` styles the root of each use. It compounds, so
  `:scope.selected` styles the root of a use with the class `selected`. `:scope` outside a component's `style` is a
  problem.
- **A selector without `:scope` matches under the root.** It reads as `:scope` and a space before it, so every part
  of it matches inside the component and none matches the root. `h3` reaches each `h3` under the root, and `.card`
  does not reach the root `.card` of its own use. It does reach the root of another component's use under it.
- **A selector with `:scope` is matched as written.** Only the element it styles must be under the component, and
  the rest may match above it. So `.state-empty :scope .row` follows the canvas's state, and `.state-empty .row` in a
  component matches nothing. This is how CSS's `@scope` matches, and Chromium agrees in the corpus case
  `component-scope-states`.
- **Which rule wins.** Specificity decides first, as in CSS. Between rules of the same specificity, the rule of the
  nearest component wins over one written further out, as CSS's scope proximity counts the boxes between the
  element and the root. A rule of the `style` at the top of a source, a library or a preset is the furthest out.
  After that the order is the preset, the libraries in the order of `use`, the source, and the components in the
  order of `components`, which decides between two components that share a root.
- **Custom properties still inherit.** A component that sets `--accent` on `:scope` gives it to everything under it.

### Libraries

A library is a file of this type with `components` and `style` and no `body`. It draws nothing by itself. A source
names the libraries it uses:

```yaml
mockup
use: [app]
body:
  - AppShell:
      title: Plans
      children:
        - PlanCard: { title: Ship the editor, steps: 12 of 14 }
```

- **`use` holds names, never paths or addresses.** The host gives the render its libraries by name, as
  [What a host gives a render](#what-a-host-gives-a-render) sets out. A name the host does not have is a problem
  that lists the libraries it has.
- **A host may give libraries to every source.** A project's own set is then there without `use`, and `use` adds
  to it.
- **A library's top `style` reaches every element**, and the `style` of one of its components reaches only that
  component, as [Styles of a component](#styles-of-a-component) gives. A library's `:root` rule is where a project
  sets `--accent` and the other custom properties to its own.
- **A name defined twice.** The source's own `components` win over a library's, and a later library wins over an
  earlier one with a warning.
- **A library may use another.** A library that uses itself, directly or through another, is a problem.
- **`stm` lists a library's components and their props.** That list is what a host hands an agent, so the agent
  writes names and props that exist.
- **Where the files are kept is the host's.**

### The built-in components

STM's own registry has a library, `standard`, that every source gets without `use`. Its components have the names
and the parts of Material Design 3, which an agent already knows.

| Group | Components |
|---|---|
| Navigation | `AppBar`, `NavigationRail`, `NavigationBar`, `NavigationDrawer`, `Tabs` |
| Containment | `Card`, `List`, `ListItem`, `Dialog`, `Menu`, `Divider`, `DataTable` |
| Actions | `Button`, `IconButton`, `Chip` |
| Input | `TextField`, `Checkbox`, `Radio`, `Switch` |
| Communication | `Badge`, `Snackbar`, `ProgressIndicator` |

- **A part is a prop or a slot.** A list item's leading part, headline, supporting text and trailing part are its
  props and slots. [docs/mockup-components.md](mockup-components.md) designs each component: its props, slots,
  classes, variants and definition. It adds two part components, `Tab` and `NavigationDestination`, for the parts
  that Tabs and the navigation components repeat.
- **A component that shows an icon takes it as a prop**, as `- Button: { icon: add, text: New plan }`. An icon beside a
  label then needs no wrapper, which is what four agents in a trial each found verbose. A bare name, such as `add`, is
  Material Symbols' icon, as [Controls, images and icons](#elements) gives for every `icon`.
- **The look is the preset's.** `wireframe` and `clean` each style every built-in component, as each gives every
  class of [Presets](#presets). So a source changes its look without changing its tree.
- **The names are Material's and the look is not.** No preset takes Material's colours, shapes or type. A preset
  that ever takes a value from Material's tokens or icons is listed in `THIRD-PARTY-NOTICES.md`.
- **A project reskins them.** Its preset sets the custom properties and restyles the components, and defines none.
- **A project replaces them.** Its library defines a component of the same name, and the later layer of the
  registry wins. Replacing a built-in component is no warning.
- **Found last.** A use finds a component of `standard` only when the source, its libraries and the library whose
  body holds the use define none of that name. So `standard` is in no source's `use` and in no registry's
  `DefaultLibraries`, a host's `defaultLibraries` do not drop it, and its rules, of which it has none, apply before
  the default libraries'. A host's library named `standard` replaces it, as any file of a registry replaces one of
  the same name under it.
- **A problem lists them apart.** A use of a name no component has lists the source's and its libraries' components,
  and then the built-in ones that none of them replaces.
- **The classes stay.** `.card`, `.toolbar` and the others are what the components are styled by, and a source
  may still use them on a plain box.
- **A preset need not style them.** The check of a host's preset asks for the classes of [Presets](#presets) alone,
  and each built-in component's root carries one of them, so a preset without the components' classes still draws
  them as those boxes.

As built, `standard` holds every component of the table and the two part components. `wireframe` and `clean` style each
class and variant of them, in light and dark through the custom properties. The corpus case `standard-<component>` and
its `-clean` copy hold each against Chromium, with and without a value where it takes one. `standard-screen` draws a
rail, an app bar, a list and a dialog, and `standard-chat-screen` a rail with a badge, a list of chats, a text field and
a row of buttons. `stm mockup --reference` lists each component with its props, its slots and the classes a use gives
it, from `MockupStandard.UseClasses`.

### What a component is not

- **Not the project's code.** It is drawn from its definition here, and it can drift from the real component.
- **Not logic.** It has `if` on a prop, and no computed prop, no condition of another kind and no script. Its body
  has no `each`, because it sees no data set. A use repeats instead, with `each` on the use.

Components add no property and no layout rule.

## What a host gives a render

STM opens no file and fetches nothing. Everything a drawing needs besides its source comes from the host, as text,
with the render call. The .NET, Dart and TypeScript packages take the same inputs.

| Input | Is | When the host gives none |
|---|---|---|
| Presets | Files of this type by name, each with a `style` that covers the classes of [Presets](#presets) | STM's own: `wireframe`, `clean` and `none` |
| The default preset | The preset of a source that names none | `wireframe` |
| Libraries | Files of this type by name, each with `components` and `style` | STM's own, `standard`, which every source and every library sees without `use` |
| The default libraries | The names of the libraries every source gets without `use` | None |
| The look | As for every type: light or dark, the corners, and the colours the custom properties carry | STM's default look |
| Fonts and icons | `ITextMeasurer` and `IIconProvider`, as for every type | STM's own |

- **A preset and a library are the same kind of file.** A source has one preset, which applies first and styles the
  tags and the fixed classes. It has any number of libraries, which apply after it and add components and classes.
- **A host's file is checked as a source is.** A problem in one names that file, its line and its column.
- **Light and dark.** In a dark look the canvas has the class `dark`, so a file gives its dark colours in a
  `:root.dark` rule. A file that takes its colours from the look's custom properties needs none.
- **The command takes files.** `stm render plans.mockup --preset base=design/base.mockup` gives a preset by name,
  `--library app=design/app.mockup` gives a library by name, `--default-library app` gives a library to the
  source without `use`, and `--default-preset base` sets the preset of a source that names none. `render`, `parse`,
  `format` and `mockup` take them.
- **The files are part of the input.** A host that keeps drawings keys them by the content of every file it gave.

**The registry.** A host does not hand each render loose files. It builds a `MockupRegistry` from them once, and
gives that to every parse and render.

- **Built from text.** `MockupRegistry.Build` takes each preset and library as a name and its text, with the default
  preset and the default libraries. STM still opens no file: the `stm` command and the host read them.
- **Checked once.** The build parses every file, holds it to the subset, follows each library's `use` and settles
  a name defined twice. A broken library is reported with its file, line and column when the registry is built,
  and not again on every render.
- **Built for lookup.** It holds each component as a parsed tree with its props and slots, and each rule with its
  specificity, found by the tag, class or id its selector ends in. A render expands only the components its source
  uses.
- **Immutable.** A built registry never changes, so every thread and every `Mermaid` shares one, as they share
  `IconRegistry.Default`. It is data and not a cache.
- **Changed by building another.** `With(name, text)` gives a new registry that reuses the parsed form of every
  file that did not change, so an editor that saves one library pays for that file alone.
- **Layered.** A registry is built on another: STM's own, with `wireframe`, `clean`, `none` and the
  [built-in components](#the-built-in-components), then a consumer's for its app, then a project's.
- **Named in the result.** A registry has a `Version`, a hash of its files' content. A host that keeps drawings
  keys them by the source, the version, the look and the state.
- **Given in two places.** The mockup module takes a registry when a `Mermaid` is built, and `ParseOptions` and
  `RenderOptions` take one for a single call, as a host with many projects needs. A parse takes it too, because a
  component's name and props are checked when the source is parsed.
- **Read by tools.** `stm` lists the components and props of a registry, which is what a host hands an agent.

As built, the registry does these too:

- **A name is a CSS identifier**, such as `app` or `design-system`, and never a path. One name is a preset or a
  library, not both. A file of a registry replaces one of the same name in the registry it is built on.
- **A preset holds only `style`**, with a rule for each class of [Presets](#presets). Its custom properties start
  from `wireframe`'s and its `:root` rule sets its own. A library holds `style`, `components` and `use`, and a key of a
  source, such as `canvas` or `body`, is a problem in either. A file may have front matter, which is read and dropped.
- **A library has no states**, so an `in` in the body of one of its components is a problem that says to give the use
  `in`.
- **A use resolves where it is written.** A use in a library's body names a component that library sees: its own,
  then those of the libraries it uses, then those of `standard`. A source's own components and its libraries' never
  replace one a library's body names.
- **Checked when it is built.** The build checks each library's uses of components, their props and slots, a
  component that uses itself, and each `$name` and `if` its bodies read. A problem that only a source's props or
  place make, such as a `tr` that a source uses outside a table, is found when that source is parsed, and it too has
  the library's file.
- **A problem names its file** in `MermaidDiagnostic.File`, the name the host gave, with the line and the column in
  that file. A warning of the render about a library's element or declaration names it the same way.
- **Two libraries that define one name.** Of a source's libraries, the default libraries and then those of `use`,
  the later wins, and the render gives the warning `Shadowed` at the later's name in `use`. A library that uses two
  such gives it in `MockupRegistry.Warnings` when it is built.
- **`stm mockup --components`** prints `MockupRegistry.Components`: each component under the library that defines
  it, with its props and their defaults, its named slots, and whether a use's children are drawn. `--json` prints
  them as a JSON array. `stm mockup --check` prints a problem of a preset or a library at that file's path, and its
  `--json` gives the path as `file`.
- **`Version`** is two 32-bit FNV-1a hashes of each file's kind, name and text, of the defaults and of the version of
  the registry under it, as 16 hexadecimal digits, so it is the same in every process and package.
- **`With` checks again** only the libraries whose files, or those of the libraries they use, changed. A render of a
  `MermaidDocument` draws with the registry its parse read, and `RenderOptions.MockupRegistry` is read when a render
  parses its source.

**What consumers do with them.** These are each consumer's to design, and they are here to show what the inputs are
for.

- A consumer ships a preset and a library of its own, in its app's colours and parts, so a mockup of one of its
  screens looks like its app.
- A consumer keeps each project's preset and libraries as files in the project's repository, so every machine reads
  the same ones. It gives them to every render of that project, the libraries as default libraries.
- A consumer's tool for agents lists the components and props of those libraries, from what `stm` prints.

**Built from the project's repository.** A mockup is styled as the app is when its preset and library come from the
app's own code. STM reads no project code, so a consumer's tool or an agent builds them, in three layers:

- **The tokens, by a script.** It reads the colours, radii, spacing and font sizes where the project keeps them, such
  as CSS custom properties, a Tailwind config or a Flutter `ThemeData`, and writes the preset's `:root` rule. It
  runs in the project's CI, so the preset cannot drift from the app.
- **The components, by an agent.** It reads each component's source and writes a component of the same name, with
  its props and slots. `stm mockup --check` holds what it writes to the subset.
- **The check, by picture.** The project draws each component with STM and compares it with the app's own picture
  of that component, such as a Storybook story or a Flutter golden file, as STM compares itself with mermaid.js.
  A component that has drifted fails the comparison.

The app's font and icons come through `ITextMeasurer` and `IIconProvider`, so a text is as wide as in the app and an
icon is the app's. What stays different is what the subset leaves out: a grid beyond columns is written as rows or a
table, and a shadow has no blur.

## In mermaid.js

A mermaid.js host draws a mockup through the npm package `splash-the-musical-mermaid`, whose source is
`tools/mermaid-mockup`. It registers the keyword `mockup` with mermaid's `registerExternalDiagrams`, as
`packages/mermaid-zenuml` registers ZenUML, in one call:

```js
import mermaid from 'mermaid';
import mockup from 'splash-the-musical-mermaid';

await mermaid.registerExternalDiagrams([mockup]);
mermaid.initialize({ startOnLoad: true });
```

Then a `mockup` block in a `mermaid` fence draws the SVG that `stm render` draws of it. The package is not on npm yet,
as [Not built yet](#not-built-yet) says, and `tools/mermaid-mockup/build.sh` writes its tarball.

- **What it gives STM.** mermaid.js reads the front matter and the directives itself. It hands a diagram the text after
  them, the front matter's `title`, and the config it merged from `initialize`, the front matter and the directives.
  The renderer gives STM that text with the title in a front matter of its own, the merged config as
  `RenderOptions.SiteConfig`, and the svg id mermaid.js chose. It replaces the svg element mermaid.js made with STM's,
  so mermaid's own stylesheet is not drawn. STM measures text with its width tables and not the browser's.
- **What a page loads.** The package's entry holds the detector alone. mermaid.js loads the rest, with
  `splash-the-musical`, the first time it draws a mockup. esbuild writes that part as a chunk of 4.7 MB, 1.2 MB
  gzipped, because `Mockup.Default` is a `Mermaid` and `Mermaid.CoreModules` names every diagram type.
- **Problems.** A source STM refuses throws STM's message, with the line and column of the source as it was written,
  because the front matter the renderer writes takes as many lines as the one mermaid.js took away. `mermaid.parse`
  throws it, and `mermaid.run` draws mermaid's error diagram. A warning goes to mermaid.js's log, which prints it at
  `logLevel: 'warn'`.
- **The security levels.** Under `strict`, mermaid's default, DOMPurify keeps every element and attribute of the SVG.
  Under `loose` nothing cleans it, and under `sandbox` it is drawn in mermaid's iframe.
- **The test.** CI's `mermaid-mockup` job runs `mise run mermaid-mockup`, which is `tools/mermaid-mockup/test.sh`. It
  loads the oracle's pinned mermaid.js and the package as esbuild bundles it into headless Chromium. It draws every
  case of `corpus/mockup` in a fence of its own, the cases of `tools/mermaid-mockup/test/cases`, corpus cases under
  other site configs, three fences in one `mermaid.run`, and one `mermaid.render`. `MermaidMockupSvgsTests` writes
  .NET's SVG of each with the same site config and id. mermaid.js writes the svg element out with `innerHTML`, so a
  `<rect/>` comes back as `<rect></rect>`. The test reads both with the page's HTML parser, and each must give the same
  tree.

What the tests showed of the inputs that differ from a render by STM:

| Input | Under STM | Under mermaid.js |
|---|---|---|
| The `animation:` block | Plays, as [Animation](#animation) says | mermaid.js hands a diagram only the front matter's `title` and `config`, so the block is dropped. The source draws as STM draws it without the block |
| `config.layout` | `mockup`, or left out | The same. mermaid.js takes `mockup` from the front matter with no warning, and its default `dagre` in the merged config changes nothing |
| The look | The host's, as the table under [What a host gives a render](#what-a-host-gives-a-render) has it | mermaid's `theme`, `themeVariables`, `fontFamily` and `look`, from `initialize`, the front matter or a directive, which STM reads as its own config. `dark` takes the preset's dark values, and `base` with `darkMode` and a `background` gives the look's values, as [Custom properties](#custom-properties) has it. STM's own looks and colour schemes cannot be named |
| The state | `RenderOptions.State` and `stm render --state` draw one state | Every state is drawn in a row with its name under it, as a host that cannot flip draws them |
| Data, presets and libraries | A host gives them with `RenderOptions.Data`, `MockupRegistry` and the command's options | A host gives none. The source's own sets and components and the built-in library `standard` draw |
| An HTML attribute in double quotes | Read as written | mermaid.js's `cleanupText` writes each `="…"` inside a `<…>` as `='…'`. A value that holds an apostrophe, as `placeholder="Alex's name"`, then ends at it, and STM refuses the rest. `&#39;` in place of the apostrophe draws as STM draws it. The YAML form is not changed |
| A long source | Held to `ResourceLimits` | mermaid.js draws a source longer than its `maxTextSize`, 50,000 characters by default, as its own error flowchart, and the package never sees it. A host raises `maxTextSize` for a larger mockup |

## Problems

A problem has a line, a column, a code and a message that says what to write, as the animation's problems do:

```text
plans.mockup:14:7: error UnknownProperty: 'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.
plans.mockup:22:9: error UnknownTag: 'detials' is not a tag. The tags are div, p, h1, h2, h3, h4, h5, h6, pre, header, nav, main, section, aside, footer, article, ul, ol, li, label, span, a, strong, em, small, button, input, select, textarea, img, icon, hr, table, tr, th, td, b, i, u, s, mark, kbd, code, blockquote, figure, figcaption, form, thead, tbody, tfoot, fieldset, legend, option, caption, progress, details, summary and dialog.
plans.mockup:9:23: warning Approximated: 'box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2)' is drawn without its blur, as 0 4px rgba(0, 0, 0, 0.2).
plans.mockup:31:11: warning TextCut: The text 'Delete version 1' is 148 px wide in a box of 96 px, and is cut. Give its box more room, or the text fewer words.
```

- **Errors** refuse the render: YAML the reader refuses, HTML the reader refuses with the code `Html`, an unknown key, tag, attribute, selector, property or
  value, a property that changes layout outside the subset, a grid outside the shape [Grids](#grids) gives, a box
  inside a line of runs, an id used twice, a prop that is missing, and a name that names no state, set, field,
  component, prop, slot or library.
- **Warnings** come with the picture, in `RenderOptions.Diagnostics`: a text cut by its box, a box drawn outside the
  canvas, a rule that matches no element, an icon the host does not have, text with a contrast under 4.5 to 1 on its
  background, and a box an animation names that a rule hides. Each is given once for an element, however many states draw it. Their codes are these:
  - `TextCut`: a text wider or taller than its element's content box, or placed past it, with both sizes in the
    message. It says whether the box cuts the text or the text runs past it. A text an ellipsis ends, a field's value
    or placeholder, an img's alt and the lines a textarea does not show are cut too.
  - `OffCanvas`: a box that reaches past an edge of the canvas, with how far. What is inside it is not reported
    again, and nor is a box inside one that clips, unless it is a positioned box the box that clips does not hold, as
    [Properties](#properties) says.
  - `UnmatchedRule`: a selector of the source's `style` that matches no element in any state, at the selector. A
    selector that names the class `dark` matches in the other look, and is not reported.
  - `LowContrast`: a text whose colour has a contrast under 4.5 to 1 with the backgrounds under it, painted over white
    in the order of the tree. A placeholder and an alt are drawn dimmed on purpose and are not held to it.
  - `UnknownIcon`: an icon the host does not have.
  - `HiddenTarget`: a box an animation names that a rule hides in the step's state, so its action draws nothing. A
    box inside a box the animation names is not reported.
- **The warning `Approximated`** is a property drawn as near as the subset can, from the table of
  [Approximated properties](#approximated-properties): a `box-shadow` drawn without its blur, without its second
  shadow or not at all for `inset`, a `text-shadow` dropped, a gradient drawn as its first colour, a `url()`
  background dropped, a `transform` drawn without its `rotate()`, `scale()`, `skew()` or `matrix()`, a `filter` or
  `backdrop-filter` dropped, `cursor`, `pointer-events`, `user-select`, `transition`, `animation`, `will-change` and
  the font smoothing properties dropped, a rule of `:hover`, `:focus`, `:focus-visible`, `:active` or `:visited` that
  matches nothing, and a property a run cannot take. Its message gives the declaration and what was drawn.
- **Limits** are `ResourceLimits`', with the element count against `MaxElements` after every repeat has run, once
  for each state the render draws, so the states of a render of every state are held to it together. The parse counts the elements too, so a source past the limit is refused before it
  is laid out. The parse checks `RenderDeadline` and the call's token before each element, the layout before each
  element of each state, and the drawing before each box and text.

## What an agent is given

An agent has seen Mermaid where it learned to write, and it has not seen this language. So what it needs to write a
mockup comes from STM, in three forms:

- **A reference of one page.** `stm mockup --reference` prints the tags, the attributes, the selectors, the
  properties with their values, the preset's classes and the built-in components with their props, slots and
  classes, and `Mockup.Reference` is the same text for a host. It is written from the tables the parser reads:
  `MockupParser.TagGroups`, `AttributeTable` and `BodyKeyTable`, `MockupSelector.Forms`, `MockupProperties.Table`,
  which refuses every property outside it, `MockupPresets.ClassGroups`, and the library `standard` with
  `MockupStandard.UseClasses`. `MockupReferenceTests` probes the parser with the tags, attributes, selectors,
  properties and keywords an agent writes by habit, and fails when what the parser takes and what the page prints
  differ. The page lists only what is built. A host puts it in the agent's instructions.
  It also says what an agent cannot see in a table of properties, which four agents in a trial each asked for:
  the default font size, line height and colour of each tag, the default size of an icon and of a control, what an
  absolutely positioned box is placed against, whether a text wraps and what an ellipsis needs, and one worked
  example of an icon beside a label. `MockupReferenceTests` holds those defaults to the cascade and draws the example
  with no warning. The page lists the [approximated properties](#approximated-properties) with what each draws.
- **The project's components.** `stm` lists a library's components and their props, as [Libraries](#libraries)
  gives.
- **Problems that say what to write.** `stm mockup --check` prints each problem as `stm animate --check` does, as
  `<file>:<line>:<column>: <severity> <code>: <message>`, with the warnings of a render of every state after the
  problems of the parse. It exits with 1 when one is an error, and `--json` prints them as a JSON array of their
  code, severity, message, line and column. A source past `MaxElements` is the error `LimitExceeded`. An
  agent that writes from habit outside the subset, such as `float: right` or
  `repeat(auto-fill, minmax(200px, 1fr))`, is told the supported form and corrects it in its next turn. The habits
  decision 26 names draw without a correction.

The parts of the syntax are ones an agent knows: YAML, HTML's tag names, a CSS selector as an element's key, and CSS
text. What the reference has to teach is how they are put together here and where the subset ends.

## From an HTML prototype

A person or an agent often builds a screen as one HTML file first, because a browser shows it at once.
`stm mockup --from-html prototype.html > prototype.mockup` converts that file into a mockup, and
`Mockup.FromHtml` is the same conversion for a host. `MockupFromHtml` is its code. It makes the prototype's tree into
one [the html form](#the-html-form) takes, as the parts below give, and reads that tree into elements with the html
form's own reading, `MockupParser.ReadConverted`. Where the html form gives an error, the converter gives the same
problem as a warning and drops what it is on. The mockup is written in
[the canonical form](#the-canonical-form), and `stm mockup --check` passes on it. `--width` sets `canvas.width`, which
is 800 when it is left out. The mockup names the preset `none`, because a prototype styles itself.

It is for a prototype a person or an agent writes: one file, `<style>` blocks, flexbox and semantic tags. It is not
for a built site or a framework's app, whose page a script fills in and whose CSS STM does not fetch.

- **The tree.** `HtmlReader` reads the HTML as a browser recovers from it, and each problem it finds is the warning
  `Html`. `html`, `head` and `body` give their content to the canvas, and `meta`, `title` and `base` draw nothing.
  The tags of [Elements](#elements) map one to one. `svg` and `canvas` are an `img` placeholder, with the `alt` of
  their `aria-label` and the size of their `width` and `height`. `menu` is a `ul`. Another tag of text inside a line,
  such as `time` or `abbr`, is a `span`, and any other tag is a `div`, each with the warning `UnknownTag`. `script`,
  `template`, `noscript`, `link`, `datalist` and an input of type `hidden` are dropped with the same warning.
- **Text.** White space collapses as a browser collapses it, except in a `pre`, which keeps its text as written, and
  a `code` under it. An element of text alone holds its text. A line with a bold word, a link or code in it is
  [runs](#text-inside-a-line), and a run keeps its classes and an `a`'s `href` and drops its id and style. An element
  that holds one inline element and no text holds it as a box. Text beside a box is wrapped in a `span`. A `$` that a
  mockup would read as a field is written `$$`, so it draws as written.
- **Attributes.** `id`, `class` and `style` are kept, and so are the attributes of the table under
  [Elements](#elements) on the tags that take them. `checked`, `selected` and `open` are true when they are present,
  as in HTML. An input of type `submit`, `button` or `reset` is a `button` with its value as its text. `hidden` is
  `display: none`. An img's `width` and `height` are its size. `in`, `each`, `if` and `slot` are dropped with the
  warning `UnknownAttribute`, because a converted mockup has no states, data or components, and a `$` in a class or
  a style is not read as a field. Every other attribute the html form refuses is dropped with its problem: one that is
  not a mockup's, such as `data-*`, `aria-*`, `for` and an event handler, with `UnknownAttribute`, and one of another
  tag, such as a button's `type` or an input's `name`, with `InvalidElement`. An id that is not a CSS identifier or
  that an element before it has, and a class that is not a CSS identifier, are dropped too.
- **Structure.** A table's caption, head, bodies and foot are put where a browser draws them, a details' first
  summary and a fieldset's first legend go first, and a details without a summary gets `summary: Details`, as a
  browser shows it. An `optgroup` gives its options to its select. What a list holds beside its items is in an item
  with `list-style-type: none`. A row, a cell, a row group, an item or an option outside its parent is a `div`, and
  text or an element a table, a row or a select cannot hold is dropped, each with the warning `InvalidElement`.
- **CSS.** Each `<style>` block is read with `MockupCssReader` into the body's `style`, and each `style` attribute
  into the element's. An at-rule, such as `@media` or `@import`, is dropped with what it holds. A selector outside
  [Selectors](#selectors), such as `*` or one with a pseudo-element, or one that names a `state-` class, is dropped,
  and a rule loses only that selector. A selector that starts with `html` or `body` is `:root`, and the body's
  `style` attribute is a rule for `:root`. A declaration the subset refuses is dropped with its code, and one the
  subset [approximates](#approximated-properties) is kept. `!important` is dropped and its declaration kept. A
  `font-family` of several families is kept as the first STM measures, with the warning `Approximated`. A row's
  border, padding and margin and a cell's margin are dropped, because a table does not take them.
- **A browser's defaults.** A mockup's box is a flex column, where a browser's `display: flex` is a row and its inline
  elements share a line. So each rule and style attribute that makes a box `display: flex` without a direction gets
  `flex-direction: row`, and the tags a browser lays out inside a line that the tree has as boxes, such as `button`,
  `input` and `span`, are `display: inline-block`. A tag the tree also has as a run is left out, because a run takes
  no `display`. These rules come first, so every rule of the HTML wins over them. A browser's default margins and
  its controls' borders are not carried, as the preset `none` has neither.
- **The check.** The converter parses and renders the mockup it writes. A declaration the cascade refuses, such as a
  `var()` of a custom property no rule sets, is dropped with the cascade's message at its place in the HTML, and the
  mockup is written again. A problem it cannot drop is an error at the element.

Each warning is printed on standard error as `<file>:<line>:<column>: warning <code>: <message>`, with what was
dropped and what the subset takes in its place, so an agent fixes the HTML and converts it again. HTML that holds no
element, such as a text or a YAML file, is the error `Html`, and the command exits with 1. A usage error exits with 2.

## From a schema

`stm mockup --from-schema user.schema.json > user.mockup` writes the mockup of the form a person would fill in for a JSON
Schema, which an author edits, restyles or gives states. `Mockup.FromSchema` is the same conversion for a host. It draws
nothing itself. `MockupFromSchema` is its code. It reads the schema with the reader of
[the type `jsonschema`](json-schema.md), so the same text that `stm render` draws gives a form, and a problem has the
same message and place. The mockup is in [the canonical form](#the-canonical-form), and `stm mockup --check` has no
problem with it. `--width` sets `canvas.width`, which is 480 when it is left out.

![The form New order that the command writes: a required Email with its help text, a Delivery select that shows standard, a fieldset Address with a required Street and City, a Gift note and the button Submit](mockup/form.png)

`--focus` names the schema to convert as [`stm render --focus`](json-schema.md) does, such as `address` or
`$defs > Address`. Without it the form is of the root.

### A body of an OpenAPI spec

A file whose first key is `openapi` is read with the reader of [the type `openapi`](openapi.md), and `--focus` is the
trail that `stm render --focus` takes through its paths, to a request body or to any schema below an operation:

```bash
stm mockup --from-schema api.yaml --focus '/orders > POST > body' > order.mockup
```

- **A body** is its first media type that has a schema. `body > text/plain` names another one.
- **The heading** is the schema's `title`, or its name in words, or else the operation's `summary`.
- **A spec without `--focus`** is an error that lists the focus of each body with a form, so the next call can copy one.
  A body whose schema describes no value, such as `type: object` alone, is not listed.
- **A focus that names no schema** is an error that says where it stops. At a path or an operation it lists the bodies
  below.

Each problem is printed on standard error as [`--from-html`](#from-an-html-prototype) prints it, and an error exits
with 1. A usage error exits with 2.

### What the form holds

| Schema | Form |
|---|---|
| A string | An `input`. The formats `email`, `date`, `password`, `uri` and `phone` give it that `type`, and any other format gives it none |
| A string with a `minLength` or `maxLength` over 120, and no `format` or `pattern` | A `textarea` |
| `number`, `integer` | An `input` of type `number` |
| `boolean` | A check box with its label beside it |
| `enum`, or a `oneOf` of `const` schemas | A `select` of the values, or of the schemas' titles |
| `const` | An `input` that shows the value. A boolean one is a check box that only a `default` or an example checks, because `const: true` is often what a person has to agree to |
| An object with fields | A `fieldset.panel` with the label as its `legend` |
| An object that lists no fields | A `textarea` |
| An array of plain values | One control and the button Add |
| Another array | A `fieldset.panel` with one item and a button such as Add book. A tuple has a field for each place |
| `oneOf`, `anyOf` | A `select` of the schemas, and the fields of one. A choice of one schema and `null` is that schema |
| `allOf` | One form of the fields of every member |
| No type, a list of types, or `true` | An `input` |

- **A label** is the field's own `title`, or else its name in words, such as Shipping address for `shippingAddress`,
  Postal code for `postal_code` and Customer ID for `customerId`. The title of a schema that a `$ref` refers to is not
  a label, because two fields may refer to one schema.
- **A required field** has the mark `span.fail: "*"` after its label, and so has the select of a choice that stands for
  one. The `description` is a `small.muted` under the control, its first paragraph alone.
- **A value** is the `default`, or the first of `examples`, or OpenAPI's `example`. One of an object or an array around
  the field comes before the field's own. Without one the control is empty, and a select has an empty option first. STM
  makes no value up. So a value of `auto` is written `"auto "`, because `value: auto` would be one that STM makes up.
- **A choice** shows the first schema, or the one whose `const` field has the value given. The select stands for the
  field that is a `const` in every schema, or for the one OpenAPI's `discriminator` names, and that field is not drawn
  again. The select has that field's label and help text, and its `default` or example picks the schema. What the object
  around the choice says of the field comes before what the chosen schema says. Without such a field the label is Type.
  The help text is the chosen schema's `description` when the field has none.
- **A group that the form does not open** is a button that names its schema, such as Add book: a schema inside itself,
  a fieldset inside three others, and a `$ref` out of the document. So a schema that contains itself gives a form that
  ends.
- **Left out** are a field that is `readOnly` or whose schema is `false`, and what `if`, `dependentSchemas`, `not` and
  `patternProperties` say, because one picture of a form has no moment at which a condition starts to hold.
- **A root that describes no value** and has `$defs` or `definitions` gives a form with a field or a group for each of
  them, and a warning. Without them it is an error, and the result is `null`.
- **The look** is the default preset's, with its classes `panel`, `row`, `grow`, `muted`, `fail` and `primary`. The form
  has a `style` block of at most four rules, because the presets have no class for the space between fields, and because
  an input, a select and a textarea have different widths without one. The canvas is 480 pixels wide, or as wide as the
  call says.
- **A text that its box would cut** is cut in the source, with `…`. A plain string whose value is too long for an input
  is in a textarea. The widths are those of the default preset and font.
- **A form of more elements than `MaxElements`** is refused with a `MermaidResourceLimitException`, as a mockup is.

## The engine

`config.layout` is `mockup`, an engine in `SplashTheMusical.Layout` that lays out a tree of boxes. It is not an
`ILayoutEngine`, which takes a `LayoutGraph` of nodes, groups and edges.

The engine's code is named PickwickTriplets. It is the folder `src/SplashTheMusical.Layout/PickwickTriplets`, beside
`DeathRattleDazzle`, and its classes start with `Pwt`, such as `PwtBox`, `PwtFlex` and `PwtTable`, as that engine's
start with `Dread`. A source still writes `mockup`.

- **It implements CSS's flex layout algorithm, the table rules, the simple grids and the legend of a fieldset
  above**, and nothing else of CSS layout.
- **Its oracle is Chromium.** Each corpus case is the same tree and styles as an HTML page, and the comparison is of
  boxes within a tolerance and of rasters, as L3 and L4 are for the Mermaid types.
- **The pages use the oracle's bundled fonts**, Liberation Sans in `tools/oracle/fonts` for `--font` and Liberation
  Mono for `--mono`, whose widths STM's tables have from the same files. So text width is not a source of difference, as the plan's Font control section says of the
  Mermaid types.
- **It measures text through a callback**, because the layout project does not reference the core, where
  `ITextMeasurer` is. Line breaking is shared code, new with this type.
- **It is written in InauguralSwim's subset from its first commit**, with `swim check` on its folder, as
  `tools/swim/check.sh` holds `src/SplashTheMusical.Layout/DeathRattleDazzle`.

The engine has no design of its own. [corpus/mockup/README.md](../corpus/mockup/README.md) describes the cases that
hold it to Chromium.

## Cost

The goal is a load and render of a large mockup in under 5 ms under AOT. Large is 1,000 elements after every component
and repeat has run, with its registry already built. A screen such as AgentDriver's New chat is 139. The goal is not
met yet: a local run puts the large mockup at 3.2 to 4.8 ms at its fastest and 6.1 ms at its paired median, as the
table below gives.

- **The benchmark set has a small and a large mockup.** `corpus/benchmarks/mockup-small.mockup` is a screen of 140
  elements and `mockup-large.mockup` one of 1,000, both drawn with the library `standard` and made-up rows, with no
  warning. `StmBenchmarks.AddMockup` adds them as `StmBenchmarks.Own`, the cases of STM's own types, which the
  manifest `corpus/benchmarks/cases.txt` does not hold because mermaid.js draws none of them. They are measured in the
  stages `parse`, `layout`, `render`, `render-attributes` and `write`, through `Mockup.Default`, whose registry
  `MockupRegistry.Default` is built once before the first measured call. `StmBenchmarksTests` holds their element counts.
- **The `budget` job holds their render.** Mermaider draws no mockup, so `docs/benchmarks/own-budget.txt` holds each
  render as the stage `render-own`, which the paired program times against Mermaider's render of `flowchart-large`, a
  fixed amount of work that no change to STM moves. Each row starts with an `open` line under #847, and a later pull
  request sets its time and bytes lines from what CI's `budget` job prints, as the `render-dread` rows were set.
- **The cascade looks a rule up by the key of its selector.** `MockupCascade` puts each rule in one bucket, by the id,
  else the first class, else the tag of the compound its selector ends in, and tries on an element only the rules of
  its id, its classes and its tag, and those of none of them. A selector of a moment, such as `:hover`, is in no
  bucket. The large mockup's elements try about 9 of its 293 rules each, where they tried all 293.
- **Presets and libraries are parsed once**, when the [registry](#what-a-host-gives-a-render) is built. A render
  then pays for its source alone.

Measured on an Apple M3 Pro under native AOT, with `OptimizationPreference` set to `Speed`, at a load average of 26 to
75 from other work. Each cell is a parse and render of the source with `Mockup.Default`. The fastest call is of about
100 to 1,800 calls after a warmup of 3 s, in two to four runs of each build, because the load moved the medians by a factor of 3
between runs. The paired median is the paired program's `render-own` stage, 300 rounds against Mermaider's render of
`flowchart-large`, which took 1.39 ms. Bytes are exact.

| Mockup | Before, fastest | After, fastest | After, paired median | Before, bytes | After, bytes |
|---|---:|---:|---:|---:|---:|
| mockup-small | 1.23 to 1.46 ms | 0.50 to 0.57 ms | 0.80 ms | 939,912 | 898,632 |
| mockup-large | 7.7 to 11.2 ms | 3.2 to 4.8 ms | 6.12 ms | 6,298,296 | 5,215,512 |

Before the index, 70% of the large render's samples were in the cascade's matching. After it, about a quarter of a
render is the garbage collector, a third the cascade's application of declarations, a fifth the drawing and a sixth
the parse. Parsing the large mockup takes 0.47 ms and allocates 985,112 B, where it took 0.57 ms and 1,695,184 B,
because a made-up value no longer builds a string for each word it tries.

What is not done yet:

- **The goal of 5 ms**, under #847. The next costs are those of the paragraph above.
- **The budget lines.** The `render-own` rows are `open` until CI's `budget` job has measured them, under #847.
- **The allocations of a style.** A `MockupStyle` holds eight arrays, and the cascade parses each declaration's value
  on each element it applies to, so a render of the large mockup allocates 5 MB. The cascade and the layout keep no
  buffer between calls, so `MermaidBufferPool` holds nothing of theirs yet, under #847.

## What stays out

- **Layout beyond flex, tables and simple columns**: named areas, placement by line, rows of a set height, block
  layout, floats and collapsing margins. `display: block` is a flex column, which stacks as a block
  does.
- **A box inside a line.** A run of text is never a box, so a badge or a button in the middle of a sentence is not
  drawn there. A `.row` of the text and the badge is.
- **Behaviour.** No taps, no navigation, no forms that submit and no data actions. A screen that must behave is the
  running app. A walk's `type` and `press` are drawn as a person would do them, and run nothing.
- **Scripts, external images, external fonts, and links that are followed.** An `a` is drawn, and its `href` goes
  nowhere.
- **Media queries, pseudo-elements and `!important`.** `transition` and `animation` are dropped with a warning.
- **Formatting of numbers and dates.**
- **Another diagram inside a box**, such as a flowchart beside its legend. It fits the tree as one more tag, and it
  is a later design.

## Open questions

1. **Pure YAML.** With the keyword as a key, `mockup:`, the file is a YAML stream of two documents that any YAML
   tool reads and a JSON Schema checks. The keyword line as Mermaid writes it gives that up. Is the keyword line
   worth it?
2. **`in` beside the state classes.** They are two ways to hide an element. Is the short form worth the second way?
3. **A library drawn by itself.** A file with no `body` draws nothing. Should it draw a sheet of its components,
   each with its name and its props, so a person can check a library against the real ones?

## Sources

- [docs/animation.md](animation.md), for the `animation:` block, its actions, targets, presets and problems.
- [docs/adding-a-diagram-type.md](adding-a-diagram-type.md), for a module's parts and the rules a Mermaid type keeps.
- [docs/looks-and-svg-writers.md](looks-and-svg-writers.md), for the attribute output, shadows without `filter` and
  what flutter_svg draws.
- `src/SplashTheMusical/Rendering/CssSelector.cs` and `CssDeclaration.cs`, for the selectors and properties STM
  holds today.
- `src/SplashTheMusical/Parsing/YamlReader.cs` and `src/SplashTheMusical/MermaidValue.cs`, for the YAML STM reads.
- `src/SplashTheMusical/Diagrams/ILayoutEngine.cs`, for what a layout engine takes today.
- `src/SplashTheMusical/Diagrams/DiagramModuleBase.cs` and `DiagramRenderContext.cs`, for the internal hooks an
  animated type overrides.
- `src/SplashTheMusical/AnimatedSvg.cs`, `MermaidOptions.cs` and `AnimationOptions.cs`, for `FrameAtStep`,
  `RenderOptions` and `AnimationOptions.Ending`.
- `tools/SplashTheMusical.Upstream/GrammarHeaders.cs`, for the folder `GrammarHeaderTests` reads.
- [docs/mermaid-parity-plan.md](mermaid-parity-plan.md), for the oracle's font under Font control.
