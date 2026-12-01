---
title: Feedback control: PV, SP, CV
---

# Feedback control: PV, SP, CV

| Term | Means |
|---|---|
| **PV**, process variable | what is measured (temperature, level) |
| **SP**, set point | where the PV should be |
| **CV**, control variable | what the controller changes (heater %, valve %) |
| **error** | SP − PV (or PV − SP, acting directly) |
| **dead time** | how long before a change of CV starts to move the PV |
| **time constant** | roughly how long the PV takes to go most (63 %) of the way after a step |

- **On/off control:** the output is fully on or off, with a deadband (a thermostat's differential). Simple; the PV swings.
- **Direction:** heating, filling: output on when the PV is low. Cooling, draining: output on when the PV is high.

*Source: the book's own words; the terms are those of ISA-5.1 and of every process control text.*
