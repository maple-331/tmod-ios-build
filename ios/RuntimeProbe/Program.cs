using UIKit;

ProbeDiagnostics.InitializeEntry();
try
{
    ProbeDiagnostics.Record("BEFORE_UIAPPLICATION_MAIN");
    UIApplication.Main(args, null, "AppDelegate");
    ProbeDiagnostics.Record("UIAPPLICATION_MAIN_RETURNED");
}
catch (Exception exception)
{
    ProbeDiagnostics.Record($"UIAPPLICATION_MAIN_EXCEPTION: {exception}");
    throw;
}
