# MANA ODYSSEY — Unified Balance Patch 1.3.0

A single RimWorld 1.6 compatibility patch for MANA ODYSSEY.

## Affinities
- Mana remains the free base affinity.
- A pawn may have at most **two additional non-Mana affinities**.
- Any lower capacity already calculated by MANA ODYSSEY is preserved.

## Spell mana costs
- Ordinary tiers (Novice, Adept, Expert, Saint): **1.5×** base mana cost.
- God tier: **0.9×** base mana cost (10% cheaper).
- King and Emperor tiers: unchanged.
- Mana regeneration is unchanged.

## Full mana exhaustion
- The post-effect debuff from **Mana Unbound** is `MO_Mana_Spent`.
- Its duration is increased from **30 seconds (1,800 ticks)** to **five in-game minutes (18,000 ticks)**.
- The debuff's existing effect (severely reduced consciousness) is preserved. No mana reserve cap is imposed.

## Build and install
Pushes and manual workflow runs build the mod on a Windows GitHub Actions runner. The workflow compiles against a minimal compile-time Assembly-CSharp stub; the stub is **not packaged**. Harmony is restored from NuGet and is not bundled because RimWorld loads Harmony separately.

Download the ZIP artifact from a successful Actions run, extract the contained mod folder into `RimWorld/Mods`, and load it after Harmony and MANA ODYSSEY. Use only one copy/version of this custom patch at a time because its package ID is kept stable for save compatibility.

## Compatibility and diagnostics
Designed for RimWorld 1.6 and MANA ODYSSEY versions exposing `ManaOdyssey.Core.CompManaCore.AffinitySlots`, `ManaOdyssey.SpellDef` and a compatible `ManaCostOf` method. The patch also targets the existing `MO_Mana_Spent` HediffDef. At startup, the mod logs the cost method(s) it patches. If no compatible method is found, the log reports that spell costs were not changed.
