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
