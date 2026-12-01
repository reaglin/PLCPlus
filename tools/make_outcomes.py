"""Writes docs/OUTCOMES.md and content/plcplus-foundations/outcome-map.json (plan W.13, Ron 2026-11-30; the readiness round D9,
2026-12-01): every module's outcomes with their stable IDs, the items that teach each one and the questions that give evidence
for it (the grant's outcomes, plan 9.6, written as we go), and how they meet Florida's PLC course guides on the Florida Course
Repository -- the four with the most offerings: ETS1542C (9 colleges), ETS2542C (6), ETS1542 (5) and ETS2544C, the second
course (3). The guides' wording (v1.0, read 2026-12-01) is saved in docs/sources/guides/; the mapping to the book's outcomes is
written by hand below and checked against the content, so a renamed or removed outcome stops the script.

    python tools/make_outcomes.py

Run it after changing a module's outcomes, its items' objectives or its questions, or the mapping below. stdlib only.
"""
import json
import os
import re
import sys

REPO = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')
CONTENT = os.path.join(REPO, 'content', 'plcplus-foundations')


def front(path):
    text = open(path, encoding='utf-8').read().replace('\r\n', '\n')
    m = re.match(r'---\n(.*?)\n---\n', text, re.S)
    meta, outcomes, key = {}, [], None
    for line in (m.group(1) if m else '').splitlines():
        if re.match(r'^\s+- ', line) and key == 'outcomes':
            oid, words = line.strip()[2:].split(':', 1)
            outcomes.append((oid.strip(), words.strip()))
            continue
        if re.match(r'^\s+- ', line):
            continue
        k, _, v = line.partition(':')
        key = k.strip()
        v = v.strip()
        meta[key] = [x.strip() for x in v[1:-1].split(',') if x.strip()] if v.startswith('[') else v
    meta['outcomes'] = outcomes
    return meta


# ---------- the content ----------

manifest = json.load(open(os.path.join(CONTENT, 'manifest.json'), encoding='utf-8'))
modules = []          # (meta, items, check questions by outcome, practice questions by outcome)
outcome_text = {}
for folder in manifest['modules']:
    mdir = os.path.join(CONTENT, folder)
    mod = front(os.path.join(mdir, 'module.md'))
    items = [front(os.path.join(mdir, f)) for f in sorted(os.listdir(mdir)) if f.endswith('.md') and f != 'module.md']
    check_q, practice_q = {}, {}
    for it in items:
        if it.get('quiz'):
            quiz = json.load(open(os.path.join(CONTENT, it['quiz']), encoding='utf-8'))
            bucket = practice_q if quiz.get('practice') else check_q
            for q in quiz['questions']:
                if q.get('objective'):
                    bucket[q['objective']] = bucket.get(q['objective'], 0) + 1
    modules.append((mod, items, check_q, practice_q))
    for oid, words in mod['outcomes']:
        outcome_text[oid] = words

# ---------- the guides (https://floridacourserepo.com/courses/<course>/guide, v1.0, read 2026-12-01) ----------
# Each guide outcome: (the guide's words, a short label for the module pages, the book outcomes that meet it). An empty list is
# a gap: left to the course (PLAN: a PlusBook accompanies a real course; gaps are listed for the instructor, never closed here).

