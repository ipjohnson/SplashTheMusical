using System.Globalization;
using SplashTheMusical.Diagrams.Er;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>Which foreign key column a relationship is about, by the names in the source, and where no column is picked.</summary>
public class ErForeignKeysTests
{
	/// <summary>The column of each relationship as <c>TABLE.column</c>, or <c>-</c> for none.</summary>
	private static string Find(string source)
	{
		var db = ErDb.From((ErDocument)Mermaid.Default.Parse("erDiagram\n" + source));
		var found = new List<string>();
		foreach (var (key, relationship) in ErForeignKeys.Of(db).Zip(db.Relationships))
		{
			var entity = db.Entities.Find(e => e.Id == (key is { AtA: true } ? relationship.EntityA : relationship.EntityB));
			found.Add(key is { } at ? string.Create(CultureInfo.InvariantCulture, $"{entity!.Name}.{entity.Attributes[at.Column].Name}") : "-");
		}

		return string.Join(", ", found);
	}

	private static string One(string table, params string[] columns) =>
		$"{table} ||--o{{ ORDER : has\nORDER {{\n{string.Join('\n', columns)}\n}}";

	[VerifyTest]
	[Row("CUSTOMER", "customer_id")]
	[Row("CUSTOMER", "CustomerId")]
	[Row("CUSTOMER", "customerid")]
	[Row("CUSTOMER", "fk_customer")]
	[Row("CUSTOMER", "customer")]
	[Row("customers", "customer_id")]
	[Row("Categories", "category_code")]
	[Row("PressAgency", "press_agency_id")]
	[Row("LINE-ITEM", "lineItemId")]
	[Row("ADDRESS", "billing_address_id")]
	public void AColumnNamesATable(string table, string column) =>
		Find(One(table, "int id PK", $"int {column} FK", "int other FK")).Should().Be($"ORDER.{column}");

	[VerifyTest]
	[Row("int id PK")]
	[Row("int customer_id")]
	[Row("int customer_id PK")]
	[Row("int buyer FK")]
	[Row("int custom_id FK")]
	public void AColumnThatIsNoForeignKeyOrNamesNoTableIsNotPicked(string column) => Find(One("CUSTOMER", column)).Should().Be("-");

	[VerifyTest]
	public void TwoColumnsThatFitAreNotGuessedBetween()
	{
		Find(One("ADDRESS", "int billing_address_id FK", "int delivery_address_id FK")).Should().Be("-");
		Find("""
			ADDRESS ||--o{ ORDER : first
			ADDRESS ||--o{ ORDER : second
			ORDER {
			  int address_id FK
			}
			""").Should().Be("-, -");
	}

	[VerifyTest]
	public void TheLabelTellsColumnsApart()
	{
		Find("""
			ADDRESS ||--o{ ORDER : billing
			ADDRESS ||--o{ ORDER : delivery_address_id
			ORDER {
			  int delivery_address_id FK
			  int billing_address_id FK
			}
			""").Should().Be("ORDER.billing_address_id, ORDER.delivery_address_id");

		// The one that is left belongs to the relationship that is left.
		Find("""
			ADDRESS ||--o{ ORDER : billing
			ADDRESS ||--o{ ORDER : "is sent to"
			ORDER {
			  int delivery_address_id FK
			  int billing_address_id FK
			}
			""").Should().Be("ORDER.billing_address_id, ORDER.delivery_address_id");
	}

	[VerifyTest]
	public void APrimaryKeyOfItsOwnNameNamesItsTable()
	{
		Find("""
			PRODUCT ||--o{ STOCK : in
			PRODUCT {
			  string sku PK
			}
			STOCK {
			  string sku PK, FK
			}
			""").Should().Be("STOCK.sku");

		// Every table may have an id, so that name says nothing.
		Find("""
			PRODUCT ||--o{ STOCK : in
			PRODUCT {
			  int id PK
			}
			STOCK {
			  int id PK, FK
			}
			""").Should().Be("-");
	}

	[VerifyTest]
	public void AColumnThatIsAnotherTablesWholeNameDoesNotNameThisOne() =>
		Find("""
			ADDRESS ||--o{ ORDER : has
			BILLING_ADDRESS ||--o{ ORDER : has
			ORDER {
			  int billing_address_id FK
			}
			""").Should().Be("-, ORDER.billing_address_id");

