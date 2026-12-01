---
id: plc.m9.pid
title: PID control
minutes: 60
objectives: [plc.m9.o2]
builds-on: plc.m9.on-off-control
example: u9.bath-pid
exercise: u9.level-pid
reference: [pid, process-control]
---

# PID control

A **PID controller** does not switch the output on and off: it sets it **anywhere from 0 to 100 %**, a little more or a little less each scan, so the PV settles at the set point and stays there. It works out the output from the error in three parts, its **P**, **I** and **D**.

## P: proportional, the error now

**P = KP × error.** A big error gives a big output; a small error a small one. **KP** is the **gain**. With KP 5 and the bath 10 °C cold, P is 50 %.

P alone has a flaw. When the error reaches 0, so does P, and the heater goes off. (Real P-only controllers add a fixed **bias**, often 50 %, the BIAS input of Allen-Bradley's PID; then the offset is the error needed to move the output away from the bias. PLC+'s PID has no bias, so its P-only output is KP × error.) So the PV settles **short** of the set point, where the small error left is just enough to hold the output it needs. That leftover error is the **offset**. The Example's *P only* program shows it: the bath settles at 52 °C, not 60.

## I: integral, the error over time

**I adds up the error over time.** While any error remains, however small, I keeps growing, and the output with it, until the error is gone. That removes the offset. How fast it grows is set by the **integral time**, TI (also called the reset time): every TI seconds, a steady error adds as much again as P gives. A **short** TI acts fast; a **long** one slowly. Too short, and it overshoots.

[[see-example: 1]]

## D: derivative, how fast the PV is changing

**D reacts to how fast the PV is changing**, and pushes back against fast changes, a little like a brake. It can help slow processes with a lot of lag, but it amplifies noise, so most loops in plants use **PI** control with D off. PLC+'s PID takes the derivative of the PV, not of the error, so changing the set point does not make the output jump (the usual choice in industrial controllers).

## The PID box

In PLC+, **Box ▾ ▸ Analog and PID ▸ PID**. It needs a tag of type PID to keep its state (as a timer needs a TON tag).

| Operand | Means |
|---|---|
| PV, SP | the measurement and the set point, **in the same units** (scale the PV first) |
| KP | the gain |
| TI, TD | integral and derivative times, such as T#10s; leave one out to turn it off |
| CVMIN, CVMAX | the output's limits (0 and 100 % unless you set them) |
| MAN, MANCV | manual: CV is MANCV instead of what the loop works out |
| DIRECT | TRUE when more output **lowers** the PV (a cooler, a drain) |
| CV | where the output goes: the valve or the heater |

**Direct or reverse.** A heater or a fill valve raises the PV when its output goes up: the error is SP − PV, the default (Allen-Bradley calls this *reverse acting*). A cooler or a drain lowers it: set DIRECT, and the error is PV − SP. Get it wrong and the loop drives the wrong way, all the way to a limit.

**Anti-windup.** When the output is held at 100 % (the valve can open no further), the integral stops growing, so it does not pile up a huge value that would make the PV overshoot badly later.

**Manual and automatic.** In manual, the operator sets the output. Switching back to automatic is **bumpless**: the integral takes over from where manual left the output.

**On the lab's Allen-Bradley PLC**, the PID and PIDE instructions work the same way, with three differences. With **dependent gains**, the integral and derivative times are in **minutes**: T#30s here is 0.5 there (with independent gains the units differ again: read the instruction's help). When the PID scales its SP and PV to **percent of span** (its MAXS and MINS; PIDE always does), its gain Kc is in % of output per % of PV: **Kc = KP × (PV span ÷ 100)**, so for a 0–200 °C span KP 2 here is Kc 4 there. And the loop runs on its own update time (often in a periodic task); PLC+ runs it every 10 ms scan.

## How to do it

**First, the Example tab:** a water bath on a PI loop. Watch the trend: the temperature rises, slows as it nears 60 °C and settles there. Lift the lid and watch the heater make up the loss. On the trend the temperature and the set point are in °C and the heater in %, on one 0–100 scale. Choose *P only*: the bath settles at 52 °C, the offset.

**Then the Exercise tab:** hold a tank's level at the set point with a control valve, while the outlet drains it. Scale LevelRaw to Level, then a PID box with PV Level, SP LevelSP and CV FillValve. Start with KP 10.0 and TI T#10s (type Level into SCP's OUT and PLC+ declares it a REAL; the PID's instance is named Loop1), watch the trend, then change the set point on its thumbwheel. Press **Check my program**.

[[example: A PID with no process]]

There is no process here: you are the process. The set point is 50.0. Type 40.0 into **PV**: the error is 10, so P is 20 at once, and I grows by 2 every second. Type 50.0: P falls to 0, but I stays where it got to; that is how the integral holds the output once the error is gone. Type 60.0 and I shrinks again.

[[try-ladder: programs/learn/m9-pid-open-try.json]]
