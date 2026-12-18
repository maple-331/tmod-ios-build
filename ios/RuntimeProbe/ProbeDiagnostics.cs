internal static class ProbeDiagnostics
{
    private const string BuildId = "APP_DELEGATE_NAME_DIAGNOSTIC_V5_20261218";

    public static void InitializeEntry()
    {
        try
        {
            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            Directory.CreateDirectory(documentsPath);
            var entryPath = Path.Combine(documentsPath, "ios-runtime-probe.entry");
            var stagePath = Path.Combine(documentsPath, "ios-runtime-probe.stage");
            File.WriteAllText(entryPath, $"{BuildId}{Environment.NewLine}MANAGED_ENTRY_REACHED");
            File.WriteAllText(stagePath, $"{BuildId}{Environment.NewLine}MANAGED_ENTRY_REACHED");
            Console.Error.WriteLine($"IOS_RUNTIME_PROBE_ENTRY: build={BuildId}; documents={documentsPath}");
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"IOS_RUNTIME_PROBE_ENTRY_WRITE_FAIL: {exception}");
        }
    }

    public static void Record(string stage)
    {
        var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var entryPath = Path.Combine(documentsPath, "ios-runtime-probe.entry");
        var stagePath = Path.Combine(documentsPath, "ios-runtime-probe.stage");
        try
        {
            Directory.CreateDirectory(documentsPath);
            File.AppendAllText(entryPath, Environment.NewLine + stage);
            File.AppendAllText(stagePath, Environment.NewLine + stage);
            Console.WriteLine($"IOS_RUNTIME_PROBE_STAGE: {stage}");
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"IOS_RUNTIME_PROBE_STAGE_WRITE_FAIL: stage={stage}; error={exception}");
        }
    }
}
