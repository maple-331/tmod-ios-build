using Foundation;
using UIKit;

[Register("AppDelegate")]
public sealed class AppDelegate : UIApplicationDelegate
{
    private UIWindow? _window;

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        _window = new UIWindow(UIScreen.MainScreen.Bounds)
        {
            RootViewController = new RuntimeProbeViewController()
        };
        _window.MakeKeyAndVisible();
        return true;
    }
}
