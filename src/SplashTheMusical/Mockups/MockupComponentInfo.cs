using System.Diagnostics.CodeAnalysis;

namespace SplashTheMusical;

/// <summary>
/// A component of a library of a <see cref="MockupRegistry"/>, as a host lists it for an agent, so the agent writes
/// names and props that exist.
/// </summary>
/// <param name="Name">The name a source writes as a tag, such as <c>PlanCard</c>.</param>
/// <param name="Library">The name of the library that defines it.</param>
/// <param name="Props">Its props in the order the library writes them.</param>
/// <param name="Slots">The names of the slots of its body in the order they come, with the default slot, which a use's children go to, as the empty name.</param>
[Experimental(Mockup.DiagnosticId)]
public sealed record MockupComponentInfo(string Name, string Library, IReadOnlyList<MockupPropInfo> Props, IReadOnlyList<string> Slots);

/// <summary>A prop of a <see cref="MockupComponentInfo"/>.</summary>
/// <param name="Name">The name a use gives it by, and its body reads as <c>$name</c>.</param>
/// <param name="Default">The text a use that does not give it draws, or <c>null</c> when a use must give it.</param>
[Experimental(Mockup.DiagnosticId)]
public sealed record MockupPropInfo(string Name, string? Default);
