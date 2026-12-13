namespace SplashTheMusical.Conformance;

public class HarnessTests
{
	[VerifyTest]
	public void LoadsTheCore() =>
		System.Reflection.Assembly.Load("SplashTheMusical").GetName().Name.Should().Be("SplashTheMusical");
}
