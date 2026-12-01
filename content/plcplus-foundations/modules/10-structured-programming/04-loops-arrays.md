---
id: plc.m10.loops-arrays
title: Loops and arrays
minutes: 50
objectives: [plc.m10.o1]
builds-on: plc.m10.timers-st
exercise: u10.hopper-weights
reference: [st-loops, arrays]
---

# Loops and arrays

An **array** (module 7) keeps a table of values under one name: `Cells : ARRAY[1..4] OF INT;` has Cells[1] to Cells[4]. In ladder you reach each element with its own box. In Structured Text a **loop** goes through them all.

## FOR

```
FOR i := 1 TO 4 DO
    Sum := Sum + Cells[i];
END_FOR;
```

The counter **i** (an INT) starts at 1, the statements run, i goes up by 1, and again, until i has been 4. `BY` sets another step: `FOR i := 10 TO 1 BY -3 DO` goes 10, 7, 4, 1. **EXIT** leaves the loop early, for example once a value is found.

Typical uses: add up or average a table, find the largest or smallest, look for a value, shift a list along (the last ten weights), copy one table into another.

## WHILE and REPEAT

`WHILE` runs while a condition is TRUE, testing it first; `REPEAT … UNTIL` runs at least once and tests at the end:

```
WHILE i <= 4 AND Cells[i] <> Wanted DO
    i := i + 1;
END_WHILE;
```

## A loop runs inside one scan

This is the big difference from a computer program. **The whole loop runs in one scan**, and the rest of the program waits: no other rung or line runs and no other output changes until the loop ends. So:

- **Never wait for an input in a loop.** In PLC+, as in PLCs that copy their inputs in once a scan (an SLC 500, Siemens' process image), `WHILE NOT Eye DO END_WHILE;` never ends: Eye is read again only at the start of the next scan, which never comes. On ControlLogix and CompactLogix inputs update on their own, so Eye might change, but the task is stuck in the loop meanwhile and the watchdog is waiting. To wait, let the scans go by: use a step (module 8) or a timer.
- **Keep loops short.** Every PLC has a **watchdog**: if a scan takes too long, it stops with a fault. In PLC+ loops that go round more than 100,000 times in all in one scan trip it; on an Allen-Bradley controller the task's watchdog time does the same (often 500 ms).
- **Check the index.** Cells has elements 1 to 4: `FOR i := 0 TO 4` reaches Cells[0], which does not exist, and the PLC stops with an index fault, as a real one does.

[[see-example: 1]]

## On Studio 5000

Logix arrays always start at 0: `ARRAY[1..4]` cannot be declared there; declare four elements and use 0 to 3, or five and leave 0 unused. FOR, WHILE, REPEAT and EXIT are the same.

## How to do it

**The Example tab:** a FOR loop over a small array. Type numbers into A, B and C and watch Total and Largest.

**Then the Exercise tab:** a hopper on four load cells. Copy the cells into the array Cells (declared for you), then one FOR loop adds them up and finds the heaviest and the lightest. Show the total and the heaviest; light Uneven load when they differ by more than 50 kg. Press **Check my program**.

[[example: A FOR loop over an array]]

The three inputs are copied into Values[0] to Values[2]; the loop adds them up and keeps the largest. Type 5, 12 and 7: Total 24, Largest 12. Then make A the largest and check again.

[[try-ladder: programs/learn/m10-loop-try.json]]
