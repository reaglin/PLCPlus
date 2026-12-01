---
id: plc.m9.alarms
title: Alarms with a deadband
minutes: 55
objectives: [plc.m9.o1]
builds-on: plc.m9.scaling
example: u9.cooler-alarm
exercise: u9.tank-alarms
reference: [alarms, set-reset]
---

# Alarms with a deadband

An **alarm** tells the operator that something needs attention: a tank nearly full, a cold room getting warm. Once the signal is in real units, an alarm is a compare: *Level ≥ 85 %*. But a plain compare driving a plain coil has a problem.

## Why a deadband

A real level is never perfectly still. Liquid sloshes, the signal has a little noise, and a level sitting right at 85 % crosses it many times a second. A plain compare switches the alarm on and off each time: the lamp flickers, the horn chatters, and the alarm log fills with hundreds of entries. Operators learn to ignore alarms like that, which is dangerous.

The cure is a **deadband** (also called hysteresis): the alarm comes **on** at one level and goes **off** only at another, a little way back.

| High alarm | Comes on | Goes off |
|---|---|---|
| without a deadband | at 85 % or more | below 85 % |
| with a 5 % deadband | at 85 % or more | **below 80 %** |

Between 80 and 85 % the alarm keeps whatever state it had. That needs **memory**, and you already have it: a **set** coil and a **reset** coil (module 5).

1. *GE Level 85.0* → **(S)** HighAlarm
2. *LT Level 80.0* → **(R)** HighAlarm

A low alarm is the mirror: set at 15 % or less, reset above 20 %.

[[see-example: 1]]

## High, high-high, and the horn

Plants often have two levels of alarm: **high** (pay attention) and **high-high** (act now; often it also trips something, such as shutting a valve). Each is its own set and reset.

An alarm usually sounds a horn, and the operator **acknowledges** it to silence the horn; the lamp stays on until the condition clears. The horn must sound again for a **new** alarm. A memory bit, *Acked*, does it: Acknowledge sets it, a **rising edge** of the alarm resets it, and the horn is *HighAlarm AND NOT Acked*. ISA-18.2, the standard for alarm management in process plants, names the alarm's states: **active and unacknowledged**, **active and acknowledged**, **returned to normal but unacknowledged** (the condition cleared before anyone saw it: the alarm stays on the list until it is acknowledged), and **normal**; and an alarm can also be shelved, suppressed or out of service. This exercise keeps it simple: its lamp goes out when the level clears. ISA-18.2 also says every alarm should need an operator action: one that needs none teaches people to ignore alarms.

## LIM: in range or out of range

Allen-Bradley's **LIM** box (Box ▾ ▸ Analog and PID) passes power while a value is between a low and a high limit, the ends included: LIM 40 ≤ Temp ≤ 60 is "in range". With the low limit above the high one, it passes power while the value is **outside** the gap between them.

## How to do it

**First, the Example tab:** a cold room's high-temperature alarm. Move the slider to −14 °C: the alarm sets. Back to −16 °C: it stays on (inside the deadband). Down to −18 °C: it clears. Choose *A common mistake* and do the same: with no deadband it goes off at once at −16.

**Then the Exercise tab:** a tank with high and low alarms, a horn and an Acknowledge button. Open the supply valve to fill it past 85 %, acknowledge, drain it down through the deadband. Press **Check my program**.

[[example: With and without a deadband]]

Type a level into **Level**. Go up to 85: both lamps light. Come down to 83: NoDeadband goes off at once, WithDeadband stays on until you go below 80.

[[try-ladder: programs/learn/m9-deadband-try.json]]
