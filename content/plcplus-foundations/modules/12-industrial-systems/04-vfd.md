---
id: plc.m12.vfd
title: Variable-frequency drives
minutes: 55
objectives: [plc.m12.o3]
builds-on: plc.m12.safety
example: u12.fan-vfd
exercise: u12.conveyor-vfd
lab: [lab-12-vfd]
reference: [vfd]
---

# Variable-frequency drives

An AC induction motor on a contactor runs at one speed, set by the supply's frequency. A **variable-frequency drive** (VFD, or simply a drive; Allen-Bradley's are PowerFlex) sits between the supply and the motor and makes a supply of **its own frequency**, so the motor can run at any speed: a conveyor at the speed the line needs, a fan only as fast as the air flow needs, which saves a lot of energy.

## How it works, in one paragraph

Inside, a **rectifier** turns the AC supply into DC (the **DC bus**), and an **inverter** switches that DC on and off thousands of times a second (pulse-width modulation) to make AC of the frequency and voltage it wants. It keeps the voltage in step with the frequency (**volts per hertz**: a 460 V, 60 Hz motor gets about 230 V at 30 Hz), so the motor's magnetic flux stays right.

## Speed and frequency

A motor's **synchronous speed** is **120 × frequency ÷ poles** rpm. A 4-pole motor: 120 × 60 ÷ 4 = **1800 rpm** at 60 Hz, 900 rpm at 30 Hz. It actually runs a little slower (its **slip**): 1750 rpm or so on the nameplate at 60 Hz. So the PLC asks for a **frequency**, and the speed follows.

A drive does not jump to a new speed: it **ramps**, at its acceleration and deceleration times (say 3 s from 0 to 60 Hz). That protects the motor and the machine, and is why the drive tells the PLC when it is **at speed**.

## What the PLC sends and reads

| Signal | Direction | Wired as |
|---|---|---|
| Run (and Forward / Reverse) | PLC → drive | a digital output to the drive's run input, or a bit over the network |
| **speed reference** | PLC → drive | an analog output (0–10 V or 4–20 mA), or a number in Hz over the network |
| running, **at speed** | drive → PLC | relay outputs, or status bits |
| **fault** | drive → PLC | a relay output, or a status bit with a fault code |
| fault reset | PLC → drive | a digital output, or a bit |

**2-wire control** (used here): Run on runs the drive, off stops it, like a maintained switch. **3-wire control** uses separate momentary Start and Stop inputs, sealed in inside the drive.

**Limits.** Most motors should not run very slowly for long: their own fan cools them less. Programs clamp the reference to the machine's range, such as 10 to 60 Hz.

**Faults.** A drive trips on overload, over-voltage, over-temperature and more: its output stops at once (the motor coasts), it reports a **fault**, and it stays faulted until it is **reset** and the cause is gone. Make the fault **drop the run command**, so the machine does not leap back into life the moment someone resets the drive: the operator starts it again. Whether a drive starts again by itself after a reset while Run is still on depends on how it is set up: the PowerFlex 525's 2-wire mode (parameter t064) can be edge-triggered (Run must go off and on again, as the drive here behaves) or level-sensitive (it restarts). On a conveyor with people nearby, do not rely on the setting: drop Run in the program.

**Not for safety.** Turning the drive's Run off is a normal stop, not an emergency stop. Drives have a **Safe Torque Off** (STO) input for safety functions, wired to the safety system.

[[see-example: 1]]

## How to do it

**First, the Example tab:** a supply fan with Low (30 Hz) and High (60 Hz). Turn the fan on and watch the drive ramp; switch speeds and watch it ramp again. Choose *A common mistake*: the reference is always 60 Hz.

**Then the Exercise tab:** a conveyor on a drive. Run it from Start and Stop; send the speed thumbwheel as the reference, held between 10 and 60 Hz; light At speed and Drive fault; drop Run on a fault; send a fault reset while Reset is held. Use **Trip on overload** to try a fault. Press **Check my program**.

[[example: A speed reference with limits]]

Type speeds into **Asked**: 5 sends 10, 45 sends 45, 80 sends 60. Three rungs, and only one of them writes the reference on each scan.

[[try-ladder: programs/learn/m12-speed-ref-try.json]]
