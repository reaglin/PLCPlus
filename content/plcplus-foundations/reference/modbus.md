---
title: Modbus registers
---

# Modbus registers

| Table | Access | Read / write function codes | Traditional number |
|---|---|---|---|
| coils | read and write, BOOL | 01 / 05, 15 | 00001… |
| discrete inputs | read only, BOOL | 02 | 10001… |
| input registers | read only, 16-bit | 04 | 30001… |
| holding registers | read and write, 16-bit | 03 / 06, 16 | 40001… |

- The message counts from **0**: 40001 is holding register 0; 40011 is 10.
- A REAL or a DINT takes **two** registers; which comes first (word order) differs between devices: check the manual.

*Source: Modbus Organization, Modbus Application Protocol Specification V1.1b3.*
