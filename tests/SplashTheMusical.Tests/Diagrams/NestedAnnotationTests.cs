using CsCheck;
using SplashTheMusical.Diagrams.EventModeling;
using SplashTheMusical.Diagrams.Kanban;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The annotations of <c>docs/enhanced-diagrams.md</c> in a kanban board, a mindmap, a tree view, an Ishikawa diagram, an
/// event model and a ZenUML diagram: where each goes, that none changes a nesting, its warnings and the write.
/// </summary>
public class NestedAnnotationTests
{
	private const string Words = "Its words are @title, @subtitle, @source, @leftout, @look and @note.";

	public static IEnumerable<(string Type, string NewLine)> Kept =>
		from type in NestedNoteSources.Types
		from newLine in new[] { "\n", "\r\n", "\r" }
		select (type, newLine);

	[VerifyTest]
	[RowSource(nameof(Kept))]
	public void EachNoteIsKeptAboveItsStatementThroughAWrite(string type, string newLine)
	{
		var source = NestedNoteSources.Of(type);

		var (document, warnings) = Parse(source.ReplaceLineEndings(newLine));

		warnings.Should().BeEmpty();
		document.DiagramAnnotations.Select(a => $"{a.Word} {a.Line}:{a.Column}").Should().Equal(["note 1:4"]);
		Notes(document).Should().Equal(type switch
		{
			"kanban" =>
				["To do=Nothing here has a baker yet 3:6", "Order flour=Ask the mill first 5:8", "Order flour=Twelve sacks: no more 6:8", "Rye loaf=The oven is full at six 11:8", "Clean the oven=Done twice a week 14:8"],
			"mindmap" =>
				["Loaf=A loaf needs a day 3:6", "Flour=Grown within ten miles 5:8", "Wheat=Milled on Tuesdays 8:10", "Warm=Never above 30 degrees 11:10", "Starter=Fed each morning 13:8", "Starter=Older: than the shop 14:8"],
			"treeView" =>
				["recipes=Every recipe of the shop 4:4", "rye.md=Kept cold 6:8", "spelt.md=From the last baker 10:12", "spelt.md=Nobody: can read it 11:12"],
			"ishikawa" =>
				["Loaves too flat=Five loaves of the last forty 3:6", "Oven=Checked with a second scale 5:6", "Runs cold=The thermometer is old 8:8", "Too little protein=Since the new mill 11:8", "Too little protein=Less: than twelve percent 12:8"],
			"eventmodeling" =>
				["entity Loaf=Sold only on market days 3:8", "frame 01=The customer picks the loaf 6:8", "frame 03=Kept for a year 9:8", "frame 03=Read: by the till 10:8", "data order=The fields of the form 13:8", "note 02=Asked at the till 17:8", "gwt 02=The rule of the shop 21:8"],
			_ =>
				new List<string> { "Customer=Pays when the loaf is ready 4:6", "group Shop=The front room 6:6", "Till=Open from six 8:8", "Message=Most orders come before eight 12:6", "Alt=Skipped when one is left 15:8", "Message=Forty minutes 17:10", "Message=Longer: on Monday 18:10", "Return=Still warm 23:8", "Divider=The shop closes here 26:6" },
		});
		Mermaid.Default.Write(document).Should().Be(source);
	}

