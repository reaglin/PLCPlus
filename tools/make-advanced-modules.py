"""Writes the machines of modules 9, 10 and 12 (plan RR.9, D3, 2026-12-01): for each item a scene, a challenge with its tests,
and its programs (the one that works first, then a common mistake, then any more to compare), plus the small programs the Example
tabs run (programs/learn/) and the modules' question files. Examples are similar machines, never an exercise's answer (D21).

    python tools/make-advanced-modules.py

Writes scenes/, challenges/, programs/, programs/learn/ and quizzes/ files in content/plcplus-foundations, and adds the challenges to
the manifest. This script is the source for these three modules' machines: edit it and run it again (it overwrites its own files).
Module 9 and 12 programs are ladder (the learner writes ladder there); module 10's are Structured Text.

Values and where they come from (also on the Reference pages):
- 4-20 mA signals: ISA-50.00.01 (ANSI/ISA-S50.1), the analog signal standard; failure below 3.6 mA, saturation 3.8-20.5 mA: NAMUR NE 43.
- Raw counts 4000-20000 for 4-20 mA: the "Engineering Units" format of Allen-Bradley Compact I/O 1769-IF4 (Rockwell 1769-UM002).
- PID: the dependent (ISA) form of the Allen-Bradley PID instruction (Rockwell 1756-RM006). Process numbers (gain, time constant,
  dead time) are this book's own made-up machines, chosen so a well-tuned loop settles in under a minute.
- A 4-pole motor's synchronous speed: 120 x f / poles = 1800 rpm at 60 Hz (NEMA MG 1).
"""
import json
import os

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'content', 'plcplus-foundations')


def write(rel, data):
    path = os.path.join(ROOT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, 'w', encoding='utf-8', newline='\n') as f:
        json.dump(data, f, indent=2, ensure_ascii=False)
        f.write('\n')


# ---- ladder building blocks -----------------------------------------------------------------------------------
def no(tag): return {"kind": "contact", "tag": tag, "contact": "normallyOpen"}
def nc(tag): return {"kind": "contact", "tag": tag, "contact": "normallyClosed"}
def rising(tag): return {"kind": "contact", "tag": tag, "contact": "positiveEdge"}
def falling(tag): return {"kind": "contact", "tag": tag, "contact": "negativeEdge"}
def coil(tag, kind="normal"): return {"kind": "coil", "tag": tag, "coil": kind}
def setc(tag): return coil(tag, "set")
def rstc(tag): return coil(tag, "reset")
def series(*items): return {"kind": "series", "items": list(items)}
def parallel(*branches): return {"kind": "parallel", "branches": [b if b["kind"] == "series" else series(b) for b in branches]}
def rung(comment, *items): return {"comment": comment, "logic": series(*items)}


def box(instruction, instance=None, **operands):
    b = {"kind": "box", "instruction": instruction}
    if instance:
        b["instance"] = instance
    b["operands"] = {k: str(v) for k, v in operands.items()}
    return b


def tag(name, type_="BOOL", io=None, comment=None, initial=None):
    t = {"name": name, "type": type_}
    if initial is not None:
        t["initial"] = initial
    if io:
        t["io"] = io
    if comment:
        t["comment"] = comment
    return t


def ladder(name, tags, rungs):
    return {"schemaVersion": 1, "name": name, "dialect": "iec61131-3", "scanTimeMs": 10, "tags": tags,
            "programs": [{"name": "Main", "rungs": rungs}]}


def st(name, tags, text):
    return {"schemaVersion": 1, "name": name, "dialect": "iec61131-3", "scanTimeMs": 10, "tags": tags,
            "programs": [{"name": "Main", "language": "st", "text": text.strip('\n') + '\n', "rungs": []}]}


# ---- test building blocks ---------------------------------------------------------------------------------------
def press(cid, at, until): return [{"t": at, "operate": cid, "active": True}, {"t": until, "operate": cid, "active": False}]
def turn(cid, at, on): return [{"t": at, "operate": cid, "active": on}]
def setv(cid, at, value): return [{"t": at, "operate": cid, "value": value}]


def expect(at, tag_, value, says, tolerance=None):
    if isinstance(value, bool):
        v = "TRUE" if value else "FALSE"
    elif isinstance(value, float):
        v = repr(value)
    else:
        v = str(value)
    a = {"at": at, "tag": tag_, "expect": v, "says": says}
    if tolerance is not None:
        a["tolerance"] = tolerance
    return a


def stays(tag_, lo=None, hi=None, after=0, says=None):
    inv = {"tag": tag_, "after": after, "says": says}
    if lo is not None:
        inv["min"] = lo
    if hi is not None:
        inv["max"] = hi
    return inv


def never(*tags, says):
    return {"neverAllTrue": list(tags), "says": says}


def scenario(name, duration, events=(), assertions=(), hidden=False, invariants=(), faults=(), hint=None, points=1):
    s = {"name": name, "points": points, "durationSeconds": duration}
    if hidden:
        s["hidden"] = True
    if hint:
        s["hint"] = hint
    if faults:
        s["faults"] = list(faults)
    s["events"] = [e for item in events for e in (item if isinstance(item, list) else [item])]
    s["assertions"] = list(assertions)
    if invariants:
        s["invariants"] = list(invariants)
    return s


machines = []   # (scene, challenge, [(title, file, program, note)])


def machine(scene, challenge, programs):
    machines.append((scene, challenge, programs))


def scene(id_, title, description, components, width=520, height=360):
    return {"schemaVersion": 1, "id": id_, "title": title, "description": description, "width": width, "height": height, "components": components}


def challenge(id_, title, brief, scene_id, scenarios, hints, constraints=None, start=None):
    c = {"schemaVersion": 1, "id": id_, "title": title, "brief": brief, "scene": scene_id}
    if start:
        c["startProgram"] = start
    if constraints:
        c["constraints"] = constraints
    c["passThreshold"] = 1.0
    c["hints"] = hints
    c["scenarios"] = scenarios
    return c


# Components
def pb(id_, label, tag_, x, y, color="green", nclosed=False):
    c = {"type": "pushButton", "id": id_, "label": label, "tag": tag_, "color": color, "x": x, "y": y}
    if nclosed:
        c["normallyClosed"] = True
    return c


def sel(id_, label, tag_, positions, x, y, on=False):
    c = {"type": "selectorSwitch", "id": id_, "label": label, "tag": tag_, "positions": positions, "x": x, "y": y}
    if on:
        c["on"] = True
    return c


def lamp(id_, label, tag_, x, y, color="green"): return {"type": "pilotLight", "id": id_, "label": label, "tag": tag_, "color": color, "x": x, "y": y}
def display(id_, label, tag_, x, y, digits=3): return {"type": "numericDisplay", "id": id_, "label": label, "tag": tag_, "digits": digits, "x": x, "y": y}
def wheel(id_, label, tag_, x, y, digits=2, value=0): return {"type": "thumbwheel", "id": id_, "label": label, "tag": tag_, "digits": digits, "value": value, "x": x, "y": y}


def transmitter(id_, label, tag_, x, y, lo=0, hi=100, units="%", source=None, value=0):
    c = {"type": "transmitter", "id": id_, "label": label, "tag": tag_, "units": units, "rangeLow": lo, "rangeHigh": hi, "x": x, "y": y}
    if source:
        c["source"] = source
    else:
        c["value"] = value
    return c


def tank(id_, label, x, y, level, w=110, h=150):
    return {"type": "tank", "id": id_, "label": label, "initialLevelPercent": level, "width": w, "height": h, "x": x, "y": y}


def handvalve(id_, label, tank_, x, y, inlet=False, rate=5, open_=False):
    c = {"type": "handValve", "id": id_, "label": label, "tank": tank_, "inlet": inlet, "ratePercentPerSecond": rate, "x": x, "y": y}
    if open_:
        c["open"] = True
    return c


def process(id_, label, input_tag, x, y, gain, tau_ms, dead_ms, ambient=20, drop=30, load="Door", units="°C"):
    return {"type": "process", "id": id_, "label": label, "inputTag": input_tag, "gain": gain, "timeConstantMs": tau_ms,
            "deadTimeMs": dead_ms, "ambient": ambient, "loadDrop": drop, "loadLabel": load, "units": units, "x": x, "y": y}


def trend(id_, label, pens, x, y, lo=0, hi=100, span=60, units="", w=300, h=120):
    return {"type": "trend", "id": id_, "label": label, "pens": [{"source": s, "label": l, "color": c} for s, l, c in pens],
            "spanSeconds": span, "min": lo, "max": hi, "units": units, "width": w, "height": h, "x": x, "y": y}


def motor(id_, label, run, x, y, running=None, start_ms=500):
    c = {"type": "motor", "id": id_, "label": label, "runTag": run, "startTimeMs": start_ms, "x": x, "y": y}
    if running:
        c["runningTag"] = running
    return c


# ===================================================================================================================
# Module 9: analog and process control
# ===================================================================================================================

# ---- 9.1 example: a pressure transmitter's raw counts ------------------------------------------------------------
machine(
    scene("m9-pressure-check", "Pressure transmitter on a test bench",
          "A 0-10 bar pressure transmitter, set by hand with its slider, wired to an analog input: 4000 at 4 mA (0 bar) to 20000 at 20 mA "
          "(10 bar). Two lamps: one for pressure above 5 bar, one for a lost signal.",
          [transmitter("pt", "Pressure transmitter (0-10 bar)", "PressRaw", 20, 20, 0, 10, "bar", value=2),
           lamp("high", "Above 5 bar", "Above5", 300, 30, "amber"),
           lamp("lost", "Signal lost", "SignalLost", 300, 130, "red")], height=260),
    challenge("u9.pressure-check", "Read a pressure in raw counts",
              "Above 5 bar is lit while the pressure is over 5 bar: in raw counts, over 12000 (12 mA). Signal lost is lit while PressRaw "
              "is below 3600 (3.6 mA): no working transmitter sends that little, so the wire is broken.",
              "m9-pressure-check",
              [scenario("6 bar lights Above 5 bar", 1.0, [setv("pt", 0, 6)],
                        [expect(0.2, "Above5", True, "6 bar is 13600 counts: Above 5 bar should be lit."),
                         expect(0.2, "SignalLost", False, "A working transmitter: Signal lost should be off.")]),
               scenario("0 bar is a live signal", 1.0, [setv("pt", 0, 0)],
                        [expect(0.2, "Above5", False, "0 bar is 4000 counts (4 mA): Above 5 bar should be off."),
                         expect(0.2, "SignalLost", False, "4 mA is a working signal, not a lost one.")]),
               scenario("A broken wire", 1.0, [setv("pt", 0, 3), turn("pt", 0.5, True)],
                        [expect(0.8, "SignalLost", True, "With the wire broken PressRaw is 0: Signal lost should be lit.")])],
              ["Compare PressRaw, not bar: the PLC only has the raw count.", "GT PressRaw 12000 for one lamp; LT PressRaw 3600 for the other."]),
    [("Works", "programs/m9-pressure-check.json", ladder("Read a pressure in raw counts (works)",
        [tag("PressRaw", "INT", "input", "the transmitter's raw count: 4000 at 0 bar, 20000 at 10 bar"),
         tag("Above5", io="output"), tag("SignalLost", io="output")],
        [rung("Over 5 bar: 4000 + 16000 x 5/10 = 12000 counts.", box("GT", IN1="PressRaw", IN2="12000"), coil("Above5")),
         rung("Below 3.6 mA (3600 counts): the wire is broken (NAMUR NE 43).", box("LT", IN1="PressRaw", IN2="3600"), coil("SignalLost"))]),
      "Rung 1 compares the raw count with 12000, the count for 5 bar. Rung 2 lights Signal lost below 3600 counts, 3.6 mA."),
     ("A common mistake", "programs/m9-pressure-check-mistake.json", ladder("Read a pressure in raw counts (a common mistake)",
        [tag("PressRaw", "INT", "input"), tag("Above5", io="output"), tag("SignalLost", io="output")],
        [rung("Over 5 bar? It compares the count with 5, as if the PLC had bar.", box("GT", IN1="PressRaw", IN2="5"), coil("Above5")),
         rung("Below 3.6 mA: the wire is broken.", box("LT", IN1="PressRaw", IN2="3600"), coil("SignalLost"))]),
      "Rung 1 compares the raw count with 5, as if it were bar: every count is more than 5, so Above 5 bar is always lit.")])

# ---- 9.1 exercise: the loop check -----------------------------------------------------------------------------------
LOOP_TAGS = [tag("FlowRaw", "INT", "input", "the flow transmitter's raw count: 4000 at 4 mA (0 m³/h), 20000 at 20 mA (50 m³/h)"),
             tag("SignalOk", io="output"), tag("WireFault", io="output"), tag("LoopTenths", "INT", "output", "display: the loop current in tenths of a mA")]
machine(
    scene("m9-loop-check", "Flow transmitter loop check",
          "A 0-50 m³/h flow transmitter, set by hand with its slider, on an analog input. Two lamps say whether the signal is good, and a "
          "display shows the loop current in tenths of a milliamp, as a technician checks a loop.",
          [transmitter("ft", "Flow transmitter (0-50 m³/h)", "FlowRaw", 20, 20, 0, 50, "m³/h", value=0),
           lamp("ok", "Signal OK", "SignalOk", 300, 20, "green"),
           lamp("fault", "Wire broken", "WireFault", 300, 100, "red"),
           display("ma", "Loop current, tenths of a mA", "LoopTenths", 300, 180, 3)], height=280),
    challenge("u9.loop-check", "Check a 4-20 mA loop",
              "FlowRaw is the flow transmitter's raw count: 4000 at 4 mA (0 m³/h) to 20000 at 20 mA (50 m³/h). Light Signal OK while FlowRaw "
              "is 3800 or more (3.8 mA, the least a working transmitter sends), and Wire broken while it is below 3600 (3.6 mA). Show the loop "
              "current on the display in tenths of a milliamp: FlowRaw divided by 100 (12.0 mA shows 120).",
              "m9-loop-check",
              [scenario("No flow: 4 mA is a working signal", 1.0, [setv("ft", 0, 0)],
                        [expect(0.2, "SignalOk", True, "At 0 m³/h the transmitter sends 4 mA, 4000 counts: Signal OK should be lit."),
                         expect(0.2, "WireFault", False, "4 mA is not a broken wire."),
                         expect(0.2, "LoopTenths", 40, "4.0 mA shows 40 on the display.")]),
               scenario("Full flow", 1.0, [setv("ft", 0, 50)],
                        [expect(0.2, "LoopTenths", 200, "50 m³/h is 20 mA: the display should show 200."),
                         expect(0.2, "SignalOk", True, "20 mA is a good signal.")]),
               scenario("A broken wire", 1.2, [setv("ft", 0, 20), turn("ft", 0.5, True)],
                        [expect(0.3, "SignalOk", True, "Before the wire breaks the signal is good."),
                         expect(0.8, "WireFault", True, "With the wire broken FlowRaw is 0: Wire broken should be lit."),
                         expect(0.8, "SignalOk", False, "A broken wire is not a good signal."),
                         expect(0.8, "LoopTenths", 0, "No current: the display shows 0.")]),
               scenario("Half flow", 1.0, [setv("ft", 0, 25), setv("ft", 0.5, 30)],
                        [expect(0.3, "LoopTenths", 120, ""), expect(0.8, "LoopTenths", 136, "")], hidden=True)],
              ["Three rungs: one compare for each lamp, and a DIV for the display.",
               "GE FlowRaw 3800 for Signal OK; LT FlowRaw 3600 for Wire broken.",
               "A box can stand on its own on a rung: DIV with IN1 FlowRaw, IN2 100, OUT LoopTenths."],
              constraints={"maxRungs": 6}),
    [("Works", "programs/m9-loop-check.json", ladder("Check a 4-20 mA loop (works)", LOOP_TAGS,
        [rung("3.8 mA or more: a working transmitter.", box("GE", IN1="FlowRaw", IN2="3800"), coil("SignalOk")),
         rung("Below 3.6 mA: the wire is broken.", box("LT", IN1="FlowRaw", IN2="3600"), coil("WireFault")),
         rung("Microamps / 100 = tenths of a mA.", box("DIV", IN1="FlowRaw", IN2="100", OUT="LoopTenths"))]),
      "Two compares light the lamps; DIV turns microamps into tenths of a milliamp."),
     ("A common mistake", "programs/m9-loop-check-mistake.json", ladder("Check a 4-20 mA loop (a common mistake)", LOOP_TAGS,
        [rung("More than 4 mA: a working transmitter?", box("GT", IN1="FlowRaw", IN2="4000"), coil("SignalOk")),
         rung("Below 3.6 mA: the wire is broken.", box("LT", IN1="FlowRaw", IN2="3600"), coil("WireFault")),
         rung("Microamps / 100 = tenths of a mA.", box("DIV", IN1="FlowRaw", IN2="100", OUT="LoopTenths"))]),
      "Signal OK needs more than 4000 counts, so at 0 m³/h (exactly 4 mA, the live zero) it says the signal is bad.")])

# ---- 9.2 example: boiler pressure scaled with SCP ------------------------------------------------------------------
BOILER_TAGS = [tag("PressRaw", "INT", "input", "4000 at 0 bar, 20000 at 16 bar"), tag("Pressure", "REAL", comment="the pressure in bar"),
               tag("PressBar", "INT", "output", "display: the pressure in whole bar")]
