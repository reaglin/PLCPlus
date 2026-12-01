---
title: Vendor dialects
---

# Vendor dialects

| IEC 61131-3 (PLC+) | Allen-Bradley | Siemens |
|---|---|---|
| `-| |-`, `-|/|-` | XIC, XIO | normally open, normally closed |
| `-( )-`, `-(S)-`, `-(R)-` | OTE, OTL, OTU | assignment, S, R |
| `-|P|-` | ONS, OSR | P contact |
| TON: PT T#5s, Q, ET | TON: Preset 5000 ms, .DN, .TT, .ACC | TON: PT T#5S, Q, ET |
| TONR | RTO (+ RES) | TONR |
| CTU: Q, CV | CTU: .DN, .ACC (+ RES) | CTU |
| EQ NE GT GE LT LE | EQU NEQ GRT GEQ LES LEQ | CMP ==, <>, >, >=, <, <= |
| MOVE | MOV | MOVE |

| Addresses | Input | Output | Memory |
|---|---|---|---|
| Logix (tags) | Local:1:I.Data.0 | Local:2:O.Data.3 | any tag |
| SLC 500 / PLC-5 | I:1/0 | O:2/3 | B3:0/0, N7:0 |
| Siemens | I 0.0 (%I0.0) | Q 0.0 | M 0.0, MW 10, DB |
| IEC direct | %IX0.0 | %QX0.0 | %MX0.0 |

*Sources: IEC 61131-3:2013; Rockwell Automation 1756-RM003 (Logix instructions) and 1747-RM001 (SLC 500 instruction set); Siemens S7-1200 System Manual.*
