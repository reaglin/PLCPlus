---
title: Tuning a loop
---

# Tuning a loop

| On the trend | Try |
|---|---|
| settles short of the set point | add the integral (TI) |
| creeps up very slowly | raise KP a little, or shorten TI |
| swings quickly and does not settle | lower KP |
| big overshoot, then long, slow swings | lengthen TI |
| output jitters | reduce or remove TD |

1. In manual, step the output and note the **dead time**, the **time constant** and the direction.
2. P only, small KP; raise it until the response is brisk with little overshoot.
3. Add TI ≈ the time constant; lengthen it if it overshoots.
4. Test with a set-point change **and** a disturbance.
5. One change at a time; write each down. Go to manual at once if the PV heads for a limit.

Ziegler–Nichols (1942): find the gain at which the loop just oscillates (Ku, its period Pu), then for PI: KP ≈ 0.45 Ku, TI ≈ Pu ÷ 1.2. Aggressive; most tuners soften it.

*Sources: J. G. Ziegler and N. B. Nichols, "Optimum Settings for Automatic Controllers", Transactions of the ASME 64 (1942); Rockwell Automation 1756-RM006.*
