namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A radar chart with a title, labelled axes, three curves, one by axis name, and the circle graticule.</summary>
	public const string Radar =
		"radar-beta\n  title Skills\n  axis js[\"JavaScript\"], py[\"Python\"], go[\"Go\"], sql[\"SQL\"], ops[\"Ops\"]\n"
		+ "  curve a[\"Alice\"]{4, 3, 2, 5, 1}\n  curve b[\"Bob\"]{2, 5, 4, 3, 3}\n  curve c[\"Carol\"]{js 3, py 2, go 5, sql 2, ops 4}\n  max 5\n";

	static partial void AddRadar(List<(string Name, string Source)> cases) => cases.Add(("radar", Radar));
}
