# WSDL corpus

The cases of the diagram type `wsdl`, STM's own, which draws a WSDL 1.1 document one level at a time. mermaid.js has no
such type, so a case has no oracle files, and the conformance harness, which reads `.mmd` cases, does not read these.
Every document is written for this corpus. A `.wsdl` file is read after the keyword line `wsdl`, as `stm` reads it.

| File | What it is |
|---|---|
| `orders.wsdl` | A service with a SOAP 1.1, a SOAP 1.2 and an HTTP port, an operation with a fault, one without an output, and two schemas, of which one imports the other and both define a `Line` |
| `loans.wsdl` | Port types and no service: the four kinds of operation, two operations of one name, messages of simple types and a message without parts |
| `split.wsdl` | A service whose bindings, port types, messages, elements and types are partly in other files, a transport that is not HTTP, and elements of a namespace that STM does not know |
| `long-rows.wsdl` | Names, addresses, actions and descriptions longer than their rows, operations that go on over the page, rows with the names of STM's own rows and marks, and elements of one name in two namespaces |
| `drill.txt` | A whole source, whose animation drills from a service to the element of a message, and back up |

`WsdlCorpusTests` in `tests/SplashTheMusical.Tests/Wsdl` draws every level of each case in every look and both SVG
outputs, and writes each case back to its own text. `WsdlLevelsTests` there holds the rows of the levels, and
`WsdlProblemTests` each problem.
