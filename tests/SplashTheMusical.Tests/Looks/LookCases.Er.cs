namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	public const string Er = "erDiagram\n  CUSTOMER ||--o{ ORDER : places\n  ORDER ||--|{ LINE-ITEM : contains\n  CUSTOMER }|..|{ DELIVERY-ADDRESS : uses\n";

	static partial void AddEr(List<(string Name, string Source)> cases) => cases.Add(("er", Er));
}
