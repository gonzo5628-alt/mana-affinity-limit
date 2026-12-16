using HarmonyLib;
using Verse;

namespace ManaOdysseyThreeAffinityLimit
{
    public sealed class ThreeAffinityLimitMod : Mod
    {
        private const string HarmonyId = "custom.manaodyssey.threeaffinitylimit";

        public ThreeAffinityLimitMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony(HarmonyId);
            var coreType = AccessTools.TypeByName("ManaOdyssey.Core.CompManaCore");
            if (coreType == null)
            {
                Log.Error("[Three Affinity Limit] Could not find ManaOdyssey.Core.CompManaCore. Is MANA ODYSSEY installed and loaded?");
                return;
            }
            var getter = AccessTools.PropertyGetter(coreType, "AffinitySlots");
            if (getter == null)
            {
                Log.Error("[Three Affinity Limit] Could not find CompManaCore.AffinitySlots. The MANA ODYSSEY version may have changed.");
                return;
            }
            var postfixMethod = AccessTools.Method(typeof(ThreeAffinityLimitMod), nameof(CapAffinitySlots));
            harmony.Patch(getter, postfix: new HarmonyMethod(postfixMethod));
            Log.Message("[Three Affinity Limit] Active: maximum two non-Mana affinities per mage.");
        }

        public static void CapAffinitySlots(ref int __result)
        {
            if (__result > 2)
                __result = 2;
        }
    }
}
