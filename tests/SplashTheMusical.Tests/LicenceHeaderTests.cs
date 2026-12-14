namespace SplashTheMusical.Tests;

/// <summary>Every project of <c>src</c> is published under MIT, so no source carries ELK's licence.</summary>
public class LicenceHeaderTests
{
	private const string Header = "SPDX-License-Identifier: EPL-2.0";

	[VerifyTest]
	public void NoSourceCarriesElksLicence()
	{
		var projects = Directory.GetDirectories(Source()).ToList();
		projects.Should().NotBeEmpty();

		var carrying = projects.SelectMany(Sources).Where(path => File.ReadAllText(path).Contains(Header, StringComparison.Ordinal)).ToList();

		carrying.Should().BeEmpty($"no project of src is under ELK's licence:\n{string.Join('\n', carrying)}");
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
