import unittest
from main import score, normalize, summary, run_rows, optimize
from veri_hazirla import sec


class TestPilot(unittest.TestCase):
    def test_score(self):
        self.assertEqual(score('The Paris.', ['Paris']), (1, 1.0))
        self.assertEqual(score('NO_ANSWER', []), (1, 1.0))
        self.assertEqual(score('Paris', []), (0, 0.0))
        self.assertAlmostEqual(score('New York City', ['New York'])[1], 0.8)

    def test_split(self):
        raw = {'data': [{'title': str(i), 'paragraphs': [{'context': 'x', 'qas': [
            {'id': f'{i}-{j}', 'question': 'q', 'answers': [] if j%2 else [{'text':'x'}], 'is_impossible': bool(j%2)}
            for j in range(20)]}]} for i in range(4)]}
        data = sec(raw)
        a, b = data['gelistirme'], data['test']
        self.assertEqual((len(a),len(b)), (20,20))
        self.assertFalse({r['title'] for r in a} & {r['title'] for r in b})
        self.assertEqual(sum(bool(r['answers']) for r in a), 10)
        self.assertEqual(sec(raw), data)

    def test_pipeline_mock(self):
        def fake(prompt):
            return {'answer':'x', 'seconds':0.1, 'total_tokens':5}
        rows = [{'id':'1','question':'q','context':'x','answers':['x']}]
        results = run_rows(fake, 'prompt', rows, 'V1', 'Test')
        self.assertEqual(summary(results)['exact_match_pct'], 100)
        self.assertEqual(optimize(fake, rows, results)['answer'], 'x')


if __name__ == '__main__':
    unittest.main()
