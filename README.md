# MANA ODYSSEY — Three Affinity Limit + 900 Mana Cap

A RimWorld 1.6 compatibility patch for MANA ODYSSEY.

## Behaviour
- The Mana tree remains available and does not consume an affinity slot.
- A pawn can have at most **two non-Mana affinities** (Mana + up to two selected affinities).
- Lower vanilla affinity slot counts are preserved.
- The final maximum mana reserve returned by `CompManaCore.MaxMana` is capped at **900**.
- Spell costs and mana regeneration are not modified.

## Build
Every push and manual workflow run builds the mod on a Windows GitHub Actions runner. The workflow compiles against a minimal compile-time Assembly-CSharp stub; the stub is **not included** in the released mod. Harmony is restored from NuGet and is not bundled because the game loads the Harmony mod separately.

Download the ZIP from the successful Actions run's Artifacts section, extract the contained mod folder into `RimWorld/Mods`, and load it after Harmony and MANA ODYSSEY.

## Compatibility
Designed for RimWorld 1.6 and MANA ODYSSEY versions exposing `ManaOdyssey.Core.CompManaCore.AffinitySlots` and `MaxMana`. The latter was confirmed in the supplied AManaOdyssey assembly to return a floating-point value. The mod logs an error if either target cannot be found.
