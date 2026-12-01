---
id: plc.m10.if-case
title: Decisions: IF, ELSIF and CASE
minutes: 50
objectives: [plc.m10.o1]
builds-on: plc.m10.st-basics
example: u10.parcel-sort
example-program: Works (Structured Text)
exercise: u10.fan-speed
reference: [st-decisions, structured-text]
---

# Decisions: IF, ELSIF and CASE

## IF

**IF** runs some statements only when a condition is TRUE:

```
IF Level > 90.0 THEN
    Alarm := TRUE;
END_IF;
```

With **ELSIF** and **ELSE** it chooses between several ways. The conditions are tested **from the top**; the first one that is TRUE runs its statements, and the rest are skipped:

```
IF Temp >= 35 THEN
    Speed := 60.0;
ELSIF Temp >= 30 THEN
    Speed := 40.0;
ELSE
    Speed := 0.0;
END_IF;
```

Order matters: test the **highest** band first. Written the other way round (Temp >= 30 first), 36 °C would match it and never reach the 60 Hz branch.

## The trap: an IF keeps its value

A coil writes its tag on **every** scan: TRUE with power, FALSE without. An assignment inside an IF writes **only when the IF runs**. When the condition goes FALSE, nothing writes the tag, so it **keeps** its last value: `Alarm` above, once TRUE, stays TRUE for ever. That is sometimes what you want (a latch, like a set coil), and often a bug. Two cures:

- give the tag a value on every path: an ELSE that sets it FALSE, or
- set it FALSE **before** the IF, and let the IF set it TRUE.

Or, for a plain on/off result, skip the IF: `Alarm := Level > 90.0;` follows the level every scan.

[[see-example: 1]]

## CASE

**CASE** chooses by a whole number, such as a step number or a recipe number. Each choice is a value, a list, or a range:

```
CASE Step OF
    1:      Fill := TRUE;
    2, 3:   Heat := TRUE;
    4..6:   Drain := TRUE;
ELSE
    Idle := TRUE;
END_CASE;
```

ELSE catches every number not listed. CASE is the natural way to write module 8's sequencer: one branch for each step, and the step's outputs in it. The IF trap applies here too: clear the outputs before the CASE.

[[see-example: 2]]

## How to do it

**First, the Example tab:** a parcel sorter that chooses a chute by weight with CASE. Dial weights in: each lights one chute. Then choose *A common mistake*: it does not clear the chutes first, so after a 3 kg parcel chute A stays lit for ever.

**Then the Exercise tab:** a cooling fan on a drive. Choose its speed from the temperature with IF, ELSIF and ELSE, highest band first, and run the drive whenever the speed is above 0. Watch the drive ramp to each speed. Press **Check my program**.

[[example: An IF keeps its value]]

Press **Hot**: Fan and Fan2 both come on. Let go: Fan2 goes off (it is given a value on every scan), but Fan stays on, because nothing ever sets it back to FALSE. Press Reset to start again.

[[try-ladder: programs/learn/m10-if-keeps-try.json]]

[[example: CASE chooses one]]

Type step numbers 0 to 5 into **Step**. 1 fills, 2 and 3 heat, 4 drains, and 0 or 5 match nothing, so everything is off (each output is cleared before the CASE).

[[try-ladder: programs/learn/m10-case-try.json]]
