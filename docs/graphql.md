# The graphql diagram type

STM draws a GraphQL schema, the text of a `.graphql`, `.graphqls` or `.gql` file, one level at a time. The top level lists
the types that queries, mutations and subscriptions start from, and then the other types. A type lists its fields. A field
with arguments opens a level of them and of the type it returns, and any other field opens its type. A type that is
already on the trail goes back up to it. The frame, the breadcrumbs, the focus, the pages and the animation are those of
[the OpenAPI type](openapi.md).

The type is STM's own. mermaid.js has no such type, so a schema has no oracle and no L-level ledger. Its cases are in
[corpus/graphql](../corpus/graphql/README.md). The design is ipjohnson/SplashTheMusical#1163, and the rules are those of
the [GraphQL specification of September 2026](https://spec.graphql.org/September2026/).

## Contents

- [The module](#the-module)
- [How a schema is known](#how-a-schema-is-known)
- [The levels](#the-levels)
- [A field's row](#a-fields-row)
- [Operations](#operations)
- [Extensions](#extensions)
- [Names with no definition](#names-with-no-definition)
- [Problems](#problems)
- [The graphql block](#the-graphql-block)
- [What is not drawn](#what-is-not-drawn)
- [Decisions](#decisions)
- [Where the code is](#where-the-code-is)

## The module

`Mermaid.CoreModules` does not have this type, so a web page that draws no GraphQL schema does not load its code. A host
adds `SchemaModules.GraphQL`, or every module of `SchemaModules.All`. .NET's `stm` and the npm `stm` have all of them.

```csharp
var stm = new Mermaid(modules: [SchemaModules.GraphQL]);
```

In TypeScript the module is the export `graphQL` of the subpath `splash-the-musical/schema-modules`, and in Dart it is
`SchemaModules.graphQL`. [docs/avro.md](avro.md#the-module) says why TypeScript has a subpath.

A source of this type in a host without the module is an error at the keyword line that names the module to add.

## How a schema is known

The keyword line `graphql` stands before the schema, which starts on the next line.

```
graphql
type Query {
  order(id: ID!): Order
}

type Order {
  id: ID!
}
```

`stm` gives a file that ends in `.graphql`, `.graphqls` or `.gql` the keyword line, unless its first line is a keyword
line already. A problem's line is its line in the file, and `stm format` writes the file back without the keyword line.

```bash
stm render shop.graphql -o shop.svg
stm render shop.graphql --focus 'Query > order' -o order.svg
stm render shop.graphql --focus Order -o type.svg
```

## The levels

| Level | Its rows |
|---|---|
| The top level | The types of the [operations](#operations), then every other type by its kind: types, interfaces, unions, inputs, enums, scalars and directives. Each has its kind, its number of fields, values or members, and its description |
| A type | A [row per field](#a-fields-row), then `implements Node` for each interface |
| An interface | The same, then `implemented by Order` for each type and interface that implements it |
| A field with arguments | A row per argument, then `returns`, which opens the type the field returns |
| An input | A row per field |
| A union | A row per member |
| An enum | A row per value |
| A scalar with directives | A row per directive, such as `@specifiedBy` with its `url`. A scalar with none has no level, because its row shows all of it |
| A directive, such as `@key` | A row per argument, then `on OBJECT` for each place it may stand |

A level's note is the first line of the description, then the directives applied to the type, such as
`@key(fields: "id")`. The note of a directive that may stand more than once starts with `repeatable`.

A focus names a row by its name, or a level by the name of its type. Both of these open `Order` after `order`:

```bash
stm render shop.graphql --focus 'Query > order > returns'
stm render shop.graphql --focus 'Query > order > Order'
```

Types may name each other, as an order has a customer and a customer has orders. A viewer's click on a type that is on
the trail goes back up to it, so each type is on the trail once at most, and the trail never grows with a cycle.

## A field's row

| Cell | What it shows |
|---|---|
| Name | The field's name, struck through when it is `@deprecated` |
| Blue chips | The names of its arguments |
| Grey chips | The values of an enum, on a field with no arguments, an argument or an input's field |
| `= 10` | The default of an argument or an input's field, on one line and cut after 120 characters |
| `Deprecated: Use id` | The reason of `@deprecated`, or `No longer supported`, the specification's default |
| Text | The first line of the description |
| A badge, such as `@auth(role: ADMIN)` | Each other directive. One longer than 24 characters is cut, as `@auth(…)` |
| The badge `not defined` | [No definition](#names-with-no-definition) gives the type |
| Type | The type as it is written, such as `[Order!]!` |

A chip with the name of its own row, as in `rooms(rooms: [Room!])`, reads `rooms:`.

## Operations

`schema { query: Catalogue }` names the types the operations start from. Without it, they are the types `Query`,
`Mutation` and `Subscription`, as [Root Operation Types](https://spec.graphql.org/September2026/#sec-Root-Operation-Types)
says. With it, a type named `Query` that it does not name is an ordinary type. `extend schema` alone, which a federated
schema uses for its `@link`, leaves the names as they are.

## Extensions

Each `extend` is merged into what it extends, in the order of the text, and may stand before it. An extension adds
fields, values, members, interfaces and directives. The fields of the definition come first.

| Case | What is drawn |
|---|---|
| An extension of a type with no definition | What the extensions give, with a warning |
| An extension of another kind than the definition | Nothing of the extension, with a warning |
| A second definition of a name | The first, with a warning |
| A field, an argument, a value, a member or an interface that is there already | The first, with a warning |

## Names with no definition

A schema is often split over files, and STM reads one. So a type that the source does not define is a warning, at the
first place that names it. Each row of it has the badge `not defined` and opens nothing. The scalars `Int`, `Float`,
`String`, `Boolean` and `ID` and the names that start with `__` are GraphQL's own.

A directive with no definition is no problem, because the tools that read a directive such as `@key` define it.

## Problems

Every problem has its line and column.

| Severity | What |
|---|---|
| Error | What the grammar refuses, one for each definition. A query, a mutation, a subscription or a fragment, which are no part of a schema |
| Warning | What [Extensions](#extensions) and [Names with no definition](#names-with-no-definition) list |

An error leaves nothing to draw. The specification has rules that STM does not check, such as that a type has each field
of its interfaces.

## The graphql block

The config's `graphql` block has the keys `focus`, `width`, `height` and `rows` of
[the openapi block](openapi.md#the-openapi-block). A `drill` step and the presets `tour` and `auto` work as
[on a spec](openapi.md#animation), from the top level.

## What is not drawn

- Queries and fragments. A file of them is an error that says so.
- The JSON that an introspection query gives.
- What a federation's directives mean. They are shown as any directive is.
- A type of another file.
- Every line of a description but the first.

## Decisions

| # | Decision | Choice |
|---|---|---|
| 1 | Where the type is | Outside `Mermaid.CoreModules`, as [avro](avro.md) is |
| 2 | What a field with arguments opens | A level of its own, because the arguments and the type it returns both open levels |
| 3 | The row of the return type | `returns`. When an argument has that name, the focus of the row is `returns Order` |
| 4 | Interfaces and their implementers | Rows whose names hold a space, which no field's name does |
| 5 | How often a name with no definition warns | Once, at its first use. Its badge is on every row |
| 6 | What the specification refuses and a level can show | A warning, so a schema with a fault can still be looked at |
| 7 | The order of the top level | The operations, then by kind, and by the text within a kind |

## Where the code is

| File | What it does |
|---|---|
| `src/SplashTheMusical/Diagrams/GraphQL/GraphQLLexer.cs`, `GraphQLStrings.cs` | Read the tokens and the values of strings |
| `src/SplashTheMusical/Diagrams/GraphQL/GraphQLReader.cs` | Reads the definitions and finds what the grammar refuses |
| `src/SplashTheMusical/Diagrams/GraphQL/GraphQLDocument.cs` | The document and its definitions |
| `src/SplashTheMusical/Diagrams/GraphQL/GraphQLSchema.cs` | Merges the extensions, finds the operations and gives the warnings |
| `src/SplashTheMusical/Diagrams/GraphQL/GraphQLLevels.cs` | Maps the schema onto levels |
| `src/SplashTheMusical/Diagrams/GraphQL/GraphQLModule.cs` | The module: detects, reads and writes a schema, and gives its levels |
