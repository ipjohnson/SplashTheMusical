# Schema documents

STM draws some schema documents as they are, with no Mermaid around them. A [SQL](#sql) file is drawn whole, as an ER
diagram. A drawing of any other shows one level of the document in
a frame of fixed size, under breadcrumbs that show the way down to it. A long list pages, so a large document never
becomes a large drawing. In a viewer such as `<stm-diagram>` a click on a row opens its level.

`--focus` names the level `stm render` draws, and `RenderOptions.Focus` names it for a host. A focus is a trail of rows
with `>` between them. One that names no level is a warning, and the top level is drawn.

## AsyncAPI

STM draws an AsyncAPI 2.x or 3.x document in YAML or JSON. It is known by its first key, `asyncapi`, so the file needs
no change and any name ending in `.yaml`, `.yml` or `.json` will do. Save this one as `events.asyncapi.yaml`, or use one
of your own:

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
            customer:
              type: object
              properties:
                name: { type: string }
operations:
  announceOrder:
    action: send
    channel:
      $ref: '#/channels/orderPlaced'
```

[`stm`](/guide/cli#install) draws the top level, which lists the channels by address. A green `send` chip or a blue
`receive` chip says what the application does on each:

```console
$ stm render events.asyncapi.yaml -o channels.svg
```

To go down a level, give `--focus` the name of a row, then `>` and the name of a row of that level:

```console
$ stm render events.asyncapi.yaml --focus 'orderPlaced' -o channel.svg
$ stm render events.asyncapi.yaml --focus 'orderPlaced > announceOrder' -o operation.svg
$ stm render events.asyncapi.yaml --focus 'orderPlaced > announceOrder > OrderPlaced' -o message.svg
$ stm render events.asyncapi.yaml --focus 'orderPlaced > announceOrder > OrderPlaced > payload' -o payload.svg
$ stm render events.asyncapi.yaml --focus 'orderPlaced > announceOrder > OrderPlaced > payload > customer' -o customer.svg
```

| Level | Its rows, whose names go in a focus |
|---|---|
| A channel | Its operations, then `messages` and `parameters`, which each open a list |
| An operation | Its messages, then `reply` when it has one |
| A message | `payload` and `headers`, which open their fields, then its content type and correlation id |
| A payload | Its fields. A field that is an object, or a `$ref` to one, opens |

A channel's name in a focus is its key under `channels`. In 3.x that is a name such as `orderPlaced`, and the drawing
shows its address. In 2.x the key is the address, so the focus starts with it, as in
`'shop.orders.{region}.placed > announceOrder'`.

### A document of 2.x

AsyncAPI 2.x writes `publish` and `subscribe` from the side of the application's clients. STM draws what the application
does, so `publish` has the chip `receive` and `subscribe` has the chip `send`. The same API draws the same chips in
either version. This is the channel above in 2.6, without the customer:

```yaml
asyncapi: 2.6.0
info:
  title: Shop events
  version: 1.4.0
channels:
  shop.orders.{region}.placed:
    subscribe:
      operationId: announceOrder
      message:
        messageId: OrderPlaced
        payload:
          type: object
          properties:
            id: { type: string }
```

An operation is named by its `operationId`, or else `publish` or `subscribe`. A message is named by its `messageId`, or
else by its name in `components.messages` or its `name`. Each message of a `oneOf` is a row.

### Drill without the command

[`<stm-diagram>` and `StmDiagram`](/guide/getting-started) draw the same source, and a click on a row opens its level. A
click on a breadcrumb goes back up. In C#, `RenderOptions.Focus` takes the same trail as `--focus`.

Front matter before the document sets the level a drawing shows, or plays a walk through several of them. Put these
lines before the document of 3.0 above and save it as `events.mmd`, because `stm` reads a `.yaml` file with front matter
as two YAML documents:

```yaml
---
animation:
  steps:
    - drill: orderPlaced
    - drill: orderPlaced > announceOrder
    - drill: orderPlaced > announceOrder > OrderPlaced
---
```

```console
$ stm render events.mmd -o events.svg
```

The [playground](/playground)'s AsyncAPI example is such a walk, and its editor takes a document of your own too.

### What STM does not read

A payload in another schema format, such as Avro, shows the format's name and opens nothing. A `$ref` to another file is
an error that names the file. A version other than 2.x and 3.x is an error too.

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

[docs/json-schema.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/json-schema.md) describes each row,
what differs between the drafts and the config's `jsonschema` block.

## A form from a schema

`stm mockup --from-schema` writes the form a schema describes as the source of a mockup, a picture of a screen that you
can edit. It takes a JSON Schema, or an OpenAPI 3.0 or 3.1 spec. Save this spec as `shop.yaml`:

```yaml
openapi: 3.1.0
info:
  title: Shop API
  version: 1.0.0
paths:
  /orders:
    post:
      summary: Place an order
      requestBody:
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/NewOrder'
components:
  schemas:
    NewOrder:
      type: object
      required: [email]
      properties:
        email:
          type: string
          format: email
          description: The receipt goes here
        delivery:
          type: string
          enum: [standard, express, pickup]
          default: standard
        address:
          type: object
          required: [street, city]
          properties:
            street: { type: string }
            city: { type: string }
        giftNote: { type: string, maxLength: 200 }
```

`--focus` names a request body, with the same trail as `stm render`. Then draw the mockup:

```console
$ stm mockup --from-schema shop.yaml --focus '/orders > POST > body' > order.mockup
$ stm render order.mockup -o order.svg
```

![The form New order: a required Email with its help text, a Delivery select that shows standard, a fieldset Address with a required Street and City, a Gift note and the button Submit](../../docs/mockup/form.png)

Without `--focus`, the command lists the bodies of the spec and exits with 1:

```console
$ stm mockup --from-schema shop.yaml
shop.yaml: error Source: An OpenAPI spec holds many schemas, so its form needs a focus that names a body or a schema. The bodies with a form are:
  '/orders > POST > body'
```

A JSON Schema needs no `--focus`, and the form is of its root. `--focus` names a schema inside it, such as the address of
the schema above:

```console
$ stm mockup --from-schema user.schema.json > user.mockup
$ stm mockup --from-schema user.schema.json --focus address --width 360 > address.mockup
```

A `default`, or else the first of `examples`, is a field's value, and STM makes up no other. `readOnly` fields are left
out. `Mockup.FromSchema` is the same conversion for a host.
[docs/mockup.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mockup.md#from-a-schema) says what each
kind of schema becomes.

## Avro

STM draws an Avro schema, the JSON of an `.avsc` file. Save this one as `order.avsc`:

```json
{
  "type": "record",
  "name": "Order",
  "namespace": "shop.orders",
  "doc": "An order of the shop",
  "fields": [
    { "name": "id", "type": { "type": "string", "logicalType": "uuid" } },
    { "name": "placedAt", "type": { "type": "long", "logicalType": "timestamp-millis" } },
    {
      "name": "customer",
      "type": {
        "type": "record",
        "name": "Customer",
        "namespace": "shop.people",
        "fields": [
          { "name": "name", "type": "string" },
          { "name": "email", "type": ["null", "string"], "default": null }
        ]
      }
    },
    { "name": "status", "type": { "type": "enum", "name": "Status", "symbols": ["OPEN", "PAID", "SENT"] }, "default": "OPEN" },
    { "name": "giftTo", "type": ["null", "shop.people.Customer"], "default": null }
  ]
}
```

```console
$ stm render order.avsc -o order.svg
$ stm render order.avsc --focus customer -o customer.svg
$ stm render order.avsc --focus shop.people.Customer -o customer.svg
```

The top level lists the record's fields, each with its type, its default after `=` and its `doc`. A logical type stands
after its base type, as `long <timestamp-millis>`. A union with `null` reads `Customer┃null`, and an enum shows its
symbols. A field of a record, an enum or a fixed type opens that type, and a field of any other union opens the list of
its members. The last two commands draw the same level, because a focus may name a type too.

A name is looked up in the namespace around it, and a type must be defined before it is used. A name that is not is an
error at its line. A default that does not fit its field's type is a warning.

In a source that is no `.avsc` file, the line `avro` stands before the schema, as in a fence or after front matter:

```
avro
{ "type": "enum", "name": "Status", "symbols": ["OPEN", "PAID", "SENT"] }
```

[docs/avro.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/avro.md) describes each row and the config's
`avro` block.

## GraphQL

STM draws a GraphQL schema, the text of a `.graphql`, `.graphqls` or `.gql` file. Save this one as `shop.graphql`:

```graphql
type Query {
  "One order, by the number on its receipt"
  order(id: ID!): Order
  orders(first: Int = 10, status: OrderStatus): [Order!]!
}

"An order of the shop"
type Order {
  id: ID!
  customer: Customer!
  status: OrderStatus!
  note: String @deprecated(reason: "Use status")
}

type Customer {
  name: String!
  orders(first: Int = 10): [Order!]!
}

enum OrderStatus { OPEN PAID SENT }
```

```console
$ stm render shop.graphql -o shop.svg
$ stm render shop.graphql --focus 'Query > order' -o order.svg
$ stm render shop.graphql --focus Customer -o customer.svg
```

The top level lists `Query`, `Mutation` and `Subscription`, or the types that `schema { ... }` names in their place, and
then the other types by kind. A type lists its fields, each with the names of its arguments and its type as written. A
field with arguments opens a level of them, whose row `returns` opens the type. Any other field opens its type at once.
An interface lists the types that implement it, a union its members, and an enum its values. Each `extend` is merged into
its type.

A customer has orders and an order has a customer. In a viewer, a click on a type that is in the breadcrumbs goes back up
to it.

Pick GraphQL in the [playground](/playground) to click through a schema, and paste your own after the line `graphql`.

A schema is often split over files, and STM reads the one you give it. A type it does not define is a warning, and its
rows show `not defined`.

In a source that is no such file, the line `graphql` stands before the schema, as in a fence or after front matter:

```
graphql
type Query { version: String! }
```

[docs/graphql.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/graphql.md) describes each row and the
config's `graphql` block.

## Protobuf

STM draws a Protocol Buffers file, the text of a `.proto` file of proto2, proto3 or an edition. Save this one as
`orders.proto`:

```proto
syntax = "proto3";

package shop.orders.v1;

// Takes orders and follows them.
service OrderService {
  rpc Place(PlaceRequest) returns (Order);
  // Sends each change of an order.
  rpc Watch(WatchRequest) returns (stream Order);
}

message PlaceRequest { Order order = 1; }
message WatchRequest { string id = 1; }

message Order {
  string id = 1;
  repeated Line lines = 2;
  oneof payment {
    string card = 3;
    string voucher = 4;
  }
  State state = 5;
  reserved 6, 7;

  enum State { STATE_UNSPECIFIED = 0; STATE_OPEN = 1; STATE_SENT = 2; }
  message Line { string sku = 1; int32 count = 2; }
}
```

```console
$ stm render orders.proto -o orders.svg
$ stm render orders.proto --focus 'OrderService > Watch' -o watch.svg
$ stm render orders.proto --focus Order -o order.svg
```

The top level lists the services, the messages and the enums of the package. A service lists its RPCs, each with its
request after the name and its response at the right. A side that streams has the chip `stream`. An RPC opens a level
whose rows `request` and `response` open the messages.

A message lists its fields, with their numbers in a column. A line joins the fields of a `oneof` under its name, and the
reserved numbers and names are one row. A field whose type is a message or an enum opens it. A name is looked up from the
innermost message outwards, so `Line` inside `Order` is the `Line` that `Order` declares. A comment above a declaration,
or after it on its line, is its description.

STM reads the one file you give it. A type of an import, such as `google.protobuf.Timestamp`, shows its name and opens
nothing.

In a source that is no `.proto` file, the line `protobuf` stands before the file, as in a fence or after front matter:

```
protobuf
message Day { int32 year = 1; }
```

The [playground](/playground)'s Protobuf example walks from a service to a message.
[docs/protobuf.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/protobuf.md) describes each row and the
config's `protobuf` block.

## XML Schema

STM draws an XML Schema, the text of an `.xsd` file. Save this one as `order.xsd`:

```xml
<?xml version="1.0"?>
<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
  <xs:element name="order">
    <xs:complexType>
      <xs:sequence>
        <xs:element name="line" type="Line" maxOccurs="unbounded"/>
        <xs:element name="gift" type="Gift" minOccurs="0"/>
        <xs:choice>
          <xs:element name="card" type="xs:string"/>
          <xs:element name="voucher" type="xs:string"/>
        </xs:choice>
      </xs:sequence>
      <xs:attribute name="id" type="xs:ID" use="required"/>
    </xs:complexType>
  </xs:element>

  <xs:complexType name="Line">
    <xs:sequence>
      <xs:element name="sku" type="xs:string"/>
      <xs:element name="count" type="xs:int" default="1"/>
    </xs:sequence>
  </xs:complexType>

  <xs:complexType name="Gift">
    <xs:complexContent>
      <xs:extension base="Line">
        <xs:sequence>
          <xs:element name="greeting" type="xs:string" minOccurs="0"/>
        </xs:sequence>
      </xs:extension>
    </xs:complexContent>
  </xs:complexType>
</xs:schema>
```

```console
$ stm render order.xsd -o schema.svg
$ stm render order.xsd --focus order -o order.svg
$ stm render order.xsd --focus 'order > gift' -o gift.svg
```

The top level lists the elements and then the named types. A type lists its attributes, each with an `@` before its name,
and its child elements. A column before the names says how often each may occur, such as `0..1` or `1..*`. An element
opens its type.

A `choice` is one row, and a line joins the elements it chooses from. A type that extends another shows that one's fields
under the row `extends Line`, and then its own. A type that holds a text, such as an amount with a currency, has the row
`text()`. A simple type lists what it restricts, its facets and the values of its enumeration.

STM reads the one file you give it. A file that the schema includes or imports is a warning, and a name from it has the
badge `other file` and opens nothing.

In a source that is no `.xsd` file, the line `xsd` stands before the schema, as in a fence or after front matter:

```
xsd
<schema xmlns="http://www.w3.org/2001/XMLSchema"><element name="day" type="date"/></schema>
```

The [playground](/playground)'s XML Schema example walks from an order to a price.
[docs/xsd.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/xsd.md) describes each row and the config's
`xsd` block.

## WSDL

STM draws a WSDL 1.1 document, the text of a `.wsdl` file, from its services down to the fields of a message. Save this one
as `orders.wsdl`:

```xml
<?xml version="1.0"?>
<definitions xmlns="http://schemas.xmlsoap.org/wsdl/" xmlns:soap="http://schemas.xmlsoap.org/wsdl/soap/"
             xmlns:shop="urn:example:shop" targetNamespace="urn:example:shop">
  <types>
    <schema xmlns="http://www.w3.org/2001/XMLSchema" targetNamespace="urn:example:shop">
      <element name="order">
        <complexType>
          <sequence>
            <element name="customer" type="string"/>
            <element name="sku" type="string" maxOccurs="unbounded"/>
          </sequence>
        </complexType>
      </element>
      <element name="number" type="int"/>
    </schema>
  </types>

  <message name="PlaceOrder"><part name="body" element="shop:order"/></message>
  <message name="OrderPlaced"><part name="body" element="shop:number"/></message>

  <portType name="Orders">
    <operation name="Place">
      <input message="shop:PlaceOrder"/>
      <output message="shop:OrderPlaced"/>
    </operation>
  </portType>

  <binding name="OrdersSoap" type="shop:Orders">
    <soap:binding transport="http://schemas.xmlsoap.org/soap/http"/>
    <operation name="Place">
      <soap:operation soapAction="urn:example:shop/Place"/>
      <input><soap:body use="literal"/></input>
      <output><soap:body use="literal"/></output>
    </operation>
  </binding>

  <service name="OrderService">
    <port name="OrdersPort" binding="shop:OrdersSoap">
      <soap:address location="https://shop.example/orders"/>
    </port>
  </service>
</definitions>
```

```console
$ stm render orders.wsdl -o services.svg
$ stm render orders.wsdl --focus 'OrderService > OrdersPort' -o port.svg
$ stm render orders.wsdl --focus 'OrderService > OrdersPort > Place > input > body' -o order.svg
```

The top level lists the services. A service opens its ports, each with its protocol and its address, and a port opens its
operations. An operation lists its input, its output and its faults, and each opens its message. A part of a message opens the
element or the type that it names, and from there the levels are those of an [XML Schema](#xml-schema). The row `XML Schema`
on the top level opens every element and type under `types`.

A file with port types and no service lists the port types. A name from a file that the WSDL imports has the badge
`other file`. STM does not read WSDL 2.0, and says so.

In a source that is no `.wsdl` file, the line `wsdl` stands before the document, as in a fence or after front matter. The
[playground](/playground)'s WSDL example walks from a service to an order.
[docs/xsd.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/xsd.md#wsdl) describes each row and the config's
`wsdl` block.

## SQL

STM draws the tables of a `.sql` file as an ER diagram. It reads the `CREATE TABLE` statements of PostgreSQL, MySQL,
SQLite and SQL Server. Save this one as `shop.sql`, or dump the schema of a database of your own:

```sql
CREATE TABLE customer (
  id     serial PRIMARY KEY,
  email  text NOT NULL UNIQUE
);

CREATE TABLE orders (
  id           serial PRIMARY KEY,
  customer_id  int NOT NULL REFERENCES customer (id),
  gift_for     int REFERENCES customer (id)
);

CREATE TABLE order_line (
  order_id  int REFERENCES orders (id),
  line      int,
  product   text NOT NULL,
  PRIMARY KEY (order_id, line)
);

COMMENT ON COLUMN orders.gift_for IS 'Empty when the customer keeps it';
```

```console
$ stm render shop.sql -o shop.svg
```

Each table lists its columns with their type, their comment and the marks `PK`, `FK` and `UK` for a primary, a foreign and
a unique key. Each foreign key is a line with the names of its columns, which ends at the row of its column when it has one. The
constraints give its ends:

| The foreign key | What the line says |
|---|---|
| `NOT NULL` | Exactly one row of the other table |
| May be null | Zero or one row of the other table |
| Is unique or the whole primary key | Zero or one row of its own table for each row of the other |
| Is neither | Zero or more rows of its own table |

A line is solid when the foreign key is part of the primary key, and dashed when it is not. A table that the file does not
create, but that a foreign key names, has no columns. The names show their schema when the file uses more than one.

`ALTER TABLE ... ADD`, `CREATE UNIQUE INDEX` and `COMMENT ON COLUMN` change the tables before them. Every other statement
is skipped. A dump may have its rows, but a very long line of them is over STM's limits, so leave them out with
`pg_dump --schema-only` or `mysqldump --no-data`. A table that STM cannot read is a warning at its line, and the others are
drawn.

In a source that is no `.sql` file, the line `sql` stands before the statements, as in a fence or after front matter. The
config's `er` block and an [animation](/guide/animation) work as on an `erDiagram`:

```
---
config:
  er:
    rankSpacing: 120
animation: build
---
sql
CREATE TABLE customer (id int PRIMARY KEY);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int REFERENCES customer);
```

The tables are drawn in [the enhanced layout of the ER diagram](./looks#the-default-and-mermaid-js-s-drawing). The look
`mermaid` draws them as mermaid.js draws an ER diagram.

Pick SQL in the [playground](/playground) to edit a schema, and paste your own after the line `sql`.

[docs/sql.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/sql.md) says how each dialect is read and what
is left out.

## Add the module to your app

`stm` draws Avro, GraphQL, Protobuf and XML schemas, WSDLs and SQL files as it is. `Mermaid.Default` does not, so that an app that has
none does not carry the code. Without the module, a source that starts with `avro`, `graphql`, `protobuf`, `sql`, `xsd` or `wsdl`
is an error that names the module to add:

| Type | .NET | TypeScript | Dart |
|---|---|---|---|
| Avro | `SchemaModules.Avro` | `avro` | `SchemaModules.avro` |
| GraphQL | `SchemaModules.GraphQL` | `graphQL` | `SchemaModules.graphQL` |
| Protobuf | `SchemaModules.Protobuf` | `protobuf` | `SchemaModules.protobuf` |
| SQL | `SchemaModules.Sql` | `sql` | `SchemaModules.sql` |
| XML Schema | `SchemaModules.Xsd` | `xsd` | `SchemaModules.xsd` |
| WSDL | `SchemaModules.Wsdl` | `wsdl` | `SchemaModules.wsdl` |

Add it to the `Mermaid` you draw with, as here for Avro:

::: code-group

```csharp [C#]
using SplashTheMusical;

var stm = new Mermaid(modules: [SchemaModules.Avro]);
string svg = stm.RenderSvg("avro\n" + File.ReadAllText("order.avsc"));
```

```ts [TypeScript]
import { createMermaid, renderSvg } from 'splash-the-musical';
import { avro } from 'splash-the-musical/schema-modules';

const stm = createMermaid({ modules: [avro] });
const source = 'avro\n{ "type": "enum", "name": "Status", "symbols": ["OPEN", "PAID"] }';
const svg = renderSvg(source, undefined, stm);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final stm = createMermaid(modules: [SchemaModules.avro]);
  final svg = renderSvg('avro\n{ "type": "enum", "name": "Status", "symbols": ["OPEN", "PAID"] }', mermaid: stm);
  print(svg);
}
```

:::

`SchemaModules.All`, which is `all` in TypeScript, holds the module of every type that an app adds this way. With
[dependency injection](/guide/hosting/dotnet#dependency-injection), register the module beside `AddSplashTheMusical`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;
using SplashTheMusical.Diagrams;

services.AddSplashTheMusical();
services.AddSingleton<IDiagramModule>(SchemaModules.Avro);
```

`<stm-diagram>` takes the module in [a worker module of the page](/guide/hosting/typescript#schema-types-that-a-host-adds), and
`StmDiagram` in [its `StmRenderer`](/guide/hosting/dart#schema-types-that-a-host-adds).
