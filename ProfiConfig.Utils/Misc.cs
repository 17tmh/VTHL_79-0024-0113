using System.Reflection;

namespace ProfiConfig.Utils
{
    public static class Misc
    {
        public static string GetThreadId() => $"ThreadId = {Environment.CurrentManagedThreadId}";

        public static void GetAssemblyMetadata(Type assemblyType,
                                               out string? name,
                                               out string? informationalVersion,
                                               out string? authors,
                                               out string? copyright)
        {
            Assembly assembly = assemblyType.Assembly;
            name = assembly.GetName().Name;
            informationalVersion = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            authors = assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company;
            copyright = assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright;
        }
    }


}
