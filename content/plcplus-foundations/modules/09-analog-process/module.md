---
id: plc.m9
number: 9
title: Analog and process control
status: ready
minutes: 340
prerequisites: [plc.m7]
outcomes:
  - plc.m9.o1: Scale a 4–20 mA analog signal to engineering units (and explain the other ranges, such as 0–10 V), tell a broken wire from a real reading, and raise alarms on it with a deadband.
  - plc.m9.o2: Explain on/off and PID control (P, I and D), set up a PID loop on a process, and tune it to settle without too much overshoot.
topics:
  - Analog signals (4–20 mA, 0–10 V) and raw counts
  - Scaling to engineering units (SCP)
  - Alarms with a deadband
  - On/off control
  - PID control (the PID instruction)
  - Tuning a loop
---

Until now every input was on or off, and every number came from a thumbwheel. Real plants also **measure**: how full a tank is, how hot an oven is, how much water flows in a pipe. A **transmitter** turns the measurement into a current (4 to 20 mA) or a voltage (0 to 10 V), and an **analog input** turns that into a number the program can use.

This module goes from that signal to **control**. First you read the signal and turn it into real units (percent, bar, °C), spot a broken wire, and raise alarms. Then you close the loop: the program measures, compares with where the process should be, and drives a valve or a heater to get it there, first by switching on and off, then with a **PID** loop that holds the process steadily at its set point.

The machines have new parts: **transmitters** (some you set with a slider, some measure a tank or an oven), **control valves** that open part way, **heated processes** that take time to warm up, and **trends** that draw the last minute, as an operator's screen does. Each item has an Example on one machine and an Exercise on another. You will use compares, math and MOVE (module 7), and set and reset coils (module 5).

**On the lab's Allen-Bradley PLC** the instructions here are SCP, LIM and PID (or PIDE). The Reference tabs say where PLC+ differs, such as the units of the PID's integral time.
