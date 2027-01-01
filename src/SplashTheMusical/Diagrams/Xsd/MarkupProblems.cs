using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Xsd;

/// <summary>The problems that the readers of one XML source find, which a host gets in the order of the source.</summary>
internal sealed class MarkupProblems
{
	private readonly List<MermaidDiagnostic> _problems = [];

	/// <summary>Whether one of them is an error, which leaves nothing to draw.</summary>
	public bool HasError { get; private set; }

	public void Error(string message, YamlSpan place)
	{
		HasError = true;
		_problems.Add(new MermaidDiagnostic(DiagnosticSeverity.Error, message, place.Line, place.Column) { Length = place.Length });
	}

	public void Warn(string message, YamlSpan place) =>
		_problems.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, message, place.Line, place.Column) { Length = place.Length });

	public void AddTo(DiagramParseContext context)
	{
		_problems.Sort(InSourceOrder);
		foreach (var problem in _problems)
		{
			context.Add(problem);
		}
	}

	private static int InSourceOrder(MermaidDiagnostic a, MermaidDiagnostic b)
	{
		var order = a.Line.CompareTo(b.Line);
		order = order != 0 ? order : a.Column.CompareTo(b.Column);
		return order != 0 ? order : string.CompareOrdinal(a.Message, b.Message);
	}
}
