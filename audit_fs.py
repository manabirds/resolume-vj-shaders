import pathlib, re, json, collections

root = pathlib.Path("shaders")
stats = collections.Counter()
samples = collections.defaultdict(list)
total = 0

checks = {
    "missing_isf_header": lambda t: not re.search(r"/\*\{.*?\}\*/", t, re.S),
    "fwidth_or_dfdx_no_ext": lambda t: re.search(r"\b(fwidth|dFdx|dFdy)\s*\(", t) and "GL_OES_standard_derivatives" not in t,
    "es3_funcs(tanh/round/texture)": lambda t: bool(re.search(r"\b(tanh|sinh|cosh|asinh|acosh|atanh|round|trunc|texture)\s*\(", t)),
    "es3_syntax(out_or_in_vec)": lambda t: bool(re.search(r"^\s*(in|out)\s+vec[234]\b", t, re.M)),
    "declares_hueShift_or_TIME": lambda t: bool(re.search(r"^\s*uniform\s+\w+\s+(hueShift|TIME|RENDERSIZE|PASSINDEX|FRAMEINDEX)\s*;", t, re.M)),
    "int_in_float_func": lambda t: bool(re.search(r"\b(pow|max|min|mod|clamp|smoothstep)\s*\([^)]*,\s*-?\d+\s*[,\)]", t)),
    "unbalanced_braces": lambda t: t.count("{") != t.count("}"),
}

for p in sorted(root.rglob("*.fs")):
    total += 1
    txt = p.read_text(encoding="utf-8", errors="replace")
    m = re.search(r"/\*(\{.*?\})\*/", txt, re.S)
    if m:
        try:
            json.loads(m.group(1))
        except Exception:
            stats["invalid_isf_json"] += 1
            if len(samples["invalid_isf_json"]) < 5:
                samples["invalid_isf_json"].append(str(p))
    for name, fn in checks.items():
        if fn(txt):
            stats[name] += 1
            if len(samples[name]) < 5:
                samples[name].append(str(p))

print(f"Total .fs scanned: {total}")
for k, v in stats.most_common():
    print(f"  {k}: {v}  e.g. {samples[k][:3]}")