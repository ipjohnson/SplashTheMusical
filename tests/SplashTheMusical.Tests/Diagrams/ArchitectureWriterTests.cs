using AwesomeAssertions;
using SplashTheMusical.Diagrams.Architecture;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class ArchitectureWriterTests
{
	[Test]
	public void WritesOneStatementPerLine()
	{
		var document = new ArchitectureBuilder("Cloud")
			.Group("api", icon: "cloud", title: "API")
			.Group("inner", parent: "api")
			.Service("db", icon: "database", title: "Database", parent: "inner")
			.Service("server", icon: "logos:aws", title: "Server")
			.Junction("j", parent: "api")
			.Edge("db", ArchitectureDirection.Left, "server", ArchitectureDirection.Right)
			.Edge("server", ArchitectureDirection.Top, "j", ArchitectureDirection.Bottom, title: "calls", arrow: true)
			.Align(ArchitectureAlignmentDirection.Column, "db", "j")
			.Build();
		document.AccessibilityTitle = "a title";
		document.Services.Add(new ArchitectureService("txt") { IconText = "say \"hi\"\n\\" });
		document.Edges.Add(new ArchitectureEdge("db", ArchitectureDirection.Bottom, "txt", ArchitectureDirection.Top) { LhsInto = true, LhsGroup = true });

		Mermaid.Default.Write(document).Should().Be("""
			architecture-beta
			    title Cloud
			    accTitle: a title
			    group api(cloud)[API]
			    group inner in api
			    service db(database)[Database] in inner
			    service server(logos:aws)[Server]
			    service txt "say \"hi\"\n\\"
			    junction j in api
			    db:L -- R:server
			    server:T -[calls]-> B:j
			    db{group}:B <-- T:txt
			    align column db j

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[Test]
	[Arguments("plain title")]
	[Arguments("a [bracket]")]
	[Arguments("\"wrapped\"")]
	[Arguments("'single'")]
	[Arguments("\"open")]
	[Arguments("say \"hi\"")]
	[Arguments("two\nlines")]
	[Arguments("a\\b")]
	[Arguments("#35; &amp; <br> x")]
	[Arguments("")]
	public void QuotesATitleOnlyWhenItMust(string title)
	{
		var document = new ArchitectureBuilder().Service("a", title: title).Build();

		var written = Mermaid.Default.Write(document);

		((ArchitectureDocument)Mermaid.Default.Parse(written)).Services.Single().Title.Should().Be(title);
		Verify(() => written.Contains("[" + title + "]", StringComparison.Ordinal) == (title.Length > 0 && title.AsSpan().IndexOfAny("[]\n") < 0 && title[0] is not ('"' or '\'')));
	}

	[Test]
	public void QuotesATitleThatStartsWithAQuoteSoItEndsOnItsLine()
	{
		// ["a] followed by a later "] would be one ARCH_TITLE across both lines.
		var document = new ArchitectureBuilder()
			.Service("a", title: "\"a")
			.Service("b")
			.Edge("a", ArchitectureDirection.Bottom, "b", ArchitectureDirection.Top, title: "\"]\"")
			.Build();

		var parsed = (ArchitectureDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document));

		parsed.Services[0].Title.Should().Be("\"a");
		parsed.Edges.Single().Title.Should().Be("\"]\"");
	}

	[Test]
	[Arguments("in")]
	[Arguments("Backend")]
	[Arguments("titles")]
	[Arguments("a b")]
	[Arguments("a-")]
	[Arguments("é")]
	public void RefusesAnIdThatDoesNotReadBack(string id) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new ArchitectureBuilder().Service(id).Build()));

	[Test]
	public void RefusesWhatNoTextReadsBack()
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new ArchitectureBuilder().Service("a", icon: "a b").Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new ArchitectureBuilder().Service("a", title: "\"a\\\n\"").Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new ArchitectureBuilder().Service("a", title: " padded").Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new ArchitectureBuilder().Align(ArchitectureAlignmentDirection.Row, "a").Build()));
		var both = new ArchitectureDocument();
		both.Services.Add(new ArchitectureService("a") { Icon = "server", IconText = "x" });
		Throws<ArgumentException>(() => Mermaid.Default.Write(both));
	}

	[Test]
	public void WritesAnEmptyTitleAsTheKeyword()
	{
		var document = new ArchitectureDocument { DiagramTitle = "" };

		Mermaid.Default.Write(document).Should().Be("architecture-beta\n    title\n");
		((ArchitectureDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).DiagramTitle.Should().Be("");
	}

	[Test]
	public void WritesWhatItParses()
	{
		const string Source = "architecture-beta\n    group g(cloud)[G]\n    service a(server)[\"x [y]\"] in g\n    junction j\n    a:L <--> R:j\n";
		var document = Mermaid.Default.Parse(Source);

		Mermaid.Default.Write(document).Should().Be(Source);
		DocumentDump.Lines(Mermaid.Default.Parse(Mermaid.Default.Write(document))).Should().Equal(DocumentDump.Lines(document));
	}
}
