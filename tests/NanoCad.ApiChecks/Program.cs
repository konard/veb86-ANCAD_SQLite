// Scanner adapted from veb86/TeplovPrint-AutoCAD, tests/NcadBatchPlot.Tests (see LICENSE).
using NanoCad.ApiChecks;

var used = NanoCadApiStubs.FindHostApiReferences(args.Single());
if (used.Count == 0)
    throw new InvalidDataException("Expected nanoCAD API references.");

foreach (var version in new[] { "24", "25", "26" })
{
    var api = Path.Combine(AppContext.BaseDirectory, version);
    var defined = NanoCadApiStubs.FindDefinedMembers(api);
    var stubs = NanoCadApiStubs.FindStubs(api);
    Console.WriteLine($"nanoCAD {version}: checking {used.Count} references, {stubs.Count} stubs");
    foreach (var member in used.Where(m => !defined.Contains(m) || stubs.Contains(m)))
    {
        Console.Error.WriteLine($"nanoCAD {version}: missing or unimplemented {member}");
        Environment.ExitCode = 1;
    }
}
