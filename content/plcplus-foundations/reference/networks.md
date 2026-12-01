---
title: Industrial networks
---

# Industrial networks

| Network | Medium | Organization |
|---|---|---|
| EtherNet/IP (CIP) | Ethernet | ODVA |
| PROFINET | Ethernet | PROFIBUS & PROFINET International |
| Modbus TCP / RTU | Ethernet / RS-485 | Modbus Organization |
| DeviceNet | CAN | ODVA |

- **IP address and subnet mask:** with 255.255.255.0 the first three numbers must match to talk directly. Every address unique.
- **RPI** (EtherNet/IP): how often a connection's I/O data is exchanged. Implicit = I/O data; explicit = one-off messages.
- **Heartbeat:** a toggling bit; watch for changes (rising **or** falling edge restarting a TON). No change for longer than the TON's preset = link lost: stop safely, no automatic restart.

*Sources: ODVA, The EtherNet/IP Specification (overview publications); Modbus Organization, Modbus Application Protocol Specification V1.1b3.*
