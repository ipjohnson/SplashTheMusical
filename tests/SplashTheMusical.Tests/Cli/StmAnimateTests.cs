using System.Text.Json.Nodes;
using SplashTheMusical.Cli;
using SplashTheMusical.Tests.Animations;

namespace SplashTheMusical.Tests.Cli;

/// <summary><c>stm animate</c>: the expansion, the resolved model and the problems of an animation block.</summary>
public class StmAnimateTests
{
	private const string Broken = "---\nanimation:\n  steps:\n    - show: [API, Clinet]\n    - flow: e1\n      loop: true\n---\nflowchart LR\n  Client e1@--> API\n  API e2@--> DB\n";

	[VerifyTest]
	public void ExpandPrintsTheSourceWithTheTracksAndMarksItsBasicFormBecomes()
	{
		var path = Fixture("request-flow.mmd");

		var (code, stdout, stderr) = Run("", "animate", "--expand", path);

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be(Mermaid.Default.ExpandAnimation(File.ReadAllText(path)));
		stdout.Should().Contain("  marks:\n    - { at: 0.8s, label: Browser }\n    - { at: 1.6s, label: The browser posts the login form, from: Client, to: API }\n");
		stdout.Should().EndWith("flowchart LR\n  Client[Browser] e1@-->|POST /login| API[API gateway]\n  API e2@-->|check password| Auth[Auth service]\n  Auth e3@-->|SELECT user| DB[(Users DB)]\n  DB e4@-.->|user row| Auth\n  Auth e5@-.->|token| API\n  API e6@-.->|200 OK| Client\n");
	}

	[VerifyTest]
	public void ExpandPrintsWhatAutoBecame()
	{
		const string Source = "---\nanimation: auto\n---\nflowchart LR\n  A e1@--> B\n  A e2@--> C\n  C e3@--> D\n";

		var (code, stdout, stderr) = Run(Source, "animate", "--expand");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be(Mermaid.Default.ExpandAnimation(Source));
		stdout.Should().NotContain("auto");
		var targets = stdout.Split('\n').Where(l => l.TrimStart().StartsWith("- target:", StringComparison.Ordinal)).Select(l => l.Trim()).ToList();
		targets.Should().Equal(new[] { "- target: A", "- target: e1", "- target: B", "- target: e1", "- target: e2", "- target: C", "- target: e2", "- target: e3", "- target: D", "- target: e3" }, stdout);
		stdout.Should().Contain("travel:", stdout);
	}

	[VerifyTest]
	public void ExpandIsAPureFunctionOfTheSource()
	{
		foreach (var name in new[] { "request-flow.mmd", "request-sequence.mmd" })
		{
			var first = Run("", "animate", "--expand", Fixture(name));
			var second = Run(File.ReadAllText(Fixture(name)), "animate", "--expand");

			second.Should().Be(first);
		}
	}

	[VerifyTest]
	[Row("request-flow")]
	[Row("request-sequence")]
	public void ResolvePrintsTheStepsOfTheFixtures(string name)
	{
		var (code, stdout, stderr) = Run("", "animate", "--resolve", Fixture(name + ".mmd"));

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		var resolved = JsonNode.Parse(stdout)!;
		JsonNode.DeepEquals(resolved["steps"], JsonNode.Parse(File.ReadAllText(Fixture(name + ".steps.json")))).Should().BeTrue(stdout);
		var manifest = JsonNode.Parse(File.ReadAllText(Fixture(name + ".manifest.json")))!;
		foreach (var member in new[] { "duration", "loop", "hold", "intro" })
		{
			JsonNode.DeepEquals(resolved[member], manifest[member]).Should().BeTrue(member);
		}
	}

	[VerifyTest]
	public void ResolvePrintsEachTrackWithItsTimesAndElements()
	{
		const string Source = "---\nanimation:\n  preset: walk\n  reveal: false\n  tracks:\n    - target: class:hot\n      stroke: [{ at: 0s, value: red }, { at: 1s, value: inherit, ease: ease-in }]\n---\nflowchart LR\n  A e1@--> B:::hot\n  B --> C:::hot\n";

		var (code, stdout, _) = Run(Source, "animate", "--resolve");

		code.Should().Be(0);
		var tracks = JsonNode.Parse(stdout)!["tracks"]!.AsArray();
		tracks.Count.Should().Be(3);
		JsonNode.DeepEquals(tracks[0], JsonNode.Parse("""
			{ "id": null, "target": "e1", "elements": ["e1"], "property": "travel", "begin": 0, "end": 1,
			  "travel": { "begin": 0, "dur": 1, "ease": [0, 0, 1, 1], "dot": { "r": 4, "fill": null },
			              "highlight": { "width": 4, "opacity": 0.6, "until": 1 },
			              "token": null, "becomes": null, "ends": "arrives", "stream": null, "link": null } }
			""")).Should().BeTrue(stdout);
		JsonNode.DeepEquals(tracks[2], JsonNode.Parse("""
			{ "id": null, "target": "class:hot", "elements": ["B", "C"], "property": "stroke", "begin": 0, "end": 1,
			  "keys": [ { "t": 0, "v": "#ff0000" }, { "t": 1, "v": "inherit", "ease": [0.42, 0, 1, 1] } ] }
			""")).Should().BeTrue(stdout);
	}

