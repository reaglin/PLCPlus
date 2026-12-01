---
id: plc.m12.dialects
title: Vendor dialects: the same idea, other names
minutes: 40
objectives: [plc.m12.o4]
builds-on: plc.m12.vfd
quiz: quizzes/m12-dialects.json
reference: [dialects]
---

# Vendor dialects: the same idea, other names

PLC+ uses the names of IEC 61131-3, the international standard, with Allen-Bradley's beside them. In a plant you will meet several makers, each with its own **dialect**: the ideas are the same, the names, the addresses and some details differ. Knowing the mapping lets you read any of them.

## Instructions

| Idea | IEC 61131-3 (PLC+) | Allen-Bradley (Studio 5000) | Siemens (TIA Portal) |
|---|---|---|---|
| normally open contact | `-| |-` | XIC (examine if closed) | `-| |-` normally open contact |
| normally closed contact | `-|/|-` | XIO (examine if open) | `-|/|-` normally closed contact |
| coil | `-( )-` | OTE (output energize) | `-( )-` assignment |
| set / reset coil | `-(S)-` / `-(R)-` | OTL / OTU (latch, unlatch) | `-(S)-` / `-(R)-` |
| one-shot | `-|P|-` rising edge | ONS, OSR | `-|P|-` |
| on-delay timer | TON: IN, PT (T#5s), Q, ET | TON: Preset 5000 (ms), .DN, .TT, .ACC | TON: IN, PT (T#5S), Q, ET |
| retentive on-delay timer | (none standard; PLC+ uses Siemens' name, TONR) | RTO in ladder, RTOR in Structured Text (cleared with RES or its reset input) | TONR |
| up counter | CTU: CU, R, PV, Q, CV | CTU: .ACC, .PRE, .DN (cleared with RES) | CTU |
| compare | EQ, NE, GT, GE, LT, LE | EQU, NEQ, GRT, GEQ, LES, LEQ | CMP ==, <>, >, … |
| copy a value | MOVE | MOV | MOVE |
| scale | (by formula, or SCP in PLC+) | SCP | NORM_X then SCALE_X |
| PID | (not standard; PID in PLC+) | PID, PIDE | PID_Compact |

Three differences to watch: an Allen-Bradley timer's preset is a **number of milliseconds** (5000), not a time; its done bit is **.DN**, where IEC says **Q**; and in Studio 5000's **Structured Text** the on-delay timer is called **TONR** (*timer on delay with reset*), which is **not** retentive: the retentive one there is RTOR. IEC 61131-3 itself has only TP, TON and TOF.

[[see-example: 1]]

## Addresses

How an input is named has changed over the years:

| Where | An input | An output | A memory bit | A number |
|---|---|---|---|---|
| Studio 5000 (Logix): tags | Local:1:I.Data.0, or a name such as StartPB | Local:2:O.Data.3 | any BOOL tag | any DINT tag |
| SLC 500 | I:1/0 (slot 1, bit 0) | O:2/3 | B3:0/0 | N7:0 |
| PLC-5 | I:012/07 (rack 01, group 2, bit 07, in octal) | O:013/00 | B3:0/0 | N7:0 |
| Siemens | I 0.0 (%I0.0) | Q 0.0 (%Q0.0) | M 0.0 | MW 10, or a data block (DB) |
| IEC 61131-3 direct addresses | %IX0.0 | %QX0.0 | %MX0.0 | %MW10 |

Modern programs name tags (*StartPB*), and tie the name to the address once; older ones used the addresses themselves. When you read an old program, the address tells you where the wire lands.

## Program organization

Allen-Bradley: **tasks → programs → routines**, and Add-On Instructions for function blocks (10.5). Siemens: **organization blocks** (OB1 runs every cycle, like the main routine), **functions** (FC), **function blocks** (FB) with an **instance data block** (DB) each. IEC: programs, function blocks and functions (POUs).

## How to do it

**The Example tab:** one timer rung, with what each dialect calls its parts in the rung's comment. Then the questions on the **Exercise** tab match names across the dialects.

[[example: One timer, three dialects]]

The same on-delay timer as a rung, running: hold Start for 5 s and Lamp comes on. Read its comment: PLC+ (IEC) sets PT to T#5s and reads Q; Allen-Bradley sets a preset of 5000 ms and reads .DN; Siemens sets PT to T#5S and reads Q.

[[try-ladder: programs/learn/m12-dialect-timer.json]]
