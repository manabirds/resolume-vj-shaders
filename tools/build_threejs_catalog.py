#!/usr/bin/env python3
"""Rebuild threejs/catalog.json from threejs/inbox/*.html."""
from __future__ import annotations

import datetime as dt
import json
import re
from pathlib import Path
from typing import Any

REPO_ROOT = Path(__file__).resolve().parent.parent
THREEJS_INBOX_DIR = REPO_ROOT / "threejs" / "inbox"
THREEJS_CATALOG_JSON = REPO_ROOT / "threejs" / "catalog.json"


def build_threejs_catalog() -> dict[str, Any]:
    THREEJS_INBOX_DIR.mkdir(parents=True, exist_ok=True)
    items = []
    cat_counts: dict[str, int] = {}
    for p in sorted(THREEJS_INBOX_DIR.glob("*.html"), key=lambda x: x.name, reverse=True):
        stem = p.stem
        layer = "L4"
        category = "ThreeJS"
        title = stem
        parts = stem.split("_")
        if len(parts) >= 5 and re.match(r"^L[34]$", parts[2]):
            layer = parts[2]
            category = parts[3]
            title = "_".join(parts[4:])
        elif len(parts) >= 3 and re.match(r"^L[34]$", parts[1]):
            category = parts[0]
            layer = parts[1]
            title = "_".join(parts[2:])
        elif len(parts) >= 2:
            category = parts[0]
            title = "_".join(parts[1:])
        cat_counts[category] = cat_counts.get(category, 0) + 1
        items.append({
            "name": p.name,
            "path": f"threejs/inbox/{p.name}",
            "layer": layer,
            "category": category,
            "title": title,
        })
    catalog = {
        "generatedAt": dt.datetime.now(dt.timezone.utc).isoformat(),
        "total": len(items),
        "categories": dict(sorted(cat_counts.items(), key=lambda kv: (-kv[1], kv[0]))),
        "items": items,
    }
    THREEJS_CATALOG_JSON.write_text(json.dumps(catalog, ensure_ascii=False, separators=(",", ":")), encoding="utf-8")
    print(f"[ThreeJS Catalog] Indexed {len(items)} HTML visuals across {len(cat_counts)} categories -> {THREEJS_CATALOG_JSON}")
    return catalog


if __name__ == "__main__":
    build_threejs_catalog()