GUIDES = [
    ('ETS1542C', 'Introduction to Programmable Logic Controllers', 'lecture and lab, 3 credits, 60 contact hours; offered at 9 colleges', [
        ('Explain the fundamental theory and operation of a PLC, including CPU operation, memory organization, and the scan cycle.',
         'PLC theory, memory and the scan cycle', ['plc.m4.o1', 'plc.m4.o4', 'plc.m4.o5']),
        ('Identify and describe PLC hardware components, including power supplies, processors, I/O modules, and communication ports.',
         'PLC hardware components', ['plc.m4.o1', 'plc.m4.o2']),
        ('Interpret and construct ladder logic diagrams using basic instructions such as XIC, XIO and OTE.',
         'Ladder logic with XIC, XIO and OTE', ['plc.m2.o3', 'plc.m3.o2', 'plc.m5.o1', 'plc.m5.o2', 'plc.m5.o4']),
        ('Configure and connect discrete digital input and output devices to a PLC system.',
         'Discrete I/O devices', ['plc.m4.o2', 'plc.m4.o3']),
        ('Program and apply timer and counter instructions to solve industrial control problems.',
         'Timers and counters', ['plc.m6.o1', 'plc.m6.o2', 'plc.m6.o3', 'plc.m6.o4']),
        ('Use PLC programming software to enter, edit, download, and monitor ladder logic programs on a hardware or simulated PLC.',
         'Enter, edit and monitor programs (simulated PLC)', ['plc.m5.o1', 'plc.m11.o1']),
        ('Apply systematic troubleshooting techniques to diagnose and correct faults in PLC-based control systems.',
         'Systematic troubleshooting', ['plc.m11.o1', 'plc.m11.o2', 'plc.m11.o3']),
        ('Demonstrate safe work practices when wiring, operating, and maintaining PLC systems in a laboratory environment.',
         'Safe work practices', ['plc.m1.o4']),
    ], [
        ('Program and apply data manipulation instructions such as move, compare, and arithmetic operations.',
         'Move, compare and math', ['plc.m7.o1', 'plc.m7.o3', 'plc.m7.o4']),
        ('Configure and interpret analog input and output modules using standard 4–20 mA and 0–10 VDC signal ranges.',
         'Analog I/O (partly: 4–20 mA inputs; 0–10 V and analog outputs in the lab)', ['plc.m9.o1']),
        ('Demonstrate basic programming using alternative IEC 61131-3 languages such as ST or FBD.',
         'Structured Text or FBD', ['plc.m10.o1', 'plc.m10.o2']),
        ('Interface a PLC with an HMI for basic operator display and control.', 'An HMI (partly: the PLC side)', ['plc.m12.o1']),
        ('Configure basic industrial communication networks such as DeviceNet, EtherNet/IP, or Modbus.', 'Industrial networks (partly: described, configured in the lab)', ['plc.m12.o1']),
        ('Apply PLC programming techniques to control Variable Frequency Drives (VFDs) for motor speed regulation.', 'VFDs', ['plc.m12.o3']),
    ]),
    ('ETS1542', 'Introduction to Programmable Logic Controllers', 'lecture, 3 credits, 45 contact hours; offered at 5 colleges', [
        ('Explain what a PLC is, why it replaced relay panels, and how the scan cycle decides what the machine does.',
         'What a PLC is, relays and the scan cycle', ['plc.m3.o1', 'plc.m3.o2', 'plc.m4.o4']),
        ('Identify PLC hardware (power supply, processor, discrete I/O modules, communication ports) and read a wiring diagram for field devices.',
         'PLC hardware and wiring diagrams', ['plc.m4.o1', 'plc.m4.o2', 'plc.m4.o3']),
        ('Write, enter, download and monitor ladder logic using examine-if-closed, examine-if-open and output instructions, including seal-in and interlock rungs.',
         'Ladder logic, seal-in and interlocks', ['plc.m3.o3', 'plc.m3.o4', 'plc.m5.o1', 'plc.m5.o2', 'plc.m5.o3', 'plc.m5.o4']),
        ('Program timers and counters to solve timing and counting problems.',
         'Timers and counters', ['plc.m6.o1', 'plc.m6.o2', 'plc.m6.o3', 'plc.m6.o4']),
        ('Control a motor with a PLC (start/stop, forward/reverse) and sequence a series of events.',
         'Motor control and sequencing', ['plc.m5.o2', 'plc.m5.o3', 'plc.m8.o1']),
        ('Organise a PLC project: tags or addresses, program files and documentation.', 'Tags, addresses and documentation', ['plc.m4.o5', 'plc.m7.o2']),
        ('Set up Ethernet communication between a PLC, a programming computer and an HMI.', 'Ethernet to an HMI (partly: described, set up in the lab)', ['plc.m12.o1']),
        ('Troubleshoot a PLC system using status indicators, online monitoring and a meter, and work safely around energised equipment.',
         'Troubleshooting and working safely', ['plc.m1.o4', 'plc.m11.o1', 'plc.m11.o2']),
    ], [
        ('Use number systems (binary, hexadecimal, BCD) and Boolean logic in PLC addressing.',
         'Number systems and Boolean logic', ['plc.m2.o1', 'plc.m2.o2', 'plc.m2.o3', 'plc.m2.o4']),
        ('Use compare, move and math instructions.', 'Compare, move and math', ['plc.m7.o1', 'plc.m7.o3', 'plc.m7.o4']),
        ('Wire sinking and sourcing inputs and outputs.', 'Sinking and sourcing', ['plc.m4.o2']),
        ('Read or write simple programs in a second IEC 61131-3 language such as FBD or ST.', 'A second IEC language', ['plc.m10.o1', 'plc.m10.o2']),
    ]),
    ('ETS2542C', 'Programmable Logic Controllers', 'lecture and lab, 3 credits, 60 contact hours; offered at 6 colleges', [
        ('Identify and describe the major hardware components of a PLC system, including the CPU, power supply, I/O modules, and programming terminal.',
         'PLC hardware components', ['plc.m4.o1', 'plc.m4.o2']),
        ('Explain the PLC scan cycle and how a controller reads inputs, executes logic, and updates outputs in real time.',
         'The scan cycle', ['plc.m4.o4']),
        ('Develop and enter ladder logic programs using basic instructions including XIC, XIO and OTE coils.',
         'Ladder logic with XIC, XIO and OTE', ['plc.m3.o2', 'plc.m5.o1', 'plc.m5.o2', 'plc.m5.o4']),
        ('Program and apply timer and counter instructions to control sequences and timed operations.',
         'Timers and counters', ['plc.m6.o1', 'plc.m6.o2', 'plc.m6.o3', 'plc.m6.o4']),
        ('Connect and wire discrete input and output devices, including pushbuttons, limit switches, pilot lights, and relay coils, to a PLC I/O chassis.',
         'Wiring discrete I/O devices', ['plc.m3.o1', 'plc.m4.o2', 'plc.m4.o3']),
        ('Use programming software to create, upload, download, monitor, and edit PLC programs.',
         'Create, monitor and edit programs (simulated PLC)', ['plc.m5.o1', 'plc.m11.o1']),
        ('Interpret and troubleshoot ladder logic programs to diagnose faults in a PLC-controlled system.',
         'Troubleshooting ladder programs', ['plc.m11.o1', 'plc.m11.o2', 'plc.m11.o3']),
        ('Apply Boolean logic and number systems (binary, hexadecimal, BCD) relevant to PLC data addressing and bit manipulation.',
         'Boolean logic and number systems', ['plc.m2.o1', 'plc.m2.o2', 'plc.m2.o3', 'plc.m2.o4']),
    ], [
        ('Perform basic data manipulation instructions including move, compare, and math operations.',
         'Move, compare and math', ['plc.m7.o1', 'plc.m7.o2', 'plc.m7.o3', 'plc.m7.o4']),
        ('Configure and program a sequencer instruction for repetitive machine cycles.', 'Sequencers', ['plc.m8.o1', 'plc.m8.o3']),
        ('Interface a PLC with analog input/output modules and interpret 4–20 mA signal loops.', 'Analog I/O', ['plc.m9.o1']),
        ('Demonstrate basic PLC communications using a data highway or Ethernet network connection.', 'Communications', ['plc.m12.o1']),
        ('Integrate PLC control with electro-mechanical devices such as solenoid valves, proximity sensors, and photo sensors.',
         'Valves and sensors', ['plc.m4.o3', 'plc.m5.o4', 'plc.m5.o5']),
        ('Interpret process control system documentation including wiring diagrams and I/O lists.',
         'Wiring diagrams and I/O lists', ['plc.m3.o2', 'plc.m4.o5']),
    ]),
    ('ETS2544C', 'Programmable Logic Controllers II', 'lecture and lab, 2 credits, 60 contact hours; offered at 3 colleges', [
        ('Design and implement advanced ladder logic programs incorporating data manipulation, math, and comparison instructions.',
         'Data, math and compare in ladder', ['plc.m7.o1', 'plc.m7.o2', 'plc.m7.o3', 'plc.m7.o4']),
        ('Program and configure function block diagrams (FBD) and sequential function charts (SFC) in compliance with IEC 61131-3.',
         'FBD and SFC (partly: SFC read, function blocks in ST; no FBD editor)', ['plc.m8.o2', 'plc.m10.o2']),
        ('Configure and troubleshoot analog and discrete I/O modules, including scaling and signal conditioning.',
         'Analog and discrete I/O, scaling', ['plc.m4.o2', 'plc.m9.o1']),
        ('Design and configure HMI screens, including operator displays, alarm management, and data visualization.', 'HMI screens (partly: status and alarm logic; screens built in the lab)', ['plc.m9.o1', 'plc.m12.o1']),
        ('Integrate PLC systems with SCADA platforms for real-time data monitoring, historical logging, and supervisory control.', 'SCADA', []),
        ('Apply industrial communication protocols (e.g., EtherNet/IP, Modbus TCP, DeviceNet) to network PLCs, HMIs, and distributed I/O devices.',
         'Industrial protocols', ['plc.m12.o1']),
        ('Perform systematic troubleshooting and diagnostics on PLC hardware and software faults to minimize industrial downtime.',
         'Troubleshooting and diagnostics', ['plc.m11.o1', 'plc.m11.o2', 'plc.m11.o3']),
        ('Demonstrate safe work practices consistent with OSHA standards when installing, wiring, and maintaining PLC-based control systems.',
         'Safe work practices (OSHA)', ['plc.m1.o4', 'plc.m12.o2']),
    ], [
        ('Develop process control loops (PID) using PLC instructions for closed-loop industrial applications.', 'PID loops', ['plc.m9.o2']),
        ('Explore motion control programming concepts including drive configuration and axis control.', 'Motion control', []),
        ('Investigate IIoT and Industry 4.0 integration with PLC and SCADA environments.', 'IIoT and Industry 4.0', []),
        ('Utilize emulation and simulation software for program testing and validation prior to deployment.',
         'Simulation before deployment', ['plc.m11.o1']),
        ('Analyze cybersecurity considerations for OT and ICS environments.', 'OT cybersecurity', []),
    ]),
    # ETS1540: its guide was requested in the readiness round and published 2026-12-01 (Ron); docs/sources/guides/ets1540.txt.
    ('ETS1540', 'Industrial Applications Using PLCs and Robotics', 'lecture, 3 credits, 45 contact hours; offered at 4 colleges, usually after ETS1542', [
        ('Explain the role of a PLC in an automated industrial system and how it interfaces with sensors, actuators, conveyors and robots.',
         'The PLC in an automated system', ['plc.m4.o1', 'plc.m4.o2', 'plc.m4.o3']),
        ('Interface digital (discrete) and analog inputs and outputs to a PLC.', 'Discrete and analog I/O', ['plc.m4.o2', 'plc.m9.o1']),
        ('Write, enter and test ladder-logic programs for industrial sequences, using timers, counters and interlocks.',
         'Ladder sequences with timers, counters and interlocks', ['plc.m5.o3', 'plc.m6.o1', 'plc.m6.o3', 'plc.m8.o1', 'plc.m8.o2']),
        ('Describe the types and parts of industrial robots and how a PLC coordinates a multi-station robotic cell.', 'Industrial robots and robotic cells', []),
        ('Apply PLCs and robots to material flow: moving, identifying and sorting product.', 'Material flow: moving and sorting product',
         ['plc.m6.o3', 'plc.m8.o1', 'plc.m12.o3']),
        ('Work safely around automated machinery: lockout/tagout, guarding and robot safety zones.', 'Safety around automation', ['plc.m1.o4', 'plc.m12.o2']),
    ], [
        ('Use vision (video feed) and infrared sensing to identify and track product (North Florida).', 'Vision and infrared sensing', []),
        ('Relate automation to supply-chain and logistics operations (North Florida).', 'Supply chain and logistics', []),
        ('Simulate a PLC or robot program before running it on equipment.', 'Simulation before running', ['plc.m11.o1']),
        ('Build or modify a human-machine interface (HMI) screen.', 'An HMI screen (partly: the PLC side)', ['plc.m12.o1']),
        ('Teach and run a robot program on an industrial robot (prepares for Fanuc training at CF).', 'Teaching a robot', []),
        ('Troubleshoot a faulted automated system.', 'Troubleshooting', ['plc.m11.o1', 'plc.m11.o2', 'plc.m11.o3']),
    ]),
]

