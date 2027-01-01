# The sql diagram type

STM draws the tables of a SQL file as an ER diagram. It reads the `CREATE TABLE` statements of PostgreSQL, MySQL, SQLite
and SQL Server, and what later statements add to those tables. Each table is an entity with a row per column, and each
foreign key is a line whose ends the constraints give. STM connects to no database.

The type is STM's own. mermaid.js has no such type, so a file has no oracle and no L-level ledger. Its cases are in
[corpus/sql](../corpus/sql/README.md). The design is ipjohnson/SplashTheMusical#1165. STM maps the tables onto the
document of an `erDiagram` and draws it with that type's layout, renderer and animation, so the drawing is the one
an ER diagram has in STM: [the enhanced layout](enhanced-diagrams.md#the-er-diagrams-layout), and mermaid.js's drawing in
the look `mermaid`.

## Contents

- [The module](#the-module)
- [How a file is known](#how-a-file-is-known)
- [A table](#a-table)
- [The ends of a line](#the-ends-of-a-line)
- [Names and schemas](#names-and-schemas)
- [The statements that are read](#the-statements-that-are-read)
- [Where the dialects disagree](#where-the-dialects-disagree)
- [Problems](#problems)
- [Config and animation](#config-and-animation)
- [The layout](#the-layout)
- [What is not drawn](#what-is-not-drawn)
- [Decisions](#decisions)
- [Where the code is](#where-the-code-is)

## The module

`Mermaid.CoreModules` does not have this type, so a web page that draws no SQL file does not load its code. A host adds
`SchemaModules.Sql`, or every module of `SchemaModules.All`. .NET's `stm` and the npm `stm` have all of them.

```csharp
var stm = new Mermaid(modules: [SchemaModules.Sql]);
```

In TypeScript the module is the export `sql` of the subpath `splash-the-musical/schema-modules`, and in Dart it is
`SchemaModules.sql`. [docs/avro.md](avro.md#the-module) says why TypeScript has a subpath.

A source of this type in a host without the module is an error at the keyword line that names the module to add.

## How a file is known

The keyword line `sql` stands before the statements, which start on the next line.

```
sql
CREATE TABLE customer (
  id int PRIMARY KEY,
  name text NOT NULL
);
CREATE TABLE orders (
  id int PRIMARY KEY,
  customer_id int NOT NULL REFERENCES customer (id)
);
```

`stm` gives a file that ends in `.sql` the keyword line, unless its first line is a keyword line already. A problem's
line is its line in the file, and `stm format` writes the file back without the keyword line.

```bash
stm render schema.sql -o schema.svg
```

A file may be a whole dump. `pg_dump --schema-only`, `mysqldump --no-data` and SQLite's `.schema` leave out the rows,
which STM skips and which can make a line longer than the 8,000 characters that `ResourceLimits` allows.

## A table

| Cell | What it shows |
|---|---|
| Type | The type as written, with its length and without SQL Server's brackets. One longer than 40 characters, such as an `enum` with many values, is cut. A SQLite column without a type has an empty cell |
| Name | The column's name without its quotes |
| Keys | `PK`, `FK` and `UK`, in that order. Each column of a key of several columns has the key's mark |
| Comment | The column's comment on one line, cut to 60 characters |

A table whose columns the file does not give, such as one made with `AS SELECT`, has its name alone. Names, types and
comments are drawn as they are: a `*`, a `<b>` or a `fa:fa-car` in one is text. The ER renderer has no way to write two `~`
in one cell, so each of them is drawn as `∼`.

## The ends of a line

A foreign key is a line between the table it references and the table that has it. Its label is the names of the key's
columns.

| The end at | Zero or one | The other case |
|---|---|---|
| The referenced table | One of the key's columns may be null, because such a row references nothing | Exactly one |
| The table with the key | The key's columns hold every column of a primary key, a unique constraint or a unique index, because then no two rows reference the same row | Zero or more |

A column of a primary key is never null. A unique constraint on more columns than the foreign key has leaves the end at
zero or more: `UNIQUE (x, y)` lets many rows have one `x`.

The line is solid when every column of the foreign key is in the primary key of its table. ER calls that an identifying
relationship, because a row is then known by the row it references. Any other line is dashed.

- A table whose primary key is two foreign keys stays a table, with a line to each of the two.
- Two foreign keys to one table are two lines.
- A foreign key to its own table is a line from the table to itself.
- A foreign key to a table that the file does not create draws that table with no columns, once.

## Names and schemas

Two names are the same in upper and lower case. A name without a schema is looked up in the schema of the table that
names it, and then in any.

The schema is shown, as `crew.sailor`, when the tables are of more than one. Tables without a schema count as one more.
A name that has a `.` itself then keeps its quotes, as `"v1.log"`. A database before the schema is left out.

## The statements that are read

| Statement | What it gives |
|---|---|
| `CREATE TABLE` | The table, its columns, keys, foreign keys and MySQL's `COMMENT`. `LIKE`, `INHERITS` and `PARTITION OF` take the columns of the other table |
| `ALTER TABLE … ADD` | A column, a key or a foreign key |
| `CREATE UNIQUE INDEX` | A unique key. An index on an expression gives none, and one with a condition gives none unless the condition only says that its columns are not null |
| `COMMENT ON COLUMN` | The column's comment |

Every other statement is skipped to its end. SQLite's own `sqlite_` tables are left out. `pg_dump` writes each partition
as a table, and so it is drawn as one.

## Where the dialects disagree

STM does not ask for the dialect. Where two of them read the same text in different ways, it does this:

| Text | How it is read |
|---|---|
| The end of a statement | At its `;`, a line `GO`, the delimiter that MySQL's `DELIMITER` sets, or a line that starts the next statement, because SQL Server needs no `;` |
| The body of a routine or a trigger | To the `GO` or the delimiter in a file that has one, and else to the `;` after the `END` of its `BEGIN` |
| A backslash in a string | An escape in PostgreSQL's `E'…'` and in a MySQL file. A file is MySQL's when the first word in it that only one dialect has is MySQL's, such as `/*!`, `ENGINE=` or `AUTO_INCREMENT` |
| `/*` in a comment | It opens a comment in the comment, as in PostgreSQL and SQL Server. When the comment then has no end, it ends at the first `*/`, as in MySQL and SQLite |
| `/*! … */` | A comment. A dump has no table in one |
| `[` | PostgreSQL's array right after a name, and elsewhere the start of a name |
| `'…'` and `"…"` where a name stands | A name, because SQLite's `.dump` writes some that way |
| The rows after `COPY … FROM stdin` | Skipped to the line `\.` |

SQLite takes `like`, `with` and `end` as names without quotes, and STM may not. Quotes around such a name help.

The rules are from the manuals of [PostgreSQL](https://www.postgresql.org/docs/17/sql-createtable.html),
[MySQL](https://dev.mysql.com/doc/refman/8.4/en/create-table.html),
[SQLite](https://www.sqlite.org/lang_createtable.html) and
[SQL Server](https://learn.microsoft.com/en-us/sql/t-sql/statements/create-table-transact-sql).

## Problems

Every problem has its line and column.

| Severity | What |
|---|---|
| Error | A file that gives no table |
| Warning | A `CREATE TABLE` that cannot be read. The text names the token in the way, and the other tables are drawn |
| Warning | An `ALTER TABLE … ADD`, a `LIKE`, an `INHERITS` or a `PARTITION OF` of a table that the file does not create before it |
| Warning | A table that is created twice, of which the first is drawn |
| Warning | A string, a comment or the body of a routine without its end |

## Config and animation

The type has no config block of its own. The config's `er` block and its `layout` work as on an `erDiagram`, where the
enhanced layout reads `nodeSpacing`, `rankSpacing` and `useMaxWidth` of the block. So does an
`%%{init}%%` directive above the keyword line, whose `config` key is the `er` block.

Front matter with an [`animation:` block](animation.md) goes before the keyword line. A step names a table by its name as
drawn, and a line by its two tables, the referenced one first:

```
---
title: A bakery
animation:
  steps:
    - label: A customer places an order
      show: [customer, customer -> orders]
---
sql
CREATE TABLE customer (id int PRIMARY KEY);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int REFERENCES customer);
```

`auto` plays `build`, as on an `erDiagram`. A table plays as its card, and a dot runs along the line to the column's row.

## The layout

[The ER diagram's enhanced layout](enhanced-diagrams.md#the-er-diagrams-layout) draws the tables in every look but `mermaid`. A
line's label is its foreign key's column, so each line of one column ends at that column's row. The line of a key of several
columns ends at the card. A host goes back to mermaid.js's drawing with the look `mermaid`. A SQL comment is no annotation,
so a file says nothing more than its statements do.

## What is not drawn

- Views, triggers, procedures and functions.
- What `DROP` takes away, and a change of `ALTER TABLE` to a column that is there.
- A table's own comment, a column's default and its checks, and the actions of a foreign key, such as `ON DELETE`.
- `NOT NULL` of a column that is in no foreign key.
- SQL Server's comments, which are `MS_Description` properties.

## Decisions

| # | Decision | Choice |
|---|---|---|
| 1 | Where the type is | Outside `Mermaid.CoreModules`, as [avro](avro.md) is |
| 2 | The config block | `er`, so a host's settings for ER diagrams apply to both |
| 3 | A table that joins two others | A table, because it may have columns of its own and the file says it is one |
| 4 | A table the file does not create | An entity without columns, and no warning, because a file is often a part of a schema |
| 5 | Solid and dashed lines | ER's own distinction, which a primary key decides |
| 6 | A file without a table | An error, because there is nothing to draw |
| 7 | Long types and comments | Cut, because an entity has no second line and one long text would widen the whole table |

## Where the code is

| File | What it does |
|---|---|
| `src/SplashTheMusical/Diagrams/Sql/SqlLexer.cs` | Reads the tokens of the four dialects |
| `src/SplashTheMusical/Diagrams/Sql/SqlReader.cs`, `SqlReader.Tables.cs` | Read the statements about tables and skip the others |
| `src/SplashTheMusical/Diagrams/Sql/SqlTables.cs` | A table with its columns and keys |
| `src/SplashTheMusical/Diagrams/Sql/SqlEntities.cs` | Maps the tables onto an `ErDocument` |
| `src/SplashTheMusical/Diagrams/Sql/SqlDocument.cs`, `SqlModule.cs` | The document, and the module, which draws it with `ErModule` |
