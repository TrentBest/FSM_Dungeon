#!/usr/bin/env python3
"""Validate FSM_Dungeon's SURPS sourcebook participation declaration.

This is a local consistency gate. It does not accept ownership claims or enroll
the repository; those decisions remain with the independent SURPS authority.
"""
from __future__ import annotations

import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
MANIFEST = ROOT / ".surps" / "participation.json"
CATALOG = ROOT / "docs" / "books" / "catalog.json"
REQUIRED_DESCRIPTOR_FIELDS = {
    "schemaVersion", "id", "category", "lod", "title", "version",
    "cover", "lodBadge", "publisher", "publisherMoniker",
}


def fail(errors: list[str], message: str) -> None:
    errors.append(message)


def read_json(path: Path, errors: list[str]) -> dict | None:
    try:
        value = json.loads(path.read_text(encoding="utf-8"))
    except (OSError, UnicodeError, json.JSONDecodeError) as exc:
        fail(errors, f"{path.relative_to(ROOT)}: cannot read JSON: {exc}")
        return None
    if not isinstance(value, dict):
        fail(errors, f"{path.relative_to(ROOT)}: expected a JSON object")
        return None
    return value


def safe_file(value: object, label: str, errors: list[str]) -> Path | None:
    if not isinstance(value, str) or not value.strip():
        fail(errors, f"{label}: expected a non-empty repository-relative path")
        return None
    candidate = (ROOT / value).resolve()
    if ROOT.resolve() not in candidate.parents:
        fail(errors, f"{label}: path escapes the repository")
        return None
    if not candidate.is_file():
        fail(errors, f"{label}: file does not exist: {value}")
        return None
    return candidate


