using Foundation;
using UIKit;

[Register("AppDelegate")]
public sealed class AppDelegate : UIApplicationDelegate
{
    private UIWindow? _window;

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        NSLog("IOS_RUNTIME_PROBE_FINISHED_LAUNCHING");
        var stagePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "ios-runtime-probe.stage");
        Console.WriteLine($"IOS_RUNTIME_PROBE_LAUNCH: documents={Path.GetDirectoryName(stagePath)}");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(stagePath)!);
            File.WriteAllText(stagePath, "APP_LAUNCH_OK");
            Console.WriteLine("IOS_RUNTIME_PROBE_STAGE: APP_LAUNCH_OK");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"IOS_RUNTIME_PROBE_STAGE_WRITE_FAIL: {exception}");
        }

        _window = new UIWindow(UIScreen.MainScreen.Bounds)
        {
            RootViewController = new RuntimeProbeViewController()
        };
        _window.MakeKeyAndVisible();
        return true;
    }
}
