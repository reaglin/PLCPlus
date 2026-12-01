---
id: plc.m9.on-off-control
title: Feedback control: on/off with a deadband
minutes: 50
objectives: [plc.m9.o2]
builds-on: plc.m9.alarms
example: u9.oven-onoff
exercise: u9.tank-onoff
reference: [process-control]
---

# Feedback control: on/off with a deadband

An alarm only tells someone. **Control** acts: the program measures the process, compares it with where it should be, and changes something to bring it there. That is a **feedback loop**, and it has its own words:

| Word | Means | In an oven |
|---|---|---|
| **PV**, process variable | what is measured | the temperature |
| **SP**, set point | where the PV should be | 150 °C |
| **CV**, controller output | what the program changes | the heater's power |
| **error** | the difference, SP − PV | 150 − 140 = 10 °C |

Names differ. **CV** is Allen-Bradley's name for the controller's output (and PLC+'s); textbooks and ISA call it the **controller output** or the **manipulated variable** (MV), and call the PV the **controlled variable**. The loop runs every scan: measure, compare, act, and the process responds, which the next measurement sees. A house thermostat is a feedback loop; so is a float valve in a toilet cistern.

## On/off control

The simplest controller switches the output **fully on or fully off**. A heating thermostat turns the heat on below the set point and off above it. Without a deadband it would switch on and off every few seconds around the set point and wear out the heater's contactor, so it has a **differential**, exactly the deadband of 9.3: on below SP − 2, off above SP + 2.

On a rung it is the alarm pattern again, with the output where the lamp was:

1. *LT Temp Low* → **(S)** HeatOn
2. *GT Temp High* → **(R)** HeatOn

Mind the direction. For **heating**, the output comes on when the PV is too **low**. For cooling (a fridge), it comes on when the PV is too **high**.

[[see-example: 1]]

## Why it swings

Watch the trend on the Example tab. The oven's temperature overshoots the top of the band and undershoots the bottom, every time. Heat already in the element keeps coming after the heater switches off (the process's **lag**), and it takes a moment for a change to reach the transmitter at all (its **dead time**). On/off control is fine where a swing of a few degrees does not matter: a hot-water tank, a sump pump, a tank kept between two levels. Where the PV must stay close to the set point, the next item's PID control varies the output smoothly instead.

## How to do it

**First, the Example tab:** an oven on on/off control, with a trend of the temperature, the set point and the heater. Wait for it to warm up and watch it swing around 150 °C. Open the door to see the heater work harder. Choose *A common mistake*: its set and reset are the wrong way round, and the cold oven never heats.

**Then the Exercise tab:** a tank kept between 45 % and 55 % with an on/off fill valve. Open the drain valve by hand and watch the valve cycle on the trend. Press **Check my program**.

[[example: A thermostat's differential]]

The thermostat heats at 19 °C or colder and stops at 21 °C or warmer. Type temperatures into **Temp**: go down to 19 (Heat comes on), up to 20 (it stays on), 21 (off), back to 20 (it stays off).

[[try-ladder: programs/learn/m9-onoff-try.json]]
