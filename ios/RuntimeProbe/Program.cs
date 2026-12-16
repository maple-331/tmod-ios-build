using Foundation;
using UIKit;

var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
var entryMarkerPath = Path.Combine(documentsPath, "ios-runtime-probe.entry");
try
{
    Directory.CreateDirectory(documentsPath);
    File.WriteAllText(entryMarkerPath, "MANAGED_ENTRY_REACHED");
    NSLog($"IOS_RUNTIME_PROBE_ENTRY: documents={documentsPath}");
}
catch (Exception exception)
{
    NSLog($"IOS_RUNTIME_PROBE_ENTRY_WRITE_FAIL: {exception}");
}

UIApplication.Main(args, null, typeof(AppDelegate));
