---
id: plc.m10.timers-st
title: Timers and counters in Structured Text
minutes: 50
objectives: [plc.m10.o1]
builds-on: plc.m10.if-case
example: u10.hand-dryer
example-program: Works (Structured Text)
exercise: u10.box-count
lab: [lab-10-structured-text]
reference: [st-blocks, timers, counters]
---

# Timers and counters in Structured Text

On a rung a timer box sits where the power flows in. In Structured Text there is no power flow, so you **call** the timer like a statement, and give it its inputs by name:

```
Delay(IN := Start, PT := T#5s);
Lamp := Delay.Q;
```

- **Delay** is the timer's tag, declared as a TON, as on a rung.
- **IN** is what the power flowing in was: the condition that runs it. **PT** is the preset.
- After the call, read its members as before: **Delay.Q**, **Delay.ET**.
- An output can also go straight to a tag in the call, with `=>`: `Delay(IN := Start, PT := T#5s, Q => Lamp);`

Counters are called the same way. For a CTU, **CU** is the counting input (what the power was), **R** the reset and **PV** the preset: `Parts(CU := Eye, R := ResetPB, PV := 6);`, then `Parts.Q` and `Parts.CV`. A CTU counts each change of CU from FALSE to TRUE, as on a rung.

## Call it on every scan

A timer only times while it is **called**: each call it looks at IN and the clock. On a rung that happens every scan, whatever the power. In ST it happens only if the statement runs, so:

**Call timers and counters on every scan, never inside an IF that can go FALSE.** Inside `IF Hands THEN … END_IF;` a TOF never sees its IN go FALSE, never starts timing off, and its Q stays TRUE for ever. Put the condition in IN instead.

[[see-example: 1]]

## An edge of your own

Adding 1 with `Count := Count + 1;` inside `IF Press THEN` adds on **every scan** the button is held, as ADD did in module 7. To count each press once, keep the last scan's value in a tag and test for the change:

```
IF Press AND NOT Last THEN
    Count := Count + 1;
END_IF;
Last := Press;
```

(IEC 61131-3 has a standard block for this, R_TRIG; Studio 5000's ST uses the same one-tag test or an OSRI. A CTU does it for you.)

[[see-example: 2]]

## On Studio 5000

Studio 5000's Structured Text calls timers differently. There is no `T1(IN := …, PT := T#5s)` and no `=>`: the on-delay timer is **TONR** (*timer on delay with reset*, which despite its name is not retentive; the retentive one is RTOR), and you set its members before the call: `T1.PRE := 5000; T1.TimerEnable := Start; TONR(T1); Lamp := T1.DN;`, with the preset in **milliseconds**. Counters are CTUD with `.CUEnable`. The rule this item teaches is the same: call it on every scan. Rockwell's Structured Text manual (1756-PM007) has the details.

## How to do it

**First, the Example tab:** a hand dryer whose fan runs on for 3 s after the hands leave: a TOF called on every scan. Choose *A common mistake*: the timer is called only inside an IF, and the fan never stops. *The same in ladder* shows why ladder never has the problem.

**Then the Exercise tab:** a conveyor that stops after six boxes. Call a CTU named Boxes on every scan, show its count, and stop the conveyor and light Batch full at the preset; Reset starts a new batch. Press **Check my program**.

[[example: A TON, called every scan]]

Hold **Go** down: Elapsed counts up and Done comes on after 2 s. Let go and both reset, because the timer is called on every scan and sees IN go FALSE.

[[try-ladder: programs/learn/m10-timer-try.json]]

[[example: Counting presses]]

Press **Press** once, quickly: Count goes up by 1, and EveryScan by many, one for every 10 ms scan you held it.

[[try-ladder: programs/learn/m10-edge-try.json]]
