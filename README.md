# MANA ODYSSEY — Three Affinity Limit + 900 Mana Cap (legacy 1.0 branch)

This branch preserves the original 1.0 affinity-limiter baseline and adds the 900 maximum mana reserve cap.

## Behaviour
- The Mana tree remains available and does not consume an affinity slot.
- A pawn can have at most two non-Mana affinities.
- The final maximum mana reserve returned by CompManaCore.MaxMana is capped at 900.
- Spell costs and mana regeneration are unchanged.

## Build
Pushes to this branch build on a Windows GitHub Actions runner. The workflow compiles against a minimal compile-time Assembly-CSharp stub; that stub is not packaged. Harmony is restored from NuGet and is not bundled because RimWorld loads Harmony separately.

## Install
Download the ZIP artifact from this branch's successful Actions run, extract the contained mod folder into RimWorld/Mods, and load it after Harmony and MANA ODYSSEY.

Use only one version of this patch at a time; all versions intentionally share the same package ID.