	/// <summary>
	/// Comments between any lines, each with an indentation of its own, leave every statement at its level, as
	/// mermaid.js's own do. Each note is kept once or has a warning.
	/// </summary>
	[VerifyTest]
	[RowSource(nameof(NestedNoteSources.Types), MemberType = typeof(NestedNoteSources))]
	public void ACommentChangesNoNestingWhateverItsIndentation(string type)
	{
		const string Boxes = "treeView-beta\nrecipes/\n├── rye.md\n├── old/\n│   ├── spelt.md\n│   └── emmer.md\n└── wheat.md\n";
		string[] sources = type switch
		{
			"treeView" => [NestedNoteSources.Plain(type), Boxes],

			// A line of a data block that starts with %% is data.
			"eventmodeling" => [NestedNoteSources.Plain(type)[..NestedNoteSources.Plain(type).IndexOf("    data", StringComparison.Ordinal)]],
			"kanban" => [NestedNoteSources.Plain(type) + "    a[\"`two\nlines`\"]@{\n      ticket: BR-8\n      priority: 'Low'\n    }\n"],
			_ => [NestedNoteSources.Plain(type)],
		};

		// mermaid.js reads %% as a comment only with a character after it.
		string[] comments = ["%% @note Yes: 5", "%% @note Less #1; or #quot;", "%%@note [x]", "%% @title section T", "%% @note } %", "%% plain", "%% "];
		string[] indents = ["", " ", "  ", "   ", "      ", "            ", "\t", " \t "];
		foreach (var source in sources)
		{
			string[] lines = source.TrimEnd('\n').Split('\n');
			var plain = Mermaid.Default.Write(Parse(source).Document);

			Gen.Select(Gen.Int[0, lines.Length], Gen.OneOf(comments), Gen.OneOf(indents)).Array[1, 8].Sample(
				places =>
				{
					var commented = new List<string>();
					for (var i = 0; i <= lines.Length; i++)
					{
						commented.AddRange(places.Where(p => p.Item1 == i).Select(p => p.Item3 + p.Item2));
						if (i < lines.Length)
						{
							commented.Add(lines[i]);
						}
					}

					var text = string.Join('\n', commented);
					var (document, warnings) = Parse(text);
					var notes = places.Count(p => p.Item2.Contains("@note", StringComparison.Ordinal));
					(Notes(document).Count + document.DiagramAnnotations.Count(a => a.Word == "note") + warnings.Count(w => w.Contains("'@note' has no statement", StringComparison.Ordinal)))
						.Should().Be(notes, text);
					NestedNoteParts.Clear(document);
					Mermaid.Default.Write(document).Should().Be(plain, text);
				},
				iter: 400);
		}
	}

	[VerifyTest]

	// A comment before a column, at a card's indentation or at none.
	[Row("kanban\n  a[A]\n      %% @note N\n  b[B]\n", "B=N")]
	[Row("kanban\n  a[A]\n%% @note N\n    b[B]\n", "B=N")]

