---
id: plc.m12.safety
title: Machine safety systems
minutes: 60
objectives: [plc.m12.o2]
builds-on: plc.m12.networks
example: u12.estop-reset
exercise: u12.guard-monitor
reference: [machine-safety, lockout-tagout]
---

# Machine safety systems

**An ordinary PLC program is not a safety system.** A PLC can fail with an output stuck on; a program can have a bug; someone can change it. So the functions that protect people (the emergency stop, guard doors, light curtains) are built with **safety-rated** parts: **safety relays**, or a **safety PLC** such as Allen-Bradley's GuardLogix or a Siemens F-CPU, designed, tested and certified for the job. The ordinary PLC is told what the safety system did, and runs the rest of the machine around it.

This item explains what those safety systems do, so you can work beside them, wire to them and read their status. The exercise writes the monitoring a safety relay does, **in an ordinary PLC, to learn it**: on a real machine that logic belongs in the safety relay or safety PLC.

## Emergency stops

An **emergency stop** is a red mushroom button on a yellow background. Pressed, it **latches** (stays pressed) until it is twisted or pulled out. Its contacts are **normally closed**, so a broken wire stops the machine instead of hiding a fault, exactly the Stop-button rule of module 3. And they are **positive opening** (direct opening): the button forces the contacts apart mechanically, so even a welded contact is opened. In the US the rules for E-stops on industrial machines are in NFPA 79; internationally in IEC 60204-1 and ISO 13850.

**Releasing the E-stop must not restart the machine.** It only removes the reason for stopping; a person then presses **Reset** when it is safe, and then Start. That is a **manual reset**, and a safety relay's acts when the Reset button is **let go**, not while it is held, so a stuck or taped-down button cannot turn it into an automatic restart. On a rung that is a falling-edge contact, -|N|-.

## Stop categories

IEC 60204-1 sorts stops by how the power is removed:

| Category | How it stops |
|---|---|
| **0** | power removed from the motors at once (an uncontrolled stop: the machine coasts) |
| **1** | a controlled stop (the drive brakes the motor), then the power is removed |
| **2** | a controlled stop, with the power left on |

An emergency stop must be category 0 or 1.

## Two channels

A safety input usually has **two channels**: a guard switch with two contacts, wired to two inputs. Both open when the guard opens. The safety relay checks that they **agree**: if one opens and the other does not (a welded contact, a short in the cable), it **locks out**, and it will not reset until the fault is fixed and both channels have been seen to open. One channel failing then cannot hide a danger. The time the two may differ while a door is moving (the **discrepancy time**) is short, often well under a second.

[[see-example: 1]]

## How safe is safe enough

A **risk assessment** (ISO 12100) decides how much a safety function must be trusted. ISO 13849-1 grades it as a **performance level**, PL a (least) to PL e (most); IEC 62061 uses **SIL** 1 to 3. The higher the level, the more channels, the more checking, and the better the parts. That is the safety engineer's work; yours is to know these words, never bypass a safety device, and lock out and tag out before working inside a machine (module 1).

## How to do it

**First, the Example tab:** an extraction fan with an E-stop and a Reset button. (On a real machine the E-stop opens a safety relay that removes the motor's power; here the PLC program does it so you can see the logic.) Press Reset, start the fan, press the E-stop. Pull the E-stop out: the fan stays stopped and Ready stays off until Reset. Choose *A common mistake*: Ready follows the E-stop, so pulling it out makes the machine ready with no one deciding it is safe.

**Then the Exercise tab:** a saw behind a two-channel guard. Ready needs a Reset, acting when it is let go, with both channels shut; either channel opening stops the saw; channels that disagree for more than 0.5 s latch a Guard fault, which Reset clears only with both channels seen open. One test shorts channel B; tick **Short channel B** under the guard to try it yourself. Press **Check my program**.

[[example: Two channels that must agree]]

ChannelA and ChannelB are normally closed: TRUE until you press them (press means the contact has opened). Press both together: they agree, no fault. Press only one and hold it: after 0.5 s, Fault, and it stays (latched). To clear it, press both (both open) and press and let go of **Reset**.

[[try-ladder: programs/learn/m12-two-channel-try.json]]
