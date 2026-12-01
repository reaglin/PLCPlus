---
id: plc.m12.hmi
title: The HMI: what the operator sees
minutes: 50
objectives: [plc.m12.o1]
example: u12.compressor-hmi
exercise: u12.pump-hmi
reference: [hmi]
---

# The HMI: what the operator sees

An **HMI** (human–machine interface) is the screen an operator uses to watch and run a machine: Allen-Bradley PanelView terminals with FactoryTalk View, Siemens Comfort Panels, and many others. It is not wired to the machine. It talks to the PLC over the network and **reads and writes the PLC's tags**.

## How an HMI and a PLC share work

- An **indicator** on the screen shows a tag: a lamp for a BOOL, a number for an INT or REAL, a bar for a level.
- A **button** on the screen writes a tag. A momentary button writes TRUE while it is touched and FALSE when it is let go, much like a push button.
- A **numeric entry** writes a number: a set point, a batch size.
- A **multistate indicator** turns a number into words. The PLC sends 2; the HMI shows *Running*. **The PLC never sends text**: the HMI holds the messages, the PLC holds the logic that chooses the number.

So the PLC program's job for the HMI is to **work out the state** and put it in a tag. A status number is the usual way: 0 Stopped, 1 Starting, 2 Running, 3 Fault. One number, one message, and the HMI cannot show two contradicting messages at once.

## Writing a status number: the default first

The pattern is: **MOVE the default first, then one rung per state, each MOVE overwriting the one before when its condition is TRUE, and the most important last.** The last rung to write a tag in a scan wins, so a fault, written last, is never hidden by a lesser state.

[[see-example: 1]]

## Good HMI practice

ISA-101, the standard for HMI design in process plants, recommends:

- **Grey backgrounds and little colour.** Colour is kept for what is **abnormal**, so a red alarm stands out instead of being one red among many.
- **Words and shapes as well as colour**, for operators who cannot tell red from green.
And ISA-18.2, the alarm-management standard, adds: **alarms that need action.** An alarm the operator cannot do anything about trains people to ignore alarms.

And from machine safety: **an HMI is not a safety device.** A Stop button on a touch screen is a convenience; the emergency stop is a hardwired red button (item 12.3). A network glitch can freeze a screen with a button held down: the PLC program must still behave safely.

## How to do it

**First, the Example tab:** an air compressor whose HMI shows Off, Loading or Unloaded. Start it and turn the pressure switch to Full. Choose *A common mistake*: the default is written last, so the screen always says Off.

**Then the Exercise tab:** a pump started from an HMI. Send PumpStatus: 0 Stopped, 1 Starting (told to run, no running feedback yet), 2 Running (feedback on), 3 Failed (no running feedback for 3 s while told to run), which stops the pump and stays until Reset fault. One test fails the pump's motor so you can see 3. Press **Check my program**.

[[example: A status number, the most important last]]

Press **Running** and **Faulted** in any order. Status is 0 with neither, 1 with Running, and 2 whenever Faulted is on, even with Running too, because the fault's rung comes last.

[[try-ladder: programs/learn/m12-status-try.json]]
