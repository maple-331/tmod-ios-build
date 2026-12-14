using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using CoreGraphics;
using Foundation;
using UIKit;

public sealed class RuntimeProbeViewController : UIViewController
{
    private readonly UILabel _titleLabel = new();
    private readonly UILabel _statusLabel = new();
    private readonly UIButton _runButton = new(UIButtonType.System);
    private bool _hasRunAutomatically;
    private int _probeStarted;

    public override void ViewDidLoad()
    {
        base.ViewDidLoad();
        AppendStage("VIEW_DID_LOAD");
        View.BackgroundColor = UIColor.White;

        _titleLabel.Text = "iOS managed plugin probe";
        _titleLabel.TextAlignment = UITextAlignment.Center;
        _titleLabel.TextColor = UIColor.Black;
        _titleLabel.Font = UIFont.BoldSystemFontOfSize(24);
        _titleLabel.Lines = 0;

        _statusLabel.Text = $"Dynamic code supported: {RuntimeFeature.IsDynamicCodeSupported}\nRunning plugin probe on launch…";
        _statusLabel.TextAlignment = UITextAlignment.Center;
        _statusLabel.TextColor = UIColor.DarkGray;
        _statusLabel.Lines = 0;

        _runButton.SetTitle("Load and run plugin", UIControlState.Normal);
        _runButton.TouchUpInside += (_, _) => StartProbe();

        View.AddSubviews(_titleLabel, _statusLabel, _runButton);
    }

    public override void ViewDidAppear(bool animated)
    {
        base.ViewDidAppear(animated);
        if (_hasRunAutomatically)
        {
            return;
        }

        _hasRunAutomatically = true;
        AppendStage("VIEW_DID_APPEAR");
        StartProbe();
    }

    public override void ViewDidLayoutSubviews()
    {
        base.ViewDidLayoutSubviews();

        var width = View.Bounds.Width;
        var top = View.SafeAreaInsets.Top;
        _titleLabel.Frame = new CGRect(24, top + 48, width - 48, 64);
        _statusLabel.Frame = new CGRect(24, top + 140, width - 48, 160);
        _runButton.Frame = new CGRect(24, top + 330, width - 48, 56);
    }

    private void StartProbe()
    {
        if (Interlocked.Exchange(ref _probeStarted, 1) != 0)
        {
            return;
        }

        _runButton.Enabled = false;
        _ = Task.Run(RunProbe);
    }

    private void RunProbe()
    {
        var appDataDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var resultPath = Path.Combine(appDataDirectory, "ios-runtime-probe.result");
        var results = new List<string>();
        results.Add("PROBE_STARTED");
        WriteResults(resultPath, results);
        try
        {
            if (!RuntimeFeature.IsDynamicCodeSupported)
            {
                throw new PlatformNotSupportedException("Dynamic code support is disabled in this iOS build.");
            }

            var bundledPluginPath = NSBundle.MainBundle.PathForResource("IosProbePlugin", "dll");
            if (string.IsNullOrWhiteSpace(bundledPluginPath))
            {
                throw new FileNotFoundException("The managed probe plugin is missing from the app bundle.");
            }

            var pluginPath = Path.Combine(appDataDirectory, "IosProbePlugin.dll");
            var dependencyPath = Path.Combine(appDataDirectory, "IosProbeDependency.dll");
            File.Copy(bundledPluginPath, pluginPath, overwrite: true);
            var bundledDependencyPath = NSBundle.MainBundle.PathForResource("IosProbeDependency", "dll");
            if (string.IsNullOrWhiteSpace(bundledDependencyPath))
            {
                throw new FileNotFoundException("The managed probe dependency is missing from the app bundle.");
            }
            File.Copy(bundledDependencyPath, dependencyPath, overwrite: true);

            var loadContext = new DirectoryAssemblyLoadContext(pluginPath);
            var assembly = loadContext.LoadFromAssemblyPath(pluginPath);
            var entryPoint = assembly.GetType("IosProbePlugin.PluginEntry", throwOnError: true)!;
            var runMethod = entryPoint.GetMethod("Run", BindingFlags.Public | BindingFlags.Static)
                ?? throw new MissingMethodException(entryPoint.FullName, "Run");
            var pluginResult = runMethod.Invoke(null, null)?.ToString() ?? "Plugin returned no result.";
            results.Add("MANAGED_PASS");
            results.Add(pluginResult);
        }
        catch (Exception exception)
        {
            results.Add("MANAGED_FAIL");
            results.Add(exception.ToString());
        }

        results.Add("MONOMOD_PENDING");
        results.Remove("PROBE_STARTED");
        WriteResults(resultPath, results);
        try
        {
            results.Remove("MONOMOD_PENDING");
            results.Add(RuntimeHookProbe.Run());
        }
        catch (Exception exception)
        {
            results.Add($"MONOMOD_PROBE_FAIL: {exception}");
        }

        WriteResults(resultPath, results);
    }

    private void WriteResults(string resultPath, List<string> results)
    {
        var result = string.Join(Environment.NewLine, results);
        File.WriteAllText(resultPath, result);
        Console.WriteLine($"IOS_RUNTIME_PROBE_RESULT: {result}");
        InvokeOnMainThread(() =>
        {
            _statusLabel.Text = $"{result}\nLoaded from the app's Documents directory.";
            _runButton.Enabled = results.Any(value => value.Contains("_FAIL", StringComparison.Ordinal));
        });
    }

    private static void AppendStage(string stage)
    {
        try
        {
            var resultPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "ios-runtime-probe.result");
            File.AppendAllText(resultPath, Environment.NewLine + stage);
            Console.WriteLine($"IOS_RUNTIME_PROBE_STAGE: {stage}");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"IOS_RUNTIME_PROBE_STAGE_WRITE_FAIL: {exception}");
        }
    }
}
