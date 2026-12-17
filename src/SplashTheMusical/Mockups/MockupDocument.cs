namespace SplashTheMusical.Mockups;

/// <summary>A parsed mockup: the element tree of <c>body</c>, the rules of <c>style</c>, the preset's name and the canvas.</summary>
internal sealed class MockupDocument : MermaidDocument
{
	public const string Type = "mockup";

	public const double DefaultCanvasWidth = 800;

	public override string DiagramType => Type;

	public List<MockupElement> Body { get; init; } = [];

	public List<MockupRule> Rules { get; init; } = [];

	/// <summary>The text of <c>style</c> as written, which <see cref="Rules"/> were read from.</summary>
	public string StyleText { get; set; } = "";

	public string Preset { get; set; } = MockupPresets.Default;

	public double CanvasWidth { get; set; } = DefaultCanvasWidth;

	public double? CanvasHeight { get; set; }
}

/// <summary>One element of the tree, with the place of its key in the source.</summary>
internal sealed class MockupElement
{
	public required string Tag { get; init; }

	public string? Id { get; set; }

	public List<string> Classes { get; init; } = [];

	public string? Text { get; set; }

	public List<MockupElement> Children { get; init; } = [];

	/// <summary>The declarations of the element's <c>style</c> attribute.</summary>
	public List<MockupDeclaration> Style { get; init; } = [];

	/// <summary>The text of the <c>style</c> attribute as written.</summary>
	public string? StyleText { get; set; }

	public int Line { get; init; }

	public int Column { get; init; }
}

/// <summary>One <c>property: value</c> of a rule or of a <c>style</c> attribute, as written, with its place in the source.</summary>
internal sealed record MockupDeclaration(string Property, string Value, int Line, int Column);

/// <summary>One rule of a stylesheet: its selectors and its declarations.</summary>
internal sealed class MockupRule
{
	public List<MockupSelector> Selectors { get; init; } = [];

	public List<MockupDeclaration> Declarations { get; init; } = [];
}

/// <summary>
/// Where a text that was a YAML scalar starts in the source, so a problem inside it has a line and a column. A block
/// scalar's lines each start at <see cref="Indent"/>.
/// </summary>
internal readonly record struct MockupTextPlace(int Line, int Column, int Indent)
{
	public (int Line, int Column) At(ReadOnlySpan<char> text, int offset)
	{
		var lines = 0;
		var lineStart = 0;
		for (var i = 0; i < offset && i < text.Length; i++)
		{
			if (text[i] == '\n')
			{
				lines++;
				lineStart = i + 1;
			}
		}

		return lines == 0 ? (Line, Column + offset) : (Line + lines, Indent + 1 + offset - lineStart);
	}
}
