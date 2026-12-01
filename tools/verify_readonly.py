#!/usr/bin/env python3
"""Read-only verification using liblzo2 or lzokay.
Never sends USB messages, never writes presets, never modifies corpus.
"""
import base64, ctypes as C, ctypes.util, hashlib, json, math, os, struct, zipfile
from pathlib import Path
ROOT = Path(__file__).resolve().parents[1]
DATA = json.loads((ROOT/'evidencias/ampero_research_readonly.json').read_text(encoding='utf-8'))
PRESET_SIZE = 7605
LIB = os.environ.get('LZO_LIBRARY') or ctypes.util.find_library('lzo2')
if LIB:
    native_decompress = C.CDLL(LIB).lzo1x_decompress_safe
    native_decompress.argtypes = [C.c_void_p, C.c_size_t, C.c_void_p, C.POINTER(C.c_size_t), C.c_void_p]
    native_decompress.restype = C.c_int


def decompress_preset(src: bytes) -> bytes:
    if LIB:
        dst = C.create_string_buffer(PRESET_SIZE)
        size = C.c_size_t(len(dst))
        result = native_decompress(src, len(src), dst, C.byref(size), None)
        if result or size.value != PRESET_SIZE:
            raise ValueError(f'LZO: {result}, len={size.value}')
        return dst.raw

    try:
        import lzokay
    except ImportError as error:
        raise SystemExit('Install lzokay or set LZO_LIBRARY to a compatible liblzo2.') from error

    raw = lzokay.decompress(src, PRESET_SIZE)
    # lzokay 2.1 pads short output to the buffer size. Check that all bytes were needed.
    try:
        lzokay.decompress(src, PRESET_SIZE - 1)
    except lzokay.OutputOverrunError:
        return raw
    raise ValueError(f'Preset decoded to fewer than {PRESET_SIZE} bytes')

def sha(b): return hashlib.sha256(b).hexdigest()
def decode(b):
    arr = json.loads(base64.b64decode(b.strip(),validate=True))
    assert isinstance(arr,list) and all(type(x) is int and 0<=x<=255 for x in arr)
    return decompress_preset(bytes(arr))

def text(b): return b.split(b'\0',1)[0].decode('ascii',errors='replace')
def verify():
    for name, digest in DATA['sources'].items():
        assert sha((ROOT/'corpus/originais'/name).read_bytes())==digest,name
    expected={x['file']:x for x in DATA['presets']}; rows={}
    with zipfile.ZipFile(ROOT/'corpus/originais/PRESETS.zip') as z:
        for item in sorted(z.namelist()):
            if not item.endswith('.prst') or item.startswith('__MACOSX/'): continue
            name=Path(item).name; b=decode(z.read(item)); ref=expected[name]; rows[name]=b
            assert sha(b)==ref['sha256_decoded'],name
            assert text(b[30:47])==ref['name']
            assert list(b[172:184])==ref['order'] and sorted(b[172:184])==list(range(12))
            codes=struct.unpack_from('<12I',b,196)
            assert [None if x==0xffffffff else f'0x{x:08X}' for x in codes]==ref['model_codes']
            for s in range(5):
                for k in range(12):
                    v=struct.unpack_from('<25f',b,252+s*1200+k*100)
                    assert all(math.isfinite(x) for x in v)
                    assert list(v)==ref['parameters'][s][k],(name,s,k)
                assert list(b[6252+s*12:6264+s*12])==ref['powers'][s]
                assert text(b[6651+s*8:6659+s*8])==ref['scenes'][s]
            assert list(struct.unpack_from('<5H',b,6322))==ref['tempos']
            assert list(struct.unpack_from('<5H',b,6312))==ref['volume_candidates']
            assert list(b[149:156])==ref['footswitch_candidates']
            print('OK',name)
    assert len(rows)==len(expected)==30
    from collections import Counter
    for i, vals in enumerate(zip(*rows.values())):
        assert dict(Counter(map(str,vals)))==DATA['byte_distributions'][i],i
    const=sum(len(set(v))==1 for v in zip(*rows.values()))
    assert const==6348
    with zipfile.ZipFile(ROOT/'corpus/originais/IMPULSE+RESPONSE.zip') as z:
        for ir in DATA['irs']:
            assert sha(z.read(ir['file']))==ir['sha256'],ir['file']
            print('OK',ir['file'])
    print('30 presets; 45000 floats; 7605 distributions; 6 IR hashes. Read-only checks passed.')
    return rows
if __name__=='__main__': verify()
