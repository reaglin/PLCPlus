---
id: plc.m9.tuning
title: Tuning a loop
minutes: 55
objectives: [plc.m9.o2]
builds-on: plc.m9.pid
example: u9.dryer-tune
exercise: u9.oven-tune
reference: [pid-tuning, pid]
---

# Tuning a loop

**Tuning** is choosing KP, TI (and TD, if used) for a particular process. The same numbers that hold a water bath steady make a fast air heater swing, because every process responds at its own speed. Tuning is done on the real loop, watching a trend.

## What good looks like

After a change of set point, or a disturbance such as a door opening, a well-tuned loop:

- **rises** quickly toward the set point,
- **overshoots** a little at most (how much is allowed depends on the process: an oven making food may allow none),
- **settles** within a band around the set point and stays there,
- has **no offset** at the end.

Badly tuned loops show their faults on the trend:

| On the trend | Usually means |
|---|---|
| settles short of the set point and stays there | no integral: add TI |
| creeps up very slowly | KP too small, or TI too long |
| swings quickly above and below (a short period, near the loop's natural one), dying out slowly or not at all | KP too big |
| big overshoot, then long, slow swings | TI too short (the integral is too fast) |
| the output jitters with noise | TD too big; turn D off |

[[see-example: 1]]

## A practical way to tune

1. **Know the process.** Put the loop in manual, step the output (say from 30 to 40 %), and watch the PV. How long before it starts to move (the **dead time**)? How long, from the end of the dead time, to get 63 % of the way (the **time constant**)? Which way does it go?
2. **Start with P.** A small KP, TI off. Raise KP until the PV responds briskly with at most a small overshoot. There will be an offset.
3. **Add I.** Set TI to about the process's time constant. The offset goes away. If it overshoots too much or swings, make TI longer or KP smaller.
4. **Test it** with a set-point change and a disturbance, not only one start-up.
5. **Leave D off** unless the process is slow, has little noise, and still overshoots.

Change **one thing at a time**, and write down what you changed: tuning by guesswork wanders.

Formal methods exist too. Ziegler and Nichols (1942) find the gain at which the loop just oscillates and take fixed fractions of it; their settings are aggressive (quarter-amplitude decay), and most tuners soften them. Model-based rules work from the dead time and time constant measured in step 1.

## Safety while tuning

Tune with someone who knows the process. Agree beforehand on the limits the PV must stay inside, and switch to **manual** at once if it heads for one. A swinging steam or chemical loop can damage equipment.

## How to do it

**First, the Example tab:** a dryer's air heater with four tunings in **Program**. *Well tuned* rises and settles in about 20 s. Try the others and compare their trends: *P only* settles short, *Too much gain* swings quickly, a few seconds a cycle, and never settles; *Integral too fast* overshoots far and swings in long, slow waves. Open the damper on the well-tuned loop to see it recover.

**Then the Exercise tab:** a curing oven whose loop oscillates. Change only KP, TI and TD in its PID box so that from a cold start it settles within 3 °C of 120 °C within 40 s and never goes more than 10 °C over, and recovers when the door opens. The oven's time constant is about 8 s. Each change starts the oven again from cold, and a run takes up to a minute: to see a whole run quickly, press **Check my program**, then **Replay the failed test** (long tests play at four times the speed).
