using System.Globalization;
using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The enhanced layout of a user journey. Its annotations have <see cref="JourneyEnhancedAnnotationTests"/>. Every journey is drawn in both outputs, and
/// <see cref="JourneyPicture.Problems"/> and <see cref="JourneyPicture.SourceProblems"/> find no fault in either. The corpus
/// runs in the conformance project.
/// </summary>
public class JourneyEnhancedTests
{
	private const string Library = """
		journey
		    title A book from the library
		    section Find it
		      Search the catalogue: 4: Ada
		      Find the shelf: 2: Ada, Ben
		    section Take it home
		      Wait at the desk: 1: Ada
		      Read on the bus: 5: Ada
		      Bring it back: 3: Ben
		""";

	private static readonly Mermaid Host = HostOf(EnhancedJourneyLook.Instance);

	internal static Mermaid HostOf(IDiagramLook look) =>
		new(new MermaidOptions { Look = look.Name, Limits = ResourceLimits.Unlimited }, looks: [look]);

	/// <summary>Draws the journey in both outputs, which have the same texts, and gives the one in the stylesheet output.</summary>
	internal static JourneyPicture Draw(string source, Mermaid? host = null, string background = "#ffffff")
	{
		host ??= Host;
		var document = (JourneyDocument)host.Parse(source)!;
		var pictures = new List<JourneyPicture>();
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var picture = new JourneyPicture(host.RenderSvg(document, new RenderOptions { Output = output }), background);
			var problems = picture.Problems().Concat(picture.SourceProblems(document)).ToList();
			problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{source}");
			pictures.Add(picture);
		}

