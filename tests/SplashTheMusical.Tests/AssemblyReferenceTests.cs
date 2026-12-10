namespace SplashTheMusical.Tests;

public class AssemblyReferenceTests
{
	/// <summary>
	/// The core draws flowcharts with the dagre port, curves and markers of the layout project, and <c>Services</c>
	/// registers it through the DI abstractions.
	/// </summary>
	[Test]
	public void CoreReferencesOnlyTheRuntimeTheLayoutProjectAndTheDependencyInjectionAbstractions() =>
		ReferencedAssemblies("SplashTheMusical").Where(name => !(IsRuntimeAssembly(name) || name == "SplashTheMusical.Layout" || name == "Microsoft.Extensions.DependencyInjection.Abstractions")).Should().BeEmpty();

	[Test]
	public void LayoutReferencesOnlyTheRuntime() =>
		ReferencedAssemblies("SplashTheMusical.Layout").Where(name => !IsRuntimeAssembly(name)).Should().BeEmpty();

	/// <summary>Common is transpiled, so it references nothing a target would have to supply.</summary>
	[Test]
	public void CommonReferencesOnlyTheRuntime() =>
		ReferencedAssemblies("SplashTheMusical.Common").Where(name => !IsRuntimeAssembly(name)).Should().BeEmpty();

	[Test]
	public void CoreDoesNotReferenceRegularExpressions() =>
		ReferencedAssemblies("SplashTheMusical").Should().NotContain("System.Text.RegularExpressions");

	private static string[] ReferencedAssemblies(string assemblyName)
	{
		var assembly = System.Reflection.Assembly.Load(assemblyName);
		return [.. assembly.GetReferencedAssemblies().Select(reference => reference.Name ?? string.Empty)];
	}

	private static bool IsRuntimeAssembly(string name) =>
		name is "netstandard" or "mscorlib" || name.StartsWith("System.", StringComparison.Ordinal) || name == "System";
}
