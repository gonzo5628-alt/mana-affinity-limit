using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace ManaOdysseyThreeAffinityLimit
{
    /// <summary>
    /// Unified MANA ODYSSEY balance patch:
    /// - Mana remains the free base affinity; no more than two additional affinity slots.
    /// - Ordinary spell mana costs x1.5.
    /// - God-tier spell mana costs x0.9.
    /// - King- and Emperor-tier spell mana costs are unchanged.
    /// - Maximum mana reserve is not capped.
    /// </summary>
    public sealed class ThreeAffinityLimitMod : Mod
    {
        private const string HarmonyId = "custom.manaodyssey.threeaffinitylimit";
        private const float OrdinaryCostMultiplier = 1.5f;
        private const float GodCostMultiplier = 0.9f;

        public ThreeAffinityLimitMod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony(HarmonyId);
            var coreType = AccessTools.TypeByName("ManaOdyssey.Core.CompManaCore");
            if (coreType == null)
            {
                Log.Error("[MANA ODYSSEY Unified Patch] Could not find ManaOdyssey.Core.CompManaCore.");
                return;
            }

            // Affinity limit: preserve any lower capacity, but never allow over two
            // non-Mana affinities. Mana itself is the free base tree.
            var affinitySlotsGetter = AccessTools.PropertyGetter(coreType, "AffinitySlots");
            if (affinitySlotsGetter != null)
            {
                harmony.Patch(
                    affinitySlotsGetter,
                    postfix: new HarmonyMethod(
                        AccessTools.Method(typeof(ThreeAffinityLimitMod), nameof(CapAffinitySlots))));
                Log.Message("[MANA ODYSSEY Unified Patch] Affinity limit active: maximum two non-Mana affinities.");
            }
            else
            {
                Log.Error("[MANA ODYSSEY Unified Patch] Could not find CompManaCore.AffinitySlots.");
            }

            // Spell costs are calculated by MANA ODYSSEY code rather than stored
            // as a mana field in the SpellDef XML. Patch the helper that receives
            // a SpellDef and returns the resolved cost, after the game's own
            // stat factors and discounts have been applied.
            int patched = PatchSpellCostMethods(harmony, coreType.Assembly);
            if (patched > 0)
                Log.Message("[MANA ODYSSEY Unified Patch] Spell cost scaling active on " + patched + " ManaCostOf method(s).");
            else
                Log.Error("[MANA ODYSSEY Unified Patch] No compatible ManaCostOf method was found; spell costs were not changed.");
        }

        public static void CapAffinitySlots(ref int __result)
        {
            if (__result > 2)
                __result = 2;
        }

        private static int PatchSpellCostMethods(Harmony harmony, Assembly manaAssembly)
        {
            int patched = 0;
            Type spellDefType = AccessTools.TypeByName("ManaOdyssey.SpellDef");
            if (spellDefType == null)
            {
                Log.Error("[MANA ODYSSEY Unified Patch] Could not find ManaOdyssey.SpellDef.");
                return 0;
            }

            Type[] types;
            try
            {
                types = AccessTools.GetTypesFromAssembly(manaAssembly);
            }
            catch (Exception ex)
            {
                Log.Error("[MANA ODYSSEY Unified Patch] Could not inspect MANA ODYSSEY types: " + ex);
                return 0;
            }

            foreach (Type type in types)
            {
                MethodInfo[] methods;
                try
                {
                    methods = type.GetMethods(
                        BindingFlags.Public | BindingFlags.NonPublic |
                        BindingFlags.Static | BindingFlags.Instance |
                        BindingFlags.DeclaredOnly);
                }
                catch
                {
                    continue;
                }

                foreach (MethodInfo method in methods)
                {
                    if (method == null || method.Name != "ManaCostOf")
                        continue;

                    bool hasSpellDef = type == spellDefType;
                    ParameterInfo[] parameters = method.GetParameters();
                    for (int i = 0; i < parameters.Length && !hasSpellDef; i++)
                    {
                        Type parameterType = parameters[i].ParameterType;
                        if (parameterType == spellDefType ||
                            (parameterType.IsByRef && parameterType.GetElementType() == spellDefType))
                            hasSpellDef = true;
                    }

                    if (!hasSpellDef)
                        continue;

                    MethodInfo postfix = null;
                    if (method.ReturnType == typeof(float))
                        postfix = AccessTools.Method(typeof(ThreeAffinityLimitMod), nameof(ScaleFloatCost));
                    else if (method.ReturnType == typeof(double))
                        postfix = AccessTools.Method(typeof(ThreeAffinityLimitMod), nameof(ScaleDoubleCost));
                    else if (method.ReturnType == typeof(int))
                        postfix = AccessTools.Method(typeof(ThreeAffinityLimitMod), nameof(ScaleIntCost));

                    if (postfix == null)
                    {
                        Log.Warning("[MANA ODYSSEY Unified Patch] Skipped ManaCostOf with unsupported return type: " + method);
                        continue;
                    }

                    harmony.Patch(method, postfix: new HarmonyMethod(postfix));
                    patched++;
                    Log.Message("[MANA ODYSSEY Unified Patch] Patched spell cost method: " + method.DeclaringType.FullName + "." + method.Name);
                }
            }

            return patched;
        }

        public static void ScaleFloatCost(object __instance, object[] __args, ref float __result)
        {
            float multiplier = GetCostMultiplier(__instance, __args);
            if (multiplier > 0f)
                __result *= multiplier;
        }

        public static void ScaleDoubleCost(object __instance, object[] __args, ref double __result)
        {
            float multiplier = GetCostMultiplier(__instance, __args);
            if (multiplier > 0f)
                __result *= multiplier;
        }

        public static void ScaleIntCost(object __instance, object[] __args, ref int __result)
        {
            float multiplier = GetCostMultiplier(__instance, __args);
            if (multiplier > 0f)
                __result = (int)Math.Round(__result * multiplier, MidpointRounding.AwayFromZero);
        }

        private static float GetCostMultiplier(object instance, object[] args)
        {
            string tier = GetSpellTier(instance);
            if (tier == null && args != null)
            {
                for (int i = 0; i < args.Length && tier == null; i++)
                    tier = GetSpellTier(args[i]);
            }

            if (string.IsNullOrEmpty(tier))
                return 0f;

            if (tier.EndsWith("God", StringComparison.OrdinalIgnoreCase))
                return GodCostMultiplier;

            if (tier.EndsWith("Emperor", StringComparison.OrdinalIgnoreCase) ||
                tier.EndsWith("King", StringComparison.OrdinalIgnoreCase))
                return 0f; // No change.

            // Novice, Adept, Expert, Saint and any future non-excluded tier.
            return OrdinaryCostMultiplier;
        }

        private static string GetSpellTier(object value)
        {
            if (value == null)
                return null;

            Type type = value.GetType();
            if (type.Name != "SpellDef" && type.FullName != "ManaOdyssey.SpellDef")
                return null;

            try
            {
                FieldInfo field = AccessTools.Field(type, "tier");
                object tierValue = field != null ? field.GetValue(value) : null;
                if (tierValue == null)
                {
                    PropertyInfo property = AccessTools.Property(type, "tier");
                    if (property == null)
                        property = AccessTools.Property(type, "Tier");
                    if (property != null)
                        tierValue = property.GetValue(value, null);
                }

                return tierValue == null ? null : tierValue.ToString();
            }
            catch (Exception ex)
            {
                Log.Warning("[MANA ODYSSEY Unified Patch] Could not read a spell tier: " + ex.Message);
                return null;
            }
        }
    }
}
