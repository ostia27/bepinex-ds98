using System;
using System.Reflection;
using System.Runtime.Loader;

namespace BepInEx.NET.CoreCLR
{
    public static class NativeEntrypoint
    {
        public static int Initialize(IntPtr args, int sizeBytes)
        {
            var currentAssembly = typeof(NativeEntrypoint).Assembly;
            var currentContext = AssemblyLoadContext.GetLoadContext(currentAssembly);

            if (currentContext != AssemblyLoadContext.Default && !string.IsNullOrEmpty(currentAssembly.Location))
            {
                var defaultAssembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(currentAssembly.Location);
                var startupHookType = defaultAssembly.GetType("StartupHook", throwOnError: true);
                var initMethod = startupHookType.GetMethod("Initialize", BindingFlags.Public | BindingFlags.Static);
                initMethod.Invoke(null, null);
                return 0;
            }

            StartupHook.Initialize();
            return 0;
        }
    }
}
