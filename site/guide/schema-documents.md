# Schema documents

STM draws some schema documents as they are, with no Mermaid around them. A drawing shows one level of the document in
a frame of fixed size, under breadcrumbs that show the way down to it. A long list pages, so a large document never
becomes a large drawing. In a viewer such as `<stm-diagram>` a click on a row opens its level.

`--focus` names the level `stm render` draws, and `RenderOptions.Focus` names it for a host. A focus is a trail of rows
with `>` between them. One that names no level is a warning, and the top level is drawn.

## AsyncAPI

STM draws an AsyncAPI 3.x document in YAML or JSON. It is known by its first key, `asyncapi`.

```yaml
asyncapi: 3.0.0
info:
  title: Shop events
  version: 1.4.0
channels:
  orderPlaced:
    address: shop.orders.{region}.placed
    messages:
      OrderPlaced:
        payload:
          type: object
          properties:
            id: { type: string }
operations:
  announceOrder:
    action: send
    channel:
      $ref: '#/channels/orderPlaced'
```

```console
$ stm render events.asyncapi.yaml -o channels.svg
$ stm render events.asyncapi.yaml --focus 'orderPlaced > announceOrder > OrderPlaced > payload' -o order.svg
```

The top level lists the channels by address, with a `send` or `receive` chip for what the application does there. A
channel opens to its operations, messages and parameters. A message opens to its payload, headers, content type and
correlation id, and the payload to its fields. A focus names a channel by its name in the document, such as
`orderPlaced`, and not by its address.

A payload in another schema format, such as Avro, shows the format's name and opens nothing. A `$ref` to another file is
an error that names the file.

[docs/asyncapi.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/asyncapi.md) describes each level and
the config's `asyncapi` block.

## JSON Schema

STM draws a JSON Schema of draft 4, 6, 7, 2019-09 or 2020-12, in JSON or YAML. It is known by its top-level `$schema`,
whose value is an address of json-schema.org.

```json
{
  "$schema": "https://json-schema.org/draft/2020-12/schema",
  "title": "User",
  "type": "object",
  "required": ["email", "address"],
  "properties": {
    "email": { "type": "string", "format": "email", "maxLength": 254 },
    "address": { "$ref": "#/$defs/Address" }
  },
  "$defs": {
    "Address": {
      "type": "object",
      "properties": { "street": { "type": "string" }, "city": { "type": "string" } }
    }
  }
}
```

```console
$ stm render user.schema.json -o user.svg
$ stm render user.schema.json --focus address -o address.svg
```

The top level lists the root's fields, each with its type and its constraints in short form, such as `≤ 254 chars`, and
for an array those of its items, such as `each ≤ 64 chars`. A field whose row cuts a long `pattern` opens a level that
shows it whole. A field with a `$ref` opens the schema it names, and a `$ref` back to a schema above goes back up to it.
The row `$defs` or `definitions` opens the list of the definitions.

A config file whose `$schema` names the schema of its own tool is no JSON Schema, and `stm render` draws it as a data
document, whatever the file's name. A schema with no `$schema` needs the line `jsonschema` before it, or a file name
that ends in `.schema.json` or `.schema.yaml`. A `$ref` to another file is a warning, and its row opens nothing.

`Mockup.FromSchema` writes the form that a schema describes as the source of a
[mockup](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup.md#from-a-json-schema), which you can edit.

[docs/json-schema.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/json-schema.md) describes each row,
what differs between the drafts and the config's `jsonschema` block.
