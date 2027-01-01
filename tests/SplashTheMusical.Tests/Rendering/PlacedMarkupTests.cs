using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Tests.Rendering;

/// <summary>The line and column of an element, of an attribute and of the first thing that makes a document malformed.</summary>
public class PlacedMarkupTests
{
	[VerifyTest]
	[Row("", "1:1: error: The text holds no element.")]
	[Row("\n  ", "2:3: error: The text holds no element.")]
	[Row("<!-- a -->", "1:11: error: The text holds no element.")]
	[Row("a<b/>", "1:1: error: Expected an element, not 'a'.")]
	[Row("<a/>\n b", "2:2: error: The document ends with its first element, which holds every other one, and the text goes on here.")]
	[Row("<a/>\n<b/>", "2:1: error: The document ends with its first element, which holds every other one, and the text goes on here.")]
	[Row("<a></a>\n</b>", "2:1: error: The end tag '</b>' has no start tag before it.")]
	[Row("</b>", "1:1: error: The end tag '</b>' has no start tag before it.")]
	[Row("<?xml version=\"1.0\"?>\n<!DOCTYPE a [\n]>\n<a/>", "2:1: error: STM does not read a document type declaration, '<!DOCTYPE'.")]
	[Row("<a>\n<!DOCTYPE b></a>", "2:1: error: STM does not read a document type declaration, '<!DOCTYPE'.")]
	[Row("<a>\n<!b></a>", "2:1: error: Expected a comment, '<!--', or a CDATA section, '<![CDATA[', not '<!'.")]
	public void AWrongPartOfADocumentIsAtItsPlace(string source, string problem) => Refuses(source, problem);

	[VerifyTest]
	[Row("<?xml?><a/>", "1:1: error: The XML declaration, '<?xml', stands only at the start of the document.")]
	[Row(" <?xml version=\"1.0\"?><a/>", "1:2: error: The XML declaration, '<?xml', stands only at the start of the document.")]
	[Row("<?xml encoding=\"utf-8\"?><a/>", "1:7: error: Expected 'version', not 'encoding'.")]
	[Row("<?xml version \"1.0\"?><a/>", "1:15: error: Expected '=', not '\"'.")]
	[Row("<?xml version=1.0?><a/>", "1:15: error: Expected a value in quotes, not '1.0'.")]
	[Row("<?xml version=\"1.1\"?><a/>", "1:16: error: Expected '1.0', not '1.1'.")]
	[Row("<?xml version=\"1.0?>\n<a b=\"c\"/>", "1:15: error: The value has no \" at its end.")]
	[Row("<?xml version='1.0?><a/>", "1:15: error: The value has no ' at its end.")]
	[Row("<?xml version=\"1.0\" encoding=\"8 bit\"?><a/>", "1:31: error: Expected the name of an encoding, such as UTF-8, not '8'.")]
	[Row("<?xml version=\"1.0\" encoding=\"utf-8?>\n<a b=\"c\"/>", "1:30: error: The value has no \" at its end.")]
	[Row("<?xml version=\"1.0\" standalone=\"maybe\"?><a/>", "1:33: error: Expected 'yes' or 'no', not 'maybe'.")]
	[Row("<?xml version=\"1.0\" encoding=\"utf-8\" a=\"b\"?><a/>", "1:38: error: Expected '?>', not 'a'.")]
	[Row("<a>\n<?b!?></a>", "2:4: error: Expected '?>', not '!'.")]
	[Row("<a>\n<?b c</a>", "2:1: error: The processing instruction has no '?>' at its end.")]
	public void AWrongPartOfADeclarationOrAnInstructionIsAtItsPlace(string source, string problem) => Refuses(source, problem);

