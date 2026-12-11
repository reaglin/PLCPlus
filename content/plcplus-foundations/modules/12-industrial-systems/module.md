---
id: plc.m12
number: 12
title: Industrial systems
status: ready
minutes: 285
prerequisites: [plc.m8]
outcomes:
  - plc.m12.o1: Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection.
  - plc.m12.o2: Describe machine safety systems (emergency stops, stop categories, two-channel guards, safety relays and safety PLCs) and what an ordinary PLC program must leave to them.
  - plc.m12.o3: Control a motor through a variable-frequency drive: run and stop it, send its speed reference within limits, and handle its at-speed and fault signals and the fault reset.
  - plc.m12.o4: Read the same instructions and addresses in the Allen-Bradley, Siemens and IEC 61131-3 dialects.
topics:
  - HMI concepts
  - Industrial networks and a heartbeat watchdog
  - Machine safety systems
  - Variable-frequency drives
  - Vendor dialects
---

A PLC is rarely alone. An operator watches and runs the machine from an **HMI** (a touch screen); the PLC talks to remote I/O, drives and other PLCs over an **industrial network**; a **safety system** stands beside it, stopping the machine when a guard opens or someone presses an emergency stop; and many motors run on **variable-frequency drives** that the PLC tells how fast to turn.

This module is about those neighbours: what each does, what the PLC program does for it, and what must never be left to an ordinary PLC program (safety). Each item has a machine to program, except the last, which compares how Allen-Bradley, Siemens and the IEC standard name the same things, the dialects you will meet in real plants.

The machines are new again: an **HMI message** that shows words for the numbers the PLC sends, a **remote I/O rack** whose network cable you can unplug, a **two-channel guard**, and **drives** that ramp their motors up and down and trip on overload. You will use seal-ins and set/reset coils (module 5), timers (module 6), MOVE and compares (module 7) and states (module 8).