# Every id the mapping names must be an outcome the content has (a renamed outcome stops the script here).
problems = [f'{code}: {o}' for code, _, _, req, opt in GUIDES for _, _, ids in req + opt for o in ids if o not in outcome_text]
if problems:
    sys.exit('The mapping names outcomes the content does not have: ' + ', '.join(problems))

# ---------- docs/OUTCOMES.md ----------

def outcome_list(ids):
    return '<br>'.join(f'`{o}` {outcome_text[o]}' for o in ids) if ids else '**left to the course** (see the end of this page)'


mapped = {o for _, _, _, req, opt in GUIDES for _, _, ids in req + opt for o in ids}
untaught, untested, written_count, outcome_count = [], [], 0, 0
for mod, items, check_q, practice_q in modules:
    written = mod.get('status') != 'coming-later'
    for oid, _ in mod['outcomes']:
        outcome_count += 1
        if not written:
            continue
        written_count += 1
        if not any(oid in (it.get('objectives') or []) and it.get('kind') != 'assess' for it in items):
            untaught.append(oid)
        if not check_q.get(oid):
            untested.append(oid)
unmapped = [o for o in outcome_text if o not in mapped]
gaps = [(code, kind, k, label) for code, _, _, req, opt in GUIDES
        for kind, lst in (('required', req), ('optional', opt)) for k, (_, label, ids) in enumerate(lst, 1) if not ids]