	[VerifyTest]
	[Row("<a>\n  <b>\n</a>", "3:1: error: Expected '</b>', the end of the element of line 2, not '</a>'.")]
	[Row("<x:a xmlns:x=\"u\"><b/>\n</y:a >", "2:1: error: Expected '</x:a>', the end of the element of line 1, not '</y:a'.")]
	[Row("<a>\n<b></b>\n", "3:1: error: The element 'a' of line 1 has no end tag.")]
	[Row("<a>\n</a", "2:4: error: Expected '>', not the end of the text.")]
	[Row("<a>\n</a b>", "2:5: error: Expected '>', not 'b'.")]
	[Row("<a>\n1 < 2</a>", "2:4: error: Expected the name of an element after '<', not ' '. Write '&lt;' for the character '<'.")]
	[Row("<a>\n</>", "2:3: error: Expected a name, not '>'.")]
	[Row("<a:/>", "1:4: error: Expected a name, not '/'.")]
	[Row("<größe/>", "1:4: error: STM reads the names of elements and attributes only with the letters A to Z and a to z, not with 'ö'.")]
	[Row("<a", "1:3: error: Expected a space or the '>' of the tag, not the end of the text.")]
	[Row("<a\n  b=\"1\"c=\"2\"/>", "2:8: error: Expected a space or the '>' of the tag, not 'c'.")]
	[Row("<a b/>", "1:5: error: Expected '=', not '/'.")]
	[Row("<a b=c/>", "1:6: error: Expected a value in quotes, not 'c'.")]
	[Row("<a b=\"c/>", "1:6: error: The value has no \" at its end.")]
	[Row("<a b=\"c>\n  <d/>\n</a>", "2:3: error: The value of line 1 has no \" at its end before this '<'. Write '&lt;' for a '<' in a value.")]
	[Row("<a b=\"1\"\n   c=\"2\" b=\"3\"/>", "2:10: error: The element has the attribute 'b' twice.")]
	[Row("<a xmlns:p=\"u\" xmlns:q=\"u\" p:b=\"1\"\n  q:b = '2'/>", "2:3: error: The element has the attribute 'q:b' twice.")]
	[Row("<a>\n<p:b/></a>", "2:2: error: The prefix 'p' is not declared. An element around its use declares it with 'xmlns:p'.")]
	[Row("<a b=\"'\"\n c = '\"' p:d=\"1\"/>", "2:10: error: The prefix 'p' is not declared. An element around its use declares it with 'xmlns:p'.")]
	[Row("<a><b xmlns:p=\"u\"/>\n<p:c/></a>", "2:2: error: The prefix 'p' is not declared. An element around its use declares it with 'xmlns:p'.")]
	[Row("<xmlns:a/>", "1:2: error: No element has the prefix 'xmlns', which declares a namespace.")]
	[Row("<a b=\"1\" xmlns:p=\"\"/>", "1:10: error: XML does not allow this namespace for 'xmlns:p'.")]
	[Row("<a xmlns=\"http://www.w3.org/2000/xmlns/\"/>", "1:4: error: XML does not allow this namespace for 'xmlns'.")]
	public void AWrongTagIsAtItsPlace(string source, string problem) => Refuses(source, problem);

	[VerifyTest]
	[Row("<a>\n<!-- b</a>", "2:1: error: The comment has no '-->' at its end.")]
	[Row("<a>\n<!-- b -- c --></a>", "2:8: error: A comment holds no '--' before the '-->' at its end.")]
	[Row("<a>\n<![CDATA[ b ]></a>", "2:1: error: The CDATA section has no ']]>' at its end.")]
	[Row("<a>\nb ]]> c</a>", "2:3: error: Text holds no ']]>'. Write ']]&gt;'.")]
	[Row("<a>\nb & c; d</a>", "2:3: error: An '&' starts a reference, such as '&lt;', which ends with ';'. Write '&amp;' for the character '&'.")]
	[Row("<a b=\"c&d\"/>", "1:8: error: An '&' starts a reference, such as '&lt;', which ends with ';'. Write '&amp;' for the character '&'.")]
	[Row("<a>b&nbsp;c</a>", "1:5: error: XML has no '&nbsp;'. It has '&lt;', '&gt;', '&amp;', '&apos;' and '&quot;', and any character by its number, such as '&#160;'.")]
	[Row("<a>&#0;</a>", "1:4: error: '&#0;' gives no character that XML allows.")]
	[Row("<a>&#x110000;</a>", "1:4: error: '&#x110000;' gives no character that XML allows.")]
	[Row("<a>\nb\u0001</a>", "2:2: error: XML does not allow the character U+0001.")]
	[Row("<a>\nb\uD800c</a>", "2:2: error: XML does not allow the character U+D800.")]
	public void WrongTextIsAtItsPlace(string source, string problem) => Refuses(source, problem);

