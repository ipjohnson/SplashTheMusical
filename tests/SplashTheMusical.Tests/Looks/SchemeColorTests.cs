using InauguralSwim;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Looks;

public class SchemeColorTests
{
	[VerifyTest]
	public void LuminanceIsWcagsOfEachChannel()
	{
		for (var channel = 0; channel <= 255; channel++)
		{
			var c = channel / 255.0;
			var linear = c <= 0.04045 ? c / 12.92 : JsMath.Pow((c + 0.055) / 1.055, 2.4);
			var value = (byte)channel;

			new SchemeColor(value, 0, 0).Luminance.Should().Be(0.2126 * linear);
			new SchemeColor(0, value, 0).Luminance.Should().Be(0.7152 * linear);
			new SchemeColor(0, 0, value).Luminance.Should().Be(0.0722 * linear);
		}
	}
}
