using System.Reflection;
using System.Runtime.Loader;

public sealed class DirectoryAssemblyLoadContext : AssemblyLoadContext
{
    private readonly string _assemblyDirectory;

    public DirectoryAssemblyLoadContext(string entryAssemblyPath)
    {
        _assemblyDirectory = Path.GetDirectoryName(entryAssemblyPath)
            ?? throw new ArgumentException("Entry assembly path has no directory.", nameof(entryAssemblyPath));
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        var assemblyPath = Path.Combine(_assemblyDirectory, $"{assemblyName.Name}.dll");
        return File.Exists(assemblyPath) ? LoadFromAssemblyPath(assemblyPath) : null;
    }
}
