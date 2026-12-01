---
title: Machine safety systems
---

# Machine safety systems

- Safety functions use **safety-rated** devices: safety relays, safety PLCs (GuardLogix, Siemens F-CPUs), safety drives' **Safe Torque Off**. An ordinary PLC program is not a safety function.
- **Emergency stop:** red on yellow; latching; normally closed contacts (a broken wire stops the machine) that are positive opening (a welded contact is still forced open); category 0 or 1; releasing it does not restart: **manual reset** (acting on release of the button), then Start.

| Stop category (IEC 60204-1) | |
|---|---|
| 0 | power removed at once (coasts) |
| 1 | controlled stop, then power removed |
| 2 | controlled stop, power left on |

- **Two channels:** both must agree; a disagreement longer than the discrepancy time locks out until fixed and both channels have opened.
- **Risk assessment:** ISO 12100. **Performance level** PL a–e: ISO 13849-1. **SIL** 1–3: IEC 62061.
- Never bypass a safety device. Lock out and tag out before going inside (OSHA 29 CFR 1910.147).

*Sources: IEC 60204-1 and NFPA 79 (electrical equipment of machines); ISO 13850 (emergency stop); IEC 60947-5-1 Annex K (positive opening); ISO 12100; ISO 13849-1 (including manual reset on release of the actuator); IEC 62061; OSHA 29 CFR 1910.147.*
