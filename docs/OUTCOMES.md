# PLC+ — outcomes

Every module's outcomes with their **stable IDs** (progress, mastery and reports key off them), the items that teach each one,
and the questions that give evidence for it — the grant's outcomes (Ron, question 12: written with each unit, plan 9.6) — and
how they meet **Florida's PLC course guides** on the Florida Course Repository (the readiness round, D9, 2026-12-01: the four
with the most offerings, and ETS1540, whose guide was published at the book's request the same day; their text is saved in `docs/sources/guides/`). Each module's page in PLC+ shows its part of this
mapping under *What you will be able to do* (`content/plcplus-foundations/outcome-map.json`, W.13).

**Written by `tools/make_outcomes.py`; do not edit by hand.** The tables are generated from the content; only the guides'
wording and which book outcomes meet each one are written by hand, in that script, and it stops if they name an outcome the
content does not have.

## The guides

| Course | Title | What it is |
|---|---|---|
| [ETS1542C](https://floridacourserepo.com/courses/ets1542c/guide) | Introduction to Programmable Logic Controllers | lecture and lab, 3 credits, 60 contact hours; offered at 9 colleges |
| [ETS1542](https://floridacourserepo.com/courses/ets1542/guide) | Introduction to Programmable Logic Controllers | lecture, 3 credits, 45 contact hours; offered at 5 colleges |
| [ETS2542C](https://floridacourserepo.com/courses/ets2542c/guide) | Programmable Logic Controllers | lecture and lab, 3 credits, 60 contact hours; offered at 6 colleges |
| [ETS2544C](https://floridacourserepo.com/courses/ets2544c/guide) | Programmable Logic Controllers II | lecture and lab, 2 credits, 60 contact hours; offered at 3 colleges |
| [ETS1540](https://floridacourserepo.com/courses/ets1540/guide) | Industrial Applications Using PLCs and Robotics | lecture, 3 credits, 45 contact hours; offered at 4 colleges, usually after ETS1542 |

Other Florida PLC courses: ETS1540C, the same course as ETS1540 with its lab (3 colleges; its guide is saved in `docs/sources/guides/ets1540c.txt`, and ETS1540 above stands for both); ETS3543 and ETS4543C are upper-division courses at one or two colleges; EET2525C at one. ETS1542 and ETS1542C are the same course without and with its lab (ETS1542 says ETS2542 is equivalent in SCNS).

## Summary

- **44 outcomes** in 12 modules, all of them written (modules 9, 10 and 12 on 2026-12-01, after the readiness round, D3).
- **Outcomes of written modules no item teaches:** none.
- **Outcomes of written modules no module-check question tests:** none.
- **Outcomes that meet no guide** (the book's own, mostly the electrical and logic foundations the guides take as a prerequisite, ETS1511C or EET1084C): plc.m1.o1, plc.m1.o2, plc.m1.o3, plc.m12.o4.
- **Guide outcomes with nothing in the book:** ETS2544C required 5 (SCADA); ETS2544C optional 2 (Motion control); ETS2544C optional 3 (IIoT and Industry 4.0); ETS2544C optional 5 (OT cybersecurity); ETS1540 required 4 (Industrial robots and robotic cells); ETS1540 optional 1 (Vision and infrared sensing); ETS1540 optional 2 (Supply chain and logistics); ETS1540 optional 5 (Teaching a robot) — left to the course (the end of this page).

## ETS1542C Introduction to Programmable Logic Controllers

Lecture and lab, 3 credits, 60 contact hours; offered at 9 colleges. The guide's outcomes are bulleted; they are numbered here in its order, some shortened.

### Required outcomes

| # | ETS1542C outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Explain the fundamental theory and operation of a PLC, including CPU operation, memory organization, and the scan cycle. | `plc.m4.o1` Name the parts of a PLC (power supply, processor, memory, input and output modules, rack, programming software) and say what each does.<br>`plc.m4.o4` Explain the scan cycle (read the inputs, run the program top to bottom, write the outputs) and what follows from it.<br>`plc.m4.o5` Explain tags and addresses, how a tag names an input, an output or a memory value, and its data type. |
| 2 | Identify and describe PLC hardware components, including power supplies, processors, I/O modules, and communication ports. | `plc.m4.o1` Name the parts of a PLC (power supply, processor, memory, input and output modules, rack, programming software) and say what each does.<br>`plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output. |
| 3 | Interpret and construct ladder logic diagrams using basic instructions such as XIC, XIO and OTE. | `plc.m2.o3` Describe AND, OR and NOT, and the contacts that make each: in series, in parallel, and normally closed.<br>`plc.m3.o2` Read a relay ladder diagram: its rails and rungs, its contacts and coils, and what each rung does.<br>`plc.m5.o1` Write rungs with normally open and normally closed contacts in series (AND) and in parallel (OR) to drive coils.<br>`plc.m5.o2` Write a seal-in rung that starts and stops a motor, with a Stop button wired normally closed.<br>`plc.m5.o4` Use set and reset coils to latch a memory tag, and control a process with it. |
| 4 | Configure and connect discrete digital input and output devices to a PLC system. | `plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output.<br>`plc.m4.o3` Describe the common sensors (limit switch, float switch, proximity sensor and photo eye) and how they are wired to fail safe. |
| 5 | Program and apply timer and counter instructions to solve industrial control problems. | `plc.m6.o1` Use on-delay, off-delay and pulse timers (TON, TOF, TP) to time events.<br>`plc.m6.o2` Use a retentive timer (TONR; RTO on Allen-Bradley) to add up time over several runs, and explain when a timer must keep its time through a stop.<br>`plc.m6.o3` Count events with up, down and up/down counters (CTU, CTD, CTUD).<br>`plc.m6.o4` Cascade timers and counters to time or count beyond one instruction. |
| 6 | Use PLC programming software to enter, edit, download, and monitor ladder logic programs on a hardware or simulated PLC. | `plc.m5.o1` Write rungs with normally open and normally closed contacts in series (AND) and in parallel (OR) to drive coils.<br>`plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is. |
| 7 | Apply systematic troubleshooting techniques to diagnose and correct faults in PLC-based control systems. | `plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is.<br>`plc.m11.o2` Find the fault in a machine with a wiring or device failure (a broken wire, a short, two wires crossed, a stuck sensor, or an output device that does not work), and tell it apart from a program fault.<br>`plc.m11.o3` Find a bug in a program that does not do what its task asks (a double coil, a seal-in on the wrong tag, a timer reset every scan), fix it, and test the fix. |
| 8 | Demonstrate safe work practices when wiring, operating, and maintaining PLC systems in a laboratory environment. | `plc.m1.o4` Describe safe working practice at a control panel, including the steps of lockout/tagout in order. |

### Optional outcomes

| # | ETS1542C outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Program and apply data manipulation instructions such as move, compare, and arithmetic operations. | `plc.m7.o1` Compare numbers with EQ, NE, GT, GE, LT and LE (EQU, NEQ, GRT, GEQ, LES, LEQ on Allen-Bradley) to make decisions in a program.<br>`plc.m7.o3` Calculate with ADD, SUB, MUL, DIV and MOD, and explain whole-number division, overflow and dividing by zero.<br>`plc.m7.o4` Copy values with MOVE (MOV) to set presets, displays and recipes. |
| 2 | Configure and interpret analog input and output modules using standard 4–20 mA and 0–10 VDC signal ranges. | `plc.m9.o1` Scale a 4–20 mA analog signal to engineering units (and explain the other ranges, such as 0–10 V), tell a broken wire from a real reading, and raise alarms on it with a deadband. |
| 3 | Demonstrate basic programming using alternative IEC 61131-3 languages such as ST or FBD. | `plc.m10.o1` Read and write logic in Structured Text (IEC 61131-3 ST) — assignments and expressions, IF and CASE, timers and counters, and FOR loops over arrays — and say what a program does on each scan.<br>`plc.m10.o2` Organize a program into function blocks with inputs, outputs and their own variables, use one block for several machines through its instances, and explain tasks, programs and routines. |
| 4 | Interface a PLC with an HMI for basic operator display and control. | `plc.m12.o1` Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection. |
| 5 | Configure basic industrial communication networks such as DeviceNet, EtherNet/IP, or Modbus. | `plc.m12.o1` Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection. |
| 6 | Apply PLC programming techniques to control Variable Frequency Drives (VFDs) for motor speed regulation. | `plc.m12.o3` Control a motor through a variable-frequency drive: run and stop it, send its speed reference within limits, and handle its at-speed and fault signals and the fault reset. |

## ETS1542 Introduction to Programmable Logic Controllers

Lecture, 3 credits, 45 contact hours; offered at 5 colleges. The guide's outcomes are bulleted; they are numbered here in its order, some shortened.

### Required outcomes

| # | ETS1542 outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Explain what a PLC is, why it replaced relay panels, and how the scan cycle decides what the machine does. | `plc.m3.o1` Explain how a relay and a contactor work: a coil that, when energized, opens or closes contacts.<br>`plc.m3.o2` Read a relay ladder diagram: its rails and rungs, its contacts and coils, and what each rung does.<br>`plc.m4.o4` Explain the scan cycle (read the inputs, run the program top to bottom, write the outputs) and what follows from it. |
| 2 | Identify PLC hardware (power supply, processor, discrete I/O modules, communication ports) and read a wiring diagram for field devices. | `plc.m4.o1` Name the parts of a PLC (power supply, processor, memory, input and output modules, rack, programming software) and say what each does.<br>`plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output.<br>`plc.m4.o3` Describe the common sensors (limit switch, float switch, proximity sensor and photo eye) and how they are wired to fail safe. |
| 3 | Write, enter, download and monitor ladder logic using examine-if-closed, examine-if-open and output instructions, including seal-in and interlock rungs. | `plc.m3.o3` Explain how a seal-in (holding) circuit keeps a motor running after Start is let go, and why Stop is wired normally closed.<br>`plc.m3.o4` Explain an interlock: why two outputs that must never be on together each check the other.<br>`plc.m5.o1` Write rungs with normally open and normally closed contacts in series (AND) and in parallel (OR) to drive coils.<br>`plc.m5.o2` Write a seal-in rung that starts and stops a motor, with a Stop button wired normally closed.<br>`plc.m5.o3` Use limit switches and an interlock so that a motion stops at its limit and two outputs are never on together.<br>`plc.m5.o4` Use set and reset coils to latch a memory tag, and control a process with it. |
| 4 | Program timers and counters to solve timing and counting problems. | `plc.m6.o1` Use on-delay, off-delay and pulse timers (TON, TOF, TP) to time events.<br>`plc.m6.o2` Use a retentive timer (TONR; RTO on Allen-Bradley) to add up time over several runs, and explain when a timer must keep its time through a stop.<br>`plc.m6.o3` Count events with up, down and up/down counters (CTU, CTD, CTUD).<br>`plc.m6.o4` Cascade timers and counters to time or count beyond one instruction. |
| 5 | Control a motor with a PLC (start/stop, forward/reverse) and sequence a series of events. | `plc.m5.o2` Write a seal-in rung that starts and stops a motor, with a Stop button wired normally closed.<br>`plc.m5.o3` Use limit switches and an interlock so that a motion stops at its limit and two outputs are never on together.<br>`plc.m8.o1` Program a machine as a sequence of steps, one memory bit per step, each step moving on only when a sensor says the step before has finished. |
| 6 | Organise a PLC project: tags or addresses, program files and documentation. | `plc.m4.o5` Explain tags and addresses, how a tag names an input, an output or a memory value, and its data type.<br>`plc.m7.o2` Choose a data type (BOOL, INT, DINT, REAL, TIME) for a value, and use an array with an index, checking the index before it is used. |
| 7 | Set up Ethernet communication between a PLC, a programming computer and an HMI. | `plc.m12.o1` Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection. |
| 8 | Troubleshoot a PLC system using status indicators, online monitoring and a meter, and work safely around energised equipment. | `plc.m1.o4` Describe safe working practice at a control panel, including the steps of lockout/tagout in order.<br>`plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is.<br>`plc.m11.o2` Find the fault in a machine with a wiring or device failure (a broken wire, a short, two wires crossed, a stuck sensor, or an output device that does not work), and tell it apart from a program fault. |

### Optional outcomes

| # | ETS1542 outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Use number systems (binary, hexadecimal, BCD) and Boolean logic in PLC addressing. | `plc.m2.o1` Convert whole numbers between decimal, binary and hexadecimal, and read a PLC word (an input module, an INT tag) as its bits.<br>`plc.m2.o2` Read and write a number in BCD (binary-coded decimal), as thumbwheel switches and displays use it.<br>`plc.m2.o3` Describe AND, OR and NOT, and the contacts that make each: in series, in parallel, and normally closed.<br>`plc.m2.o4` Write the truth table of an expression with up to four inputs, using the order of operations, brackets and XOR, and turn a sentence into an expression. |
| 2 | Use compare, move and math instructions. | `plc.m7.o1` Compare numbers with EQ, NE, GT, GE, LT and LE (EQU, NEQ, GRT, GEQ, LES, LEQ on Allen-Bradley) to make decisions in a program.<br>`plc.m7.o3` Calculate with ADD, SUB, MUL, DIV and MOD, and explain whole-number division, overflow and dividing by zero.<br>`plc.m7.o4` Copy values with MOVE (MOV) to set presets, displays and recipes. |
| 3 | Wire sinking and sourcing inputs and outputs. | `plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output. |
| 4 | Read or write simple programs in a second IEC 61131-3 language such as FBD or ST. | `plc.m10.o1` Read and write logic in Structured Text (IEC 61131-3 ST) — assignments and expressions, IF and CASE, timers and counters, and FOR loops over arrays — and say what a program does on each scan.<br>`plc.m10.o2` Organize a program into function blocks with inputs, outputs and their own variables, use one block for several machines through its instances, and explain tasks, programs and routines. |

## ETS2542C Programmable Logic Controllers

Lecture and lab, 3 credits, 60 contact hours; offered at 6 colleges. The guide's outcomes are bulleted; they are numbered here in its order, some shortened.

### Required outcomes

| # | ETS2542C outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Identify and describe the major hardware components of a PLC system, including the CPU, power supply, I/O modules, and programming terminal. | `plc.m4.o1` Name the parts of a PLC (power supply, processor, memory, input and output modules, rack, programming software) and say what each does.<br>`plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output. |
| 2 | Explain the PLC scan cycle and how a controller reads inputs, executes logic, and updates outputs in real time. | `plc.m4.o4` Explain the scan cycle (read the inputs, run the program top to bottom, write the outputs) and what follows from it. |
| 3 | Develop and enter ladder logic programs using basic instructions including XIC, XIO and OTE coils. | `plc.m3.o2` Read a relay ladder diagram: its rails and rungs, its contacts and coils, and what each rung does.<br>`plc.m5.o1` Write rungs with normally open and normally closed contacts in series (AND) and in parallel (OR) to drive coils.<br>`plc.m5.o2` Write a seal-in rung that starts and stops a motor, with a Stop button wired normally closed.<br>`plc.m5.o4` Use set and reset coils to latch a memory tag, and control a process with it. |
| 4 | Program and apply timer and counter instructions to control sequences and timed operations. | `plc.m6.o1` Use on-delay, off-delay and pulse timers (TON, TOF, TP) to time events.<br>`plc.m6.o2` Use a retentive timer (TONR; RTO on Allen-Bradley) to add up time over several runs, and explain when a timer must keep its time through a stop.<br>`plc.m6.o3` Count events with up, down and up/down counters (CTU, CTD, CTUD).<br>`plc.m6.o4` Cascade timers and counters to time or count beyond one instruction. |
| 5 | Connect and wire discrete input and output devices, including pushbuttons, limit switches, pilot lights, and relay coils, to a PLC I/O chassis. | `plc.m3.o1` Explain how a relay and a contactor work: a coil that, when energized, opens or closes contacts.<br>`plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output.<br>`plc.m4.o3` Describe the common sensors (limit switch, float switch, proximity sensor and photo eye) and how they are wired to fail safe. |
| 6 | Use programming software to create, upload, download, monitor, and edit PLC programs. | `plc.m5.o1` Write rungs with normally open and normally closed contacts in series (AND) and in parallel (OR) to drive coils.<br>`plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is. |
| 7 | Interpret and troubleshoot ladder logic programs to diagnose faults in a PLC-controlled system. | `plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is.<br>`plc.m11.o2` Find the fault in a machine with a wiring or device failure (a broken wire, a short, two wires crossed, a stuck sensor, or an output device that does not work), and tell it apart from a program fault.<br>`plc.m11.o3` Find a bug in a program that does not do what its task asks (a double coil, a seal-in on the wrong tag, a timer reset every scan), fix it, and test the fix. |
| 8 | Apply Boolean logic and number systems (binary, hexadecimal, BCD) relevant to PLC data addressing and bit manipulation. | `plc.m2.o1` Convert whole numbers between decimal, binary and hexadecimal, and read a PLC word (an input module, an INT tag) as its bits.<br>`plc.m2.o2` Read and write a number in BCD (binary-coded decimal), as thumbwheel switches and displays use it.<br>`plc.m2.o3` Describe AND, OR and NOT, and the contacts that make each: in series, in parallel, and normally closed.<br>`plc.m2.o4` Write the truth table of an expression with up to four inputs, using the order of operations, brackets and XOR, and turn a sentence into an expression. |

### Optional outcomes

| # | ETS2542C outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Perform basic data manipulation instructions including move, compare, and math operations. | `plc.m7.o1` Compare numbers with EQ, NE, GT, GE, LT and LE (EQU, NEQ, GRT, GEQ, LES, LEQ on Allen-Bradley) to make decisions in a program.<br>`plc.m7.o2` Choose a data type (BOOL, INT, DINT, REAL, TIME) for a value, and use an array with an index, checking the index before it is used.<br>`plc.m7.o3` Calculate with ADD, SUB, MUL, DIV and MOD, and explain whole-number division, overflow and dividing by zero.<br>`plc.m7.o4` Copy values with MOVE (MOV) to set presets, displays and recipes. |
| 2 | Configure and program a sequencer instruction for repetitive machine cycles. | `plc.m8.o1` Program a machine as a sequence of steps, one memory bit per step, each step moving on only when a sensor says the step before has finished.<br>`plc.m8.o3` Run a sequence from a step number (an INT tag), with compare instructions choosing the outputs and MOVE choosing the next step. |
| 3 | Interface a PLC with analog input/output modules and interpret 4–20 mA signal loops. | `plc.m9.o1` Scale a 4–20 mA analog signal to engineering units (and explain the other ranges, such as 0–10 V), tell a broken wire from a real reading, and raise alarms on it with a deadband. |
| 4 | Demonstrate basic PLC communications using a data highway or Ethernet network connection. | `plc.m12.o1` Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection. |
| 5 | Integrate PLC control with electro-mechanical devices such as solenoid valves, proximity sensors, and photo sensors. | `plc.m4.o3` Describe the common sensors (limit switch, float switch, proximity sensor and photo eye) and how they are wired to fail safe.<br>`plc.m5.o4` Use set and reset coils to latch a memory tag, and control a process with it.<br>`plc.m5.o5` Use an edge contact to act once when a signal changes, and remember an event until it is acted on. |
| 6 | Interpret process control system documentation including wiring diagrams and I/O lists. | `plc.m3.o2` Read a relay ladder diagram: its rails and rungs, its contacts and coils, and what each rung does.<br>`plc.m4.o5` Explain tags and addresses, how a tag names an input, an output or a memory value, and its data type. |

## ETS2544C Programmable Logic Controllers II

Lecture and lab, 2 credits, 60 contact hours; offered at 3 colleges. The guide's outcomes are bulleted; they are numbered here in its order, some shortened.

### Required outcomes

| # | ETS2544C outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Design and implement advanced ladder logic programs incorporating data manipulation, math, and comparison instructions. | `plc.m7.o1` Compare numbers with EQ, NE, GT, GE, LT and LE (EQU, NEQ, GRT, GEQ, LES, LEQ on Allen-Bradley) to make decisions in a program.<br>`plc.m7.o2` Choose a data type (BOOL, INT, DINT, REAL, TIME) for a value, and use an array with an index, checking the index before it is used.<br>`plc.m7.o3` Calculate with ADD, SUB, MUL, DIV and MOD, and explain whole-number division, overflow and dividing by zero.<br>`plc.m7.o4` Copy values with MOVE (MOV) to set presets, displays and recipes. |
| 2 | Program and configure function block diagrams (FBD) and sequential function charts (SFC) in compliance with IEC 61131-3. | `plc.m8.o2` Design a state machine (named states, the moves between them and their conditions, a stop or fault state and the way back to idle), and read an introductory SFC chart.<br>`plc.m10.o2` Organize a program into function blocks with inputs, outputs and their own variables, use one block for several machines through its instances, and explain tasks, programs and routines. |
| 3 | Configure and troubleshoot analog and discrete I/O modules, including scaling and signal conditioning. | `plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output.<br>`plc.m9.o1` Scale a 4–20 mA analog signal to engineering units (and explain the other ranges, such as 0–10 V), tell a broken wire from a real reading, and raise alarms on it with a deadband. |
| 4 | Design and configure HMI screens, including operator displays, alarm management, and data visualization. | `plc.m9.o1` Scale a 4–20 mA analog signal to engineering units (and explain the other ranges, such as 0–10 V), tell a broken wire from a real reading, and raise alarms on it with a deadband.<br>`plc.m12.o1` Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection. |
| 5 | Integrate PLC systems with SCADA platforms for real-time data monitoring, historical logging, and supervisory control. | **left to the course** (see the end of this page) |
| 6 | Apply industrial communication protocols (e.g., EtherNet/IP, Modbus TCP, DeviceNet) to network PLCs, HMIs, and distributed I/O devices. | `plc.m12.o1` Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection. |
| 7 | Perform systematic troubleshooting and diagnostics on PLC hardware and software faults to minimize industrial downtime. | `plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is.<br>`plc.m11.o2` Find the fault in a machine with a wiring or device failure (a broken wire, a short, two wires crossed, a stuck sensor, or an output device that does not work), and tell it apart from a program fault.<br>`plc.m11.o3` Find a bug in a program that does not do what its task asks (a double coil, a seal-in on the wrong tag, a timer reset every scan), fix it, and test the fix. |
| 8 | Demonstrate safe work practices consistent with OSHA standards when installing, wiring, and maintaining PLC-based control systems. | `plc.m1.o4` Describe safe working practice at a control panel, including the steps of lockout/tagout in order.<br>`plc.m12.o2` Describe machine safety systems (emergency stops, stop categories, two-channel guards, safety relays and safety PLCs) and what an ordinary PLC program must leave to them. |

### Optional outcomes

| # | ETS2544C outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Develop process control loops (PID) using PLC instructions for closed-loop industrial applications. | `plc.m9.o2` Explain on/off and PID control (P, I and D), set up a PID loop on a process, and tune it to settle without too much overshoot. |
| 2 | Explore motion control programming concepts including drive configuration and axis control. | **left to the course** (see the end of this page) |
| 3 | Investigate IIoT and Industry 4.0 integration with PLC and SCADA environments. | **left to the course** (see the end of this page) |
| 4 | Utilize emulation and simulation software for program testing and validation prior to deployment. | `plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is. |
| 5 | Analyze cybersecurity considerations for OT and ICS environments. | **left to the course** (see the end of this page) |

## ETS1540 Industrial Applications Using PLCs and Robotics

Lecture, 3 credits, 45 contact hours; offered at 4 colleges, usually after ETS1542. The guide's outcomes are bulleted; they are numbered here in its order, some shortened.

### Required outcomes

| # | ETS1540 outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Explain the role of a PLC in an automated industrial system and how it interfaces with sensors, actuators, conveyors and robots. | `plc.m4.o1` Name the parts of a PLC (power supply, processor, memory, input and output modules, rack, programming software) and say what each does.<br>`plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output.<br>`plc.m4.o3` Describe the common sensors (limit switch, float switch, proximity sensor and photo eye) and how they are wired to fail safe. |
| 2 | Interface digital (discrete) and analog inputs and outputs to a PLC. | `plc.m4.o2` Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output.<br>`plc.m9.o1` Scale a 4–20 mA analog signal to engineering units (and explain the other ranges, such as 0–10 V), tell a broken wire from a real reading, and raise alarms on it with a deadband. |
| 3 | Write, enter and test ladder-logic programs for industrial sequences, using timers, counters and interlocks. | `plc.m5.o3` Use limit switches and an interlock so that a motion stops at its limit and two outputs are never on together.<br>`plc.m6.o1` Use on-delay, off-delay and pulse timers (TON, TOF, TP) to time events.<br>`plc.m6.o3` Count events with up, down and up/down counters (CTU, CTD, CTUD).<br>`plc.m8.o1` Program a machine as a sequence of steps, one memory bit per step, each step moving on only when a sensor says the step before has finished.<br>`plc.m8.o2` Design a state machine (named states, the moves between them and their conditions, a stop or fault state and the way back to idle), and read an introductory SFC chart. |
| 4 | Describe the types and parts of industrial robots and how a PLC coordinates a multi-station robotic cell. | **left to the course** (see the end of this page) |
| 5 | Apply PLCs and robots to material flow: moving, identifying and sorting product. | `plc.m6.o3` Count events with up, down and up/down counters (CTU, CTD, CTUD).<br>`plc.m8.o1` Program a machine as a sequence of steps, one memory bit per step, each step moving on only when a sensor says the step before has finished.<br>`plc.m12.o3` Control a motor through a variable-frequency drive: run and stop it, send its speed reference within limits, and handle its at-speed and fault signals and the fault reset. |
| 6 | Work safely around automated machinery: lockout/tagout, guarding and robot safety zones. | `plc.m1.o4` Describe safe working practice at a control panel, including the steps of lockout/tagout in order.<br>`plc.m12.o2` Describe machine safety systems (emergency stops, stop categories, two-channel guards, safety relays and safety PLCs) and what an ordinary PLC program must leave to them. |

### Optional outcomes

| # | ETS1540 outcome | Book outcomes that meet it |
|---|---|---|
| 1 | Use vision (video feed) and infrared sensing to identify and track product (North Florida). | **left to the course** (see the end of this page) |
| 2 | Relate automation to supply-chain and logistics operations (North Florida). | **left to the course** (see the end of this page) |
| 3 | Simulate a PLC or robot program before running it on equipment. | `plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is. |
| 4 | Build or modify a human-machine interface (HMI) screen. | `plc.m12.o1` Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection. |
| 5 | Teach and run a robot program on an industrial robot (prepares for Fanuc training at CF). | **left to the course** (see the end of this page) |
| 6 | Troubleshoot a faulted automated system. | `plc.m11.o1` Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is.<br>`plc.m11.o2` Find the fault in a machine with a wiring or device failure (a broken wire, a short, two wires crossed, a stuck sensor, or an output device that does not work), and tell it apart from a program fault.<br>`plc.m11.o3` Find a bug in a program that does not do what its task asks (a double coil, a seal-in on the wrong tag, a timer reset every scan), fix it, and test the fix. |

## Module by module

### Module 1: Electrical foundations (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m1.o1` | Explain voltage, current and resistance, and use Ohm's law to find one from the other two. | 1.1 Voltage, current and resistance | 3 / 5 |
| `plc.m1.o2` | Tell a series circuit from a parallel one, say what each does to current and voltage, and explain why switches in series make AND and in parallel make OR. | 1.2 Series and parallel circuits | 3 / 4 |
| `plc.m1.o3` | Say where AC and DC are used in a control panel, such as 120 V AC control power, 24 V DC for PLC inputs and outputs, and three-phase power for motors. | 1.3 AC and DC in a control panel | 2 / 5 |
| `plc.m1.o4` | Describe safe working practice at a control panel, including the steps of lockout/tagout in order. | 1.4 Working safely: lockout/tagout | 2 / 5 |

### Module 2: Logic and number systems (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m2.o1` | Convert whole numbers between decimal, binary and hexadecimal, and read a PLC word (an input module, an INT tag) as its bits. | 2.1 Binary and hexadecimal | 3 / 6 |
| `plc.m2.o2` | Read and write a number in BCD (binary-coded decimal), as thumbwheel switches and displays use it. | 2.2 BCD: binary-coded decimal | 3 / 6 |
| `plc.m2.o3` | Describe AND, OR and NOT, and the contacts that make each: in series, in parallel, and normally closed. | 2.3 AND, OR and NOT | 2 / 5 |
| `plc.m2.o4` | Write the truth table of an expression with up to four inputs, using the order of operations, brackets and XOR, and turn a sentence into an expression. | 2.4 Truth tables for larger expressions | 2 / 6 |

### Module 3: Relay control (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m3.o1` | Explain how a relay and a contactor work: a coil that, when energized, opens or closes contacts. | 3.1 Relays and contactors | 2 / 0 |
| `plc.m3.o2` | Read a relay ladder diagram: its rails and rungs, its contacts and coils, and what each rung does. | 3.2 Reading a ladder diagram | 1 / 0 |
| `plc.m3.o3` | Explain how a seal-in (holding) circuit keeps a motor running after Start is let go, and why Stop is wired normally closed. | 3.3 The seal-in circuit | 2 / 0 |
| `plc.m3.o4` | Explain an interlock: why two outputs that must never be on together each check the other. | 3.4 Interlocks | 1 / 0 |

### Module 4: PLC fundamentals (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m4.o1` | Name the parts of a PLC (power supply, processor, memory, input and output modules, rack, programming software) and say what each does. | 4.1 Inside a PLC | 2 / 4 |
| `plc.m4.o2` | Explain how discrete input and output modules connect field devices to tags, including sinking and sourcing and the kinds of output. | 4.2 Input and output modules | 2 / 5 |
| `plc.m4.o3` | Describe the common sensors (limit switch, float switch, proximity sensor and photo eye) and how they are wired to fail safe. | 4.3 Sensors | 2 / 5 |
| `plc.m4.o4` | Explain the scan cycle (read the inputs, run the program top to bottom, write the outputs) and what follows from it. | 4.4 The scan cycle | 2 / 5 |
| `plc.m4.o5` | Explain tags and addresses, how a tag names an input, an output or a memory value, and its data type. | 4.5 Tags and addresses | 2 / 5 |

### Module 5: Basic ladder programming (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m5.o1` | Write rungs with normally open and normally closed contacts in series (AND) and in parallel (OR) to drive coils. | 5.1 Contacts and coils: a pilot light station | 2 / 0 |
| `plc.m5.o2` | Write a seal-in rung that starts and stops a motor, with a Stop button wired normally closed. | 5.2 The seal-in: start and stop a motor | 1 / 0 |
| `plc.m5.o3` | Use limit switches and an interlock so that a motion stops at its limit and two outputs are never on together. | 5.3 Limit switches and interlocks: a garage door | 2 / 0 |
| `plc.m5.o4` | Use set and reset coils to latch a memory tag, and control a process with it. | 5.4 Set and reset: fill and drain a tank | 2 / 0 |
| `plc.m5.o5` | Use an edge contact to act once when a signal changes, and remember an event until it is acted on. | 5.5 Edges and memory: sort metal from plastic | 1 / 0 |

### Module 6: Timers and counters (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m6.o1` | Use on-delay, off-delay and pulse timers (TON, TOF, TP) to time events. | 6.1 On-delay timers: a traffic light; 6.2 Off-delay and pulse timers: an exhaust fan | 4 / 0 |
| `plc.m6.o2` | Use a retentive timer (TONR; RTO on Allen-Bradley) to add up time over several runs, and explain when a timer must keep its time through a stop. | 6.3 Retentive timing: a pump's service light | 2 / 0 |
| `plc.m6.o3` | Count events with up, down and up/down counters (CTU, CTD, CTUD). | 6.4 Counters: parts in a batch | 2 / 0 |
| `plc.m6.o4` | Cascade timers and counters to time or count beyond one instruction. | 6.5 Cascading timers and counters: a case packer | 2 / 0 |

### Module 7: Data and math (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m7.o1` | Compare numbers with EQ, NE, GT, GE, LT and LE (EQU, NEQ, GRT, GEQ, LES, LEQ on Allen-Bradley) to make decisions in a program. | 7.1 Compare numbers | 2 / 0 |
| `plc.m7.o2` | Choose a data type (BOOL, INT, DINT, REAL, TIME) for a value, and use an array with an index, checking the index before it is used. | 7.3 MOVE and data types; 7.4 Arrays: a table of values | 3 / 0 |
| `plc.m7.o3` | Calculate with ADD, SUB, MUL, DIV and MOD, and explain whole-number division, overflow and dividing by zero. | 7.2 Math: add, subtract, multiply, divide | 3 / 0 |
| `plc.m7.o4` | Copy values with MOVE (MOV) to set presets, displays and recipes. | 7.3 MOVE and data types | 2 / 0 |

### Module 8: Sequencing and state machines (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m8.o1` | Program a machine as a sequence of steps, one memory bit per step, each step moving on only when a sensor says the step before has finished. | 8.1 Step logic: a stamping station; 8.2 Sequencers with a step number: a batch tank | 3 / 0 |
| `plc.m8.o2` | Design a state machine (named states, the moves between them and their conditions, a stop or fault state and the way back to idle), and read an introductory SFC chart. | 8.3 State machines: a gate that can stop anywhere; 8.4 An introduction to SFC (Sequential Function Chart) | 4 / 7 |
| `plc.m8.o3` | Run a sequence from a step number (an INT tag), with compare instructions choosing the outputs and MOVE choosing the next step. | 8.2 Sequencers with a step number: a batch tank | 3 / 0 |

### Module 9: Analog and process control (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m9.o1` | Scale a 4–20 mA analog signal to engineering units (and explain the other ranges, such as 0–10 V), tell a broken wire from a real reading, and raise alarms on it with a deadband. | 9.1 Analog signals: 4–20 mA and raw counts; 9.2 Scaling to engineering units; 9.3 Alarms with a deadband | 6 / 0 |
| `plc.m9.o2` | Explain on/off and PID control (P, I and D), set up a PID loop on a process, and tune it to settle without too much overshoot. | 9.4 Feedback control: on/off with a deadband; 9.5 PID control; 9.6 Tuning a loop | 4 / 0 |

### Module 10: Structured Text and function blocks (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m10.o1` | Read and write logic in Structured Text (IEC 61131-3 ST) — assignments and expressions, IF and CASE, timers and counters, and FOR loops over arrays — and say what a program does on each scan. | 10.1 Structured Text: statements and expressions; 10.2 Decisions: IF, ELSIF and CASE; 10.3 Timers and counters in Structured Text; 10.4 Loops and arrays | 7 / 0 |
| `plc.m10.o2` | Organize a program into function blocks with inputs, outputs and their own variables, use one block for several machines through its instances, and explain tasks, programs and routines. | 10.5 Function blocks and program organization | 3 / 0 |

### Module 11: Troubleshooting (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m11.o1` | Follow a troubleshooting method, and use diagnostic tools (live values on the rungs, the wiring list, stepping one scan, forcing, the replay of a failed test) to find where a fault is. | 11.1 A method, and the tools to use; 11.2 Input faults: wires, shorts and stuck sensors; 11.3 Output and device faults; 11.4 Find and fix the bug: a double coil; 11.5 Find and fix the bug: a seal-in on the wrong tag; 11.6 Find and fix the bug: a timer reset every scan | 3 / 8 |
| `plc.m11.o2` | Find the fault in a machine with a wiring or device failure (a broken wire, a short, two wires crossed, a stuck sensor, or an output device that does not work), and tell it apart from a program fault. | 11.2 Input faults: wires, shorts and stuck sensors; 11.3 Output and device faults | 4 / 14 |
| `plc.m11.o3` | Find a bug in a program that does not do what its task asks (a double coil, a seal-in on the wrong tag, a timer reset every scan), fix it, and test the fix. | 11.4 Find and fix the bug: a double coil; 11.5 Find and fix the bug: a seal-in on the wrong tag; 11.6 Find and fix the bug: a timer reset every scan | 3 / 0 |

### Module 12: Industrial systems (draft)

| ID | The learner can | Taught in | Questions (check / practice) |
|---|---|---|---|
| `plc.m12.o1` | Explain how an HMI and a PLC share data, write the status and alarm logic an HMI shows, and describe industrial networks (EtherNet/IP, Modbus, IP addresses), with a watchdog for a lost connection. | 12.1 The HMI: what the operator sees; 12.2 Industrial networks and a heartbeat watchdog | 5 / 0 |
| `plc.m12.o2` | Describe machine safety systems (emergency stops, stop categories, two-channel guards, safety relays and safety PLCs) and what an ordinary PLC program must leave to them. | 12.3 Machine safety systems | 3 / 0 |
| `plc.m12.o3` | Control a motor through a variable-frequency drive: run and stop it, send its speed reference within limits, and handle its at-speed and fault signals and the fault reset. | 12.4 Variable-frequency drives | 2 / 0 |
| `plc.m12.o4` | Read the same instructions and addresses in the Allen-Bradley, Siemens and IEC 61131-3 dialects. | 12.5 Vendor dialects: the same idea, other names | 1 / 5 |

## What the book leaves to the course

**A PlusBook accompanies a real course.** Ron, 2026-11-30: *"the books are meant to accompany an actual course that has a professor and is guiding the course. There will be situations where we do not meet all the outcomes, and there will also be situations where we have gaps in the learning. That is not a big issue because we do expect that the professor is in charge of the course will be able to identify these and steer the course in the direction that they need to go."* So these are listed for the instructor, not as faults to close:

- **The real PLC and its software.** PLC+ runs a simulated PLC in its own editor; downloading to a controller, uploading, the vendor's software (RSLogix 500, Studio 5000, TIA Portal), status LEDs and wiring a real chassis are the lab's (the guides' "enter, edit, download and monitor" outcomes are met here only for entering, editing and monitoring). The Laboratory tab is where the instructor's lab exercises go (plan 13.5).
- **Motion control** (servo axes; ETS2544C optional 2), **SCADA** (ETS2544C 5), **IIoT** and **OT cybersecurity** (ETS2544C optional 3 and 5): not in the book. Drives (VFDs) are in module 12; servo motion is not.
- **Partly met** (marked *partly* in the tables): the **Function Block Diagram** language (the book reads SFC and writes function blocks in Structured Text; ETS2544C 2); **building HMI screens** (the book writes the status and alarm logic a screen shows; ETS2544C 4, ETS1540 optional 4); **configuring networks** hands-on (described, with IP addresses, Modbus registers and a heartbeat; ETS1542C optional 5, ETS1542 7); **0–10 V signals and analog outputs** (the book scales 4–20 mA inputs; ETS1542C optional 2). The lab does the rest.
- **Robots** (ETS1540 required 4, optional 5): the types and parts of industrial robots, robotic cells, teaching a robot; and **vision and infrared identification** and **supply chain** (ETS1540 optional 1 and 2). PLC+ has no robot; the PLC side of a cell (sequences, interlocks, safety) is in modules 8 and 12.
- **Analog output wiring and transmitter calibration** on real hardware: PLC+ simulates the signals (module 9); wiring a loop and calibrating a transmitter with a loop calibrator are the lab's.
