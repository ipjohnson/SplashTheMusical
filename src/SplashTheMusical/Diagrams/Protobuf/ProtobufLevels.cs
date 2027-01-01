using System.Globalization;
using System.Text;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.Protobuf;

/// <summary>
/// Maps a <c>.proto</c> file onto a <see cref="LevelTree"/>. The top level lists the services, messages and enums. Each of
/// them, and each message and enum inside a message, is a definition that rows refer to by its path within the package, so
/// messages that name each other go back up. docs/protobuf.md gives the rows of each level.
/// </summary>
internal sealed class ProtobufLevels
{
	private const string Separator = " · ";
	private const string Deprecated = "deprecated";
	private const string Default = "default";
	private const string Stream = "stream";

	private readonly ProtobufFile _file;
	private readonly ProtobufNames _names;

	private ProtobufLevels(ProtobufFile file)
	{
		_file = file;
		_names = new ProtobufNames(file);
	}

	public static LevelTree Build(ProtobufDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var levels = new ProtobufLevels(document.File);
		var tree = new LevelTree(levels.Root());
		foreach (var service in document.File.Services)
		{
			tree.Define(service.Name, () => levels.ServiceLevel(service));
		}

		levels.Define(tree, document.File, "");
		return tree;
	}

	private void Define(LevelTree tree, ProtobufScope scope, string path)
	{
		foreach (var type in scope.Enums)
		{
			tree.Define(ProtobufNames.Within(path, type.Name), () => EnumLevel(type, ProtobufNames.Within(path, type.Name)));
		}

		foreach (var message in scope.Messages)
		{
			var name = ProtobufNames.Within(path, message.Name);
			tree.Define(name, () => MessageLevel(message, name));
			Define(tree, message, name);
		}
	}

	private Level Root()
	{
		var rows = new List<LevelRow>();
		foreach (var service in _file.Services)
		{
			rows.Add(DeclaredRow(service, "service", Count(service.Rpcs.Count, "RPC"), service.Options, service.Name));
		}

		AddDeclared(rows, _file, "");

		// The space in each name keeps it apart from the names a file declares.
		if (_file.Imports.Count > 0)
		{
			rows.Add(new LevelRow { Name = "imported files", Preview = Count(_file.Imports.Count, "file"), Child = ImportsLevel });
		}

		if (_file.Options.Count > 0)
		{
			rows.Add(new LevelRow { Name = "file options", Preview = Count(_file.Options.Count, "option"), Child = OptionsLevel });
		}

		var syntax = _file.Syntax switch
		{
			ProtobufSyntax.Proto2 => "proto2",
			ProtobufSyntax.Proto3 => "proto3",
			_ => $"edition {_file.SyntaxLine?.Name}",
		};
		return new Level
		{
			Title = _file.Package?.Name ?? "Protobuf file",
			Note = Join(syntax, _file.Package is { } package ? TextOf(package) : null),
			Rows = rows,
		};
	}

