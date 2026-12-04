using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace AcadDevices.DbEditor
{
    /// <summary>Resolves the packaged ClosedXML dependencies when a CAD host has no binding redirects for them.</summary>
    internal sealed class SpreadsheetBindings : IDisposable
    {
        private static readonly HashSet<string> Redirected = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "System.Buffers", "System.Memory", "System.Numerics.Vectors", "System.Runtime.CompilerServices.Unsafe"
        };

        private readonly string directory = Path.GetDirectoryName(typeof(SpreadsheetBindings).Assembly.Location);

        internal SpreadsheetBindings()
        {
            AppDomain.CurrentDomain.AssemblyResolve += Resolve;
        }

        public void Dispose()
        {
            AppDomain.CurrentDomain.AssemblyResolve -= Resolve;
        }

        private Assembly Resolve(object sender, ResolveEventArgs args)
        {
            var requested = new AssemblyName(args.Name);
            if (!Redirected.Contains(requested.Name) || args.RequestingAssembly == null ||
                args.RequestingAssembly.IsDynamic || !string.Equals(
                    Path.GetDirectoryName(args.RequestingAssembly.Location), directory, StringComparison.OrdinalIgnoreCase))
                return null;

            var path = Path.Combine(directory, requested.Name + ".dll");
            if (!File.Exists(path))
                return null;
            var available = AssemblyName.GetAssemblyName(path);
            if (requested.Version > available.Version ||
                !requested.GetPublicKeyToken().SequenceEqual(available.GetPublicKeyToken()))
                return null;
            return Assembly.LoadFrom(path);
        }
    }
}
