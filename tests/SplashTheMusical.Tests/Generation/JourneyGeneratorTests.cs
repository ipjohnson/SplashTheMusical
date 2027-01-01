using CsCheck;
using SplashTheMusical.Diagrams.Journey;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="JourneyGenerator"/> reaches every statement, every form of a task's data and the text it holds.</summary>
public class JourneyGeneratorTests
{
	[VerifyTest]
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

			if (document.DiagramAnnotations.Count == 0 && document.Statements.TrueForAll(s => s.Annotations.Count == 0))
			{
				seen.Add("no annotation");
			}

			var inSection = false;
			foreach (var statement in document.Statements)
			{
				foreach (var annotation in statement.Annotations)
				{
					seen.Add($"@{annotation.Word} above a {(statement is JourneyTask ? "task" : "section")}");
				}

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

		seen.ToList().Should().Contain("title ").And.Contain("title  ").And.Contain("accTitle: ").And.Contain("accDescr: ").And.Contain("accDescr {").And.Contain("section ").And.Contain("section  ").And.Contain("task in a section").And.Contain("task before a section").And.Contain("no people").And.Contain("one empty person").And.Contain("one person").And.Contain("people").And.Contain("empty score").And.Contain("number").And.Contain("not a number").And.Contain("space before the colon").And.Contain("entity code")
			.And.Contain("no annotation").And.Contain("@note above a section").And.Contain("@note above a task").And.Contain("@quote above a task").And.Contain("@fix above a task").And.Contain("@lane above a task");
	}
}
