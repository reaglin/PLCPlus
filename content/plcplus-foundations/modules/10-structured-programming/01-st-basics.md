---
id: plc.m10.st-basics
title: Structured Text: statements and expressions
minutes: 50
objectives: [plc.m10.o1]
example: u10.fan-st
example-program: Works (Structured Text)
exercise: u10.mixer-st
reference: [structured-text]
---

# Structured Text: statements and expressions

A Structured Text program is a list of **statements**, run from the first to the last on every scan, just as rungs run from top to bottom. The simplest statement gives a tag a value:

`Lamp := Start AND NOT Stop;`

- **`:=`** means *becomes*: the tag on the left gets the value worked out on the right. A single `=` **compares** two values; mixing them up is the most common slip.
- Every statement ends with a **semicolon**.
- Spaces, new lines and capitals do not matter: `lamp`, `Lamp` and `LAMP` are the same tag.
- **Comments** are ignored by the PLC: `(* like this *)`, over as many lines as you like, or `// to the end of the line`.

## An expression is a rung

The right-hand side is an **expression**, and a BOOL expression is exactly a rung's contacts:

| On a rung | In Structured Text |
|---|---|
| contacts in series | `A AND B` |
| a parallel branch | `A OR B` |
| a normally closed contact | `NOT A` |
| a compare box, GT Speed 100 | `Speed > 100` |
| the coil | `Lamp := …;` |

So the seal-in of module 5 is one line: **`Motor := (Start OR Motor) AND Stop;`**. Motor appears on both sides: its own value from the last scan keeps it on, as the seal-in contact does.

[[see-example: 2]]

## Operators, and which comes first

| Operators | Do |
|---|---|
| `( )` | first, as in arithmetic |
| `-x`, `NOT x` | a negative number; TRUE becomes FALSE |
| `*`, `/`, `MOD` | multiply, divide, remainder |
| `+`, `-` | add, subtract |
| `<`, `>`, `<=`, `>=` | compare |
| `=`, `<>` | equal, not equal |
| `AND` (or `&`), then `XOR`, then `OR` | combine conditions |
| `**` | to the power of: binds tighter than a minus sign, so `-2**2` is −4 |

**AND comes before OR**, as multiplying comes before adding. `A OR B AND C` means `A OR (B AND C)`. When in doubt, use brackets: they cost nothing and the next person reads them easily. As in module 7, whole numbers drop the remainder: `7 / 2` is 3, and `7.0 / 2` is 3.5.

[[see-example: 1]]

## Tags in ST

The machine's tags are declared in the tag list as before. A program can declare **its own** tags at the top, between `VAR` and `END_VAR`:

```
VAR
    Count : INT;
    Average : REAL := 0.0;
END_VAR
```

## On Studio 5000

Studio 5000's Structured Text is IEC 61131-3 ST with Rockwell's differences. The statements and operators of this item are the same. But a routine has **no VAR block**: every tag, the routine's own included, is created in the controller's or program's **tag database**. And some editions (Mini, Lite) do not include Structured Text at all: check your lab's license.

## How to do it

**First, the Example tab:** a ventilation fan in **Program** *Works (Structured Text)*: one line says the fan runs in Auto when it is warm, or in Hand when the Hand switch is on. Beside each line, the value it set; under the text, every tag's value. Choose *The same in ladder* and compare: each bracket of the ST is one branch of the rung. Then *A common mistake*: the Hand switch is not tied to Hand mode.

**Then the Exercise tab:** a mixer, in Structured Text. My program is a text box with the tags already declared. Write one line for each output: the mixer's seal-in (stopped by Stop or the lid), and the two lights. Problems are listed with their line; press **Check my program** when they are gone.

[[example: Expressions, live]]

Press A and B and change N. Each line's value is shown beside it. Try N = 7: Half is 3 (the remainder is dropped) and Rest is 1. Try N = 11 with A off, then on.

[[try-ladder: programs/learn/m10-operators-try.json]]

[[example: A seal-in in one line]]

Press **Start** once: Motor comes on and stays on, because the line reads Motor's own value from the last scan. **Stop** is normally closed (TRUE until you press it): press it to stop the motor.

[[try-ladder: programs/learn/m10-seal-in-try.json]]
