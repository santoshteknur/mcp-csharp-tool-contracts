# C# MCP tool server for checking text results

This [.NET 10 stdio server](Program.cs) exposes a can_display tool using the C# Model Context Protocol SDK. It validates a tool result before a text-only client shows it to a user.

## Run locally

```sh
dotnet run -- --test
dotnet build -c Release
```

Configure a local MCP client to launch `dotnet` with the absolute path to `bin/Release/net10.0/Contracts.dll` as its argument. Call `can_display` with a JSON string in the result parameter.

```json
{"result":"{\"content\":[{\"type\":\"text\",\"text\":\"Ready\"}]}"}
```

The example returns true. Errors, malformed JSON, blank text and unsupported blocks alone return false. This is a display rule and does not validate every part of the MCP protocol. Logs go to stderr.

## Scenario

```mermaid
flowchart TD
  A[Tool call] --> B{Tool error?}
  B -->|Yes| C[Surface failure]
  B -->|No| D{Nonempty text?}
  D -->|Yes| E[Display response]
  D -->|No| F[Flag unsupported result]
```

## Test data and credits

The examples in [cases.json](cases.json) include both accepted and rejected outcomes. The original jq check is optional. The application runs independently.

The [upstream project](https://github.com/modelcontextprotocol/csharp-sdk) retains its own license and notices. The implementation here is a separate demonstration using synthetic data. No production service or real transaction is involved.