	[VerifyTest]
	public void ResolvePrintsTheElementsAReplyRunsBackwards()
	{
		var (code, stdout, _) = Run("---\nanimation:\n  steps:\n    - travel: B -> A\n---\nflowchart LR\n  A e1@--> B\n", "animate", "--resolve");

		code.Should().Be(0);
		var track = JsonNode.Parse(stdout)!["tracks"]![0]!;
		track["target"]!.GetValue<string>().Should().Be("B-->A");
		JsonNode.DeepEquals(track["reversed"], JsonNode.Parse("[\"e1\"]")).Should().BeTrue(stdout);
	}

	[VerifyTest]
	public void ResolvePrintsEachEndingWithItsStepsAndTracks()
	{
		var (code, stdout, stderr) = Run(AnimationModelTests.Source(AnimationEndingTests.Block, AnimationEndingTests.Body), "animate", "--resolve");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		var resolved = JsonNode.Parse(stdout)!;
		var endings = resolved["endings"]!.AsArray();
		endings.Select(e => $"{e!["name"]} {e["as"]} {e["begin"]} {e["duration"]} {e!["steps"]!.AsArray().Count}").Should().Equal(["Happy path ok 1 3 3", "API 1 times out fail 1 3 3"]);
		JsonNode.DeepEquals(endings[0]!["steps"], resolved["steps"]).Should().BeTrue(stdout);
		JsonNode.DeepEquals(endings[0]!["tracks"], resolved["tracks"]).Should().BeTrue(stdout);
		endings[1]!["tracks"]!.AsArray().Select(t => t!["property"]!.GetValue<string>()).Should().Contain("role").And.Contain("badge");
		JsonNode.Parse(Run("---\nanimation: walk\n---\nflowchart LR\n  A --> B\n", "animate", "--resolve").Stdout)!["endings"].Should().BeNull();
	}

	[VerifyTest]
	public void ResolvePrintsWhatATravelCarries()
	{
		var (code, stdout, _) = Run("---\nanimation:\n  steps:\n    - travel: { route: A -> B, token: order, becomes: rejected, as: fail, ends: stall }\n---\nflowchart LR\n  A e1@--> B\n", "animate", "--resolve");

		code.Should().Be(0);
		var travel = JsonNode.Parse(stdout)!["tracks"]![0]!["travel"]!;
		JsonNode.DeepEquals(travel["token"], JsonNode.Parse("""{ "text": "order", "as": null }""")).Should().BeTrue(stdout);
		JsonNode.DeepEquals(travel["becomes"], JsonNode.Parse("""{ "text": "rejected", "as": "fail" }""")).Should().BeTrue(stdout);
		travel["ends"]!.GetValue<string>().Should().Be("stall");
	}

	[VerifyTest]
	public void ResolveFailsWithoutAnAnimationBlock()
	{
		Run("flowchart LR\n  A --> B", "animate", "--resolve").Should().Be((1, "", "stm: <stdin> has no animation block\n"));
	}