machine(
    scene("m9-boiler", "Boiler pressure display",
          "A 0-16 bar pressure transmitter, set by hand, and a display in whole bar.",
          [transmitter("pt", "Boiler pressure transmitter (0-16 bar)", "PressRaw", 20, 20, 0, 16, "bar", value=0),
           display("bar", "Pressure, bar", "PressBar", 300, 30, 2)], height=200),
    challenge("u9.boiler-pressure", "Scale a pressure to bar",
              "Scale PressRaw (4000 at 0 bar, 20000 at 16 bar) to Pressure in bar, a REAL, with SCP, and show it on the display (PressBar).",
              "m9-boiler",
              [scenario("0 bar shows 0", 0.5, [setv("pt", 0, 0)], [expect(0.2, "PressBar", 0, "At 0 bar (4 mA) the display should show 0.")]),
               scenario("8 bar shows 8", 0.5, [setv("pt", 0, 8)], [expect(0.2, "PressBar", 8, "Half the range, 12 mA, is 8 bar.")]),
               scenario("16 bar shows 16", 0.5, [setv("pt", 0, 16)], [expect(0.2, "PressBar", 16, "The top of the range, 20 mA, is 16 bar.")])],
              ["SCP with INMIN 4000, INMAX 20000, SCMIN 0.0, SCMAX 16.0."]),
    [("Works", "programs/m9-boiler.json", ladder("Scale a pressure to bar (works)", BOILER_TAGS,
        [rung("SCP: 4000-20000 counts to 0-16 bar.", box("SCP", IN="PressRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="16.0", OUT="Pressure")),
         rung("The display takes a whole number: MOVE rounds.", box("MOVE", IN="Pressure", OUT="PressBar"))]),
      "SCP draws the straight line from 4000 counts (0 bar) to 20000 counts (16 bar). MOVE puts the REAL into the whole-number display, rounding it."),
     ("A common mistake", "programs/m9-boiler-mistake.json", ladder("Scale a pressure to bar (a common mistake)", BOILER_TAGS,
        [rung("SCP from 0 counts, as if the signal started at 0 mA.", box("SCP", IN="PressRaw", INMIN="0", INMAX="20000", SCMIN="0.0", SCMAX="16.0", OUT="Pressure")),
         rung("The display takes a whole number: MOVE rounds.", box("MOVE", IN="Pressure", OUT="PressBar"))]),
      "INMIN is 0 instead of 4000: the live zero is forgotten, so 0 bar (4000 counts) shows 3.2, rounded to 3.")])

# ---- 9.2 exercise: the tank's level in % and litres ----------------------------------------------------------------
TANK_LEVEL_TAGS = [tag("LevelRaw", "INT", "input", "the level transmitter: 4000 at 0 %, 20000 at 100 %"),
                   tag("LevelPct", "INT", "output", "display: the level in %"), tag("LevelLitres", "INT", "output", "display: the volume in litres")]
machine(
    scene("m9-tank-level", "Storage tank with a level transmitter",
          "A 2000-litre tank with a level transmitter (0-100 %) on an analog input. The operator opens the supply and drain valves by hand. "
          "Two displays: the level in % and the volume in litres.",
          [tank("tank", "Tank (2000 L)", 30, 40, 25),
           transmitter("lt", "Level transmitter", "LevelRaw", 170, 30, 0, 100, "%", source="@tank.level"),
           handvalve("supply", "Supply valve", "tank", 170, 140, inlet=True, rate=5),
           handvalve("drain", "Drain valve", "tank", 170, 230, inlet=False, rate=5),
           display("pct", "Level, %", "LevelPct", 400, 30, 3),
           display("litres", "Volume, litres", "LevelLitres", 400, 120, 4)], width=560, height=330),
    challenge("u9.tank-level", "Show a tank's level and volume",
              "LevelRaw is 4000 at an empty tank (0 %) and 20000 at a full one (100 %). Scale it to the level in percent, a REAL tag you "
              "declare (such as Level), and show it on Level, % (LevelPct). The tank holds 2000 litres: show the volume on Volume, litres "
              "(LevelLitres). The displays take whole numbers; moving a REAL into one rounds it.",
              "m9-tank-level",
              [scenario("At the start: 25 %", 0.5, [],
                        [expect(0.1, "LevelPct", 25, "The tank starts a quarter full: Level, % should show 25."),
                         expect(0.1, "LevelLitres", 500, "A quarter of 2000 litres is 500.")]),
               scenario("Filling to 60 %", 8.5, [press("supply", 0.5, 7.5)],
                        [expect(8.0, "LevelPct", 60, "The supply valve filled the tank to 60 %: Level, % should show 60."),
                         expect(8.0, "LevelLitres", 1200, "60 % of 2000 litres is 1200.")]),
               scenario("Draining to 5 %", 5.5, [press("drain", 0.5, 4.5)],
                        [expect(5.0, "LevelPct", 5, ""), expect(5.0, "LevelLitres", 100, "")], hidden=True)],
              ["Type a new name, Level, into SCP's OUT: PLC+ declares it as a REAL, so it keeps its decimals.",
               "SCP LevelRaw from 4000-20000 to 0.0-100.0, into Level.",
               "MOVE Level into LevelPct; MUL Level by 20.0 into LevelLitres (2000 litres / 100 %)."]),
    [("Works", "programs/m9-tank-level.json", ladder("Show a tank's level and volume (works)", TANK_LEVEL_TAGS + [tag("Level", "REAL", comment="the level in %")],
        [rung("Scale: 4000-20000 counts to 0-100 %.", box("SCP", IN="LevelRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Level")),
         rung("The level, rounded, on its display.", box("MOVE", IN="Level", OUT="LevelPct")),
         rung("2000 litres / 100 % = 20 litres for each %.", box("MUL", IN1="Level", IN2="20.0", OUT="LevelLitres"))]),
      "SCP scales the raw count to percent in a REAL; MOVE and MUL fill the two displays."),
     ("A common mistake", "programs/m9-tank-level-mistake.json", ladder("Show a tank's level and volume (a common mistake)",
        TANK_LEVEL_TAGS + [tag("Counts", "INT"), tag("Fraction", "INT")],
        [rung("Counts above the live zero.", box("SUB", IN1="LevelRaw", IN2="4000", OUT="Counts")),
         rung("Divide first: whole numbers drop the remainder, so this is 0 until the tank is full.", box("DIV", IN1="Counts", IN2="16000", OUT="Fraction")),
         rung("Then x 100 for %.", box("MUL", IN1="Fraction", IN2="100", OUT="LevelPct")),
         rung("And x 2000 for litres.", box("MUL", IN1="Fraction", IN2="2000", OUT="LevelLitres"))]),
      "Whole-number math, dividing first (module 7): 4000 / 16000 is 0, so both displays show 0 until the tank is completely full.")])

# ---- 9.3 example: a cold room's high-temperature alarm, with a deadband --------------------------------------------
COOLER_TAGS = [tag("TempRaw", "INT", "input", "4000 at -30 °C, 20000 at +10 °C"), tag("Temp", "REAL", comment="°C"), tag("HighTemp", io="output")]
machine(
    scene("m9-cooler", "Cold room temperature alarm",
          "A cold room's temperature transmitter (-30 to +10 °C), set by hand, and a high-temperature alarm lamp.",
          [transmitter("tt", "Cold room temperature (-30 to +10 °C)", "TempRaw", 20, 20, -30, 10, "°C", value=-20),
           lamp("high", "High temperature", "HighTemp", 300, 40, "red")], height=200),
    challenge("u9.cooler-alarm", "An alarm with a deadband",
              "High temperature comes on above -15 °C and goes off again only below -17 °C: a 2 °C deadband, so a temperature hovering "
              "near -15 °C does not switch the alarm on and off.",
              "m9-cooler",
              [scenario("Warming past -15 °C sets the alarm", 1.0, [setv("tt", 0, -20), setv("tt", 0.3, -14)],
                        [expect(0.2, "HighTemp", False, "At -20 °C there is no alarm."),
                         expect(0.5, "HighTemp", True, "At -14 °C the room is too warm: the alarm should be on.")]),
               scenario("Inside the deadband it stays on", 1.2, [setv("tt", 0, -14), setv("tt", 0.4, -16), setv("tt", 0.8, -18)],
                        [expect(0.6, "HighTemp", True, "At -16 °C the alarm stays on: it clears only below -17 °C."),
                         expect(1.0, "HighTemp", False, "At -18 °C it is cold enough: the alarm clears.")])],
              ["Set the alarm with one compare and reset it with another, lower one."]),
    [("Works", "programs/m9-cooler.json", ladder("An alarm with a deadband (works)", COOLER_TAGS,
        [rung("Scale -30 to +10 °C.", box("SCP", IN="TempRaw", INMIN="4000", INMAX="20000", SCMIN="-30.0", SCMAX="10.0", OUT="Temp")),
         rung("Above -15 °C: set the alarm.", box("GT", IN1="Temp", IN2="-15.0"), setc("HighTemp")),
         rung("Below -17 °C: reset it. Between the two it stays as it was.", box("LT", IN1="Temp", IN2="-17.0"), rstc("HighTemp"))]),
      "Two limits: the alarm sets above -15 °C and resets below -17 °C; in between, the set coil's memory keeps it as it was."),
     ("A common mistake", "programs/m9-cooler-mistake.json", ladder("An alarm with a deadband (a common mistake)", COOLER_TAGS,
        [rung("Scale -30 to +10 °C.", box("SCP", IN="TempRaw", INMIN="4000", INMAX="20000", SCMIN="-30.0", SCMAX="10.0", OUT="Temp")),
         rung("One compare and a plain coil: no deadband.", box("GT", IN1="Temp", IN2="-15.0"), coil("HighTemp"))]),
      "One compare drives a plain coil: the alarm goes off the moment the temperature is back at -15 °C, and a temperature hovering there switches it on and off.")])

# ---- 9.3 exercise: high and low tank alarms, with the horn and its acknowledge -------------------------------------
TA_TAGS = [tag("LevelRaw", "INT", "input", "4000 at 0 %, 20000 at 100 %"), tag("AckPB", io="input", comment="Acknowledge button"),
           tag("HighAlarm", io="output"), tag("LowAlarm", io="output"), tag("Horn", io="output")]
machine(
    scene("m9-tank-alarms", "Tank level alarms",
          "A tank whose level the operator moves with two hand valves, a level transmitter on an analog input, high and low alarm lamps, "
          "a horn and its Acknowledge button.",
          [tank("tank", "Tank", 30, 40, 50),
           transmitter("lt", "Level transmitter", "LevelRaw", 170, 30, 0, 100, "%", source="@tank.level"),
           handvalve("supply", "Supply valve", "tank", 170, 140, inlet=True, rate=5),
           handvalve("drain", "Drain valve", "tank", 170, 230, inlet=False, rate=5),
           lamp("high", "High level", "HighAlarm", 400, 30, "red"),
           lamp("low", "Low level", "LowAlarm", 400, 100, "amber"),
           {"type": "horn", "id": "horn", "label": "Alarm", "tag": "Horn", "x": 400, "y": 175},
           pb("ack", "Acknowledge", "AckPB", 400, 220, "amber")], width=580, height=340),
    challenge("u9.tank-alarms", "High and low level alarms",
              "Scale LevelRaw to the level in % (a REAL). High level comes on at 85 % or more and stays on until the level falls below 80 % "
              "(a 5 % deadband). Low level comes on at 15 % or less and stays on until the level rises above 20 %. The horn sounds while "
              "High level is on and has not been acknowledged: pressing Acknowledge silences it. A new high alarm sounds it again.",
              "m9-tank-alarms",
              [scenario("Filling past 85 %, then draining through the deadband", 10.5,
                        [press("supply", 0.5, 7.6), press("drain", 8.0, 8.6), press("drain", 9.0, 10.0)],
                        [expect(7.7, "HighAlarm", True, "The level reached 85 %: High level should be on."),
                         expect(7.7, "Horn", True, "A new high alarm sounds the horn."),
                         expect(8.8, "HighAlarm", True, "At 82.5 % the alarm stays on: it clears only below 80 %."),
                         expect(10.2, "HighAlarm", False, "At 77.5 % the level is back below 80 %: High level should be off."),
                         expect(10.2, "Horn", False, "No alarm, no horn.")]),
               scenario("Acknowledge silences the horn; a new alarm sounds it again", 12.5,
                        [press("supply", 0.5, 7.6), press("ack", 8.0, 8.2), press("drain", 9.0, 10.2), press("supply", 10.5, 12.1)],
                        [expect(8.5, "Horn", False, "Acknowledge pressed: the horn should be silent."),
                         expect(8.5, "HighAlarm", True, "Acknowledging silences the horn; the alarm itself stays on while the level is high."),
                         expect(12.3, "Horn", True, "The level rose past 85 % again: a new alarm sounds the horn.")]),
               scenario("Draining past 15 %", 10.0, [press("drain", 0.5, 7.6), press("supply", 8.0, 8.8), press("supply", 9.0, 9.6)],
                        [expect(7.8, "LowAlarm", True, "At 14.5 % Low level should be on."),
                         expect(8.9, "LowAlarm", True, "At 18.5 % it stays on: it clears only above 20 %."),
                         expect(9.8, "LowAlarm", False, "At 21.5 % Low level should be off.")]),
               scenario("Silenced until the next alarm", 9.5, [press("supply", 0.5, 7.6), press("ack", 8.0, 8.2)],
                        [expect(9.2, "Horn", False, "")], hidden=True)],
              ["A deadband needs memory: set the alarm with one compare, reset it with another (module 5's set and reset coils).",
               "For the horn, keep a memory bit, Acked: Acknowledge sets it; a rising edge of HighAlarm resets it.",
               "Horn: HighAlarm AND NOT Acked."]),
    [("Works", "programs/m9-tank-alarms.json", ladder("High and low level alarms (works)", TA_TAGS + [tag("Level", "REAL"), tag("Acked")],
        [rung("Scale to %.", box("SCP", IN="LevelRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Level")),
         rung("85 % or more: set High level.", box("GE", IN1="Level", IN2="85.0"), setc("HighAlarm")),
         rung("Below 80 %: reset it (the 5 % deadband).", box("LT", IN1="Level", IN2="80.0"), rstc("HighAlarm")),
         rung("15 % or less: set Low level.", box("LE", IN1="Level", IN2="15.0"), setc("LowAlarm")),
         rung("Above 20 %: reset it.", box("GT", IN1="Level", IN2="20.0"), rstc("LowAlarm")),
         rung("A new high alarm: not acknowledged yet.", rising("HighAlarm"), rstc("Acked")),
         rung("Acknowledge.", no("AckPB"), setc("Acked")),
         rung("The horn: an alarm nobody has acknowledged.", no("HighAlarm"), nc("Acked"), coil("Horn"))]),
      "Each alarm is set at one level and reset at another. Acked remembers the acknowledge; a rising edge of HighAlarm clears it, so a new alarm sounds the horn again."),
     ("A common mistake", "programs/m9-tank-alarms-mistake.json", ladder("High and low level alarms (a common mistake)", TA_TAGS + [tag("Level", "REAL"), tag("Acked")],
        [rung("Scale to %.", box("SCP", IN="LevelRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Level")),
         rung("85 % or more: High level, with no deadband.", box("GE", IN1="Level", IN2="85.0"), coil("HighAlarm")),
         rung("15 % or less: Low level, with no deadband.", box("LE", IN1="Level", IN2="15.0"), coil("LowAlarm")),
         rung("A new high alarm: not acknowledged yet.", rising("HighAlarm"), rstc("Acked")),
         rung("Acknowledge.", no("AckPB"), setc("Acked")),
         rung("The horn.", no("HighAlarm"), nc("Acked"), coil("Horn"))]),
      "No deadband: each alarm is a plain compare and coil, so it clears the moment the level is back past its limit. On a real tank, ripples on the surface make it chatter.")])

# ---- 9.4 example: an oven on on/off control --------------------------------------------------------------------------
OVEN_PENS = [("@oven.pv", "Temperature", "red"), ("@sp.value", "Set point", "black"), ("HeaterOut", "Heater %", "orange")]
ONOFF_TAGS = [tag("TempRaw", "INT", "input", "4000 at 0 °C, 20000 at 300 °C"), tag("TempSP", "INT", "input", "the set point, °C"),
              tag("HeaterOut", "REAL", "output", "the heater: 0.0 to 100.0 %"), tag("Temp", "REAL"), tag("Low", "INT"), tag("High", "INT"), tag("HeatOn")]
machine(
    scene("m9-oven-onoff", "Oven with on/off control",
          "An oven whose heater is switched fully on or fully off, a temperature transmitter (0-300 °C), the set point on a thumbwheel, "
          "and a trend of the temperature, the set point and the heater.",
          [process("oven", "Oven", "HeaterOut", 30, 40, gain=2.0, tau_ms=20000, dead_ms=2000, drop=40),
           transmitter("tt", "Oven temperature", "TempRaw", 30, 200, 0, 300, "°C", source="@oven.pv"),
           wheel("sp", "Set point, °C", "TempSP", 300, 30, 3, 150),
           trend("trend", "Trend", OVEN_PENS, 300, 110, 0, 250, 120)], width=640, height=420),
    challenge("u9.oven-onoff", "On/off control with a deadband",
              "Keep the oven near the set point by switching the heater fully on (100 %) below set point - 3 °C and fully off above "
              "set point + 3 °C.",
              "m9-oven-onoff",
              [scenario("Warming up to 150 °C", 120.0, [],
                        [expect(1.0, "HeaterOut", 100.0, "The oven starts cold: the heater should be fully on.")],
                        invariants=[stays("@oven.pv", 130, 165, 30, "After warming up the temperature should stay near 150 °C, swinging a little each way.")])],
              ["Heating: on when it is too cold, off when it is too hot."]),
    [("Works", "programs/m9-oven-onoff.json", ladder("On/off control with a deadband (works)", ONOFF_TAGS,
        [rung("Scale 0-300 °C.", box("SCP", IN="TempRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="300.0", OUT="Temp")),
         rung("The band: set point - 3 and + 3.", box("SUB", IN1="TempSP", IN2="3", OUT="Low"), box("ADD", IN1="TempSP", IN2="3", OUT="High")),
         rung("Too cold: heat.", box("LT", IN1="Temp", IN2="Low"), setc("HeatOn")),
         rung("Too hot: stop heating.", box("GT", IN1="Temp", IN2="High"), rstc("HeatOn")),
         rung("Heater fully on…", no("HeatOn"), box("MOVE", IN="100.0", OUT="HeaterOut")),
         rung("…or fully off.", nc("HeatOn"), box("MOVE", IN="0.0", OUT="HeaterOut"))]),
      "The heater switches on below set point - 3 °C and off above + 3 °C. Watch the trend: the temperature swings past the band each way, because the heat already in the oven keeps coming for a while after the heater switches."),
     ("A common mistake", "programs/m9-oven-onoff-mistake.json", ladder("On/off control with a deadband (a common mistake)", ONOFF_TAGS,
        [rung("Scale 0-300 °C.", box("SCP", IN="TempRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="300.0", OUT="Temp")),
         rung("The band: set point - 3 and + 3.", box("SUB", IN1="TempSP", IN2="3", OUT="Low"), box("ADD", IN1="TempSP", IN2="3", OUT="High")),
         rung("Heat when it is too hot?", box("GT", IN1="Temp", IN2="High"), setc("HeatOn")),
         rung("Stop when it is too cold?", box("LT", IN1="Temp", IN2="Low"), rstc("HeatOn")),
         rung("Heater fully on…", no("HeatOn"), box("MOVE", IN="100.0", OUT="HeaterOut")),
         rung("…or fully off.", nc("HeatOn"), box("MOVE", IN="0.0", OUT="HeaterOut"))]),
      "The set and reset are the wrong way round: heating when it is too hot. The cold oven never switches its heater on.")])

# ---- 9.4 exercise: a tank kept between 45 and 55 % --------------------------------------------------------------------
ONOFF_TANK_TAGS = [tag("LevelRaw", "INT", "input", "4000 at 0 %, 20000 at 100 %"), tag("FillValve", io="output")]
machine(
    scene("m9-tank-onoff", "Tank on on/off level control",
          "A tank with an on/off fill valve the PLC opens, a drain valve the operator opens by hand (the demand), and a level transmitter.",
          [tank("tank", "Tank", 30, 40, 30),
           transmitter("lt", "Level transmitter", "LevelRaw", 170, 30, 0, 100, "%", source="@tank.level"),
           {"type": "solenoidValve", "id": "fill", "label": "Fill valve", "tag": "FillValve", "tank": "tank", "inlet": True, "ratePercentPerSecond": 4, "x": 170, "y": 140},
           handvalve("drain", "Drain valve", "tank", 170, 200, inlet=False, rate=2),
           trend("trend", "Level", [("@tank.level", "Level", "blue")], 400, 30, 0, 100, 60, "%", 220, 120)], width=640, height=330),
    challenge("u9.tank-onoff", "Keep a tank between two levels",
              "Scale LevelRaw to the level in %. Open the fill valve when the level is 45 % or less, and keep it open until the level reaches "
              "55 %; then keep it shut until the level is back down to 45 %. The operator may open the drain valve at any time.",
              "m9-tank-onoff",
              [scenario("Filling from 30 % to 55 %", 8.0, [],
                        [expect(0.2, "FillValve", True, "The tank starts at 30 %, below 45 %: the fill valve should open."),
                         expect(5.6, "FillValve", True, "At about 52 % it keeps filling: it shuts only at 55 %."),
                         expect(7.0, "FillValve", False, "The level reached 55 %: the fill valve should be shut.")],
                        invariants=[stays("@tank.level", None, 57, 0, "The level should not go much past 55 %.")]),
               scenario("With the drain open, it cycles between 45 and 55 %", 60.0, [turn("drain", 0.0, True)],
                        [expect(15.0, "FillValve", False, "Draining down from 55 %, the valve stays shut until 45 %.")],
                        invariants=[stays("@tank.level", 43, 57, 20, "With the drain open, the level should stay between about 45 % and 55 %.")])],
              ["Two limits and memory again: set the valve at 45 % or less, reset it at 55 % or more.",
               "Scale first: SCP LevelRaw, 4000-20000 to 0.0-100.0, into a REAL Level."]),
    [("Works", "programs/m9-tank-onoff.json", ladder("Keep a tank between two levels (works)", ONOFF_TANK_TAGS + [tag("Level", "REAL")],
        [rung("Scale to %.", box("SCP", IN="LevelRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Level")),
         rung("45 % or less: open the fill valve.", box("LE", IN1="Level", IN2="45.0"), setc("FillValve")),
         rung("55 % or more: shut it.", box("GE", IN1="Level", IN2="55.0"), rstc("FillValve"))]),
      "On/off control with a deadband: the valve opens at 45 %, shuts at 55 %, and in between keeps whatever it was doing."),
     ("A common mistake", "programs/m9-tank-onoff-mistake.json", ladder("Keep a tank between two levels (a common mistake)", ONOFF_TANK_TAGS + [tag("Level", "REAL")],
        [rung("Scale to %.", box("SCP", IN="LevelRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Level")),
         rung("Below 50 %: fill. One limit, no deadband.", box("LT", IN1="Level", IN2="50.0"), coil("FillValve"))]),
      "One set point and no deadband: the valve shuts at 50 % and opens again at the next ripple below it, switching on and off over and over.")])

# ---- 9.5 example: a water bath on PI control ----------------------------------------------------------------------------
BATH_PENS = [("@bath.pv", "Temperature", "red"), ("@sp.value", "Set point", "black"), ("HeaterOut", "Heater %", "orange")]
BATH_TAGS = [tag("TempRaw", "INT", "input", "4000 at 0 °C, 20000 at 100 °C"), tag("TempSP", "INT", "input", "the set point, °C"),
             tag("HeaterOut", "REAL", "output", "the heater: 0.0 to 100.0 %"), tag("Temp", "REAL"), tag("Loop", "PID")]
machine(
    scene("m9-water-bath", "Laboratory water bath",
          "A water bath with a heater (an analog output, 0-100 %), a temperature transmitter (0-100 °C), the set point on a thumbwheel, a "
          "lid to lift, and a trend.",
          [process("bath", "Water bath", "HeaterOut", 30, 40, gain=0.8, tau_ms=30000, dead_ms=3000, drop=15, load="Lid"),
           transmitter("tt", "Bath temperature", "TempRaw", 30, 200, 0, 100, "°C", source="@bath.pv"),
           wheel("sp", "Set point, °C", "TempSP", 300, 30, 2, 60),
           trend("trend", "Trend", BATH_PENS, 300, 110, 0, 100, 120, "°C, and heater %")], width=640, height=420),
    challenge("u9.bath-pid", "A PI loop on a water bath",
              "Hold the bath at the set point with a PID loop: the temperature scaled to °C as the PV, the thumbwheel as the SP, and the "
              "loop's CV to the heater.",
              "m9-water-bath",
              [scenario("Warming up to 60 °C", 150.0, [],
                        [expect(150.0, "@bath.pv", 60.0, "After 150 s the bath should be at 60 °C.", 1.5)],
                        invariants=[stays("@bath.pv", None, 64, 0, "The temperature should not overshoot 60 °C by more than a few degrees.")])],
              ["PV is the temperature in °C, SP the thumbwheel; more heater raises the temperature, so DIRECT stays off."]),
    [("Works (PI)", "programs/m9-bath-pid.json", ladder("A PI loop on a water bath (works)", BATH_TAGS,
        [rung("Scale 0-100 °C.", box("SCP", IN="TempRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Temp")),
         rung("The loop: KP 5, integral time 25 s.", box("PID", "Loop", PV="Temp", SP="TempSP", KP="5.0", TI="T#25s", CV="HeaterOut"))]),
      "A PI loop: P reacts to the error now, I keeps adding heat while any error remains, so the bath ends at the set point."),
     ("P only: it settles short", "programs/m9-bath-p-only.json", ladder("A PI loop on a water bath (P only)", BATH_TAGS,
        [rung("Scale 0-100 °C.", box("SCP", IN="TempRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Temp")),
         rung("The loop with no integral.", box("PID", "Loop", PV="Temp", SP="TempSP", KP="5.0", CV="HeaterOut"))]),
      "P only: the heater gets KP x error, so some error must remain to keep it on. The bath settles near 52 °C, short of 60: the offset.")])

# ---- 9.5 exercise: a tank's level on a PID loop -------------------------------------------------------------------------
LEVEL_PENS = [("@tank.level", "Level", "blue"), ("@sp.value", "Set point", "black"), ("FillValve", "Valve %", "orange")]
LP_TAGS = [tag("LevelRaw", "INT", "input", "4000 at 0 %, 20000 at 100 %"), tag("LevelSP", "INT", "input", "the level set point, %"),
           tag("FillValve", "REAL", "output", "the fill valve: 0.0 (shut) to 100.0 (fully open) %"), tag("Level", "REAL"), tag("LevelLoop", "PID")]
machine(
    scene("m9-level-pid", "Tank on PID level control",
          "A tank filled through a control valve (0-100 % open, up to 5 % of the tank a second) and emptied through an outlet the operator "
          "opens or shuts. A level transmitter, the set point on a thumbwheel, and a trend.",
          [tank("tank", "Tank", 30, 40, 20),
           transmitter("lt", "Level transmitter", "LevelRaw", 170, 30, 0, 100, "%", source="@tank.level"),
           {"type": "controlValve", "id": "fv", "label": "Fill valve", "tag": "FillValve", "tank": "tank", "inlet": True, "maxRatePercentPerSecond": 5, "x": 170, "y": 150},
           handvalve("outlet", "Outlet", "tank", 170, 200, inlet=False, rate=2, open_=True),
           wheel("sp", "Level set point, %", "LevelSP", 400, 30, 2, 50),
           trend("trend", "Trend", LEVEL_PENS, 400, 110, 0, 100, 60, "%", 230, 120)], width=640, height=360),
    challenge("u9.level-pid", "Hold a level with a PID loop",
              "Hold the tank's level at the set point. Scale LevelRaw to Level (0-100 %, a REAL: typed as a new name into SCP's OUT, PLC+ declares "
              "it as a REAL). Add a PID box (PLC+ names its instance Loop1; any name works): PV Level, SP LevelSP, and its CV into FillValve. "
              "More valve raises the level, so leave DIRECT out. Choose KP and TI so the level is within 2 percentage points of the set point "
              "(48 to 52 % for 50 %) by 30 s and stays there, with the outlet open or shut.",
              "m9-level-pid",
              [scenario("From 20 % to 50 %, the outlet open", 50.0, [],
                        [expect(50.0, "@tank.level", 50.0, "The level should end at the 50 % set point.", 2.0)],
                        invariants=[stays("@tank.level", 48, 52, 30, "From 30 s the level should stay within 2 % of the set point."),
                                    never("@tank.overflow", says="The tank must never overflow.")],
                        hint="With the outlet open the valve must stay about 40 % open at the set point. P alone leaves an error to hold it there: add the integral (TI)."),
               scenario("A new set point: 70 %", 60.0, [setv("sp", 0, 70)],
                        [expect(60.0, "@tank.level", 70.0, "The level should end at the 70 % set point.", 2.0)],
                        invariants=[stays("@tank.level", None, 75, 0, "The level should not overshoot 70 % by more than a few %."),
                                    stays("@tank.level", 68, 72, 40, "From 40 s the level should stay within 2 % of 70 %.")]),
               scenario("The set point lowered to 30 % at 40 s", 90.0, [setv("sp", 40.0, 30)],
                        [], hidden=True, invariants=[stays("@tank.level", 28, 32, 70, "")])],
              ["Two rungs: SCP LevelRaw to Level; then the PID box (Box ▾ ▸ Analog and PID ▸ PID).",
               "Try KP 10.0 and TI T#10s, then watch the trend.",
               "If the level settles a few % short of the set point, the integral is missing (TI)."],
              constraints={"requiredInstructions": ["PID"]}),
    [("Works", "programs/m9-level-pid.json", ladder("Hold a level with a PID loop (works)", LP_TAGS,
        [rung("Scale to %.", box("SCP", IN="LevelRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Level")),
         rung("PI: KP 10, integral time 10 s.", box("PID", "LevelLoop", PV="Level", SP="LevelSP", KP="10.0", TI="T#10s", CV="FillValve"))]),
      "A PI loop holds the level: the integral finds the valve opening that matches the outflow."),
     ("A common mistake", "programs/m9-level-pid-mistake.json", ladder("Hold a level with a PID loop (P only)", LP_TAGS,
        [rung("Scale to %.", box("SCP", IN="LevelRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Level")),
         rung("P only.", box("PID", "LevelLoop", PV="Level", SP="LevelSP", KP="10.0", CV="FillValve"))]),
      "P only: holding the valve 40 % open needs an error of 4 %, so the level settles at 46 %, not 50.")])

# ---- 9.6 example: tuning an air heater, four ways -------------------------------------------------------------------------
DRYER_PENS = [("@heater.pv", "Air", "red"), ("@sp.value", "Set point", "black"), ("HeaterOut", "Heater %", "orange")]
DRYER_TAGS = [tag("TempRaw", "INT", "input", "4000 at 0 °C, 20000 at 150 °C"), tag("TempSP", "INT", "input", "the set point, °C"),
              tag("HeaterOut", "REAL", "output", "the heater: 0.0 to 100.0 %"), tag("Temp", "REAL"), tag("Loop", "PID")]


def dryer(name, pid_ops):
    return ladder(name, DRYER_TAGS,
                  [rung("Scale 0-150 °C.", box("SCP", IN="TempRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="150.0", OUT="Temp")),
                   rung("The loop.", box("PID", "Loop", PV="Temp", SP="TempSP", CV="HeaterOut", **pid_ops))])


machine(
    scene("m9-dryer", "Dryer air heater",
          "A dryer's air heater (an analog output, 0-100 %), its temperature transmitter (0-150 °C), the set point on a thumbwheel, a "
          "damper that lets cold air in, and a trend. Compare the loop with four different tunings.",
          [process("heater", "Air heater", "HeaterOut", 30, 40, gain=1.2, tau_ms=6000, dead_ms=1500, drop=20, load="Damper"),
           transmitter("tt", "Air temperature", "TempRaw", 30, 200, 0, 150, "°C", source="@heater.pv"),
           wheel("sp", "Set point, °C", "TempSP", 300, 30, 3, 80),
           trend("trend", "Trend", DRYER_PENS, 300, 110, 0, 150, 60)], width=640, height=420),
    challenge("u9.dryer-tune", "Four tunings of one loop",
              "The same air heater with four tunings. The good one reaches the set point quickly, overshoots a little at most, and settles.",
              "m9-dryer",
              [scenario("Warming up to 80 °C", 60.0, [],
                        [expect(60.0, "@heater.pv", 80.0, "After 60 s the air should be at 80 °C.", 2.0)],
                        invariants=[stays("@heater.pv", 76, 84, 30, "From 30 s the air should stay within 4 °C of 80.")])],
              ["Start from KP about 1 and TI about the process's time constant, then adjust while watching the trend."]),
    [("Well tuned", "programs/m9-dryer-tuned.json", dryer("Dryer: well tuned", {"KP": "1.5", "TI": "T#6s"}),
      "KP 1.5 and TI 6 s (about the heater's own time constant): a quick rise, a small overshoot, settled within about 20 s."),
     ("P only: an offset", "programs/m9-dryer-p-only.json", dryer("Dryer: P only", {"KP": "1.5"}),
      "No integral: the air settles near 59 °C, well short of 80. Raising KP shrinks the offset but brings oscillation."),
     ("Too much gain: it oscillates", "programs/m9-dryer-too-much-gain.json", dryer("Dryer: too much gain", {"KP": "8.0", "TI": "T#6s"}),
      "KP 8, above this loop's ultimate gain: each correction is too big, so the air swings quickly (a few seconds a cycle) above and below 80 °C and the heater bangs between 0 and 100 %."),
     ("Integral too fast: it overshoots", "programs/m9-dryer-fast-integral.json", dryer("Dryer: integral too fast", {"KP": "1.5", "TI": "T#800ms"}),
      "TI 0.8 s: the integral piles up heat far faster than the air can respond, so it overshoots far and swings in long, slow waves.")])

# ---- 9.6 exercise: retune an oscillating oven --------------------------------------------------------------------------------
OT_PENS = [("@oven.pv", "Temperature", "red"), ("@sp.value", "Set point", "black"), ("HeaterOut", "Heater %", "orange")]
OT_TAGS = [tag("TempRaw", "INT", "input", "4000 at 0 °C, 20000 at 200 °C"), tag("TempSP", "INT", "input", "the set point, °C"),
           tag("HeaterOut", "REAL", "output", "the heater: 0.0 to 100.0 %"), tag("Temp", "REAL"), tag("OvenLoop", "PID")]


def oven(name, pid_ops):
    return ladder(name, OT_TAGS,
                  [rung("Scale 0-200 °C.", box("SCP", IN="TempRaw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="200.0", OUT="Temp")),
                   rung("The oven's loop.", box("PID", "OvenLoop", PV="Temp", SP="TempSP", CV="HeaterOut", **pid_ops))])


machine(
    scene("m9-oven-tune", "Curing oven",
          "A curing oven (heater 0-100 %), its temperature transmitter (0-200 °C), the set point on a thumbwheel, a door, and a trend. "
          "Its PID loop is badly tuned.",
          [process("oven", "Curing oven", "HeaterOut", 30, 40, gain=1.5, tau_ms=8000, dead_ms=1000, drop=30, load="Door"),
           transmitter("tt", "Oven temperature", "TempRaw", 30, 200, 0, 200, "°C", source="@oven.pv"),
           wheel("sp", "Set point, °C", "TempSP", 300, 30, 3, 120),
           trend("trend", "Trend", OT_PENS, 300, 110, 0, 200, 60)], width=640, height=420),
    challenge("u9.oven-tune", "Retune an oscillating loop",
              "This oven's loop swings and never settles. Retune it: change only KP, TI and TD in the PID box. From a cold start the "
              "temperature must settle within 3 °C of the set point within 40 s and never go more than 10 °C over it; when the door is "
              "opened it must come back within 3 °C within 30 s.",
              "m9-oven-tune",
              [scenario("Start-up to 120 °C", 60.0, [],
                        [expect(60.0, "@oven.pv", 120.0, "After 60 s the oven should be at 120 °C.", 3.0)],
                        invariants=[stays("@oven.pv", None, 130, 0, "The temperature must never go more than 10 °C over the 120 °C set point."),
                                    stays("@oven.pv", 117, 123, 40, "From 40 s the temperature should stay within 3 °C of 120.")],
                        hint="Watch the trend: if it swings, lower KP; if it creeps up slowly to the set point, shorten TI a little. The oven's own time constant is about 8 s."),
               scenario("The door opens at 60 s", 100.0, [turn("oven", 60.0, True)],
                        [expect(100.0, "@oven.pv", 120.0, "With the door open the loop should still hold 120 °C.", 3.0)],
                        invariants=[stays("@oven.pv", 117, 123, 90, "Within 30 s of the door opening the temperature should be back within 3 °C.")]),
               scenario("A set point of 80 °C", 60.0, [setv("sp", 0, 80)], [], hidden=True,
                        invariants=[stays("@oven.pv", None, 90, 0, ""), stays("@oven.pv", 77, 83, 40, "")])],
              ["A loop that swings has too much gain, or an integral that acts too fast, or both.",
               "Halve KP and make TI about the oven's time constant (8 s), then check again.",
               "KP between 1.5 and 2.5 with TI between T#6s and T#10s works for this oven."],
              constraints={"requiredInstructions": ["PID"]}, start="programs/m9-oven-tune-mistake.json"),
    [("Works", "programs/m9-oven-tune.json", oven("Retune an oscillating loop (works)", {"KP": "2.0", "TI": "T#8s"}),
      "KP 2 and TI 8 s, the oven's own time constant: it rises quickly and settles without overshooting; with the door open it dips and comes back."),
     ("A common mistake", "programs/m9-oven-tune-mistake.json", oven("Retune an oscillating loop (as given)", {"KP": "7.0", "TI": "T#1s"}),
      "KP 7 and TI 1 s: far too much gain and an integral far faster than the oven. It swings above and below the set point and never settles.")])

# ===================================================================================================================
# Module 10: Structured Text and function blocks
# ===================================================================================================================

ST = {"language": "st"}

# ---- 10.1 example: a ventilation fan in ST and in ladder -------------------------------------------------------------
FAN_TAGS = [tag("AutoMode", io="input", comment="Mode switch: TRUE in Auto, FALSE in Hand"), tag("HandOn", io="input", comment="Hand switch: TRUE when On"),
            tag("RoomTemp", "INT", "input", "the room's temperature, °C"), tag("Fan", io="output"), tag("FanLight", io="output")]
machine(
    scene("m10-vent-fan", "Ventilation fan",
          "A ventilation fan with a Hand/Auto switch: in Hand, the Hand switch runs it; in Auto, it runs when the room is above 26 °C.",
          [sel("mode", "Mode", "AutoMode", ["Hand", "Auto"], 20, 20, on=True),
           sel("hand", "Hand switch", "HandOn", ["Off", "On"], 20, 100),
           wheel("temp", "Room temperature, °C", "RoomTemp", 20, 190, 2, 22),
           motor("fan", "Fan", "Fan", 330, 40),
           lamp("light", "Fan on", "FanLight", 330, 180)], height=300),
    challenge("u10.fan-st", "A fan in Structured Text",
              "In Auto the fan runs while the room is above 26 °C; in Hand it runs while the Hand switch is On. Fan on is lit while the fan runs.",
              "m10-vent-fan",
              [scenario("Auto: warm runs it, cool stops it", 1.0, [setv("temp", 0, 28), setv("temp", 0.5, 24)],
                        [expect(0.3, "Fan", True, "In Auto at 28 °C the fan should run."), expect(0.8, "Fan", False, "In Auto at 24 °C it should stop.")]),
               scenario("Auto ignores the Hand switch", 1.0, [turn("hand", 0, True), setv("temp", 0, 20)],
                        [expect(0.3, "Fan", False, "In Auto the Hand switch does nothing: at 20 °C the fan stays off.")]),
               scenario("Hand: the Hand switch runs it", 1.0, [turn("mode", 0, False), turn("hand", 0.2, True), turn("hand", 0.6, False)],
                        [expect(0.4, "Fan", True, "In Hand, the Hand switch On runs the fan."), expect(0.8, "Fan", False, "Hand switch Off: the fan stops.")])],
              ["Fan := (AutoMode AND RoomTemp > 26) OR (NOT AutoMode AND HandOn);"]),
    [("Works (Structured Text)", "programs/m10-fan-st.json", st("A fan in Structured Text (works)", FAN_TAGS, """
(* In Auto: the temperature decides. In Hand: the Hand switch decides. *)
Fan := (AutoMode AND RoomTemp > 26) OR (NOT AutoMode AND HandOn);
FanLight := Fan;
"""), "One line says what the two rungs say: each pair of brackets is one branch."),
     ("A common mistake", "programs/m10-fan-st-mistake.json", st("A fan in Structured Text (a common mistake)", FAN_TAGS, """
(* The Hand switch is not tied to Hand mode. *)
Fan := (AutoMode AND RoomTemp > 26) OR HandOn;
FanLight := Fan;
"""), "HandOn is not ANDed with Hand mode, so in Auto the Hand switch still runs the fan."),
     ("The same in ladder", "programs/m10-fan-ladder.json", ladder("A fan in ladder", FAN_TAGS,
        [rung("Auto and warm, OR Hand and the Hand switch.", parallel(series(no("AutoMode"), box("GT", IN1="RoomTemp", IN2="26")), series(nc("AutoMode"), no("HandOn"))), coil("Fan")),
         rung("The light follows the fan.", no("Fan"), coil("FanLight"))]),
      "The same logic as rungs: each branch of the parallel is one bracket of the Structured Text.")])

# ---- 10.1 exercise: a mixer in ST ----------------------------------------------------------------------------------------
MIXER_TAGS = [tag("StartPB", io="input", comment="Start button: TRUE while pressed"), tag("StopPB", io="input", comment="Stop button, wired normally closed: TRUE until pressed"),
              tag("LidOpen", io="input", comment="Lid switch: TRUE while the lid is open"), tag("Mixer", io="output"), tag("RunLight", io="output"), tag("LidLight", io="output")]
machine(
    scene("m10-mixer", "Batch mixer",
          "A mixer with Start and Stop buttons (Stop wired normally closed), a lid switch, and two lights.",
          [pb("start", "Start", "StartPB", 20, 20), pb("stop", "Stop", "StopPB", 20, 110, "red", nclosed=True),
           sel("lid", "Lid", "LidOpen", ["Shut", "Open"], 20, 210),
           motor("mixer", "Mixer", "Mixer", 330, 40),
           lamp("run", "Running", "RunLight", 330, 170), lamp("lidlight", "Lid open", "LidLight", 330, 240, "amber")], height=320),
    challenge("u10.mixer-st", "A mixer in Structured Text",
              "Write it in Structured Text. Start runs the mixer, and it keeps running after Start is let go; Stop (wired normally closed) "
              "stops it. It must not run while the lid is open, and opening the lid stops it: shutting the lid again does not restart it. "
              "Running is lit while the mixer runs; Lid open while the lid is open.",
              "m10-mixer",
              [scenario("Start, then it keeps running", 1.0, press("start", 0.1, 0.3),
                        [expect(0.4, "Mixer", True, "Start pressed: the mixer should run."), expect(0.8, "Mixer", True, "Start let go: it keeps running (a seal-in)."),
                         expect(0.8, "RunLight", True, "Running should be lit.")]),
               scenario("Stop stops it", 1.2, press("start", 0.1, 0.3) + press("stop", 0.6, 0.8),
                        [expect(0.7, "Mixer", False, "Stop pressed: the mixer should stop."), expect(1.0, "Mixer", False, "It stays stopped.")]),
               scenario("Opening the lid stops it for good", 1.5, press("start", 0.1, 0.3) + turn("lid", 0.6, True) + turn("lid", 0.9, False),
                        [expect(0.7, "Mixer", False, "The lid opened: the mixer should stop."), expect(0.7, "LidLight", True, "Lid open should be lit."),
                         expect(1.2, "Mixer", False, "Shutting the lid does not restart it.")]),
               scenario("Start with the lid open", 1.0, turn("lid", 0, True) + press("start", 0.2, 0.4), [expect(0.3, "Mixer", False, "")], hidden=True)],
              ["One line can do the whole seal-in: Mixer := (StartPB OR Mixer) AND StopPB AND …;",
               "NOT LidOpen is TRUE while the lid is shut."],
              constraints=ST, start="programs/m10-mixer-start.json"),
    [("Works", "programs/m10-mixer-st.json", st("A mixer in Structured Text (works)", MIXER_TAGS, """
(* The seal-in, the Stop button and the lid in one line. *)
Mixer := (StartPB OR Mixer) AND StopPB AND NOT LidOpen;
RunLight := Mixer;
LidLight := LidOpen;
"""), "The seal-in in one line: Mixer stays TRUE through its own value until Stop or the lid breaks it."),
     ("A common mistake", "programs/m10-mixer-st-mistake.json", st("A mixer in Structured Text (a common mistake)", MIXER_TAGS, """
Mixer := StartPB AND StopPB AND NOT LidOpen;
RunLight := Mixer;
LidLight := LidOpen;
"""), "No seal-in: Mixer is TRUE only while Start is held.")])
write("programs/m10-mixer-start.json", st("My program: the mixer", MIXER_TAGS, """
(* My program, in Structured Text. The machine's tags are declared already:
   StartPB, StopPB (TRUE until pressed) and LidOpen are inputs;
   Mixer, RunLight and LidLight are outputs.
   Write one line for each output, such as  RunLight := Mixer;  *)

"""))

# ---- 10.2 example: sorting parcels by weight with CASE ---------------------------------------------------------------------
PARCEL_TAGS = [tag("Weight", "INT", "input", "the parcel's weight, kg (0: no parcel)"), tag("ChuteA", io="output"), tag("ChuteB", io="output"), tag("ChuteC", io="output")]
machine(
    scene("m10-parcel-sort", "Parcel sorter",
          "A scale weighs each parcel; three lights say which chute it goes down.",
          [wheel("weight", "Parcel weight, kg", "Weight", 20, 30, 2, 0),
           lamp("a", "Chute A (1 to 4 kg)", "ChuteA", 300, 20), lamp("b", "Chute B (5 to 19 kg)", "ChuteB", 300, 100), lamp("c", "Chute C (20 kg and over)", "ChuteC", 300, 180)],
          height=260),
    challenge("u10.parcel-sort", "Choose a chute with CASE",
              "Exactly one chute light is lit for a parcel: A for 1 to 4 kg, B for 5 to 19 kg, C for 20 kg and over; none at 0 (no parcel).",
              "m10-parcel-sort",
              [scenario("A light parcel, then a heavier one", 1.0, setv("weight", 0, 3) + setv("weight", 0.5, 12),
                        [expect(0.3, "ChuteA", True, "3 kg goes down chute A."),
                         expect(0.8, "ChuteB", True, "12 kg goes down chute B."),
                         expect(0.8, "ChuteA", False, "Only one chute at a time: A should be off now.")]),
               scenario("Heavy, then no parcel", 1.0, setv("weight", 0, 25) + setv("weight", 0.5, 0),
                        [expect(0.3, "ChuteC", True, "25 kg goes down chute C."), expect(0.8, "ChuteC", False, "No parcel: no chute.")])],
              ["Set every chute FALSE first, then let CASE turn one on."]),
    [("Works (Structured Text)", "programs/m10-parcel-sort.json", st("Choose a chute with CASE (works)", PARCEL_TAGS, """
(* Every output to FALSE first: then exactly one is turned on below. *)
ChuteA := FALSE;
ChuteB := FALSE;
ChuteC := FALSE;
CASE Weight OF
    1..4:   ChuteA := TRUE;
    5..19:  ChuteB := TRUE;
ELSE
    IF Weight >= 20 THEN
        ChuteC := TRUE;
    END_IF;
END_CASE;
"""), "Clear all three, then CASE turns one on. Weight 0 matches no choice and is under 20, so nothing lights."),
     ("A common mistake", "programs/m10-parcel-sort-mistake.json", st("Choose a chute with CASE (a common mistake)", PARCEL_TAGS, """
(* No clearing first: an output set TRUE here stays TRUE. *)
CASE Weight OF
    1..4:   ChuteA := TRUE;
    5..19:  ChuteB := TRUE;
ELSE
    IF Weight >= 20 THEN
        ChuteC := TRUE;
    END_IF;
END_CASE;
"""), "Nothing ever sets a chute back to FALSE: an assignment in a CASE or IF keeps its value when the branch stops running. After a 3 kg parcel, chute A stays lit for ever.")])

# ---- 10.2 exercise: a fan's speed from the temperature, on a drive ---------------------------------------------------------
FS_TAGS = [tag("Temp", "INT", "input", "the temperature, °C"), tag("FanRun", io="output", comment="runs the fan's drive"),
           tag("FanSpeed", "REAL", "output", "the drive's speed reference, Hz")]
machine(
    scene("m10-fan-speed", "Cooling fan on a drive",
          "A cooling fan on a variable-frequency drive. The temperature is set on a thumbwheel; the drive ramps the fan to the speed the PLC asks for.",
          [wheel("temp", "Temperature, °C", "Temp", 20, 30, 2, 20),
           {"type": "vfd", "id": "fan", "label": "Fan drive", "runTag": "FanRun", "speedRefTag": "FanSpeed", "accelSeconds": 3, "decelSeconds": 3, "x": 250, "y": 40}],
          width=560, height=260),
    challenge("u10.fan-speed", "Fan speed with IF and ELSIF",
              "Write it in Structured Text. Below 25 °C the fan is off: FanSpeed 0.0. From 25 to 29 °C: 20 Hz. From 30 to 34 °C: 40 Hz. "
              "At 35 °C and above: 60 Hz. FanRun is TRUE whenever FanSpeed is above 0.",
              "m10-fan-speed",
              [scenario("Cool, then warm", 1.0, setv("temp", 0, 20) + setv("temp", 0.5, 27),
                        [expect(0.3, "FanSpeed", 0.0, "Below 25 °C the fan is off."), expect(0.3, "FanRun", False, "No speed, no run."),
                         expect(0.8, "FanSpeed", 20.0, "At 27 °C: 20 Hz."), expect(0.8, "FanRun", True, "A speed above 0 runs the fan.")]),
               scenario("Warmer: 40 Hz", 1.0, setv("temp", 0, 32), [expect(0.3, "FanSpeed", 40.0, "At 32 °C: 40 Hz.")]),
               scenario("Hot: full speed", 4.0, setv("temp", 0, 38),
                        [expect(0.3, "FanSpeed", 60.0, "At 38 °C: 60 Hz."), expect(3.8, "@fan.frequency", 60.0, "The drive should have ramped the fan to 60 Hz.", 0.1)]),
               scenario("On the boundaries", 1.5, setv("temp", 0, 25) + setv("temp", 0.5, 30) + setv("temp", 1.0, 35),
                        [expect(0.3, "FanSpeed", 20.0, ""), expect(0.8, "FanSpeed", 40.0, ""), expect(1.3, "FanSpeed", 60.0, "")], hidden=True)],
              ["Test the highest band first: IF Temp >= 35 THEN … ELSIF Temp >= 30 THEN …",
               "FanRun := FanSpeed > 0.0;"],
              constraints=ST, start="programs/m10-fan-speed-start.json"),
    [("Works", "programs/m10-fan-speed.json", st("Fan speed with IF and ELSIF (works)", FS_TAGS, """
(* The first true condition wins, so the highest band is tested first. *)
IF Temp >= 35 THEN
    FanSpeed := 60.0;
ELSIF Temp >= 30 THEN
    FanSpeed := 40.0;
ELSIF Temp >= 25 THEN
    FanSpeed := 20.0;
ELSE
    FanSpeed := 0.0;
END_IF;
FanRun := FanSpeed > 0.0;
"""), "ELSIF tests each band in turn from the top; the first that is TRUE sets the speed and the rest are skipped."),
     ("A common mistake", "programs/m10-fan-speed-mistake.json", st("Fan speed with IF and ELSIF (a common mistake)", FS_TAGS, """
IF Temp >= 25 THEN
    FanSpeed := 20.0;
ELSIF Temp >= 30 THEN
    FanSpeed := 40.0;
ELSIF Temp >= 35 THEN
    FanSpeed := 60.0;
ELSE
    FanSpeed := 0.0;
END_IF;
FanRun := FanSpeed > 0.0;
"""), "The lowest band is tested first: 32 °C is also >= 25, so the first branch wins and the fan never goes above 20 Hz.")])
write("programs/m10-fan-speed-start.json", st("My program: the fan's speed", FS_TAGS, """
(* My program, in Structured Text. The tags are declared already:
   Temp (an INT input, °C); FanRun (BOOL) and FanSpeed (REAL, Hz) are outputs.
   Choose FanSpeed with IF ... ELSIF ... ELSE ... END_IF; then set FanRun. *)

"""))

# ---- 10.3 example: a hand dryer's run-on in ST, and the timer-inside-IF trap --------------------------------------------------
DRYER_ST_TAGS = [tag("Hands", io="input", comment="the sensor under the dryer: TRUE while hands are there"), tag("DryerFan", io="output"), tag("HeatLamp", io="output"), tag("RunOn", "TOF")]
machine(
    scene("m10-hand-dryer", "Hand dryer",
          "A hand dryer: a sensor sees hands; the fan runs while they are there and for 3 s after; the heater only while they are there.",
          [pb("hands", "Hands under the dryer", "Hands", 20, 30), motor("fan", "Dryer fan", "DryerFan", 300, 30), lamp("heat", "Heater", "HeatLamp", 300, 160, "amber")],
          height=260),
    challenge("u10.hand-dryer", "A run-on timer in Structured Text",
              "The fan runs while hands are under the dryer and for 3 s after they leave; the heater is on only while hands are there.",
              "m10-hand-dryer",
              [scenario("The fan runs on for 3 s", 5.0, press("hands", 0.2, 1.0),
                        [expect(0.5, "DryerFan", True, "Hands under the dryer: the fan runs."), expect(0.5, "HeatLamp", True, "And the heater is on."),
                         expect(1.2, "HeatLamp", False, "Hands gone: the heater goes off at once."),
                         expect(3.5, "DryerFan", True, "The fan runs on for 3 s after the hands leave."),
                         expect(4.5, "DryerFan", False, "3 s after the hands left, the fan stops.")])],
              ["Call the TOF on every scan: RunOn(IN := Hands, PT := T#3s);"]),
    [("Works (Structured Text)", "programs/m10-hand-dryer.json", st("A run-on timer in Structured Text (works)", DRYER_ST_TAGS, """
(* Call the timer on every scan, with IN as its condition. *)
RunOn(IN := Hands, PT := T#3s);
DryerFan := RunOn.Q;
HeatLamp := Hands;
"""), "The TOF is called on every scan, so it sees IN go FALSE and times the 3 s run-on."),
     ("A common mistake", "programs/m10-hand-dryer-mistake.json", st("A run-on timer in Structured Text (a common mistake)", DRYER_ST_TAGS, """
(* The timer is called only while hands are there. *)
IF Hands THEN
    RunOn(IN := Hands, PT := T#3s);
END_IF;
DryerFan := RunOn.Q;
HeatLamp := Hands;
"""), "The timer is called only inside the IF: once the hands leave, it is never called again, never sees IN go FALSE, and the fan runs for ever."),
     ("The same in ladder", "programs/m10-hand-dryer-ladder.json", ladder("A run-on timer in ladder", DRYER_ST_TAGS,
        [rung("The off-delay timer.", no("Hands"), box("TOF", "RunOn", PT="T#3s"), coil("DryerFan")),
         rung("The heater.", no("Hands"), coil("HeatLamp"))]),
      "On a rung the timer is solved on every scan whatever its power, which is why ladder never has this trap.")])

# ---- 10.3 exercise: counting boxes with CTU in ST ---------------------------------------------------------------------------
BOX_TAGS = [tag("StartPB", io="input", comment="TRUE while pressed"), tag("StopPB", io="input", comment="wired normally closed: TRUE until pressed"),
            tag("ResetPB", io="input", comment="TRUE while pressed"), tag("BoxEye", io="input", comment="the box sensor: TRUE while a box is in front of it"),
            tag("Conveyor", io="output"), tag("BatchFull", io="output"), tag("BoxCount", "INT", "output", "display: boxes so far")]
machine(
    scene("m10-box-count", "Box counting conveyor",
          "A conveyor with Start, Stop and Reset buttons, a box sensor (its button stands for a box passing), a count display and a Batch full light.",
          [pb("start", "Start", "StartPB", 20, 20), pb("stop", "Stop", "StopPB", 20, 110, "red", nclosed=True), pb("reset", "Reset", "ResetPB", 20, 200, "amber"),
           pb("eye", "Box passes the sensor", "BoxEye", 170, 200, "black"),
           motor("conv", "Conveyor", "Conveyor", 330, 30), display("count", "Boxes", "BoxCount", 330, 140, 2), lamp("full", "Batch full", "BatchFull", 330, 230)],
          width=520, height=320),
    challenge("u10.box-count", "Count boxes in Structured Text",
              "Write it in Structured Text. Start and Stop run the conveyor (a seal-in; Stop is wired normally closed). Count each box with an "
              "up counter (a CTU, instance Boxes) with a preset of 6, and show the count on the display. When the 6th box passes, the conveyor "
              "stops and Batch full lights; Start cannot run it until Reset is pressed. Reset sets the count back to 0.",
              "m10-box-count",
              [scenario("Six boxes stop the conveyor", 3.5,
                        press("start", 0.1, 0.2) + [e for k in range(6) for e in press("eye", 0.4 + 0.3 * k, 0.5 + 0.3 * k)] + press("start", 2.8, 2.9),
                        [expect(0.3, "Conveyor", True, "Start pressed: the conveyor runs."),
                         expect(0.9, "BoxCount", 2, "Two boxes have passed: the display shows 2."),
                         expect(0.9, "Conveyor", True, "Fewer than 6: it keeps running."),
                         expect(2.1, "BatchFull", True, "The 6th box: Batch full should light."),
                         expect(2.1, "Conveyor", False, "The 6th box stops the conveyor."),
                         expect(3.1, "Conveyor", False, "Start cannot run it until Reset.")]),
               scenario("Reset starts a new batch", 4.0,
                        press("start", 0.1, 0.2) + [e for k in range(6) for e in press("eye", 0.4 + 0.3 * k, 0.5 + 0.3 * k)] + press("reset", 2.3, 2.5) + press("start", 2.8, 2.9),
                        [expect(2.6, "BoxCount", 0, "Reset sets the count back to 0."), expect(2.6, "BatchFull", False, "And clears Batch full."),
                         expect(3.1, "Conveyor", True, "After Reset, Start runs the conveyor again.")])],
              ["Call the counter on every scan: Boxes(CU := BoxEye, R := ResetPB, PV := 6);",
               "Its Q is TRUE from the 6th box; its CV is the count.",
               "Conveyor := (StartPB OR Conveyor) AND StopPB AND NOT Boxes.Q;"],
              constraints={"language": "st", "requiredInstructions": ["CTU"]}, start="programs/m10-box-count-start.json"),
    [("Works", "programs/m10-box-count.json", st("Count boxes in Structured Text (works)", BOX_TAGS + [tag("Boxes", "CTU")], """
(* The counter, called on every scan: it counts each FALSE-to-TRUE of BoxEye. *)
Boxes(CU := BoxEye, R := ResetPB, PV := 6);
BatchFull := Boxes.Q;
BoxCount := Boxes.CV;
(* The seal-in, broken by Stop or a full batch. *)
Conveyor := (StartPB OR Conveyor) AND StopPB AND NOT BatchFull;
"""), "The CTU counts each box once; its Q stops the conveyor and lights Batch full until Reset clears it."),
     ("A common mistake", "programs/m10-box-count-mistake.json", st("Count boxes in Structured Text (a common mistake)", BOX_TAGS + [tag("Boxes", "CTU")], """
(* The counter's reset is left out. *)
Boxes(CU := BoxEye, PV := 6);
BatchFull := Boxes.Q;
BoxCount := Boxes.CV;
Conveyor := (StartPB OR Conveyor) AND StopPB AND NOT BatchFull;
"""), "R is left out of the call, so Reset does nothing: the count stays at 6 and the conveyor can never run again.")])
write("programs/m10-box-count-start.json", st("My program: the box counter", BOX_TAGS + [tag("Boxes", "CTU", comment="the up counter: call it on every scan")], """
(* My program, in Structured Text. The tags are declared already, and Boxes is a CTU.
   Call the counter on every scan:   Boxes(CU := …, R := …, PV := 6);
   then use Boxes.Q and Boxes.CV. *)

"""))

# ---- 10.4 exercise: the hopper's load cells, with a FOR loop -----------------------------------------------------------------
HOP_TAGS = [tag(f"Cell{i}", "INT", "input", f"load cell {i}, kg") for i in range(1, 5)] + \
           [tag("TotalKg", "INT", "output", "display: the total, kg"), tag("MaxKg", "INT", "output", "display: the heaviest cell, kg"), tag("Uneven", io="output")]
HOP_VARS = """VAR
    Cells : ARRAY[1..4] OF INT;   (* the four cells, copied in *)
    i : INT;                      (* the loop's counter *)
    Sum, Heaviest, Lightest : INT;
END_VAR
"""
machine(
    scene("m10-hopper", "Hopper on four load cells",
          "A hopper stands on four load cells; each is set on a thumbwheel. Two displays show the total and the heaviest cell; a light warns of an uneven load.",
          [wheel("c1", "Load cell 1, kg", "Cell1", 20, 20, 3, 100), wheel("c2", "Load cell 2, kg", "Cell2", 20, 90, 3, 120),
           wheel("c3", "Load cell 3, kg", "Cell3", 20, 160, 3, 110), wheel("c4", "Load cell 4, kg", "Cell4", 20, 230, 3, 90),
           display("total", "Total, kg", "TotalKg", 300, 20, 4), display("max", "Heaviest cell, kg", "MaxKg", 300, 110, 3),
           lamp("uneven", "Uneven load", "Uneven", 300, 200, "amber")], height=320),
    challenge("u10.hopper-weights", "Load cells with a FOR loop",
              "Write it in Structured Text. Copy the four load cells into the array Cells (declared for you, elements 1 to 4), then go "
              "through it with a FOR loop to find the total, the heaviest cell and the lightest. Show the total on TotalKg and the heaviest "
              "on MaxKg. Light Uneven load when the heaviest cell is more than 50 kg above the lightest.",
              "m10-hopper",
              [scenario("An even load", 0.5, [],
                        [expect(0.2, "TotalKg", 420, "100 + 120 + 110 + 90 = 420 kg."), expect(0.2, "MaxKg", 120, "The heaviest cell is 120 kg."),
                         expect(0.2, "Uneven", False, "120 - 90 = 30 kg: not uneven.")]),
               scenario("One corner heavy", 0.8, setv("c3", 0.3, 200),
                        [expect(0.5, "TotalKg", 510, "100 + 120 + 200 + 90 = 510 kg."), expect(0.5, "MaxKg", 200, "Cell 3 is now the heaviest."),
                         expect(0.5, "Uneven", True, "200 - 90 = 110 kg: more than 50, so Uneven load should light.")]),
               scenario("The first cell is the heaviest", 0.8, setv("c1", 0, 300) + setv("c4", 0, 280),
                        [expect(0.5, "MaxKg", 300, ""), expect(0.5, "Uneven", True, "")], hidden=True)],
              ["Copy first: Cells[1] := Cell1; … Cells[4] := Cell4;",
               "Before the loop: Sum := 0; Heaviest := Cells[1]; Lightest := Cells[1];",
               "FOR i := 1 TO 4 DO … END_FOR;  The array's elements are 1 to 4: index 0 does not exist."],
              constraints=ST, start="programs/m10-hopper-start.json"),
    [("Works", "programs/m10-hopper.json", st("Load cells with a FOR loop (works)", HOP_TAGS, HOP_VARS + """
Cells[1] := Cell1;
Cells[2] := Cell2;
Cells[3] := Cell3;
Cells[4] := Cell4;
Sum := 0;
Heaviest := Cells[1];
Lightest := Cells[1];
FOR i := 1 TO 4 DO
    Sum := Sum + Cells[i];
    IF Cells[i] > Heaviest THEN Heaviest := Cells[i]; END_IF;
    IF Cells[i] < Lightest THEN Lightest := Cells[i]; END_IF;
END_FOR;
TotalKg := Sum;
MaxKg := Heaviest;
Uneven := Heaviest - Lightest > 50;
"""), "Copy the cells into the array, then one loop adds them up and keeps the heaviest and the lightest."),
     ("A common mistake", "programs/m10-hopper-mistake.json", st("Load cells with a FOR loop (a common mistake)", HOP_TAGS, HOP_VARS + """
Cells[1] := Cell1;
Cells[2] := Cell2;
Cells[3] := Cell3;
Cells[4] := Cell4;
Sum := 0;
Heaviest := Cells[1];
Lightest := Cells[1];
FOR i := 0 TO 4 DO
    Sum := Sum + Cells[i];
    IF Cells[i] > Heaviest THEN Heaviest := Cells[i]; END_IF;
    IF Cells[i] < Lightest THEN Lightest := Cells[i]; END_IF;
END_FOR;
TotalKg := Sum;
MaxKg := Heaviest;
Uneven := Heaviest - Lightest > 50;
"""), "The loop starts at 0, but Cells has elements 1 to 4: Cells[0] is outside the array, and the PLC stops with a fault on the first scan.")])
write("programs/m10-hopper-start.json", st("My program: the load cells", HOP_TAGS, HOP_VARS + """
(* My program, in Structured Text. Cell1 to Cell4 are INT inputs; TotalKg and MaxKg are INT outputs; Uneven a BOOL output.
   The variables above are declared for you. Copy the cells into Cells, then loop over it. *)

"""))

# ---- 10.5 exercise: one function block for two pumps ------------------------------------------------------------------------------
PUMP_TAGS = [tag("Start1", io="input"), tag("Stop1", io="input", comment="wired normally closed"), tag("Pump1Running", io="input", comment="pump 1's running feedback"),
             tag("Start2", io="input"), tag("Stop2", io="input", comment="wired normally closed"), tag("Pump2Running", io="input", comment="pump 2's running feedback"),
             tag("Pump1", io="output"), tag("Fault1", io="output"), tag("Pump2", io="output"), tag("Fault2", io="output")]
PUMP_FB_HEAD = """FUNCTION_BLOCK PumpControl
VAR_INPUT
    Start : BOOL;
    Stop : BOOL;       (* wired normally closed: TRUE until pressed *)
    Running : BOOL;    (* the motor's running feedback *)
END_VAR
VAR_OUTPUT
    Run : BOOL;
    Fault : BOOL;
END_VAR
VAR
    NoFeedback : TON;
END_VAR
"""
PUMP_BODY = """    (* No running feedback 2 s after Run: the motor did not start. *)
    NoFeedback(IN := Run AND NOT Running, PT := T#2s);
    IF NoFeedback.Q THEN
        Fault := TRUE;
    END_IF;
    (* Stop clears a fault. *)
    IF NOT Stop THEN
        Fault := FALSE;
    END_IF;
    Run := (Start OR Run) AND Stop AND NOT Fault;
"""
PUMP_MAIN = """
VAR
    P1, P2 : PumpControl;
END_VAR
P1(Start := Start1, Stop := Stop1, Running := Pump1Running, Run => Pump1, Fault => Fault1);
P2(Start := Start2, Stop := Stop2, Running := Pump2Running, Run => Pump2, Fault => Fault2);
"""
machine(
    scene("m10-two-pumps", "Two pumps",
          "Two pumps, each with Start and Stop buttons (Stop wired normally closed), running feedback (it comes 1 s after the motor is told to "
          "run) and a fault light.",
          [pb("start1", "Start 1", "Start1", 20, 20), pb("stop1", "Stop 1", "Stop1", 20, 110, "red", nclosed=True),
           motor("pump1", "Pump 1", "Pump1", 150, 30, running="Pump1Running", start_ms=1000), lamp("fault1", "Fault 1", "Fault1", 150, 140, "red"),
           pb("start2", "Start 2", "Start2", 330, 20), pb("stop2", "Stop 2", "Stop2", 330, 110, "red", nclosed=True),
           motor("pump2", "Pump 2", "Pump2", 460, 30, running="Pump2Running", start_ms=1000), lamp("fault2", "Fault 2", "Fault2", 460, 140, "red")],
          width=640, height=260),
    challenge("u10.two-pumps-fb", "One function block for two pumps",
              "Write it in Structured Text with one function block, PumpControl, used for both pumps. Its inputs: Start, Stop (wired normally "
              "closed) and Running (the motor's feedback); its outputs: Run (to the motor) and Fault. Run seals in on Start and drops on Stop "
              "or Fault. Fault comes on if the motor has not reported running 2 s after Run came on; it stops the pump and stays on until Stop "
              "is pressed. Declare two instances and call each one for its pump.",
              "m10-two-pumps",
              [scenario("Pump 1 starts and keeps running", 3.0, press("start1", 0.1, 0.3),
                        [expect(0.5, "Pump1", True, "Start 1 runs pump 1."), expect(2.8, "Pump1", True, "Its feedback came after 1 s: it keeps running."),
                         expect(2.8, "Fault1", False, "No fault."), expect(2.8, "Pump2", False, "Pump 2 is not told to run.")]),
               scenario("The pumps work on their own", 2.0, press("start1", 0.1, 0.3) + press("start2", 0.5, 0.7) + press("stop1", 1.2, 1.4),
                        [expect(1.0, "Pump2", True, "Start 2 runs pump 2."), expect(1.5, "Pump1", False, "Stop 1 stops pump 1."),
                         expect(1.5, "Pump2", True, "Stop 1 does not stop pump 2.")]),
               scenario("Pump 2's motor does not start", 4.5, press("start2", 0.1, 0.3) + press("stop2", 3.5, 3.7),
                        [expect(1.5, "Fault2", False, "Not yet: it has 2 s to report running."),
                         expect(2.6, "Fault2", True, "No feedback 2 s after the start: Fault 2 should light."),
                         expect(2.6, "Pump2", False, "A fault stops the pump."),
                         expect(3.3, "Fault2", True, "The fault stays on until Stop 2 is pressed."),
                         expect(3.9, "Fault2", False, "Stop 2 clears the fault.")], faults=["Pump2:failed"]),
               scenario("A fault does not stop the other pump", 3.0, press("start1", 0.1, 0.3) + press("start2", 0.1, 0.3),
                        [expect(2.8, "Pump2", True, ""), expect(2.8, "Fault1", True, "")], hidden=True, faults=["Pump1:failed"])],
              ["Write the block once, between FUNCTION_BLOCK and END_FUNCTION_BLOCK, using only its own variables.",
               "Inside: NoFeedback(IN := Run AND NOT Running, PT := T#2s); IF NoFeedback.Q THEN Fault := TRUE; END_IF;",
               "Then two instances in VAR (P1, P2 : PumpControl;) and a call for each pump."],
              constraints={"language": "st", "requiredInstructions": ["PumpControl"]}, start="programs/m10-two-pumps-start.json"),
    [("Works", "programs/m10-two-pumps.json", st("One function block for two pumps (works)", PUMP_TAGS,
        PUMP_FB_HEAD + PUMP_BODY + "END_FUNCTION_BLOCK\n" + PUMP_MAIN),
      "The block holds one pump's logic and its own timer; P1 and P2 are two instances, each with its own Run, Fault and timer."),
     ("A common mistake", "programs/m10-two-pumps-mistake.json", st("One function block for two pumps (a common mistake)", PUMP_TAGS,
        PUMP_FB_HEAD + """    NoFeedback(IN := Run AND NOT Running, PT := T#2s);
    (* The fault follows the timer instead of being kept. *)
    Fault := NoFeedback.Q;
    Run := (Start OR Run) AND Stop AND NOT Fault;
END_FUNCTION_BLOCK
""" + PUMP_MAIN),
      "Fault follows the timer: the moment the fault stops the pump, the timer resets and the fault clears, so the operator never sees it.")])
write("programs/m10-two-pumps-start.json", st("My program: two pumps", PUMP_TAGS, PUMP_FB_HEAD + """    (* Write the block's logic here, using only its own variables. *)

END_FUNCTION_BLOCK

VAR
    (* Declare an instance for each pump here, such as   P1 : PumpControl;   *)
END_VAR

(* Call each instance for its pump, such as
   P1(Start := Start1, Stop := Stop1, Running := Pump1Running, Run => Pump1, Fault => Fault1); *)
"""))

# ===================================================================================================================
# Module 12: industrial systems
# ===================================================================================================================

HMI_STATES = lambda states: [{"value": v, "text": t, "style": s} for v, t, s in states]

# ---- 12.1 example: a compressor's status for the HMI ---------------------------------------------------------------------------
COMP_TAGS = [tag("StartPB", io="input"), tag("StopPB", io="input", comment="wired normally closed"), tag("PressureOk", io="input", comment="pressure switch: TRUE at full pressure"),
             tag("Compressor", io="output"), tag("CompStatus", "INT", "output", "HMI status: 0 Off, 1 Loading, 2 Unloaded")]
machine(
    scene("m12-compressor", "Air compressor with an HMI",
          "An air compressor with Start and Stop, a pressure switch, and an HMI message showing its state.",
          [pb("start", "Start", "StartPB", 20, 20), pb("stop", "Stop", "StopPB", 20, 110, "red", nclosed=True),
           sel("pressure", "Pressure switch", "PressureOk", ["Low", "Full"], 20, 210),
           motor("comp", "Compressor", "Compressor", 300, 20),
           {"type": "hmiIndicator", "id": "status", "label": "Compressor status", "tag": "CompStatus", "x": 260, "y": 150,
            "states": HMI_STATES([(0, "Off", "normal"), (1, "Running: loading", "running"), (2, "Running: unloaded (full pressure)", "normal")])}],
          width=540, height=300),
    challenge("u12.compressor-hmi", "A status code for the HMI",
              "CompStatus tells the HMI what to show: 0 Off; 1 Running and loading (pressure low); 2 Running and unloaded (full pressure).",
              "m12-compressor",
              [scenario("Off, loading, unloaded", 1.5, press("start", 0.2, 0.4) + turn("pressure", 0.9, True),
                        [expect(0.1, "CompStatus", 0, "Before Start: Off (0)."), expect(0.6, "CompStatus", 1, "Running with low pressure: Loading (1)."),
                         expect(1.2, "CompStatus", 2, "At full pressure: Unloaded (2).")])],
              ["Write the default first, then the cases that change it: the last rung to write a tag wins."]),
    [("Works", "programs/m12-compressor-hmi.json", ladder("A status code for the HMI (works)", COMP_TAGS,
        [rung("The compressor: a seal-in.", parallel(no("StartPB"), no("Compressor")), no("StopPB"), coil("Compressor")),
         rung("The default: Off.", box("MOVE", IN="0", OUT="CompStatus")),
         rung("Running, low pressure: Loading.", no("Compressor"), nc("PressureOk"), box("MOVE", IN="1", OUT="CompStatus")),
         rung("Running, full pressure: Unloaded.", no("Compressor"), no("PressureOk"), box("MOVE", IN="2", OUT="CompStatus"))]),
      "The default is written first; the rungs after it overwrite it when they apply. The HMI turns each number into its words."),
     ("A common mistake", "programs/m12-compressor-hmi-mistake.json", ladder("A status code for the HMI (a common mistake)", COMP_TAGS,
        [rung("The compressor: a seal-in.", parallel(no("StartPB"), no("Compressor")), no("StopPB"), coil("Compressor")),
         rung("Running, low pressure: Loading.", no("Compressor"), nc("PressureOk"), box("MOVE", IN="1", OUT="CompStatus")),
         rung("Running, full pressure: Unloaded.", no("Compressor"), no("PressureOk"), box("MOVE", IN="2", OUT="CompStatus")),
         rung("The default: Off, written last.", box("MOVE", IN="0", OUT="CompStatus"))]),
      "The default is written last, so it overwrites everything before it: the HMI always says Off.")])

# ---- 12.1 exercise: a pump's status for the HMI, with failure to start ---------------------------------------------------------
PH_TAGS = [tag("StartPB", io="input", comment="HMI Start button: TRUE while touched"), tag("StopPB", io="input", comment="HMI Stop button: TRUE while touched"),
           tag("ResetPB", io="input", comment="HMI Reset fault button"), tag("PumpRunning", io="input", comment="the pump's running feedback"),
           tag("PumpRun", io="output"), tag("PumpStatus", "INT", "output", "HMI status: 0 Stopped, 1 Starting, 2 Running, 3 Failed to start")]
machine(
    scene("m12-pump-hmi", "Pump with an HMI",
          "A pump started and stopped from an HMI's touch buttons. Its running feedback comes 1.5 s after it is told to run. The HMI shows "
          "the message for the status number the PLC sends.",
          [pb("start", "Start (HMI)", "StartPB", 20, 20), pb("stop", "Stop (HMI)", "StopPB", 20, 110, "black"), pb("reset", "Reset fault (HMI)", "ResetPB", 20, 200, "amber"),
           motor("pump", "Pump", "PumpRun", 320, 20, running="PumpRunning", start_ms=1500),
           {"type": "hmiIndicator", "id": "status", "label": "Pump status", "tag": "PumpStatus", "x": 260, "y": 150, "width": 240,
            "states": HMI_STATES([(0, "Stopped", "normal"), (1, "Starting…", "normal"), (2, "Running", "running"), (3, "FAILED: no running feedback. Press Reset fault", "alarm")])}],
          width=540, height=320),
    challenge("u12.pump-hmi", "Pump status for the HMI",
              "The HMI's Start and Stop buttons are TRUE while touched. Start runs the pump (a seal-in); Stop stops it. PumpStatus tells the "
              "HMI what to show: 0 Stopped; 1 Starting (told to run, no running feedback yet); 2 Running (feedback on); 3 Failed (no running "
              "feedback for 3 s while the pump is told to run: it did not start, or its feedback was lost). A failure stops the pump, and 3 stays "
              "until Reset fault is touched.",
              "m12-pump-hmi",
              [scenario("Stopped, starting, running, stopped", 3.5, press("start", 0.2, 0.4) + press("stop", 2.8, 3.0),
                        [expect(0.1, "PumpStatus", 0, "Before Start: Stopped (0)."),
                         expect(0.6, "PumpStatus", 1, "Told to run, no feedback yet: Starting (1)."),
                         expect(2.2, "PumpStatus", 2, "The feedback came at 1.5 s: Running (2)."),
                         expect(3.2, "PumpStatus", 0, "Stop: Stopped (0).")]),
               scenario("The pump fails to start", 5.0, press("start", 0.2, 0.4) + press("reset", 4.2, 4.4),
                        [expect(2.0, "PumpStatus", 1, "No feedback yet, but under 3 s: still Starting."),
                         expect(3.4, "PumpStatus", 3, "No feedback 3 s after the start: Failed to start (3)."),
                         expect(3.4, "PumpRun", False, "A failed start stops the pump."),
                         expect(4.0, "PumpStatus", 3, "It stays until Reset fault."),
                         expect(4.6, "PumpStatus", 0, "Reset fault: Stopped (0).")], faults=["PumpRun:failed"]),
               scenario("No start while failed", 5.0, press("start", 0.2, 0.4) + press("start", 3.8, 4.0),
                        [expect(4.2, "PumpRun", False, "")], hidden=True, faults=["PumpRun:failed"])],
              ["A TON timing PumpRun AND NOT PumpRunning, 3 s: its Q sets a memory bit, Failed. Reset fault resets it.",
               "The seal-in: (StartPB OR PumpRun) AND NOT StopPB AND NOT Failed.",
               "Then the status: MOVE 0 first, then MOVE 1, 2 and 3 on rungs that need their conditions, the most important last."]),
    [("Works", "programs/m12-pump-hmi.json", ladder("Pump status for the HMI (works)", PH_TAGS + [tag("Failed"), tag("StartTimer", "TON")],
        [rung("Told to run, no feedback for 3 s: failed to start.", no("PumpRun"), nc("PumpRunning"), box("TON", "StartTimer", PT="T#3s"), setc("Failed")),
         rung("Reset fault.", no("ResetPB"), rstc("Failed")),
         rung("The pump: a seal-in, stopped by Stop or a failure.", parallel(no("StartPB"), no("PumpRun")), nc("StopPB"), nc("Failed"), coil("PumpRun")),
         rung("Default: Stopped.", box("MOVE", IN="0", OUT="PumpStatus")),
         rung("Told to run, no feedback yet: Starting.", no("PumpRun"), nc("PumpRunning"), box("MOVE", IN="1", OUT="PumpStatus")),
         rung("Feedback: Running.", no("PumpRunning"), box("MOVE", IN="2", OUT="PumpStatus")),
         rung("Failed to start, last so it wins.", no("Failed"), box("MOVE", IN="3", OUT="PumpStatus"))]),
      "The default first, each state on its own rung after it, and the failure last so nothing hides it."),
     ("A common mistake", "programs/m12-pump-hmi-mistake.json", ladder("Pump status for the HMI (a common mistake)", PH_TAGS + [tag("Failed"), tag("StartTimer", "TON")],
        [rung("Told to run, no feedback for 3 s: failed to start.", no("PumpRun"), nc("PumpRunning"), box("TON", "StartTimer", PT="T#3s"), setc("Failed")),
         rung("Reset fault.", no("ResetPB"), rstc("Failed")),
         rung("The pump.", parallel(no("StartPB"), no("PumpRun")), nc("StopPB"), nc("Failed"), coil("PumpRun")),
         rung("Default: Stopped.", box("MOVE", IN="0", OUT="PumpStatus")),
         rung("Told to run: Running?", no("PumpRun"), box("MOVE", IN="2", OUT="PumpStatus")),
         rung("Failed to start.", no("Failed"), box("MOVE", IN="3", OUT="PumpStatus"))]),
      "Running is shown as soon as the pump is told to run, without its feedback: the operator reads Running while the pump is still starting, or not turning at all.")])

# ---- 12.2 exercise: a conveyor on remote I/O, with a heartbeat watchdog ----------------------------------------------------------
RIO_TAGS = [tag("StartPB", io="input"), tag("StopPB", io="input", comment="wired normally closed"), tag("RackHeartbeat", io="input", comment="changes every 0.5 s while the link is up"),
            tag("Conveyor", io="output"), tag("CommFault", io="output")]
machine(
    scene("m12-remote-io", "Conveyor on remote I/O",
          "A conveyor whose starter is on a remote I/O rack across the network. The rack toggles a heartbeat bit every 0.5 s while the link is "
          "up; unplug the cable to see a lost connection.",
          [pb("start", "Start", "StartPB", 20, 20), pb("stop", "Stop", "StopPB", 20, 110, "red", nclosed=True),
           {"type": "heartbeat", "id": "rack", "label": "Remote I/O rack", "tag": "RackHeartbeat", "periodMs": 500, "x": 20, "y": 210},
           motor("conv", "Conveyor", "Conveyor", 320, 20), lamp("comm", "Comm fault", "CommFault", 320, 150, "red")],
          width=540, height=310),
    challenge("u12.remote-io", "A heartbeat watchdog",
              "The rack toggles RackHeartbeat every 0.5 s while the network link is up. If it has not changed for 2 s, light Comm fault and stop "
              "the conveyor. When the link comes back, Comm fault goes off, but the conveyor must not restart on its own: Start runs it again. "
              "Start and Stop (wired normally closed) run the conveyor as a seal-in.",
              "m12-remote-io",
              [scenario("No fault while the link is up", 3.0, press("start", 0.1, 0.3),
                        [expect(2.8, "CommFault", False, "The heartbeat keeps changing: no comm fault."), expect(2.8, "Conveyor", True, "The conveyor runs.")]),
               scenario("The cable is unplugged", 8.0, press("start", 0.1, 0.3) + turn("rack", 2.7, True) + turn("rack", 6.0, False) + press("start", 7.2, 7.4),
                        [expect(4.2, "CommFault", False, "Less than 2 s since the last change: not yet."),
                         expect(4.8, "CommFault", True, "No change for 2 s: Comm fault should light."),
                         expect(4.8, "Conveyor", False, "A comm fault stops the conveyor."),
                         expect(6.8, "CommFault", False, "The link is back: Comm fault goes off."),
                         expect(6.8, "Conveyor", False, "The conveyor must not restart on its own."),
                         expect(7.6, "Conveyor", True, "Start runs it again.")],
                        hint="Watch for a change of the heartbeat, not its value: a lost link can leave it stuck TRUE or stuck FALSE."),
               scenario("Unplugged while the bit is FALSE", 6.0, press("start", 0.1, 0.3) + turn("rack", 3.2, True),
                        [expect(5.4, "CommFault", True, "")], hidden=True)],
              ["A change is a rising edge OR a falling edge: -|P|- and -|N|- side by side, into a memory bit (Beat).",
               "A TON that runs while Beat is FALSE: each beat resets it; 2 s without one and its Q is the comm fault.",
               "The seal-in: (Start OR Conveyor) AND Stop AND NOT CommFault."]),
    [("Works", "programs/m12-remote-io.json", ladder("A heartbeat watchdog (works)", RIO_TAGS + [tag("Beat"), tag("Watchdog", "TON")],
        [rung("A change of the heartbeat, either way: one scan of Beat.", parallel(rising("RackHeartbeat"), falling("RackHeartbeat")), coil("Beat")),
         rung("Each beat restarts the timer; 2 s without one is a comm fault.", nc("Beat"), box("TON", "Watchdog", PT="T#2s"), coil("CommFault")),
         rung("The conveyor: stopped by Stop or a comm fault; Start runs it again.", parallel(no("StartPB"), no("Conveyor")), no("StopPB"), nc("CommFault"), coil("Conveyor"))]),
      "Rung 1 sees every change of the heartbeat; rung 2's timer restarts at each one, so it reaches 2 s only when the heartbeat stops changing."),
     ("A common mistake", "programs/m12-remote-io-mistake.json", ladder("A heartbeat watchdog (a common mistake)", RIO_TAGS + [tag("Watchdog", "TON")],
        [rung("Heartbeat FALSE for 2 s: a comm fault?", nc("RackHeartbeat"), box("TON", "Watchdog", PT="T#2s"), coil("CommFault")),
         rung("The conveyor.", parallel(no("StartPB"), no("Conveyor")), no("StopPB"), nc("CommFault"), coil("Conveyor"))]),
      "It times the heartbeat being FALSE, not it not changing: when the link drops with the bit stuck TRUE, it never sees a fault.")])

# ---- 12.3 example: an emergency stop that needs a reset ----------------------------------------------------------------------------
ESTOP_TAGS = [tag("EStop", io="input", comment="E-stop, normally closed: TRUE while NOT pressed"), tag("ResetPB", io="input"), tag("StartPB", io="input"),
              tag("StopPB", io="input", comment="wired normally closed"), tag("Fan", io="output"), tag("Ready", io="output")]
machine(
    scene("m12-estop", "Extraction fan with an emergency stop",
          "An extraction fan with an emergency stop, a Reset button, Start and Stop. In a real panel the E-stop opens a safety relay that cuts "
          "the motor's power; here the PLC only watches it.",
          [{"type": "emergencyStop", "id": "estop", "label": "E-stop", "tag": "EStop", "x": 20, "y": 20},
           pb("reset", "Reset", "ResetPB", 20, 110, "amber"), pb("start", "Start", "StartPB", 170, 20), pb("stop", "Stop", "StopPB", 170, 110, "red", nclosed=True),
           motor("fan", "Fan", "Fan", 360, 20), lamp("ready", "Ready", "Ready", 360, 150)], width=560, height=260),
    challenge("u12.estop-reset", "An emergency stop that needs a reset",
              "Ready comes on when Reset is let go with the E-stop released (a safety relay's manual reset acts on release, so a stuck button "
              "cannot restart the machine), and goes off the moment the E-stop is pressed. The fan runs (Start/Stop seal-in) only while Ready. "
              "Releasing the E-stop does not make the machine ready: it needs Reset.",
              "m12-estop",
              [scenario("Reset, run, E-stop, release", 2.5, press("reset", 0.1, 0.3) + press("start", 0.5, 0.7) + turn("estop", 1.0, True) + turn("estop", 1.5, False),
                        [expect(0.2, "Ready", False, "Reset is still held: Ready comes on only when it is let go."),
                         expect(0.4, "Ready", True, "Reset let go with the E-stop released: Ready."), expect(0.8, "Fan", True, "Start runs the fan."),
                         expect(1.2, "Fan", False, "E-stop pressed: the fan stops."), expect(1.2, "Ready", False, "And the machine is not ready."),
                         expect(2.0, "Ready", False, "Releasing the E-stop is not enough: it needs Reset.")])],
              ["Set Ready with a falling-edge contact of Reset (-|N|-) AND EStop; reset it with NOT EStop."]),
    [("Works", "programs/m12-estop.json", ladder("An emergency stop that needs a reset (works)", ESTOP_TAGS,
        [rung("Reset let go (a falling edge), with the E-stop released: ready. A held or stuck Reset never restarts it.", falling("ResetPB"), no("EStop"), setc("Ready")),
         rung("E-stop pressed: not ready.", nc("EStop"), rstc("Ready")),
         rung("The fan, only while ready.", parallel(no("StartPB"), no("Fan")), no("StopPB"), no("Ready"), coil("Fan"))]),
      "Ready is a latch that only Reset sets: releasing the E-stop clears the cause, and a person decides it is safe to start again."),
     ("A common mistake", "programs/m12-estop-mistake.json", ladder("An emergency stop that needs a reset (a common mistake)", ESTOP_TAGS,
        [rung("Ready follows the E-stop.", no("EStop"), coil("Ready")),
         rung("The fan, only while ready.", parallel(no("StartPB"), no("Fan")), no("StopPB"), no("Ready"), coil("Fan"))]),
      "Ready simply follows the E-stop: pulling the E-stop out makes the machine ready again with no one deciding it is safe.")])

# ---- 12.3 exercise: a saw's two-channel guard ---------------------------------------------------------------------------------------
SAW_TAGS = [tag("GuardA", io="input", comment="guard switch channel A: TRUE while shut"), tag("GuardB", io="input", comment="guard switch channel B: TRUE while shut"),
            tag("ResetPB", io="input"), tag("StartPB", io="input"), tag("StopPB", io="input", comment="wired normally closed"),
            tag("Saw", io="output"), tag("Ready", io="output"), tag("GuardFault", io="output")]
machine(
    scene("m12-saw-guard", "Saw with a two-channel guard",
          "A saw behind a guard door whose switch has two channels, A and B, both closed while the guard is shut. On a real machine a safety "
          "relay or a safety PLC does this monitoring; here you write it to see what they do.",
          [{"type": "guardDoor", "id": "guard", "label": "Guard", "channelATag": "GuardA", "channelBTag": "GuardB", "x": 20, "y": 20},
           pb("reset", "Reset", "ResetPB", 20, 120, "amber"), pb("start", "Start", "StartPB", 200, 20), pb("stop", "Stop", "StopPB", 200, 120, "red", nclosed=True),
           motor("saw", "Saw", "Saw", 400, 20), lamp("ready", "Ready", "Ready", 400, 140), lamp("fault", "Guard fault", "GuardFault", 400, 210, "red")],
          width=600, height=300),
    challenge("u12.guard-monitor", "Monitor a two-channel guard",
              "Both channels, GuardA and GuardB, are TRUE while the guard is shut. Ready comes on when Reset is let go (a falling edge: a manual "
              "reset acts on release) with both channels TRUE and no guard fault; it goes off the moment either channel goes FALSE. The saw runs (Start/Stop seal-in, Stop wired normally "
              "closed) only while Ready. If the two channels disagree for more than 0.5 s, Guard fault comes on and stays on; Reset clears it "
              "only while both channels are FALSE (the guard open and both contacts seen to open), so a stuck channel cannot be reset away.",
              "m12-saw-guard",
              [scenario("Reset, then the saw runs", 1.2, press("reset", 0.2, 0.4) + press("start", 0.6, 0.8),
                        [expect(0.3, "Ready", False, "While Reset is held, not yet: Ready comes on when it is let go."),
                         expect(0.5, "Ready", True, "Reset let go with the guard shut: Ready."), expect(1.0, "Saw", True, "Start runs the saw.")]),
               scenario("Opening the guard stops the saw; it needs a reset", 4.2,
                        press("reset", 0.2, 0.4) + press("start", 0.6, 0.8) + turn("guard", 1.5, True) + turn("guard", 2.0, False) +
                        press("start", 2.6, 2.8) + press("reset", 3.2, 3.4) + press("start", 3.6, 3.8),
                        [expect(1.6, "Saw", False, "The guard opened: the saw stops at once."), expect(1.6, "Ready", False, "And Ready goes off."),
                         expect(2.5, "Ready", False, "Shutting the guard does not make it ready."),
                         expect(3.0, "Saw", False, "Start does nothing until Reset."),
                         expect(4.0, "Saw", True, "After Reset, Start runs the saw.")]),
               scenario("Channel B is shorted", 5.0, press("reset", 0.2, 0.4) + turn("guard", 1.0, True) + turn("guard", 2.0, False) +
                        press("reset", 3.0, 3.2) + turn("guard", 4.0, True) + press("reset", 4.2, 4.4),
                        [expect(1.2, "Ready", False, "The guard opened (channel A): Ready goes off."),
                         expect(1.7, "GuardFault", True, "A says open, B says shut, for more than 0.5 s: Guard fault."),
                         expect(2.5, "GuardFault", True, "Shutting the guard does not clear it."),
                         expect(3.5, "GuardFault", True, "Reset with the channels TRUE does not clear it."),
                         expect(3.5, "Ready", False, "No Ready while there is a guard fault."),
                         expect(4.6, "GuardFault", True, "Channel B never opens, so Reset can never clear it: fix the wiring.")],
                        faults=["GuardB:shorted"],
                        hint="Compare the two channels: if they differ for more than 0.5 s (a TON), set a Guard fault that only Reset with both channels FALSE clears."),
               scenario("Reset with the guard open", 1.5, turn("guard", 0.2, True) + press("reset", 0.5, 0.7),
                        [expect(1.0, "Ready", False, "")], hidden=True)],
              ["Ready: a falling edge of Reset (-|N|-) AND GuardA AND GuardB AND NOT GuardFault sets it; NOT GuardA OR NOT GuardB resets it (write the reset rung after the set rung).",
               "Disagreement: (GuardA AND NOT GuardB) OR (NOT GuardA AND GuardB) into a TON of 0.5 s that sets GuardFault.",
               "Reset AND NOT GuardA AND NOT GuardB resets GuardFault."]),
    [("Works", "programs/m12-saw-guard.json", ladder("Monitor a two-channel guard (works)", SAW_TAGS + [tag("Disagree", "TON")],
        [rung("The channels disagree for 0.5 s: a guard fault.", parallel(series(no("GuardA"), nc("GuardB")), series(nc("GuardA"), no("GuardB"))),
              box("TON", "Disagree", PT="T#500ms"), setc("GuardFault")),
         rung("Reset clears it only with both channels seen open.", no("ResetPB"), nc("GuardA"), nc("GuardB"), rstc("GuardFault")),
         rung("Reset let go with the guard shut and no fault: ready (a manual reset acts on release).", falling("ResetPB"), no("GuardA"), no("GuardB"), nc("GuardFault"), setc("Ready")),
         rung("Either channel open, or a fault: not ready.", parallel(nc("GuardA"), nc("GuardB"), no("GuardFault")), rstc("Ready")),
         rung("The saw, only while ready.", parallel(no("StartPB"), no("Saw")), no("StopPB"), no("Ready"), coil("Saw"))]),
      "Both channels must agree. Ready needs a Reset; a disagreement longer than 0.5 s latches a fault that only opening the guard (both channels) and Reset clear."),
     ("A common mistake", "programs/m12-saw-guard-mistake.json", ladder("Monitor a two-channel guard (a common mistake)", SAW_TAGS,
        [rung("Reset let go with the guard shut: ready (channel A only).", falling("ResetPB"), no("GuardA"), setc("Ready")),
         rung("Guard open: not ready.", nc("GuardA"), rstc("Ready")),
         rung("The saw, only while ready.", parallel(no("StartPB"), no("Saw")), no("StopPB"), no("Ready"), coil("Saw"))]),
      "Only channel A is watched: a shorted channel B is never noticed, so the second channel protects nothing.")])

# ---- 12.4 example: a fan's drive with two preset speeds -------------------------------------------------------------------------------
FV_TAGS = [tag("FanOn", io="input", comment="Fan switch: TRUE when On"), tag("HighSpeed", io="input", comment="Speed switch: TRUE on High"),
           tag("FanAtSpeed", io="input"), tag("FanRun", io="output"), tag("FanRef", "REAL", "output", "speed reference, Hz"), tag("AtSpeedLight", io="output")]
machine(
    scene("m12-fan-vfd", "Supply fan on a drive",
          "A supply fan on a variable-frequency drive with a Fan switch and a Low/High speed switch.",
          [sel("fan", "Fan", "FanOn", ["Off", "On"], 20, 20), sel("speed", "Speed", "HighSpeed", ["Low", "High"], 20, 110),
           {"type": "vfd", "id": "drive", "label": "Fan drive", "runTag": "FanRun", "speedRefTag": "FanRef", "atSpeedTag": "FanAtSpeed", "accelSeconds": 4, "decelSeconds": 4, "x": 220, "y": 40},
           lamp("at", "At speed", "AtSpeedLight", 220, 220)], width=560, height=300),
    challenge("u12.fan-vfd", "Two speeds from one drive",
              "The Fan switch runs the drive. The speed reference is 30 Hz on Low and 60 Hz on High. At speed is lit while the drive says it is at speed.",
              "m12-fan-vfd",
              [scenario("Low speed", 3.5, turn("fan", 0, True),
                        [expect(0.2, "FanRef", 30.0, "On Low the reference is 30 Hz."), expect(3.0, "@drive.frequency", 30.0, "After the ramp, 30 Hz.", 0.1),
                         expect(3.0, "AtSpeedLight", True, "At speed.")]),
               scenario("High speed", 5.0, turn("fan", 0, True) + turn("speed", 0, True),
                        [expect(0.2, "FanRef", 60.0, "On High the reference is 60 Hz."), expect(4.5, "@drive.frequency", 60.0, "After the ramp, 60 Hz.", 0.1)])],
              ["Two MOVEs into FanRef, one for each position of the Speed switch."]),
    [("Works", "programs/m12-fan-vfd.json", ladder("Two speeds from one drive (works)", FV_TAGS,
        [rung("Run.", no("FanOn"), coil("FanRun")),
         rung("Low: 30 Hz.", nc("HighSpeed"), box("MOVE", IN="30.0", OUT="FanRef")),
         rung("High: 60 Hz.", no("HighSpeed"), box("MOVE", IN="60.0", OUT="FanRef")),
         rung("At speed.", no("FanAtSpeed"), coil("AtSpeedLight"))]),
      "Run is one output; the speed is a number the drive takes in hertz. The drive ramps to it at its own acceleration rate."),
     ("A common mistake", "programs/m12-fan-vfd-mistake.json", ladder("Two speeds from one drive (a common mistake)", FV_TAGS,
        [rung("Run.", no("FanOn"), coil("FanRun")),
         rung("Always 60 Hz.", box("MOVE", IN="60.0", OUT="FanRef")),
         rung("At speed.", no("FanAtSpeed"), coil("AtSpeedLight"))]),
      "One MOVE of 60 Hz: the Speed switch does nothing.")])

# ---- 12.4 exercise: a conveyor on a drive, with its speed limits and fault ---------------------------------------------------------
CV_TAGS = [tag("StartPB", io="input"), tag("StopPB", io="input", comment="wired normally closed"), tag("ResetPB", io="input", comment="Fault reset button"),
           tag("SpeedSet", "INT", "input", "the speed the operator asks for, Hz"), tag("DriveAtSpeed", io="input"), tag("DriveFault", io="input"),
           tag("DriveRun", io="output"), tag("DriveSpeed", "REAL", "output", "speed reference, Hz"), tag("DriveReset", io="output"),
           tag("AtSpeedLight", io="output"), tag("FaultLight", io="output")]
machine(
    scene("m12-conveyor-vfd", "Conveyor on a drive",
          "A conveyor on a variable-frequency drive (3 s ramps), with Start, Stop and Fault reset buttons, a speed thumbwheel, and two lights. "
          "Trip the drive to see a fault.",
          [pb("start", "Start", "StartPB", 20, 20), pb("stop", "Stop", "StopPB", 20, 110, "red", nclosed=True), pb("reset", "Fault reset", "ResetPB", 20, 200, "amber"),
           wheel("speed", "Speed, Hz", "SpeedSet", 170, 20, 2, 45),
           {"type": "vfd", "id": "drive", "label": "Conveyor drive", "runTag": "DriveRun", "speedRefTag": "DriveSpeed", "resetTag": "DriveReset",
            "atSpeedTag": "DriveAtSpeed", "faultTag": "DriveFault", "accelSeconds": 3, "decelSeconds": 3, "x": 330, "y": 40},
           lamp("at", "At speed", "AtSpeedLight", 170, 150), lamp("fault", "Drive fault", "FaultLight", 170, 230, "red")], width=620, height=330),
    challenge("u12.conveyor-vfd", "A conveyor on a drive",
              "Start and Stop (wired normally closed) run the drive: a seal-in on DriveRun. The speed reference DriveSpeed is the Speed thumbwheel "
              "in Hz, but never below 10 Hz or above 60 Hz (this conveyor's limits). At speed lights while the drive reports DriveAtSpeed. When "
              "the drive faults, light Drive fault and drop DriveRun, so the conveyor needs Start again; while Fault reset is held, send the drive "
              "DriveReset.",
              "m12-conveyor-vfd",
              [scenario("Start at 45 Hz", 4.0, press("start", 0.1, 0.3),
                        [expect(0.5, "DriveRun", True, "Start runs the drive."), expect(0.5, "DriveSpeed", 45.0, "The reference is the thumbwheel's 45 Hz."),
                         expect(3.8, "@drive.frequency", 45.0, "After the 3 s ramp the conveyor runs at 45 Hz.", 0.1),
                         expect(3.8, "AtSpeedLight", True, "At speed should be lit.")]),
               scenario("The speed limits", 1.0, setv("speed", 0, 5) + setv("speed", 0.5, 80),
                        [expect(0.3, "DriveSpeed", 10.0, "Asked for 5 Hz, the reference stops at 10 Hz."),
                         expect(0.8, "DriveSpeed", 60.0, "Asked for 80 Hz, the reference stops at 60 Hz.")]),
               scenario("A drive fault", 7.5, press("start", 0.1, 0.3) + turn("drive", 4.0, True) + turn("drive", 5.0, False) + press("reset", 5.5, 5.7) + press("start", 6.2, 6.4),
                        [expect(4.2, "FaultLight", True, "The drive tripped: Drive fault should light."),
                         expect(4.2, "DriveRun", False, "A fault drops DriveRun."),
                         expect(6.0, "FaultLight", False, "Fault reset cleared the fault."),
                         expect(6.0, "@drive.running", False, "The conveyor does not restart on its own."),
                         expect(7.2, "@drive.running", True, "Start runs it again.")],
                        hint="The fault must break the seal-in (a normally closed DriveFault in the run rung), so the drive's Run goes off and a new Start is needed."),
               scenario("Stop", 2.0, press("start", 0.1, 0.3) + press("stop", 1.0, 1.2), [expect(1.4, "DriveRun", False, "")], hidden=True)],
              ["Three rungs, each a compare box then a MOVE box: LT SpeedSet 10, then MOVE 10.0 into DriveSpeed; GT SpeedSet 60, then MOVE 60.0; LIM 10 to 60 on SpeedSet, then MOVE SpeedSet.",
               "The run rung: (StartPB OR DriveRun) AND StopPB AND NOT DriveFault.",
               "Three plain rungs: DriveAtSpeed → AtSpeedLight, DriveFault → FaultLight, ResetPB → DriveReset."]),
    [("Works", "programs/m12-conveyor-vfd.json", ladder("A conveyor on a drive (works)", CV_TAGS,
        [rung("Below 10 Hz: 10 Hz.", box("LT", IN1="SpeedSet", IN2="10"), box("MOVE", IN="10.0", OUT="DriveSpeed")),
         rung("Above 60 Hz: 60 Hz.", box("GT", IN1="SpeedSet", IN2="60"), box("MOVE", IN="60.0", OUT="DriveSpeed")),
         rung("In between: what was asked for.", box("LIM", LOW="10", TEST="SpeedSet", HIGH="60"), box("MOVE", IN="SpeedSet", OUT="DriveSpeed")),
         rung("Run: a seal-in, dropped by Stop or a drive fault.", parallel(no("StartPB"), no("DriveRun")), no("StopPB"), nc("DriveFault"), coil("DriveRun")),
         rung("At speed.", no("DriveAtSpeed"), coil("AtSpeedLight")),
         rung("Drive fault.", no("DriveFault"), coil("FaultLight")),
         rung("Fault reset to the drive.", no("ResetPB"), coil("DriveReset"))]),
      "The reference is held between 10 and 60 Hz; a fault breaks the seal-in, so after a reset the operator must start the conveyor again."),
     ("A common mistake", "programs/m12-conveyor-vfd-mistake.json", ladder("A conveyor on a drive (a common mistake)", CV_TAGS,
        [rung("Below 10 Hz: 10 Hz.", box("LT", IN1="SpeedSet", IN2="10"), box("MOVE", IN="10.0", OUT="DriveSpeed")),
         rung("Above 60 Hz: 60 Hz.", box("GT", IN1="SpeedSet", IN2="60"), box("MOVE", IN="60.0", OUT="DriveSpeed")),
         rung("In between.", box("LIM", LOW="10", TEST="SpeedSet", HIGH="60"), box("MOVE", IN="SpeedSet", OUT="DriveSpeed")),
         rung("Run: a seal-in, dropped only by Stop.", parallel(no("StartPB"), no("DriveRun")), no("StopPB"), coil("DriveRun")),
         rung("At speed.", no("DriveAtSpeed"), coil("AtSpeedLight")),
         rung("Drive fault.", no("DriveFault"), coil("FaultLight")),
         rung("Fault reset to the drive.", no("ResetPB"), coil("DriveReset"))]),
      "The fault does not drop DriveRun: Run stays on through the fault, so after the reset the drive waits for a Run it never sees change, and Start does nothing.")])

# ===================================================================================================================
# The small programs the Example tabs run (programs/learn/)
# ===================================================================================================================
LEARN = {}

LEARN["m9-scale-try.json"] = ladder("Scale a raw count with SCP", [
    tag("Raw", "INT", "input", "a raw count: type 4000 to 20000, or go past either end"),
    tag("Percent", "REAL", "output", "the scaled value, 0.0 to 100.0 %"), tag("Bar", "REAL", "output", "the same count as 0 to 16 bar")], [
    rung("4000-20000 counts to 0-100 %.", box("SCP", IN="Raw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="100.0", OUT="Percent")),
    rung("The same count to 0-16 bar.", box("SCP", IN="Raw", INMIN="4000", INMAX="20000", SCMIN="0.0", SCMAX="16.0", OUT="Bar"))])
LEARN["m9-raw-lamps-try.json"] = ladder("Raw counts and a broken wire", [
    tag("Raw", "INT", "input", "the analog input's raw count (4000 = 4 mA, 20000 = 20 mA); 0 is a broken wire"),
    tag("WireBroken", io="output"), tag("OverHalf", io="output")], [
    rung("Below 3.6 mA (3600): the wire is broken.", box("LT", IN1="Raw", IN2="3600"), coil("WireBroken")),
    rung("Over half the range: 12 mA is 12000 counts.", box("GT", IN1="Raw", IN2="12000"), coil("OverHalf"))])
LEARN["m9-deadband-try.json"] = ladder("An alarm with and without a deadband", [
    tag("Level", "INT", "input", "a level in %: type it, or use - and +"),
    tag("WithDeadband", io="output"), tag("NoDeadband", io="output")], [
    rung("With a deadband: on at 85 or more...", box("GE", IN1="Level", IN2="85"), setc("WithDeadband")),
    rung("...off only below 80.", box("LT", IN1="Level", IN2="80"), rstc("WithDeadband")),
    rung("No deadband: on at 85 or more, off below it.", box("GE", IN1="Level", IN2="85"), coil("NoDeadband"))])
LEARN["m9-onoff-try.json"] = ladder("A thermostat's differential", [
    tag("Temp", "INT", "input", "the room's temperature, °C"), tag("Heat", io="output")], [
    rung("19 °C or colder: heat.", box("LE", IN1="Temp", IN2="19"), setc("Heat")),
    rung("21 °C or warmer: stop.", box("GE", IN1="Temp", IN2="21"), rstc("Heat"))])
LEARN["m9-pid-open-try.json"] = st("A PID with no process: watch P, I and CV", [
    tag("PV", "REAL", "input", "the measurement: change it and watch the error"), tag("CV", "REAL", "output", "the output, 0 to 100"),
    tag("Loop", "PID")], """
(* No process here: you are the process. SP is 50.0. With PV 40.0 the error is 10:
   P = KP x E = 20 at once, and I grows by KP x E / TI = 2 each second. Set PV to 50.0: P drops to 0 but I stays. *)
Loop(PV := PV, SP := 50.0, KP := 2.0, TI := T#10s, CV => CV);
""")
LEARN["m10-operators-try.json"] = st("Expressions in Structured Text", [
    tag("A", io="input"), tag("B", io="input"), tag("N", "INT", "input", "a whole number"),
    tag("Both", io="output"), tag("Either", io="output"), tag("Big", io="output"), tag("Half", "INT", "output"), tag("Rest", "INT", "output")], """
Both := A AND B;          (* a series rung *)
Either := A OR B;         (* a parallel branch *)
Big := N > 10 AND NOT A;  (* a compare and a normally closed contact *)
Half := N / 2;            (* whole numbers drop the remainder *)
Rest := N MOD 2;          (* ...which MOD gives *)
""")
LEARN["m10-seal-in-try.json"] = st("A seal-in in one line", [
    tag("Start", io="input"), tag("Stop", io="input", comment="normally closed: TRUE until pressed", initial="TRUE"), tag("Motor", io="output")], """
(* Motor appears on both sides: its own value keeps it on. *)
Motor := (Start OR Motor) AND Stop;
""")
LEARN["m10-if-keeps-try.json"] = st("An IF keeps its value", [
    tag("Hot", io="input"), tag("Fan", io="output"), tag("Fan2", io="output")], """
(* Fan is set in the IF but never cleared: once TRUE it stays TRUE. *)
IF Hot THEN
    Fan := TRUE;
END_IF;
(* Fan2 is given a value on every scan, so it follows Hot, like a coil. *)
Fan2 := Hot;
""")
LEARN["m10-case-try.json"] = st("Choose with CASE", [
    tag("Step", "INT", "input", "a step number: try 0 to 5"), tag("Fill", io="output"), tag("Heat", io="output"), tag("Drain", io="output")], """
Fill := FALSE;
Heat := FALSE;
Drain := FALSE;
CASE Step OF
    1:     Fill := TRUE;
    2, 3:  Heat := TRUE;
    4:     Drain := TRUE;
END_CASE;
""")
LEARN["m10-timer-try.json"] = st("A TON in Structured Text", [
    tag("Go", io="input"), tag("Done", io="output"), tag("Delay", "TON"), tag("Elapsed", "TIME")], """
(* Call it on every scan. IN is the condition; PT the time. *)
Delay(IN := Go, PT := T#2s);
Done := Delay.Q;
Elapsed := Delay.ET;
""")
LEARN["m10-edge-try.json"] = st("Count presses with an edge of your own", [
    tag("Press", io="input"), tag("Count", "INT", "output"), tag("EveryScan", "INT", "output"), tag("Last")], """
(* A rising edge: TRUE now and FALSE on the last scan. *)
IF Press AND NOT Last THEN
    Count := Count + 1;
END_IF;
Last := Press;
(* Without the edge it adds on every scan the button is held. *)
IF Press THEN
    EveryScan := EveryScan + 1;
END_IF;
""")
LEARN["m10-loop-try.json"] = st("A FOR loop over an array", [
    tag("A", "INT", "input"), tag("B", "INT", "input"), tag("C", "INT", "input"), tag("Total", "INT", "output"), tag("Largest", "INT", "output")], """
VAR
    Values : ARRAY[0..2] OF INT;
    k : INT;
END_VAR
Values[0] := A;
Values[1] := B;
Values[2] := C;
Total := 0;
Largest := Values[0];
FOR k := 0 TO 2 DO
    Total := Total + Values[k];
    IF Values[k] > Largest THEN
        Largest := Values[k];
    END_IF;
END_FOR;
""")
LEARN["m10-blink-fb-try.json"] = st("One function block, two lamps", [
    tag("Enable", io="input"), tag("Slow", io="output"), tag("Fast", io="output")], """
FUNCTION_BLOCK Blinker
VAR_INPUT
    Run : BOOL;
    Half : TIME;       (* how long on, and how long off *)
END_VAR
VAR_OUTPUT
    Lamp : BOOL;
END_VAR
VAR
    OnTime, OffTime : TON;
END_VAR
    OnTime(IN := Run AND NOT OffTime.Q, PT := Half);
    OffTime(IN := OnTime.Q, PT := Half);
    Lamp := Run AND NOT OnTime.Q;
END_FUNCTION_BLOCK

VAR
    B1, B2 : Blinker;   (* two instances: each keeps its own timers *)
END_VAR
B1(Run := Enable, Half := T#1s, Lamp => Slow);
B2(Run := Enable, Half := T#250ms, Lamp => Fast);
""")
LEARN["m12-status-try.json"] = ladder("A status number for an HMI", [
    tag("Running", io="input"), tag("Faulted", io="input"), tag("Status", "INT", "output", "0 Stopped, 1 Running, 2 Faulted")], [
    rung("Default: 0, Stopped.", box("MOVE", IN="0", OUT="Status")),
    rung("Running: 1.", no("Running"), box("MOVE", IN="1", OUT="Status")),
    rung("Faulted: 2, last, so it wins.", no("Faulted"), box("MOVE", IN="2", OUT="Status"))])
LEARN["m12-heartbeat-try.json"] = ladder("Watching a heartbeat", [
    tag("Heartbeat", io="input", comment="press and release it, again and again, as another PLC would toggle it"),
    tag("LinkLost", io="output"), tag("Beat"), tag("Watch", "TON")], [
    rung("Any change of the heartbeat, either way.", parallel(rising("Heartbeat"), falling("Heartbeat")), coil("Beat")),
    rung("3 s with no change: the link is lost.", nc("Beat"), box("TON", "Watch", PT="T#3s"), coil("LinkLost"))])
LEARN["m12-two-channel-try.json"] = ladder("Two channels that must agree", [
    tag("ChannelA", io="input", comment="normally closed: TRUE until opened", initial="TRUE"),
    tag("ChannelB", io="input", comment="normally closed: TRUE until opened", initial="TRUE"),
    tag("Reset", io="input"), tag("Agree", io="output"), tag("Fault", io="output"), tag("Differ", "TON")], [
    rung("Both the same: they agree.", parallel(series(no("ChannelA"), no("ChannelB")), series(nc("ChannelA"), nc("ChannelB"))), coil("Agree")),
    rung("Different for more than 0.5 s: a fault, latched.", nc("Agree"), box("TON", "Differ", PT="T#500ms"), setc("Fault")),
    rung("Reset let go with both channels open: the fault clears.", falling("Reset"), nc("ChannelA"), nc("ChannelB"), rstc("Fault"))])
LEARN["m12-speed-ref-try.json"] = ladder("A speed reference with limits", [
    tag("Asked", "INT", "input", "the speed asked for, Hz"), tag("SpeedRef", "REAL", "output", "what the drive is sent, Hz")], [
    rung("Below 10: 10.", box("LT", IN1="Asked", IN2="10"), box("MOVE", IN="10.0", OUT="SpeedRef")),
    rung("Above 60: 60.", box("GT", IN1="Asked", IN2="60"), box("MOVE", IN="60.0", OUT="SpeedRef")),
    rung("10 to 60: as asked.", box("LIM", LOW="10", TEST="Asked", HIGH="60"), box("MOVE", IN="Asked", OUT="SpeedRef"))])
LEARN["m12-dialect-timer.json"] = ladder("One timer, three dialects", [
    tag("Start", io="input"), tag("Lamp", io="output"), tag("T1", "TON")], [
    rung("PLC+ (IEC): TON with PT T#5s, Q and ET. Allen-Bradley: TON with Preset 5000 (ms), .DN and .ACC. Siemens: TON with PT T#5S, Q and ET.",
         no("Start"), box("TON", "T1", PT="T#5s"), coil("Lamp"))])

for name, prog in LEARN.items():
    write(f"programs/learn/{name}", prog)

# ===================================================================================================================
# Write the machines and the manifest
# ===================================================================================================================
for scene_, challenge_, programs in machines:
    write(f"scenes/{scene_['id']}.json", scene_)
    file = f"challenges/{challenge_['id'].split('.', 1)[1]}.json"
    write(file, challenge_)
    for _, pfile, prog, _ in programs:
        write(pfile, prog)

manifest_path = os.path.join(ROOT, 'manifest.json')
with open(manifest_path, encoding='utf-8') as f:
    manifest = json.load(f)
ours = {f"challenges/{c['id'].split('.', 1)[1]}.json" for _, c, _ in machines}
manifest['challenges'] = [c for c in manifest['challenges'] if c['file'] not in ours]
for _, challenge_, programs in machines:
    manifest['challenges'].append({"file": f"challenges/{challenge_['id'].split('.', 1)[1]}.json",
                                   "programs": [{"title": t, "file": p, "note": n} for t, p, _, n in programs]})
manifest['note'] = ("All twelve modules ready (9, 10 and 12 written 2026-12-01, D3). Challenges marked example are the machines on the "
                    "Example tabs, like the exercises' machines but not the same ones (D21).")
with open(manifest_path, 'w', encoding='utf-8', newline='\n') as f:
    json.dump(manifest, f, indent=2, ensure_ascii=False)
    f.write('\n')
print(f"Wrote {len(machines)} machines and {len(LEARN)} Example programs; the manifest has {len(manifest['challenges'])} challenges.")

# ===================================================================================================================
# The questions: each module's check, and the dialects item's practice
# ===================================================================================================================
def choice(id_, obj, prompt, options, correct, why, multiple=False):
    return {"id": id_, "kind": "multiple" if multiple else "choice", "objective": obj, "prompt": prompt, "options": options,
            "correct": correct if isinstance(correct, list) else [correct], "explanation": why}


def numeric(id_, obj, prompt, answer, tol, unit, why):
    q = {"id": id_, "kind": "numeric", "objective": obj, "prompt": prompt, "answer": answer, "tolerance": tol, "explanation": why}
    if unit:
        q["unit"] = unit
    return q


def quiz(id_, title, questions, practice=False):
    return {"id": id_, "title": title, "passThreshold": 0.8, "practice": practice, "questions": questions}


O91, O92 = "plc.m9.o1", "plc.m9.o2"
write("quizzes/m9-check.json", quiz("plc.m9.check.quiz", "Module 9 check: analog and process control", [
    numeric("q1", O91, "A 0–10 bar pressure transmitter is on PLC+'s analog input (4000 counts at 4 mA, 20000 at 20 mA). What raw count does it give at **2.5 bar**?",
            8000, 0, "counts", "2.5 bar is a quarter of the range: 4 mA + 16 mA × 0.25 = 8 mA, which the input gives as 8000."),
    choice("q2", O91, "A level transmitter's raw count reads **0**. What does that most likely mean?",
           ["The wire to the transmitter is broken (or the transmitter has failed): no current flows",
            "The tank is empty and the transmitter is sending its normal zero-level signal to the analog input",
            "The tank is exactly half full and the analog input card is dividing the count in half automatically",
            "The transmitter is over its range and the analog module has wrapped the count back down to zero"], 0,
           "An empty tank still gives 4 mA, 4000 counts: the live zero. 0 mA (below 3.6 mA, NAMUR NE 43) means the loop is broken."),
    numeric("q3", O91, "A cold room's transmitter covers **−30 to +10 °C** (4000 to 20000 counts). The raw count is **14000**. What temperature is that?",
            -5, 0.01, "°C", "(14000 − 4000) × 40 ÷ 16000 − 30 = 25 − 30 = −5 °C."),
    choice("q4", O91, "A scaling routine does SUB Raw 4000 into Counts, then DIV Counts 16000 into Fraction, then MUL Fraction 100 into Percent, all **INT**. The tank is half full. What does Percent show?",
           ["0", "50", "100", "The PLC faults"], 0,
           "8000 ÷ 16000 in whole numbers is 0 (the remainder is dropped), and 0 × 100 is 0. Multiply first, or work in REAL, or use SCP."),
    choice("q5", O91, "A high-level alarm is set at 85 % and reset below 80 %. The level rises to 86 %, then falls to 82 %. Is the alarm on?",
           ["Yes: between 80 and 85 % it keeps its state, and it was on", "No: once the level drops to 82 %, any reading below the 85 % trip point immediately clears the alarm", "Only while the horn is still sounding; acknowledging the horn automatically resets the level alarm", "It flickers on and off repeatedly until the level drops below 80 % or rises back above 85 %"], 0,
           "That is the deadband: the alarm clears only below 80 %, so a level hovering near 85 % does not make it chatter."),
    choice("q6", O92, "A PID loop drives a **cooling** valve on a chiller: more valve makes the temperature fall. How is it set up?",
           ["DIRECT on: the error is PV − SP, so a high temperature opens the valve",
            "DIRECT off: the error is SP − PV, so a high temperature opens the valve",
            "Either way: the integral works out the direction once the loop is running",
            "With TI at T#0s, so the integral cannot drive the valve the wrong way"], 0,
           "When more output lowers the PV the loop must act directly. Set it the wrong way and the valve shuts as the chiller warms, all the way to its limit."),
    choice("q7", O92, "A tank's level loop has **P only** (no integral). With the outlet open, the level settles 4 % below the set point. Why?",
           ["P needs an error to hold the valve open; with no integral, an offset remains",
            "The gain is too high, so the level overshoots and settles below the set point", "The transmitter is badly scaled, so the level reads 4 % lower than it really is", "The derivative is fighting the proportional and holding the valve partly shut"], 0,
           "P = KP × error. The valve must stay part open to match the outflow, so the error cannot reach 0. The integral grows until the error is gone."),
    choice("q8", O92, "On a trend, a temperature swings above and below its set point and keeps swinging. Which change is most likely to settle it?",
           ["Lower KP so the controller reacts more gently and the swings die down", "Raise KP so the controller reacts harder and pushes the temperature back toward the set point faster", "Shorten TI so the integral action builds up faster and cancels the swings on each half-cycle", "Turn on a large TD so the derivative term dominates the output whenever the trend changes direction"], 0,
           "A loop that oscillates has too much gain, or an integral that acts too fast. Less gain first, one change at a time; if the swings are slow and large, lengthen TI as well."),
    choice("q9", O92, "The lab's Allen-Bradley PID has an integral time of **0.5** minutes per repeat. What is that in PLC+'s TIME?",
           ["T#30s", "T#500ms", "T#5s", "T#0.5s"], 0, "Allen-Bradley's PID integral time is in minutes per repeat: 0.5 min is 30 s."),
    {"id": "q10", "kind": "fault", "objective": O91, "machine": "u9.tank-alarms", "program": "Works", "fault": "LevelRaw:open",
     "prompt": "This tank-alarm machine runs the working program, but something is wrong. Look at the level transmitter's words under the machine, the tank, and the alarms. Which fault does it have?",
     "options": ["The level transmitter's input is open: the PLC reads 0 counts, about −25 %, so the low alarm is on whatever the tank holds",
                 "The tank is really empty",
                 "The high alarm's lamp has failed",
                 "The supply valve is stuck open"],
     "correct": [0],
     "explanation": "The tank is half full, but the PLC's raw count is 0: (0 − 4000) × 100 ÷ 16000 = −25 %. A reading below the range is the sign of a broken loop."},
]))

O101, O102 = "plc.m10.o1", "plc.m10.o2"
write("quizzes/m10-check.json", quiz("plc.m10.check.quiz", "Module 10 check: Structured Text and function blocks", [
    choice("q1", O101, "Which line is the seal-in rung *(Start OR Motor) AND Stop → Motor* written in Structured Text?",
           ["`Motor := (Start OR Motor) AND Stop;`", "`Motor = (Start OR Motor) AND Stop;`", "`Motor := Start OR Motor AND Stop;`", "`IF Start THEN Motor := TRUE; END_IF;`"], 0,
           "`:=` gives a value (a single `=` compares). Without the brackets AND comes first, so Stop would only break the seal-in path. The IF never turns Motor off."),
    numeric("q2", O101, "N is an INT holding 17. After `X := N / 5 + N MOD 5;` (X an INT), what is X?", 5, 0, "",
            "17 / 5 is 3 in whole numbers, and 17 MOD 5 is 2: 3 + 2 = 5."),
    choice("q3", O101, "`IF Level > 90.0 THEN Alarm := TRUE; END_IF;` runs every scan. The level rises to 95, then falls to 40. What is Alarm?",
           ["TRUE: nothing ever sets it back to FALSE", "FALSE: once the IF condition becomes FALSE on the next scan, Structured Text automatically resets Alarm", "It flickers TRUE and FALSE on alternating scans while the level remains below the 90.0 threshold", "The program will not run because Structured Text refuses any IF statement that omits an ELSE branch"], 0,
           "An assignment in an IF writes only when the IF runs. Give it a value on every scan (`Alarm := Level > 90.0;`), or add an ELSE."),
    choice("q4", O101, "Temp is 32. Which value does Speed get from `IF Temp >= 25 THEN Speed := 20.0; ELSIF Temp >= 30 THEN Speed := 40.0; ELSE Speed := 0.0; END_IF;`?",
           ["20.0", "40.0", "0.0", "Both 20.0 and 40.0"], 0,
           "The first TRUE condition wins: 32 ≥ 25, so the 20 Hz branch runs and the rest are skipped. Test the highest band first."),
    choice("q5", O101, "A TOF is called only inside `IF Hands THEN RunOn(IN := Hands, PT := T#3s); END_IF;`. What happens when the hands leave?",
           ["RunOn.Q stays TRUE for ever: the timer never sees IN go FALSE",
            "The fan runs on for 3 s, as it should, then RunOn.Q goes FALSE", "RunOn.Q goes FALSE at once, because IF skips the timer's call", "The PLC faults, because a timer may not be called inside an IF"], 0,
           "Timers and counters only work when they are called. Call them on every scan and put the condition in IN."),
    choice("q6", O101, "`Cells : ARRAY[1..4] OF INT;` and `FOR i := 0 TO 4 DO Sum := Sum + Cells[i]; END_FOR;`. What happens?",
           ["The PLC stops with an index fault: Cells[0] does not exist",
            "It adds up the four valid array elements and silently ignores the out-of-range index 0 on the first pass", "It adds five elements by automatically extending the array down to index 0 with a default value of zero", "Sum stays at 0 because a FOR loop whose starting index is outside the array bounds skips its entire body"], 0, "The array's elements are 1 to 4. Check the index range against the declaration."),
    choice("q7", O101, "Why must a PLC program never wait for an input inside a WHILE loop (`WHILE NOT Eye DO END_WHILE;`)?",
           ["Nothing else runs while it loops, and a long wait trips the watchdog",
            "WHILE is not allowed in Structured Text, so it will not compile", "It works, but each scan takes a little longer while it waits", "Eye can be read only in ladder, not in Structured Text"], 0,
           "A loop runs inside one scan: while it loops, no other rung or line runs and no output changes, and a long wait trips the watchdog, which stops the PLC. In PLC+ (as in PLCs that copy their inputs once a scan) Eye never even changes inside it; on ControlLogix inputs update on their own, but the task is still stuck. To wait, let scans go by: use a step or a timer."),
    choice("q8", O102, "Two pumps use one function block, `P1, P2 : PumpControl;`, and the block has a TON inside it. How many timers are there?",
           ["Two: each instance has its own", "One shared timer instance that both pumps overwrite whenever their blocks are called in the same scan", "None until both pump instances have been called on at least two consecutive scans of the program", "Four: two timers inside each function block instance so the block can track both on-delay and off-delay"], 0,
           "Each instance keeps its own copy of the block's variables, timers included. That is what lets one block serve many machines."),
    choice("q9", O102, "Inside a function block, why should the code use only the block's own inputs, outputs and VAR variables?",
           ["So the block works for any machine: all it needs comes in as inputs",
            "Because the PLC cannot read other tags from inside a function block", "To make it run faster: reading a global tag takes a whole extra scan", "Because a function block's outputs cannot be written from inside it"], 0,
           "A block that reached out to a particular machine's tags could only ever serve that machine."),
    choice("q10", O102, "On an Allen-Bradley controller, which runs a PID loop every 100 ms regardless of how long the rest of the program takes?",
           ["A periodic task", "The continuous task", "A JSR", "An Add-On Instruction"], 0,
           "A periodic task runs its programs at a fixed interval; the continuous task runs over and over as fast as it can."),
]))

O121, O122, O123, O124 = "plc.m12.o1", "plc.m12.o2", "plc.m12.o3", "plc.m12.o4"
write("quizzes/m12-check.json", quiz("plc.m12.check.quiz", "Module 12 check: industrial systems", [
    choice("q1", O121, "A program writes a status number for the HMI: MOVE 0, then MOVE 1 if Running, then MOVE 2 if Faulted, in that order. The machine is running **and** faulted. What does the HMI show?",
           ["2, the fault: the last rung to write the tag in a scan wins", "1, running: the first TRUE rung locks the status tag so later MOVE instructions in the scan are skipped", "0, idle: the unconditional MOVE 0 at the top of the routine overrides both conditional rungs below it", "1 and 2 in turn on alternating scans because the HMI reads the status tag between each pair of rungs"], 0,
           "Put the default first and the most important state last, so nothing hides it."),
    choice("q2", O121, "A laptop at 192.168.1.50 with subnet mask 255.255.255.0 cannot reach a PLC. Which PLC address explains it?",
           ["192.168.2.10", "192.168.1.10", "192.168.1.200", "192.168.1.51"], 0,
           "With mask 255.255.255.0 the first three numbers must match: 192.168.2.10 is on another subnet."),
    numeric("q3", O121, "A meter's manual lists its voltage in holding register **40011**. Which register number goes in the Modbus message (counting from 0)?",
            10, 0, "", "40001 is holding register 0, so 40011 is 10. Being one out is the most common Modbus mistake."),
    choice("q4", O121, "Why does a heartbeat watchdog look for a **change** of the heartbeat bit, not for the bit being TRUE?",
           ["A lost link can leave the bit stuck TRUE or FALSE; only a change shows it is alive",
            "Because the heartbeat bit is TRUE all the time, so checking for TRUE tells you nothing", "Because an edge is read faster than a level, so the watchdog trips a little sooner", "It makes no difference: checking for TRUE works as well, and it is just a habit"], 0, "Stuck at either value means the data has stopped arriving."),
    choice("q5", O122, "An emergency stop is pressed and then pulled out. What should the machine do?",
           ["Stay stopped until someone presses Reset, and then Start", "Restart automatically where it left off as soon as the emergency stop button is pulled back out", "Restart automatically after a short safety delay once the emergency stop contacts close again", "Restart by itself as soon as the guard door is closed and all interlocks read TRUE again"], 0,
           "Releasing the E-stop only removes the reason for stopping; a person decides it is safe (manual reset)."),
    choice("q6", O122, "A guard switch's channel A opens but channel B stays closed. What should the safety relay do?",
           ["Stop the machine and lock out until the fault is fixed and both channels open",
            "Ignore it: one channel is enough, and the second is there only as a spare", "Stop the machine, then reset itself after 0.5 s so production is not held up", "Keep the machine running, and stop it only if channel B also opens later on"], 0,
           "Two channels that disagree mean a fault (a welded contact, a short). Locking out stops one failure hiding a danger."),
    choice("q7", O122, "Which stop category removes power from the motors **at once**?", ["Category 0", "Category 1", "Category 2", "Category 3"], 0,
           "IEC 60204-1: category 0 removes power immediately; 1 stops under control, then removes it; 2 stops under control and leaves it on."),
    numeric("q8", O123, "A 4-pole motor on a drive runs at **45 Hz**. What is its synchronous speed?", 1350, 0, "rpm",
            "120 × 45 ÷ 4 = 1350 rpm (it runs a little slower, by its slip)."),
    choice("q9", O123, "A conveyor's drive trips on overload. Why should the PLC drop the drive's Run command when it sees the fault?",
           ["So resetting the fault does not restart the conveyor by itself",
            "Because the drive cannot be reset while its Run command is still on", "To save energy while the drive waits for someone to reset the fault", "So the motor coasts to a stop faster once the overload has tripped"], 0,
           "A machine that leaps back into life when someone resets a drive can hurt the person standing beside it."),
    {"id": "q10", "kind": "fault", "objective": O121, "machine": "u12.pump-hmi", "program": "Works", "fault": "PumpRunning:open",
     "prompt": "This pump runs the working program, but something is wrong. Touch Start and watch the pump, its running feedback and the HMI message. Which fault does it have?",
     "options": ["The pump's running-feedback wire is broken: the pump turns, but the PLC never sees it running, so the HMI shows Starting and then Failed to start",
                 "The pump's motor has failed: it never turns",
                 "The HMI is showing the wrong messages for the numbers",
                 "The Start button's wire is broken"],
     "correct": [0],
     "explanation": "The motor turns (its words under the machine say running) but PumpRunning stays FALSE, so after 3 s the program decides the pump has failed."},
    choice("q11", O124, "An Allen-Bradley program has XIO Stop and OTE Motor. What are they in IEC 61131-3 (as in PLC+)?",
           ["A normally closed contact -|/|- and a coil -( )-", "A normally open contact -| |- and a latching set coil -(S)- that holds the output until reset", "A rising-edge contact -|P|- and a reset coil -(R)- that clears the tag on the next scan", "A compare instruction and a MOVE box that copies the input value directly into the output tag"], 0,
           "XIO (examine if open) passes power while its tag is FALSE: a normally closed contact. OTE (output energize) is a plain coil."),
]))

write("quizzes/m12-dialects.json", quiz("plc.m12.dialects.quiz", "Practice: vendor dialects", [
    {"id": "q1", "kind": "match", "objective": O124, "prompt": "Match each IEC 61131-3 name with its Allen-Bradley (Studio 5000) one.",
     "pairs": [{"left": "normally open contact -| |-", "right": "XIC"}, {"left": "normally closed contact -|/|-", "right": "XIO"},
               {"left": "coil -( )-", "right": "OTE"}, {"left": "set coil -(S)-", "right": "OTL"}, {"left": "retentive on-delay timer (ladder)", "right": "RTO"}],
     "explanation": "XIC: examine if closed (the tag is TRUE); XIO: examine if open (FALSE); OTE energize; OTL latch; RTO retentive timer on (RTOR in Structured Text). Careful: in Studio 5000's Structured Text, TONR is the ordinary, non-retentive on-delay timer."},
    numeric("q2", O124, "An Allen-Bradley TON should time **2.5 seconds**. What number goes in its Preset?", 2500, 0, "",
            "Logix timer presets are in milliseconds: 2.5 s is 2500."),
    choice("q3", O124, "Which bit of an Allen-Bradley TON is TRUE once it has timed out, as an IEC TON's Q is?", [".DN", ".EN", ".TT", ".ACC"], 0,
           ".DN is done; .EN is enabled (the rung is TRUE); .TT is timing; .ACC is the time so far."),
    choice("q4", O124, "In an old SLC 500 program, what is **I:1/0**?", ["Input slot 1, bit 0", "Output slot 1, bit 0", "A memory bit", "A timer"], 0,
           "I: is the input image; 1 the slot; /0 the bit. O:2/3 would be output slot 2, bit 3."),
    choice("q5", O124, "In a Siemens program, which is an output?", ["Q 0.0", "I 0.0", "M 0.0", "DB1"], 0,
           "Siemens uses I for inputs, Q for outputs, M for memory, and data blocks (DB) for data."),
], practice=True))
print("Wrote the module checks of modules 9, 10 and 12 and the dialects practice.")
