using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;

using (var h = new ManejadorDemo())
{
    Console.WriteLine($"¿inválido? {h.IsInvalid}");
}
Console.WriteLine("liberado por el SafeHandle");

class ManejadorDemo : SafeHandleZeroOrMinusOneIsInvalid
{
    public ManejadorDemo() : base(ownsHandle: true) => SetHandle(Marshal.AllocHGlobal(16));

    protected override bool ReleaseHandle()
    {
        Marshal.FreeHGlobal(handle);
        Console.WriteLine("ReleaseHandle: memoria nativa devuelta");
        return true;
    }
}
