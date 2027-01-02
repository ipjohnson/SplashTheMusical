using System.Collections.Concurrent;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.EventModeling;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Every case of a type with numbered marks that is drawn has a note above each of its statements. Each note has its
/// text under the picture, with the number that stands in the picture, and no number covers a text or another number.
/// </summary>
public class PartMarkTests
{
	/// <summary>One case of so many is drawn in every look, and the others in the default one.</summary>
	private const int CasesInEveryLook = 12;

	[VerifyTest]
	[Row("class")]
	[Row("kanban")]
	[Row("mindmap")]
	[Row("treeView")]
	[Row("ishikawa")]
	[Row("eventmodeling")]
	[Row("zenuml")]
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
			Annotate(document!, ref notes);
			foreach (var (look, background) in index % CasesInEveryLook == 0 ? looks : [looks[^1]])
			{
				var options = new RenderOptions { Look = look, Output = SvgOutput.Attributes, Animation = new AnimationOptions { Enabled = false } };
				string svg;
				string styled;
				try
				{
					svg = host.RenderSvg(document!, options);
					styled = host.RenderSvg(document!, options with { Output = SvgOutput.Stylesheet });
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
				if (words.Count(w => !texts.Contains(w)) is > 0 and var without && !MayLeaveOut(document!))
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

	/// <summary>Puts <c>Note n</c> above each statement that draws a part, and above each member of a class.</summary>
	private static void Annotate(MermaidDocument document, ref int notes)
	{
		document.DiagramAnnotations = [];
		if (document is ClassDocument classes)
		{
			Annotate(classes.Statements, ref notes);
			return;
		}

		foreach (var part in NestedNoteParts.Of(document))
		{
			part.Set([new("note", $"Note {++notes}")]);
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

			statement.Annotations = [new("note", $"Note {++notes}")];
			if (statement is ClassDefinition { Members: { Count: > 0 } members } definition)
			{
				definition.MemberAnnotations = [];
				for (var i = 0; i < members.Count; i++)
				{
					definition.MemberAnnotations.Add(new ClassMemberAnnotations(i, [new("note", $"Note {++notes}")]));
				}
			}
			else if (statement is ClassNamespace space)
			{
				Annotate(space.Statements, ref notes);
			}
		}
	}

	/// <summary>Whether a statement may draw nothing of its own, and name nothing that is drawn.</summary>
	private static bool MayLeaveOut(MermaidDocument document) => document is EventModelingDocument || (document is ClassDocument classes && MayLeaveOut(classes.Statements));

	/// <summary>Whether a statement names a class that no other statement may have added.</summary>
	private static bool MayLeaveOut(List<ClassStatement> statements) =>
		statements.Exists(s => s is ClassStyle or ClassCssClass or ClassInteraction or ClassMemberStatement { Member: null } || (s is ClassNamespace space && MayLeaveOut(space.Statements)));
}
