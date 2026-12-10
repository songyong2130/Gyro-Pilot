using System.Runtime.InteropServices;

namespace _02_Scripts.Plugin 
{
    public static class NativePlugin
    {
        [DllImport("SenseBridge", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SB_Scan();

        [DllImport("SenseBridge", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SB_StartGyroscope();

        [DllImport("SenseBridge", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SB_StopGyroscope();

        [DllImport("SenseBridge", CallingConvention = CallingConvention.Cdecl)]
        public static extern int SB_ReadGyroscope(
            out float x,
            out float y,
            out float z
        );
    }
}