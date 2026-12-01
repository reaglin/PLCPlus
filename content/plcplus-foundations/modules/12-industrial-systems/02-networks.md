---
id: plc.m12.networks
title: Industrial networks and a heartbeat watchdog
minutes: 55
objectives: [plc.m12.o1]
builds-on: plc.m12.hmi
exercise: u12.remote-io
reference: [networks, modbus]
---

# Industrial networks and a heartbeat watchdog

A modern machine is a small network: the PLC, its HMI, **remote I/O** racks out on the machine, drives, robots, and the programming laptop. They share data over an **industrial network**.

## The common networks

| Network | What it is | Where you meet it |
|---|---|---|
| **EtherNet/IP** | Ethernet with the CIP protocol (ODVA) | Allen-Bradley PLCs, PowerFlex drives, many others |
| **PROFINET** | Ethernet, from PROFIBUS & PROFINET International | Siemens PLCs and their devices |
| **Modbus TCP** and **Modbus RTU** | a simple, open protocol over Ethernet (TCP) or a serial line (RTU, RS-485) | meters, small drives, almost every maker supports it |
| **DeviceNet** | a CAN-based device network (ODVA) | older Allen-Bradley plants |

On EtherNet/IP a PLC owns a **connection** to each I/O module or drive and exchanges data with it every **RPI** (requested packet interval), such as every 20 ms. That is **implicit** (I/O) messaging; a one-off read or write, as an HMI or a MSG instruction does, is **explicit** messaging.

## IP addresses

Each device on Ethernet has an **IP address**, such as 192.168.1.10, and a **subnet mask**, such as 255.255.255.0. Devices talk directly only when they are on the **same subnet**: with mask 255.255.255.0, the first three numbers must match. 192.168.1.10 and 192.168.1.20 can talk; 192.168.2.20 needs a router. Every address on a network must be **different**: two devices with the same address both stop working properly. The programming laptop needs an address on the same subnet too.

## Modbus registers

Modbus is a table of numbered **registers**:

| Table | Holds | Read with | Traditional numbering |
|---|---|---|---|
| coils | BOOLs you can write | function 01; write 05 | 00001… |
| discrete inputs | BOOLs, read only | 02 | 10001… |
| input registers | 16-bit numbers, read only | 04 | 30001… |
| holding registers | 16-bit numbers you can write | 03; write 06 or 16 | 40001… |

Watch the numbering: the **message** counts from 0, the manual often from 1. Register 40001 is holding register **0** in the message. Being one out is the most common Modbus mistake.

## When the network fails: a heartbeat

What should a machine do when a cable is cut? The data from a lost device does not change any more, and a program that only reads the data cannot tell. A **heartbeat** tells it: the remote device **toggles a bit** every half second, and the PLC watches for **changes**. No change for a couple of seconds means the link is lost: raise a fault and put the machine in a safe state.

Watch for a **change**, not a value: a lost link can leave the bit stuck TRUE or stuck FALSE. In ladder, a rising-edge and a falling-edge contact side by side see every change; a TON that each change restarts times out only when the changes stop.

Real controllers also report a lost connection themselves (on Allen-Bradley, each I/O module's input tag has a **ConnectionFaulted** bit, such as `Rack1:I.ConnectionFaulted`, and GSV reads more), and each output module can be set to turn its outputs off or hold them when the connection is lost. A heartbeat is still common between two PLCs, or a PLC and an HMI or a computer, where nothing else watches the link.

[[see-example: 1]]

## How to do it

**The Example tab:** a heartbeat watchdog. Press and let go of **Heartbeat** every second or so, as another PLC would toggle it, and LinkLost stays off. Stop for 3 s and it lights.

**Then the Exercise tab:** a conveyor on a remote I/O rack. Watch the rack's heartbeat; 2 s without a change lights Comm fault and stops the conveyor, which must not restart by itself when the link comes back. Use **Unplug the network cable** to try it. Press **Check my program**.

[[example: Watching a heartbeat]]

Toggle **Heartbeat** on and off, about once a second. Each change gives Beat one scan, which restarts the timer. Leave it alone (on or off) for 3 s and LinkLost comes on.

[[try-ladder: programs/learn/m12-heartbeat-try.json]]
