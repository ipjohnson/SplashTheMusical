using SplashTheMusical.Diagrams.Xsd;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Wsdl;

/// <summary>A <c>part</c> of a message: the element or the type of XML Schema that it is.</summary>
internal sealed class WsdlPart(string name, YamlSpan place) : XsdComponent(name, place)
{
	/// <summary>The element or the type, or <c>null</c> for a part that an attribute of another namespace describes.</summary>
	public XsdReference? Reference { get; init; }

	public bool IsElement { get; init; }
}

internal sealed class WsdlMessage(string name, YamlSpan place) : XsdComponent(name, place)
{
	public List<WsdlPart> Parts { get; } = [];
}

/// <summary>An <c>input</c>, an <c>output</c> or a <c>fault</c> of a port type's operation. Its name is empty when it gives none.</summary>
internal sealed class WsdlParameter(string name, XsdReference message, YamlSpan place) : XsdComponent(name, place)
{
	public XsdReference Message { get; } = message;
}

/// <summary>An operation of a port type. Section 2.4 of WSDL 1.1 tells its kind by which of the two it has, and by which is first.</summary>
internal sealed class WsdlOperation(string name, YamlSpan place) : XsdComponent(name, place)
{
	public WsdlParameter? Input { get; set; }

	public WsdlParameter? Output { get; set; }

	/// <summary>Whether the output stands before the input, so the service sends first.</summary>
	public bool SendsFirst { get; set; }

	public List<WsdlParameter> Faults { get; } = [];
}

internal sealed class WsdlPortType(string name, YamlSpan place) : XsdComponent(name, place)
{
	public List<WsdlOperation> Operations { get; } = [];
}

/// <summary>What a binding says of an operation of its port type.</summary>
internal sealed class WsdlBoundOperation(string name, YamlSpan place) : XsdComponent(name, place)
{
	/// <summary>The name of its input, which tells it from another operation of its name, or <c>null</c>.</summary>
	public string? InputName { get; set; }

	public string? OutputName { get; set; }

	/// <summary>The <c>soapAction</c> of a SOAP binding, or <c>null</c> when it has none or an empty one.</summary>
	public string? SoapAction { get; set; }

	/// <summary>The <c>style</c> it gives in place of the binding's, or <c>null</c>.</summary>
	public string? Style { get; set; }

	/// <summary>The <c>location</c> of an HTTP binding, which goes after the port's address, or <c>null</c>.</summary>
	public string? Location { get; set; }
}

internal sealed class WsdlBinding(string name, XsdReference portType, YamlSpan place) : XsdComponent(name, place)
{
	public XsdReference PortType { get; } = portType;

	/// <summary>The protocol, such as <c>SOAP 1.1</c> or <c>HTTP GET</c>, or <c>null</c> for one that STM does not know.</summary>
	public string? Protocol { get; set; }

	/// <summary><c>document</c> or <c>rpc</c> for a SOAP binding, or <c>null</c>.</summary>
	public string? Style { get; set; }

	/// <summary>What a SOAP binding sends its messages over, such as <c>HTTP</c>, or the URI of any other, or <c>null</c>.</summary>
	public string? Transport { get; set; }

	public List<WsdlBoundOperation> Operations { get; } = [];
}

internal sealed class WsdlPort(string name, XsdReference binding, YamlSpan place) : XsdComponent(name, place)
{
	public XsdReference Binding { get; } = binding;

	public string? Address { get; set; }
}

internal sealed class WsdlService(string name, YamlSpan place) : XsdComponent(name, place)
{
	public List<WsdlPort> Ports { get; } = [];
}

/// <summary>What a WSDL defines, each kind of component by its name, with the components of the schemas under <c>types</c>.</summary>
internal sealed class WsdlDefinitions(string? name, string targetNamespace)
{
	public string? Name { get; } = name;

	/// <summary>The namespace of its components, or an empty text for none.</summary>
	public string TargetNamespace { get; } = targetNamespace;

	public string? Description { get; init; }

	public XsdTable<WsdlMessage> Messages { get; } = new();

	public XsdTable<WsdlPortType> PortTypes { get; } = new();

	public XsdTable<WsdlBinding> Bindings { get; } = new();

	public XsdTable<WsdlService> Services { get; } = new();

	public XsdSchema Schema { get; set; } = new();
}
