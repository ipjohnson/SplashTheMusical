namespace SplashTheMusical.Tests;

public class AssemblyReferenceTests
{
	/// <summary>
	/// The core draws flowcharts with the dagre port, curves and markers of the layout project, and <c>Services</c>
	/// registers it through the DI abstractions.
	/// </summary>
	[VerifyTest]
	public void CoreReferencesOnlyTheRuntimeTheLayoutProjectsAndTheDependencyInjectionAbstractions() =>
		ReferencedAssemblies("SplashTheMusical").Where(name => !(IsRuntimeAssembly(name) || name is "SplashTheMusical.Layout" or "Microsoft.Extensions.DependencyInjection.Abstractions")).Should().BeEmpty();

	[VerifyTest]
	public void LayoutReferencesOnlyTheRuntime() =>
		ReferencedAssemblies("SplashTheMusical.Layout").Where(name => !IsRuntimeAssembly(name)).Should().BeEmpty();

	/// <summary>The viewer kernel reads a render's animation from the core, and InauguralSwim writes both.</summary>
	[VerifyTest]
	public void ViewerReferencesOnlyTheRuntimeAndTheCore() =>
		ReferencedAssemblies("SplashTheMusical.Viewer").Where(name => !(IsRuntimeAssembly(name) || name == "SplashTheMusical")).Should().BeEmpty();

	[VerifyTest]
	public void ViewerDoesNotReferenceRegularExpressions() =>
		ReferencedAssemblies("SplashTheMusical.Viewer").Should().NotContain("System.Text.RegularExpressions");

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
