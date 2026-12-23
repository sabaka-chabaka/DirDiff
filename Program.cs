using System.Security.Cryptography;

if (args.Length < 2)
{
    Console.WriteLine("Usage: folderdiff <path> <path>");
    return;
}

var pathFirstDir = Path.GetFullPath(args[0]);
var pathSecondDir = Path.GetFullPath(args[1]);

if (!Directory.Exists(pathFirstDir) || !Directory.Exists(pathSecondDir))
{
    Console.WriteLine("Any of folder isn't exists.");
}

var comparer = OperatingSystem.IsWindows() 
    ? StringComparer.OrdinalIgnoreCase
    : StringComparer.Ordinal;
    
var filesFirst = Directory.EnumerateFiles(pathFirstDir, "*", SearchOption.AllDirectories)
    .Select(f => Path.GetRelativePath(pathFirstDir, f))
    .ToHashSet(comparer);
    
var filesSecond = Directory.EnumerateFiles(pathSecondDir, "*", SearchOption.AllDirectories)
    .Select(f => Path.GetRelativePath(pathSecondDir, f))
    .ToHashSet(comparer);

foreach (var file in filesFirst.Except(filesSecond, comparer).Order())
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"[-] {file}");
}

foreach (var file in filesSecond.Except(filesFirst, comparer).Order())
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"[+] {file}");
}

foreach (var file in filesFirst.Intersect(filesSecond, comparer).Order())
{
    string fullPathFirst = Path.Combine(pathFirstDir, file);
    string fullPathSecond = Path.Combine(pathSecondDir, file);

    if (!AreFilesEqual(fullPathSecond, fullPathFirst))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[M] {file}");
    }
}

Console.ResetColor();

static bool AreFilesEqual(string st, string nd)
{
    var infoFirst =  new FileInfo(st);
    var infoSecond = new FileInfo(nd);

    if (infoFirst.Length != infoSecond.Length)
        return false;

    using var streamFirst = File.OpenRead(st);
    using var streamSecond = File.OpenRead(nd);

    byte[] hashFirst = SHA256.HashData(streamFirst);
    byte[] hashSecond = SHA256.HashData(streamSecond);
    
    return hashFirst.AsSpan().SequenceEqual(hashSecond);
}