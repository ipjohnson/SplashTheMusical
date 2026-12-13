using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <see cref="RrkLayered.Run"/>, the new engine whole from a <c>LayeredInput</c>, on every recorded call whose runs it
/// lays out without the recording: with new buffers it gives what the driver gives the call, and with one
/// <see cref="DagreScratch"/> that every call before it used it gives the same again, so the arrays and holders the
/// scratch keeps carry nothing from one call to the next.
/// </summary>
public sealed class RrkRunTests
{
	[VerifyTest]
	public void EveryCallLaysOutAlikeWithNewBuffersAndAReusedScratch()
	{
		var scratch = new DagreScratch();
		var problems = new List<string>();
		var calls = 0;
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (!call.NeedsNoRecording)
				continue;
			calls++;
			call.Drive(null, (_, _) => { });
			var driven = call.Export();
			var fresh = RrkLayered.Run(call.Input);
			var reused = RrkLayered.Run(call.Input, scratch);
			if (RrkImportTests.FirstDifference(fresh, driven) is { } freshDifference)
				problems.Add($"{name} layout {record.Number}, new buffers: {freshDifference}");
			if (RrkImportTests.FirstDifference(reused, fresh) is { } reusedDifference)
				problems.Add($"{name} layout {record.Number}, reused scratch: {reusedDifference}");
		}

		calls.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}
}