	[VerifyTest]
	public void CheckPrintsEachProblemAsACompilerDoesAndFailsOnAnError()
	{
		var folder = Directory.CreateTempSubdirectory("stm-cli-").FullName;
		try
		{
			var path = Path.Combine(folder, "flow.mmd");
			File.WriteAllText(path, Broken);

			var (code, stdout, stderr) = Run("", "animate", "--check", path);

			code.Should().Be(1);
			stderr.Should().BeEmpty();
			stdout.Should().Be(
				$"{path}:4:19: error STM-A001: 'Clinet' names no node, subgraph or edge of the flowchart: write an id or a label the source gives, class:<name>, nodes, edges or a route such as A -> B. Its nodes are Client, API and DB (did you mean 'Client'?)\n"
				+ $"{path}:6:7: error STM-A005: 'loop' is not a key of a step: write show, hide, highlight, travel, flow, mark, badge, count, fill, clear, focus, callout, group, because, hang, fail, cut, restore, cascade, retry, scale, recover, ghost, ping, stream, draw, erase, run, try, play, note, sweep, move, expand, set, trace, label and duration\n");
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	[VerifyTest]
	public void CheckSucceedsOnWarningsAndOnABlockWithoutProblems()
	{
		Run(File.ReadAllText(Fixture("request-flow.mmd")), "animate", "--check").Should().Be((0, "", ""));
		Run("flowchart LR\n  A --> B", "animate", "--check").Should().Be((0, "", ""));

		var (code, stdout, _) = Run("---\nanimation:\n  path: [A, B]\n  tracks:\n    - target: A\n      opacity: [{ at: 0s, value: 0 }]\n---\nflowchart LR\n  A --> B", "animate", "--check");
		code.Should().Be(0);
		stdout.Should().StartWith("<stdin>:3:3: warning STM-A006: 'path' applies only to a preset");
	}

	[VerifyTest]
	public void CheckPrintsAPresetWithNothingToPlayAndResolveHasNoStep()
	{
		const string Pie = "---\nanimation: flow\n---\npie title Pets\n  \"Dogs\" : 386\n  \"Cats\" : 85\n";
		const string Problem = "<stdin>:2:12: warning STM-A006: flow has nothing to play on this pie chart, which has no links: write build, tour or point\n";

		Run(Pie, "animate", "--check").Should().Be((0, Problem, ""));

		var (code, stdout, stderr) = Run(Pie, "animate", "--resolve");
		code.Should().Be(0);
		stderr.Should().Be(Problem);
		var resolved = JsonNode.Parse(stdout)!;
		resolved["steps"]!.AsArray().Count.Should().Be(0);
		resolved["tracks"]!.AsArray().Count.Should().Be(0);
	}

	[VerifyTest]
	public void CheckPrintsThatPointOnAFlowchartNeedsATarget()
	{
		var (code, stdout, stderr) = Run("---\nanimation: point\n---\nflowchart LR\n  A --> B", "animate", "--check");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		stdout.Should().Be("<stdin>:2:12: warning STM-A006: the flowchart has nothing for the preset 'point' to pick, so it animates nothing: name a target with only, such as only: [API], or a route with path, such as path: Client -> API\n");
	}

	[VerifyTest]
	public void CheckWithJsonPrintsTheFieldsOfEachProblem()
	{
		var (code, stdout, _) = Run(Broken, "animate", "--check", "--json");

		code.Should().Be(1);
		var problems = JsonNode.Parse(stdout)!.AsArray();
		problems.Count.Should().Be(2);
		JsonNode.DeepEquals(problems[0], JsonNode.Parse("""
			{ "code": "UnknownTarget", "codeName": "STM-A001", "severity": "error",
			  "message": "'Clinet' names no node, subgraph or edge of the flowchart: write an id or a label the source gives, class:<name>, nodes, edges or a route such as A -> B. Its nodes are Client, API and DB",
			  "line": 4, "column": 19, "length": 6, "path": "steps[0].show[1]", "suggestion": "Client" }
			""")).Should().BeTrue(stdout);
	}

	[VerifyTest]
	public void ExpandAndResolvePrintTheProblemsToStderr()
	{
		var expand = Run(Broken, "animate", "--expand");
		expand.Code.Should().Be(0);
		expand.Stderr.Should().StartWith("<stdin>:4:19: error STM-A001: ");

		var resolve = Run(Broken, "animate", "--resolve");
		resolve.Code.Should().Be(0);
		resolve.Stderr.Should().Be(expand.Stderr);
	}

	[VerifyTest]
	public void ASourceThatDoesNotParseFails()
	{
		var (code, stdout, stderr) = Run("notADiagram", "animate", "--check");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void AMockupFileAndStandardInputAreReadAsAMockup()
	{
		const string Source = "---\nanimation: walk\n---\nmockup\nbody:\n  - label: Display name\n  - input: { value: Alex Morgan }\n  - button.primary: Save changes\n";
		var path = Path.Combine(Path.GetTempPath(), $"stm-animate-{Guid.NewGuid():N}.mockup");
		File.WriteAllText(path, Source);
		try
		{
			Run("", "animate", "--check", path).Should().Be((0, "", ""));

			var (code, stdout, stderr) = Run("", "animate", "--resolve", path);
			code.Should().Be(0, stderr);
			var labels = JsonNode.Parse(stdout)!["steps"]!.AsArray().Select(s => (string?)s!["label"]).ToList();
			labels.Should().Equal(new[] { "Type Alex Morgan in Display name", "Press Save changes" }, stdout);

			Run("", "animate", "--expand", path).Code.Should().Be(0);
			Run(Source, "animate", "--check").Should().Be((0, "", ""));
		}
		finally
		{
			File.Delete(path);
		}
	}

	private static string Fixture(string name) => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Animation", name);

	private static (int Code, string Stdout, string Stderr) Run(string stdin, params string[] args)
	{
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();
		var code = StmCommand.Run(args, () => new StringReader(stdin), stdout, stderr);
		return (code, stdout.ToString(), stderr.ToString());
	}
}
