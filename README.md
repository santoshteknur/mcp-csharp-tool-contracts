# C# MCP tool contracts

**Can a client avoid acting on an empty or failed tool response?**

A contract lab for .NET MCP clients that distinguishes a tool error from a usable result.

## Scope

This is a companion lab for [modelcontextprotocol/csharp-sdk](https://github.com/modelcontextprotocol/csharp-sdk). The application and its history belong to the upstream contributors. The lab adds synthetic examples, a decision rule and a procedure for evaluating observations. The examples are test inputs, not measured results from a running application. The upstream project does not promise this lab's proposed behavior.

```mermaid
flowchart TD
  A[Tool call] --> B{Tool error?}
  B -->|Yes| C[Surface failure]
  B -->|No| D{Nonempty text?}
  D -->|Yes| E[Display response]
  D -->|No| F[Flag unsupported result]
```

## Try the rule offline

With jq 1.6 or newer, run the following in this directory.

```sh
jq -e -f check.jq cases.json
```

All 6 cases should match their expected verdicts. A mismatch exits with an error. To evaluate your own observations, copy the JSON, keep each case ID unique and set `expected` to `true` for every outcome that must satisfy the rule. Keep test data fictional.

For this text-only consumer, a usable result contains at least one nonblank text block and no tool error. An omitted isError is treated as false. This is a display policy, not a complete MCP conformance test.

## Collect observations

1. Choose a local client and a text-returning tool from the C# SDK samples. Use only synthetic text.
2. Capture the tool result, excluding transport headers and private context. Preserve the isError flag and content array when available.
3. Use the offline fixtures to simulate a tool error that contains explanatory text and a result with only whitespace.
4. Compare the client display decision with the local rule. Record transport-level failures separately because they have no tool result.


Record the upstream revision, runtime, input, observed outcome and any limitations in a separate results file. Never commit credentials, real customer records or raw private traces. If the sample lacks a required observation, record that gap instead of treating it as a pass.

## Attribution

The [upstream project](https://github.com/modelcontextprotocol/csharp-sdk) retains its own license and notices. Follow the linked project README for setup instructions. The offline check needs no cloud services.