	/// <summary>Adds the messages, the enums and the <c>extend</c> blocks that <paramref name="scope"/> declares.</summary>
	private void AddDeclared(List<LevelRow> rows, ProtobufScope scope, string path)
	{
		foreach (var message in scope.Messages)
		{
			rows.Add(DeclaredRow(message, WordOf(message.Visibility, "message"), Count(message.Fields.Count, "field"), message.Options, ProtobufNames.Within(path, message.Name)));
		}

		foreach (var type in scope.Enums)
		{
			rows.Add(DeclaredRow(type, WordOf(type.Visibility, "enum"), Count(type.Values.Count, "value"), type.Options, ProtobufNames.Within(path, type.Name)));
		}

		var seen = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var extend in scope.Extends)
		{
			var name = "extend " + _names.Shown(extend.Name, _names.Find(extend.Name, path));
			seen.TryGetValue(name, out var count);
			seen[name] = ++count;
			rows.Add(new LevelRow
			{
				Name = name,
				Key = count == 1 ? null : $"{name} {count}",
				Type = "extend",
				Preview = Join(Count(extend.Fields.Count, "field"), TextOf(extend)),
				Child = () => ExtendLevel(extend, name, path),
			});
		}
	}

	private static LevelRow DeclaredRow(ProtobufDeclaration declaration, string word, string count, List<ProtobufOption> options, string path) => new()
	{
		Name = declaration.Name,
		Type = word,
		Preview = Join(count, TextOf(declaration)),
		Flags = FlagsOf(options),
		Reference = path,
	};

	private Level ServiceLevel(ProtobufService service)
	{
		var rows = new List<LevelRow>(service.Rpcs.Count);
		foreach (var rpc in service.Rpcs)
		{
			// A first mark with the text of the row's name would stand in the name's place, so a space keeps it apart.
			var mark = new LevelMark(rpc.Name == Stream ? Stream + " " : Stream, LevelTone.Teal);
			rows.Add(new LevelRow
			{
				Name = rpc.Name,
				Chips = rpc.StreamsRequest ? [mark] : [],
				KeepsChips = true,
				Badges = rpc.StreamsResponse ? [mark] : [],
				Type = ShownAtTop(rpc.Response),
				Preview = Join(ShownAtTop(rpc.Request), TextOf(rpc)),
				Flags = FlagsOf(rpc.Options),
				Child = () => RpcLevel(service, rpc),
			});
		}

		return new Level { Title = service.Name, Note = NoteOf(service, service.Options), Rows = rows };
	}

	private string ShownAtTop(ProtobufType type) => _names.Shown(type.Name, _names.Find(type.Name, ""));

	private Level RpcLevel(ProtobufService service, ProtobufRpc rpc)
	{
		var rows = new List<LevelRow> { TypeRow("request", rpc.Request, "", rpc.StreamsRequest), TypeRow("response", rpc.Response, "", rpc.StreamsResponse) };
		AddOptions(rows, rpc.Options);
		return new Level { Title = $"{service.Name}.{rpc.Name}", Crumb = rpc.Name, Note = TextOf(rpc), Rows = rows };
	}

	private LevelRow TypeRow(string name, ProtobufType type, string path, bool streams)
	{
		var reference = _names.Find(type.Name, path);
		return new LevelRow
		{
			Name = name,
			Chips = streams ? [new LevelMark(Stream, LevelTone.Teal)] : [],
			Type = _names.Shown(type.Name, reference),
			Reference = reference,
		};
	}

	private Level MessageLevel(ProtobufMessage message, string path)
	{
		var rows = new List<LevelRow>();
		AddFields(rows, message.Fields, path);
		AddRanges(rows, message.Reserved);
		AddRanges(rows, message.Extensions);
		AddDeclared(rows, message, path);
		return new Level { Title = path, Crumb = message.Name, Note = NoteOf(message, message.Options), Rows = rows };
	}

	private Level ExtendLevel(ProtobufExtend extend, string name, string path)
	{
		var rows = new List<LevelRow>();
		AddFields(rows, extend.Fields, path);
		rows.Add(TypeRow("extended message", extend.Type, path, false));
		return new Level { Title = name, Note = TextOf(extend), Rows = rows };
	}

	/// <summary>Adds a row per field, and above the first field of each <c>oneof</c> a row of that <c>oneof</c>.</summary>
	private void AddFields(List<LevelRow> rows, List<ProtobufField> fields, string path)
	{
		ProtobufOneof? within = null;
		for (var i = 0; i < fields.Count; i++)
		{
			var field = fields[i];
			if (field.Oneof is { } oneof && !ReferenceEquals(oneof, within))
			{
				var count = 1;
				while (i + count < fields.Count && ReferenceEquals(fields[i + count].Oneof, oneof))
				{
					count++;
				}

				rows.Add(new LevelRow
				{
					Name = oneof.Name,
					Type = "oneof",
					Preview = Join(Join("one of " + Count(count, "field"), TextOf(oneof)), OptionsText(oneof.Options)),
				});
			}

			within = field.Oneof;
			rows.Add(FieldRow(field, path));
		}
	}

	private LevelRow FieldRow(ProtobufField field, string path)
	{
		var reference = _names.Find(field.Type.Name, path);
		var type = _names.Shown(field.Type.Name, reference);
		if (field.MapKey is { } key)
		{
			type = $"map<{key.Name}, {type}>";
		}
		else if (field.Group is not null)
		{
			type = "group " + type;
		}

		string? given = null;
		foreach (var option in field.Options)
		{
			if (option.Name == Default)
			{
				given = "= " + option.Value;
			}
		}

		return new LevelRow
		{
			Name = field.Name,
			Number = NumberText(field.Number),
			Nesting = field.Oneof is null ? 0 : 1,
			Type = field.Label switch
			{
				ProtobufLabel.Optional => "optional " + type,
				ProtobufLabel.Repeated => "repeated " + type,
				_ => type,
			},
			Preview = Join(Join(given, TextOf(field)), OptionsText(field.Options)),
			Flags = FlagsOf(field.Options) | (field.Label == ProtobufLabel.Required ? LevelRowFlags.Required : LevelRowFlags.None),
			Reference = reference,
		};
	}

	/// <summary>Adds one row for all of <paramref name="lines"/>, the <c>reserved</c> or the <c>extensions</c> lines of a declaration.</summary>
	private static void AddRanges(List<LevelRow> rows, List<ProtobufRanges> lines)
	{
		if (lines.Count == 0)
		{
			return;
		}

		var numbers = new StringBuilder();
		var names = new StringBuilder();
		string? text = null;
		var options = new List<ProtobufOption>();
		foreach (var line in lines)
		{
			foreach (var range in line.Ranges)
			{
				numbers.Append(numbers.Length == 0 ? "" : ", ").Append(NumberText(range.First));
				if (range.Last != range.First)
				{
					numbers.Append(" to ").Append(range.Last is { } last ? NumberText(last) : "max");
				}
			}

			foreach (var name in line.Names)
			{
				names.Append(names.Length == 0 ? "" : ", ").Append(name);
			}

			text = Join(text, TextOf(line));
			options.AddRange(line.Options);
		}

		if (numbers.Length > 0 && names.Length > 0)
		{
			numbers.Append(", ");
		}

		numbers.Append(names);
		rows.Add(new LevelRow { Name = lines[0].Name, Preview = Join(Join(numbers.ToString(), text), OptionsText(options)) });
	}

	private static Level EnumLevel(ProtobufEnum type, string path)
	{
		var rows = new List<LevelRow>(type.Values.Count + 1);
		foreach (var value in type.Values)
		{
			rows.Add(new LevelRow
			{
				Name = value.Name,
				Number = NumberText(value.Number),
				Preview = Join(TextOf(value), OptionsText(value.Options)),
				Flags = FlagsOf(value.Options),
			});
		}

		AddRanges(rows, type.Reserved);
		return new Level { Title = path, Crumb = type.Name, Note = NoteOf(type, type.Options), Rows = rows };
	}

	private Level ImportsLevel()
	{
		var rows = new List<LevelRow>(_file.Imports.Count);
		foreach (var import in _file.Imports)
		{
			rows.Add(new LevelRow { Name = import.Name, Type = import.Modifier, Preview = TextOf(import) });
		}

		return new Level { Title = "Imported files", Rows = rows };
	}

	private Level OptionsLevel()
	{
		var rows = new List<LevelRow>(_file.Options.Count);
		AddOptions(rows, _file.Options);
		return new Level { Title = "File options", Rows = rows };
	}

	private static void AddOptions(List<LevelRow> rows, List<ProtobufOption> options)
	{
		foreach (var option in options)
		{
			rows.Add(new LevelRow { Name = option.Name, Preview = Join("= " + option.Value, TextOf(option)) });
		}
	}

	private static string WordOf(string? visibility, string word) => visibility is null ? word : $"{visibility} {word}";

	private static string NumberText(int number) => number.ToString(CultureInfo.InvariantCulture);

	private static string Count(int count, string word) => count == 1 ? "1 " + word : $"{count} {word}s";

	private static LevelRowFlags FlagsOf(List<ProtobufOption> options)
	{
		foreach (var option in options)
		{
			if (IsDeprecation(option))
			{
				return LevelRowFlags.Deprecated;
			}
		}

		return LevelRowFlags.None;
	}

	private static bool IsDeprecation(ProtobufOption option) => option.Name == Deprecated && option.Value == "true";

	private static string? NoteOf(ProtobufDeclaration declaration, List<ProtobufOption> options) => Join(TextOf(declaration), OptionsText(options));

	/// <summary>The options in brackets as a field has them, without the default and the deprecation, which a row shows in another way.</summary>
	private static string? OptionsText(List<ProtobufOption> options)
	{
		var text = new StringBuilder();
		foreach (var option in options)
		{
			if (option.Name != Default && !IsDeprecation(option))
			{
				text.Append(text.Length == 0 ? "[" : ", ").Append(option.Name).Append(" = ").Append(option.Value);
			}
		}

		return text.Length == 0 ? null : text.Append(']').ToString();
	}

	/// <summary>The first paragraph of the comment of <paramref name="declaration"/> as one line, or <c>null</c>.</summary>
	private static string? TextOf(ProtobufDeclaration declaration)
	{
		var rest = declaration.Description.AsSpan().Trim();
		if (rest.IsEmpty)
		{
			return null;
		}

		var text = new StringBuilder();
		while (!rest.IsEmpty)
		{
			var end = rest.IndexOf('\n');
			var line = (end < 0 ? rest : rest[..end]).Trim();
			if (line.IsEmpty)
			{
				break;
			}

			text.Append(text.Length == 0 ? "" : " ").Append(line);
			rest = end < 0 ? [] : rest[(end + 1)..];
		}

		return text.ToString();
	}

	private static string? Join(string? first, string? second) =>
		first is not null && second is not null ? first + Separator + second : first ?? second;
}
