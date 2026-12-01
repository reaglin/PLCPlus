---
title: Feedback control: PV, SP, CV
---

# Feedback control: PV, SP, CV

| Term | Means |
|---|---|
| **PV**, process variable | what is measured (temperature, level) |
| **SP**, set point | where the PV should be |
| **CV**, controller output | what the controller changes (heater %, valve %); also called the manipulated variable (MV) |
| **error** | SP − PV (or PV − SP, acting directly) |
| **dead time** | how long before a change of CV starts to move the PV |
| **time constant** | how long the PV takes to go 63 % of the way after a step, counted from the end of the dead time |

- **On/off control:** the output is fully on or off, with a deadband (a thermostat's differential). Simple; the PV swings.
- **Direction:** heating, filling: output on when the PV is low. Cooling, draining: output on when the PV is high.

*Sources: ANSI/ISA-51.1, Process Instrumentation Terminology (controlled variable, manipulated variable); CV for the controller output is Allen-Bradley's name (Rockwell 1756-RM006).*
