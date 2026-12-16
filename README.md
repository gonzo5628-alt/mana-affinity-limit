# MANA ODYSSEY — Three Affinity Limit

A RimWorld 1.6 compatibility patch for MANA ODYSSEY.

## Behaviour
- The Mana tree remains available and does not consume an affinity slot.
- A pawn can have at most **two non-Mana affinities** (Mana + up to two selected affinities).
- Lower vanilla slot counts are preserved.

## Build
Every push and manual workflow run builds the mod on a Windows GitHub Actions runner. The workflow compiles against a minimal compile-time Assembly-CSharp stub; the stub is **not included** in the released mod. Harmony is restored from NuGet and is not bundled because the game loads the Harmony mod separately.

Download the ZIP from the successful Actions run's Artifacts section, extract the contained mod folder into RimWorld/Mods, and load it after Harmony and MANA ODYSSEY.

## Compatibility
Designed for Rimworld 1.6 and MANA ODYSSEY versions whose type is ManaOdyssey.Core.CompManaCore and whose AffinitySlots getter returns an integer. It logs an error if that target cannot be found.
