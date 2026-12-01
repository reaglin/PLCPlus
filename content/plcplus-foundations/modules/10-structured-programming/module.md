---
id: plc.m10
number: 10
title: Structured Text and function blocks
status: draft
minutes: 300
prerequisites: [plc.m7]
outcomes:
  - plc.m10.o1: Read and write logic in Structured Text (IEC 61131-3 ST) — assignments and expressions, IF and CASE, timers and counters, and FOR loops over arrays — and say what a program does on each scan.
  - plc.m10.o2: Organize a program into function blocks with inputs, outputs and their own variables, use one block for several machines through its instances, and explain tasks, programs and routines.
topics:
  - Structured Text statements and expressions
  - IF, ELSIF and CASE
  - Timers and counters in Structured Text
  - Loops and arrays
  - Function blocks and program organization
---

Ladder is one of the languages of IEC 61131-3, the standard for PLC programming. **Structured Text** (ST) is another: a text language, a little like Pascal or Python, that is at its best where ladder is clumsy: calculations, decisions with many branches, loops over tables of data. Allen-Bradley ControlLogix and CompactLogix PLCs run ST routines beside ladder ones (Studio 5000), and so do Siemens (SCL), CODESYS and most other makers'.

In this module **My program is a text box**: you type Structured Text, and about a second after you stop typing the PLC restarts with it. Problems are listed with their **line numbers**, and the program panel shows each tag's value as it runs. Several Example tabs show the same program **in ladder too**, so you can compare the two line by line.

The last item is about **organizing** a program: writing a **function block** once and using it for several machines, as Allen-Bradley's Add-On Instructions do, and how tasks, programs and routines divide a big project. You will use everything from modules 5 to 7: seal-ins, timers, counters, compares and math.
