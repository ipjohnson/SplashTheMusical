# The jsonschema diagram type

STM draws a JSON Schema, in JSON or YAML, one level at a time. The top level lists the fields of the root schema. A
field that references a schema opens that schema's level, and one that references a schema already on the trail goes
back up to it. The frame, the breadcrumbs, the focus, the pages and the animation are those of
[the OpenAPI type](openapi.md), whose schema levels this type shares.

The type is STM's own. mermaid.js has no such type, so a schema has no oracle and no L-level ledger. Its cases are in
[corpus/jsonschema](../corpus/jsonschema/README.md). The design is ipjohnson/SplashTheMusical#1159.

## Contents

- [How a schema is known](#how-a-schema-is-known)
- [The levels](#the-levels)
- [A field's row](#a-fields-row)
- [Constraints that a row cuts](#constraints-that-a-row-cuts)
- [Rows of other keywords](#rows-of-other-keywords)
- [References](#references)
- [The drafts](#the-drafts)
- [The jsonschema block](#the-jsonschema-block)
- [The form of a schema](#the-form-of-a-schema)
- [What is not drawn](#what-is-not-drawn)
- [Decisions](#decisions)
- [Where the code is](#where-the-code-is)

## How a schema is known

A document is a schema when its top level has the key `$schema` and the key's value is an address of json-schema.org,
such as `http://json-schema.org/draft-07/schema#`. The address starts with `http://` or `https://`, and the `#` at its
end may be left out. The key may stand anywhere in the top level.

A config file whose `$schema` names the schema of its own tool, such as `https://tool.example/config.schema.json`, is no
schema, whatever the file's name. Neither is a document whose `$schema` is below the top level. `stm render` draws both
as [data documents](data-documents.md).

The keyword line `jsonschema` makes any document a schema, for one with no `$schema` or with a meta-schema of your own:

```yaml
jsonschema
title: Shelf
properties:
  books: { type: array, items: { type: string } }
```

The keyword lines `json` and `yaml` draw a schema as a data document. A YAML schema that starts with `---` needs front
matter or the keyword line before it, because Mermaid reads a first `---` as the start of front matter.

`stm` reads a file by its content first. A `.json`, `.yaml` or `.yml` file that is a schema draws as one. So does a file
that ends in `.schema.json` or `.schema.yaml` and has no `$schema` at its top level. `.schema.yml` is not such an
ending, because Drupal's modules describe their config in files of that name. A `.yaml` file that starts with front
matter is a stream of YAML documents to `stm`, as it is for an OpenAPI spec, so a schema with front matter goes in a
`.mmd` file or a fence.

```bash
stm render user.schema.json -o user.svg
stm render user.schema.json --focus address -o address.svg
```

## The levels

| Level | Its rows |
|---|---|
| The root | The fields of the root schema, then a row `$defs` or `definitions` that opens the definitions, with their number. A root that describes nothing lists the definitions themselves. |
| The definitions | A row per schema, with its type, its constraints and its description. |
| A schema | A row per field, then the rows of [other keywords](#rows-of-other-keywords). |
| An array's items | The items' own fields, when the items are one inline object. Otherwise a row `value` when the array has constraints, a row per place of a tuple, from `0`, and the rows `items` and `contains`. |
| A schema with no fields | One row `value` with its type and constraints, or a row per value of its `enum`. |
| A field whose row cuts its constraints | The [constraints whole](#constraints-that-a-row-cuts). |

The root's title is its `title`, or else the file name of its `$id`, or else `root`. Its note is its `description`.

## A field's row

A row has the cells of [an OpenAPI schema's](openapi.md#schema-levels), and these:

| Cell | When |
|---|---|
| Constraints, before the description | The schema bounds the value. `minimum`, `maximum`, `exclusiveMinimum` and `exclusiveMaximum` read `≥ 0`, `> 0, ≤ 500` or `0 to 100`. Lengths read `1 to 80 chars`, `≤ 5 items` or `≥ 1 field`. `multipleOf` reads `multiple of 0.01`, `uniqueItems` reads `unique`, and a `pattern` stands between slashes, cut after 32 characters. |
| `each ≤ 64 chars` after an array's own constraints | The items have constraints. Items that are a `$ref` to a schema show theirs on that schema's level. |
| `needs due` | `dependentRequired`, or a list in `dependencies`, requires `due` when the field is there. |
| A type list, such as `integer \| string` | `type` is a list. A `null` in it is the mark `┃null`. |
| A tuple, such as `[number, number]` | The array describes its first items one by one. |
| `any` and `never` | The schema is `true`, or says nothing of its value, and the schema is `false`. |
| The badge `external` | The `$ref` leaves the document. |

The `title` of a schema stands in for a missing `description`. The renderer cuts a row's text with `…` where it has no
room, so a long description gives way before the constraints do.

## Constraints that a row cuts

A field that opens nothing else opens a level of its own when its row cuts its constraints, because a `pattern` is
longer than 32 characters or because the frame has no room for them. A field whose constraints fit opens nothing. So a
field may open a level in a narrow frame and none in a wide one. The same holds for a member such as `or`, a condition
such as `not`, and a field whose list after `needs` is cut.

| Row of the level | When |
|---|---|
| `value` | Always. It has the type and, when they fit, all constraints with the whole `pattern`. |
| `minLength`, `pattern` and the other keywords, each with its value | The row `value` has no room for the constraints. A `pattern` longer than a row goes on in the rows after it, which have no name, and it has no slashes. |
| `items` | The field is an array. The row shows the constraints of the items whole when they fit, and opens its own level when not. |
| `needs` | A row per field that this one needs, when its row shows such a list. |

The level of an array with constraints of its own starts with the row `value` too, and so does that of a named schema
with a `pattern`. A `pattern` of more than 32 characters beside a `$ref` gives the field a level with the pattern and
the `$ref` as an `and` row, from draft 2019-09 on. Any other row that opens a schema keeps opening that schema when a
narrow frame or a long name cuts its constraints.

The room is measured in the default font, so that a schema has the same levels in every look. A `fontFamily` of your own
that is wider may cut a row that opens nothing.

## Rows of other keywords

| Row | Keyword |
|---|---|
| `/^x-/` | A pattern of `patternProperties`. |
| `additionalProperties`, `unevaluatedProperties`, `propertyNames` | The keyword's schema. The value `true` or `false` has no row. |
| `and`, `or`, `and/or` | A member of `allOf`, `oneOf` or `anyOf`, as in OpenAPI. |
| `if`, `then`, `else` | The keyword's schema. `then` and `else` with no `if` mean nothing and have no row. |
| `if due` | A schema of `dependentSchemas`, or of `dependencies`, that applies when `due` is there. |
| `not` | The keyword's schema. |

A row of a member or a condition says what it asks of a field it names: `method = card` for a `const`, `requires card`
for a required field and `without card` for a forbidden one. A second `if` of a level has the key `if 2` in a focus.

A field that `required` lists and the schema does not describe has a row of its own, with `*` and no type.

The switch of a level with fields has the filters `required` and `all`. The rows of other keywords show under both.

## References

`SchemaResolver` follows a `$ref` as the draft says: against the nearest `$id`, to an anchor, or by a JSON pointer. It
makes no request. A `$ref` to a schema that has an `$id` in the document finds it there.

- A `$ref` to another file or address is a warning at its line. Its row has the badge `external` and opens nothing.
- A `$ref` that points to nothing in the document is an error at its line, and so is a chain of `$ref` with no end.
- `$dynamicRef` and `$recursiveRef` open the schema they name in this document. STM does not follow the dynamic scope.
- A `$ref` to a schema that is not in the definitions is named by the fields on the way to it, such as
  `order.customer`.

## The drafts

STM reads drafts 4, 6, 7, 2019-09 and 2020-12. `$schema` names the draft, and a schema without one is read as 2020-12.
An address of json-schema.org that names another draft is a warning, and the schema is read as 2020-12.

| What differs | Drafts 4, 6 and 7 | Drafts 2019-09 and 2020-12 |
|---|---|---|
| The base address | `id` in draft 4, `$id` in 6 and 7 | `$id` |
| An anchor | `id` or `$id` with the value `#name` | `$anchor` |
| Keywords beside a `$ref` | Ignored, apart from `title` and `description` | They apply. Fields beside it make a level of their own, with the `$ref` as an `and` row. |

The other differences are read in every draft, because no draft gives the older form another meaning: `definitions` and
`$defs`, `items` as a list and `prefixItems`, `dependencies` and its two successors, and an `exclusiveMinimum` that is a
boolean or a number.

## The jsonschema block

The config's `jsonschema` block has the keys `focus`, `width`, `height` and `rows` of
[the openapi block](openapi.md#the-openapi-block). A `drill` step and the presets `tour` and `auto` work as
[on a spec](openapi.md#animation), from the root's level.

## The form of a schema

`stm mockup --from-schema` and `Mockup.FromSchema` write the form that a schema describes as the source of a
[mockup](mockup.md#from-a-schema). They read the schema with this type's reader, and `--focus` names one inside it.

## What is not drawn

A keyword with no drawing of its own is left out, and is no problem. So `default`, `examples`, `$comment`,
`contentEncoding`, `contentMediaType`, `minContains` and keywords of a vocabulary of your own have no row. A keyword
whose value has the wrong kind is taken as missing. STM does not validate a schema against its meta-schema.

A schema split over files is out of scope, and so are cards of schemas joined by lines.

## Decisions

| # | Decision | Choice |
|---|---|---|
| 1 | What makes a document a schema | A top-level `$schema` with an address of json-schema.org, as #1159 asks |
| 2 | A `$ref` out of the document | A warning with a badge on its row, as #1159 asks. In an OpenAPI spec it is an error |
| 3 | A `$ref` to nothing in the document | An error, as in an OpenAPI spec, because the document is wrong |
| 4 | Where constraints go | Before the description, because the renderer cuts a row's text at its end |
| 5 | A keyword line | `jsonschema`, so a fence can hold a schema without `$schema` |
| 6 | The constraints of an array's items | On the array's row after `each`, so a reader opens nothing to see them |

## Where the code is

| File | What it does |
|---|---|
| `src/SplashTheMusical/Diagrams/JsonSchema/JsonSchemaDetector.cs` | Knows a schema by its `$schema` |
| `src/SplashTheMusical/Diagrams/JsonSchema/JsonSchemaReader.cs` | Reads the keyword line, the document and the draft into a `JsonSchemaDocument` |
| `src/SplashTheMusical/Diagrams/JsonSchema/JsonSchemaLevels.cs` | Maps the root and the definitions onto levels |
| `src/SplashTheMusical/Diagrams/JsonSchema/JsonSchemaModule.cs` | The module: detects, reads and writes a schema, and gives its levels |
| `src/SplashTheMusical/Schemas/SchemaResolver.cs` | Resolves each `$ref` by its draft's rules, into a `ResolvedSchema` whose every `$ref` is a JSON pointer |
| `src/SplashTheMusical/Schemas/SchemaUri.cs` | Resolves an address against its base, by RFC 3986 |
| `src/SplashTheMusical/Schemas/SchemaKeywords.cs` | Reads the keywords of one schema: its types, its items, its constraints and what it asks of a field |
| `src/SplashTheMusical/Schemas/SchemaLevels.JsonSchema.cs` | The rows that a JSON Schema has and an OpenAPI schema has not |
| `src/SplashTheMusical/Schemas/SchemaSource.cs`, `DocumentKey.cs` | Read a schema document with the place of each value, and find a top-level key, for each schema type |
