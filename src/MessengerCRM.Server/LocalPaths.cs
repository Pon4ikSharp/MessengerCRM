namespace MessengerCRM.Server;

internal static class LocalPaths
{
    internal static string Root { get; } = FindRoot();
    internal static string Data(string file) => Path.Combine(
        Path.GetFullPath(Environment.GetEnvironmentVariable("MESSENGERCRM_DATA")
            ?? Path.Combine(Root, "data")), file);

    private static string FindRoot()
    {
        var configured = Environment.GetEnvironmentVariable("MESSENGERCRM_ROOT");
        if (!string.IsNullOrWhiteSpace(configured)) return Path.GetFullPath(configured);
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "wa-engine"))) return dir.FullName;
        return AppContext.BaseDirectory;
    }
}
