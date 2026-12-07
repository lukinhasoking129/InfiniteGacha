"""Lossless staging of actual Unity JPEGs for the local encoding workflow; no invented frames."""
import json, sys
from pathlib import Path
from PIL import Image

baseline, candidate, destination = map(Path, sys.argv[1:])
if destination.exists():
    raise RuntimeError('Never overwrite encoding preparation')
destination.mkdir(parents=True)
for label, source in [('Baseline', baseline), ('Candidate', candidate)]:
    if not (source / 'result.txt').read_text(encoding='utf-8').startswith('PASS '):
        raise RuntimeError('Passing actual capture receipt required')
    output = destination / label
    output.mkdir()
    for index in range(120):
        with Image.open(source / 'Frames' / f'{index:04d}.jpg') as frame:
            if frame.size != (1280, 720):
                raise RuntimeError('Unexpected actual capture size')
            frame.load()
            frame.save(output / f'{index:04d}.png', compress_level=2)
(destination / 'source.json').write_text(json.dumps({'Baseline': str(baseline), 'Candidate': str(candidate), 'frames': 120, 'processing': 'JPEG decoded to lossless PNG only. No resizing, frame synthesis or retouching.'}, indent=2), encoding='utf-8')
