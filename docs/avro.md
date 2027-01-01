# The avro diagram type

STM draws an Avro schema, the JSON of an `.avsc` file, one level at a time. A record's level lists its fields, each with
its type, its default and its doc. A field of a named type opens that type's level, and one whose type is already on the
trail goes back up to it. The frame, the breadcrumbs, the focus, the pages and the animation are those of
[the OpenAPI type](openapi.md).

The type is STM's own. mermaid.js has no such type, so a schema has no oracle and no L-level ledger. Its cases are in
[corpus/avro](../corpus/avro/README.md). The design is ipjohnson/SplashTheMusical#1162, and the rules are those of the
[Avro 1.12 specification](https://avro.apache.org/docs/1.12.0/specification/).

## Contents

- [The module](#the-module)
- [How a schema is known](#how-a-schema-is-known)
- [The levels](#the-levels)
- [A field's row](#a-fields-row)
- [Names](#names)
- [Defaults](#defaults)
- [Problems](#problems)
- [The avro block](#the-avro-block)
- [What is not drawn](#what-is-not-drawn)
- [Decisions](#decisions)
- [Where the code is](#where-the-code-is)

## The module

`Mermaid.CoreModules` does not have this type, so a web page that draws no Avro schema does not load its code. A host
adds `SchemaModules.Avro`, or every module of `SchemaModules.All`. .NET's `stm` and the npm `stm` have all of them.

```csharp
var stm = new Mermaid(modules: [SchemaModules.Avro]);
```

In TypeScript the modules are the exports `avro` and `all` of the subpath `splash-the-musical/schema-modules`. The
package's main entry does not export them, because a bundler keeps a whole class once a page names it. An export that a
page does not import is left out of its bundle.

```ts
import { createMermaid } from 'splash-the-musical';
import { avro } from 'splash-the-musical/schema-modules';

const stm = createMermaid({ modules: [avro] });
```

In Dart they are `SchemaModules.avro` and `SchemaModules.all`, whose unused members the compiler leaves out.

A source of this type in a host without the module is an error at the keyword line that names the module to add.

## How a schema is known

The keyword line `avro` stands before the schema, which starts on the next line. An Avro schema has no key that only a
schema has, so STM does not guess from a document's content.

```
avro
{
  "type": "record",
  "name": "Order",
  "fields": [{ "name": "id", "type": "string" }]
}
```

`stm` gives a file that ends in `.avsc` the keyword line, unless its first line is a keyword line already. A problem's
line is its line in the file, and `stm format` writes the file back without the keyword line.

```bash
stm render order.avsc -o order.svg
stm render order.avsc --focus customer -o customer.svg
```

The schema is JSON with no comments. Its root is a record, an enum, a fixed type, an array, a map, the name of a
primitive type, or a list, which is a union.

## The levels

| Level | Its rows |
|---|---|
| A record | A [row per field](#a-fields-row) |
| An enum | A row per symbol. The symbol an unknown one is read as has the badge `default` |
| A fixed type | `size`, and `logical type` when it has one |
| A union | A row per member, `null` too. A record, an enum or a fixed type opens its level |
| A root that is an array, a map or a primitive type | One row, `items`, `values` or `value` |

The title of a named type's level is its name with its namespace, and its breadcrumb is its name alone. The note is its
`doc`, then its aliases. A union has no name, so its level takes that of the field, such as `Order.payment`.

A focus names a row by its field's name, or a level by its type's name with its namespace. Both of these open the same
level:

```bash
stm render order.avsc --focus customer
stm render order.avsc --focus shop.people.Customer
```

A union's member is named by its type: `payment > Card` for a named type, and `array`, `map` or a primitive type's name
for the others.

## A field's row

| Cell | What it shows |
|---|---|
| Name | The field's name |
| Chips | The symbols of an enum, or of an enum in a union with `null` |
| `= null` | The default, as the schema writes it, on one line and cut after 120 characters |
| `32 bytes` | The size of a fixed type |
| Text | The field's `doc` |
| The badge `order: descending` or `order: ignore` | The field's `order`, unless it is `ascending` |
| The badge `alias: mail` or `aliases: before, old` | The field's `aliases` |
| Type | The type as the table below writes it |

| Type | Schema |
|---|---|
| `long` | A primitive type |
| `long <timestamp-millis>` | A primitive type with a `logicalType` |
| `bytes <decimal(10, 2)>` | A decimal with its precision and scale |
| `Customer`, `shop.people.Customer` | A named type, with its namespace when that is not the namespace of the level's type |
| `Line[]` | An array |
| `map<string>` | A map |
| `User┃null` | A union with `null` of one other type |
| `string \| Card┃null` | Any other union. Its row opens the union's level |

An array or a map opens the level of its items: that of a named type, or of a union.

A field has a logical type only when the schema gives it a valid one. A decimal with no precision, or with a scale above
its precision, shows its base type alone, because the specification tells a reader to
[ignore an invalid logical type](https://avro.apache.org/docs/1.12.0/specification/#logical-types). A name the
specification does not list is shown as it is.

## Names

The reader follows [Names](https://avro.apache.org/docs/1.12.0/specification/#names):

- A name with a dot holds its own namespace, and the key `namespace` is not read then.
- A name with no dot is in the namespace of its key `namespace`, or else in that of the type around it.
- A type is defined where the text first has it. A name used before that is an error.
- A name with no dot that has no type in its namespace is looked up with no namespace, as Avro's Java reader does. That
  is a warning, because the specification does not say it.

A record that names itself, or a type around it, has a row that goes back up. So the trail never grows with a cycle.

## Defaults

A default that is no value of the field's type is a warning. A union's default has one more rule, which differs between
the versions of Avro:

| Avro | The default of a union |
|---|---|
| Up to 1.11 | A value of the union's first member |
| 1.12 | A value of any member |

A default of a later member is a warning that says so, because a reader before 1.12 refuses the schema. The default of
`bytes` and of a fixed type is a string.

## Problems

Every problem has its line and column.

| Severity | What |
|---|---|
| Error | No type, or a type that is not defined before its use. A named type with no `name`, a record with no `fields`, an enum with no `symbols`, a fixed type with no `size`, an array with no `items`, a map with no `values`. A type, a field, a symbol or a union's member that is there twice. A union in a union |
| Warning | A name with a character Avro does not allow, a named type with the name of a primitive type, an `order` that is none of the three, a default that does not fit, a key that is there twice |

An error leaves nothing to draw. A warning leaves the drawing as it is.

## The avro block

The config's `avro` block has the keys `focus`, `width`, `height` and `rows` of
[the openapi block](openapi.md#the-openapi-block). A `drill` step and the presets `tour` and `auto` work as
[on a spec](openapi.md#animation), from the root's level.

## What is not drawn

- The IDL of an `.avdl` file and the protocol of an `.avpr` file are other formats.
- Encoded data, and a schema's fingerprint or canonical form.
- A key the specification does not list, which it allows as metadata, has no row and is no problem.
- A type defined in another file. Its name is not defined, which is an error.
- An Avro payload in an AsyncAPI document. [Its row](asyncapi.md) shows the format's name and opens nothing.

## Decisions

| # | Decision | Choice |
|---|---|---|
| 1 | Where the type is | Outside `Mermaid.CoreModules`, as #1162 asks, so a page that does not add it does not load it |
| 2 | How TypeScript gives the modules | A subpath with an export each. esbuild keeps every member of a class or a namespace that the main entry exports |
| 3 | What makes a document a schema | The keyword line or the file ending alone |
| 4 | A default of a union's later member | A warning, because Avro 1.12 allows it and earlier versions do not |
| 5 | What the specification refuses and a level can show | A warning, so a schema with a fault can still be looked at |
| 6 | `null` in a union | The mark `┃null` that a nullable field has in the other types. The union's own level lists `null` in its place |

## Where the code is

| File | What it does |
|---|---|
| `src/SplashTheMusical/SchemaModules.cs` | The modules a host adds |
| `src/SplashTheMusical/Diagrams/AddedTypes.cs` | Knows the keyword of a type a host adds, and the problem of a missing module. It names no module, so it keeps none in a bundle |
| `src/SplashTheMusical/Diagrams/Avro/AvroReader.cs` | Reads the schema, looks up its names and finds its problems |
| `src/SplashTheMusical/Diagrams/Avro/AvroSchema.cs` | A schema and a field, and the text of a type |
| `src/SplashTheMusical/Diagrams/Avro/AvroLevels.cs` | Maps the schema onto levels |
| `src/SplashTheMusical/Diagrams/Avro/AvroModule.cs` | The module: detects, reads and writes a schema, and gives its levels |
| `src/SplashTheMusical/Schemas/KeywordLine.cs` | Reads the keyword line, for this type and `jsonschema` |
| `tools/packages/ts/schema-modules.ts` | The npm subpath |
