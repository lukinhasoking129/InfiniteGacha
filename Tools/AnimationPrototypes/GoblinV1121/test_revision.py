"""Offline assertions on measured revision evidence, not artistic acceptance."""
import argparse,json,unittest
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--evidence',required=True);a=p.parse_args()
data=json.loads(Path(a.evidence).read_text(encoding='utf-8'))['clips']
class RevisionChecks(unittest.TestCase):
    def test_anatomical_wrist(self):
        self.assertEqual(len(data),6)
        for name,c in data.items():
            with self.subTest(clip=name):self.assertTrue(c['passesUnchangedWristRelativeRotation'])
    def test_all_baked_frames_floor(self):
        for name,c in data.items():
            with self.subTest(clip=name):self.assertTrue(c['passesSampledFloorAt1mmTolerance'])
    def test_rigid_sword_attachment(self):
        for name,c in data.items():
            with self.subTest(clip=name):self.assertTrue(c['passesSwordSocketRigidAttachment'])
    def test_gaze_axis_raised(self):
        # Proxy only; this does not certify eyes or natural neck anatomy.
        for name,c in data.items():
            with self.subTest(clip=name):self.assertGreater(c['minimumGazeProxyIncreaseVsOldDegrees'],0)
unittest.main(argv=['revision-evidence'],verbosity=2)
