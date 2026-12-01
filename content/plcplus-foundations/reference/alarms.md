---
title: Alarms with a deadband
---

# Alarms with a deadband

- An alarm with a **deadband** (hysteresis) comes on at one limit and goes off at another, so a value hovering near the limit does not make it chatter.
- **High alarm:** set at ≥ high limit, reset at < (high limit − deadband). **Low alarm:** set at ≤ low limit, reset at > (low limit + deadband).

| Rung | Does |
|---|---|
| GE Level 85.0 → (S) HighAlarm | on at 85 % |
| LT Level 80.0 → (R) HighAlarm | off below 80 % |
| Rising edge of HighAlarm → (R) Acked | a new alarm is unacknowledged |
| AckPB → (S) Acked | the operator acknowledges |
| HighAlarm AND NOT Acked → Horn | the horn sounds until acknowledged |

- **LIM** (Allen-Bradley): passes power while LOW ≤ TEST ≤ HIGH; with LOW > HIGH, while TEST is outside the gap.
- An alarm should need an action; alarms that need none teach operators to ignore them.

*Sources: ANSI/ISA-18.2, Management of Alarm Systems for the Process Industries (alarm states, acknowledgement, deadband); Rockwell Automation 1756-RM003 (LIM).*
