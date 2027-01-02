#!/usr/bin/env python3
"""Rebuild studio/catalog.json from shaders/inbox/*.fs."""
from __future__ import annotations

import json
import re
import subprocess
from datetime import datetime, timezone
from pathlib import Path
from typing import Any

REPO_ROOT = Path(__file__).resolve().parent.parent
INBOX_DIR = REPO_ROOT / "shaders" / "inbox"
STUDIO_DIR = REPO_ROOT / "studio"
CATALOG_JSON = STUDIO_DIR / "catalog.json"

JP_LAYER3_CATS = {
    "KANJINEON", "KATAKANARAIN", "UKIYOEWAVE", "SHODOBRUSH", "ORIGAMIFOLD",
    "SEIGAIHA", "ASANOHA", "KUMIKO", "LANTERN", "TORII", "SAKURA", "KINTSUGI",
    "SHIPPO", "SUMINK", "WAKALEIDO", "FESTIVALSIGN", "CYBERJAPAN", "RICHTYPOJP",
}

LAYER3_CATS = {
    "MOIRE", "CHLADNI", "SCANBEAM", "FILAMENT", "TRUCHET", "CONTOUR", "HEXGRID",
    "RETROGRID", "PLASMABALL", "PULSAR", "KINETICBAR", "DOTMATRIX", "WIREFRAME",
    "LISSAJOUS", "HARMONIC", "DATARAIN", "PENDULUM", "PORTAL", "SHOCKWAVE",
    "LASERFAN", "SAKURAFLOW", "SHOCKRING", "HERONEON",
} | JP_LAYER3_CATS


def _load_git_added_dates() -> dict[str, str]:
    """Return {repo-relative-path: ISO-8601 commit date} for first-added commits when full history exists."""
    try:
        out = subprocess.check_output(
            ["git", "-C", str(REPO_ROOT), "log", "--diff-filter=A", "--format=COMMIT:%cI", "--name-only", "--", "shaders/inbox/"],
            text=True,
            encoding="utf-8",
            errors="replace",
            stderr=subprocess.DEVNULL,
        )
    except Exception:
        return {}
    dates: dict[str, str] = {}
    cur: str | None = None
    for line in out.splitlines():
        s = line.strip()
        if not s:
            continue
        if s.startswith("COMMIT:"):
            cur = s[7:].strip()
        elif cur:
            dates.setdefault(s.replace("\\", "/"), cur)
    # Shallow clones (fetch-depth: 1) collapse every file to the same single commit date.
    if len(set(dates.values())) <= 1:
        return {}
    return dates


def _load_prev_dates() -> dict[str, str]:
    if not CATALOG_JSON.exists():
        return {}
    try:
        data = json.loads(CATALOG_JSON.read_text(encoding="utf-8"))
        return {str(it["id"]): str(it["date"]) for it in data.get("items", []) if it.get("id") and it.get("date")}
    except Exception:
        return {}


def _parse_filename_date(name: str) -> str | None:
    m1 = re.search(r"(\d{4})(\d{2})(\d{2})(?:_(\d{2})(\d{2}))?", name)
    if m1:
        return f"{m1.group(1)}-{m1.group(2)}-{m1.group(3)}T{m1.group(4) or '00'}:{m1.group(5) or '00'}:00+00:00"
    m2 = re.search(r"(\d{4})-(\d{2})-(\d{2})", name)
    if m2:
        return f"{m2.group(1)}-{m2.group(2)}-{m2.group(3)}T00:00:00+00:00"
    return None


