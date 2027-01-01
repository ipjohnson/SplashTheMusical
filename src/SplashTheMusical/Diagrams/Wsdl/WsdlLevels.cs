using System.Text;
using SplashTheMusical.Diagrams.Xsd;
using SplashTheMusical.Levels;

namespace SplashTheMusical.Diagrams.Wsdl;

/// <summary>
/// Maps a WSDL onto a <see cref="LevelTree"/>: its services, the ports of one, the operations of a port with its binding
/// and address, the messages of an operation, and the parts of a message. A part opens a level of <see cref="XsdLevels"/>,
/// which defines every component of the schemas under <c>types</c>. docs/xsd.md gives the rows of each level.
/// </summary>
internal sealed class WsdlLevels
{
	private readonly WsdlDefinitions _definitions;
	private readonly XsdLevels _schema;

	private WsdlLevels(WsdlDefinitions definitions)
	{
		_definitions = definitions;
		_schema = new XsdLevels(definitions.Schema);
	}

	public static LevelTree Build(WsdlDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var levels = new WsdlLevels(document.Definitions);
		var tree = new LevelTree(levels.Root());
		levels._schema.Define(tree);
		return tree;
	}

	/// <summary>
	/// The services, and then what no port of a service leads to: the port types, and the bindings whose port type is in
	/// another file. A file with none of these lists its messages.
	/// </summary>
	private Level Root()
	{
		var rows = new List<LevelRow>();
		var keys = new RowKeys();
		var usedBindings = new HashSet<string>(StringComparer.Ordinal);
		var usedPortTypes = new HashSet<string>(StringComparer.Ordinal);
		foreach (var service in _definitions.Services.Items)
		{
			rows.Add(new LevelRow
			{
				Name = service.Name,
				Key = keys.Of(service.Name),
				Type = "service",
				Preview = XsdLevels.Join(Count(service.Ports.Count, "port"), XsdLevels.TextOf(service.Description)),
				Child = () => ServiceLevel(service),
			});
			foreach (var port in service.Ports)
			{
				if (_definitions.Bindings.Find(port.Binding) is { } binding)
				{
					usedBindings.Add(binding.Name);
					usedPortTypes.Add(binding.PortType.Key);
				}
			}
		}

		foreach (var portType in _definitions.PortTypes.Items)
		{
			if (!usedPortTypes.Contains(XsdReference.KeyOf(_definitions.TargetNamespace, portType.Name)))
			{
				rows.Add(new LevelRow
				{
					Name = portType.Name,
					Key = keys.Of(portType.Name),
					Type = "portType",
					Preview = XsdLevels.Join(Count(portType.Operations.Count, "operation"), XsdLevels.TextOf(portType.Description)),
					Child = () => PortTypeLevel(portType),
				});
			}
		}

		foreach (var binding in _definitions.Bindings.Items)
		{
			if (!usedBindings.Contains(binding.Name) && _definitions.PortTypes.Find(binding.PortType) is null)
			{
				rows.Add(new LevelRow
				{
					Name = binding.Name,
					Key = keys.Of(binding.Name),
					Chips = ProtocolChips(binding, binding.Name),
					KeepsChips = true,
					Type = "binding",
					Preview = XsdLevels.Join(Count(binding.Operations.Count, "operation"), XsdLevels.TextOf(binding.Description)),
					Child = () => BoundLevel(binding.Name, binding.Description, null, null, binding),
				});
			}
		}

		if (rows.Count == 0)
		{
			foreach (var message in _definitions.Messages.Items)
			{
				rows.Add(new LevelRow
				{
					Name = message.Name,
					Type = "message",
					Preview = XsdLevels.TextOf(message.Description) ?? PartsText(message),
					Child = message.Parts.Count == 0 ? null : () => MessageLevel(message),
				});
			}
		}

		var schema = _definitions.Schema;
		if (schema.Elements.Items.Count + schema.Types.Items.Count + schema.Groups.Items.Count + schema.AttributeGroups.Items.Count + schema.Attributes.Items.Count > 0)
		{
			// The space in the name keeps it apart from the names a WSDL defines.
			rows.Add(new LevelRow
			{
				Name = "XML Schema",
				Type = "types",
				Preview = XsdLevels.Join(
					schema.Elements.Items.Count == 0 ? null : Count(schema.Elements.Items.Count, "element"),
					schema.Types.Items.Count == 0 ? null : Count(schema.Types.Items.Count, "type")),
				Child = _schema.Root,
			});
		}

		return new Level
		{
			Title = _definitions.Name ?? "WSDL",
			Note = XsdLevels.Join(_definitions.TargetNamespace.Length == 0 ? null : _definitions.TargetNamespace, XsdLevels.TextOf(_definitions.Description)),
			Rows = rows,
		};
	}

