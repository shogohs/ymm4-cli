using System;
using System.IO;
using System.Reflection.PortableExecutable;

const uint ReadyToRunSignature = 0x00525452;
using var pe = new PEReader(File.OpenRead(args[0]));
var header = pe.PEHeaders.CorHeader?.ManagedNativeHeaderDirectory;
if (header is not { Size: >= sizeof(uint) } directory ||
    pe.GetSectionData(directory.RelativeVirtualAddress).GetReader().ReadUInt32() != ReadyToRunSignature)
{
    Console.Error.WriteLine($"ReadyToRun header missing: {args[0]}");
    return 1;
}

return 0;
