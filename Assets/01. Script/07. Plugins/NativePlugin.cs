using System.Runtime.InteropServices;

namespace _02_Script.Plugin {
    public static class NativePlugin
    {
        [DllImport("SenseBridge",CallingConvention = CallingConvention.Cdecl)]
        public static extern int SB_Scan();
    }
}