using Foundation;
using UIKit;

[Register("AppDelegate")]
public sealed class AppDelegate : UIApplicationDelegate
{
    private UIWindow? _window;

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        Console.Error.WriteLine("IOS_RUNTIME_PROBE_FINISHED_LAUNCHING");
        try
        {
            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            Console.WriteLine($"IOS_RUNTIME_PROBE_LAUNCH: documents={documentsPath}");
            Directory.CreateDirectory(documentsPath);
            File.WriteAllText(Path.Combine(documentsPath, "ios-runtime-probe.stage"), "APP_LAUNCH_OK");
            Console.WriteLine("IOS_RUNTIME_PROBE_STAGE: APP_LAUNCH_OK");
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"IOS_RUNTIME_PROBE_STAGE_WRITE_FAIL: {exception}");
        }

        _window = new UIWindow(UIScreen.MainScreen.Bounds)
        {
            RootViewController = new RuntimeProbeViewController()
        };
        _window.MakeKeyAndVisible();
        return true;
    }
}
