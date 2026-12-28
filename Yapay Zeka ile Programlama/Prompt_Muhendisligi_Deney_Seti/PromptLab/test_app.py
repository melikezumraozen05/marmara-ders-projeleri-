import unittest
from app import execute_experiment, dataset, list_runs, run_info

class TestApp(unittest.TestCase):
    def test_archived_data(self):
        d = dataset()
        self.assertEqual([len(d[k]) for k in ("gelistirme", "test")], [20, 20])
        self.assertFalse(set(x["title"] for x in d["gelistirme"]) & set(x["title"] for x in d["test"]))
        r = next(r for r in list_runs() if r["id"] == "20261209_114020")
        self.assertEqual(r["report"]["V1"]["total_tokens"], 1388)
        self.assertEqual(r["report"]["V2"]["total_tokens"], 1548)
    def test_turkish_display(self):
        info=run_info()
        trans=info["translations"]
        self.assertEqual(len(trans["dataset"]),40)
        self.assertTrue(all(r["id"] in trans["dataset"] for rows in info["dataset"].values() for r in rows))
        self.assertIn("metni kullanarak",info["base_prompt"])
        self.assertEqual(trans["answers"]["connection-oriented operations"],"Bağlantı yönelimli işlemler")
        self.assertEqual(info["runs"][0]["report"]["V1"]["total_tokens"],1388)
    def test_pipeline(self):
        calls=[]
        dev = [{"id":"dev","question":"DEV_QUESTION","context":"dev context","answers":["x"]}]
        test = [{"id":"test","question":"HELD_OUT_QUESTION","context":"test context","answers":["x"]}]
        def fake(prompt):
            calls.append(prompt)
            return {"answer":"improved prompt" if prompt.startswith("Improve these") else "x",
                    "seconds":0.1,"input_tokens":4,"output_tokens":1,"total_tokens":5}
        report, prompts, rows = execute_experiment(fake, "initial", dev, test)
        self.assertEqual(len(calls),4)
        self.assertNotIn("HELD_OUT_QUESTION", calls[1])
        self.assertEqual(prompts["V2"],"improved prompt")
        self.assertEqual(report["V1"]["exact_match_pct"],100)
        self.assertEqual(report["V2"]["exact_match_pct"],100)
        self.assertEqual(len(rows),3)
if __name__=="__main__":
    unittest.main()
