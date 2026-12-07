"""Offline evidence checks only. Sole-clearance failures remain visible."""
import json,unittest,argparse
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--evidence',required=True);args=p.parse_args()
DATA=json.loads(Path(args.evidence).read_text(encoding='utf-8'))
class PrototypeChecks(unittest.TestCase):
    def test_sources_unchanged(self):self.assertTrue(all(DATA['sourcesUnchanged'].values()))
    def test_original_skeleton(self):
        f=DATA['fbxRoundtrip'];self.assertEqual(f['bones'],45);self.assertTrue(f['namesAndParentsEqual']);self.assertLess(f['restMatrixMaxDifference'],1e-5)
    def test_six_real_actions(self):
        names=[x['name'] for x in DATA['fbxRoundtrip']['actions']]
        self.assertEqual(len(names),6)
        for n in ('Idle','Walk','Run','SwordSlash','Hit','Collapse'):self.assertTrue(any(x.endswith('Goblin_'+n) for x in names))
    def test_geometry_weights_uv(self):
        self.assertEqual(len(DATA['fbxRoundtrip']['meshes']),3)
        for n,m in DATA['fbxRoundtrip']['meshes'].items():
            with self.subTest(mesh=n):
                self.assertTrue(m['sameVertexCount']);self.assertTrue(m['sameWeightsAtSixDecimals']);self.assertLessEqual(m['maxVertexDifference'],1e-6);self.assertEqual(m['uvLayers'],1)
    def test_no_scale_animation(self):self.assertLess(DATA['maxScaleDeviation'],2e-5)
    def test_rotation_continuity(self):self.assertGreater(DATA['minimumAdjacentQuaternionDot'],0)
    def test_finite_deformation(self):self.assertTrue(all(x['finiteAllThreeLODs'] for x in DATA['clips']))
    def test_loops(self):
        loops=[x for x in DATA['clips'] if x['loopEndpointMaxVertexDifferenceMeters'] is not None];self.assertEqual(len(loops),3)
        for x in loops:
            with self.subTest(clip=x['clip']):self.assertLess(x['loopEndpointMaxVertexDifferenceMeters'],1e-5)
    def test_ankle_stance_markers(self):
        for x in DATA['clips']:
            if x['stanceAnkleStepPairs']:
                with self.subTest(clip=x['clip']):self.assertLess(x['maximumStanceAnkleStepSlipMeters'],1e-5)
    def test_sampled_sole_clearance_against_preview_plane(self):
        # Geometric check, not acceptance of arbitrary penetration. Do not relax
        # this to make the prototype pass. Current floor is z=-0.012m.
        for x in DATA['clips']:
            with self.subTest(clip=x['clip']):self.assertGreaterEqual(x['minimumSampledWorldZ'],-.012-1e-3)
unittest.main(argv=['offline-prototype'],verbosity=2)
