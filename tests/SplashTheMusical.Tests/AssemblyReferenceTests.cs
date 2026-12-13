namespace SplashTheMusical.Tests;

public class AssemblyReferenceTests
{
	/// <summary>
	/// The core draws flowcharts with the dagre port, curves and markers of the layout project and the layered engine of
	/// SplashTheMusical.ReindeerRenderingKernel, and <c>Services</c> registers it through the DI abstractions.
	/// </summary>
	[VerifyTest]
	public void CoreReferencesOnlyTheRuntimeTheLayoutProjectsAndTheDependencyInjectionAbstractions() =>
		ReferencedAssemblies("SplashTheMusical").Where(name => !(IsRuntimeAssembly(name) || name is "SplashTheMusical.Layout" or "SplashTheMusical.ReindeerRenderingKernel" or "Microsoft.Extensions.DependencyInjection.Abstractions")).Should().BeEmpty();

	[VerifyTest]
	public void LayoutReferencesOnlyTheRuntime() =>
		ReferencedAssemblies("SplashTheMusical.Layout").Where(name => !IsRuntimeAssembly(name)).Should().BeEmpty();

	/// <summary>Common is transpiled, so it references nothing a target would have to supply.</summary>
	[VerifyTest]
	public void CommonReferencesOnlyTheRuntime() =>
		ReferencedAssemblies("SplashTheMusical.Common").Where(name => !IsRuntimeAssembly(name)).Should().BeEmpty();

	/// <summary>
	/// The engine ranks with the dagre port of the layout project, sorts and draws with Common's helpers, and does not
	/// reference the core.
	/// </summary>
	[VerifyTest]
	public void ReindeerRenderingKernelReferencesOnlyTheRuntimeTheLayoutProjectAndCommon() =>
		ReferencedAssemblies("SplashTheMusical.ReindeerRenderingKernel")
			.Where(name => !(IsRuntimeAssembly(name) || name is "SplashTheMusical.Layout" or "SplashTheMusical.Common")).Should().BeEmpty();

	[VerifyTest]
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
