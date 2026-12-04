using CsCheck;
using SplashTheMusical.Diagrams.Wardley;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random Wardley maps in the form <see cref="WardleyParser"/> gives them: a title, the accessibility statements, a
/// size, stages with boundaries and second names, anchors, components with label offsets, strategies and inertia,
/// pipelines under them, links with every port and arrow, <c>evolve</c> statements, notes, annotations, the annotations
/// position, accelerators and deaccelerators. Names are words the writer leaves bare, such as <c>Cup of Tea</c> and
/// <c>byte pair encoding (BPE)</c>, words a terminal before <c>NAME_WITH_SPACES</c> would take, such as
/// <c>notebook</c> and <c>builder</c>, and <see cref="GenText.Line"/> text, which the writer quotes.
/// </summary>
/// <remarks>
/// Positions are shares of 0 to 1 and percentages of up to 100, which <c>toPercent</c> accepts. A pipeline's parent
/// is an anchor's or a component's name, because <c>populateDb</c> refuses another. An <c>evolve</c> of a name that is
/// no node's id may have a target over 100, which <c>populateDb</c> does not read. Link and arrow labels are one line,
/// and an arrow label has no <c>'</c>.
/// </remarks>
public static class WardleyGenerator
{
	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string> Name = Gen.Frequency(
		(6, Gen.OneOf(
			Gen.Const("Tea"),
			Gen.Const("Cup of Tea"),
			Gen.Const("Kettle"),
			Gen.Const("real-time processing"),
			Gen.Const("foo--bar"),
			Gen.Const("foo-"),
			Gen.Const("byte pair encoding (BPE)"),
			Gen.Const("R&D"),
			Gen.Const("Power"),
			Gen.Const("Hot Water"))),
		(2, Gen.OneOf(
			Gen.Const("notebook"),
			Gen.Const("builder"),
			Gen.Const("market research"),
			Gen.Const("labels"),
			Gen.Const("title case"),
			Gen.Const("titles"),
			Gen.Const("accTitle x"),
			Gen.Const("_x"),
			Gen.Const("3D printing"),
			Gen.Const("a -> b"))),
		(2, GenText.Line));

	/// <summary>Shares of 0 to 1 in hundredths, any double of 0 to 1, and percentages of up to 100.</summary>
	private static readonly Gen<double> Share = Gen.Frequency(
		(6, Gen.Int[0, 100].Select(i => i / 100.0)),
		(1, Gen.Double[0, 1]),
		(1, Gen.Int[11, 1000].Select(i => i / 10.0)));

	private static readonly Gen<WardleyOffset?> Offset = Gen.Frequency(
		(3, Gen.Const((WardleyOffset?)null)),
		(2, Gen.Select(Whole, Whole, (x, y) => (WardleyOffset?)new WardleyOffset(x, y))));

	private static readonly Gen<WardleyFlow?> Port = Gen.Frequency(
		(4, Gen.Const((WardleyFlow?)null)),
		(1, Gen.Enum<WardleyFlow>().Select(f => (WardleyFlow?)f)));

	private static readonly Gen<WardleyStage> Stage = Gen.Select(
		Name,
		Gen.Frequency((2, Gen.Const((double?)null)), (1, Share.Select(s => (double?)s))),
		Gen.Frequency((2, Gen.Const((string?)null)), (1, Name.Select(n => (string?)n))),
		(name, boundary, second) => new WardleyStage(name) { Boundary = boundary, SecondName = second });

	public static Gen<WardleyDocument> Document { get; } =
		Gen.Select(Header, Nodes, Marks).SelectMany(parts =>
		{
			var (header, (anchors, components), marks) = parts;
			var names = anchors.Select(a => a.Name).Concat(components.Select(c => c.Name)).ToArray();
			return Gen.Select(Pipelines(names), Links(names), Evolves(names), (pipelines, links, evolves) =>
			{
				var document = header;
				document.Anchors.AddRange(anchors);
				document.Components.AddRange(components);
				document.Pipelines.AddRange(pipelines);
				document.Links.AddRange(links);
				document.Evolves.AddRange(evolves);
				document.Notes.AddRange(marks.Notes);
				document.AnnotationsBox = marks.Box;
				document.Annotations.AddRange(marks.Annotations);
				document.Accelerators.AddRange(marks.Accelerators);
				document.Deaccelerators.AddRange(marks.Deaccelerators);
				return document;
			});
		});

	/// <summary>A whole number of -80 to 80, and -0 one time in twenty.</summary>
	private static Gen<double> Whole => Gen.Frequency((19, Gen.Int[-80, 80].Select(i => (double)i)), (1, Gen.Const(-0.0)));

