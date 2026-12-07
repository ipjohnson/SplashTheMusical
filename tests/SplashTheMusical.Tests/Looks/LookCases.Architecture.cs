namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A group with an icon, services with icons and with icon text, a junction, a labelled edge and arrowheads.</summary>
	public const string Architecture =
		"architecture-beta\n  group api(cloud)[API]\n  service db(database)[Database] in api\n  service web(internet)[Web] in api\n  service note \"Hi\"[Note]\n  junction j\n  db:L --> R:web\n  web:B -[calls]- T:j\n  j:R <-- L:note\n";

	static partial void AddArchitecture(List<(string Name, string Source)> cases) => cases.Add(("architecture", Architecture));
}
