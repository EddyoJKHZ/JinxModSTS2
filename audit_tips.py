"""Checks that keywords in descriptions are gold and have a tooltip (ExtraHoverTips).
Run from the project root (the folder that contains JinxMod and JinxModCode)."""
import json, re, sys, pathlib

_args = [a for a in sys.argv[1:] if not a.startswith("--")]
root = pathlib.Path(_args[0] if _args else ".")
loc_dir = root / "JinxMod" / "localization" / "eng"
code_dir = root / "JinxModCode"

# keyword in text -> text that must appear in the class's ExtraHoverTips
KEYWORDS = {
    "Block":       "StaticHoverTip.Block",
    "Pow-Pow":     "PowPowPower",
    "Fishbones":   "FishbonesPower",
    "Vigor":       "VigorPower",
    "Strength":    "StrengthPower",
    "Weak":        "WeakPower",
    "Vulnerable":  "VulnerablePower",
    "Mini Rocket": "JinxMiniRocket",
}

# ---- read all classes from the .cs files ----
classes = {}
for f in code_dir.rglob("*.cs"):
    text = f.read_text(encoding="utf-8-sig", errors="ignore")
    parts = re.split(r"(?m)^(?=(?:public |internal )?(?:abstract |sealed |static )?class )", text)
    for p in parts:
        m = re.match(r"(?:public |internal )?(?:abstract |sealed |static )?class (\w+)", p)
        if m:
            classes[m.group(1)] = (p, f.name)

def tips_text(name):
    """Text of the class plus its base gun-card class, restricted to the ExtraHoverTips part."""
    if name not in classes:
        return None
    body = classes[name][0]
    decl = body.split("\n", 1)[0]
    if "JinxGunCard" in decl and name != "JinxGunCard" and "JinxGunCard" in classes:
        body += "\n" + classes["JinxGunCard"][0]
    chunks = re.findall(r"ExtraHoverTips[^;]*;", body, flags=re.S)
    return " ".join(chunks)

def plain(s):
    s = re.sub(r"\{[^}]*\}", "", s)      # remove {Variables}
    return s

def class_for(key):
    ident = key.split("-", 1)[1].split(".")[0]          # JINX_REV_UP
    return "".join(w.capitalize() for w in ident.split("_"))

GOLD_RE = re.compile(r"\b(?:Mini Rockets?|Pow-Pow|Fishbones|Block|Vigor|Strength|Weak|Vulnerable)\b")

def gold_fix(val):
    """Wrap keywords in [gold]..[/gold], leaving {variables} and already-gold text alone."""
    parts = re.split(r"(\[gold\].*?\[/gold\]|\{[^}]*\})", val)
    for i in range(0, len(parts), 2):          # even entries are plain text
        parts[i] = GOLD_RE.sub(lambda m: "[gold]" + m.group(0) + "[/gold]", parts[i])
    return "".join(parts)

if "--fix-gold" in sys.argv:
    line_re = re.compile(r'^(\s*"[^"]*\.(?:description|smartDescription)"\s*:\s*)("(?:[^"\\]|\\.)*")(.*)$')
    changed = 0
    for fname in ("cards", "relics", "potions", "powers"):
        p = loc_dir / f"{fname}.json"
        if not p.exists():
            continue
        raw = p.read_bytes()
        bom = raw.startswith(b"\xef\xbb\xbf")
        text = raw.decode("utf-8-sig")
        out = []
        for line in text.splitlines(keepends=True):
            body = line.rstrip("\r\n")
            ending = line[len(body):]
            m = line_re.match(body)
            if m:
                value = json.loads(m.group(2))
                fixed = gold_fix(value)
                if fixed != value:
                    changed += 1
                    body = m.group(1) + json.dumps(fixed, ensure_ascii=False) + m.group(3)
            out.append(body + ending)
        data = "".join(out).encode("utf-8")
        p.write_bytes((b"\xef\xbb\xbf" if bom else b"") + data)
        json.loads(data.decode("utf-8"))          # make sure the file is still valid JSON
    print(f"Updated {changed} descriptions. Check the changes with: git diff")
    sys.exit(0)

report = []
for fname, kind in (("cards", "card"), ("relics", "relic"), ("potions", "potion"), ("powers", "power")):
    p = loc_dir / f"{fname}.json"
    if not p.exists():
        continue
    data = json.loads(p.read_text(encoding="utf-8-sig"))
    for key, val in data.items():
        if kind == "power":
            if not key.endswith(".smartDescription"):
                continue
        elif not key.endswith(".description"):
            continue
        name = class_for(key)
        text = plain(val)
        need_tip, need_gold = [], []
        tt = tips_text(name)
        for kw, token in KEYWORDS.items():
            pat = r"Mini Rockets?" if kw == "Mini Rocket" else r"\b" + re.escape(kw) + r"\b"
            if not re.search(pat, text):
                continue
            if token == name:
                continue  # a power's own text doesn't need a tip for itself
            if tt is None:
                need_tip.append(kw + "?")
            elif token not in tt:
                need_tip.append(kw)
            if not re.search(r"\[gold\][^\[]*" + pat, val):
                need_gold.append(kw)
        if need_tip or need_gold:
            report.append((kind, name, need_tip, need_gold))

print(f"{len(report)} items need attention.\n")
for kind, name, tips, gold in sorted(report):
    line = f"{kind:6} {name}"
    if tips: line += "   TIP: " + ", ".join(tips)
    if gold: line += "   GOLD: " + ", ".join(gold)
    print(line)
print("\nTIP = add to ExtraHoverTips.  GOLD = wrap the word in [gold]...[/gold] in the json.  '?' = class not found.")