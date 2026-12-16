using HarmonyLib;
using Verse;

namespace ManaOdysseyThreeAffinityLimit
{
    /// <summary>
    /// Keeps the Mana tree as the free base affinity, caps additional affinity slots at two,
    /// and caps the actual maximum mana reserve at 900.
    /// </summary>
    public sealed class ThreeAffinityLimitMod : Mod
    {
        private const string HarmonyId = "custom.manaodyssey.threeaffinitylimit";
        private const float MaxManaCap = 900f;

        public ThreeAffinityLimitMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony(HarmonyId);
            var coreType = AccessTools.TypeByName("ManaOdyssey.Core.CompManaCore");
            if (coreType == null)
            {
                Log.Error("[Three Affinity Limit] Could not find ManaOdyssey.Core.CompManaCore. Is MANA ODYSSEY installed and loaded?");
                return;
            }

            // Keep the affinity limit independent: a change to one property should not
            // prevent the mana-cap patch from being installed (or vice versa).
            var affinitySlotsGetter = AccessTools.PropertyGetter(coreType, "AffinitySlots");
            if (affinitySlotsGetter != null)
            {
                var affinityPostfix = AccessTools.Method(
                    typeof(ThreeAffinityLimitMod),
                    nameof(CapAffinitySlots));
                harmony.Patch(
                    affinitySlotsGetter,
                    postfix: new HarmonyMethod(affinityPostfix));
                Log.Message("[Three Affinity Limit] Active: maximum two non-Mana affinities per mage.");
            }
            else
            {
                Log.Error("[Three Affinity Limit] Could not find CompManaCore.AffinitySlots. The MANA ODYSSEY version may have changed.");
            }

            // CompManaCore.MaxMana is the final mana-reserve value used by the core.
            // Its getter returns a float in the inspected MANA ODYSSEY assembly.
            var maxManaGetter = AccessTools.PropertyGetter(coreType, "MaxMana");
            if (maxManaGetter != null)
            {
                var manaPostfix = AccessTools.Method(
                    typeof(ThreeAffinityLimitMod),
                    nameof(CapMaxMana));
                harmony.Patch(
                    maxManaGetter,
                    postfix: new HarmonyMethod(manaPostfix));
                Log.Message("[Three Affinity Limit] Mana reserve cap active: 900.");
            }
            else
            {
                Log.Error("[Three Affinity Limit] Could not find CompManaCore.MaxMana. The MANA ODYSSEY version may have changed.");
            }
        }

        public static void CapAffinitySlots(ref int __result)
        {
            if (__result > 2)
                __result = 2;
        }

        public static void CapMaxMana(ref float __result)
        {
            if (__result > MaxManaCap)
                __result = MaxManaCap;
        }
    }
}
