"""Offline evidence gates for thumb placement; not artistic or engine acceptance."""
import argparse,json,unittest
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--evidence',required=True);p.add_argument('--rejected',required=True);p.add_argument('--output',required=True)
a=p.parse_args();D=json.loads(Path(a.evidence).read_text());R=json.loads(Path(a.rejected).read_text())
class ThumbChecks(unittest.TestCase):
    def test_baseline_preserved(self):self.assertTrue(D['baselineUnchanged'])
    def test_only_three_thumb_rotation_paths_changed(self):
        self.assertFalse(D['unexpectedChanges']);self.assertEqual(D['unchangedCurves'],2628)
        self.assertEqual(len(D['changedChannels']),72)
        allowed={'pose.bones["Bone_%03d"].rotation_quaternion'%n for n in (32,31,30)}
        self.assertTrue(all(x['path'] in allowed for x in D['changedChannels']))
    def test_old_internal_position_and_new_outside_position(self):
        for n,c in D['candidate'].items():
            with self.subTest(clip=n):
                self.assertLess(D['baseline'][n]['minimumThumbOutsideDepth'],0)
                self.assertGreater(c['minimumThumbOutsideDepth'],.05)
    def test_no_interior_crossings_in_measured_weighted_regions(self):
        for c in D['candidate'].values():self.assertEqual(c['maximumThumbFingerCrossings'],0)
    def test_all_239_baked_frames_checked(self):
        self.assertEqual(len(D['candidate']),6)
        self.assertEqual(sum(c['sampledFrames'] for c in D['candidate'].values()),239)
    def test_all_three_lods_measured_not_only_lod0(self):
        for c in D['candidate'].values():
            self.assertEqual(len(c['allSampledLods']),3)
            for lod in c['allSampledLods'].values():
                self.assertEqual(lod['sampledFrames'],c['sampledFrames'])
                self.assertEqual(lod['maximumCrossings'],0)
                self.assertGreater(lod['minimumOutsideDepth'],.05)
    def test_floor_all_three_lods_original_tolerance(self):
        for c in D['candidate'].values():self.assertGreaterEqual(c['minimumAllBakedFramesAllLodsZ'],-.013)
    def test_blade_still_exits_radial_side(self):
        for c in D['candidate'].values():self.assertGreater(c['minimumBladeDotThumbSide'],.8)
    def test_sword_attachment_stable(self):
        for c in D['candidate'].values():self.assertLess(c['maximumSwordSocketDrift'],1e-4)
    def test_rejected_revision_failures_remain_recorded(self):
        self.assertGreater(R['candidate']['Idle']['maximumThumbFingerCrossings'],0)
        self.assertLess(R['candidate']['Collapse']['minimumAllBakedFramesAllLodsZ'],-.013)
out=Path(a.output)
if out.exists():raise RuntimeError('New output required')
with out.open('x',encoding='utf-8') as stream:
    result=unittest.TextTestRunner(stream=stream,verbosity=2).run(unittest.defaultTestLoader.loadTestsFromTestCase(ThumbChecks))
print(out.read_text(encoding='utf-8'))
raise SystemExit(0 if result.wasSuccessful() else 1)
