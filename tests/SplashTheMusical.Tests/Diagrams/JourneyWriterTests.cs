using AwesomeAssertions;
using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class JourneyWriterTests
{
	[Test]
	public void WritesTheTitleThenTheStatements()
	{
		var document = new JourneyDocument
		{
			DiagramTitle = "My working day",
			AccessibilityTitle = "Day",
			AccessibilityDescription = "line one\nline two",
			Statements =
			[
				new JourneySection("Go to work"),
				new JourneyTask("Make tea ", "5") { People = ["Me", "Cat"] },
				new JourneyTask("Sign up", "4") { People = [""] },
				new JourneyTask("Rest", ""),
			],
		};

		Mermaid.Default.Write(document).Should().Be(
			"journey\n    title My working day\n    accTitle: Day\n    accDescr {\nline one\nline two\n    }\n    section Go to work\n"
			+ "    Make tea : 5: Me, Cat\n    Sign up: 4: \n    Rest: \n");
	}

	[Test]
	public void ReadsBackWhatItWrites()
	{
		var source = "journey\n  title  Web #quot;hooks#quot;\n  section #35; S\n  A task : 5 : Me,  You\n  b: 2rem:\n  section\nNext\n  c: 0x10";
		var document = Mermaid.Default.Parse(source);

		var written = Mermaid.Default.Write(document);

		DocumentDump.Lines(Mermaid.Default.Parse(written)).Should().Equal(DocumentDump.Lines(document));
	}

	[Test]
	[Arguments("section of the day", "a name that reads as a section")]
	[Arguments("title of the day", "a name that reads as a title")]
	[Arguments("accTitle", "a name that reads as an accessibility title")]
	[Arguments("journey", "a name that reads as the keyword")]
	[Arguments("%b", "a name that starts with a %")]
	[Arguments("a%%b", "a name whose second character starts a %%")]
	[Arguments("a: b", "a name with a colon")]
	[Arguments("a # b", "a name with a #")]
	public void RefusesANameThatReadsAsSomethingElse(string name, string reason)
	{
		var document = new JourneyDocument { Statements = [new JourneyTask(name, "1")] };

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[Test]
	[Arguments("1: 2", "a score with a colon")]
	[Arguments(" 1", "a score the db trims")]
	[Arguments("1;", "a score with a semicolon")]
	public void RefusesAScoreThatReadsAsAnother(string score, string reason)
	{
		var document = new JourneyDocument { Statements = [new JourneyTask("a", score)] };

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[Test]
	[Arguments("a, b", "a person with a comma")]
	[Arguments(" a", "a person the db trims")]
	[Arguments("a: b", "a person with a colon")]
	public void RefusesAPersonThatReadsAsAnother(string person, string reason)
	{
		var document = new JourneyDocument { Statements = [new JourneyTask("a", "1") { People = [person] }] };

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[Test]
	public void RefusesATitleThatEndsEarly()
	{
		var document = new JourneyDocument { DiagramTitle = "a; b" };

		var write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[Test]
	public void TheBuilderWritesSectionsTasksAndPeople()
	{
		var document = new JourneyBuilder("My working day")
			.Section("Go to work")
			.Task("Make tea", 5, "Me")
			.Task("Do work", 1, "Me", "Cat")
			.Task("Think", 3)
			.Build();

		Mermaid.Default.Write(document).Should().Be("""
			journey
			    title My working day
			    section Go to work
			    Make tea: 5: Me
			    Do work: 1: Me, Cat
			    Think: 3

			""");
	}
}
