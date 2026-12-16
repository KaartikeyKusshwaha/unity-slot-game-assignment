# Submission verification

Verified on 16 December 2026 using Unity 6000.6.7f1 and Microsoft Edge on Windows.

- `ProjectBuilder.VerifyLogic` passed all 64 exact outcomes: exactly four win, with their configured payouts. It also checks stakes, duplicate input, interrupted rounds, save migration, corrupt-save recovery and insufficient credits.
- `RuntimeVerification.Run` passed in Play Mode: menu/play, guarded lever input, locked controls, zoom, exact reel landing, pending payout, single collection, automatic loss return, reduced motion, saved volume/mute, reset/menu, reveal accents, reel ticks, payout count-up and motor cleanup. Lever checks confirm one attached knob and a continuous release pose after dragging.
- Challenge checks passed: separate 500-credit wallet, fixed 25-credit stake, five spins, cancelled short drags, one charge per accepted drag, saved progress, final-spin rewards, results, blocked sixth spin and confirmed restart.
- The final purple/pink/red WebGL export completed successfully with exit code 0. A separate C# compilation completed with zero warnings and zero errors.
- Edge loaded that final build over local HTTP. A short drag left normal credits at 1,200; a full drag deducted exactly 10 and returned to the cabinet at 1,190 after a non-match.
- In Edge, a fresh challenge started at 500. Space completed the first spin at 475. Refreshing offered Resume and restored 475 credits and 1 of 5. Four further lever taps completed the journey at 375 after five non-winning spins. The results ticket reported those values, and another Space press did not start a sixth spin. Returning to Normal Play retained its separate 1,190 credits.
- Edge layouts were inspected at the default desktop size, 1024x768 and 390x844. Portrait lever taps worked, menu and results remained usable, and the reduced-motion toggle changed state. These are browser viewport checks, not physical-phone certification. Temporary viewport overrides were reset afterward.
- The final Edge session reported no warning or error console entries.
- All 16 supplied PNGs are scene dependencies, with no supplementary image textures. SHA256 comparison against the supplied archive confirmed that all 17 original files remain byte-for-byte unchanged.

The bundled effects are validated as runtime events; speaker loudness and subjective mixing still depend on the browser and local device. Reel motion uses coroutines in `ReelView` rather than AnimationClip assets. Saves are local to the browser and origin.

Unity's batch editor logged an internal SearchDatabase indexing exception during scene verification; gameplay verification and the WebGL build still completed successfully. No corresponding game exception was observed in the final Edge run.

## Lever visibility follow-up

The open browser had Reduced Motion enabled, which intentionally suppresses the lever animation. It was changed to OFF and persisted across a refresh. The round sequence now waits for a 0.38-second pull, 0.14-second hold and 0.45-second return before zooming. The Play Mode regression check verifies the full pulled pose and upright return before the ZoomingIn state. Full runtime verification and the rebuilt WebGL export passed.

In Edge, a lever tap and a Space press each deducted one 10-credit stake and completed normally. A screenshot during the Space-triggered round visibly showed the attached lever swung down while the cabinet remained in its standing view. The final refreshed run produced no new warning/error console entries. The export now versions loader/runtime/data URLs using build fingerprints to prevent mixing cached files from different exports; an intermediate load during the rebuild had encountered that mismatch.
