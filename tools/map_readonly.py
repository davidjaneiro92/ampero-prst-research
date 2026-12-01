#!/usr/bin/env python3
"""Compare the private PRST corpus with pinned upstream captures and print a JSON report."""

import hashlib
import json
import re
import struct
import subprocess
import sys
from collections import Counter, defaultdict
from contextlib import redirect_stdout

from verify_readonly import ROOT, verify


UPSTREAM = ROOT / 'vendor/hotone-ampero-2'
COMMIT = '9c868b04d90e4d5a33b3bd2cf7683dc2fedc18f3'
CATALOG = 'ampero2/catalog.json'
SECTION_LENGTHS = (10, 101, 6, 15, 72, 6439, 540, 170, 91, 81)
CAPTURE_ROW = re.compile(r'.*cmd=(\w+) len=\s*(\d+) off=\s*(\d+) (.+)')


def inspect_sections(raw, prefix_size, lengths):
    offset = prefix_size
    sections = []
    for tag, expected_length in enumerate(lengths):
        actual_tag, length = struct.unpack_from('<II', raw, offset)
        assert (actual_tag, length) == (tag, expected_length), offset
        sections.append({'tag': tag, 'header_offset': offset, 'body_offset': offset + 8, 'length': length})
        offset += 8 + length
    assert offset == len(raw), (offset, len(raw))
    return sections


def usb_images():
    from ampero2.patch import decompress_patch, reassemble
    from ampero2.protocol import CMD_DATA, Frame, is_patch_dump, parse_frame

    for path in sorted((UPSTREAM / 'tests/fixtures').glob('patch*')):
        if path.suffix == '.hex':
            raw = decompress_patch(bytes.fromhex(path.read_text(encoding='ascii')))
        else:
            raw = path.read_bytes()
        yield path.relative_to(UPSTREAM).as_posix(), raw

    for path in sorted((UPSTREAM / 'docs/captures').glob('*.txt')):
        frames = []
        for line in path.read_text(encoding='utf-8').splitlines():
            match = CAPTURE_ROW.fullmatch(line)
            if match:
                cmd, length, offset, payload = match.groups()
                frames.append(Frame(int(cmd, 16), int(length), int(offset), bytes.fromhex(payload)))
            else:
                frames.append(parse_frame(b'\xf0' + bytes.fromhex(line) + b'\xf7'))

        for start, frame in enumerate(frames):
            if frame.offset or frame.cmd != CMD_DATA or not is_patch_dump(frame.payload):
                continue
            end = start + 1
            while end < len(frames) and frames[end].offset:
                end += 1
            source = f'{path.relative_to(UPSTREAM).as_posix()}:{start + 1}-{end}'
            yield source, decompress_patch(reassemble(frames[start:end]))


def slot_models(raw, category_offset):
    codes = struct.unpack_from('<12I', raw, category_offset + 12)
    return list(zip(raw[category_offset:category_offset + 12], codes))


def inspect_catalog(catalog, presets):
    uses = defaultdict(list)
    counts = Counter()
    for name, raw in presets.items():
        slots = slot_models(raw, 184)
        for position, slot in enumerate(raw[172:184]):
            key = slots[slot]
            scene_flags = [raw[6252 + 12 * scene + slot] for scene in range(5)]
            if key == (0xFF, 0xFFFFFFFF):
                counts['empty_slots'] += 1
                counts['empty_slot_flags_set'] += sum(scene_flags)
                parameter_ids = {}
            else:
                uses[key].append({'preset': name, 'slot': slot, 'position': position, 'scene_flags': scene_flags})
                parameter_ids = {int(param['ID']): param for param in catalog[key]['params']}

            for scene in range(5):
                values = struct.unpack_from('<25f', raw, 252 + 1200 * scene + 100 * slot)
                for param_id, value in enumerate(values):
                    if param_id not in parameter_ids:
                        counts['nonzero_without_widget'] += value != 0
                        continue
                    param = parameter_ids[param_id]
                    counts['values_with_widget'] += 1
                    low = float(param['DisplayMin'])
                    high = float(param['DisplayMax'])
                    counts['outside_display_range'] += not low - 1e-5 <= value <= high + 1e-5

    return {
        'counts': dict(counts),
        'models': [dict(catalog[key], occurrences=uses[key]) for key in sorted(uses)],
    }


def main():
    git = ['git', '-c', f'safe.directory={UPSTREAM.as_posix()}', '-C', str(UPSTREAM)]
    commit = subprocess.check_output([*git, 'rev-parse', 'HEAD'], text=True).strip()
    if commit != COMMIT:
        raise ValueError(f'Expected upstream commit {COMMIT}, got {commit}')
    subprocess.run([*git, 'diff', '--quiet', 'HEAD', '--', 'ampero2', 'docs/captures', 'tests/fixtures'], check=True)

    catalog_text = (UPSTREAM / CATALOG).read_text(encoding='utf-8')
    catalog_data = json.loads(catalog_text)
    model_lines = [n for n, line in enumerate(catalog_text.splitlines(), 1) if line.startswith('"code":')]
    model_entries = [(category, model) for category in catalog_data['categories'] for model in category['models']]
    catalog = {}
    for (category, model), line in zip(model_entries, model_lines, strict=True):
        catalog[category['index'], model['code']] = {
            **model,
            'model_code': f'0x{model["code"]:08X}',
            'category': category['name'],
            'category_index': category['index'],
            'catalog_line': line,
        }
    assert len(catalog) == len(model_entries)

    with redirect_stdout(sys.stderr):
        presets = verify()
    for raw in presets.values():
        prst_sections = inspect_sections(raw, 0, SECTION_LENGTHS)
    corpus = inspect_catalog(catalog, presets)

    sys.path.insert(0, str(UPSTREAM))
    usb_lengths = (*SECTION_LENGTHS[:7], 266, *SECTION_LENGTHS[8:])
    images = []
    for source, raw in usb_images():
        usb_sections = inspect_sections(raw, 4, usb_lengths)
        assert all(key == (0xFF, 0xFFFFFFFF) or key in catalog for key in slot_models(raw, 188)), source
        extension_offset = usb_sections[7]['body_offset'] + SECTION_LENGTHS[7]
        assert struct.unpack_from('<24f', raw, extension_offset) == (0,) * 12 + (600,) * 12, source
        images.append({'source': source, 'sha256_decoded': hashlib.sha256(raw).hexdigest()})

    print(json.dumps({
        'upstream_commit': commit,
        'catalog_path': CATALOG,
        'catalog_sha256_utf8_lf': hashlib.sha256(catalog_text.encode('utf-8')).hexdigest(),
        'catalog_source': catalog_data['source'],
        'catalog_models': len(catalog),
        'catalog_unique_codes': len({code for _, code in catalog}),
        'catalog_categories': {c['name']: len(c['models']) for c in catalog_data['categories']},
        'catalog_widgets': sum(len(m['params']) for m in catalog.values()),
        'prst_sections': prst_sections,
        'usb_sections': usb_sections,
        'usb_images': images,
        'corpus': corpus,
    }, ensure_ascii=False, indent=2, allow_nan=False))


if __name__ == '__main__':
    main()
