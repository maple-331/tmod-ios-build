using System.Reflection.Emit;
using IosProbeDependency;

namespace IosProbePlugin;

public static class PluginEntry
{
    public static string Run()
    {
        var dynamicMethod = new DynamicMethod(
            "EvaluateManagedPluginIL",
            typeof(int),
            Type.EmptyTypes,
            typeof(PluginEntry).Module);

        var il = dynamicMethod.GetILGenerator();
        il.Emit(OpCodes.Ldc_I4, 19);
        il.Emit(OpCodes.Ldc_I4, 23);
        il.Emit(OpCodes.Add);
        il.Emit(OpCodes.Ret);

        var evaluate = (Func<int>)dynamicMethod.CreateDelegate(typeof(Func<int>));
        var result = evaluate();
        if (result != 42)
        {
            throw new InvalidOperationException($"Generated IL returned {result} instead of 42.");
        }

        return $"plugin={typeof(PluginEntry).Assembly.GetName().Name}; " +
               $"dependency={ProbeDependency.GetMarker()}; generated IL result={result} (expected 42)";
    }
}
