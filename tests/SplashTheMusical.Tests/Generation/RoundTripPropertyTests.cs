using CsCheck;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Section 7's property tests: for random documents of every generator in <see cref="DocumentGenerators"/>, writing the
/// document and parsing the result gives an equal document. CsCheck shrinks a failure to a small document and prints
/// its written text, which goes into the type's corpus folder as a hand-written case.
/// </summary>
public class RoundTripPropertyTests
{
	/// <summary>The documents each generator checks in the default test run. <c>CsCheck_Iter</c> in the environment sets another count.</summary>
	public const int Iterations = 10_000;

	[VerifyTest]
	[RowSource(nameof(DocumentGenerators.Names), MemberType = typeof(DocumentGenerators))]
	public void RandomDocumentsRoundTrip(string generator) =>
		DocumentGenerators.Named(generator).Documents.Sample(
			document => AssertRoundTrips(document),
			iter: Environment.GetEnvironmentVariable("CsCheck_Iter") is null ? Iterations : -1,
			print: Print);

	[VerifyTest]
	public void EveryCoreModuleAndSchemaModuleHasAGenerator()
	{
		var types = new HashSet<string>(StringComparer.Ordinal);
		foreach (var generator in DocumentGenerators.All)
		{
			generator.Documents.Sample(d => { lock (types) { _ = types.Add(d.DiagramType); } }, iter: 1_000, threads: 1);
		}

		Mermaid.CoreModules.Concat(SchemaModules.All).Select(m => m.DiagramType).Except(types).Should().BeEmpty("every diagram type with a writer has a generator in DocumentGenerators");
	}

	/// <summary><see cref="ResourceLimits.Default"/> without the deadline, because the tests check text and a slow runner must not fail them.</summary>
	public static readonly ParseOptions WithoutDeadline = new() { Limits = ResourceLimits.Default with { RenderDeadline = null } };

	/// <summary>The instance that writes and reads the documents: <see cref="Mermaid.Default"/>'s types and those of <see cref="SchemaModules"/>.</summary>
	public static Mermaid Mermaid { get; } = new(modules: SchemaModules.All);

	public static void AssertRoundTrips(MermaidDocument document)
	{
		var written = Mermaid.Write(document);
		if (!Mermaid.TryParse(written, out var again, out var diagnostics, WithoutDeadline))
		{
			Fail($"The written text did not parse: {string.Join("; ", diagnostics)}");
		}

		DocumentDump.FirstDifference(DocumentDump.Lines(document), DocumentDump.Lines(again!))
			.Should().BeNull("the written text reads back as the same document");
	}

	/// <summary>The written text, or why it could not be written.</summary>
	public static string Print(MermaidDocument document)
	{
		try
		{
			return "\n" + Mermaid.Write(document);
		}
		catch (ArgumentException exception)
		{
			return "(not written: " + exception.Message + ")";
		}
	}
}
