# The xsd and wsdl diagram types

STM draws an XML Schema, the text of an `.xsd` file, one level at a time. The top level lists the elements a document may
start with, and then the named types. A type lists its attributes and its child elements, each with how often it may
occur. An element opens its type, and a type that is already on the trail goes back up to it. The frame, the breadcrumbs,
the focus, the pages and the animation are those of [the OpenAPI type](openapi.md).

The type `wsdl` draws the services, operations and messages of a [WSDL 1.1 document](#wsdl), whose messages open the
levels of its schemas. The sections before that one are about `xsd`.

The type is STM's own. mermaid.js has no such type, so a schema has no oracle and no L-level ledger. Its cases are in
[corpus/xsd](../corpus/xsd/README.md). The design is ipjohnson/SplashTheMusical#1166, and the rules are those of XML
Schema 1.1, [Part 1](https://www.w3.org/TR/xmlschema11-1/) and [Part 2](https://www.w3.org/TR/xmlschema11-2/), which those
of 1.0 are a part of.

## Contents

- [The module](#the-module)
- [How a schema is known](#how-a-schema-is-known)
- [The levels](#the-levels)
- [A row's cells](#a-rows-cells)
- [Groups](#groups)
- [Extensions and restrictions](#extensions-and-restrictions)
- [Simple types and text](#simple-types-and-text)
- [Names of other files](#names-of-other-files)
- [Problems](#problems)
- [The xsd block](#the-xsd-block)
- [What is not drawn](#what-is-not-drawn)
- [WSDL](#wsdl)
- [Decisions](#decisions)
- [Where the code is](#where-the-code-is)

## The module

`Mermaid.CoreModules` does not have this type, so a web page that draws no XML Schema does not load its code. A host adds
`SchemaModules.Xsd`, or every module of `SchemaModules.All`. .NET's `stm` and the npm `stm` have all of them.

```csharp
var stm = new Mermaid(modules: [SchemaModules.Xsd]);
```

In TypeScript the module is the export `xsd` of the subpath `splash-the-musical/schema-modules`, and in Dart it is
`SchemaModules.xsd`. [docs/avro.md](avro.md#the-module) says why TypeScript has a subpath.

A source of this type in a host without the module is an error at the keyword line that names the module to add.

## How a schema is known

The keyword line `xsd` stands before the schema, which starts on the next line, with or without its XML declaration.

```
xsd
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
  <xs:element name="order" type="xs:string"/>
</xs:schema>
```

`stm` gives a file that ends in `.xsd` the keyword line, unless its first line is a keyword line already. A problem's line
is its line in the file, and `stm format` writes the file back without the keyword line.

```bash
stm render order.xsd -o order.svg
stm render order.xsd --focus order -o children.svg
stm render order.xsd --focus 'Order > line' -o line.svg
```

An element is XML Schema's by its namespace, so the prefix may be `xs`, `xsd` or none.

## The levels

| Level | Its rows |
|---|---|
| The top level | The global elements, with the badge `element`, then the named types, each in the order of the text. Then the groups, the attribute groups and the global attributes. The note is the target namespace and the schema's description |
| A complex type | The fields of each type it [extends](#extensions-and-restrictions), its attributes, and then its [child elements](#groups) or its [text](#simple-types-and-text) |
| A simple type | What it is made from, its facets, and then the values of its enumeration. [Simple types and text](#simple-types-and-text) gives the rows |
| A group, such as `group Dates` | The rows of its elements |
| An attribute group, such as `attributeGroup Audit` | A row per attribute |

An element or an attribute with a type in place opens that type's level, whose title is its name. A complex type with no
content opens nothing.

A name is shown as the schema writes it, with its prefix. A focus names a row by its name, or a level by the name of its
type without a prefix:

```bash
stm render order.xsd --focus Order
stm render order.xsd --focus 'order > customer'
stm render order.xsd --focus 'order > Party'
stm render order.xsd --focus 'order > @state'
stm render order.xsd --focus 'group Dates'
```

An element and a type may have one name. The focus of the type is then `type Order`.

## A row's cells

| Cell | What it shows |
|---|---|
| Number | How often an element, a wildcard or a group may occur, as `1`, `0..1`, `1..*` or `2..5`, in a column before the names. A number of more than six digits is cut |
| Name | The element's name, or an attribute's after an `@`. A red `*` marks an attribute that is `required` |
| Grey chips | The values of the enumeration of its type, or of the nearest type that one restricts |
| `= open` | The default |
| `always EUR` | The fixed value |
| `substitute for shop:payment`, `substitutes: card` | The elements of its substitution group |
| Text | The first paragraph of the `documentation`, as one line |
| A badge: `abstract`, `prohibited` | An element that only a substitute stands for, and an attribute that a restriction takes away |
| Type | The type as the schema writes it. A type in place shows what it restricts, `list of …`, `union of …`, `extends …` or `complexType` |
| A bar and `null` | The element is `nillable` |

An element without a type has `anyType`, as XML Schema says, or the type of the element it is a substitute for.

A wildcard is the row `any element` or `any attribute`, with its namespaces, such as `##other`, and with `lax` or `skip`.

## Groups

The elements of a `sequence` are only its rows. A `choice` is one row with the text `one of these`, and a line joins the
parts it chooses from under it. An `all` is such a row with `in any order`. A `sequence` in a `choice`, or one that
occurs other than once, is one with `in this order`.

```
1..*  choice  one of these each time
   1  | plant                            xs:string
   1  | sequence  in this order
   1  | | seed                           xs:string
   1  | | sown                           xs:date
```

A group says nothing of its own when it occurs once and has one part, or when it is a sequence in a sequence or a choice
in a choice. Its parts are then rows of the group around it.

A row stands under two rows at most. A group deeper than that is a row with the names of its elements, and it opens a
level of its own. Its focus is its word and its number among the groups of that word which open one, such as `Painting > choice 1`.

A reference to a named group is the row `group shop:Dates` with the names of its elements, and it opens the group.

## Extensions and restrictions

| Derivation | What the level shows |
|---|---|
| `extension` | A row `extends shop:Line`, which opens the base. The base's fields are under it, joined by a line. The type's own fields come after. When the base extends another type, that one's fields come first, so the elements have the order they have in a document |
| `restriction` | A row `restricts shop:Line`, which opens the base. The attributes it keeps from the types above it are under it. The type's own attributes and elements come after, because a restriction gives every element again |

An attribute that a restriction prohibits has the badge `prohibited`. An attribute group stays one row, unless the
restriction changes a part of it. Its other attributes are then rows of their own.

## Simple types and text

| Row | When |
|---|---|
| `restricts xs:decimal` | The base, which opens its level when this schema defines it |
| `list of shop:Sku` | A `list` |
| `union`, and under it a row per type | A `union`. A type in place is `type 1` |
| `maxLength`, `pattern` and the others | Each facet with its value, and with the badge `fixed` when a type below may not change it |
| `enumeration`, and under it a row per value | The values, each with its description |

A value that is empty or has a space at an end is in quotes.

An element of a type with `simpleContent` holds a text and has attributes. The text is the row `text()`, as XPath names
it, which opens the text's type. The facets that a restriction adds to it are under it.

## Names of other files

STM reads one text and fetches nothing. Each `include`, `import`, `redefine` and `override` is a warning that names the
file. What a `redefine` or an `override` writes in its place is drawn.

| Badge | When |
|---|---|
| `other file` | A file that the schema names may define it. The row opens nothing |
| `not defined` | A warning says that nothing defines it. The row opens nothing |

The types of XML Schema, such as `xs:string`, and attributes such as `xml:lang` have neither.

## Problems

Every problem has its line and column.

| Severity | What |
|---|---|
| Error | A malformed document, which also a document type declaration is. An element where XML Schema does not allow it. A component without the name or the type it needs |
| Warning | Another file. A name with no definition, at its first use. A second component of a name, which is not drawn. A type that is in the end its own base. An attribute or a value that XML Schema does not know |

An error leaves nothing to draw. STM does not check the order of an element's children, whether a restriction allows less
than its base, or a value against its type.

## The xsd block

The config's `xsd` block has the keys `focus`, `width`, `height` and `rows` of
[the openapi block](openapi.md#the-openapi-block). A `drill` step and the presets `tour` and `auto` work as
[on a spec](openapi.md#animation), from the top level.

## What is not drawn

- The components of another file.
- Identity constraints, which are `key`, `keyref` and `unique`, and notations.
- XML Schema 1.1's assertions, alternatives and open content.
- `block`, `final`, `form` and `elementFormDefault`.
- The paragraphs of a description after the first, and `appinfo`.

## WSDL

`stm render orders.wsdl` draws a [WSDL 1.1](https://www.w3.org/TR/2001/NOTE-wsdl-20010315) document one level at a time,
from a service down to the fields of a message. Its cases are in [corpus/wsdl](../corpus/wsdl/README.md).

```bash
stm render orders.wsdl -o services.svg
stm render orders.wsdl --focus 'OrderService > OrdersPort' -o port.svg
stm render orders.wsdl --focus 'OrderService > OrdersPort > PlaceOrder > input > body' -o fields.svg
```

The keyword line is `wsdl`, which `stm` gives a file that ends in `.wsdl`. A host adds `SchemaModules.Wsdl`, which is the
export `wsdl` in TypeScript and `SchemaModules.wsdl` in Dart. The module has the reader and the levels of `xsd` in it, and
not the type `xsd`. The config's block is `wsdl`, with the keys of [the xsd block](#the-xsd-block).

| Level | Its rows |
|---|---|
| The top level | The services. After them, the port types that no port of a service leads to, so a file with port types and no service lists its port types. Then the bindings that no port has and whose port type is in another file. A file with none of these lists its messages. The last row is `XML Schema`, which opens the top level of the schemas under `types` |
| A service | A row per port, with its protocol, its address and its binding |
| A port | `address` and `binding`, and then a row per operation of the binding's port type |
| A port type | A row per operation |
| An operation | `input`, `output` and each `fault`, with its message. Then what the binding says of it: the `soapAction`, a `style` other than the binding's, and the `location` of an HTTP binding |
| A message | A row per part. A part with an `element` has the badge `element` and opens that element's type. One with a `type` opens the type |

| Cell | What it shows |
|---|---|
| `SOAP 1.1`, `SOAP 1.2`, `HTTP GET` | The protocol of a port, from the binding's element of the SOAP 1.1, the [SOAP 1.2](https://www.w3.org/Submission/wsdl11soap12/) or the HTTP binding. Another protocol has no chip |
| `one-way`, `notification`, `solicit-response` | The kind of an operation, by section 2.4 of WSDL 1.1. One that takes a request and gives a response has no chip |
| `document`, `rpc` | The style of a SOAP binding, which is `document` when it gives none |
| `over HTTP` | The transport of a SOAP binding. Another one is shown by its URI |
| `other file`, `not defined` | As [in a schema](#names-of-other-files). A name of a namespace that an `import` gives is in another file |

Two operations of a port type may have one name. The second's focus is its name and a number, such as `Lend 2`. The names
of the input and the output tell which of them a binding means.

**The schemas.** `types` may hold several schemas, each with a namespace of its own. They are drawn as one. A schema uses
the types of another by an `import` without a `schemaLocation`, which is then no warning. When two namespaces define one
name, the second is shown with its namespace, as `{urn:example:money}Line`, and its focus is that name too.

**WSDL 2.0.** A document that starts with WSDL 2.0's `description` is an error that says STM reads WSDL 1.1.

An element of WSDL that stands in the wrong place, a component without its name or what it needs, and a schema with an error
leave nothing to draw. An `import` is a warning, as are a name with no definition and a part with neither an element nor a
type. An element of another namespace may stand anywhere, and STM reads past those it does not know.

These are not drawn: the headers, the encoding and the parts that a SOAP binding gives a message, the MIME binding,
`parameterOrder`, what a binding says of a fault, and policies.

## Decisions

| # | Decision | Choice |
|---|---|---|
| 1 | Where the type is | Outside `Mermaid.CoreModules`, as [avro](avro.md) is |
| 2 | Where how often stands | In `LevelRow.Number`, before the names. A badge is left out of a row that has no room for it, and this is never left out |
| 3 | How a group and a base's fields read | A row, and a line along the rows under it, which `LevelRow.Nesting` counts |
| 4 | How deep a group stands in place | Under two rows. A third line leaves little to tell the rows apart by |
| 5 | What a group that says nothing does | It has no row. Many schemas put each group in a `sequence` of its own |
| 6 | The names of attributes and text | `@id` and `text()`, as XPath writes them, so that they differ from an element's name |
| 7 | The values of an enumeration on the type's level | A row per value, because a value may have a description. They are chips on each row that uses the type |
| 8 | The order of a chain of extensions | The farthest type first, as a document has the elements |
| 9 | The groups and the attributes on the top level | After the types, so that a file of groups alone is not empty |
| 10 | What a WSDL's top level has after its services | What no service leads to, and the schemas. Nothing of the file is then out of reach, and a file that is half of a service is not empty |
| 11 | Where the address and the binding of a port are | Rows before its operations. The note is one line, and an address is often longer than what is left of it |
| 12 | How a name of two namespaces is told apart | By its namespace in braces on the second one. A prefix may stand for another namespace in each schema |

## Where the code is

| File | What it does |
|---|---|
| `src/SplashTheMusical/Rendering/PlacedMarkup.cs` | Reads the XML with the place of each part |
| `src/SplashTheMusical/Diagrams/Xsd/ComponentReader.cs`, `MarkupProblems.cs` | What the readers of both types share: names, QNames and problems |
| `src/SplashTheMusical/Diagrams/Xsd/XsdReader.cs`, `XsdReader.Types.cs`, `XsdReader.Names.cs` | Read the components, and look up the names |
| `src/SplashTheMusical/Diagrams/Xsd/XsdDocument.cs`, `XsdComponents.cs` | The document and its components |
| `src/SplashTheMusical/Diagrams/Xsd/XsdLevels.cs`, `XsdLevels.Elements.cs` | Map the schema onto levels |
| `src/SplashTheMusical/Diagrams/Xsd/XsdModule.cs` | The module: detects, reads and writes a schema, and gives its levels |
| `src/SplashTheMusical/Diagrams/Wsdl/WsdlReader.cs`, `WsdlComponents.cs`, `WsdlDocument.cs` | Read a WSDL, and hold what it defines |
| `src/SplashTheMusical/Diagrams/Wsdl/WsdlLevels.cs`, `WsdlModule.cs` | Map a WSDL onto levels, and the module of `wsdl` |
