using UIKit;

Console.Error.WriteLine("IOS_RUNTIME_PROBE_ENTRY: MANAGED_ENTRY_REACHED");
try
{
    var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    Console.Error.WriteLine($"IOS_RUNTIME_PROBE_ENTRY: documents={documentsPath}");
    Directory.CreateDirectory(documentsPath);
    File.WriteAllText(Path.Combine(documentsPath, "ios-runtime-probe.entry"), "MANAGED_ENTRY_REACHED");
}
catch (Exception exception)
{
    Console.Error.WriteLine($"IOS_RUNTIME_PROBE_ENTRY_WRITE_FAIL: {exception}");
}

UIApplication.Main(args, null, typeof(AppDelegate));
