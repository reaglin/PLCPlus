# External Resources — PLC+ — foundations

> **Generated for PlusBook Resources Tab (`W.19`)** from `docs/resources.json` by `verify_resources.py --render-md`.
> **Book ID:** `plcplus-foundations` · **Education Level:** `College` · **Last Verified:** `2026-12-15` · **Total Resources:** 30

## Summary by Category

| Category | Count |
|---|---:|
| Websites (`website`) | 6 |
| Open Textbooks & OER (`oer`) | 14 |
| Equipment & Lab Apparatus (`equipment`) | 2 |
| Standards, Datasheets & Official Manuals (`standard`) | 8 |
| **Total** | **30** |

## Module Coverage

| Module | ID | Title | Resources | Categories |
|---|---|---|---:|---|
| M1 | `plc.m1` | Electrical foundations | 5 | website, oer |
| M2 | `plc.m2` | Logic and number systems | 5 | website, oer, standard |
| M3 | `plc.m3` | Relay control | 5 | website, oer |
| M4 | `plc.m4` | PLC fundamentals | 5 | oer |
| M5 | `plc.m5` | Basic ladder programming | 7 | website, oer, standard |
| M6 | `plc.m6` | Timers and counters | 4 | oer, standard |
| M7 | `plc.m7` | Data and math | 5 | oer, standard |
| M8 | `plc.m8` | Sequencing and state machines | 6 | oer, standard |
| M9 | `plc.m9` | Analog and process control | 6 | website, oer, equipment, standard |
| M10 | `plc.m10` | Structured Text and function blocks | 7 | oer, standard |
| M11 | `plc.m11` | Troubleshooting | 8 | website, oer, standard |
| M12 | `plc.m12` | Industrial systems | 6 | oer, equipment |

## Whole-Book Essentials

### Websites

