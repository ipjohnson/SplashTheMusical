using Kind = SplashTheMusical.Diagrams.Protobuf.ProtobufTokenKind;

namespace SplashTheMusical.Diagrams.Protobuf;

internal ref partial struct ProtobufReader
{
	private const int LargestFieldNumber = 536_870_911;

	/// <summary>
	/// Reads what the file and a message both hold: a message, an enum, an <c>extend</c> block or an option. It gives
	/// <c>false</c>, and reads nothing, at anything else. <paramref name="read"/> is whether the declaration was read.
	/// </summary>
	/// <param name="where">What a problem calls the scope at the start of a sentence.</param>
	private bool ReadScopeStatement(ProtobufScope scope, Dictionary<string, bool> names, string where, int depth, out bool read)
	{
		read = false;
		if (Current.Kind != Kind.Name || _lexer.Text is not ("message" or "enum" or "extend" or "option" or "export" or "local"))
		{
			return false;
		}

		var first = Current;
		var description = _lexer.CommentAbove();
		string? visibility = null;

		// Before edition 2024 a field's type may have either name.
		if (_lexer.Text is "export" or "local" && (_isEdition2024 || scope is ProtobufFile || IsVisibility()))
		{
			visibility = TextOf(first);
			Next();
			if (!At("message") && !At("enum"))
			{
				Expected($"'message' or 'enum' after '{visibility}'");
				return true;
			}

			if (!_isEdition2024)
			{
				WarnOfSyntax($"'{visibility}' needs edition 2024 or later.", first);
			}
		}

		switch (_lexer.Text)
		{
			case "message":
				Next();
				if (TakeName("the name of the message", out var token))
				{
					var message = new ProtobufMessage(TextOf(token), first.Line, first.Column) { Visibility = visibility, Description = description };
					scope.Messages.Add(message);
					read = ReadMessageBody(message, depth + 1);
					if (read)
					{
						Declare(names, message.Name, token, where);
					}
				}

				return true;
			case "enum":
				Next();
				if (TakeName("the name of the enum", out var enumToken))
				{
					var type = new ProtobufEnum(TextOf(enumToken), first.Line, first.Column) { Visibility = visibility, Description = description };
					scope.Enums.Add(type);
					read = ReadEnumBody(type, enumToken, names, where);
				}

				return true;
			case "extend":
				Next();
				if (TakeType("the message to extend", isMessage: true, out var extended))
				{
					var extend = new ProtobufExtend(extended!, first.Line, first.Column) { Description = description };
					scope.Extends.Add(extend);
					read = ReadExtendBody(extend, scope, names, where, depth);
				}

				return true;
			case "option":
				read = ReadOptionStatement(scope.Options);
				return true;
			default:
				return false;
		}
	}

	/// <summary>Whether the keyword and the name of a message or an enum follow the current word.</summary>
	private readonly bool IsVisibility()
	{
		var ahead = _lexer;
		ahead.Next();
		if (ahead.Text is not ("message" or "enum"))
		{
			return false;
		}

		ahead.Next();
		return ahead.Current.Kind == Kind.Name;
	}

	private bool ReadMessageBody(ProtobufMessage message, int depth)
	{
		_guard.Depth(depth, _lexer.Cursor);
		if (!Open(message))
		{
			return false;
		}

		var names = new Dictionary<string, bool>(StringComparer.Ordinal);
		var where = $"The message '{message.Name}'";
		while (!Close(message, "message"))
		{
			EndStatement(ReadMessageStatement(message, names, where, depth));
		}

		return true;
	}

	private bool ReadMessageStatement(ProtobufMessage message, Dictionary<string, bool> names, string where, int depth)
	{
		if (At(';'))
		{
			Next();
			return true;
		}

		if (ReadScopeStatement(message, names, where, depth, out var read))
		{
			return read;
		}

		if (At("oneof"))
		{
			return ReadOneof(message, names, where, depth);
		}

		if (At("reserved"))
		{
			return ReadRanges(message.Reserved, 1, LargestFieldNumber);
		}

		if (At("extensions"))
		{
			if (_file.Syntax == ProtobufSyntax.Proto3)
			{
				WarnOfSyntax("A message of proto3 has no 'extensions'.", Current);
			}

			// A message with the option message_set_wire_format has numbers up to the largest int32.
			return ReadRanges(message.Extensions, 1, int.MaxValue);
		}

		return ReadField(message.Fields, null, message, names, where, LargestFieldNumber, depth);
	}

	private bool ReadOneof(ProtobufMessage message, Dictionary<string, bool> names, string where, int depth)
	{
		var first = Current;
		var description = _lexer.CommentAbove();
		Next();
		if (!TakeName("the name of the oneof", out var token))
		{
			return false;
		}

		var oneof = new ProtobufOneof(TextOf(token), first.Line, first.Column) { Description = description };
		message.Oneofs.Add(oneof);
		if (!Open(oneof))
		{
			return false;
		}

		Declare(names, oneof.Name, token, where);

		while (!Close(oneof, "oneof"))
		{
			if (At(';'))
			{
				Next();
				EndStatement(true);
			}
			else
			{
				EndStatement(At("option") ? ReadOptionStatement(oneof.Options) : ReadField(message.Fields, oneof, message, names, where, LargestFieldNumber, depth));
			}
		}

		return true;
	}

	private bool ReadExtendBody(ProtobufExtend extend, ProtobufScope scope, Dictionary<string, bool> names, string where, int depth)
	{
		if (!Open(extend))
		{
			return false;
		}

		while (!Close(extend, "extend"))
		{
			if (At(';'))
			{
				Next();
				EndStatement(true);
			}
			else
			{
				EndStatement(ReadField(extend.Fields, null, scope, names, where, int.MaxValue, depth));
			}
		}

		return true;
	}

	/// <summary>Reads a field, a map or a group into <paramref name="fields"/>.</summary>
	/// <param name="scope">What the field's name is declared in, which also takes the message a group declares.</param>
	/// <param name="largest">The largest number of a field there.</param>
	private bool ReadField(List<ProtobufField> fields, ProtobufOneof? oneof, ProtobufScope scope, Dictionary<string, bool> names, string where, int largest, int depth)
	{
		var first = Current;
		var description = _lexer.CommentAbove();
		var label = Label();
		if (label != ProtobufLabel.None)
		{
			Next();
		}

		ProtobufType? key = null;
		ProtobufType? type = null;
		var isGroup = At("group");
		var typeToken = Current;
		if (isGroup)
		{
			Next();
		}
		else if (At("map"))
		{
			Next();
			if (At('<'))
			{
				if (!ReadMapTypes(out key, out type))
				{
					return false;
				}
			}
			else if (!TakeRestOfType("map", typeToken, out type))
			{
				return false;
			}
		}
		else if (!TakeType(label == ProtobufLabel.None ? $"a field or another declaration of {where[..1].ToLowerInvariant()}{where[1..]}" : "the type of the field", isMessage: false, out type))
		{
			return false;
		}

		if (!TakeName(isGroup ? "the name of the group" : "the name of the field", out var nameToken))
		{
			return false;
		}

		_mayResume = true;
		var name = TextOf(nameToken);
		if (isGroup)
		{
			type = new ProtobufType(name, nameToken.Line, nameToken.Column);
		}

		var field = new ProtobufField(isGroup ? name.ToLowerInvariant() : name, type!, first.Line, first.Column)
		{
			Label = label,
			MapKey = key,
			Oneof = oneof,
			Description = description,
		};
		if (!Take('=', $"'=' and the number of the field '{name}'")
			|| !TakeNumber($"the number of the field '{name}'", 1, largest, out var number))
		{
			return false;
		}

		Declare(names, field.Name, nameToken, where);
		field.Number = number;
		fields.Add(field);
		if (!(isGroup && At('[') && IsBeforeStatement()) && !ReadOptionList(field.Options))
		{
			return false;
		}

		if (isGroup)
		{
			var group = new ProtobufMessage(name, first.Line, first.Column) { Description = description };
			field.Group = group;
			scope.Messages.Add(group);
			if (!ReadMessageBody(group, depth + 1))
			{
				return false;
			}

			if (group.Name != field.Name)
			{
				Declare(names, group.Name, nameToken, where);
			}

			field.Description = group.Description;
		}
		else if (!End(field))
		{
			return false;
		}

		WarnOfLabel(label, first, key is not null, oneof is not null);
		if (isGroup && !char.IsAsciiLetterUpper(name[0]))
		{
			Warn($"The name of the group '{name}' does not start with a capital letter.", nameToken);
		}

		if (isGroup && _file.Syntax != ProtobufSyntax.Proto2)
		{
			WarnOfSyntax($"{(_file.Syntax == ProtobufSyntax.Proto3 ? "Proto3 has" : "Editions have")} no groups. A message declared beside the field takes the place of one.", typeToken);
		}

		if (key is not null && (oneof is not null || largest != LargestFieldNumber))
		{
			Warn($"A map may not be a field of {(oneof is null ? "an 'extend' block" : "a oneof")}.", typeToken);
		}

		return true;
	}

	private readonly ProtobufLabel Label() => Current.Kind != Kind.Name ? ProtobufLabel.None : _lexer.Text switch
	{
		"optional" => ProtobufLabel.Optional,
		"required" => ProtobufLabel.Required,
		"repeated" => ProtobufLabel.Repeated,
		_ => ProtobufLabel.None,
	};

	/// <summary>Warns of a label that a field of its kind may not have in the file's syntax, or of one that is missing.</summary>
	private readonly void WarnOfLabel(ProtobufLabel label, ProtobufToken first, bool isMap, bool inOneof)
	{
		if (label == ProtobufLabel.None)
		{
			if (_file.Syntax == ProtobufSyntax.Proto2 && !isMap && !inOneof)
			{
				WarnOfSyntax("A field of proto2 has 'optional', 'required' or 'repeated' before its type. A file without a syntax line is proto2.", first);
			}

			return;
		}

		var word = TextOf(first);
		if (isMap || inOneof)
		{
			Warn($"A {(isMap ? "map" : "field of a oneof")} has no label, such as '{word}'.", first);
		}
		else if (label != ProtobufLabel.Repeated && _file.Syntax == ProtobufSyntax.Edition)
		{
			WarnOfSyntax($"Editions have no '{word}'. The feature field_presence takes its place.", first);
		}
		else if (label == ProtobufLabel.Required && _file.Syntax == ProtobufSyntax.Proto3)
		{
			WarnOfSyntax("Proto3 has no 'required'.", first);
		}
	}

	private bool ReadMapTypes(out ProtobufType? key, out ProtobufType? value)
	{
		value = null;
		Next();
		var keyToken = Current;
		if (!TakeType("the type of the map's keys", isMessage: false, out key))
		{
			return false;
		}

		if (!key!.IsScalar || key.Name is "double" or "float" or "bytes")
		{
			Warn("The keys of a map are strings, integers or bools.", keyToken);
		}

		return Take(',', "','") && TakeType("the type of the map's values", isMessage: false, out value) && Take('>', "'>'");
	}

	private bool TakeType(string what, bool isMessage, out ProtobufType? type)
	{
		type = null;
		var first = Current;
		if (Current.Kind == Kind.Name && ProtobufType.IsScalarName(_lexer.Text))
		{
			type = new ProtobufType(TextOf(first), first.Line, first.Column);
			if (isMessage)
			{
				Warn($"Expected {what}, and '{type.Name}' is no message.", first);
			}

			Next();
			return true;
		}

		_name.Clear();
		if (!TakeFullName(what, dotFirst: true, isBeforeBlock: isMessage))
		{
			return false;
		}

		type = new ProtobufType(_name.ToString(), first.Line, first.Column);
		return true;
	}

	/// <summary>Reads the dots and names after <paramref name="name"/>, the first name of a type.</summary>
	private bool TakeRestOfType(string name, ProtobufToken first, out ProtobufType? type)
	{
		type = null;
		_name.Clear();
		_name.Append(name);
		if (!TakeNameParts(isBeforeBlock: false))
		{
			return false;
		}

		type = new ProtobufType(_name.ToString(), first.Line, first.Column);
		return true;
	}

	/// <summary>Reads an integer from <paramref name="smallest"/> to <paramref name="largest"/>, which has a <c>-</c> only when a negative one is allowed.</summary>
	private bool TakeNumber(string what, int smallest, int largest, out int number)
	{
		number = 0;
		var negative = smallest < 0 && At('-');
		if (negative)
		{
			Next();
		}

		if (Current.Kind != Kind.Integer)
		{
			return Expected(what);
		}

		var value = ValueOf(_lexer.Text) * (negative ? -1 : 1);
		if (value < smallest || value > largest)
		{
			Error($"Expected {what}, which is from {smallest} to {largest}.", Current);
		}
		else
		{
			number = (int)value;
		}

		Next();
		return true;
	}

	/// <summary>The value of a decimal, an octal or a hexadecimal integer.</summary>
	private static double ValueOf(ReadOnlySpan<char> text)
	{
		var isHex = text.Length > 1 && text[1] is 'x' or 'X';
		var radix = isHex ? 16 : text[0] == '0' ? 8 : 10;
		var value = 0.0;
		foreach (var c in isHex ? text[2..] : text)
		{
			value = (value * radix) + (char.IsAsciiDigit(c) ? c - '0' : (c | 0x20) - 'a' + 10);
		}

		return value;
	}

	/// <summary>Reads a <c>reserved</c> or an <c>extensions</c> line, whose numbers are from <paramref name="smallest"/> to <paramref name="largest"/>.</summary>
	private bool ReadRanges(List<ProtobufRanges> lines, int smallest, int largest)
	{
		var first = Current;
		var line = new ProtobufRanges(TextOf(first), first.Line, first.Column) { Description = _lexer.CommentAbove() };
		var isReserved = line.Name == "reserved";
		lines.Add(line);
		Next();
		if (isReserved && Current.Kind is Kind.Name or Kind.String)
		{
			return ReadReservedNames(line);
		}

		var what = isReserved ? "a number or a name to reserve" : "the number of an extension";
		while (true)
		{
			if (!TakeNumber(what, smallest, largest, out var from))
			{
				return false;
			}

			int? to = from;
			if (At("to"))
			{
				Next();
				var last = Current;
				if (At("max"))
				{
					to = null;
					Next();
				}
				else if (!TakeNumber("the last number of the range or 'max'", smallest, largest, out var number))
				{
					return false;
				}
				else
				{
					to = number;
					if (number < from)
					{
						Error($"The range ends at {number}, which is before its first number, {from}.", last);
					}
				}
			}

			line.Ranges.Add(new ProtobufRange(from, to));
			if (!At(','))
			{
				break;
			}

			what = "a number";
			Next();
		}

		return (isReserved || ReadOptionList(line.Options)) && End(line);
	}

	private bool ReadReservedNames(ProtobufRanges line)
	{
		var first = Current;
		var inQuotes = first.Kind == Kind.String;
		while (true)
		{
			string name;
			if (inQuotes)
			{
				if (!TakeString("a name in quotes", out name))
				{
					return false;
				}
			}
			else if (TakeName("a name", out var token))
			{
				name = TextOf(token);
			}
			else
			{
				return false;
			}

			line.Names.Add(name);
			if (!At(','))
			{
				break;
			}

			Next();
		}

		if (!End(line))
		{
			return false;
		}

		if (inQuotes == (_file.Syntax == ProtobufSyntax.Edition))
		{
			WarnOfSyntax(inQuotes ? "A reserved name has no quotes in an edition." : "A reserved name is in quotes before editions.", first);
		}

		return true;
	}

	private bool ReadEnumBody(ProtobufEnum type, ProtobufToken token, Dictionary<string, bool> around, string where)
	{
		if (!Open(type))
		{
			return false;
		}

		Declare(around, type.Name, token, where);

		var names = new HashSet<string>(StringComparer.Ordinal);
		_inEnum = true;
		while (!Close(type, "enum"))
		{
			EndStatement(ReadEnumStatement(type, names, around));
		}

		_inEnum = false;

		return true;
	}

	private bool ReadEnumStatement(ProtobufEnum type, HashSet<string> names, Dictionary<string, bool> around)
	{
		if (At(';'))
		{
			Next();
			return true;
		}

		if (At("option"))
		{
			return ReadOptionStatement(type.Options);
		}

		if (At("reserved"))
		{
			return ReadRanges(type.Reserved, int.MinValue, int.MaxValue);
		}

		var description = _lexer.CommentAbove();
		if (!TakeName($"a value of the enum '{type.Name}'", out var token))
		{
			return false;
		}

		_mayResume = true;
		var name = TextOf(token);
		if (!names.Add(name))
		{
			Error($"The enum '{type.Name}' declares '{name}' twice.", token);
		}
		else if (!around.TryAdd(name, true))
		{
			Warn($"The name '{name}' is taken around the enum '{type.Name}', where protobuf puts the names of its values.", token);
		}

		if (!Take('=', $"'=' and the number of the value '{name}'")
			|| !TakeNumber($"the number of the value '{name}'", int.MinValue, int.MaxValue, out var number))
		{
			return false;
		}

		var value = new ProtobufEnumValue(name, number, token.Line, token.Column) { Description = description };
		type.Values.Add(value);
		return ReadOptionList(value.Options) && End(value);
	}

	private bool ReadService(Dictionary<string, bool> around)
	{
		var first = Current;
		var description = _lexer.CommentAbove();
		Next();
		if (!TakeName("the name of the service", out var token))
		{
			return false;
		}

		var service = new ProtobufService(TextOf(token), first.Line, first.Column) { Description = description };
		_file.Services.Add(service);
		if (!Open(service))
		{
			return false;
		}

		Declare(around, service.Name, token, "The file");

		var names = new Dictionary<string, bool>(StringComparer.Ordinal);
		while (!Close(service, "service"))
		{
			EndStatement(ReadServiceStatement(service, names));
		}

		return true;
	}

	private bool ReadServiceStatement(ProtobufService service, Dictionary<string, bool> names)
	{
		if (At(';'))
		{
			Next();
			return true;
		}

		if (At("option"))
		{
			return ReadOptionStatement(service.Options);
		}

		return At("rpc") ? ReadRpc(service, names) : Expected($"an 'rpc' or an 'option' of the service '{service.Name}'");
	}

	private bool ReadRpc(ProtobufService service, Dictionary<string, bool> names)
	{
		var first = Current;
		var description = _lexer.CommentAbove();
		Next();
		if (!TakeName("the name of the rpc", out var token))
		{
			return false;
		}

		var name = TextOf(token);
		if (!ReadRpcType("the message of the request", out var request, out var streamsRequest))
		{
			return false;
		}

		if (!At("returns"))
		{
			return Expected("'returns'");
		}

		Next();
		if (!ReadRpcType("the message of the response", out var response, out var streamsResponse))
		{
			return false;
		}

		Declare(names, name, token, $"The service '{service.Name}'");
		var rpc = new ProtobufRpc(name, request!, response!, first.Line, first.Column)
		{
			StreamsRequest = streamsRequest,
			StreamsResponse = streamsResponse,
			Description = description,
		};
		service.Rpcs.Add(rpc);
		if (!At('{') && !IsInPlaceOfRpcBrace())
		{
			return End(rpc);
		}

		Open(rpc);
		while (!Close(rpc, "rpc"))
		{
			if (At(';'))
			{
				Next();
				EndStatement(true);
			}
			else
			{
				EndStatement(At("option") ? ReadOptionStatement(rpc.Options) : Expected($"an 'option' of the rpc '{name}'"));
			}
		}

		return true;
	}

	/// <summary>
	/// Whether the options of an rpc follow and the current token stands in place of the <c>{</c> before them. A
	/// <c>;</c> may be right there, and is not when the service goes on after the <c>}</c>.
	/// </summary>
	private bool IsInPlaceOfRpcBrace()
	{
		var ahead = _lexer;
		if (!At("option"))
		{
			ahead.Next();
		}

		if (ahead.Text is not ("option" or "}") || EndsLeftOver() <= (At('}') ? 1 : 0))
		{
			return false;
		}

		if (!At(';'))
		{
			return true;
		}

		var braces = 1;
		while (braces > 0 && ahead.Current.Kind != Kind.End && ahead.Text is not "rpc")
		{
			braces += ahead.Text is "{" ? 1 : ahead.Text is "}" ? -1 : 0;
			ahead.Next();
		}

		return braces == 0 && ahead.Text is "rpc" or "}";
	}

	/// <summary>Reads the message of one side of an rpc in its parentheses. The word <c>stream</c> first in them is the keyword, as it is in <c>protoc</c>.</summary>
	private bool ReadRpcType(string what, out ProtobufType? type, out bool streams)
	{
		type = null;
		streams = false;
		if (!Take('(', "'('"))
		{
			return false;
		}

		if (At("stream"))
		{
			streams = true;
			Next();
		}

		return TakeType(what, isMessage: true, out type) && Take(')', "')'");
	}
}
