---
title: HMI
---

# HMI

- An HMI reads and writes the PLC's **tags** over the network: indicators read, buttons and entries write.
- A **multistate indicator** shows words for a number: the PLC sends the number, the HMI holds the words.
- **Status number pattern:** MOVE the default first; one rung per state after it; the most important last (the last write wins).
- **ISA-101:** grey backgrounds; colour kept for abnormal; words and shapes, not colour alone.
- An HMI is **not** a safety device: the emergency stop is hardwired.

*Sources: ANSI/ISA-101.01, Human Machine Interfaces for Process Automation Systems; Rockwell Automation FactoryTalk View Machine Edition user documentation (multistate indicators).*