	[VerifyTest]
	[Row("<a>\n</b>\u0001", "2:1: error: Expected '</a>', the end of the element of line 1, not '</b>'.")]
	[Row("<a>\u0001\n</b>", "1:4: error: XML does not allow the character U+0001.")]
	[Row("<a\u0001>", "1:3: error: XML does not allow the character U+0001.")]
	[Row("<a><p:b></c>", "1:5: error: The prefix 'p' is not declared. An element around its use declares it with 'xmlns:p'.")]
	[Row("<a b=\"\u0001\"\n b=\"2\"/>", "1:7: error: XML does not allow the character U+0001.")]
	[Row("<a b=\"1\"\n b=\"\u0001\"/>", "2:2: error: The element has the attribute 'b' twice.")]
	[Row("<a b=\"\u0001\"\n p:c=\"2\"/>", "1:7: error: XML does not allow the character U+0001.")]
	[Row("<a b=\"1\"\n p:c=\"\u0001\"/>", "2:2: error: The prefix 'p' is not declared. An element around its use declares it with 'xmlns:p'.")]
	[Row("<a b=\"\u0001\"\n xmlns:p=\"\"/>", "1:7: error: XML does not allow the character U+0001.")]
	[Row("<a b=\"1\"\n xmlns:p=\"\" c=\"\u0001\"/>", "2:2: error: XML does not allow this namespace for 'xmlns:p'.")]
	[Row("<a xmlns:p=\"u\" xmlns:q=\"u\" p:b=\"\u0001\"\n q:b=\"2\"/>", "1:33: error: XML does not allow the character U+0001.")]
	public void OfTwoMistakesTheFirstIsGiven(string source, string problem) => Refuses(source, problem);

	/// <summary>Puts a character that XML does not allow at every place of a malformed text, and looks for a problem after it.</summary>
	[VerifyTest]
	[Row("<?xml version='1.0' encoding='8'?><a/>")]
	[Row("<?xml version='1.0' standalone='8'?><a/>")]
	[Row("<a><b c='1' d='2' c='3' e='4'/></a>")]
	[Row("<a><b c='1' p:d='2' e='3'/></a>")]
	[Row("<a><b c='1' xmlns:p='' e='3'/></a>")]
	[Row("<a xmlns:p='u' xmlns:q='u'><b c='1' p:d='2' q:d='3' e='4'/></a>")]
	[Row("<a><p:b c='1'>d</p:b></a>")]
	[Row("<a b='1'>c<d e='2'></a>")]
	[Row("<a b='1'><c d='2'>e</c>")]
	[Row("<a b='1'><c d='<'/></a>")]
	[Row("<a>b &c; d</a>")]
	[Row("<a>b ]]> c</a>")]
	[Row("<a><!-- b -- c --></a>")]
	[Row("<a>b</a> c")]
	public void NoMistakeAfterAWrongCharacterIsGiven(string source)
	{
		var wrong = new List<string>();
		for (var i = 0; i <= source.Length; i++)
		{
			Read(source.Insert(i, "\u0001"), out var problems).Should().BeNull();
			var problem = Single(problems);
			if (int.Parse(problem.Split(':')[1], System.Globalization.CultureInfo.InvariantCulture) > i + 1)
			{
				wrong.Add($"{i + 1}: {problem}");
			}
		}

		wrong.Should().BeEmpty($"{string.Join('\n', wrong)}");
	}

	[VerifyTest]
	[Row("<a>\r\n<b>\r\n</a>", "3:1")]
	[Row("<a>\r<b>\r</a>", "3:1")]
	[Row("<a>\n\r\n<b>\n</a>", "4:1")]
	public void EachLineBreakIsOne(string source, string place)
	{
		Read(source, out var problems).Should().BeNull();
		Single(problems).Should().StartWith(place + ": error: Expected '</b>'");
	}

