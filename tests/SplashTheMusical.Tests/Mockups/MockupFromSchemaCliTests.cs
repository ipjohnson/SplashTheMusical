using SplashTheMusical.Conformance;
using SplashTheMusical.Tests.JsonSchema;
using SplashTheMusical.Tests.OpenApi;
using static SplashTheMusical.Tests.Cli.SharedStmCommandTests;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// <c>stm mockup --from-schema</c>: the form of a JSON Schema or of an OpenAPI body on stdout, each problem on stderr as
/// <c>--from-html</c> prints it, and the exit codes.
/// </summary>
public class MockupFromSchemaCliTests
{
	private const string Spec = "form-bodies.yaml";

	[VerifyTest]
	public void ABodyOfASpecIsWrittenAsTheMockupOfItsFormThatTheCheckPasses()
	{
		var (code, stdout, stderr) = Run(Spec, OpenApiCorpus.Source(Spec), "--focus", "/orders > POST > body");

		stderr.Should().BeEmpty();
		code.Should().Be(0);
		stdout.Should().StartWith("mockup\nbody:\n  - form:\n      - header:\n          - h2: New order\n");
		stdout.Should().Contain("- input: { value: ana@example.com, type: email }\n");
		stdout.Should().EndWith("canvas: { width: 480 }\n");
		var host = new MemoryHost { Files = { ["form.mockup"] = stdout } };
		Commands.StmCommand.Run(["mockup", "--check", "form.mockup"], host).Should().Be(0);
		host.Stdout.ToString().Should().BeEmpty();
	}

	[VerifyTest]
	public void ASpecWithoutAFocusExitsWith1AndListsTheBodiesItCouldDraw()
	{
		var (code, stdout, stderr) = Run(Spec, OpenApiCorpus.Source(Spec));

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		LineAssert.Equal(
			stderr.Split('\n'),
			"form-bodies.yaml: error Source: An OpenAPI spec holds many schemas, so its form needs a focus that names a body or a schema. The bodies with a form are:",
			"  '/orders/{id}/note > PUT > body'",
			"  '/orders/{id}/payment > POST > body'",
			"  '/orders > POST > body'",
			"");
	}

	[VerifyTest]
	[Row("/order > POST", "The focus '/order > POST' names no schema. Paths has no row '/order'.")]
	[Row("/orders > POST > body > Order > email", "The focus '/orders > POST > body > Order > email' names no schema. The row 'email' of Order opens no level.")]
	[Row("/orders > GET > parameters", "The focus '/orders > GET > parameters' names no body and no schema. It stops at parameters, which has no schema of its own.")]
	[Row("/orders/{id}/photo > PUT > body", "The focus '/orders/{id}/photo > PUT > body' names no body and no schema. It stops at body, which has no schema of its own.")]
	[Row("/events > POST > body", "The schema at '/events > POST > body' describes no value, so it has no form.")]
	[Row("/orders > POST", "The focus '/orders > POST' names no body and no schema. It stops at POST, which has no schema of its own. The bodies with a form are:\n  '/orders > POST > body'")]
	public void AFocusThatNamesNoSchemaExitsWith1AndSaysWhereItStops(string focus, string error)
	{
		var (code, stdout, stderr) = Run(Spec, OpenApiCorpus.Source(Spec), "--focus", focus);

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().Be($"form-bodies.yaml: error Source: {error}\n");
	}

	[VerifyTest]
	public void AJsonSchemaGivesTheFormOfItsRootOrOfTheSchemaItsFocusNames()
	{
		var source = JsonSchemaCorpus.Source("user.schema.json");

		var root = Run("user.schema.json", source, "--width", "360");
		var address = Run("user.schema.json", source, "--focus", "address");
		var place = Run("user.schema.json", source, "--focus", "$defs");

		(root.Code, root.Stderr).Should().Be((0, ""));
		root.Stdout.Should().Be(NotNull(Mockup.FromSchema(source, [], 360)));
		(address.Code, address.Stderr).Should().Be((0, ""));
		address.Stdout.Should().Contain("- h2: Address\n");
		(place.Code, place.Stdout, place.Stderr).Should().Be((1, "", "user.schema.json: error Source: The focus '$defs' names no schema. It stops at $defs, which has no schema of its own.\n"));
	}

