namespace SplashTheMusical.Tests;

/// <summary>
/// SplashTheMusical.ReindeerRenderingKernel is published under ELK's licence and every other project of <c>src</c> under MIT, as
/// docs/layered-layout/elk-port.md says. The header marks the files of the first.
/// </summary>
public class LicenceHeaderTests
{
	private const string Header = "// SPDX-License-Identifier: EPL-2.0 OR GPL-3.0-or-later";

	private const string Kernel = "SplashTheMusical.ReindeerRenderingKernel";

	[VerifyTest]
	public void EverySourceOfReindeerRenderingKernelStartsWithElksLicence()
	{
		var sources = Sources(Path.Combine(Source(), Kernel));
		sources.Should().NotBeEmpty();

		var missing = sources.Where(path => File.ReadLines(path).FirstOrDefault() != Header).ToList();

		missing.Should().BeEmpty($"each file starts with the line {Header}:\n{string.Join('\n', missing)}");
	}

	[VerifyTest]
	public void NoSourceOfAnotherProjectCarriesElksLicence()
	{
		var projects = Directory.GetDirectories(Source()).Where(folder => Path.GetFileName(folder) != Kernel).ToList();
		projects.Should().NotBeEmpty();

		var carrying = projects.SelectMany(Sources).Where(path => File.ReadAllText(path).Contains(Header, StringComparison.Ordinal)).ToList();

		carrying.Should().BeEmpty($"only {Kernel} is under ELK's licence:\n{string.Join('\n', carrying)}");
	}

	private static List<string> Sources(string project) =>
	[
		.. Directory.EnumerateFiles(project, "*.cs", SearchOption.AllDirectories)
			.Where(path => !Path.GetRelativePath(project, path).Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"))
			.Order(StringComparer.Ordinal),
	];

	private static string Source()
	{
		for (var folder = AppContext.BaseDirectory; folder is not null; folder = Path.GetDirectoryName(folder))
		{
			if (File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
			{
				return Path.Combine(folder, "src");
			}
		}

		throw new InvalidOperationException("The tests run outside the repository.");
	}
}
