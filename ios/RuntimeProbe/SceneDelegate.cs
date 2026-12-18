using Foundation;
using UIKit;

[Register("SceneDelegate")]
public sealed class SceneDelegate : UIResponder, IUIWindowSceneDelegate
{
    public SceneDelegate()
    {
        ProbeDiagnostics.Record("SCENE_DELEGATE_CONSTRUCTED");
    }

    [Export("window")]
    public UIWindow? Window { get; set; }

    [Export("scene:willConnectToSession:options:")]
    public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        AppendStage("SCENE_WILL_CONNECT");
        if (scene is not UIWindowScene windowScene)
        {
            AppendStage($"SCENE_UNEXPECTED_TYPE: {scene.GetType().FullName}");
            return;
        }

        Window = new UIWindow(windowScene)
        {
            BackgroundColor = UIColor.White,
            RootViewController = new RuntimeProbeViewController()
        };
        Window.MakeKeyAndVisible();
        AppendStage("SCENE_WINDOW_VISIBLE");
    }

    private static void AppendStage(string stage)
    {
        ProbeDiagnostics.Record(stage);
    }
}
