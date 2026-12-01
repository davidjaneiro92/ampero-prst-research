#!/usr/bin/env python3
"""Read one PRST export or compare two exports by section. Prints JSON."""

import argparse
import base64
import hashlib
import json
from itertools import groupby, zip_longest
from pathlib import Path
import struct
import sys


ROOT = Path(__file__).resolve().parents[1]
SECTION_LENGTHS = (10, 101, 6, 15, 72, 6439, 540)
EXPORT_LAYOUTS = {
    7605: (*SECTION_LENGTHS, 170, 91, 81),
    7701: (*SECTION_LENGTHS, 266, 91, 81),
}
HEADER = struct.Struct('<II')


def decode_export(file_bytes: bytes) -> bytes:
    """Reuse the upstream LZO1X decoder while reading the PRST envelope."""
    encoded = json.loads(base64.b64decode(file_bytes.strip(), validate=True))
    if not isinstance(encoded, list) or any(type(value) is not int or not 0 <= value <= 255 for value in encoded):
        raise ValueError('Expected a JSON array of bytes in the PRST envelope')

    import lzokay
    from ampero2.patch import _lzo

    try:
        return _lzo(bytes(encoded))
    except lzokay.LzokayError as error:
        raise ValueError(f'Invalid LZO1X stream: {error}') from error


def read_sections(image: bytes) -> list[dict]:
    sizes = EXPORT_LAYOUTS.get(len(image))
    if sizes is None:
        raise ValueError(f'Unsupported PRST size: {len(image)} decoded bytes')

    sections = []
    offset = 0
    for index, size in enumerate(sizes):
        tag, length = HEADER.unpack_from(image, offset)
        if (tag, length) != (index, size):
            raise ValueError(f'Invalid section {index} at offset {offset}: tag {tag}, length {length}')
        body_offset = offset + HEADER.size
        sections.append({'tag': tag, 'header_offset': offset, 'body_offset': body_offset, 'length': length})
        offset = body_offset + length
    return sections


def text(raw: bytes) -> str:
    return raw.split(b'\0', 1)[0].decode('ascii', errors='replace')


def describe_image(image: bytes, sections: list[dict]) -> dict:
    order = list(image[172:184])
    if sorted(order) != list(range(12)):
        raise ValueError('Expected a permutation of the 12 physical slots')
    codes = struct.unpack_from('<12I', image, 196)
    return {
        'name': text(image[30:47]),
        'decoded_size': len(image),
        'sha256_decoded': hashlib.sha256(image).hexdigest(),
        'sections': sections,
        'order': order,
        'category_indices': list(image[184:196]),
        'model_codes': [None if code == 0xFFFFFFFF else f'0x{code:08X}' for code in codes],
        'scene_names': [text(image[offset:offset + 8]) for offset in range(6651, 6691, 8)],
        'scene_tempos': list(struct.unpack_from('<5H', image, 6322)),
        'scene_flags': [list(image[offset:offset + 12]) for offset in range(6252, 6312, 12)],
    }


def differences(before: bytes, after: bytes, before_sections: list[dict], after_sections: list[dict]) -> list[dict]:
    """Return contiguous changes relative to each section body."""
    changes = []
    for left, right in zip(before_sections, after_sections, strict=True):
        a, b = left['body_offset'], right['body_offset']
        a_body = before[a:a + left['length']]
        b_body = after[b:b + right['length']]
        byte_pairs = zip_longest(a_body, b_body)
        for changed, group in groupby(enumerate(byte_pairs), key=lambda pair: pair[1][0] != pair[1][1]):
            if not changed:
                continue
            positions = [index for index, _ in group]
            first, end = positions[0], positions[-1] + 1
            changes.append({
                'tag': left['tag'],
                'relative_offset': first,
                'before_offset': a + first if first < len(a_body) else None,
                'after_offset': b + first if first < len(b_body) else None,
                'before_hex': a_body[first:end].hex(' '),
                'after_hex': b_body[first:end].hex(' '),
            })
    return changes


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('before', type=Path)
    parser.add_argument('after', type=Path, nargs='?')
    args = parser.parse_args()
    sys.path.insert(0, str(ROOT / 'vendor/hotone-ampero-2'))
    try:
        before = decode_export(args.before.read_bytes())
        before_sections = read_sections(before)
        report = describe_image(before, before_sections)
        if args.after is not None:
            after = decode_export(args.after.read_bytes())
            after_sections = read_sections(after)
            report = {
                'before': report,
                'after': describe_image(after, after_sections),
                'section_changes': differences(before, after, before_sections, after_sections),
            }
    except (OSError, ValueError, ImportError) as error:
        parser.exit(1, f'{error}\n')

    print(json.dumps(report, indent=2, ensure_ascii=False))


if __name__ == '__main__':
    main()
