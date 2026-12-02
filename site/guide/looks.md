# Looks

A look decides how STM draws every diagram: its colours, line weights, corners, spacing and the styles of a few class
names. With no look named, STM draws mermaid.js's own look. Every `Mermaid` also knows six looks of STM's own, three
looks each in a light and a dark palette:

```cs
var mermaid = new Mermaid(new MermaidOptions { Look = "calm" });

// Or per render, such as when the app switches to dark mode.
string svg = mermaid.RenderSvg(source, new RenderOptions { Look = "calm-dark" });
```

`stm render --look calm` does the same on the command line. The SVG has no background of its own, so paint the look's
`StmLook.Background` behind it, such as `StmLook.CalmDark.Background`.

## What every look gives

- Calm colours, and text at a contrast of at least 4.5 to 1 with what it is drawn on, as WCAG AA asks of body text.
- A clear order of weight: nodes are strongest, groups are lighter frames, edges are a muted line colour.
- An opaque box behind each edge label, so no edge line crosses a label's text, and edge labels moved off the labels
  and nodes they would cover.
- The classes `idle`, `active`, `done` and `blocked`, which a diagram puts on a node with `class`, each in its own
  colour and told apart by more than hue: `idle` is grey with a thin outline, `active` has a heavy outline, `done` a
  solid tint and `blocked` a dashed outline. A `classDef` of the same name in the diagram wins.
- No shadow and no gradient, so the [attribute output](./attribute-output) of each look draws in flutter_svg as the
  default output draws in a browser.

## The six looks

### calm and calm-dark

White nodes with slate outlines on a cool grey, 1.5 px lines, 6 px corners and roomy spacing.

![calm](/looks/calm.png)

![calm-dark](/looks/calm-dark.png)

### paper and paper-dark

Ink outlines on warm cream, 1 px lines, nearly square corners, dashed groups and tight spacing.

![paper](/looks/paper.png)

![paper-dark](/looks/paper-dark.png)

### soft and soft-dark

Lavender nodes, 2.5 px outlines, 12 px corners and the widest spacing.

![soft](/looks/soft.png)

![soft-dark](/looks/soft-dark.png)

## Which to choose

For an app such as AgentDriver, choose `calm`. Its nodes are white or slate, so the four state colours are the only
strong colours in a diagram and stand out at a glance. Its slate palette sits beside an app's own grey and blue chrome
without competing with it, in light and in dark. `paper` suits documents more than an app, and `soft`'s heavy
outlines and wide spacing take more room than an app's panels give.

## A look of your own

A host can write its own look by implementing `IDiagramLook`: config defaults, a theme, styles for class names and
options. The
[README](https://github.com/ipjohnson/SplashTheMusical#a-look-of-your-own) shows one, and
[docs/looks-and-svg-writers.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/looks-and-svg-writers.md)
is the design.
