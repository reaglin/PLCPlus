---
title: Variable-frequency drives
---

# Variable-frequency drives

- **Synchronous speed = 120 × f ÷ poles** rpm: a 4-pole motor is 1800 rpm at 60 Hz, 900 at 30 Hz; it runs a little slower (slip).
- **Volts per hertz:** voltage kept in proportion to frequency (460 V at 60 Hz ≈ 7.7 V/Hz).
- **Ramps:** acceleration and deceleration times; *at speed* once the frequency reaches the reference.

| PLC → drive | drive → PLC |
|---|---|
| Run (Forward / Reverse) | running |
| speed reference (Hz; 0–10 V, 4–20 mA, or over the network) | at speed |
| fault reset | fault (and its code) |

- **2-wire:** Run on = run. **3-wire:** momentary Start and Stop.
- Clamp the reference to the machine's range (a minimum keeps the motor cooled).
- A fault stops the output at once; **drop Run** in the program so a reset does not restart the machine.
- Run off is a normal stop; safety stops use the drive's **Safe Torque Off**.

*Sources: NEMA MG 1, Motors and Generators (synchronous speed, slip); Rockwell Automation PowerFlex 525 user manual, 520-UM001 (control wiring, faults, Safe Torque Off).*
