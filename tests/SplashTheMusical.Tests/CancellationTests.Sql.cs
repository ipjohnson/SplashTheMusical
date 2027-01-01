using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddSql(List<(IDiagramModule Module, string Source)> sources) =>
		sources.Add((SchemaModules.Sql, "sql\nCREATE TABLE a (id int PRIMARY KEY);\nCREATE TABLE b (a_id int REFERENCES a);\n"));
}
