// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Text;
using System.Text.Json.Nodes;
using KeenPdf.Templates;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

while (true)
{
    string? line = await Console.In.ReadLineAsync();
    if (line is null)
        break;

    if (string.IsNullOrWhiteSpace(line))
        continue;

    JsonObject? req;
    try
    {
        req = JsonNode.Parse(line) as JsonObject;
    }
    catch (Exception ex)
    {
        await Console.Error.WriteLineAsync($"[MCP Parse Error] {ex.Message}");
        continue;
    }

    if (req is null)
        continue;

    string? method = req["method"]?.GetValue<string>();
    JsonNode? idNode = req["id"]?.DeepClone();

    if (idNode is null)
        continue;

    try
    {
        JsonObject result = McpServerCore.Dispatch(method, req["params"] as JsonObject, allowDiskWrite: true);
        var response = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = idNode,
            ["result"] = result
        };

        await Console.Out.WriteLineAsync(response.ToJsonString());
        await Console.Out.FlushAsync();
    }
    catch (Exception ex)
    {
        var errorResponse = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = idNode,
            ["error"] = new JsonObject
            {
                ["code"] = -32603,
                ["message"] = ex.Message
            }
        };

        await Console.Out.WriteLineAsync(errorResponse.ToJsonString());
        await Console.Out.FlushAsync();
    }
}
