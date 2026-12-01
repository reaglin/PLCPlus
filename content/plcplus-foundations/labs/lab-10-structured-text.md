---
title: A motor in Structured Text on the real PLC
minutes: 60
equipment: [the lab's Allen-Bradley PLC trainer, Start and Stop push buttons, a pilot light or a motor starter, Studio 5000 (or the software your lab uses)]
---

*An example lab exercise, to show the shape. The real lab exercises come from the instructors (Ron, 2026-11-15).*

**Before the lab:** finish 10.1 and 10.3 in PLC+. Check that your lab's Studio 5000 edition includes Structured Text (the Mini and Lite editions do not).

## Safety first

Follow your lab's safety rules. Power off while you wire; your lab instructor checks your wiring before you power on.

## What you do

1. **Add a Structured Text routine** to your program and call it from the main routine with a JSR.
2. **Write the seal-in** in one line, with Stop wired normally closed: `Motor := (Start OR Motor) AND Stop;`
3. **Add an on-delay timer** called on every scan that lights a "running 10 s" lamp once the motor has run for 10 seconds. Read your software's help for how a timer is called in ST there (Studio 5000's Structured Text uses TONR, with .TimerEnable, .PRE and .DN).
4. **Go online** and watch the values beside each line as you press the buttons.
5. **Move the timer call inside IF Motor THEN … END_IF;** and see what changes when you stop the motor. Put it back.

## Show your lab instructor

- The motor starting, sealing in and stopping.
- The 10-second lamp; what happened with the timer inside the IF, and why.
