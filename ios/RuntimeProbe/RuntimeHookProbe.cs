using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;

public static class RuntimeHookProbe
{
    private delegate int OriginalMethod(int value);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int DetourTarget(int value) => value + 1;

    private static int Detour(OriginalMethod original, int value) => original(value) + 100;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int IlTarget() => 42;

    public static string Run()
    {
        var results = new List<string>();
        try
        {
            int detourResult;
            using (var hook = new Hook(
                       GetMethod(nameof(DetourTarget)),
                       GetMethod(nameof(Detour))))
            {
                detourResult = DetourTarget(41);
            }

            if (detourResult != 142)
            {
                throw new InvalidOperationException($"MonoMod Hook returned {detourResult} instead of 142.");
            }

            results.Add("MONOMOD_HOOK_PASS");
        }
        catch (Exception exception)
        {
            results.Add($"MONOMOD_HOOK_FAIL: {exception.GetType().Name}: {exception.Message}");
        }

        try
        {
            int ilResult;
            using (var ilHook = new ILHook(GetMethod(nameof(IlTarget)), RewriteConstant))
            {
                ilResult = IlTarget();
            }

            if (ilResult != 43)
            {
                throw new InvalidOperationException($"MonoMod ILHook returned {ilResult} instead of 43.");
            }

            results.Add("MONOMOD_ILHOOK_PASS");
        }
        catch (Exception exception)
        {
            results.Add($"MONOMOD_ILHOOK_FAIL: {exception.GetType().Name}: {exception.Message}");
        }

        return string.Join(Environment.NewLine, results);
    }

    private static MethodInfo GetMethod(string name) =>
        typeof(RuntimeHookProbe).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new MissingMethodException(typeof(RuntimeHookProbe).FullName, name);

    private static void RewriteConstant(ILContext context)
    {
        var cursor = new ILCursor(context);
        if (!cursor.TryGotoNext(MoveType.After, instruction => instruction.MatchLdcI4(42)))
        {
            throw new InvalidOperationException("MonoMod ILHook could not find the test constant.");
        }

        cursor.Emit(OpCodes.Pop);
        cursor.Emit(OpCodes.Ldc_I4, 43);
    }
}