	private Level ServiceLevel(WsdlService service)
	{
		var rows = new List<LevelRow>(service.Ports.Count);
		var keys = new RowKeys();
		foreach (var port in service.Ports)
		{
			var binding = _definitions.Bindings.Find(port.Binding);
			rows.Add(new LevelRow
			{
				Name = port.Name,
				Key = keys.Of(port.Name),
				Chips = ProtocolChips(binding, port.Name),
				KeepsChips = true,
				Badges = XsdLevels.OutsideBadges(port.Binding, binding is not null),
				Type = port.Binding.Text,
				Preview = XsdLevels.Join(port.Address, XsdLevels.TextOf(port.Description)),
				Child = () => BoundLevel(port.Name, port.Description, port.Address, port.Binding, binding),
			});
		}

		return new Level { Title = service.Name, Note = XsdLevels.TextOf(service.Description), Rows = rows };
	}

	/// <summary>The level of a port, or of a binding that no port has: the address, the binding, and then the operations of its port type.</summary>
	/// <param name="name">The name of the binding as the port writes it, or <c>null</c> for the level of a binding.</param>
	private Level BoundLevel(string title, string? description, string? address, XsdReference? name, WsdlBinding? binding)
	{
		var portType = binding is null ? null : _definitions.PortTypes.Find(binding.PortType);
		var keys = new RowKeys();
		var operations = portType is not null ? OperationRows(portType, binding, keys) : BoundRows(binding, keys);
		var rows = new List<LevelRow>();
		if (address is not null)
		{
			rows.Add(new LevelRow { Name = "address", Key = keys.Of("address"), Preview = address });
		}

		rows.Add(new LevelRow
		{
			Name = "binding",
			Key = keys.Of("binding"),
			Badges = XsdLevels.OutsideBadges(name, binding is not null),
			Type = name?.Text,
			Preview = binding is null ? null : XsdLevels.Join(XsdLevels.Join(binding.Protocol, binding.Style), binding.Transport is { } transport ? "over " + transport : null),
		});
		if (binding is not null && portType is null)
		{
			rows.Add(new LevelRow
			{
				Name = "port type",
				Badges = XsdLevels.OutsideBadges(binding.PortType, false),
				Type = binding.PortType.Text,
			});
		}

		rows.AddRange(operations);
		return new Level { Title = title, Note = XsdLevels.TextOf(description ?? portType?.Description), Rows = rows };
	}

	private Level PortTypeLevel(WsdlPortType portType) =>
		new() { Title = portType.Name, Note = XsdLevels.TextOf(portType.Description), Rows = OperationRows(portType, null, new RowKeys()) };

	private List<LevelRow> OperationRows(WsdlPortType portType, WsdlBinding? binding, RowKeys keys)
	{
		var rows = new List<LevelRow>(portType.Operations.Count);
		foreach (var operation in portType.Operations)
		{
			var messages = operation.Input is { } input && operation.Output is { } output
				? operation.SendsFirst ? $"{output.Message.Text}, {input.Message.Text}" : $"{input.Message.Text}, {output.Message.Text}"
				: (operation.Input ?? operation.Output)?.Message.Text;
			rows.Add(new LevelRow
			{
				Name = operation.Name,
				Key = keys.Of(operation.Name),
				Chips = KindOf(operation) is { } kind ? [XsdLevels.Badge(kind, operation.Name, LevelTone.Teal)] : [],
				KeepsChips = true,
				Preview = XsdLevels.Join(messages, XsdLevels.TextOf(operation.Description)),
				Child = () => OperationLevel(portType, operation, binding),
			});
		}

		return rows;
	}

	/// <summary>The operations that a binding names, for one whose port type is in another file.</summary>
	private static List<LevelRow> BoundRows(WsdlBinding? binding, RowKeys keys)
	{
		var rows = new List<LevelRow>();
		if (binding is not null)
		{
			foreach (var operation in binding.Operations)
			{
				rows.Add(new LevelRow
				{
					Name = operation.Name,
					Key = keys.Of(operation.Name),
					Preview = XsdLevels.Join(operation.SoapAction ?? operation.Location, XsdLevels.TextOf(operation.Description)),
				});
			}
		}

		return rows;
	}

	/// <summary>The kind of an operation by section 2.4 of WSDL 1.1, or <c>null</c> for a request and its response, which most are.</summary>
	private static string? KindOf(WsdlOperation operation) =>
		operation.Input is null ? operation.Output is null ? null : "notification"
		: operation.Output is null ? "one-way"
		: operation.SendsFirst ? "solicit-response" : null;

	private Level OperationLevel(WsdlPortType portType, WsdlOperation operation, WsdlBinding? binding)
	{
		var rows = new List<LevelRow>();
		var keys = new RowKeys();
		if (operation.SendsFirst)
		{
			AddParameter(rows, keys, "output", operation.Output);
			AddParameter(rows, keys, "input", operation.Input);
		}
		else
		{
			AddParameter(rows, keys, "input", operation.Input);
			AddParameter(rows, keys, "output", operation.Output);
		}

		foreach (var fault in operation.Faults)
		{
			AddParameter(rows, keys, "fault " + fault.Name, fault);
		}

		if (binding is not null && BoundOf(binding, operation) is { } bound)
		{
			AddValue(rows, "soapAction", bound.SoapAction);
			AddValue(rows, "style", bound.Style == binding.Style ? null : bound.Style);
			AddValue(rows, "location", bound.Location);
		}

		return new Level { Title = $"{portType.Name}.{operation.Name}", Crumb = operation.Name, Note = XsdLevels.TextOf(operation.Description), Rows = rows };
	}

