---
layout: page
title: Collapsible flowchart prototype
---

<div style="max-width: 1440px; margin: 0 auto; padding: 24px">

# Collapsible flowchart prototype

A prototype, not a feature. Click a subgraph's frame or title to collapse it into one node, and click that node to
expand it again. STM lays the whole flowchart out again in the browser on each click, with `layout: dread`, and the
page moves each element from its old place to its new one. Drag to pan, scroll to zoom, and find a node by its label or
id.

<ClientOnly>
	<CollapseViewer />
</ClientOnly>

</div>
