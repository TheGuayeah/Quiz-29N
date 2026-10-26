#!/usr/bin/env python3
"""Generates the placeholder content in Assets/StreamingAssets/content/.

The texts are deliberately fictitious and say so: they exist only to test the prototype until each
party publishes its program. Real proposals go through the blind-writing and double-review process
described in Docs/Diseno.md and are published from the CDN, not from here.

Usage: python3 Tools/generate_sample_content.py
"""
import json
import pathlib

PARTIES = ["pp", "psoe", "vox", "fa", "podemos", "salf"]
TOPICS = {
    "vivienda": "viv",
    "economia": "eco",
    "empleo": "emp",
    "sanidad": "san",
    "educacion": "edu",
    "inmigracion": "inm",
    "territorial": "ter",
    "medioambiente": "med",
}
TOPIC_NAMES = {
    "vivienda": "vivienda",
    "economia": "economía e impuestos",
    "empleo": "empleo",
    "sanidad": "sanidad",
    "educacion": "educación",
    "inmigracion": "inmigración",
    "territorial": "modelo territorial",
    "medioambiente": "medio ambiente y energía",
}
PER_TOPIC = 5
PROMISES_PER_PARTY = 3
CONTENT_VERSION = 1
OUT = pathlib.Path(__file__).resolve().parent.parent / "Assets" / "StreamingAssets" / "content"


def proposals():
    items = []
    for topic, prefix in TOPICS.items():
        for party in PARTIES:
            for n in range(1, PER_TOPIC + 1):
                text = (
                    f"[EJEMPLO] Propuesta ficticia n.º {n} sobre {TOPIC_NAMES[topic]}. "
                    "Texto de relleno para probar el prototipo: no procede de ningún programa electoral."
                )
                assert 120 <= len(text) <= 220, (len(text), text)
                items.append({
                    "id": f"{prefix}-{party}-{n:02d}",
                    "partyId": party,
                    "topic": topic,
                    "blindText": text,
                    "sourceExcerpt": "Extracto de ejemplo: aquí irá una cita literal breve del programa.",
                    "sourceUrl": "https://example.org/programa-de-ejemplo.pdf",
                    "sourcePage": n,
                    "difficulty": 2,
                    "status": "verified",
                    "contentVersion": CONTENT_VERSION,
                })
    return {"contentVersion": CONTENT_VERSION, "isSample": True, "proposals": items}


def promises():
    verdicts = ["fulfilled", "broken", "partial"]
    items = []
    for party in PARTIES:
        for n in range(1, PROMISES_PER_PARTY + 1):
            is_vote = n == PROMISES_PER_PARTY
            item = {
                "id": f"pro-{party}-{n:02d}",
                "partyId": party,
                "candidate": "",
                "text": f"[EJEMPLO] Promesa ficticia n.º {n}. Texto de relleno para probar el modo Hipocresía.",
                "madeOn": "2023-07-01",
                "sourceUrl": "https://example.org/promesa-de-ejemplo",
                # Rotated so every party gets the same verdict mix in the sample data.
                "verdict": verdicts[(n - 1) % len(verdicts)],
                "verdictSourceUrl": "https://example.org/veredicto-de-ejemplo",
                "status": "verified",
                "kind": "vote" if is_vote else "promise",
            }
            if is_vote:
                item.update({
                    "chamber": "Congreso",
                    "voteDate": "2024-05-01",
                    "initiative": "Iniciativa de ejemplo (votación de totalidad)",
                    "groupVote": "abstención",
                    "voteUrl": "https://example.org/votacion-de-ejemplo",
                })
            items.append(item)
    return {"contentVersion": CONTENT_VERSION, "isSample": True, "promises": items}


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    for name, data in (("proposals.json", proposals()), ("promises.json", promises())):
        path = OUT / name
        path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print(f"{path.relative_to(OUT.parent.parent.parent)}: ok")


if __name__ == "__main__":
    main()