	private static void AddValue(List<LevelRow> rows, string name, string? value)
	{
		if (value is not null)
		{
			rows.Add(new LevelRow { Name = name, Preview = value });
		}
	}

	private void AddParameter(List<LevelRow> rows, RowKeys keys, string name, WsdlParameter? parameter)
	{
		if (parameter is null)
		{
			return;
		}

		var message = _definitions.Messages.Find(parameter.Message);
		var given = parameter.Name.Length == 0 || name.StartsWith("fault ", StringComparison.Ordinal) ? null : parameter.Name;
		rows.Add(new LevelRow
		{
			Name = name,
			Key = keys.Of(name),
			Badges = XsdLevels.OutsideBadges(parameter.Message, message is not null),
			Type = parameter.Message.Text,
			Preview = XsdLevels.Join(given, XsdLevels.TextOf(parameter.Description ?? message?.Description) ?? (message is null ? null : PartsText(message))),
			Child = message is null || message.Parts.Count == 0 ? null : () => MessageLevel(message),
		});
	}

	private Level MessageLevel(WsdlMessage message)
	{
		var rows = new List<LevelRow>(message.Parts.Count);
		var keys = new RowKeys();
		foreach (var part in message.Parts)
		{
			var key = keys.Of(part.Name);
			rows.Add(part.Reference is { } reference
				? _schema.PartRow(part.Name, key, reference, part.IsElement, part.Description)
				: new LevelRow { Name = part.Name, Key = key, Preview = XsdLevels.TextOf(part.Description) });
		}

		return new Level { Title = message.Name, Note = XsdLevels.TextOf(message.Description), Rows = rows };
	}

	/// <summary>The element or the type of a message's one part, or the names of its parts.</summary>
	private static string PartsText(WsdlMessage message)
	{
		if (message.Parts.Count == 1)
		{
			return message.Parts[0].Reference?.Text ?? message.Parts[0].Name;
		}

		var text = new StringBuilder();
		foreach (var part in message.Parts)
		{
			text.Append(text.Length == 0 ? "" : ", ").Append(part.Name);
		}

		return text.Length == 0 ? "no parts" : XsdLevels.Short(text.ToString());
	}

	/// <summary>
	/// What <paramref name="binding"/> says of <paramref name="operation"/>, or <c>null</c>. Operations may share a name,
	/// and then the names of the input and the output tell them apart, by section 2.5 of WSDL 1.1.
	/// </summary>
	private static WsdlBoundOperation? BoundOf(WsdlBinding binding, WsdlOperation operation)
	{
		foreach (var bound in binding.Operations)
		{
			if (bound.Name == operation.Name && Matches(bound.InputName, operation.Input, operation, "Request") && Matches(bound.OutputName, operation.Output, operation, "Response"))
			{
				return bound;
			}
		}

		return null;
	}

	/// <summary>Whether a binding's name of an input or an output is the one it has, which section 2.4.5 of WSDL 1.1 gives one without a name.</summary>
	private static bool Matches(string? name, WsdlParameter? parameter, WsdlOperation operation, string ending)
	{
		if (name is null || parameter is null)
		{
			return true;
		}

		if (parameter.Name.Length > 0)
		{
			return name == parameter.Name;
		}

		var given = operation.Input is null || operation.Output is null ? operation.Name
			: operation.Name + (operation.SendsFirst && ending == "Request" ? "Response" : operation.SendsFirst ? "Solicit" : ending);
		return name == given;
	}

	private static List<LevelMark> ProtocolChips(WsdlBinding? binding, string name) =>
		binding?.Protocol is { } protocol ? [XsdLevels.Badge(protocol, name, LevelTone.Blue)] : [];

	private static string Count(int count, string what) => count == 1 ? $"1 {what}" : $"{count} {what}s";

	/// <summary>The keys of a level's rows, which a focus names them by. Names that a WSDL gives more than once, as operations may have, get a number.</summary>
	private sealed class RowKeys
	{
		private readonly HashSet<string> _taken = new(StringComparer.Ordinal);

		// The number that the next row of a name gets.
		private readonly Dictionary<string, int> _next = new(StringComparer.Ordinal);

		/// <summary>The key of the next row named <paramref name="name"/>, or <c>null</c> for the name itself.</summary>
		public string? Of(string name)
		{
			if (_taken.Add(name))
			{
				return null;
			}

			var number = _next.TryGetValue(name, out var next) ? next : 2;
			while (!_taken.Add($"{name} {number}"))
			{
				number++;
			}

			_next[name] = number + 1;
			return $"{name} {number}";
		}
	}
}
