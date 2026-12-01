---
id: plc.m9.analog-signals
title: Analog signals: 4–20 mA and raw counts
minutes: 45
objectives: [plc.m9.o1]
example: u9.pressure-check
exercise: u9.loop-check
reference: [analog-signals]
---

# Analog signals: 4–20 mA and raw counts

A limit switch is either made or not. A **transmitter** is different: it measures something that changes smoothly, such as a pressure, a level or a temperature, and sends a signal **in proportion** to it. The two standard signals are:

| Signal | Bottom of the range | Top of the range | Used for |
|---|---|---|---|
| **4–20 mA** (a current loop) | 4 mA | 20 mA | most process transmitters |
| **0–10 V** | 0 V | 10 V | short runs inside a panel, drive speed references |

A transmitter is set up for a **range**. A 0–10 bar pressure transmitter sends 4 mA at 0 bar, 20 mA at 10 bar, and 12 mA at 5 bar, halfway, in a straight line.

## Why a current, and why 4 mA

A current is the same all the way round its loop, so a long cable's resistance does not change the reading, and electrical noise picked up on the way changes it much less than it changes a voltage. And the range starts at **4 mA, not 0**: this is the **live zero**. A transmitter at the bottom of its range still sends 4 mA, so **0 mA means something is wrong**: a cut wire, a blown fuse, a dead transmitter. With 0–10 V you cannot tell 0 V (empty) from a broken wire.

The NAMUR recommendation NE 43 puts numbers on it: a working transmitter stays between about **3.8 and 20.5 mA** (it stops there even if the measurement goes further), and a failure is signalled at **3.6 mA or less**, or at **21 mA or more** (a transmitter that detects its own fault can drive either way, as it is set up). This item uses the low limit, the one a broken wire gives. Other live-zero ranges exist too, such as 1–5 V and 2–10 V; 0–10 V has none.

## From milliamps to a number: raw counts

An **analog input module** measures the current and gives the PLC a whole number, the **raw count**. What number depends on the module and how it is set up. In PLC+ the input gives the current in **thousandths of a milliamp**: 4 mA is **4000**, 20 mA is **20000**. That is the "engineering units" format of Allen-Bradley's Compact I/O analog inputs (1769-IF4). Other modules give 0 to 32767, or 0 to 27648 (Siemens). Always read the module's manual: the program has to know which numbers mean the bottom and the top.

So, in PLC+, with a 0–10 bar transmitter (a real module differs at the bottom: see the note under the table):

| Pressure | Current | Raw count |
|---|---|---|
| 0 bar | 4 mA | 4000 |
| 5 bar | 12 mA | 12000 |
| 10 bar | 20 mA | 20000 |
| wire broken | 0 mA | 0 |

**On a real module** a broken wire does not read exactly 0. A 1769-IF4 in engineering units reads down to its under-range limit (3200, 3.2 mA) and sets an under-range or open-circuit status bit; other modules read their lowest count. The rule is the same: well below 4000 means the loop is broken. The lab's Laboratory tab lets you see what yours does.

[[see-example: 1]]

## Working with raw counts

The program has only the raw count. To light a lamp above 5 bar, compare the count with **12000**, not with 5: that is the most common slip with analog signals. To spot a broken wire, compare with **3600** (3.6 mA). The next item turns counts into bar, percent or °C, which makes programs much easier to read.

The **resolution** is how small a change the module can actually measure, and it comes from its converter, not from the numbers it reports. A 1769-IF4 reports one count per microamp, but its converter has 14 bits over 0–21 mA: about 1.3 µA a step, still less than a thousandth of a 0–10 bar range.

## How to do it

**First, the Example tab:** a pressure transmitter on a test bench. Move its slider and watch the raw count in the machine's words, and the lamp that lights above 5 bar (12000 counts). Press **Break the wire**: the count falls to 0 and Signal lost lights. Then choose *A common mistake* in **Program**: it compares the count with 5, so its lamp is always lit.

**Then the Exercise tab:** a loop check on a flow transmitter. Light Signal OK at 3800 counts or more, Wire broken below 3600, and show the loop current on a display in tenths of a milliamp: FlowRaw divided by 100 (a DIV box on a rung of its own). Press **Check my program**.

[[example: Raw counts and a broken wire]]

Type raw counts into **Raw** and watch the two lamps. 4000 is the bottom of the range, a real reading: WireBroken stays off. Type 0 (a broken wire) and it lights. 12001 and up lights OverHalf.

[[try-ladder: programs/learn/m9-raw-lamps-try.json]]
