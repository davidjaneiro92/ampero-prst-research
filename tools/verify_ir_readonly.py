#!/usr/bin/env python3
"""Optional read-only audio verification: pip install numpy soundfile."""
import io,json,hashlib,zipfile
from pathlib import Path
import numpy as np
import soundfile as sf
root=Path(__file__).resolve().parents[1]
data=json.loads((root/'evidencias/ampero_research_readonly.json').read_text(encoding='utf-8'))
with zipfile.ZipFile(root/'corpus/originais/IMPULSE+RESPONSE.zip') as z:
    for ref in data['irs']:
        b=z.read(ref['file']); assert hashlib.sha256(b).hexdigest()==ref['sha256']
        with sf.SoundFile(io.BytesIO(b)) as f:
            x=f.read(always_2d=True,dtype='float64')
            assert (f.samplerate,f.channels,f.subtype,len(x))==(ref['sample_rate'],ref['channels'],ref['subtype'],ref['samples'])
            peak=float(20*np.log10(np.max(np.abs(x))))
            peak_idx=int(np.unravel_index(np.abs(x).argmax(),x.shape)[0])
            cut=round(f.samplerate*2048/44100)
            energy=float(100*np.sum(x[:cut]**2)/np.sum(x**2))
            assert np.isclose(peak,ref['peak_dbfs'],atol=1e-9)
            assert peak_idx==ref['peak_sample']
            assert np.isclose(energy,ref['energy_in_46ms_pct'],atol=1e-9)
            assert np.isclose(len(x)*1000/f.samplerate,ref['duration_ms'],atol=1e-9)
            print(f'OK {ref["file"]}: {f.samplerate} Hz, {f.channels} ch, {f.subtype}, {len(x)} frames, {peak:.9f} dBFS, peak frame {peak_idx}, energy {energy:.9f}%')
print('6 WAV: headers, hashes, duration, peak and energy reproduced. No audio written.')
