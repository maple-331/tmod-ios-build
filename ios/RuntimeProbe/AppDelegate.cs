using Foundation;
using UIKit;

[Register("AppDelegate")]
public sealed class AppDelegate : UIApplicationDelegate
{
    public AppDelegate()
    {
        ProbeDiagnostics.Record("APP_DELEGATE_CONSTRUCTED");
    }

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        ProbeDiagnostics.Record("APP_DELEGATE_FINISHED_LAUNCHING");
        Console.Error.WriteLine("IOS_RUNTIME_PROBE_FINISHED_LAUNCHING");
        try
        {
            Window = new UIWindow(UIScreen.MainScreen.Bounds)
            {
                BackgroundColor = UIColor.White,
                RootViewController = new RuntimeProbeViewController()
            };
            Window.MakeKeyAndVisible();
            ProbeDiagnostics.Record("APP_DELEGATE_WINDOW_VISIBLE");

            var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            Console.WriteLine($"IOS_RUNTIME_PROBE_LAUNCH: documents={documentsPath}");
            ProbeDiagnostics.Record("APP_LAUNCH_OK");
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"IOS_RUNTIME_PROBE_STAGE_WRITE_FAIL: {exception}");
        }

        return true;
    }

    [Export("window")]
    public UIWindow? Window { get; set; }
}
