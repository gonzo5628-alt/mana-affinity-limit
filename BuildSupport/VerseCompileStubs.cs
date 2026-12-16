// Compile-time-only stubs for RimWorld's Verse API.
// This assembly is NOT copied into the packaged mod. At runtime, RimWorld supplies Assembly-CSharp.dll.
namespace Verse
{
    public class ModContentPack { }

    public class Mod
    {
        public Mod(ModContentPack content) { }
    }

    public static class Log
    {
        public static void Message(string message) { }
        public static void Warning(string message) { }
        public static void Error(string message) { }
    }
}
