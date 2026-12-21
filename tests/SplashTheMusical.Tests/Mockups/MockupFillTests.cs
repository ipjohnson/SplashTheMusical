using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// docs/mockup.md's Values STM makes up and the sets a host gives: <c>value: auto</c>, <c>fill</c>, a set given as a
/// number of rows, a set that is one record with <c>$set.field</c>, and <see cref="RenderOptions.Data"/>.
/// </summary>
public class MockupFillTests
{
	private static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [Mockup.Module]);

	private const string Form = """
		mockup
		fill: auto
		body:
		  - form:
		      - label: Full name
		      - input:
		      - label: Email
		      - input: { type: email }
		      - label: Phone
		      - input:
		      - button.primary: Save
		""";

	private static List<string?> Values(MockupDocument document)
	{
		var values = new List<string?>();
		Collect(document.Drawn, values);
		return values;

		static void Collect(List<MockupElement> elements, List<string?> into)
		{
			foreach (var element in elements)
			{
				if (element.Tag is "input" or "select" or "textarea")
				{
					into.Add(element.Value);
				}

				Collect(element.Children, into);
			}
		}
	}

	[VerifyTest]
	public void AFormWithFillAutoDrawsTheNameEmailAndPhoneOfOneMadeUpPerson()
	{
		var values = Values(MockupParserTests.Parse(Form));

		values.Should().HaveCount(3);
		var name = values[0]!.Split(' ');
		name.Should().HaveCount(2);
		values[1].Should().Be($"{name[0].ToLowerInvariant()}.{name[1].ToLowerInvariant()}@example.com");
		values[2].Should().StartWith("+1 555 01");
		values[2]!.Length.Should().Be("+1 555 0100".Length);
		var svg = Stm.RenderSvg(Form);
		svg.Should().Contain($">{values[0]}</text>");
		svg.Should().Contain($">{values[1]}</text>");
		svg.Should().Contain($">{values[2]}</text>");
	}

	[VerifyTest]
	public void TheSameSourceDrawsTheSameValuesOnEveryRender()
	{
		var first = Stm.RenderSvg(Form);

		Stm.RenderSvg(Form).Should().Be(first);
		new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [Mockup.Module]).RenderSvg(Form).Should().Be(first);
		Values(MockupParserTests.Parse(Form)).Should().Equal(Values(MockupParserTests.Parse(Form)));
	}

	[VerifyTest]
	public void ASeedGivesOtherValues()
	{
		var one = Values(MockupParserTests.Parse(Form));
		var two = Values(MockupParserTests.Parse(Form.Replace("fill: auto", "fill: { seed: 2 }", StringComparison.Ordinal)));

		two.Should().HaveCount(3);
		for (var i = 0; i < one.Count; i++)
		{
			two[i].Should().NotBe(one[i]);
		}

		Values(MockupParserTests.Parse(Form.Replace("fill: auto", "fill: { seed: 1 }", StringComparison.Ordinal))).Should().Equal(one);
	}

	private const string People = """
		mockup
		data:
		  people: 5
		body:
		  - table:
		      - tr:
		          each: people
		          class: $status
		          children:
		            - td: $id
		            - td: $name
		            - td: $email
		            - td: $status
		            - td: $steps
		""";

	[VerifyTest]
	public void ASetGivenAsANumberDrawsThatManyRowsOfPlausibleValues()
	{
		var rows = MockupParserTests.Parse(People).Drawn[0].Children;

		rows.Should().HaveCount(5);
		rows.Select(row => row.Children[0].Text).Should().Equal(["1", "2", "3", "4", "5"]);
		rows.Select(row => row.Children[1].Text).Distinct().Should().HaveCount(5);
		foreach (var row in rows)
		{
			var name = row.Children[1].Text!.Split(' ');
			row.Children[2].Text.Should().Be($"{name[0].ToLowerInvariant()}.{name[1].ToLowerInvariant()}@example.com");
			MockupMadeUp.Statuses.Should().Contain(row.Children[3].Text!);
			string.Join(' ', row.Classes).Should().Be(row.Children[3].Text);
			row.Children[4].Text.Should().Be($"Steps {row.Children[0].Text}");
		}
	}

	[VerifyTest]
	public void ASeedGivesMadeUpRowsOtherValues()
	{
		var one = MockupParserTests.Parse(People).Drawn[0].Children.Select(row => row.Children[1].Text).ToList();
		var two = MockupParserTests.Parse(People.Replace("data:", "fill: { seed: 2 }\ndata:", StringComparison.Ordinal)).Drawn[0].Children.Select(row => row.Children[1].Text).ToList();

		two.Should().HaveCount(5);
		two.Intersect(one).Should().BeEmpty();
	}

	[VerifyTest]
	[Row("input: { type: email }", "alex.morgan@example.com")]
	[Row("input: { type: tel }", "+1 555 0111")]
	[Row("input: { type: number }", "42")]
	[Row("input: { type: date }", "Mar 14, 2027")]
	[Row("input: { type: url }", "https://example.com/alexm")]
	[Row("input#phone:", "+1 555 0111")]
	[Row("input.first-name:", "Alex")]
	[Row("input.lastName:", "Morgan")]
	[Row("input: { placeholder: Your e-mail }", "alex.morgan@example.com")]
	[Row("input: { placeholder: Username }", "alexm")]
	[Row("input: { placeholder: Company }", "Quiet Fox Design")]
	[Row("input: { placeholder: Street address }", "12 Mill Lane")]
	[Row("input: { placeholder: City }", "Turku")]
	[Row("input: { placeholder: Country }", "Belgium")]
	[Row("input: { placeholder: Price }", "$960.00")]
	[Row("input: { placeholder: Status }", "Active")]
	[Row("textarea: { placeholder: Notes }", "Prepare the slides for Monday")]
	[Row("input: { placeholder: Favourite colour }", "Favourite colour 1")]
	[Row("input:", "Field 1")]
	public void AControlsKindComesFromItsTypeItsIdAndClassesOrItsPlaceholder(string control, string value)
	{
		var document = MockupParserTests.Parse($"mockup\nfill: auto\nbody:\n  - {control}\n");

		Values(document).Should().Equal([value]);
	}

	[VerifyTest]
	public void TheTypeComesBeforeTheWordsAndTheWordsBeforeTheLabelAndThePlaceholder()
	{
		const string Source = """
			mockup
			body:
			  - label: Email
			  - input.city: { value: auto, placeholder: Phone }
			  - label: Email
			  - input: { value: auto, placeholder: Phone }
			  - label: Contact
			  - input: { value: auto, placeholder: Phone }
			  - label: Email
			  - input.city: { type: tel, value: auto }
			""";

		Values(MockupParserTests.Parse(Source)).Should().Equal([MockupMadeUp.Value(MockupKind.City, 1, 1), "alex.morgan@example.com", "+1 555 0111", "+1 555 0111"]);
	}

	[VerifyTest]
	public void AControlFindsTheLabelBeforeItOrTheLabelItIsIn()
	{
		const string Source = """
			mockup
			fill: auto
			body:
			  - label: Email
			  - input:
			  - input:
			  - label:
			      - span: City
			      - input:
			""";

		Values(MockupParserTests.Parse(Source)).Should().Equal(["alex.morgan@example.com", "Field 1", MockupMadeUp.Value(MockupKind.City, 1, 1)]);
	}

	[VerifyTest]
	public void FillLeavesAWrittenValueAToggleAndASelectWithOptions()
	{
		const string Source = """
			mockup
			fill: auto
			body:
			  - input: { placeholder: Email, value: pat@example.com }
			  - input: { type: checkbox }
			  - select:
			      - option: Monthly
			  - select: { placeholder: Country }
			""";

		Values(MockupParserTests.Parse(Source)).Should().Equal(["pat@example.com", null, null, MockupMadeUp.Value(MockupKind.Country, 1, 1)]);
	}

	[VerifyTest]
	public void ValueAutoWithoutFillMakesUpThatValueAlone()
	{
		var values = Values(MockupParserTests.Parse("mockup\nbody:\n  - input: { placeholder: Name, value: auto }\n  - input: { placeholder: Email }\n"));

		values.Should().Equal(["Alex Morgan", null]);
	}

	[VerifyTest]
	public void ValueAutoInARepeatBelongsToTheRowsPerson()
	{
		const string Source = """
			mockup
			data:
			  plans:
			    - { title: a }
			    - { title: b }
			body:
			  - div:
			      each: plans
			      children:
			        - input: { placeholder: Name, value: auto }
			        - input: { placeholder: Email, value: auto }
			""";

		Values(MockupParserTests.Parse(Source)).Should().Equal([
			MockupMadeUp.Value(MockupKind.Name, 1, 1), MockupMadeUp.Value(MockupKind.Email, 1, 1),
			MockupMadeUp.Value(MockupKind.Name, 2, 1), MockupMadeUp.Value(MockupKind.Email, 2, 1)]);
	}

	[VerifyTest]
	public void AMadeUpPasswordIsTenCharactersDrawnAsDots()
	{
		var svg = Stm.RenderSvg("mockup\nbody:\n  - input: { type: password, value: auto }\n");

		svg.Should().Contain($">{new string('•', 10)}</text>");
	}

	[VerifyTest]
	[Row("email", "pat@example.com", "pat@example.com")]
	[Row("tel", "+1 555 0123", "+1 555 0123")]
	[Row("number", "42", "42")]
	[Row("date", "2027-03-14", "2027-03-14")]
	[Row("password", "secret", "••••••")]
	public void AnInputOfATextTypeDrawsItsValueAndAPasswordADotForEachCharacter(string type, string value, string drawn)
	{
		Stm.RenderSvg($"mockup\nbody:\n  - input: {{ type: {type}, value: \"{value}\" }}\n").Should().Contain($">{drawn}</text>");
	}

	[VerifyTest]
	public void ASetThatIsOneRecordIsReadAnywhereWithSetDotField()
	{
		const string Source = """
			mockup
			data:
			  user: { name: Pat Doe, email: pat@example.com }
			body:
			  - p: Signed in as $user.name.
			  - p: "Mail: ${user.email}s"
			  - input: { value: $user.email }
			""";

		var document = MockupParserTests.Parse(Source);

		document.Drawn.Select(e => e.Text ?? e.Value).Should().Equal(["Signed in as Pat Doe.", "Mail: pat@example.coms", "pat@example.com"]);
	}

	[VerifyTest]
	public void TheTablesHoldAboutFiftyNamesAndTwentyOfEachOtherListWithNoneTwice()
	{
		string[][] tables = [MockupMadeUp.Companies, MockupMadeUp.Streets, MockupMadeUp.Cities, MockupMadeUp.Countries, MockupMadeUp.Amounts, MockupMadeUp.Passwords, MockupMadeUp.Texts];

		MockupMadeUp.FirstNames.Should().HaveCount(50);
		MockupMadeUp.LastNames.Should().HaveCount(50);
		MockupMadeUp.FirstNames.Distinct().Should().HaveCount(50);
		MockupMadeUp.LastNames.Distinct().Should().HaveCount(50);
		MockupMadeUp.FirstNames.Intersect(MockupMadeUp.LastNames).Should().BeEmpty();
		foreach (var table in tables)
		{
			table.Should().HaveCount(20);
			table.Distinct().Should().HaveCount(20);
		}

		MockupMadeUp.Passwords.Should().OnlyContain(password => password.Length == 10);
	}

	[VerifyTest]
	public void EmailsAndAddressesAreAtExampleDotComAndPhonesAreTheOnesKeptForFiction()
	{
		var problems = new List<string>();
		for (var seed = 1; seed <= 3; seed++)
		{
			for (var person = 1; person <= 120; person++)
			{
				var email = MockupMadeUp.Value(MockupKind.Email, person, seed);
				var url = MockupMadeUp.Value(MockupKind.Url, person, seed);
				var phone = MockupMadeUp.Value(MockupKind.Phone, person, seed);
				if (!email.EndsWith("@example.com", StringComparison.Ordinal) || !url.StartsWith("https://example.com/", StringComparison.Ordinal))
				{
					problems.Add($"{person}, {seed}: {email} {url}");
				}

				if (!phone.StartsWith("+1 555 01", StringComparison.Ordinal) || phone.Length != 11 || !char.IsAsciiDigit(phone[^1]) || !char.IsAsciiDigit(phone[^2]))
				{
					problems.Add($"{person}, {seed}: {phone}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheWriterWritesAutoARecordAndANumberOfRowsBackAsWritten()
	{
		const string Source = """
			mockup
			data:
			  people: 5
			  user: { name: Pat Doe, email: pat@example.com }
			  team:
			    name: Ops
			    lead:
			fill: { seed: 3 }
			body:
			  - input: { value: auto }
			  - p: $user.name
			""";

		var written = Mockup.Default.Write(Mockup.Default.Parse(Source));

		LineAssert.Equal(
			written.Split('\n'),
			"mockup",
			"body:",
			"  - input: { value: auto }",
			"  - p: $user.name",
			"data:",
			"  people: 5",
			"  user: { name: Pat Doe, email: pat@example.com }",
			"  team:",
			"    name: Ops",
			"    lead:",
			"fill: { seed: 3 }",
			"");
		Mockup.Default.Write(Mockup.Default.Parse(written)).Should().Be(written);
		Mockup.Default.Write(Mockup.Default.Parse("mockup\nfill: { seed: 1 }\nbody:\n  - input:\n")).Should().Be("mockup\nbody:\n  - input:\nfill: auto\n");
	}

	private const string User = """
		mockup
		data:
		  user: { name: Pat Doe, email: pat@example.com }
		  plans:
		    - { name: Ship }
		body:
		  - p: $user.name
		  - input: { value: $user.email }
		  - ul:
		      - li: { each: plans, text: $name }
		""";

	[VerifyTest]
	public void ASetTheHostGivesReplacesTheSourcesSetOfThatName()
	{
		var options = new RenderOptions { Data = new Dictionary<string, string> { ["user"] = "{\"name\": \"Ana Ruiz\", \"email\": \"ana@example.com\"}" } };

		var svg = Stm.RenderSvg(User, options);

		svg.Should().Contain(">Ana Ruiz</text>");
		svg.Should().Contain(">ana@example.com</text>");
		svg.Should().NotContain("Pat Doe");
		svg.Should().Contain(">Ship</text>");
		Stm.RenderSvg(Stm.Parse(User), options).Should().Be(svg);
		Stm.Render(User, options).Svg.Should().Be(svg);
		Stm.RenderSvg(User).Should().Contain(">Pat Doe</text>");
	}

	[VerifyTest]
	public void AHostMayGiveRowsOrANumberOfRowsInPlaceOfASetOfRows()
	{
		var rows = Stm.RenderSvg(User, new RenderOptions { Data = new Dictionary<string, string> { ["plans"] = "[{\"name\": \"Plan A\"}, {\"name\": \"Plan B\"}]" } });
		var madeUp = Stm.RenderSvg(User, new RenderOptions { Data = new Dictionary<string, string> { ["plans"] = "3" } });

		rows.Should().Contain(">Plan A</text>");
		rows.Should().Contain(">Plan B</text>");
		rows.Should().NotContain(">Ship</text>");
		for (var person = 1; person <= 3; person++)
		{
			madeUp.Should().Contain($">{MockupMadeUp.Value(MockupKind.Name, person, 1)}</text>");
		}
	}

	[VerifyTest]
	public void ANameTheSourceDoesNotDefineIsAWarningThatListsItsSets()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = Stm.RenderSvg(User, new RenderOptions { Data = new Dictionary<string, string> { ["users"] = "{ name: Ana }" }, Diagnostics = diagnostics });

		svg.Should().Contain(">Pat Doe</text>");
		var warning = Single(diagnostics);
		(warning.Severity, warning.Code, warning.Message).Should().Be((DiagnosticSeverity.Warning, "UnknownSet", "The host gives the set 'users', and the source has no set of that name, so it draws nothing. The sets are user and plans."));
	}

	[VerifyTest]
	[Row("{ name: [a] }", 1, 9, "InvalidValue", "In the set 'user' the host gives: A row's values are texts, and the field 'name' holds a list. Write it as a text, such as 'name: 12 of 14'.")]
	[Row("{ name: Ana }", 0, 0, "UnknownField", "'$user.email' is not a field of the set 'user'. Its fields are name.")]
	[Row("many", 1, 1, "InvalidValue", "In the set 'user' the host gives: The set 'user' is a list of rows, such as '- { name: Ship the editor, status: ok }' under 'user:', one record, such as 'user: { name: Alex Morgan }', or a number of rows to make up, such as 'user: 5'.")]
	public void ASetTheHostGivesIsCheckedAsTheSourcesWouldBe(string text, int line, int column, string code, string message)
	{
		var options = new RenderOptions { Data = new Dictionary<string, string> { ["user"] = text } };

		var exception = Throws<MermaidParseException>(() => Stm.RenderSvg(User, options));

		var problem = exception.Diagnostics[0];
		(problem.Severity, problem.Code, problem.Message).Should().Be((DiagnosticSeverity.Error, code, message));
		if (line > 0)
		{
			(problem.Line, problem.Column).Should().Be((line, column));
		}
	}

	[VerifyTest]
	public void AWalkTypesTheValuesAHostGives()
	{
		const string Walked = """
			---
			animation: walk
			---
			mockup
			data:
			  user: { email: pat@example.com }
			body:
			  - input: { value: $user.email }
			""";

		var rendered = Stm.Render(Walked, new RenderOptions { Output = SvgOutput.Attributes, Data = new Dictionary<string, string> { ["user"] = "{ email: ana@example.com }" } });

		rendered.Animation.Should().NotBeNull();
		rendered.Animation!.Manifest.Should().Contain("ana@example.com");
		rendered.Animation.Manifest.Should().NotContain("pat@example.com");
	}
}