	[VerifyTest]
	[Row("USER", "ADMIN_USER", "approved_by_admin_user_id")]
	[Row("ADDRESS", "BILLING_ADDRESS", "old_billing_address_id")]
	[Row("CUSTOMER", "CUSTOMER_CODE", "customer_code")]
	[Row("CUSTOMER", "CUSTOMER_CODE", "old_customer_code")]
	public void AColumnNamesTheTableWithTheLongerName(string shorter, string longer, string column)
	{
		var columns = $"\nPOST {{\nint id PK\nint {column} FK\n}}";
		Find($"{shorter} ||--o{{ POST : writes\n{longer} ||--o{{ POST : approves{columns}").Should().Be($"-, POST.{column}");

		// Also where the table with the longer name has no relationship with this one.
		Find($"{shorter} ||--o{{ POST : writes\n{longer}{columns}").Should().Be("-");
	}

	[VerifyTest]
	public void AColumnThatFitsTwoTablesIsNotGuessedBetween()
	{
		const string Tables = """

			PRODUCT {
			  string sku PK
			}
			BUNDLE {
			  string sku PK
			}
			STOCK {
			  string sku FK
			}
			""";
		Find("PRODUCT ||--o{ STOCK : in\nBUNDLE ||--o{ STOCK : in" + Tables).Should().Be("-, -");
		Find("PRODUCT ||--o{ STOCK : in\nBUNDLE ||--o{ STOCK : sku" + Tables).Should().Be("-, STOCK.sku");
		Find("PRODUCT ||--o{ STOCK : sku\nBUNDLE ||--o{ STOCK : sku" + Tables).Should().Be("STOCK.sku, STOCK.sku");

		// A stock of many bundles cannot name one in its column.
		Find("PRODUCT ||--o{ STOCK : in\nSTOCK ||--o{ BUNDLE : in" + Tables).Should().Be("STOCK.sku, -");
	}

	[VerifyTest]
	public void ALabelThatTwoRelationshipsHaveDoesNotPick()
	{
		const string Columns = "\nORDER {\nint buyer_id FK\n}";
		Find("PERSON ||--o{ ORDER : buyer" + Columns).Should().Be("ORDER.buyer_id");
		Find("PERSON ||--o{ ORDER : buyer\nSHOP ||--o{ ORDER : buyer" + Columns).Should().Be("-, -");
		Find("PERSON ||--o{ ORDER : buyer\nPERSON ||--o{ ORDER : buyer" + Columns).Should().Be("-, -");
	}

	[VerifyTest]
	public void AColumnThatCannotHoldTheRelationshipIsNotPicked()
	{
		const string Columns = "\nTEAM {\nint id PK\nint captain_player_id FK\n}\nPLAYER {\nint id PK\nstring name\n}";
		Find("TEAM ||--o{ PLAYER : has" + Columns).Should().Be("-");
		Find("TEAM ||--o{ PLAYER : captain" + Columns).Should().Be("-");
		Find("TEAM }o--o{ PLAYER : has" + Columns).Should().Be("-");
		Find("TEAM |o--|| PLAYER : has" + Columns).Should().Be("TEAM.captain_player_id");

		// The label is the column's whole name, so the source names it.
		Find("TEAM ||--o{ PLAYER : captain_player_id" + Columns).Should().Be("TEAM.captain_player_id");
	}

	[VerifyTest]
	public void TheColumnIsAtTheEndWithManyRows()
	{
		// Each table names the other. The foreign key of a relationship of one to many is at the many.
		const string Columns = """

			TEAM {
			  int player_id FK
			}
			PLAYER {
			  int team_id FK
			}
			""";
		Find("TEAM ||--o{ PLAYER : has" + Columns).Should().Be("PLAYER.team_id");
		Find("TEAM }o--|| PLAYER : captain" + Columns).Should().Be("TEAM.player_id");
		Find("TEAM ||--|| PLAYER : has" + Columns).Should().Be("-");
	}

	[VerifyTest]
	public void ATableCanReferToItself()
	{
		const string Columns = "\nEMPLOYEE {\nint id PK\nint manager_employee_id FK\n}";
		Find("EMPLOYEE |o--o{ EMPLOYEE : manages" + Columns).Should().Be("EMPLOYEE.manager_employee_id");
		Find("EMPLOYEE }o--o| EMPLOYEE : reports" + Columns).Should().Be("EMPLOYEE.manager_employee_id");
	}

	[VerifyTest]
	public void AnAliasNamesATableToo() => Find("p[\"Person\"] {\nint id PK\n}\nORDER {\nint person_id FK\n}\np ||--o{ ORDER : has").Should().Be("ORDER.person_id");

	[VerifyTest]
	public void ARelationshipOfAGroupHasNoColumn() =>
		Find("subgraph sales\nCUSTOMER\nend\nORDER {\nint sales_id FK\n}\nsales ||--o{ ORDER : has").Should().Be("-");
}
