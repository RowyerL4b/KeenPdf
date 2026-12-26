// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Text.Json.Nodes;

namespace KeenPdf.Templates;

/// <summary>
/// Shared Model Context Protocol (MCP) JSON-RPC 2.0 dispatcher for stdio and HTTP transports.
/// </summary>
public static class McpServerCore
{
    /// <summary>
    /// Dispatches an incoming JSON-RPC 2.0 MCP request (<c>initialize</c>, <c>ping</c>, <c>tools/list</c>, or <c>tools/call</c>) and returns the result payload.
    /// </summary>
    public static JsonObject Dispatch(string? method, JsonObject? paramsObj, bool allowDiskWrite)
    {
        return method switch
        {
            "initialize" => HandleInitialize(),
            "ping" => new JsonObject(),
            "tools/list" => HandleToolsList(allowDiskWrite),
            "tools/call" => HandleToolCall(paramsObj, allowDiskWrite),
            _ => throw new NotSupportedException($"MCP method '{method}' is not supported.")
        };
    }

    private static JsonObject HandleInitialize() => new()
    {
        ["protocolVersion"] = "2024-11-05",
        ["capabilities"] = new JsonObject
        {
            ["tools"] = new JsonObject()
        },
        ["serverInfo"] = new JsonObject
        {
            ["name"] = "KeenPdf-mcp",
            ["version"] = "1.0.0"
        }
    };

    private static JsonObject HandleToolsList(bool allowDiskWrite)
    {
        JsonNode guideTool = new JsonObject
        {
            ["name"] = "get_template_guide",
            ["description"] = "Returns the complete JSON template schema, coordinate system rules, and examples for KeenPdf. Call this before constructing a PDF template.",
            ["inputSchema"] = new JsonObject
            {
                ["type"] = "object",
                ["properties"] = new JsonObject()
            }
        };

        var renderProps = new JsonObject
        {
            ["templateJson"] = new JsonObject
            {
                ["type"] = "string",
                ["description"] = "Valid JSON string conforming to the KeenPdf template schema."
            }
        };

        if (allowDiskWrite)
        {
            renderProps["outputPath"] = new JsonObject
            {
                ["type"] = "string",
                ["description"] = $"Destination file path where the generated .pdf will be saved on disk. OS ({Environment.OSVersion.Platform}, working dir: '{Environment.CurrentDirectory}')."
            };
        }

        JsonNode renderTool = new JsonObject
        {
            ["name"] = "render_pdf",
            ["description"] = allowDiskWrite
                ? "Renders a declarative JSON template into a PDF file on disk."
                : "Renders a declarative JSON template into a PDF and returns it as Base64.",
            ["inputSchema"] = new JsonObject
            {
                ["type"] = "object",
                ["properties"] = renderProps,
                ["required"] = allowDiskWrite
                    ? CreateStringArray("templateJson", "outputPath")
                    : CreateStringArray("templateJson")
            }
        };

        JsonNode cacheTool = new JsonObject
        {
            ["name"] = "clear_font_cache",
            ["description"] = "Clears cached system font metrics and raw TrueType buffers from memory.",
            ["inputSchema"] = new JsonObject
            {
                ["type"] = "object",
                ["properties"] = new JsonObject
                {
                    ["fontFamily"] = new JsonObject
                    {
                        ["type"] = "string",
                        ["description"] = "Optional font family name to evict. Omit to clear all cached fonts."
                    }
                }
            }
        };

        return new JsonObject
        {
            ["tools"] = new JsonArray(guideTool, renderTool, cacheTool)
        };
    }

    private static JsonObject HandleToolCall(JsonObject? paramsObj, bool allowDiskWrite)
    {
        string toolName = paramsObj?["name"]?.GetValue<string>()
            ?? throw new ArgumentException("Missing tool 'name'.");

        var args = paramsObj?["arguments"] as JsonObject;

        return toolName switch
        {
            "get_template_guide" => MakeToolTextResult(PdfTemplateRenderer.GetTemplateGuide()),
            "render_pdf" => ExecuteRenderPdf(args, allowDiskWrite),
            "clear_font_cache" => ExecuteClearCache(args),
            _ => throw new NotSupportedException($"Unknown tool '{toolName}'.")
        };
    }

    private static JsonObject ExecuteRenderPdf(JsonObject? args, bool allowDiskWrite)
    {
        string templateJson = args?["templateJson"]?.GetValue<string>()
            ?? throw new ArgumentException("Argument 'templateJson' is required.");

        try
        {
            PdfRenderResult result = PdfTemplateRenderer.RenderWithMetrics(templateJson);
            byte[] pdfBytes = result.PdfBytes;
            string limitNote = result.PageLimitReached ? " (Page limit reached)" : string.Empty;

            if (allowDiskWrite)
            {
                string outputPath = args?["outputPath"]?.GetValue<string>()
                    ?? throw new ArgumentException("Argument 'outputPath' is required in local stdio mode.");

                string fullPath = Path.GetFullPath(outputPath);
                string? dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllBytes(fullPath, pdfBytes);
                return MakeToolTextResult(
                    $"Successfully generated PDF at '{fullPath}' ({pdfBytes.Length:N0} bytes, {result.PageCount} pages{limitNote}) in {result.ElapsedMs:F2} ms.");
            }

            string base64 = Convert.ToBase64String(pdfBytes);
            return MakeToolTextResult(
                $"Rendered PDF ({pdfBytes.Length:N0} bytes, {result.PageCount} pages{limitNote}) in {result.ElapsedMs:F2} ms.\nBase64:\n{base64}");
        }
        catch (Exception ex)
        {
            return MakeToolTextResult($"PDF render failed: {ex.Message}", isError: true);
        }
    }

    private static JsonObject ExecuteClearCache(JsonObject? args)
    {
        string? fontFamily = args?["fontFamily"]?.GetValue<string>();
        PdfDocument.ClearFontCache(fontFamily);
        return MakeToolTextResult(string.IsNullOrWhiteSpace(fontFamily)
            ? "Cleared all cached fonts."
            : $"Cleared font cache for '{fontFamily}'.");
    }

    private static JsonArray CreateStringArray(params string[] items)
    {
        var nodes = new JsonNode?[items.Length];
        for (int i = 0; i < items.Length; i++)
            nodes[i] = JsonValue.Create(items[i]);
        return new JsonArray(nodes);
    }

    private static JsonObject MakeToolTextResult(string text, bool isError = false)
    {
        JsonNode item = new JsonObject
        {
            ["type"] = "text",
            ["text"] = text
        };

        return new JsonObject
        {
            ["content"] = new JsonArray(item),
            ["isError"] = isError
        };
    }
}