	private static Gen<WardleyDocument> Header =>
		Gen.Select(
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Gen.Frequency((2, Gen.Const((WardleySize?)null)), (1, Gen.Select(Gen.Int[100, 2000], Gen.Int[100, 2000], (w, h) => (WardleySize?)new WardleySize(w, h)))),
			Gen.Frequency((1, Gen.Const(new List<WardleyStage>())), (1, Stage.List[2, 5])),
			(title, accTitle, accDescr, size, stages) => new WardleyDocument
			{
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = accDescr,
				Size = size,
				Stages = stages,
			});

	private static Gen<(List<WardleyAnchor> Anchors, List<WardleyComponent> Components)> Nodes =>
		Gen.Select(
			Gen.Select(Name, Share, Share, (name, visibility, evolution) => new WardleyAnchor(name, visibility, evolution)).List[0, 3],
			Gen.Select(
				Gen.Select(Name, Share, Share, (name, visibility, evolution) => (name, visibility, evolution)),
				Offset,
				Gen.Frequency((2, Gen.Const((WardleyStrategy?)null)), (1, Gen.Enum<WardleyStrategy>().Select(s => (WardleyStrategy?)s))),
				Gen.Bool,
				(at, label, strategy, inertia) => new WardleyComponent(at.name, at.visibility, at.evolution) { Label = label, Strategy = strategy, Inertia = inertia }).List[0, 6],
			(anchors, components) => (anchors, components));

	private static Gen<List<WardleyPipeline>> Pipelines(string[] names) =>
		names.Length == 0
			? Gen.Const(new List<WardleyPipeline>())
			: Gen.Select(
				Pick(names),
				Gen.Select(Name, Share.Where(s => s <= 1), Offset, (name, evolution, label) => new WardleyPipelineComponent(name, evolution) { Label = label }).List[1, 3],
				(parent, components) => new WardleyPipeline(parent) { Components = components }).List[0, 2];

	private static Gen<List<WardleyLink>> Links(string[] names)
	{
		var end = names.Length == 0 ? Name : Gen.Frequency((4, Pick(names)), (1, Name));
		var arrow = Gen.Frequency(
			(1, Gen.Const<(WardleyArrow?, string?, WardleyFlow?)>((null, null, null))),
			(4, Pick([WardleyArrow.Plain, WardleyArrow.Solid, WardleyArrow.Dashed, WardleyArrow.Head]).Select(a => ((WardleyArrow?)a, (string?)null, (WardleyFlow?)null))),
			(2, Gen.Select(
				Gen.Frequency((1, Gen.Const("")), (3, Line.Select(t => GenText.Without(t, "'")))),
				Gen.Enum<WardleyFlow>(),
				(label, flow) => ((WardleyArrow?)WardleyArrow.Flow, (string?)label, (WardleyFlow?)flow))));
		var label = Gen.Frequency((2, Gen.Const((string?)null)), (1, Gen.Const((string?)"")), (2, Line.Select(l => (string?)l)));
		return Gen.Select(end, Port, arrow, end, Port, label, (from, fromPort, a, to, toPort, text) =>
			new WardleyLink(from, to)
			{
				FromPort = fromPort,
				Arrow = a.Item1,
				ArrowLabel = a.Item2,
				ArrowFlow = a.Item3,
				ToPort = toPort,
				Label = text,
			}).List[0, 6];
	}

	private static Gen<List<WardleyEvolve>> Evolves(string[] names) =>
		Gen.Frequency(
			(4, (names.Length == 0 ? Name : Pick(names)).Select(Share, (name, target) => new WardleyEvolve(name, target))),
			(1, Gen.Int[101, 500].Select(target => new WardleyEvolve("Ghost", target + 0.5)))).List[0, 3];

	private static Gen<T> Pick<T>(T[] values) => Gen.Int[0, values.Length - 1].Select(i => values[i]);

	private static Gen<(List<WardleyNote> Notes, WardleyPosition? Box, List<WardleyAnnotation> Annotations, List<WardleyAccelerator> Accelerators, List<WardleyAccelerator> Deaccelerators)> Marks =>
		Gen.Select(
			Gen.Select(GenText.Line, Share, Share, (text, visibility, evolution) => new WardleyNote(text, visibility, evolution)).List[0, 3],
			Gen.Frequency((2, Gen.Const((WardleyPosition?)null)), (1, Gen.Select(Share, Share, (v, e) => (WardleyPosition?)new WardleyPosition(v, e)))),
			Gen.Select(Gen.Int[0, 20], Gen.Select(Share, Share), GenText.Line, (number, at, text) => new WardleyAnnotation(number, at.Item1, at.Item2, text)).List[0, 3],
			Gen.Select(Name, Share, Share, (name, visibility, evolution) => new WardleyAccelerator(name, visibility, evolution)).List[0, 2],
			Gen.Select(Name, Share, Share, (name, visibility, evolution) => new WardleyAccelerator(name, visibility, evolution)).List[0, 2],
			(notes, box, annotations, accelerators, deaccelerators) => (notes, box, annotations, accelerators, deaccelerators));
}