		pictures[1].Words("stm-journey-task").Should().Equal(pictures[0].Words("stm-journey-task"));
		return pictures[0];
	}

	private static string Tasks(int count, Func<int, int> score) => string.Concat(Enumerable.Range(1, count).Select(i => $"  Step {i}: {score(i)}: Ada\n"));

	internal static Gen<string> OneOf(params string[] words) => Gen.Int[0, words.Length - 1].Select(i => words[i]);

	[VerifyTest]
	public void TheEnhancedLayoutIsOffUntilALookTurnsItOn()
	{
		foreach (var look in StmLook.All)
		{
			look.Options.Enhances("journey").Should().BeFalse();
		}

		var mermaid = Mermaid.Default.RenderSvg(Library, new RenderOptions { Look = "mermaid" });
		Mermaid.Default.RenderSvg(Library).Should().Be(mermaid);
		mermaid.Should().NotContain("stm-journey");
	}

	[VerifyTest]
	public void TheLowestAndTheHighestScoreStandOutWithTheirNumbers()
	{
		var picture = Draw(Library);

		picture.Faces.Select(f => f.Mood).Should().Equal([1, -1, -1, 1, 0]);
		picture.Faces.Where(f => f.IsFull).Select(f => f.Id).Should().Equal(["task:3", "task:4"]);
		picture.Words("stm-journey-score").Should().Equal(["1", "5"]);
		picture.FaceOf(2).Radius.Should().BeGreaterThan(picture.FaceOf(1).Radius);
		picture.Words("stm-journey-axis").Should().Equal(["1", "2", "3", "4", "5"]);
	}

	[VerifyTest]
	public void ThePeopleHaveAMarkUnderEachOfTheirTasksAndInTheLegend()
	{
		var picture = Draw(Library);

		picture.Words("stm-frame-title").Should().Equal(["A book from the library"]);
		picture.Words("stm-frame-legend").Should().Equal(["Ada", "Ben"]);
		picture.Legend.Select(m => m.Initials.Lines[0]).Should().Equal(["A", "B"]);
		picture.Rows[0].Marks.Select(m => m.Person).Should().Equal(["Ada", "Ada", "Ben", "Ada", "Ada", "Ben"]);
		picture.Rows[0].Marks.Where(m => Math.Abs(((m.Box.Left + m.Box.Right) / 2) - picture.FaceOf(1).X) < 30).Should().HaveCount(2);
		picture.Legend.Select(m => m.Box.Fill).Distinct().Should().HaveCount(2);
	}

	[VerifyTest]
	public void ASectionIsABandOverItsTasks()
	{
		var row = Draw(Library).Rows[0];

		row.Bands.Select(b => b.Id).Should().Equal(["section:1", "section:2"]);
		foreach (var (band, tasks) in new[] { (row.Bands[0], new[] { 0, 1 }), (row.Bands[1], [2, 3, 4]) })
		{
			row.Faces.Select((f, i) => (f, i)).Where(f => f.f.X > band.Box.Left && f.f.X < band.Box.Right).Select(f => f.i).Should().Equal(tasks);
		}

		row.Bands.TrueForAll(b => b.Opens && b.Closes).Should().BeTrue();
		row.Lines.Count(l => l.Name == "stm-journey-border").Should().Be(1);
	}

	[VerifyTest]
	public void ThreeAlikeSectionsInARowHaveOneBand()
	{
		var picture = Draw("journey\n  section Sea\n  Swim: 4\n  section Sea\n  section Sea\n  Dry: 3\n  section Land\n  Walk: 2\n  section Sea\n  Dive: 5\n");

		picture.Rows[0].Bands.Select(b => b.Id).Should().Equal(["section:1", "section:2", "section:1"]);
	}

	[VerifyTest]
	public void AJourneyWithoutSectionsOrPeopleHasNoRoomForThem()
	{
		var picture = Draw("journey\n  Plain: 4\n  Simple: 2:\n  Done: 5\n");

		picture.Rows[0].Bands.Should().BeEmpty();
		picture.Rows[0].Marks.Should().BeEmpty();
		picture.Words("stm-frame-legend").Should().BeEmpty();
		picture.Height.Should().BeLessThan(Draw(Library).Height - 60);
	}

	[VerifyTest]
	public void TasksBeforeTheFirstSectionHaveNoBand()
	{
		var row = Draw("journey\n  Wake up: 2\n  section Day\n  Work: 4\n").Rows[0];

		row.Bands.Should().HaveCount(1);
		row.Bands[0].Box.Left.Should().BeGreaterThan(row.Faces[0].X);
	}

	[VerifyTest]
	public void ASectionWithoutATaskKeepsItsPlace()
	{
		var picture = Draw("journey\n  section One\n  Go: 5\n  section Two\n  section Three\n  Stop: 1\n  section Four\n");

		picture.Words("stm-journey-section").Should().Equal(["One", "Two", "Three", "Four"]);
		picture.Rows[0].Curves.Should().HaveCount(1);
		picture.Words("stm-journey-missing").Should().BeEmpty();
	}

	[VerifyTest]
	[Row("journey\n", 0)]
	[Row("journey\n  title Nothing yet\n", 0)]
	[Row("journey\n  title Nothing yet\n  section Later\n", 1)]
	[Row("journey\n  Only: 2: Ada\n", 1)]
	public void AJourneyWithAlmostNothingDraws(string source, int rows)
	{
		var picture = Draw(source);

		picture.Rows.Should().HaveCount(rows);
		picture.Faces.Where(f => f.IsFull).Should().BeEmpty();
		picture.Width.Should().BeGreaterThan(0);
		picture.Height.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void OneScoreForEveryTaskStandsOutNowhere()
	{
		var picture = Draw("journey\n  a: 4\n  b: 4\n  c: 4\n");

		picture.Words("stm-journey-score").Should().BeEmpty();
		picture.Faces.Where(f => f.IsFull).Should().BeEmpty();
	}

	[VerifyTest]
	public void ALowestScoreThatSmilesIsNotFull()
	{
		var picture = Draw("journey\n  a: 5\n  b: 4\n");

		picture.Faces.Select(f => f.IsFull).Should().Equal([true, false]);
		picture.Words("stm-journey-score").Should().Equal(["5", "4"]);
		picture.FaceOf(1).Radius.Should().Be(picture.FaceOf(0).Radius);
	}

	[VerifyTest]
	[Row("-2, 0, 8", "-2|-1|0|1|2|3|4|5|6|7|8", "-2|8")]
	[Row("3.5, 4.25", "1|2|3|4|5", "3.5|4.25")]
	[Row("12, 95.125", "0|20|40|60|80|100", "12|95.13")]
	[Row("5.5, 1", "1|2|3|4|5|6", "5.5|1")]
	[Row("20000, 5", "0|5,000|10,000|15,000|20,000", "20,000|5")]
	public void TheLinesReachAScoreOutsideOneToFive(string scores, string axis, string stands)
	{
		var picture = Draw("journey\n" + string.Concat(scores.Split(", ").Select((s, i) => $"  Step {i}: {s}: Ada\n")));

		picture.Words("stm-journey-axis").Should().Equal([.. axis.Split('|')]);
		picture.Words("stm-journey-score").Should().Equal([.. stands.Split('|')]);
	}

	[VerifyTest]
	public void AScoreThatIsNoNumberLeavesAGapInTheCurve()
	{
		var picture = Draw("journey\n  a: 4\n  b: 2\n  c: good\n  d: 5\n  e: Infinity\n  f: 3\n  g: 1\n");

		picture.Words("stm-journey-missing").Should().Equal(["No score", "No score"]);
		picture.Rows[0].Curves.Should().HaveCount(2);
		picture.Faces.Select(f => f.Id).Should().Equal(["task:1", "task:2", "task:4", "task:6", "task:7"]);

		// JavaScript reads no text as 0.
		Draw("journey\n  a: 4\n  b: :Ada\n").Words("stm-journey-score").Should().Equal(["4", "0"]);
	}

	[VerifyTest]
	[Row("1e300, -1e300, 4")]
	[Row("1e-9, 2")]
	[Row("123456789012345, 1")]
	[Row("-98765432109.875, 1")]
	[Row("1e22, 3")]
	[Row("0x10, 1")]
	public void AScoreOfEverySizeDraws(string scores) =>
		Draw("journey\n" + string.Concat(scores.Split(", ").Select((s, i) => $"  Step {i}: {s}: Ada\n"))).Faces.Should().HaveCount(scores.Split(", ").Length);

	[VerifyTest]
	public void TenTasksStayInOneRowAndElevenDoNot()
	{
		Draw("journey\n" + Tasks(10, i => i % 5)).Rows.Should().HaveCount(1);
		Draw("journey\n" + Tasks(11, i => i % 5)).Rows.Select(r => r.Faces.Count).Should().Equal([6, 5]);
	}

	[VerifyTest]
	public void ThirtyTasksWrapIntoRowsThatTheCurveJoins()
	{
		var picture = Draw("journey\n  section First\n" + Tasks(14, i => 1 + (i * 7 % 5)) + "  section Second\n" + Tasks(16, i => 1 + (i * 3 % 5)));

		picture.Rows.Count.Should().BeInRange(3, 5);
		picture.Rows.Select(r => r.IsOnward).Should().Equal([.. Enumerable.Range(1, picture.Rows.Count).Select(i => i < picture.Rows.Count)]);
		picture.Rows.Select(r => r.Faces.Count).Min().Should().BeGreaterThan(3);
		picture.Width.Should().BeLessThan(1021);

		// A section that goes on has a band in each row, which is open at the cut.
		var bands = picture.Rows.SelectMany(r => r.Bands).Where(b => b.Id == "section:1").ToList();
		bands.Count.Should().BeGreaterThan(1);
		bands.Select(b => b.Opens).Should().Equal([.. bands.Select((_, i) => i == 0)]);
		bands.Select(b => b.Closes).Should().Equal([.. bands.Select((_, i) => i == bands.Count - 1)]);
	}

	[VerifyTest]
	public void ARowBreaksBetweenTwoSectionsWhenThatLeavesFewColumnsEmpty()
	{
		JourneyRows.Breaks([0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1], 8, Unlimited).Should().Equal([0, 4, 11]);
		JourneyRows.Breaks([0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1], 8, Unlimited).Should().Equal([0, 6, 11]);
		JourneyRows.Breaks([0, 0, 0], 8, Unlimited).Should().Equal([0, 3]);
		JourneyRows.Breaks([0, 0, 0], 1, Unlimited).Should().Equal([0, 1, 2, 3]);
	}

	private static Checkpoint Unlimited => Checkpoint.Start(ResourceLimits.Unlimited, CancellationToken.None);

	[VerifyTest]
	public void TheConfigGivesTheWidthOfARow()
	{
		var picture = Draw("---\nconfig:\n  journey:\n    useWidth: 420\n---\njourney\n" + Tasks(7, i => i % 5));

		picture.Rows.Count.Should().BeGreaterThan(1);
		picture.Width.Should().BeLessThan(421);
		Draw("---\nconfig:\n  journey:\n    useWidth: 10\n---\njourney\n" + Tasks(3, i => i)).Rows.Should().HaveCount(3);
	}

	[VerifyTest]
	public void TheRootFollowsUseMaxWidth()
	{
		const string Fixed = "---\nconfig:\n  journey:\n    useMaxWidth: false\n---\n" + Library;

		var height = string.Create(CultureInfo.InvariantCulture, $" height=\"{Draw(Fixed).Height}\" viewBox");
		Host.RenderSvg(Library).Should().NotContain(height);
		Host.RenderSvg(Fixed).Should().Contain(height);
	}

	[VerifyTest]
	public void LongNamesWrapAndAreNotCut()
	{
		const string Name = "Find out which of the three clinics in the town still takes new patients this year";
		var picture = Draw($"journey\n  section Everything that happens before the appointment at the clinic\n  {Name}: 2: A relative of the patient who drives\n  Donaudampfschifffahrtsgesellschaftskapitaen calls: 4\n  section After\n  Rest<br>well: 5\n");

		picture.Words("stm-journey-task")[0].Should().Be(Name);
		picture.Words("stm-journey-task")[2].Should().Be("Rest well");
		picture.Words("stm-journey-section")[0].Should().Be("Everything that happens before the appointment at the clinic");
	}

	[VerifyTest]
	public void AnEntityCodeIsTheCharacterItNames()
	{
		var picture = Draw("journey\n  title Tea #amp; cake\n  section A #lt; B\n  Say #quot;yes#quot;: 4: Ada #amp; Ben\n");

		picture.Words("stm-frame-title").Should().Equal(["Tea & cake"]);
		picture.Words("stm-journey-section").Should().Equal(["A < B"]);
		picture.Words("stm-journey-task").Should().Equal(["Say \"yes\""]);
		picture.Words("stm-frame-legend").Should().Equal(["Ada & Ben"]);
	}

	[VerifyTest]
	public void AFullHouseOfPeopleWrapsUnderItsTask()
	{
		var people = string.Join(", ", Enumerable.Range(1, 30).Select(i => $"Guest {i}"));
		var picture = Draw($"journey\n  Arrive: 4: {people}\n  Dance: 5: Guest 7, Guest 7, Guest 2\n");

		picture.Rows[0].Marks.Should().HaveCount(32);
		picture.Rows[0].Marks.TakeLast(2).Select(m => m.Person).Should().Equal(["Guest 2", "Guest 7"]);
	}

	[VerifyTest]
	[Row("Me|Cat", "M|C")]
	[Row("DataAnalyst|DataEngineer|Developer", "DA|DE|D")]
	[Row("Ben|Bob|Ada", "Be|Bo|A")]
	[Row("User 1|User 12|user 1234", "U1|U12|U123")]
	[Row("O'Hara|Van der Berg", "O|VD")]
	[Row("A|a|A!", "A2|A3|A4")]
	[Row("😀|😀😀|??", "😀2|😀3|?")]
	[Row("élodie", "É")]
	public void EachPersonHasInitialsThatNoOtherHas(string names, string initials) =>
		JourneyInitials.Of([.. names.Split('|')]).Should().Equal([.. initials.Split('|')]);

	[VerifyTest]
	public void EveryLookDrawsItInItsColours()
	{
		foreach (var look in StmLook.All)
		{
			Draw(Library, HostOf(new EnhancedJourneyLook("enhanced-" + look.Name, look)), look.Background);
		}

		foreach (var (theme, background) in new[] { ("dark", "#333333"), ("forest", "#ffffff"), ("neutral", "#ffffff"), ("base", "#ffffff") })
		{
			Draw($"---\nconfig:\n  theme: {theme}\n---\n{Library}", background: background);
		}
	}

	[VerifyTest]
	public void TheWordsOfTheWholeDiagramStandAroundIt()
	{
		var picture = Draw("%% @title A slow book\n%% @subtitle The desk is the worst of it.\n%% @source Two visits in May\n" + Library);

		picture.Words("stm-frame-title").Should().Equal(["A slow book"]);
		picture.Words("stm-frame-subtitle").Should().Equal(["The desk is the worst of it."]);
		picture.Words("stm-frame-source").Should().Equal(["Source: Two visits in May"]);
	}

	[VerifyTest]
	public void AnAnimatedJourneyDraws()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			foreach (var preset in new[] { "auto", "build", "tour" })
			{
				Host.Render($"---\nanimation: {preset}\n---\n{Library}", new RenderOptions { Output = output }).Svg.Should().Contain("stm-journey-curve");
			}
		}
	}

	[VerifyTest]
	public void NoJourneyHasATextCutOrOverSomething()
	{
		var word = OneOf("Wait", "Ask at the desk", "Look for the reading room on the market square", "settlement_of_orders_of_the_year", "八月の図書館", "W", "Go");
		var person = OneOf("Ada", "Ben", "Bob", "Librarian", "Night porter", "Guest 1", "Guest 12", "館長");
		var score = Gen.Frequency((12, Gen.Int[1, 5].Select(i => i.ToString(CultureInfo.InvariantCulture))), (1, OneOf("0", "-3", "3.5", "7", "40", "none", "")));
		var task = Gen.Select(word, score, person.Array[0, 4], Gen.Int[0, 5]);
		task.Array[0, 40].Sample(
			tasks =>
			{
				var source = new StringBuilder("journey\n");
				for (var i = 0; i < tasks.Length; i++)
				{
					var (name, value, people, section) = tasks[i];
					if (section == 0)
					{
						source.Append(CultureInfo.InvariantCulture, $"  section {name}\n");
					}

					source.Append(CultureInfo.InvariantCulture, $"  {name}: {value}: {string.Join(", ", people)}\n");
				}

				Draw(source.ToString());
			},
			iter: 300);
	}
}