lines = ['# PLC+ — outcomes', '',
         'Every module\'s outcomes with their **stable IDs** (progress, mastery and reports key off them), the items that teach each one,',
         'and the questions that give evidence for it — the grant\'s outcomes (Ron, question 12: written with each unit, plan 9.6) — and',
         'how they meet **Florida\'s PLC course guides** on the Florida Course Repository (the readiness round, D9, 2026-12-01: the four',
         'with the most offerings, and ETS1540, whose guide was published at the book\'s request the same day; their text is saved in `docs/sources/guides/`). Each module\'s page in PLC+ shows its part of this',
         'mapping under *What you will be able to do* (`content/plcplus-foundations/outcome-map.json`, W.13).', '',
         '**Written by `tools/make_outcomes.py`; do not edit by hand.** The tables are generated from the content; only the guides\'',
         'wording and which book outcomes meet each one are written by hand, in that script, and it stops if they name an outcome the',
         'content does not have.', '',
         '## The guides', '',
         '| Course | Title | What it is |', '|---|---|---|']
lines += [f'| [{code}](https://floridacourserepo.com/courses/{code.lower()}/guide) | {title} | {facts} |' for code, title, facts, _, _ in GUIDES]
lines += ['', 'Other Florida PLC courses: ETS1540C, the same course as ETS1540 with its lab (3 colleges; its guide is saved in '
          '`docs/sources/guides/ets1540c.txt`, and ETS1540 above stands for both); ETS3543 and ETS4543C are upper-division '
          'courses at one or two colleges; EET2525C at one. ETS1542 and ETS1542C are the same course without and with its lab '
          '(ETS1542 says ETS2542 is equivalent in SCNS).', '',
         '## Summary', '',
         f'- **{outcome_count} outcomes** in 12 modules, all of them written (modules 9, 10 and 12 on 2026-12-01, after the readiness '
         'round, D3).',
         f'- **Outcomes of written modules no item teaches:** {", ".join(untaught) or "none"}.',
         f'- **Outcomes of written modules no module-check question tests:** {", ".join(untested) or "none"}.',
         f'- **Outcomes that meet no guide** (the book\'s own, mostly the electrical and logic foundations the guides take as a '
         f'prerequisite, ETS1511C or EET1084C): {", ".join(unmapped) or "none"}.',
         '- **Guide outcomes with nothing in the book:** ' + '; '.join(f'{c} {kind} {k} ({label})' for c, kind, k, label in gaps) +
         ' — left to the course (the end of this page).', '']

