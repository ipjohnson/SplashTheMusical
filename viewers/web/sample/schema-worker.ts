// A worker module of a host that draws Avro schemas: the package's serveRenders with the type's module.
import { avro } from 'splash-the-musical/schema-modules';
import { serveRenders } from 'splash-the-musical-viewer/worker';

serveRenders({ modules: [avro] });
