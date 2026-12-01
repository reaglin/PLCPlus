---
title: Analog signals and raw counts
---

# Analog signals and raw counts

- **4–20 mA**: the standard current signal (ISA-50.00.01). 4 mA is the bottom of the range, 20 mA the top, in a straight line.
- **The live zero**: the bottom of the range is 4 mA, not 0, so 0 mA means a broken loop.
- **NAMUR NE 43**: a working transmitter stays between about **3.8 and 20.5 mA**; **3.6 mA or less** (or 21 mA or more) signals a failure.
- **0–10 V**: common inside panels and for drive speed references; 0 V cannot be told from a broken wire.
- **Raw counts** depend on the module. PLC+: the current in thousandths of a mA, **4000 to 20000** (Allen-Bradley Compact I/O 1769-IF4, Engineering Units). Others: 0–32767; Siemens 0–27648 for the nominal range.

| Fraction of the range | Current | PLC+ raw count |
|---|---|---|
| 0 % | 4 mA | 4000 |
| 25 % | 8 mA | 8000 |
| 50 % | 12 mA | 12000 |
| 100 % | 20 mA | 20000 |
| broken wire | 0 mA | 0 in PLC+ (a real 1769-IF4 reads its under-range limit, 3200, and sets a status bit) |

**raw = 4000 + 16000 × fraction of the range.** Compare raw counts with raw counts: 5 bar on a 0–10 bar transmitter is 12000, not 5.

*Sources: ANSI/ISA-50.00.01, Compatibility of Analog Signals for Electronic Industrial Process Instruments; NAMUR NE 43, Standardization of the Signal Level for the Failure Information of Digital Transmitters; Rockwell Automation 1769-UM002, Compact I/O Analog Modules User Manual; Siemens S7-1200 System Manual (analog value representation).*
