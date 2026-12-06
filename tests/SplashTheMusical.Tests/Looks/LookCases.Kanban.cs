namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>Three columns with a wrapping title, cards with tickets in links, assignees, every priority and a wrapping label.</summary>
	public const string Kanban =
		"---\nconfig:\n  kanban:\n    ticketBaseUrl: 'https://example.com/#TICKET#'\n---\nkanban\n  todo[To do]\n"
		+ "    a[Write the parser]@{ ticket: MC-1, assigned: 'knsv', priority: 'Very High' }\n    b[Measure the labels]@{ priority: 'Low' }\n"
		+ "  doing[In progress with a column title long enough to wrap]\n    c[Port the renderer so that it draws every card as mermaid.js does]@{ assigned: 'ana', priority: 'High' }\n"
		+ "  done[Done]\n    d[Ship]@{ ticket: MC-2, priority: 'Very Low' }\n";

	static partial void AddKanban(List<(string Name, string Source)> cases) => cases.Add(("kanban", Kanban));
}
