using System.Globalization;
using CsCheck;
using SplashTheMusical.Diagrams.Xsd;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random XML Schemas, read by the parser as a host's text would be: elements, types, groups and attribute groups, whose
/// types, bases and references are names from a small list, so they name themselves, each other, the wrong kind or
/// nothing. A name has the number of its component, because a schema defines a name once. Some documents get a front
/// matter title.
/// </summary>
internal static class XsdGenerator
{
	private static readonly Gen<string> Name = Gen.OneOf("xs:string", "xs:anyType", "t:C0", "t:C1", "t:C2", "t:S1", "t:S2", "C0", "o:Far", "xs:nothing");

	private static readonly Gen<string> Occurs = Gen.OneOf("", "", " minOccurs='0'", " maxOccurs='unbounded'", " minOccurs='2' maxOccurs='1'", " minOccurs='0' maxOccurs='0'", " maxOccurs='99999999999999999999'");

	private static readonly Gen<string> Note = GenText.Line.Select(t => $"<xs:annotation><xs:documentation>{t.Replace("&", "&amp;", StringComparison.Ordinal).Replace("<", "&lt;", StringComparison.Ordinal).Replace(">", "&gt;", StringComparison.Ordinal)}\n\nMore</xs:documentation></xs:annotation>").OrNull().Select(t => t ?? "");

	private static readonly Gen<string> Facets = Gen.OneOf("", "<xs:maxLength value='3' fixed='true'/>", "<xs:enumeration value=''/><xs:enumeration value='a b'/>", "<xs:pattern value='[a-z]'/>");

	private static readonly Gen<string> Simple =
		from name in Name
		from other in Name
		from facets in Facets
		from form in Gen.Int[0, 3]
		select form switch
		{
			0 => $"<xs:list itemType='{name}'/>",
			1 => $"<xs:union memberTypes='{name} {other}'><xs:simpleType><xs:restriction base='{name}'>{facets}</xs:restriction></xs:simpleType></xs:union>",
			2 => $"<xs:restriction><xs:simpleType><xs:list itemType='{name}'/></xs:simpleType>{facets}</xs:restriction>",
			_ => $"<xs:restriction base='{name}'>{facets}</xs:restriction>",
		};

	private static readonly Gen<string> Attributes =
		from name in Name
		from form in Gen.Int[0, 5]
		from use in Gen.OneOf("", " use='required'", " use='prohibited'", " default='a'", " fixed=' '")
		select form switch
		{
			0 => $"<xs:attribute name='a' type='{name}'{use}/>",
			1 => $"<xs:attribute ref='t:A3'{use}/><xs:attributeGroup ref='t:G4'/>",
			2 => "<xs:attributeGroup ref='t:G5'/><xs:anyAttribute namespace='##other'/>",
			_ => "",
		};

	private static readonly Gen<string> Complex =
		from name in Name
		from content in Particle(3)
		from attributes in Attributes
		from facets in Facets
		from form in Gen.Int[0, 5]
		select form switch
		{
			0 => $"<xs:complexContent><xs:extension base='{name}'>{content}{attributes}</xs:extension></xs:complexContent>",
			1 => $"<xs:complexContent mixed='true'><xs:restriction base='{name}'>{content}{attributes}</xs:restriction></xs:complexContent>",
			2 => $"<xs:simpleContent><xs:extension base='{name}'>{attributes}</xs:extension></xs:simpleContent>",
			3 => $"<xs:simpleContent><xs:restriction base='{name}'>{facets}{attributes}</xs:restriction></xs:simpleContent>",
			_ => content + attributes,
		};

	// {#} is the number of the component among those of the schema.
	private static readonly Gen<string> Component =
		from note in Note
		from name in Name
		from simple in Simple
		from complex in Complex
		from content in Particle(2)
		from attributes in Attributes
		from form in Gen.Int[0, 9]
		select form switch
		{
			0 => $"<xs:element name='E#' type='{name}' substitutionGroup='t:E1'>{note}</xs:element>",
			1 => $"<xs:element name='E#' abstract='true'>{note}<xs:complexType>{complex}</xs:complexType></xs:element>",
			2 => $"<xs:attribute name='A#'>{note}<xs:simpleType>{simple}</xs:simpleType></xs:attribute>",
			3 => $"<xs:group name='P#'>{note}<xs:sequence>{content}</xs:sequence></xs:group>",
			4 => $"<xs:attributeGroup name='G#'>{note}{attributes}</xs:attributeGroup>",
			5 or 6 => $"<xs:simpleType name='S#'>{note}{simple}</xs:simpleType>",
			_ => $"<xs:complexType name='C#'>{note}{complex}</xs:complexType>",
		};

	public static Gen<XsdDocument> Document { get; } =
		from components in Component.Array[0, 8]
		from start in Gen.OneOf("", "<?xml version='1.0'?>\n", "<!-- A schema -->\r\n")
		from import in Gen.OneOf("", "<xs:import namespace='urn:o'/>", "<xs:include schemaLocation='far.xsd'/>")
		from title in GenText.Line.OrNull()
		from end in Gen.OneOf("", "\n", "\r\n\n")
		select Parse($"xsd\n{start}<xs:schema xmlns:xs='{XsdReader.Namespace}' xmlns:t='urn:t' xmlns:o='urn:o' targetNamespace='urn:t'>\n{import}{Numbered(components)}\n</xs:schema>{end}", title);

	private static Gen<string> Particle(int depth)
	{
		var single =
			from name in Name
			from occurs in Occurs
			from note in Note
			from form in Gen.Int[0, 7]
			select form switch
			{
				0 => $"<xs:element ref='t:E1'{occurs}>{note}</xs:element>",
				1 => $"<xs:group ref='t:P3'{occurs}/>",
				2 => $"<xs:any{occurs} processContents='lax'/>",
				3 => $"<xs:element name='e'{occurs}><xs:complexType><xs:sequence><xs:element ref='t:E0'/></xs:sequence></xs:complexType></xs:element>",
				_ => $"<xs:element name='f' type='{name}' nillable='true'{occurs}>{note}</xs:element>",
			};
		return
			from kind in Gen.OneOf("sequence", "choice", "all")
			from occurs in Occurs
			from items in (depth == 0 ? single : Gen.OneOf(single, single, Particle(depth - 1))).Array[0, 4]
			select $"<xs:{kind}{occurs}>{string.Concat(items)}</xs:{kind}>";
	}

	private static string Numbered(string[] parts) =>
		string.Join("\n", parts.Select((p, i) => p.Replace("#'", i.ToString(CultureInfo.InvariantCulture) + "'", StringComparison.Ordinal)));

	private static XsdDocument Parse(string text, string? title)
	{
		var document = (XsdDocument)RoundTripPropertyTests.Mermaid.Parse(text, RoundTripPropertyTests.WithoutDeadline);
		document.Title = string.IsNullOrEmpty(title) ? null : title;
		return document;
	}
}
