using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Journey;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="JourneyGenerator"/> reaches every statement, every form of a task's data and the text it holds.</summary>
public class JourneyGeneratorTests
{
	[Test]
	public void ReachesEveryStatementAndTaskForm()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		JourneyGenerator.Document.Sample(document =>
		{
			var text = Mermaid.Default.Write(document);
			foreach (var form in new[] { "title ", "title  ", "accTitle: ", "accDescr: ", "accDescr {", "section ", "section  " })
			{
				if (text.Contains("\n    " + form, StringComparison.Ordinal))
				{
					seen.Add(form);
				}
			}

			var inSection = false;
			foreach (var statement in document.Statements)
			{
				if (statement is JourneySection)
				{
					inSection = true;
					continue;
				}

				var task = (JourneyTask)statement;
				seen.Add(inSection ? "task in a section" : "task before a section");
				seen.Add(task.People.Count switch
				{
					0 => "no people",
					1 => task.People[0].Length == 0 ? "one empty person" : "one person",
					_ => "people",
				});
				seen.Add(task.Score.Length == 0 ? "empty score" : double.IsNaN(JsDate.ToNumber(task.Score)) ? "not a number" : "number");
				if (task.Name.EndsWith(' '))
				{
					seen.Add("space before the colon");
				}

				if (task.Name.Contains("#quot;", StringComparison.Ordinal) || task.Name.Contains("#35;", StringComparison.Ordinal))
				{
					seen.Add("entity code");
				}
			}
		}, iter: 2_000, threads: 1);

		seen.Should().Contain([
			"title ", "title  ", "accTitle: ", "accDescr: ", "accDescr {", "section ", "section  ",
			"task in a section", "task before a section", "no people", "one empty person", "one person", "people",
			"empty score", "number", "not a number", "space before the colon", "entity code",
		]);
	}
}
