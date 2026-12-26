// KeenPdf — Zero-dependency .NET 11 NativeAOT PDF Engine
// Copyright (c) 2026 Rowyer L4b
// Licensed under GNU AGPLv3 or a Commercial License (see LICENSE and README.md).

using System.Diagnostics;
using KeenPdf.Templates;

if (args.Length == 0 || HasFlag(args, "-h", "--help", "/?"))
{
    PrintHelp();
    return 0;
}

if (HasFlag(args, "--guide"))
{
    Console.WriteLine(PdfTemplateRenderer.GetTemplateGuide());
    return 0;
}

string? inputPath = GetOptionValue(args, "-i", "--in", "--input");
string? outputPath = GetOptionValue(args, "-o", "--out", "--output");

if (string.IsNullOrWhiteSpace(inputPath) || string.IsNullOrWhiteSpace(outputPath))
{
    Console.Error.WriteLine("Error: Both -i <input.json> and -o <output.pdf> arguments are required.");
    PrintHelp();
    return 1;
}

try
{
    string json;
    if (inputPath == "-")
    {
        json = Console.In.ReadToEnd();
    }
    else
    {
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: Input file not found: '{inputPath}'");
            return 1;
        }
        json = File.ReadAllText(inputPath);
    }

    var sw = Stopwatch.StartNew();
    byte[] pdfBytes = PdfTemplateRenderer.RenderFromJson(json);

    string? outDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
    if (!string.IsNullOrEmpty(outDir))
        Directory.CreateDirectory(outDir);

    File.WriteAllBytes(outputPath, pdfBytes);
    sw.Stop();

    Console.WriteLine($"OK: Generated '{Path.GetFullPath(outputPath)}' ({pdfBytes.Length:N0} bytes) in {sw.Elapsed.TotalMilliseconds:F2} ms.");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Render failed: {ex.Message}");
    return 1;
}

static bool HasFlag(string[] args, params string[] flags) =>
    args.Any(a => flags.Any(f => a.Equals(f, StringComparison.OrdinalIgnoreCase)));

static string? GetOptionValue(string[] args, params string[] names)
{
    for (int i = 0; i < args.Length; i++)
    {
        foreach (string name in names)
        {
            if (args[i].Equals(name, StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                return args[i + 1];

            string prefix = name + "=";
            if (args[i].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return args[i].Substring(prefix.Length);
        }
    }
    return null;
}

static void PrintHelp()
{
    Console.WriteLine(
        "KeenPdf CLI — Zero-dependency NativeAOT PDF renderer (.NET 11)\n\n" +
        "Usage:\n" +
        "  KeenPdf-cli -i <input.json> -o <output.pdf>\n" +
        "  cat template.json | KeenPdf-cli -i - -o <output.pdf>\n\n" +
        "Options:\n" +
        "  -i, --in <path>     Path to input JSON template (or '-' for stdin) [required]\n" +
        "  -o, --out <path>    Path to output PDF file [required]\n" +
        "  --guide             Print full JSON template schema & examples\n" +
        "  -h, --help          Show this help message");
}
