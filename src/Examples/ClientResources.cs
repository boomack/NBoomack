namespace Examples
{
    internal static class ClientResources
    {
        public static Stream OpenClientResourceStream(string name)
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            return assembly.GetManifestResourceStream(typeof(ClientResources), "ClientResources." + name)
                ?? throw new ArgumentException("Resource not found: " + typeof(Program).Namespace + "." + name, nameof(name));
        }
    }
}
