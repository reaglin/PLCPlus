---
id: plc.m10.function-blocks
title: Function blocks and program organization
minutes: 60
objectives: [plc.m10.o2]
builds-on: plc.m10.loops-arrays
exercise: u10.two-pumps-fb
reference: [function-blocks, st-blocks]
---

# Function blocks and program organization

A plant has ten pumps that all work the same way. Writing the same rungs ten times, with only the tag names changed, is slow, and a fix has to be made ten times. A **function block** is written **once** and used for each pump.

## What a function block is

You have used function blocks since module 6: a TON is one. It has **inputs** (IN, PT), **outputs** (Q, ET) and a memory of its own (when it started). Each TON tag is an **instance**: T1 and T2 time separately though they are the same kind of block.

You can write your own, in Structured Text:

```
FUNCTION_BLOCK PumpControl
VAR_INPUT  Start, Stop : BOOL;  END_VAR
VAR_OUTPUT Run : BOOL;  END_VAR
    Run := (Start OR Run) AND Stop;
END_FUNCTION_BLOCK
```

- **VAR_INPUT** are what the caller gives it; **VAR_OUTPUT** what it gives back; **VAR** its own memory, kept from scan to scan, including timers inside it.
- Inside, it uses **only its own variables**. It knows nothing about the machine's tags: everything comes in through its inputs. That is what makes it reusable.

Then declare an instance for each machine and call each one:

```
VAR P1, P2 : PumpControl; END_VAR
P1(Start := Start1, Stop := Stop1, Run => Pump1);
P2(Start := Start2, Stop := Stop2, Run => Pump2);
```

P1 and P2 each keep their own Run, and their own copy of any timer the block declares in VAR. Change the block, and both pumps change.

[[see-example: 1]]

## Program units in IEC 61131-3

The standard calls these **POUs** (program organization units):

| POU | Has memory? | For |
|---|---|---|
| **function** | no: same inputs, same answer | a calculation (ABS, SQRT, LIMIT; or your own) |
| **function block** | yes, one set per instance | a device or a behaviour: a pump, a valve, a timer |
| **program** | yes | the top level that calls the rest |

## On Allen-Bradley: tasks, programs and routines

A Studio 5000 project is organized as **tasks**, each holding **programs**, each holding **routines**:

- A **task** decides **when** its programs run: the **continuous** task runs over and over (like PLC+'s scan); a **periodic** task runs every so many milliseconds (good for PID loops); an **event** task runs when something happens.
- A **program** groups the routines and tags of one part of the machine: Infeed, Oven, Packing.
- A **routine** is the code: ladder, ST, function block diagram or SFC. The main routine calls the others with **JSR** (Jump to Subroutine).

Allen-Bradley's own function blocks are **Add-On Instructions** (AOIs): written once, with input and output parameters and local tags, and placed on rungs or called in ST like any instruction. An AOI is made in its own editor, not as FUNCTION_BLOCK text: the idea is the same, the typing is not. Siemens has FCs, FBs and data blocks (DBs) for each instance's memory.

## How to do it

**The Example tab:** one Blinker function block used twice, with different times. Turn **Enable** on: two lamps flash at their own rates, each instance keeping its own timers.

**Then the Exercise tab:** two pumps, one block. My program gives you the PumpControl block's inputs, outputs and its timer; write its logic (a seal-in, and a fault when the motor has not reported running 2 s after Run comes on), then declare two instances and call one for each pump. Press **Check my program**: one test makes pump 2's motor fail to start, to check your fault logic.

[[example: One block, two lamps]]

The Blinker block flashes its Lamp, Half on and Half off. B1 and B2 are two instances of it, one at 1 s and one at 0.25 s. Turn **Enable** on and watch Slow and Fast; under the text, B1 and B2 are listed as blocks of yours.

[[try-ladder: programs/learn/m10-blink-fb-try.json]]
