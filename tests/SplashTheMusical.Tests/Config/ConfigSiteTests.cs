using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests.Config;

public class ConfigSiteTests
{
	[VerifyTest]
	public void SitesWithEqualRoleColoursAreTheSame()
	{
		Site(Roles()).SameAs(Site(Roles())).Should().BeTrue();
		Site(null).SameAs(Site(null)).Should().BeTrue();
	}

	[VerifyTest]
	public void SitesThatDifferInOneRoleColourAreNotTheSame()
	{
		var site = Site(Roles());

		site.SameAs(Site(Roles(ok: "#000000"))).Should().BeFalse("ok");
		site.SameAs(Site(Roles(fail: "#000000"))).Should().BeFalse("fail");
		site.SameAs(Site(Roles(warn: "#000000"))).Should().BeFalse("warn");
		site.SameAs(Site(Roles(info: "#000000"))).Should().BeFalse("info");
		site.SameAs(Site(null)).Should().BeFalse("without roles");
		Site(null).SameAs(site).Should().BeFalse("with roles");
	}

	private static RoleColors Roles(string ok = "#59a14f", string fail = "#e15759", string warn = "#f28e2b", string info = "#4e79a7") =>
		new(ok, fail, warn, info);

	private static ConfigSite Site(RoleColors? roles) => new(null, MermaidThemes.Default, lookRoles: roles);
}
