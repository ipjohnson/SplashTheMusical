namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddWardley(Dictionary<string, string> sources) =>
		sources.Add("wardley", "wardley-beta\ntitle Tea Shop\nanchor Business [0.95, 0.63]\ncomponent Tea [0.63, 0.81]\nBusiness -> Tea\n");
}
