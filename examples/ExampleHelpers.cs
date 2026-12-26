namespace Examples;

internal static class ExampleHelpers
{
    public static string ResolveOutputPath(string[] args, string defaultFileName)
    {
        string? explicitOut = GetArgValue(args, "--out", "-o");
        if (!string.IsNullOrWhiteSpace(explicitOut))
            return explicitOut;

        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir != null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, ".git")) ||
                File.Exists(Path.Combine(dir.FullName, "README.md")))
            {
                string examplesDir = Path.Combine(dir.FullName, "examples");
                return Directory.Exists(examplesDir)
                    ? Path.Combine(examplesDir, defaultFileName)
                    : Path.Combine(dir.FullName, defaultFileName);
            }
            dir = dir.Parent;
        }

        return Path.Combine(Directory.GetCurrentDirectory(), defaultFileName);
    }

    private static string? GetArgValue(string[] args, params string[] keys)
    {
        for (int i = 0; i < args.Length; i++)
        {
            foreach (string key in keys)
            {
                if (args[i].Equals(key, StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    return args[i + 1];

                string prefix = key + "=";
                if (args[i].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return args[i].Substring(prefix.Length);
            }
        }
        return args.FirstOrDefault(a => !a.StartsWith('-'));
    }
}
