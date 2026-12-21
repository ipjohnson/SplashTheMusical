namespace SplashTheMusical;

/// <summary>
/// A group of a diagram that a host can collapse and expand, as <see cref="Mermaid.Groups(string, RenderOptions?)"/>
/// gives it: a flowchart's subgraph.
/// </summary>
/// <param name="Id">The group's id in the source, which <see cref="RenderOptions.CollapsedGroups"/> names it by.</param>
/// <param name="Title">The group's title as the source writes it, or its id when it has none.</param>
/// <param name="Parent">The id of the group that holds this one directly, or null.</param>
/// <param name="Depth">How deep the group lies, where a group no group holds is at depth 1.</param>
/// <param name="Nodes">The nodes the group holds at any depth.</param>
/// <param name="Collapsed">Whether a render with the same options draws the group collapsed. A group inside a collapsed group is not drawn at all.</param>
public sealed record DiagramGroup(string Id, string Title, string? Parent, int Depth, int Nodes, bool Collapsed);