	// A line of a node's own, and the lines inside its block and its text.
	[Row("kanban\n  a[A]\n    b[B]\n    %% @note N\n    ::icon(x)\n", "B=N")]
	[Row("kanban\n  a[A]\n    %% @note N\n    b[B]\n    %% @note M\n    :::old\n", "B=N|B=M")]
	[Row("kanban\n  a[A]\n    b[B]@{\n%% @note N\n      ticket: T\n    }\n", "B=N")]
	[Row("mindmap\n  A\n    B\n    %% @note N\n    ::icon(x)\n", "B=N")]
	[Row("mindmap\n  A\n    [\"`two\n%% @note N\n    lines`\"]\n    C\n", "two\n    lines=N")]
	[Row("mindmap\n%% @note N\n      %% plain\n  A\n", "A=N")]
	[Row("ishikawa-beta\n  A\n      %% @note N\n    B\n", "B=N")]
	[Row("treeView-beta\n%% @note N\n├── a\n│\n%% @note M\n└── b\n", "a=N|b=M")]
	[Row("treeView-beta\na/\n├── b\n        %% @note N\n│   └── c\n", "c=N")]
	[Row("eventmodeling\n  tf 01 ui A\n  %% @note N\n  tf 02 cmd B\n  %% @note M\n  ->> 01\n", "frame 02=N|frame 02=M")]
	[Row("eventmodeling\n  tf 01 ui A\n  gwt 01\n  given evt B\n  %% @note N\n  then evt C\n", "gwt 01=N")]
	[Row("zenuml\n  %% @note N\n  A.m()\n", "Message=N")]
	[Row("zenuml\n  A.m(\n  %% @note N\n  1)\n", "Message=N")]
	[Row("zenuml\n  %% @note N\n  @Starter(A)\n  A.m()\n", "@Starter=N")]
	[Row("zenuml\n  if(x) {\n  %% @note N\n  A.m()\n  } else {\n  %% @note M\n  B.m()\n  }\n", "Message=N|Message=M")]
	[Row("zenuml\n  try {\n  A.m()\n  } catch(e) {\n  %% @note N\n  B.m()\n  } finally {\n  %% @note M\n  C.m()\n  }\n", "Message=N|Message=M")]
	[Row("zenuml\n  %% @note N\n  new A()\n  %% @note M\n  while(x) {\n  A->B: hi\n  }\n  %% @note O\n  ref(Login, A)\n", "Creation=N|Fragment=M|Ref=O")]
	public void ANoteStandsAboveTheNextStatementAndInsideItsOwn(string source, string expected)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().BeEmpty();
		string.Join('|', Notes(document).Select(n => n[..n.LastIndexOf(' ')])).Should().Be(expected);
		var written = Mermaid.Default.Write(document);
		DocumentDump.FirstDifference(DocumentDump.Lines(document), DocumentDump.Lines(Parse(written).Document)).Should().BeNull(written);
	}

	/// <summary>A setting draws no part of its own, so its note is about the whole picture.</summary>
	[VerifyTest]
	[Row("treeView-beta\n%% @note N\ntitle T\n%% @note M\naccTitle: A\n%% @note O\naccDescr: D\na\n", "N|M|O")]
	[Row("zenuml\n%% @note N\ntitle T\nA.m()\n", "N")]
	public void ANoteAboveASettingIsAboutTheWholePicture(string source, string expected)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().BeEmpty();
		string.Join('|', document.DiagramAnnotations.Select(a => a.Value)).Should().Be(expected);
		Notes(document).Should().BeEmpty();
	}

	/// <summary>mermaid.js keeps a line of a data block that starts with <c>%%</c>, so it is no comment and no note.</summary>
	[VerifyTest]
	public void ALineOfADataBlockIsData()
	{
		const string Source = "eventmodeling\n    %% @note Above\n    data a {\n%% @note Data\n  %% @noet Data\n}\n    %% @note Below\n    tf 01 ui B\n";

		var (document, warnings) = Parse(Source);

		warnings.Should().BeEmpty();
		Notes(document).Should().Equal(["frame 01=Below 7:8", "data a=Above 2:8"]);
		((EventModelingDocument)document).Data[0].Block.Should().Be("{\n%% @note Data\n  %% @noet Data\n}");
	}

	[VerifyTest]
	[Row("kanban\n  a[A]\n    b[B]\n    %% @note Late\n", "4:8")]
	[Row("mindmap\n  A\n%% @note Late\n", "3:4")]
	[Row("treeView-beta\na/\n    b\n    %% @note Late\n", "4:8")]
	[Row("ishikawa-beta\n  A\n    B\n    %% @note Late\n", "4:8")]
	[Row("eventmodeling\n  tf 01 ui A\n  %% @note Late\n", "3:6")]
	[Row("zenuml\n  A.m()\n  %% @note Late\n", "3:6")]
	[Row("zenuml\n  A.m() {\n    B.n()\n    %% @note Late\n  }\n  A.o()\n", "4:8")]
	[Row("zenuml\n  if(x) {\n    A.m()\n    %% @note Late\n  } else {\n    A.n()\n  }\n", "4:8")]
	[Row("zenuml\n  try {\n    A.m()\n    %% @note Late\n  } catch {\n    A.n()\n  }\n", "4:8")]
	[Row("zenuml\n  try {\n    A.m()\n    %% @note Late\n  } finally {\n    A.n()\n  }\n", "4:8")]
	[Row("zenuml\n  group G {\n    A\n    %% @note Late\n  }\n  A.n()\n", "4:8")]
	public void ANoteWithNoStatementUnderItIsAWarning(string source, string place)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().Equal([$"{place}: warning: '@note' has no statement under it."]);
		Notes(document).Should().BeEmpty();
		_ = Parse(Mermaid.Default.Write(document));
	}

	[VerifyTest]
	[Row("kanban", "A kanban board")]
	[Row("mindmap", "A mindmap")]
	[Row("treeView", "A tree view")]
	[Row("ishikawa", "An Ishikawa diagram")]
	[Row("eventmodeling", "An event model")]
	[Row("zenuml", "A ZenUML diagram")]
	public void AProblemIsAWarningAndTheDiagramDrawsTheSame(string type, string subject)
	{
		var lines = NestedNoteSources.Plain(type).Split('\n').ToList();
		var drawn = Mermaid.Default.RenderSvg(string.Join('\n', lines));
		foreach (var (comment, warning) in new[]
		{
			("%% @noet Less", $"{subject} has no word '@noet'. Did you mean '@note'? {Words}"),
			("%% @owner Ada", $"{subject} has no word '@owner'. {Words}"),
			("%% @note", "'@note' takes a text, and none is given."),
		})
		{
			var source = string.Join('\n', lines[..3].Append("   " + comment).Concat(lines[3..]));

			var (document, warnings) = Parse(source);

			warnings.Should().Equal(["4:7: warning: " + warning]);
			Mermaid.Default.RenderSvg(source).Should().Be(drawn);
			var written = Mermaid.Default.Write(document);
			written.Should().Contain(comment + "\n");
			Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
		}
	}

	public static IEnumerable<(string Type, string Word, string Value)> Refused =>
		from type in NestedNoteSources.Types
		from annotation in new[] { ("Note", "less"), ("note", ""), ("note", " less"), ("note", "one\ntwo"), ("note", "%%{init: {}}%%"), ("title", "The shop") }
		select (type, annotation.Item1, annotation.Item2);

	[VerifyTest]
	[RowSource(nameof(Refused))]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string type, string word, string value)
	{
		var count = NestedNoteParts.Of(Parse(NestedNoteSources.Plain(type)).Document).Count;
		for (var i = 0; i < count; i++)
		{
			var document = Parse(NestedNoteSources.Plain(type)).Document;
			var part = NestedNoteParts.Of(document)[i];
			part.Set([new(word, value)]);

			Throws<ArgumentException>(() => Mermaid.Default.Write(document)).Message.Should().Contain("@" + word, part.Name);
		}
	}

	[VerifyTest]
	public void RefusesAnAnnotationAboveAnEntityThatIsNotThere()
	{
		var document = new EventModelingDocument { Entities = ["Loaf"], EntityAnnotations = [new EventModelingEntityAnnotations(1, [new("note", "N")])] };

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
		Throws<ArgumentOutOfRangeException>(() => new EventModelingEntityAnnotations(-1, []));
		Throws<ArgumentNullException>(() => new EventModelingEntityAnnotations(0, null!));
	}

	[VerifyTest]
	[Row("kanban\n%% @noet Less\n  a[A]\n  b[\n")]
	[Row("mindmap\n%% @noet Less\n  A\n  B\n  (\n")]
	[Row("treeView-beta\n%% @noet Less\na\n\"b\n")]
	[Row("eventmodeling\n%% @noet Less\ntf 01 ui A\ntf\n")]
	public void ADiagramThatDoesNotParseStillReportsItsError(string source)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error).Should().Be(1);
	}

	[VerifyTest]
	public void TwoCardsWithOneTitleKeepTheirOwnNotes()
	{
		var document = (KanbanDocument)Parse("kanban\n  a[A]\n    %% @note N\n    [Same]\n    %% @note M\n    [Same]\n").Document;

		document.Nodes.Select(n => n.Annotations.Count == 0 ? "" : n.Annotations[0].Value).Should().Equal(["", "N", "M"]);
	}

	private static List<string> Notes(MermaidDocument document) =>
		[.. NestedNoteParts.Of(document).SelectMany(p => p.Annotations.Select(a => $"{p.Name}={a.Value} {a.Line}:{a.Column}"))];

	private static (MermaidDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics, RoundTripPropertyTests.WithoutDeadline))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return (document!, diagnostics.Select(d => d.ToString()).ToList());
	}
}