def build_web_catalog() -> dict[str, Any]:
    STUDIO_DIR.mkdir(parents=True, exist_ok=True)
    items: list[dict[str, Any]] = []
    cat_counts: dict[str, int] = {}
    seen_ids: dict[str, int] = {}
    seen_sigs: set[tuple[str, str, tuple[str, ...]]] = set()
    git_dates = _load_git_added_dates()
    prev_dates = _load_prev_dates()

    fs_files = sorted(INBOX_DIR.glob("*.fs"), key=lambda p: p.name)
    for fs_path in fs_files:
        stem = fs_path.stem
        clean_id = re.sub(r"_\d{8}_\d{4}$", "", stem)
        clean_id = re.sub(r"^\d{8}_\d{4}_L\d+_", "", clean_id)
        if clean_id in seen_ids:
            seen_ids[clean_id] += 1
            clean_id = f"{clean_id}_{seen_ids[clean_id]}"
        else:
            seen_ids[clean_id] = 1
        try:
            raw = fs_path.read_text(encoding="utf-8-sig", errors="replace")
        except OSError:
            continue
        if "\n" not in raw and "\\n" in raw:
            raw = raw.replace("\\n", "\n")

        m = re.match(r"^\s*/\*\s*(\{.*?\})\s*\*/", raw, re.S)
        meta: dict[str, Any] = {}
        if m:
            try:
                meta = json.loads(m.group(1))
            except Exception:
                meta = {}

        cat = "Other"
        cm = re.match(r"^([A-Za-z0-9]+)_", stem)
        if cm:
            cand = cm.group(1)
            if cand.isdigit():
                lm = re.match(r"^\d+_\d+_L\d+_([A-Za-z0-9]+)", stem)
                cat = lm.group(1) if lm else "Legacy"
            else:
                cat = cand
        else:
            cats_raw = meta.get("CATEGORIES") or meta.get("categories") or []
            if isinstance(cats_raw, list):
                for c in cats_raw:
                    cu = str(c).strip().upper()
                    if cu and cu not in {"L1", "L2", "L3", "L4", "LAYER1", "LAYER2", "LAYER3", "LAYER4", "HERO", "HEROES", "SEASONAL"}:
                        cat = cu
                        break
            if cat == "Other":
                dm = re.match(r"^\d{4}-\d{2}-\d{2}_vj_(?:expand|newcat|seasonal|v4proto)_([A-Za-z0-9]+)", stem, re.IGNORECASE)
                if dm:
                    cat = dm.group(1).upper()

        inputs_raw = meta.get("INPUTS") or meta.get("inputs") or []
        is_effect = False
        params = []
        for inp in inputs_raw:
            pname = inp.get("NAME") or inp.get("name")
            ptype = str(inp.get("TYPE") or inp.get("type") or "float").lower()
            if not pname:
                continue
            if ptype == "image":
                is_effect = True
                continue
            if ptype in ("audiofft", "audio"):
                continue
            p_entry: dict[str, Any] = {"n": pname, "t": ptype}
            if "DEFAULT" in inp:
                p_entry["d"] = inp["DEFAULT"]
            elif "default" in inp:
                p_entry["d"] = inp["default"]
            if "MIN" in inp:
                p_entry["min"] = inp["MIN"]
            elif "min" in inp:
                p_entry["min"] = inp["min"]
            if "MAX" in inp:
                p_entry["max"] = inp["MAX"]
            elif "max" in inp:
                p_entry["max"] = inp["max"]
            params.append(p_entry)

        layer = 4
        lm_layer = re.search(r"_L(\d+)_", stem)
        if lm_layer:
            layer = int(lm_layer.group(1))
        elif is_effect or cat == "Effect":
            layer = 1
        elif cat in LAYER3_CATS:
            layer = 3

        desc = str(meta.get("DESCRIPTION") or "")
        sig = (cat, re.sub(r"\([^)]+\)", "", desc).strip()[:60], tuple(p["n"] for p in params))
        is_dup = sig in seen_sigs and sig[1] != ""
        seen_sigs.add(sig)

        rel_key = f"shaders/inbox/{fs_path.name}"
        item_date = (
            git_dates.get(rel_key)
            or prev_dates.get(clean_id)
            or _parse_filename_date(fs_path.name)
            or datetime.fromtimestamp(fs_path.stat().st_mtime, tz=timezone.utc).isoformat()
        )

        cat_counts[cat] = cat_counts.get(cat, 0) + 1
        items.append({
            "id": clean_id,
            "file": f"../shaders/inbox/{fs_path.name}",
            "cat": cat,
            "layer": layer,
            "fx": is_effect,
            "dup": is_dup,
            "date": item_date,
            "desc": desc[:140],
            "params": params,
        })

    catalog = {
        "generatedAt": datetime.now(timezone.utc).isoformat(),
        "total": len(items),
        "categories": dict(sorted(cat_counts.items(), key=lambda kv: (-kv[1], kv[0]))),
        "items": items,
    }
    CATALOG_JSON.write_text(json.dumps(catalog, ensure_ascii=False, separators=(",", ":")), encoding="utf-8")
    print(f"[Catalog] Indexed {len(items)} shaders across {len(cat_counts)} categories -> {CATALOG_JSON}")
    return catalog


if __name__ == "__main__":
    build_web_catalog()