for code, title, facts, req, opt in GUIDES:
    lines += [f'## {code} {title}', '', f'{facts[0].upper()}{facts[1:]}. The guide\'s outcomes are bulleted; they are numbered here in its order, some shortened.', '',
              '### Required outcomes', '', f'| # | {code} outcome | Book outcomes that meet it |', '|---|---|---|']
    lines += [f'| {k} | {g} | {outcome_list(ids)} |' for k, (g, _, ids) in enumerate(req, 1)]
    lines += ['', '### Optional outcomes', '', f'| # | {code} outcome | Book outcomes that meet it |', '|---|---|---|']
    lines += [f'| {k} | {g} | {outcome_list(ids)} |' for k, (g, _, ids) in enumerate(opt, 1)]
    lines.append('')

lines += ['## Module by module', '']
for mod, items, check_q, practice_q in modules:
    status = 'in development' if mod.get('status') == 'coming-later' else mod.get('status', '')
    lines.append(f'### Module {mod.get("number")}: {mod.get("title")} ({status})')
    lines.append('')
    if not mod['outcomes']:
        lines += ['No outcomes yet.', '']
        continue
    lines.append('| ID | The learner can | Taught in | Questions (check / practice) |')
    lines.append('|---|---|---|---|')
    for oid, words in mod['outcomes']:
        taught = [f'{mod.get("number")}.{n} {it.get("title")}' for n, it in enumerate(items, 1)
                  if oid in (it.get('objectives') or []) and it.get('kind') != 'assess']
        qs = f'{check_q.get(oid, 0)} / {practice_q.get(oid, 0)}' if (check_q.get(oid) or practice_q.get(oid)) else '—'
        lines.append(f'| `{oid}` | {words.replace("|", "/")} | {"; ".join(taught) or "—"} | {qs} |')
    lines.append('')