def main() -> int:
    errors: list[str] = []
    manifest = read_json(MANIFEST, errors)
    if manifest is None:
        return 1

    if manifest.get("schemaVersion") != 1:
        fail(errors, "participation.json: schemaVersion must be 1")
    if manifest.get("repository") != "TrentBest/FSM_Dungeon":
        fail(errors, "participation.json: repository identity must be TrentBest/FSM_Dungeon")
    if manifest.get("participationStatus") not in {
        "candidate-not-enrolled", "integrated-not-enrolled", "active"
    }:
        fail(errors, "participation.json: invalid participationStatus")

    catalog = read_json(CATALOG, errors)
    if catalog is not None:
        if catalog.get("schemaVersion") != 1:
            fail(errors, "docs/books/catalog.json: schemaVersion must be 1")
        if catalog.get("catalogueId") != "fsm-dungeon.sourcebook-catalogue":
            fail(errors, "docs/books/catalog.json: catalogueId is invalid")
        if catalog.get("repository") != manifest.get("repository"):
            fail(errors, "docs/books/catalog.json: repository identity differs from participation manifest")
        catalog_books = catalog.get("books")
        if not isinstance(catalog_books, list):
            fail(errors, "docs/books/catalog.json: books must be an array")
            catalog_books = []
    else:
        catalog_books = []

    books = manifest.get("books")
    if not isinstance(books, list) or not books:
        fail(errors, "participation.json: books must be a non-empty array")
        books = []

    manifest_by_id = {
        item.get("id"): item for item in books if isinstance(item, dict)
    }
    catalog_ids: set[str] = set()
    entry_ids: set[str] = set()
    for index, item in enumerate(catalog_books):
        label = f"docs/books/catalog.json: books[{index}]"
        if not isinstance(item, dict):
            fail(errors, f"{label}: expected an object")
            continue
        book_id = item.get("id")
        if not isinstance(book_id, str) or not book_id.strip() or book_id in catalog_ids:
            fail(errors, f"{label}.id: must be a unique non-empty string")
            continue
        catalog_ids.add(book_id)
        source_path = safe_file(item.get("source"), f"{label}.source", errors)
        descriptor_path = safe_file(item.get("descriptor"), f"{label}.descriptor", errors)
        manifest_book = manifest_by_id.get(book_id)
        if manifest_book is None:
            fail(errors, f"{label}: book ID is absent from participation manifest")
        else:
            for field in ("title", "version", "lod", "status"):
                if item.get(field) != manifest_book.get(field):
                    fail(errors, f"{label}.{field}: differs from participation manifest")
            if item.get("source") != manifest_book.get("bookPath"):
                fail(errors, f"{label}.source: differs from participation manifest bookPath")
            if item.get("descriptor") != manifest_book.get("descriptorPath"):
                fail(errors, f"{label}.descriptor: differs from participation manifest descriptorPath")
        if descriptor_path is not None:
            descriptor = read_json(descriptor_path, errors)
            if descriptor is not None:
                for field in ("id", "title", "version", "lod"):
                    if item.get(field) != descriptor.get(field):
                        fail(errors, f"{label}.{field}: differs from sourcebook descriptor")
        entries = item.get("entries")
        if not isinstance(entries, list):
            fail(errors, f"{label}.entries: must be an array")
            entries = []
        index_status = item.get("entryIndexStatus")
        if index_status not in {"indexed", "partial", "not-indexed"}:
            fail(errors, f"{label}.entryIndexStatus: invalid status")
        elif index_status == "not-indexed" and entries:
            fail(errors, f"{label}: not-indexed book cannot contain entries")
        elif index_status == "indexed" and not entries:
            fail(errors, f"{label}: indexed book must contain entries")
        elif index_status == "partial" and not entries:
            fail(errors, f"{label}: partial book must contain at least one entry")
        if source_path is None:
            continue
        source = source_path.read_text(encoding="utf-8")
        headings = {}
        for match in re.finditer(r"^#{2,6}\s+(.+?)\s*#*\s*$", source, re.MULTILINE):
            heading = match.group(1).strip()
            slug = re.sub(r"[^\w -]", "", heading.lower())
            slug = re.sub(r"\s+", "-", slug)
            slug = re.sub(r"-+", "-", slug).strip("-")
            headings[slug] = heading
        for entry_index, entry in enumerate(entries):
            entry_label = f"{label}.entries[{entry_index}]"
            if not isinstance(entry, dict):
                fail(errors, f"{entry_label}: expected an object")
                continue
            entry_id = entry.get("id")
            if not isinstance(entry_id, str) or not entry_id.strip() or entry_id in entry_ids:
                fail(errors, f"{entry_label}.id: must be a globally unique non-empty string")
            else:
                entry_ids.add(entry_id)
            for field in ("title", "anchor", "kind"):
                if not isinstance(entry.get(field), str) or not entry[field].strip():
                    fail(errors, f"{entry_label}.{field}: must be a non-empty string")
            if isinstance(entry.get("anchor"), str) and entry["anchor"] not in headings:
                fail(errors, f"{entry_label}.anchor: no matching Markdown heading in {item.get('source')}")
            if isinstance(entry.get("anchor"), str) and isinstance(entry.get("title"), str):
                actual_heading = headings.get(entry["anchor"])
                if actual_heading is not None and actual_heading != entry["title"]:
                    fail(errors, f"{entry_label}.title: does not match its Markdown heading")

    story_seeds = catalog.get("storySeeds") if catalog is not None else []
    if not isinstance(story_seeds, list):
        fail(errors, "docs/books/catalog.json: storySeeds must be an array")
        story_seeds = []
    for seed_index, seed in enumerate(story_seeds):
        label = f"docs/books/catalog.json: storySeeds[{seed_index}]"
        if not isinstance(seed, dict):
            fail(errors, f"{label}: expected an object")
            continue
        seed_id = seed.get("id")
        if not isinstance(seed_id, str) or not seed_id.strip() or seed_id in entry_ids or seed_id in catalog_ids:
            fail(errors, f"{label}.id: must be globally unique across books, entries, and story seeds")
        else:
            entry_ids.add(seed_id)
        for field in ("title", "kind", "status"):
            if not isinstance(seed.get(field), str) or not seed[field].strip():
                fail(errors, f"{label}.{field}: must be a non-empty string")
        source_path = safe_file(seed.get("source"), f"{label}.source", errors)
        if source_path is not None and isinstance(seed.get("title"), str):
            heading = re.search(r"^# (.+)$", source_path.read_text(encoding="utf-8"), re.MULTILINE)
            if not heading or heading.group(1).strip() != seed["title"]:
                fail(errors, f"{label}.title: must match the story asset's canonical H1")
        if "domainId" in seed and (not isinstance(seed["domainId"], str) or not seed["domainId"].strip()):
            fail(errors, f"{label}.domainId: must be a non-empty string when supplied")

    if catalog is not None and catalog_ids != set(manifest_by_id):
        missing = sorted(set(manifest_by_id) - catalog_ids)
        extra = sorted(catalog_ids - set(manifest_by_id))
        if missing:
            fail(errors, f"docs/books/catalog.json: missing book IDs: {', '.join(missing)}")
        if extra:
            fail(errors, f"docs/books/catalog.json: unknown book IDs: {', '.join(extra)}")

    seen_ids: set[str] = set()
    seen_covers: set[str] = set()
    checked = 0
    for index, entry in enumerate(books):
        label = f"participation.json: books[{index}]"
        if not isinstance(entry, dict):
            fail(errors, f"{label}: expected an object")
            continue

        book_id = entry.get("id")
        if not isinstance(book_id, str) or not book_id.strip() or book_id in seen_ids:
            fail(errors, f"{label}.id: must be a unique non-empty string")
        else:
            seen_ids.add(book_id)

        for field in ("title", "category", "version", "status"):
            if not isinstance(entry.get(field), str) or not entry[field].strip():
                fail(errors, f"{label}.{field}: must be a non-empty string")
        lod = entry.get("lod")
        if not isinstance(lod, int) or isinstance(lod, bool) or lod < 0:
            fail(errors, f"{label}.lod: must be a non-negative integer")
        if entry.get("status") not in {"proposed", "draft", "published"}:
            fail(errors, f"{label}.status: must be proposed, draft, or published")

        source_path = safe_file(entry.get("bookPath"), f"{label}.bookPath", errors)
        descriptor_path = safe_file(entry.get("descriptorPath"), f"{label}.descriptorPath", errors)
        cover_path = safe_file(entry.get("coverPath"), f"{label}.coverPath", errors)
        if isinstance(entry.get("coverPath"), str):
            if entry["coverPath"] in seen_covers:
                fail(errors, f"{label}.coverPath: each sourcebook needs a distinct cover")
            seen_covers.add(entry["coverPath"])

        if descriptor_path is None:
            continue
        descriptor = read_json(descriptor_path, errors)
        if descriptor is None:
            continue
        checked += 1

        missing = REQUIRED_DESCRIPTOR_FIELDS - descriptor.keys()
        for field in sorted(missing):
            fail(errors, f"{entry['descriptorPath']}: missing required field {field!r}")
        if missing:
            continue

        for field in ("id", "title", "category", "lod", "version"):
            if descriptor.get(field) != entry.get(field):
                fail(errors, f"{entry['descriptorPath']}: {field} differs from manifest")
        if descriptor.get("schemaVersion") != 1:
            fail(errors, f"{entry['descriptorPath']}: schemaVersion must be 1")
        if descriptor.get("source") != entry.get("bookPath"):
            fail(errors, f"{entry['descriptorPath']}: source must match bookPath")
        if descriptor.get("cover") != entry.get("coverPath"):
            fail(errors, f"{entry['descriptorPath']}: cover must match coverPath")

        badge = descriptor.get("lodBadge")
        expected_badge = (
            "https://raw.githubusercontent.com/TrentBest/"
            "TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/"
            f"development/docs/assets/rulebook-lod-{entry.get('lod')}.svg"
        )
        artwork = descriptor.get("artwork")
        if not isinstance(badge, dict) or badge.get("source") != expected_badge:
            fail(errors, f"{entry['descriptorPath']}: lodBadge.source must use the canonical SURPS LOD {entry.get('lod')} asset URL")
        if isinstance(artwork, dict) and artwork.get("lodBadge") != badge.get("asset"):
            fail(errors, f"{entry['descriptorPath']}: artwork.lodBadge must match the committed lodBadge.asset")

        for path, field in ((cover_path, "cover"),):
            if path is not None and path.suffix.lower() != ".svg":
                fail(errors, f"{label}.{field}: sourcebook cover must be an SVG asset")
        if isinstance(descriptor.get("publisherMoniker"), str) and not descriptor["publisherMoniker"].startswith("https://"):
            fail(errors, f"{entry['descriptorPath']}: publisherMoniker must use HTTPS")

        if source_path is not None:
            source = source_path.read_text(encoding="utf-8")
            heading = re.search(r"^# (.+)$", source, re.MULTILINE)
            if not heading or heading.group(1).strip() != entry.get("title"):
                fail(errors, f"{entry['bookPath']}: first-level heading must match the canonical title")
            if f"`{book_id}`" not in source:
                fail(errors, f"{entry['bookPath']}: stable sourcebook ID is missing")
            if f"**Edition:** {entry.get('version')}" not in source:
                fail(errors, f"{entry['bookPath']}: edition must match the manifest version")

    if errors:
        print("FSM_Dungeon SURPS participation validation FAILED:")
        for error in errors:
            print(f" - {error}")
        return 1

    print(f"FSM_Dungeon SURPS participation validation passed: {len(books)} books, {checked} descriptors.")
    print("Source identity, descriptor metadata, distinct covers, LOD badges, and local paths agree.")
    print(f"Participation remains {manifest['participationStatus']}; this check does not approve ownership claims.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
