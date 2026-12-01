---
title: Scaling a real 4–20 mA signal
minutes: 75
equipment: [the lab's Allen-Bradley PLC trainer with an analog input, a 4–20 mA loop calibrator (or a transmitter and its supply), two pilot lights, Studio 5000 (or the software your lab uses)]
---

*An example lab exercise, to show the shape. The real lab exercises come from the instructors (Ron, 2026-11-15).*

**Before the lab:** finish 9.1 and 9.2 in PLC+. Bring your scaling numbers: which raw counts your lab's module gives at 4 and 20 mA (read its manual: it may not be 4000 and 20000).

## Safety first

Follow your lab's safety rules. Power off while you wire; your lab instructor checks your wiring before you power on.

## What you do

1. **Wire** the calibrator (or transmitter) to an analog input channel set up for 4–20 mA, and the two lights to outputs.
2. **Read the raw count** online at 4, 8, 12, 16 and 20 mA. Write them down: is it a straight line?
3. **Scale it** to 0–100 % with SCP into a REAL tag.
4. **Light a lamp** above 75 % with a deadband (off below 70 %), and another for a broken wire (below 3.6 mA).
5. **Disconnect** one loop wire. What does the raw count read? Does your broken-wire lamp light?

## Show your lab instructor

- Your table of mA and raw counts, and the scaled value at each.
- The alarm coming on at 75 % and going off only below 70 %.
- The broken-wire lamp with a wire disconnected.