lines += ['## What the book leaves to the course', '',
          '**A PlusBook accompanies a real course.** Ron, 2026-11-30: *"the books are meant to accompany an actual course that has a '
          'professor and is guiding the course. There will be situations where we do not meet all the outcomes, and there will also be '
          'situations where we have gaps in the learning. That is not a big issue because we do expect that the professor is in charge '
          'of the course will be able to identify these and steer the course in the direction that they need to go."* So these are '
          'listed for the instructor, not as faults to close:', '',
          '- **The real PLC and its software.** PLC+ runs a simulated PLC in its own editor; downloading to a controller, uploading, the '
          'vendor\'s software (RSLogix 500, Studio 5000, TIA Portal), status LEDs and wiring a real chassis are the lab\'s (the guides\' '
          '"enter, edit, download and monitor" outcomes are met here only for entering, editing and monitoring). The Laboratory tab is '
          'where the instructor\'s lab exercises go (plan 13.5).',
          '- **Motion control** (servo axes; ETS2544C optional 2), **SCADA** (ETS2544C 5), **IIoT** and **OT cybersecurity** (ETS2544C '
          'optional 3 and 5): not in the book. Drives (VFDs) are in module 12; servo motion is not.',
          '- **Partly met** (marked *partly* in the tables): the **Function Block Diagram** language (the book reads SFC and writes '
          'function blocks in Structured Text; ETS2544C 2); **building HMI screens** (the book writes the status and alarm logic a screen '
          'shows; ETS2544C 4, ETS1540 optional 4); **configuring networks** hands-on (described, with IP addresses, Modbus registers and a '
          'heartbeat; ETS1542C optional 5, ETS1542 7); **0–10 V signals and analog outputs** (the book scales 4–20 mA inputs; ETS1542C '
          'optional 2). The lab does the rest.',
          '- **Robots** (ETS1540 required 4, optional 5): the types and parts of industrial robots, robotic cells, teaching a robot; '
          'and **vision and infrared identification** and **supply chain** (ETS1540 optional 1 and 2). PLC+ has no robot; the PLC side '
          'of a cell (sequences, interlocks, safety) is in modules 8 and 12.',
          '- **Analog output wiring and transmitter calibration** on real hardware: PLC+ simulates the signals (module 9); wiring a '
          'loop and calibrating a transmitter with a loop calibrator are the lab\'s.', '']

open(os.path.join(REPO, 'docs', 'OUTCOMES.md'), 'w', encoding='utf-8', newline='\n').write('\n'.join(lines))
print(f'Wrote docs/OUTCOMES.md: {outcome_count} outcomes; untaught {len(untaught)}, untested {len(untested)}, '
      f'unmapped {len(unmapped)}, guide gaps {len(gaps)}')

# ---------- the map each module's page shows (W.13; Learning Core 1.40.0's OutcomeMarkdown) ----------

meets = {}
for code, _, _, req, opt in GUIDES:
    for kind, lst in (('', req), ('optional outcome ', opt)):
        for k, (_, label, ids) in enumerate(lst, 1):
            for o in ids:
                entry = {'course': code, 'what': f'{kind}{k}: {label}'}
                if entry not in meets.setdefault(o, []):
                    meets[o].append(entry)

omap = {'madeBy': 'tools/make_outcomes.py (the mapping in docs/OUTCOMES.md)',
        'courses': [{'code': code, 'title': title, 'guide': f'https://floridacourserepo.com/courses/{code.lower()}/guide'}
                    for code, title, _, _, _ in GUIDES],
        'modules': {mod['id']: [{'outcome': o, 'meets': meets.get(o, [])} for o, _ in mod['outcomes']]
                    for mod, _, _, _ in modules if mod['outcomes']}}
with open(os.path.join(CONTENT, 'outcome-map.json'), 'w', encoding='utf-8', newline='\n') as f:
    f.write(json.dumps(omap, ensure_ascii=False, indent=1) + '\n')
print('Wrote content/plcplus-foundations/outcome-map.json:', len(omap['modules']), 'modules')
