---
title: Running a motor on a drive
minutes: 90
equipment: [the lab's PLC trainer, a variable-frequency drive (such as a PowerFlex 525) and its motor, Start, Stop and Reset buttons, an analog output or a network connection to the drive, the drive's manual]
---

*An example lab exercise, to show the shape. The real lab exercises come from the instructors (Ron, 2026-11-15).*

**Before the lab:** finish 12.4 in PLC+. Read the drive manual's pages on 2-wire control and the speed reference.

## Safety first

A drive holds a dangerous voltage on its DC bus for minutes after the power is off: wait the time on its label before touching its terminals. Only your lab instructor changes the drive's wiring and parameters. Keep clear of the motor's shaft. Follow your lab's lockout/tagout.

## What you do

1. **With your instructor,** set the drive for 2-wire control and a speed reference from the PLC, with 3 s ramps. Note its 2-wire mode (on a PowerFlex 525, t064: edge-triggered or level-sensitive): it decides whether the drive restarts after a reset while Run is held.
2. **Program** Start and Stop (a seal-in on Run), the speed reference held between 10 and 60 Hz, an At speed lamp and a Fault lamp, and a fault reset; a fault drops Run.
3. **Run it** at 20, 40 and 60 Hz. Time the ramps. If your lab has a tachometer, measure the shaft speed: is it 120 × f ÷ poles, less the slip?
4. **Cause a fault** your instructor chooses, and reset it. Does the motor wait for Start?

## Show your lab instructor

- The motor at three speeds, and your measured shaft speeds.
- A fault, the reset, and the motor waiting for Start.
