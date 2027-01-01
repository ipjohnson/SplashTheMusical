// The subpath splash-the-musical/schema-modules, written by hand: the C# class SchemaModules, with each of its modules as
// an export of its own. tools/packages/transpiled.sh copies it to src/schema-modules.ts. A bundler keeps a class whole, so
// a page that named one member of the class would carry every type, and it drops an export that no page names.
// tools/packages/ts/check.mjs holds the exports to the members of the class.
import { AvroModule, GraphQLModule, ProtobufModule, SqlModule, WsdlModule, XsdModule, type IDiagramModule } from './core.ts';

/** The diagram type avro: an Avro schema, drawn one level at a time after the keyword line avro. */
export const avro: IDiagramModule = /* @__PURE__ */ (() => AvroModule.instance)();

/** The diagram type graphql: a GraphQL schema, drawn one level at a time after the keyword line graphql. */
export const graphQL: IDiagramModule = /* @__PURE__ */ (() => GraphQLModule.instance)();

/** The diagram type protobuf: a .proto file, drawn one level at a time after the keyword line protobuf. */
export const protobuf: IDiagramModule = /* @__PURE__ */ (() => ProtobufModule.instance)();

/** The diagram type sql: the tables of a SQL file, drawn as an ER diagram after the keyword line sql. */
export const sql: IDiagramModule = /* @__PURE__ */ (() => SqlModule.instance)();

/** The diagram type xsd: an XML Schema, drawn one level at a time after the keyword line xsd. */
export const xsd: IDiagramModule = /* @__PURE__ */ (() => XsdModule.instance)();

/** The diagram type wsdl: a WSDL 1.1 document, drawn one level at a time after the keyword line wsdl. */
export const wsdl: IDiagramModule = /* @__PURE__ */ (() => WsdlModule.instance)();

/** Every module of this file. */
export const all: IDiagramModule[] = /* @__PURE__ */ (() => [AvroModule.instance, GraphQLModule.instance, ProtobufModule.instance, SqlModule.instance, XsdModule.instance, WsdlModule.instance])();