- **[PLC language overview](https://control.com/technical-articles/an-overview-of-software-languages-for-programmable-logic-controllers-plcs/)** (`plc-plc-language-overview`)
  - *Publisher: Control.com · Cost: Free*
  - Compare representations of the same control decision before choosing ladder, a block diagram or text.

### Open Textbooks & OER

- **[Electronics textbook](https://www.allaboutcircuits.com/textbook)** (`plc-electronics-textbook`)
  - *Publisher: All About Circuits · Cost: Free*
  - Use the DC and digital volumes to translate a schematic into current paths before writing PLC logic.
- **[Programmable logic controller fundamentals](https://control.com/textbook/programmable-logic-controllers/plc/)** (`plc-programmable-logic-controller-fundamentals`)
  - *Publisher: Control.com · Cost: Free*
  - Compare the textbook drawings with the trainer and identify where field wiring ends and the program begins.

### Standards, Datasheets & Official Manuals

- **[IEC 61131-3 programming languages](https://www.plcopen.org/application/files/6017/5135/9016/info_iec61131-3ed4.0b.pdf)** (`plc-iec-61131-3-programming-languages`)
  - *Publisher: PLCopen · Cost: Free*
  - Use the language overview to distinguish standard concepts from the editor conventions of a particular PLC.
- **[Hazardous energy control programs](https://www.osha.gov/control-hazardous-energy/program)** (`plc-hazardous-energy-control-programs`)
  - *Publisher: OSHA · Cost: Free*
  - Review the purpose of an energy control program before a supervised lab. Follow the instructor and local procedures.

## Resources by Module

### Module 1: Electrical foundations (`plc.m1`)

#### Websites

- **[Electromechanical relay logic worksheet](https://www.allaboutcircuits.com/worksheets/electromechanical-relay-logic/)** (`plc-electromechanical-relay-logic-worksheet`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.relays`, `plc.m3.check`*
  - Predict contact states on paper before checking the diagram. Compare the result with the equivalent logic in the simulator.
- **[Alternating and direct current](https://www.allaboutcircuits.com/textbook/alternating-current/chpt-1/what-is-alternating-current-ac/)** (`college-plc-m1-ac-dc`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m1.ac-dc`, `plc.m1.check`*
  - Compare the polarity of each waveform over time before identifying the supplies shown in the control diagram.

#### Open Textbooks & OER

- **[DC circuit connections](https://www.allaboutcircuits.com/textbook/direct-current/chpt-2/circuit-wiring/)** (`plc-dc-circuit-connections`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m1.vir`, `plc.m1.series-parallel`, `plc.m1.check`*
  - Trace the connections on a circuit diagram before calculating the voltage across each load.
- **[Ohm’s law and electrical safety](https://www.allaboutcircuits.com/textbook/direct-current/chpt-3/ohms-law-again/)** (`plc-ohm-s-law-and-electrical-safety`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m1.vir`, `plc.m1.safety`, `plc.m1.check`*
  - Use the resistance examples to explain why the current depends on the full path.
- **[Motor control circuits](https://www.allaboutcircuits.com/textbook/digital/chpt-6/motor-control-circuits/)** (`plc-motor-control-circuits`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.seal-in`, `plc.m5.seal-in`, `plc.m3.check`, `plc.m5.check`*
  - Trace the holding path after Start is released and predict the effect of opening the stop circuit.

### Module 2: Logic and number systems (`plc.m2`)

#### Websites

- **[Electromechanical relay logic worksheet](https://www.allaboutcircuits.com/worksheets/electromechanical-relay-logic/)** (`plc-electromechanical-relay-logic-worksheet`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.relays`, `plc.m3.check`*
  - Predict contact states on paper before checking the diagram. Compare the result with the equivalent logic in the simulator.
- **[Binary-coded decimal](https://www.allaboutcircuits.com/technical-articles/fundamentals-of-binary-coded-decimal-bcd/)** (`college-plc-m2-bcd`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m2.bcd`, `plc.m2.check`*
  - Translate one decimal digit at a time, then compare the resulting bit pattern with straight binary.

#### Open Textbooks & OER

- **[Digital signals and gates](https://www.allaboutcircuits.com/textbook/digital/chpt-3/digital-signals-gates/)** (`plc-digital-signals-and-gates`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m2.and-or-not`, `plc.m2.truth-tables`, `plc.m5.contacts-coils`, `plc.m2.check`, `plc.m5.check`*
  - Build a truth table from the inputs and compare the gate output to series and parallel contacts.
- **[Octal and hexadecimal numeration](https://www.allaboutcircuits.com/textbook/digital/chpt-1/octal-and-hexadecimal-numeration/)** (`plc-octal-and-hexadecimal-numeration`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m2.binary-hex`, `plc.m2.check`*
  - Group the bits in a register into fours and check the hexadecimal value without a calculator.

#### Standards, Datasheets & Official Manuals

- **[Operators and expressions](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_struct_reference_operators.html)** (`plc-operators-and-expressions`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m7.compare`, `plc.m7.math`, `plc.m7.check`*
  - Check which operators return a Boolean and which calculate a number before translating a rung to text.

### Module 3: Relay control (`plc.m3`)

#### Websites

- **[Electromechanical relay logic worksheet](https://www.allaboutcircuits.com/worksheets/electromechanical-relay-logic/)** (`plc-electromechanical-relay-logic-worksheet`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.relays`, `plc.m3.check`*
  - Predict contact states on paper before checking the diagram. Compare the result with the equivalent logic in the simulator.

#### Open Textbooks & OER

- **[Motor control circuits](https://www.allaboutcircuits.com/textbook/digital/chpt-6/motor-control-circuits/)** (`plc-motor-control-circuits`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.seal-in`, `plc.m5.seal-in`, `plc.m3.check`, `plc.m5.check`*
  - Trace the holding path after Start is released and predict the effect of opening the stop circuit.
- **[Digital signals and gates](https://www.allaboutcircuits.com/textbook/digital/chpt-3/digital-signals-gates/)** (`plc-digital-signals-and-gates`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m2.and-or-not`, `plc.m2.truth-tables`, `plc.m5.contacts-coils`, `plc.m2.check`, `plc.m5.check`*
  - Build a truth table from the inputs and compare the gate output to series and parallel contacts.
- **[Programmable logic controllers](https://www.allaboutcircuits.com/textbook/digital/chpt-6/programmable-logic-controllers-plc/)** (`plc-programmable-logic-controllers`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.ladder-diagrams`, `plc.m4.scan-cycle`, `plc.m3.check`, `plc.m4.check`*
  - Contrast an actual relay with a memory bit to explain the meaning of a contact in a program.
- **[PLC logic programming](https://control.com/textbook/programmable-logic-controllers/logic-programming/)** (`plc-plc-logic-programming`)
  - *Publisher: Control.com · Cost: Free*
  - Trace contacts and outputs across successive scans and compare the sequence with your program.

### Module 4: PLC fundamentals (`plc.m4`)

#### Open Textbooks & OER

- **[Programmable logic controllers](https://www.allaboutcircuits.com/textbook/digital/chpt-6/programmable-logic-controllers-plc/)** (`plc-programmable-logic-controllers`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.ladder-diagrams`, `plc.m4.scan-cycle`, `plc.m3.check`, `plc.m4.check`*
  - Contrast an actual relay with a memory bit to explain the meaning of a contact in a program.
- **[Input and output capabilities](https://control.com/textbook/programmable-logic-controllers/inputoutput-io-capabilities/)** (`plc-input-and-output-capabilities`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m4.io-modules`, `plc.m4.sensors`, `plc.m9.analog-signals`, `plc.m11.input-faults`, `plc.m11.output-faults`, `plc.m4.check`, `plc.m9.check`, `plc.m11.check`*
  - Separate the signal measured at the field device from the value available to the controller.
- **[Memory maps and addressing](https://control.com/textbook/programmable-logic-controllers/memory-maps-and-i-o-addressing/)** (`plc-memory-maps-and-addressing`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m4.tags`, `plc.m7.move-types`, `plc.m7.arrays`, `plc.m4.check`, `plc.m7.check`*
  - Follow a signal from an input address to a data value and check the intended tag before tracing the logic.
- **[PLC logic programming](https://control.com/textbook/programmable-logic-controllers/logic-programming/)** (`plc-plc-logic-programming`)
  - *Publisher: Control.com · Cost: Free*
  - Trace contacts and outputs across successive scans and compare the sequence with your program.
- **[Common diagnostic mistakes](https://control.com/textbook/problem-solving-and-diagnostic-strategies/common-diagnostic-mistakes/)** (`plc-common-diagnostic-mistakes`)
  - *Publisher: Control.com · Cost: Free*
  - Use the examples to distinguish an observation from a suspected cause before revising the simulated program.

### Module 5: Basic ladder programming (`plc.m5`)

#### Websites

- **[Electromechanical relay logic worksheet](https://www.allaboutcircuits.com/worksheets/electromechanical-relay-logic/)** (`plc-electromechanical-relay-logic-worksheet`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.relays`, `plc.m3.check`*
  - Predict contact states on paper before checking the diagram. Compare the result with the equivalent logic in the simulator.

#### Open Textbooks & OER

- **[Motor control circuits](https://www.allaboutcircuits.com/textbook/digital/chpt-6/motor-control-circuits/)** (`plc-motor-control-circuits`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.seal-in`, `plc.m5.seal-in`, `plc.m3.check`, `plc.m5.check`*
  - Trace the holding path after Start is released and predict the effect of opening the stop circuit.
- **[Digital signals and gates](https://www.allaboutcircuits.com/textbook/digital/chpt-3/digital-signals-gates/)** (`plc-digital-signals-and-gates`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m2.and-or-not`, `plc.m2.truth-tables`, `plc.m5.contacts-coils`, `plc.m2.check`, `plc.m5.check`*
  - Build a truth table from the inputs and compare the gate output to series and parallel contacts.
- **[Programmable logic controllers](https://www.allaboutcircuits.com/textbook/digital/chpt-6/programmable-logic-controllers-plc/)** (`plc-programmable-logic-controllers`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.ladder-diagrams`, `plc.m4.scan-cycle`, `plc.m3.check`, `plc.m4.check`*
  - Contrast an actual relay with a memory bit to explain the meaning of a contact in a program.
- **[PLC logic programming](https://control.com/textbook/programmable-logic-controllers/logic-programming/)** (`plc-plc-logic-programming`)
  - *Publisher: Control.com · Cost: Free*
  - Trace contacts and outputs across successive scans and compare the sequence with your program.

#### Standards, Datasheets & Official Manuals

- **[Operators and expressions](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_struct_reference_operators.html)** (`plc-operators-and-expressions`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m7.compare`, `plc.m7.math`, `plc.m7.check`*
  - Check which operators return a Boolean and which calculate a number before translating a rung to text.
- **[Standard function blocks](https://content.helpme-codesys.com/en/libs/Standard/Current/index.html)** (`plc-standard-function-blocks`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m5.edges`, `plc.m5.set-reset`, `plc.m6.ton`, `plc.m6.tof-tp`, `plc.m6.counters`, `plc.m10.timers-st`, `plc.m10.function-blocks`, `plc.m5.check`, `plc.m6.check`, `plc.m10.check`*
  - Compare timer, counter and edge detector inputs and outputs. Predict what an instance remembers on the next call.

### Module 6: Timers and counters (`plc.m6`)

#### Open Textbooks & OER

- **[PLC logic programming](https://control.com/textbook/programmable-logic-controllers/logic-programming/)** (`plc-plc-logic-programming`)
  - *Publisher: Control.com · Cost: Free*
  - Trace contacts and outputs across successive scans and compare the sequence with your program.

#### Standards, Datasheets & Official Manuals

- **[Standard function blocks](https://content.helpme-codesys.com/en/libs/Standard/Current/index.html)** (`plc-standard-function-blocks`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m5.edges`, `plc.m5.set-reset`, `plc.m6.ton`, `plc.m6.tof-tp`, `plc.m6.counters`, `plc.m10.timers-st`, `plc.m10.function-blocks`, `plc.m5.check`, `plc.m6.check`, `plc.m10.check`*
  - Compare timer, counter and edge detector inputs and outputs. Predict what an instance remembers on the next call.
- **[Programming in Structured Text](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_programming_in_st.html)** (`plc-programming-in-structured-text`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m10.st-basics`, `plc.m10.if-case`, `plc.m10.check`*
  - Rewrite a decision or timer call in text and check its syntax before comparing execution order.
- **[Structured Text expressions](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_st_expressions.html)** (`plc-structured-text-expressions`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m7.math`, `plc.m7.check`*
  - Check evaluation order in a transition condition or timer preset that combines several operators.

### Module 7: Data and math (`plc.m7`)

#### Open Textbooks & OER

- **[Octal and hexadecimal numeration](https://www.allaboutcircuits.com/textbook/digital/chpt-1/octal-and-hexadecimal-numeration/)** (`plc-octal-and-hexadecimal-numeration`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m2.binary-hex`, `plc.m2.check`*
  - Group the bits in a register into fours and check the hexadecimal value without a calculator.
- **[Memory maps and addressing](https://control.com/textbook/programmable-logic-controllers/memory-maps-and-i-o-addressing/)** (`plc-memory-maps-and-addressing`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m4.tags`, `plc.m7.move-types`, `plc.m7.arrays`, `plc.m4.check`, `plc.m7.check`*
  - Follow a signal from an input address to a data value and check the intended tag before tracing the logic.

#### Standards, Datasheets & Official Manuals

- **[Operators and expressions](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_struct_reference_operators.html)** (`plc-operators-and-expressions`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m7.compare`, `plc.m7.math`, `plc.m7.check`*
  - Check which operators return a Boolean and which calculate a number before translating a rung to text.
- **[Programming in Structured Text](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_programming_in_st.html)** (`plc-programming-in-structured-text`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m10.st-basics`, `plc.m10.if-case`, `plc.m10.check`*
  - Rewrite a decision or timer call in text and check its syntax before comparing execution order.
- **[Structured Text expressions](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_st_expressions.html)** (`plc-structured-text-expressions`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m7.math`, `plc.m7.check`*
  - Check evaluation order in a transition condition or timer preset that combines several operators.

### Module 8: Sequencing and state machines (`plc.m8`)

#### Open Textbooks & OER

- **[PLC logic programming](https://control.com/textbook/programmable-logic-controllers/logic-programming/)** (`plc-plc-logic-programming`)
  - *Publisher: Control.com · Cost: Free*
  - Trace contacts and outputs across successive scans and compare the sequence with your program.
- **[Sequential function chart programming](https://control.com/textbook/programmable-logic-controllers/sequential-function-chart-sfc-programming/)** (`plc-sequential-function-chart-programming`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m8.state-machines`, `plc.m8.sfc`, `plc.m8.check`*
  - Map a sequence to steps, transitions and actions, then identify what permits the next step.

#### Standards, Datasheets & Official Manuals

- **[Standard function blocks](https://content.helpme-codesys.com/en/libs/Standard/Current/index.html)** (`plc-standard-function-blocks`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m5.edges`, `plc.m5.set-reset`, `plc.m6.ton`, `plc.m6.tof-tp`, `plc.m6.counters`, `plc.m10.timers-st`, `plc.m10.function-blocks`, `plc.m5.check`, `plc.m6.check`, `plc.m10.check`*
  - Compare timer, counter and edge detector inputs and outputs. Predict what an instance remembers on the next call.
- **[Programming in Structured Text](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_programming_in_st.html)** (`plc-programming-in-structured-text`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m10.st-basics`, `plc.m10.if-case`, `plc.m10.check`*
  - Rewrite a decision or timer call in text and check its syntax before comparing execution order.
- **[Structured Text expressions](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_st_expressions.html)** (`plc-structured-text-expressions`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m7.math`, `plc.m7.check`*
  - Check evaluation order in a transition condition or timer preset that combines several operators.
- **[SFC processing order](https://content.helpme-codesys.com/en/CODESYS%20SFC/_cds_sfc_sequence_of_processing.html)** (`plc-sfc-processing-order`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m8.sfc`, `plc.m8.sequencers`, `plc.m8.check`*
  - Compare transition evaluation with actions to explain when a step first changes the output.

### Module 9: Analog and process control (`plc.m9`)

#### Websites

- **[PID controller design](https://ctms.engin.umich.edu/CTMS/index.php?example=Introduction&section=ControlPID)** (`plc-pid-controller-design`)
  - *Publisher: University of Michigan · Cost: Free · Items: `plc.m9.pid`, `plc.m9.tuning`, `plc.m9.check`*
  - Compare response plots and explain changes in rise time, overshoot and steady-state error.
  - *Verification note:* Automated link check blocked or timed out. Confirmed the publisher and title separately via web search on 2026-12-15.
- **[On/off control and hysteresis](https://control.com/textbook/flow-measurements-and-reynolds-numbers/onoff-control/)** (`college-plc-m9-alarms`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m9.alarms`, `plc.m9.on-off-control`, `plc.m9.check`*
  - Compare the turn-on and turn-off thresholds. Explain why a deadband prevents chatter near a setpoint.

#### Open Textbooks & OER

- **[Input and output capabilities](https://control.com/textbook/programmable-logic-controllers/inputoutput-io-capabilities/)** (`plc-input-and-output-capabilities`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m4.io-modules`, `plc.m4.sensors`, `plc.m9.analog-signals`, `plc.m11.input-faults`, `plc.m11.output-faults`, `plc.m4.check`, `plc.m9.check`, `plc.m11.check`*
  - Separate the signal measured at the field device from the value available to the controller.
- **[Analog current signals](https://control.com/textbook/process-safety-and-instrumentation/4-to-20-ma-analog-current-signals/)** (`plc-analog-current-signals`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m9.analog-signals`, `plc.m9.scaling`, `plc.m9.check`*
  - Relate the endpoints of a current loop to engineering units and distinguish a live zero from loss of signal.

#### Equipment & Lab Apparatus

- **[Current loop calibrator](https://media.fluke.com/2a8d38e9-5fe6-4ace-8cc7-b10800c234a2_original%20file.pdf)** (`plc-current-loop-calibrator`)
  - *Type: Current loop calibrator · Cost: Paid · Items: `plc.m9.scaling`, `plc.m9.check`*
  - Identify the current range of the lab instrument before interpreting a simulated transmitter reading.

#### Standards, Datasheets & Official Manuals

- **[PID function block](https://content.helpme-codesys.com/en/libs/Util/Current/Controller/PID.html)** (`plc-pid-function-block`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m9.pid`, `plc.m10.function-blocks`, `plc.m9.check`, `plc.m10.check`*
  - Identify setpoint, measured value and controller output before interpreting a feedback trace.

### Module 10: Structured Text and function blocks (`plc.m10`)

#### Open Textbooks & OER

- **[PLC logic programming](https://control.com/textbook/programmable-logic-controllers/logic-programming/)** (`plc-plc-logic-programming`)
  - *Publisher: Control.com · Cost: Free*
  - Trace contacts and outputs across successive scans and compare the sequence with your program.

#### Standards, Datasheets & Official Manuals

- **[Operators and expressions](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_struct_reference_operators.html)** (`plc-operators-and-expressions`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m7.compare`, `plc.m7.math`, `plc.m7.check`*
  - Check which operators return a Boolean and which calculate a number before translating a rung to text.
- **[Standard function blocks](https://content.helpme-codesys.com/en/libs/Standard/Current/index.html)** (`plc-standard-function-blocks`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m5.edges`, `plc.m5.set-reset`, `plc.m6.ton`, `plc.m6.tof-tp`, `plc.m6.counters`, `plc.m10.timers-st`, `plc.m10.function-blocks`, `plc.m5.check`, `plc.m6.check`, `plc.m10.check`*
  - Compare timer, counter and edge detector inputs and outputs. Predict what an instance remembers on the next call.
- **[Programming in Structured Text](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_programming_in_st.html)** (`plc-programming-in-structured-text`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m10.st-basics`, `plc.m10.if-case`, `plc.m10.check`*
  - Rewrite a decision or timer call in text and check its syntax before comparing execution order.
- **[Structured Text expressions](https://content.helpme-codesys.com/en/CODESYS%20Development%20System/_cds_st_expressions.html)** (`plc-structured-text-expressions`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m7.math`, `plc.m7.check`*
  - Check evaluation order in a transition condition or timer preset that combines several operators.
- **[SFC processing order](https://content.helpme-codesys.com/en/CODESYS%20SFC/_cds_sfc_sequence_of_processing.html)** (`plc-sfc-processing-order`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m8.sfc`, `plc.m8.sequencers`, `plc.m8.check`*
  - Compare transition evaluation with actions to explain when a step first changes the output.
- **[PID function block](https://content.helpme-codesys.com/en/libs/Util/Current/Controller/PID.html)** (`plc-pid-function-block`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m9.pid`, `plc.m10.function-blocks`, `plc.m9.check`, `plc.m10.check`*
  - Identify setpoint, measured value and controller output before interpreting a feedback trace.

### Module 11: Troubleshooting (`plc.m11`)

#### Websites

- **[Electromechanical relay logic worksheet](https://www.allaboutcircuits.com/worksheets/electromechanical-relay-logic/)** (`plc-electromechanical-relay-logic-worksheet`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.relays`, `plc.m3.check`*
  - Predict contact states on paper before checking the diagram. Compare the result with the equivalent logic in the simulator.

#### Open Textbooks & OER

- **[Motor control circuits](https://www.allaboutcircuits.com/textbook/digital/chpt-6/motor-control-circuits/)** (`plc-motor-control-circuits`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.seal-in`, `plc.m5.seal-in`, `plc.m3.check`, `plc.m5.check`*
  - Trace the holding path after Start is released and predict the effect of opening the stop circuit.
- **[Programmable logic controllers](https://www.allaboutcircuits.com/textbook/digital/chpt-6/programmable-logic-controllers-plc/)** (`plc-programmable-logic-controllers`)
  - *Publisher: All About Circuits · Cost: Free · Items: `plc.m3.ladder-diagrams`, `plc.m4.scan-cycle`, `plc.m3.check`, `plc.m4.check`*
  - Contrast an actual relay with a memory bit to explain the meaning of a contact in a program.
- **[Input and output capabilities](https://control.com/textbook/programmable-logic-controllers/inputoutput-io-capabilities/)** (`plc-input-and-output-capabilities`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m4.io-modules`, `plc.m4.sensors`, `plc.m9.analog-signals`, `plc.m11.input-faults`, `plc.m11.output-faults`, `plc.m4.check`, `plc.m9.check`, `plc.m11.check`*
  - Separate the signal measured at the field device from the value available to the controller.
- **[Memory maps and addressing](https://control.com/textbook/programmable-logic-controllers/memory-maps-and-i-o-addressing/)** (`plc-memory-maps-and-addressing`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m4.tags`, `plc.m7.move-types`, `plc.m7.arrays`, `plc.m4.check`, `plc.m7.check`*
  - Follow a signal from an input address to a data value and check the intended tag before tracing the logic.
- **[Analog current signals](https://control.com/textbook/process-safety-and-instrumentation/4-to-20-ma-analog-current-signals/)** (`plc-analog-current-signals`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m9.analog-signals`, `plc.m9.scaling`, `plc.m9.check`*
  - Relate the endpoints of a current loop to engineering units and distinguish a live zero from loss of signal.
- **[Common diagnostic mistakes](https://control.com/textbook/problem-solving-and-diagnostic-strategies/common-diagnostic-mistakes/)** (`plc-common-diagnostic-mistakes`)
  - *Publisher: Control.com · Cost: Free*
  - Use the examples to distinguish an observation from a suspected cause before revising the simulated program.

#### Standards, Datasheets & Official Manuals

- **[Standard function blocks](https://content.helpme-codesys.com/en/libs/Standard/Current/index.html)** (`plc-standard-function-blocks`)
  - *Publisher: CODESYS · Cost: Free · Items: `plc.m5.edges`, `plc.m5.set-reset`, `plc.m6.ton`, `plc.m6.tof-tp`, `plc.m6.counters`, `plc.m10.timers-st`, `plc.m10.function-blocks`, `plc.m5.check`, `plc.m6.check`, `plc.m10.check`*
  - Compare timer, counter and edge detector inputs and outputs. Predict what an instance remembers on the next call.

### Module 12: Industrial systems (`plc.m12`)

#### Open Textbooks & OER

- **[Input and output capabilities](https://control.com/textbook/programmable-logic-controllers/inputoutput-io-capabilities/)** (`plc-input-and-output-capabilities`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m4.io-modules`, `plc.m4.sensors`, `plc.m9.analog-signals`, `plc.m11.input-faults`, `plc.m11.output-faults`, `plc.m4.check`, `plc.m9.check`, `plc.m11.check`*
  - Separate the signal measured at the field device from the value available to the controller.
- **[Memory maps and addressing](https://control.com/textbook/programmable-logic-controllers/memory-maps-and-i-o-addressing/)** (`plc-memory-maps-and-addressing`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m4.tags`, `plc.m7.move-types`, `plc.m7.arrays`, `plc.m4.check`, `plc.m7.check`*
  - Follow a signal from an input address to a data value and check the intended tag before tracing the logic.
- **[Sequential function chart programming](https://control.com/textbook/programmable-logic-controllers/sequential-function-chart-sfc-programming/)** (`plc-sequential-function-chart-programming`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m8.state-machines`, `plc.m8.sfc`, `plc.m8.check`*
  - Map a sequence to steps, transitions and actions, then identify what permits the next step.
- **[Analog current signals](https://control.com/textbook/process-safety-and-instrumentation/4-to-20-ma-analog-current-signals/)** (`plc-analog-current-signals`)
  - *Publisher: Control.com · Cost: Free · Items: `plc.m9.analog-signals`, `plc.m9.scaling`, `plc.m9.check`*
  - Relate the endpoints of a current loop to engineering units and distinguish a live zero from loss of signal.
- **[Common diagnostic mistakes](https://control.com/textbook/problem-solving-and-diagnostic-strategies/common-diagnostic-mistakes/)** (`plc-common-diagnostic-mistakes`)
  - *Publisher: Control.com · Cost: Free*
  - Use the examples to distinguish an observation from a suspected cause before revising the simulated program.

#### Equipment & Lab Apparatus

- **[Variable-frequency drive and motor trainer](https://literature.rockwellautomation.com/idc/groups/literature/documents/td/520-td001_-en-e.pdf)** (`plc-variable-frequency-drive-and-motor-trainer`)
  - *Type: Variable-frequency drive and motor trainer · Cost: Paid · Items: `plc.m12.vfd`, `plc.m12.check`*
  - Compare the nameplate and input specifications of the supervised trainer with this PowerFlex 520 series example.
  - *Verification note:* Automated link check blocked or timed out. Confirmed the publisher and title separately via web search on 2026-12-15.
