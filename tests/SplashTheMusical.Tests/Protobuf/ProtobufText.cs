using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Protobuf;

namespace SplashTheMusical.Tests.Protobuf;

/// <summary>Reads a source with <see cref="ProtobufReader"/>, and writes each declaration it gives as a line.</summary>
internal static class ProtobufText
{
	public static string Corpus(string name) =>
		"protobuf\n" + File.ReadAllText(Path.Combine(Repository.Resolve("corpus/protobuf"), name)).ReplaceLineEndings("\n");

	public static ProtobufDocument? Read(string source, out string[] problems, ResourceLimits? limits = null, CancellationToken cancellation = default)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var context = new DiagramParseContext(ProtobufDocument.Type, 0, limits ?? ResourceLimits.Default with { RenderDeadline = null }, diagnostics, cancellation);
		var document = ProtobufReader.Read(source, context);
		problems = [.. diagnostics.Select(d => d.ToString())];
		return document;
	}

	/// <summary>The file of <paramref name="source"/>, which reads with the problems <paramref name="warnings"/> alone.</summary>
	public static ProtobufFile FileOf(string source, params string[] warnings)
	{
		var document = Read(source, out var problems);
		problems.Should().Equal(warnings);
		return NotNull(document).File;
	}

	/// <summary>Each declaration with its place, and its description after a dash.</summary>
	public static List<string> Describe(ProtobufFile file)
	{
		var lines = new List<string>();
		void Add(int depth, ProtobufDeclaration declaration, string text)
		{
			var description = declaration.Description is { } words ? " - " + words.Replace("\n", "|", StringComparison.Ordinal) : "";
			lines.Add($"{new string(' ', depth * 2)}{declaration.Line}:{declaration.Column} {text}{description}");
		}

		void Options(int depth, List<ProtobufOption> options)
		{
			foreach (var option in options)
			{
				Add(depth, option, $"option {option.Name} = {option.Value}");
			}
		}

		void Ranges(int depth, List<ProtobufRanges> ranges)
		{
			foreach (var line in ranges)
			{
				var parts = line.Ranges.Select(r => r.Last == r.First ? $"{r.First}" : $"{r.First}..{r.Last?.ToString() ?? "max"}").Concat(line.Names);
				Add(depth, line, $"{line.Name} {string.Join(' ', parts)}");
				Options(depth + 1, line.Options);
			}
		}

		void Fields(int depth, List<ProtobufField> fields)
		{
			foreach (var field in fields)
			{
				var label = field.Label == ProtobufLabel.None ? "" : field.Label.ToString().ToLowerInvariant() + " ";
				var type = field.MapKey is { } key ? $"map<{key.Name}, {field.Type.Name}>" : field.Type.Name;
				var oneof = field.Oneof is { } within ? $" in {within.Name}" : "";
				Add(depth, field, $"{label}{type} {field.Name} = {field.Number}{oneof}{(field.Group is null ? "" : " group")}");
				Options(depth + 1, field.Options);
			}
		}

		void Scope(int depth, ProtobufScope scope)
		{
			Options(depth, scope.Options);
			foreach (var message in scope.Messages)
			{
				Add(depth, message, $"{message.Visibility} message {message.Name}".TrimStart());
				foreach (var oneof in message.Oneofs)
				{
					Add(depth + 1, oneof, $"oneof {oneof.Name}");
					Options(depth + 2, oneof.Options);
				}

				Fields(depth + 1, message.Fields);
				Ranges(depth + 1, message.Reserved);
				Ranges(depth + 1, message.Extensions);
				Scope(depth + 1, message);
			}

			foreach (var type in scope.Enums)
			{
				Add(depth, type, $"{type.Visibility} enum {type.Name}".TrimStart());
				Options(depth + 1, type.Options);
				foreach (var value in type.Values)
				{
					Add(depth + 1, value, $"{value.Name} = {value.Number}");
					Options(depth + 2, value.Options);
				}

				Ranges(depth + 1, type.Reserved);
			}

			foreach (var extend in scope.Extends)
			{
				Add(depth, extend, $"extend {extend.Name}");
				Fields(depth + 1, extend.Fields);
			}
		}

		lines.Add(file.Syntax.ToString());
		if (file.SyntaxLine is { } syntax)
		{
			Add(0, syntax, syntax.Name);
		}

		if (file.Package is { } package)
		{
			Add(0, package, $"package {package.Name}");
		}

		foreach (var import in file.Imports)
		{
			Add(0, import, $"import {(import.Modifier is { } word ? word + " " : "")}{import.Name}");
		}

		foreach (var service in file.Services)
		{
			Add(0, service, $"service {service.Name}");
			Options(1, service.Options);
			foreach (var rpc in service.Rpcs)
			{
				Add(1, rpc, $"rpc {rpc.Name}({(rpc.StreamsRequest ? "stream " : "")}{rpc.Request.Name}) returns ({(rpc.StreamsResponse ? "stream " : "")}{rpc.Response.Name})");
				Options(2, rpc.Options);
			}
		}

		Scope(0, file);
		return lines;
	}
}
