using System.Globalization;
using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Rendering;

public class FrameLayoutTests
{
	private const string Family = "\"trebuchet ms\", verdana, arial, sans-serif";
	private const string LongWord = "https://example.com/plans/2027/the-opening-of-the-shop/with-every-change-since-the-first-draft.html";

	private static readonly DiagramTones Tones = DiagramTones.From(Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = "calm" }).Config.ThemeVariables, null);

	private static readonly DiagramFrame Full = new()
	{
		Title = "The bank's new format cost us six days",
		Subtitle = "The card payments run over, and the opening moves with them.",
		Legend = Legend(Tones),
		Marks =
		[
			new FrameNote("The bank changed its message format, so the card payments were built twice.", "A new format"),
			new FrameNote("The approval takes five working days, and nobody on the team can shorten it."),
		],
		Notes =
		[
			new FrameNote("All dates are working days. Weekends are left out of every length.", "Dates"),
			new FrameNote("The shop opens with cards only. Vouchers follow in the spring, once the orders have run for a month without a fault.", "Vouchers"),
			new FrameNote("The plan is read again every Monday."),
		],
		Sources = ["The team's plan of 27 January 2027"],
		LeftOut = ["The work of the design agency, which has a plan of its own."],
	};

	private static readonly DiagramFrame Long = new()
	{
		Title = "A title that goes on for so long that no picture of an ordinary width holds it on one line, whatever its font is",
		Subtitle = "A subtitle with a word that is wider than the picture: " + LongWord,
		Legend =
		[
			LegendEntry.Box("A role whose words say far more than a legend has room for on one line of a narrow picture", Tones[DiagramTone.Ask]),
			LegendEntry.Mark("Its words stand beside a name that is long too", "a mark with a name that nobody would call short, not even its author", Tones[DiagramTone.Plain]),
			LegendEntry.Sign(LongWord, Tones[DiagramTone.Good]),
		],
		Marks = [.. Enumerable.Range(1, 120).Select(i => new FrameNote(i % 3 == 0 ? LongWord : $"The text of the mark {i}", i % 2 == 0 ? $"Heading {i}" : null))],
		Notes = [new FrameNote(LongWord, LongWord)],
		Sources = [LongWord, LongWord],
		LeftOut = [LongWord],
	};

	/// <summary>An entry of each sample.</summary>
	private static LegendEntry[] Legend(DiagramTones tones) =>
	[
		LegendEntry.Box("A person decides", tones[DiagramTone.Ask]),
		LegendEntry.Box("The shop's own work", tones[DiagramTone.Plain]),
		LegendEntry.Edge("It failed", tones, DiagramTone.Fail),
		LegendEntry.Line("Orders", tones.Series[0]),
		LegendEntry.Bar("A task", tones[DiagramTone.Active].Fill, tones[DiagramTone.Active].Outline),
		LegendEntry.Bar("Done so far", tones[DiagramTone.Active].Fill, tones[DiagramTone.Active].Outline, done: tones[DiagramTone.Active].Outline),
		LegendEntry.Bar("Planned", "none", tones[DiagramTone.Muted].Outline, "3 2"),
		LegendEntry.Hatch("Waits for someone else", tones[DiagramTone.Muted]),
		LegendEntry.Mark("Erased when the customer asks for it", "personal", tones[DiagramTone.Plain]),
		LegendEntry.Sign("It passed", tones[DiagramTone.Good]),
		LegendEntry.Bar("Critical", tones[DiagramTone.Active].Fill, tones[DiagramTone.Fail].Outline, sign: tones[DiagramTone.Fail]),
		LegendEntry.Diamond("A milestone", tones[DiagramTone.Active].Fill, tones[DiagramTone.Active].Outline),
	];

	public static IEnumerable<(string Name, double Width)> Sizes() =>
		from name in new[] { nameof(Full), nameof(Long) }
		from width in new[] { 40.0, 320, 480, 700, 1400 }
		select (name, width);

	[VerifyTest]
	[RowSource(nameof(Sizes))]
	public void NoTextStandsOverAnythingElseInEitherOutput(string name, double width)
	{
		var frame = name == nameof(Full) ? Full : Long;
		foreach (var attributes in new[] { false, true })
		{
			var family = attributes ? SvgOutput.Attributes.FontFamily : Family;
			var layout = Of(frame, width, 200, family: family);
			Check(Draw(layout, width, 200, attributes, family), layout, width, 200, family);
		}
	}

	[VerifyTest]
	public void AFrameWithNothingInItKeepsThePicturesCanvas()
	{
		DiagramFrame[] empty =
		[
			new(),
			new()
			{
				Title = " ",
				Subtitle = "",
				Legend = [LegendEntry.Box("", Tones[DiagramTone.Ask])],
				Marks = [new FrameNote("", " ")],
				Notes = [new FrameNote("")],
				Sources = [" "],
				LeftOut = [""],
			},
		];
		foreach (var frame in empty)
		{
			var layout = Of(frame, 40, 25, new FrameRoom(0, 0, 40, 25));
			(layout.Width, layout.Height, layout.PictureX, layout.PictureY).Should().Be((40, 25, 0, 0));
			SvgDocuments.Write(svg => Document(svg, layout, () => layout.Write(svg))).Should().NotContain("stm-frame");
		}
	}

	[VerifyTest]
	public void EachPartAloneMakesRoomOnlyForItself()
	{
		var bare = 200 + (2 * FrameLayout.Margin);
		(string Part, DiagramFrame Frame, bool Above)[] parts =
		[
			("title", new() { Title = "Title" }, true),
			("subtitle", new() { Subtitle = "Subtitle" }, true),
			("legend", new() { Legend = [Full.Legend[0]] }, true),
			("mark", new() { Marks = [Full.Marks[0]] }, false),
			("note", new() { Notes = [Full.Notes[0]] }, false),
			("source", new() { Sources = ["A book"] }, false),
			("left out", new() { LeftOut = ["A chapter"] }, false),
		];
		foreach (var (part, frame, above) in parts)
		{
			var layout = Of(frame, 600, 200);
			Check(Draw(layout, 600, 200), layout, 600, 200);
			layout.Width.Should().Be(600 + (2 * FrameLayout.Margin), part);
			layout.Height.Should().BeGreaterThan(bare, part);
			layout.PictureX.Should().Be(FrameLayout.Margin, part);
			(layout.PictureY > FrameLayout.Margin).Should().Be(above, part);
		}
	}

	[VerifyTest]
	public void ANarrowPictureWidensToTheLeastWidth()
	{
		Of(new() { Title = "Title" }, 40, 200).Width.Should().Be(FrameLayout.LeastWidth + (2 * FrameLayout.Margin));
	}

	[VerifyTest]
	[Row(40, 1)]
	[Row(480, 2)]
	[Row(1400, 3)]
	[Row(5000, 3)]
	public void NotesStandInTheirOrderInOneToThreeColumns(double width, int columns)
	{
		var notes = Enumerable.Range(0, 9).Select(i => new FrameNote(string.Concat(Enumerable.Repeat("words ", (i % 4 * 9) + 1)), $"Note {i}")).ToList();
		var svg = Draw(Of(new() { Notes = notes }, width, 100), width, 100);
		var headings = Texts(svg, "stm-frame-note-heading");

		headings.Select(t => t.X).Distinct().Should().HaveCount(columns);
		headings.OrderBy(t => t.X).ThenBy(t => t.Y).Select(t => t.Text).Should().Equal(notes.Select(n => n.Heading!).ToList());
		headings.GroupBy(t => t.X).Select(c => c.Min(t => t.Y)).Distinct().Should().HaveCount(1);
	}

	[VerifyTest]
	public void NotesStandInThePicturesFreeRoomWhenTheyFit()
	{
		var under = Of(Full, 900, 400);
		var room = new FrameRoom(600, 40, 280, 340);
		var layout = Of(Full, 900, 400, room);
		var svg = Draw(layout, 900, 400);
		Check(svg, layout, 900, 400, room: room);
		layout.Height.Should().BeLessThan(under.Height);
		foreach (var text in Texts(svg, "stm-frame-note").Concat(Texts(svg, "stm-frame-note-heading")))
		{
			var inRoom = text.X >= layout.PictureX + room.X && text.Y > layout.PictureY + room.Y && text.Y < layout.PictureY + room.Y + room.Height;
			inRoom.Should().Be(!Full.Marks.Any(m => m.Heading == text.Text || m.Text.Contains(text.Text, StringComparison.Ordinal)), text.Text);
		}

		foreach (var small in new[] { new FrameRoom(600, 40, 280, 60), new FrameRoom(600, 40, 100, 340), new FrameRoom(600, 40, double.NaN, 340) })
		{
			var other = Of(Full, 900, 400, small);
			other.Height.Should().Be(under.Height);
			Draw(other, 900, 400).ToString().Should().Be(Draw(under, 900, 400).ToString());
		}
	}

	[VerifyTest]
	public void WrappingKeepsEveryCharacter()
	{
		const string Emoji = "🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲🚲";
		var svg = Draw(Of(new() { Subtitle = $"One  two\t{Emoji} three {LongWord} four<br/>five" }, 320, 50), 320, 50);
		var lines = Texts(svg, "stm-frame-subtitle").Select(t => t.Text).ToList();

		string.Concat(lines).Replace(" ", "", StringComparison.Ordinal).Should().Be($"Onetwo{Emoji}three{LongWord}fourfive");
		lines[0].Should().Be("One two");
		lines[^1].Should().Be("five");
		foreach (var line in lines)
		{
			char.IsLowSurrogate(line[0]).Should().BeFalse(line);
		}
	}

	[VerifyTest]
	public void SeveralSourcesStandOnOneLine()
	{
		var svg = Draw(Of(new() { Sources = ["The plan", " ", "A talk with the bank.", "The orders"], LeftOut = ["Returns", "Vouchers"] }, 900, 50), 900, 50);

		Texts(svg, "stm-frame-source").Select(t => t.Text).Should().Equal(["Source: The plan; A talk with the bank. The orders"]);
		Texts(svg, "stm-frame-left-out").Select(t => t.Text).Should().Equal(["Left out: Returns; Vouchers"]);
	}

	[VerifyTest]
	public void AMarkWithNoTextLeavesItsNumberOut()
	{
		var svg = Draw(Of(new() { Marks = [new FrameNote("First"), new FrameNote(" "), new FrameNote("Third")] }, 900, 50), 900, 50);

		Marks(svg).Should().Equal(["1", "3"]);
	}

	[VerifyTest]
	public void ALegendDrawsEachEntryAsThePictureDoes()
	{
		foreach (var attributes in new[] { false, true })
		{
			var svg = Draw(Of(new() { Legend = Full.Legend }, 1400, 50), 1400, 50, attributes);
			var samples = svg.Descendants().Where(e => (string?)e.Attribute("class") == "stm-frame-sample").ToList();
			string[][] expected =
			[
				["rect", "circle", "path"],
				["rect"],
				["path", "circle", "path"],
				["path"],
				["rect"],
				["rect", "rect", "rect"],
				["rect"],
				["rect", "path"],
				["rect"],
				["circle", "path"],
				["rect", "circle", "path"],
				["path"],
			];
			samples.Select(Shapes).Select(s => string.Join(' ', s)).Should().Equal(expected.Select(s => string.Join(' ', s)).ToList());
			Colours(samples[2])[0].Should().Be(Tones.Fail.Line);
			samples[2].Descendants().Attributes("stroke-dasharray").Single().Value.Replace(',', ' ').Should().Be(Tones.Fail.Dash!);
			Colours(samples[3]).Should().Equal([Tones.Series[0]]);
			samples[6].Descendants().Attributes("fill").Single().Value.Should().Be("none");
			samples[11].Descendants().Attributes("fill").Single().Value.Should().Be(Tones[DiagramTone.Active].Fill);
			Texts(svg, "stm-frame-mark-name").Select(t => t.Text).Should().Equal(["personal"]);
		}

		static string[] Shapes(XElement sample) => [.. sample.Descendants().Where(e => e.Name.LocalName is not ("g" or "text")).Select(e => e.Name.LocalName)];
		static string[] Colours(XElement sample) => [.. sample.Descendants().Attributes("stroke").Select(a => a.Value)];
	}

	[VerifyTest]
	public void AModuleDrawsTheFrameInEveryLookAndBothOutputs()
	{
		var mermaid = new Mermaid(modules: [new FramedModule()]);
		foreach (var look in StmLook.All.Select(l => l.Name).Concat(ColorSchemeLook.BuiltIn.Select(l => l.Name)).Append("mermaid"))
		{
			var styles = mermaid.ResolveStyles("framed", new RenderOptions { Look = look });
			var tones = DiagramTones.From(styles.Config.ThemeVariables, styles.Key.Site.LookRoles);
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var svg = XDocument.Parse(SvgDocuments.Checked(mermaid.RenderSvg("framed 480 240", new RenderOptions { Look = look, Output = output })));
				var title = svg.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == Full.Title);
				((string?)title.Attribute("fill")).Should().Be(tones[DiagramTone.Plain].Text, look);
				var texts = AllTexts(svg);
				texts.Select(t => t.Text).Should().Contain("personal", look);
				texts.Count(t => t.Text is "1" or "2").Should().Be(4, look);
			}
		}
	}

	[VerifyTest]
	public void ACancelledRenderStopsTheFrame()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();
		var checkpoint = Checkpoint.Start(ResourceLimits.Unlimited, source.Token);
		Throws<OperationCanceledException>(() => FrameLayout.Of(Full, 480, 200, Tones, Family, TextMeasurer.Default, checkpoint));
	}

	private static FrameLayout Of(DiagramFrame frame, double width, double height, FrameRoom? room = null, string family = Family) =>
		FrameLayout.Of(frame, width, height, Tones, family, TextMeasurer.Default, room: room);

	private static XDocument Draw(FrameLayout layout, double width, double height, bool attributes = false, string family = Family)
	{
		void Write(SvgWriter svg) => Document(svg, layout, () => WritePicture(svg, layout, Tones, family, width, height));
		return XDocument.Parse(attributes ? SvgDocuments.WriteAttributes(Write) : SvgDocuments.Write(Write));
	}

	private static void Document(SvgWriter svg, FrameLayout layout, Action draw)
	{
		svg.StartElement("svg");
		svg.WriteAttribute("viewBox", string.Create(CultureInfo.InvariantCulture, $"0 0 {layout.Width} {layout.Height}"));
		draw();
		svg.EndElement();
	}

	/// <summary>Draws a plain box with two numbered marks, and the frame after it.</summary>
	private static void WritePicture(SvgWriter svg, FrameLayout layout, DiagramTones tones, string family, double width, double height)
	{
		svg.StartElement("g");
		svg.WriteAttribute("transform", $"translate({layout.PictureX}, {layout.PictureY})");
		svg.StartElement("rect");
		svg.WriteAttribute("id", "picture");
		svg.WriteAttribute("x", 0.5);
		svg.WriteAttribute("y", 0.5);
		svg.WriteAttribute("width", width - 1);
		svg.WriteAttribute("height", height - 1);
		svg.WriteAttribute("fill", tones[DiagramTone.Plain].Fill);
		svg.WriteAttribute("stroke", tones[DiagramTone.Plain].Outline);
		svg.EndElement();
		NumberedMark.Write(svg, tones, 1, width / 4, height / 2, family, TextMeasurer.Default);
		NumberedMark.Write(svg, tones, 2, width / 2, height / 2, family, TextMeasurer.Default);
		svg.EndElement();
		layout.Write(svg);
	}

	/// <summary>
	/// Fails unless every text and sample of the frame is on the canvas, apart from each other and outside the picture or in
	/// its free room. A mark's name and number stand on their own pill and disc.
	/// </summary>
	private static void Check(XDocument svg, FrameLayout layout, double width, double height, string family = Family, FrameRoom? room = null)
	{
		var problems = new List<string>();
		var frame = svg.Root!.Elements().Last();
		var boxes = new List<Box>();
		foreach (var text in TextElements(frame))
		{
			var metrics = TextMeasurer.Default.Measure(text.Value, new FontSpec(family, Number(text, "font-size"), text.Attribute("font-weight") is null ? 400 : (int)Number(text, "font-weight")));
			var x = Number(text, "x") - ((string?)text.Attribute("text-anchor") == "middle" ? metrics.Width / 2 : 0);
			var y = Number(text, "y");
			boxes.Add(new Box(text.Value, x, y - metrics.Ascent, x + metrics.Width, y + metrics.Descent, true));
		}

		foreach (var rect in frame.Descendants().Where(e => e.Name.LocalName == "rect"))
		{
			var (x, y) = (Number(rect, "x"), Number(rect, "y"));
			boxes.Add(new Box("a rect", x, y, x + Number(rect, "width"), y + Number(rect, "height"), false));
		}

		foreach (var circle in frame.Descendants().Where(e => e.Name.LocalName == "circle"))
		{
			var place = ((string)circle.Parent!.Attribute("transform")!)["translate(".Length..^1].Split(',');
			var (x, y, r) = (double.Parse(place[0], CultureInfo.InvariantCulture), double.Parse(place[1], CultureInfo.InvariantCulture), Number(circle, "r"));
			boxes.Add(new Box("a sign", x - r, y - r, x + r, y + r, false));
		}

		var picture = new Box("the picture", layout.PictureX, layout.PictureY, layout.PictureX + width, layout.PictureY + height, false);
		for (var i = 0; i < boxes.Count; i++)
		{
			var box = boxes[i];
			if (box.Left < 0 || box.Top < 0 || box.Right > layout.Width + 0.01 || box.Bottom > layout.Height)
			{
				problems.Add($"{box} is cut at {layout.Width} by {layout.Height}");
			}

			var free = room is { } r && box.Left >= picture.Left + r.X && box.Right <= picture.Left + r.X + r.Width + 0.01
				&& box.Top >= picture.Top + r.Y && box.Bottom <= picture.Top + r.Y + r.Height;
			if (box.Meets(picture) && !free)
			{
				problems.Add($"{box} is over {picture}");
			}

			for (var j = i + 1; j < boxes.Count; j++)
			{
				if (box.IsText && box.Meets(boxes[j]) && (boxes[j].IsText || !boxes[j].Holds(box)))
				{
					problems.Add($"{box} is over {boxes[j]}");
				}
			}
		}

		boxes.Count(b => b.IsText).Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	private static double Number(XElement element, string name) => double.Parse((string)element.Attribute(name)!, CultureInfo.InvariantCulture);

	/// <summary>The texts, without the empty ones the attribute output writes for flutter_svg.</summary>
	private static IEnumerable<XElement> TextElements(XElement root) => root.Descendants().Where(e => e.Name.LocalName == "text" && e.Value.Length > 0);

	private static List<(string Text, double X, double Y)> AllTexts(XDocument svg) =>
		[.. TextElements(svg.Root!).Select(t => (t.Value, Number(t, "x"), Number(t, "y")))];

	private static List<(string Text, double X, double Y)> Texts(XDocument svg, string type) =>
		[.. TextElements(svg.Root!).Where(e => (string?)e.Attribute("class") == type).Select(t => (t.Value, Number(t, "x"), Number(t, "y")))];

	/// <summary>The numbers of the marks the frame draws.</summary>
	private static List<string> Marks(XDocument svg) =>
		[.. svg.Root!.Elements().Last().Elements().Where(e => (string?)e.Attribute("class") == "stm-mark").Select(e => e.Value)];

	private sealed record Box(string Name, double Left, double Top, double Right, double Bottom, bool IsText)
	{
		public bool Meets(Box other) => Left < other.Right - 0.01 && other.Left < Right - 0.01 && Top < other.Bottom - 0.01 && other.Top < Bottom - 0.01;

		public bool Holds(Box text) => text.Left >= Left && text.Right <= Right && text.Top >= Top - 1 && text.Bottom <= Bottom + 1;
	}

	private sealed class FramedDocument(double width, double height) : MermaidDocument
	{
		public override string DiagramType => "framed";

		public double Width { get; } = width;

		public double Height { get; } = height;
	}

	private sealed class FramedLayout(FrameLayout frame) : DiagramLayout(frame.Width, frame.Height)
	{
		public FrameLayout Frame { get; } = frame;
	}

	/// <summary>Draws <c>framed 480 240</c> as a box of that size in <see cref="Full"/>, as a type calls the frame.</summary>
	private sealed class FramedModule : DiagramModule<FramedDocument, FramedLayout>
	{
		public override string DiagramType => "framed";

		public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("framed", StringComparison.Ordinal);

		protected override FramedDocument? AsDocument(MermaidDocument document) => document as FramedDocument;

		protected override FramedLayout? AsLayout(DiagramLayout layout) => layout as FramedLayout;

		public override FramedDocument Parse(ReadOnlySpan<char> source, DiagramParseContext context)
		{
			var words = source[context.BodyStart..].ToString().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			return new FramedDocument(double.Parse(words[1], CultureInfo.InvariantCulture), double.Parse(words[2], CultureInfo.InvariantCulture));
		}

		public override void Write(FramedDocument document, StringBuilder output) =>
			output.Append(CultureInfo.InvariantCulture, $"framed {document.Width} {document.Height}\n");

		public override FramedLayout Layout(FramedDocument document, DiagramRenderContext context)
		{
			var frame = new DiagramFrame
			{
				Title = Full.Title,
				Subtitle = Full.Subtitle,
				Legend = Legend(DiagramTones.Of(context)),
				Marks = Full.Marks,
				Notes = Full.Notes,
				Sources = Full.Sources,
				LeftOut = Full.LeftOut,
			};
			var layout = FrameLayout.Of(frame, document.Width, document.Height, context);
			return new FramedLayout(layout) { ViewBox = new SvgViewBox(0, 0, layout.Width, layout.Height) };
		}

		public override void Render(FramedDocument document, FramedLayout layout, SvgWriter svg, DiagramRenderContext context) =>
			WritePicture(svg, layout.Frame, DiagramTones.Of(context), Mermaid.FontFamily(context.Config), document.Width, document.Height);
	}
}
