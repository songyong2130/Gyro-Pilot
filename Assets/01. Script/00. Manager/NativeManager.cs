using UnityEngine;
using _02_Scripts.Plugin;

namespace _02_Scripts.Manager
{
    public class NativeManager : MonoBehaviour
    {
        public static int Scan()
        {
            return NativePlugin.SB_Scan();
        }
        public static int GyroscopeStart()
        {
            return NativePlugin.SB_StartGyroscope();
        }
        public static int GyroscopeEnd()
        {
            return NativePlugin.SB_StopGyroscope();
        }
        public static int GyroscopeRead(out float x, out float y, out float z)
        {
            return NativePlugin.SB_ReadGyroscope(out x,out y,out z);
        }
    }
}