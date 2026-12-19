using System.ComponentModel;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

if (args.Contains("--test"))
{
    using var cases = JsonDocument.Parse(File.ReadAllText("cases.json"));
    foreach (var row in cases.RootElement.EnumerateArray())
    {
        var display = ResultTools.CanDisplay(row.GetProperty("trace").GetRawText());
        if (display != row.GetProperty("expected").GetBoolean())
            throw new InvalidOperationException(row.GetProperty("id").GetString());
    }
    foreach (var malformed in new[] { "[]", "{", "null", "{\"content\":[42]}" })
        if (ResultTools.CanDisplay(malformed)) throw new Exception("Malformed input accepted");
    Console.WriteLine("Text result checks passed.");
    return;
}

var builder = Host.CreateApplicationBuilder(args);
// MCP uses stdout for protocol traffic only.
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Services.AddMcpServer().WithStdioServerTransport().WithTools<ResultTools>();
await builder.Build().RunAsync();

[McpServerToolType]
public sealed class ResultTools
{
    [McpServerTool(Name = "can_display"), Description("Check whether an MCP tool result contains usable non-error text.")]
    public static bool CanDisplay([Description("JSON text of a tool result, without its JSON-RPC envelope.")] string result)
    {
        if (string.IsNullOrWhiteSpace(result)) return false;
        try
        {
            using var document = JsonDocument.Parse(result);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return false;
            if (root.TryGetProperty("isError", out var error) && error.ValueKind != JsonValueKind.False)
                return false;
            return root.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array
                && content.EnumerateArray().Any(IsText);
        }
        catch (JsonException) { return false; }
    }

    private static bool IsText(JsonElement block) =>
        block.ValueKind == JsonValueKind.Object &&
        block.TryGetProperty("type", out var type) && type.ValueKind == JsonValueKind.String &&
        type.GetString() == "text" &&
        block.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String &&
        !string.IsNullOrWhiteSpace(text.GetString());
}
