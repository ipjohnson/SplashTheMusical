# SQL corpus

The cases of the diagram type `sql`, STM's own, which draws the tables of a SQL file as an ER diagram. STM reads the
type and does not draw it yet. mermaid.js has no such type, so a case has no oracle files, and the conformance harness,
which reads `.mmd` cases, does not read these. Every schema is written for this corpus. A `.sql` file is read after the
keyword line `sql`.

Each file is a whole dump of one dialect, with rows, views, triggers and routines between its tables. Strings and
comments in it hold semicolons, quotes, `GO` and `CREATE TABLE`.

| File | What it is |
|---|---|
| `library.sql` | PostgreSQL 17, written by `pg_dump`: a partitioned table and a partition, `INHERITS`, `COPY` rows, dollar quotes, a `BEGIN ATOMIC` body, a rule, and keys and comments in statements of their own. The key of its `\restrict` lines is replaced with a word |
| `shop.sql` | MySQL 8.4, written by `mysqldump --routines --events --triggers`: `/*! */` comments, `DELIMITER`, backslash escapes, generated columns and comments in the tables |
| `garden.sql` | SQLite 3.54, written by `sqlite3 .dump`: each way to quote a name, columns without a type, the tables of an `fts5` index, and a trigger with a `CASE` |
| `museum.sql` | SQL Server, written by hand in the form of the Generate Scripts task of SQL Server Management Studio: `GO`, names in brackets, computed columns, keys with options, a nested comment and a filtered index |

`SqlReaderTests` in `tests/SplashTheMusical.Tests/Sql` holds what STM reads of each case.
