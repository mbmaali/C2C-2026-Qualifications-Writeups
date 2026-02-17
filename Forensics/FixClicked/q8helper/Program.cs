using System;
using System.IO;
using System.Reflection;

if (args.Length != 3)
{
    Console.Error.WriteLine("Usage: q8helper <assemblyPath> <resourceName> <outputPath>");
    Environment.Exit(1);
}

var asmPath = Path.GetFullPath(args[0]);
var resourceName = args[1];
var outputPath = Path.GetFullPath(args[2]);

var asm = Assembly.LoadFile(asmPath);
using var stream = asm.GetManifestResourceStream(resourceName);
if (stream == null)
{
    Console.Error.WriteLine($"Resource not found: {resourceName}");
    Environment.Exit(2);
}

using var ms = new MemoryStream();
stream.CopyTo(ms);
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
File.WriteAllBytes(outputPath, ms.ToArray());
Console.WriteLine($"Wrote {ms.Length} bytes to {outputPath}");
