"""Offline regression of the anatomical grip correction, not Unity validation."""
import argparse,json,unittest
from pathlib import Path
p=argparse.ArgumentParser()
p.add_argument('--evidence',required=True)
p.add_argument('--output',required=True)
a=p.parse_args()
D=json.loads(Path(a.evidence).read_text(encoding='utf-8'))
class HandChecks(unittest.TestCase):
    def test_baseline_preserved(self): self.assertTrue(D['baselineUnchanged'])
    def test_only_right_forearm_and_wrist_changed(self):
        self.assertFalse(D['unexpectedChanges'])
        self.assertEqual(len(D['changedChannels']),48)
        self.assertEqual(D['unchangedCurves'],2652)
    def test_thumb_side_detects_old_error_and_new_fix(self):
        for name,c in D['clips'].items():
            with self.subTest(clip=name):
                self.assertLess(c['baselineMinimumBladeDotThumbSide'],-.8)
                self.assertGreater(c['minimumBladeDotThumbSide'],.8)
    def test_elbow_and_wrist_positions_preserved(self):
        for c in D['clips'].values(): self.assertLess(c['maximumJointHeadDifference'],1e-5)
    def test_blade_direction_preserved(self):
        for c in D['clips'].values(): self.assertLess(c['maximumBladeAxisDifference'],1e-5)
    def test_no_mirrored_transforms(self):
        for c in D['clips'].values(): self.assertGreater(c['minimumTransformDeterminant'],0)
    def test_socket_stable_all_baked_frames(self):
        for c in D['clips'].values(): self.assertLess(c['maximumSwordSocketDrift'],1e-4)
    def test_all_three_lods_floor_original_1mm_tolerance(self):
        for c in D['clips'].values(): self.assertGreaterEqual(c['minimumAllBakedFramesAllLodsZ'],-.013)
out=Path(a.output)
if out.exists(): raise RuntimeError('New report required')
with out.open('x',encoding='utf-8') as stream:
    result=unittest.TextTestRunner(stream=stream,verbosity=2).run(unittest.defaultTestLoader.loadTestsFromTestCase(HandChecks))
print(out.read_text(encoding='utf-8'))
raise SystemExit(0 if result.wasSuccessful() else 1)
