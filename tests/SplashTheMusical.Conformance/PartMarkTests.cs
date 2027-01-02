using System.Collections.Concurrent;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Every drawn case of the types with notes on their parts has a note above each of its statements and members. Each note
/// has its text under the picture, with the number that stands in the picture, and no number covers a text or another
/// number.
/// </summary>
public class PartMarkTests
{
	/// <summary>One case of so many is drawn in every look, and the others in the default one.</summary>
	private const int CasesInEveryLook = 12;

	[VerifyTest]
	[Row("class")]
	[Row("flowchart")]
	[Row("swimlanes")]
	[Row("state")]
	[Row("requirement")]
	public void EveryNoteHasANumberThatCoversNothing(string folder)
	{
		var host = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });
		var looks = StmLook.All.Select(l => (l.Name, l.Background)).Append((StmDefaultLook.Instance.Name, "#ffffff")).ToList();
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith(folder + "/", StringComparison.Ordinal)).ToList();
		var problems = new ConcurrentQueue<string>();
		var (drawn, marks) = (0, 0);
		Parallel.ForEach(Enumerable.Range(0, cases.Count), index =>
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, cases[index]);
			if (!host.TryParse(source, out var document, out _))
			{
				return;
			}

			var notes = 0;
			if (!Annotate(NotNull(document), ref notes))
			{
				return;
			}

			foreach (var (look, background) in index % CasesInEveryLook == 0 ? looks : [looks[^1]])
			{
				// A collapsed subgraph hides the notes in it, so every one is open.
				var options = new RenderOptions { Look = look, Output = SvgOutput.Attributes, CollapsedGroups = [], Animation = new AnimationOptions { Enabled = false } };
				string svg;
				string styled;
				try
				{
					svg = host.RenderSvg(document, options);
					styled = host.RenderSvg(document, options with { Output = SvgOutput.Stylesheet });
				}
				catch (Exception e) when (e is MermaidParseException or DiagramNotDrawnException)
				{
					// mermaid.js refuses the case too, or STM does not draw it.
					return;
				}

				var picture = new MarkedPicture(svg);
				_ = Interlocked.Increment(ref drawn);
				_ = Interlocked.Add(ref marks, picture.Marks.Count);
				var found = picture.Problems(picture.Marks.Count);
				var words = picture.Root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-frame-note").Select(e => e.Value).ToList();
				var texts = picture.Notes.Select(n => n.Text).ToHashSet();
				found.AddRange(Enumerable.Range(1, notes).Where(n => words.Count(w => w == $"Note {n}") != 1).Select(n => $"note {n} is under the picture {words.Count(w => w == $"Note {n}")} times"));
				if (words.Count(w => !texts.Contains(w)) is > 0 and var without && !MayLeaveOut(document))
				{
					found.Add($"{without} notes have no number");
				}

				if (styled.Split("class=\"stm-mark\"").Length - 1 != 2 * picture.Marks.Count)
				{
					found.Add("the stylesheet output has other marks");
				}

				foreach (var mark in picture.Root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-mark").Take(1))
				{
					var (fill, text) = ((string)mark.Elements().First(e => e.Name.LocalName == "rect").Attribute("fill")!, (string)mark.Elements().Last().Attribute("fill")!);
					if (Contrast(fill, text) < 4.5 || (!source.Contains("theme", StringComparison.OrdinalIgnoreCase) && Contrast(fill, background) < 3))
					{
						found.Add($"a number in {text} on {fill} has too little contrast");
					}
				}

				foreach (var problem in found)
				{
					problems.Enqueue($"{cases[index]} in {look}: {problem}");
				}
			}
		});

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Order(StringComparer.Ordinal).Take(60))}");
		drawn.Should().BeGreaterThan(0);
		marks.Should().BeGreaterThan(drawn);
	}

	private static double Contrast(string a, string b) => SchemeColor.Contrast(SchemeColor.FromKhroma(a), SchemeColor.FromKhroma(b));

	private static MermaidAnnotation[] Next(ref int notes) => [new("note", $"Note {++notes}")];

	/// <summary>Puts <c>Note n</c> above each statement that draws a part, and returns whether the type keeps them.</summary>
	private static bool Annotate(MermaidDocument document, ref int notes)
	{
		switch (document)
		{
			case ClassDocument diagram:
				Annotate(diagram.Statements, ref notes);
				return true;
			case StateDocument diagram:
				Annotate(diagram.Statements, 0, ref notes);
				return true;
			case RequirementDocument diagram:
				foreach (var statement in diagram.Statements.Where(s => s is not (RequirementClassDefinition or RequirementDirection)))
				{
					statement.Annotations = Next(ref notes);
				}

				return true;
			case FlowchartDocument diagram:
				foreach (var node in diagram.Nodes)
				{
					node.Annotations = Next(ref notes);
				}

				foreach (var edge in diagram.Edges)
				{
					edge.Annotations = Next(ref notes);
				}

				foreach (var subgraph in diagram.Subgraphs)
				{
					subgraph.Annotations = Next(ref notes);
				}

				return true;
			default:
				return false;
		}
	}

	private static void Annotate(List<ClassStatement> statements, ref int notes)
	{
		foreach (var statement in statements)
		{
			if (statement is ClassDirection or ClassStyleDefinition)
			{
				continue;
			}

			statement.Annotations = Next(ref notes);
			if (statement is ClassDefinition { Members: { Count: > 0 } members } definition)
			{
				definition.MemberAnnotations = [];
				for (var i = 0; i < members.Count; i++)
				{
					definition.MemberAnnotations.Add(new ClassMemberAnnotations(i, Next(ref notes)));
				}
			}
			else if (statement is ClassNamespace space)
			{
				Annotate(space.Statements, ref notes);
			}
		}
	}

	private static void Annotate(List<StateStatement> statements, int depth, ref int notes)
	{
		foreach (var statement in statements)
		{
			if (statement is StateClassDefinition or StateHideEmptyDescription or StateScale or StateFloatingNote || (depth == 0 && statement is StateDirection))
			{
				continue;
			}

			statement.Annotations = Next(ref notes);
			if (statement is StateBlock { Statements: { } inner })
			{
				Annotate(inner, depth + 1, ref notes);
			}
		}
	}

	/// <summary>Whether a statement is about something that may not be drawn, such as a class that no other statement adds or a lane with no node.</summary>
	private static bool MayLeaveOut(MermaidDocument document) => document switch
	{
		ClassDocument diagram => MayLeaveOut(diagram.Statements),
		StateDocument diagram => MayLeaveOut(diagram.Statements),
		RequirementDocument diagram => diagram.Statements.Exists(s => s is RequirementStyle or RequirementClassAssignment),
		FlowchartDocument diagram => diagram.Edges.Exists(e => e.Stroke == FlowchartStroke.Invisible) || (diagram.DiagramType == "swimlane" && diagram.Subgraphs.Exists(s => s.Nodes.Count == 0)),
		_ => false,
	};

	private static bool MayLeaveOut(List<ClassStatement> statements) =>
		statements.Exists(s => s is ClassStyle or ClassCssClass or ClassInteraction or ClassMemberStatement { Member: null } || (s is ClassNamespace space && MayLeaveOut(space.Statements)));

	private static bool MayLeaveOut(List<StateStatement> statements) =>
		statements.Exists(s => s is StateStyle or StateClassAssignment or StateClick or StateBlock { Kind: StateKind.Default, Description: null, Statements: null } || (s is StateBlock { Statements: { } inner } && MayLeaveOut(inner)));
}
