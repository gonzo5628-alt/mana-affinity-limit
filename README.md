# MANA ODYSSEY — Unified Balance Patch 1.2.0

A single RimWorld 1.6 compatibility patch for MANA ODYSSEY.

## Affinities
- Mana remains the free base affinity.
- A pawn may have at most **two additional non-Mana affinities**.
- Any lower capacity already calculated by MANA ODYSSEY is preserved.

## Spell mana costs
- Ordinary tiers (Novice, Adept, Expert, Saint): **1.5×** base mana cost.
- God tier: **0.9×** base mana cost (10% cheaper).
- King and Emperor tiers: unchanged.
- The patch scales the resolved spell mana cost after MANA ODYSSEY's regular mana-cost stat factors are calculated.
- Mana regeneration is unchanged.

## Mana reserve
- No maximum mana reserve cap is imposed by this patch. The previous 900 cap has been removed.

## Build and install
Pushes and manual workflow runs build the mod on a Windows GitHub Actions runner. The workflow compiles against a minimal compile-time Assembly-CSharp stub; the stub is **not packaged**. Harmony is restored from NuGet and is not bundled because RimWorld loads Harmony separately.

Download the ZIP artifact from a successful Actions run, extract the contained mod folder into `RimWorld/Mods`, and load it after Harmony and MANA ODYSSEY. Use only one copy/version of this custom patch at a time because its package ID is kept stable for save compatibility.

## Compatibility and diagnostics
Designed for RimWorld 1.6 and MANA ODYSSEY versions exposing `ManaOdyssey.Core.CompManaCore.AffinitySlots`, `ManaOdyssey.SpellDef` and a compatible `ManaCostOf` method. At startup, the mod logs the cost method(s) it patches. If no compatible method is found, the log reports that spell costs were not changed.