	[VerifyTest]
	public void AWarningIsPrintedWithItsPlaceAndTheFormIsWrittenAllTheSame()
	{
		var (code, stdout, stderr) = Run("a.yaml", "properties:\n  a: { $ref: other.json }\n");

		code.Should().Be(0);
		stdout.Should().StartWith("mockup\n");
		stderr.Should().Be("a.yaml:2:14: warning Source: The $ref 'other.json' refers to 'other.json', which is not in this document, so it opens nothing.\n");
	}

	[VerifyTest]
	public void AnErrorOfTheSpecIsPrintedWithItsPlace()
	{
		var (code, stdout, stderr) = Run("a.yaml", "openapi: 2.0.0\npaths: {}\n", "--focus", "/a");

		(code, stdout).Should().Be((1, ""));
		stderr.Should().Be("a.yaml:1:10: error Source: STM reads OpenAPI 3.0 and 3.1, and this spec is openapi 2.0.0.\n");
	}

	[VerifyTest]
	public void TheSchemaIsReadFromStdin()
	{
		var host = new MemoryHost { Stdin = "type: string\n" };
		var refused = new MemoryHost { Stdin = "{}" };

		Commands.StmCommand.Run(["mockup", "--from-schema"], host).Should().Be(0);
		Commands.StmCommand.Run(["mockup", "--from-schema", "-"], refused).Should().Be(1);

		host.Stdout.ToString().Should().StartWith("mockup\n");
		refused.Stderr.ToString().Should().StartWith("<stdin>:1:1: error Source: The root of the schema describes no value");
	}

	[VerifyTest]
	public void ASchemaPastALimitIsTheErrorLimitExceeded()
	{
		var (code, stdout, stderr) = Run("big.json", new string('[', ResourceLimits.Default.MaxRecursionDepth + 2));

		(code, stdout).Should().Be((1, ""));
		stderr.Should().Contain("error LimitExceeded: Resource limit exceeded. MaxRecursionDepth");
	}

	[VerifyTest]
	[Row("--focus applies only to render and mockup --from-schema", "mockup --from-html a.html --focus b")]
	[Row("--focus applies only to render and mockup --from-schema", "mockup --check a.mockup --focus b")]
	[Row("--focus needs a value", "mockup --from-schema a.json --focus")]
	[Row("--focus is given twice", "mockup --from-schema a.json --focus b --focus c")]
	[Row("--width needs a number of pixels above 0 and at most 100000, not '0'", "mockup --from-schema a.json --width 0")]
	[Row("--width applies only to mockup --from-html and --from-schema", "mockup --check a.mockup --width 300")]
	[Row("--json applies only to mockup --check and --components", "mockup --from-schema a.json --json")]
	[Row("--preset does not apply to mockup --from-schema", "mockup --from-schema a.json --preset app=app.mockup")]
	[Row("mockup takes one of --reference, --check, --components, --from-html and --from-schema", "mockup --from-schema --from-html a")]
	[Row("mockup takes one input", "mockup --from-schema a.json b.json")]
	public void AMistakeInTheArgumentsExitsWith2(string error, string args)
	{
		var host = new MemoryHost();

		Commands.StmCommand.Run(args.Split(' '), host).Should().Be(2);

		host.Stdout.ToString().Should().BeEmpty();
		host.Stderr.ToString().Should().StartWith($"stm: {error}\n");
	}

	private static (int Code, string Stdout, string Stderr) Run(string name, string source, params string[] args)
	{
		var host = new MemoryHost { Files = { [name] = source } };
		var code = Commands.StmCommand.Run(["mockup", "--from-schema", name, .. args], host);
		return (code, host.Stdout.ToString(), host.Stderr.ToString());
	}
}