	[VerifyTest]
	public void AnElementAndItsAttributesHaveTheirPlaces()
	{
		const string Source = "<a>\n  <p:b xmlns:p='u'\n\tc = \"one two\" p:d=''\n e='&lt;x y'><!-- f --><g/></p:b>\n</a>";
		var markup = NotNull(Read(Source, out _));
		var b = Elements(markup.Root)[1];
		Text(markup.PlaceOf(markup.Root)).Should().Be("1:1+2");
		Text(markup.PlaceOf(b)).Should().Be("2:3+4");
		markup.NameOf(b).Should().Be("p:b");
		Text(markup.PlaceOf(Elements(markup.Root)[2])).Should().Be("4:24+2");
		Text(markup.NamePlaceOf(b, b.Attributes[0])).Should().Be("2:8+7");
		Text(markup.NamePlaceOf(b, b.Attributes[2])).Should().Be("3:16+3");
		Text(markup.PlaceOf(b, b.Attributes[1])).Should().Be("3:7+7");
		Text(markup.PlaceOf(b, b.Attributes[1], 4, 3)).Should().Be("3:11+3");
		Text(markup.PlaceOf(b, b.Attributes[2])).Should().Be("3:20+2");
		// The value's '<' is four characters of the source, so a part of the value has the place of all of it.
		Text(markup.PlaceOf(b, b.Attributes[3], 2, 1)).Should().Be("4:5+7");
	}

	[VerifyTest]
	public void ADocumentAfterOtherTextHasItsPlacesInTheWholeSource()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new DiagramParseContext("xsd", 0, ResourceLimits.Unlimited, diagnostics);
		var markup = NotNull(PlacedMarkup.Read("xsd\n\uFEFF<?xml version='1.0' encoding='windows-1252'?>\n<a/>", 4, context));
		Text(markup.PlaceOf(markup.Root)).Should().Be("3:1+2");
		PlacedMarkup.Read("<a>\n<b/>\n</c>", 4, context).Should().BeNull();
		Single(diagnostics).ToString().Should().Be("3:1: error: The end tag '</c>' has no start tag before it.");
	}

	[VerifyTest]
	public void ADocumentThatNestsPastTheLimitIsRefusedAtItsElement()
	{
		var limits = ResourceLimits.Unlimited with { MaxRecursionDepth = 2 };
		Read("<a>\n<b/><c></c></a>", out _, limits).Should().NotBeNull();
		var exception = Throws<MermaidResourceLimitException>(() => Read("<a>\n<b><c/></b></a>", out _, limits));
		exception.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
		(exception.Diagnostics[0].Line, exception.Diagnostics[0].Column).Should().Be((2, 4));
	}

	/// <summary>Cuts each corpus file at every character, and takes a character out of it and puts one in, and gives both readers the text.</summary>
	[VerifyTest]
	[Row("library.xsd")]
	[Row("garden.xsd")]
	public void ItRefusesWhatSvgMarkupRefuses(string file)
	{
		var text = File.ReadAllText(Path.Combine(Repository.Resolve("corpus/xsd"), file)).Replace(" encoding=\"ISO-8859-1\"", "", StringComparison.Ordinal);
		var wrong = new List<string>();
		for (var i = 0; i < text.Length; i++)
		{
			foreach (var source in new[] { text[..i], text.Remove(i, 1), text.Insert(i, "<"), text.Insert(i, "\""), text.Insert(i, "&") })
			{
				var isRead = Read(source, out var problems) is not null;
				if (isRead != (SvgMarkup.Parse(source, preserveWhitespace: true) is not null) || isRead == (problems.Length == 1))
				{
					wrong.Add($"{i}: {string.Join(' ', problems)}");
				}
			}
		}

		wrong.Should().BeEmpty($"{string.Join('\n', wrong.Take(20))}");
	}

	private static void Refuses(string source, string problem)
	{
		Read(source, out var problems).Should().BeNull();
		problems.Should().Equal([problem]);
		SvgMarkup.Parse(source, preserveWhitespace: true).Should().BeNull();
	}

	private static PlacedMarkup? Read(string source, out string[] problems, ResourceLimits? limits = null)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var markup = PlacedMarkup.Read(source, 0, new DiagramParseContext("xsd", 0, limits ?? ResourceLimits.Unlimited, diagnostics));
		problems = [.. diagnostics.Select(d => d.ToString())];
		return markup;
	}

	private static List<MarkupNode> Elements(MarkupNode root) => root.DescendantsAndSelf();

	private static string Text(YamlSpan place) => $"{place.Line}:{place.Column}+{place.Length}";
}
