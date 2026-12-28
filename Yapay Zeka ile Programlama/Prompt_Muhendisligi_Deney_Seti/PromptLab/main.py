import csv
import getpass
import json
import os
import re
import string
import time
from collections import Counter
from datetime import datetime, timezone
from pathlib import Path
from urllib.request import Request, urlopen
from urllib.error import HTTPError
from veri_hazirla import DATA, ROOT

V1 = 'Answer the question using the passage. Return only the answer text. If no answer exists, return NO_ANSWER.'
NO = 'NO_ANSWER'


def normalize(text):
    text = text.lower().translate(str.maketrans('', '', string.punctuation))
    return ' '.join(re.sub(r'\b(a|an|the)\b', ' ', text).split())


def score(answer, references):
    if not references:
        return (1, 1.0) if answer.strip() == NO else (0, 0.0)
    pred = normalize(answer)
    exact, f1 = 0, 0.0
    for ref in references:
        gold = normalize(ref)
        exact = max(exact, int(pred == gold))
        p, g = pred.split(), gold.split()
        overlap = sum((Counter(p) & Counter(g)).values())
        f1 = max(f1, 2 * overlap / (len(p) + len(g)) if p or g else 1.0)
    return exact, f1


def call(key, model, prompt):
    url = f'https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent'
    payload = {'contents': [{'parts': [{'text': prompt}]}],
               'generationConfig': {'temperature': 0, 'maxOutputTokens': 2048}}
    request = Request(url, data=json.dumps(payload).encode(), headers={
        'Content-Type': 'application/json', 'x-goog-api-key': key})
    start = time.perf_counter()
    try:
        with urlopen(request, timeout=90) as response:
            data = json.load(response)
    except HTTPError as error:
        raise RuntimeError(f'Gemini API HTTP {error.code}. Model, anahtar, kota ve faturalandirmayi kontrol et.') from None
    parts = data.get('candidates', [{}])[0].get('content', {}).get('parts', [])
    answer = ''.join(p.get('text', '') for p in parts if not p.get('thought')).strip()
    if not answer:
        raise RuntimeError('Gemini bos yanit verdi. Deney tamamlanmadi.')
    usage = data.get('usageMetadata', {})
    return {'answer': answer, 'seconds': round(time.perf_counter()-start, 3),
            'input_tokens': usage.get('promptTokenCount'),
            'output_tokens': usage.get('candidatesTokenCount'),
            'thinking_tokens': usage.get('thoughtsTokenCount'),
            'total_tokens': usage.get('totalTokenCount'),
            'actual_model': data.get('modelVersion', model)}


def run_rows(api, prompt, rows, version, phase):
    results = []
    for n, row in enumerate(rows, 1):
        request = prompt + '\n\nPassage:\n' + row['context'] + '\n\nQuestion:\n' + row['question']
        out = api(request)
        exact, f1 = score(out['answer'], row['answers'])
        result = {'phase': phase, 'version': version, 'id': row['id'],
                  'question': row['question'], 'references': row['answers'], **out,
                  'exact_match': exact, 'f1': round(f1, 4),
                  'unsupported_answer': int(not row['answers'] and out['answer'] != NO)}
        results.append(result)
        print(f'{phase} {version} {n}/{len(rows)}: {"Dogru" if exact else "Tam eslesmedi"} | {out["answer"][:90]}', flush=True)
    return results


def optimize(api, rows, results):
    feedback = [{'passage': row['context'], 'question': row['question'],
                 'expected': row['answers'] or [NO], 'actual': result['answer'],
                 'exact_match': result['exact_match']}
                for row, result in zip(rows, results)]
    request = ('Improve these general instructions for extractive question answering. '
               'Keep the output contract: return only a verbatim passage span or NO_ANSWER if unsupported. '
               'Use the development feedback to fix weaknesses; do not include specific examples, answers or questions. '
               'Return only the revised general instruction, no markdown.\nOriginal: ' + V1 +
               '\nDevelopment feedback: ' + json.dumps(feedback, ensure_ascii=False))
    return api(request)


def summary(rows):
    n = len(rows)
    tokens = [r['total_tokens'] for r in rows]
    return {'n': n, 'exact_match_pct': round(100*sum(r['exact_match'] for r in rows)/n, 2),
            'f1_pct': round(100*sum(r['f1'] for r in rows)/n, 2),
            'unsupported_answers': sum(r['unsupported_answer'] for r in rows),
            'avg_seconds': round(sum(r['seconds'] for r in rows)/n, 3),
            'total_tokens': sum(tokens) if all(t is not None for t in tokens) else None}


def main():
    if not DATA.exists():
        raise RuntimeError('Once python veri_hazirla.py calistir.')
    data = json.loads(DATA.read_text(encoding='utf-8'))
    key = os.environ.get('GEMINI_API_KEY') or getpass.getpass('Gemini API anahtari (gizli): ')
    if not key.strip():
        raise RuntimeError('API anahtari bos.')
    model = os.environ.get('GEMINI_MODEL') or input('Model [gemini-3.5-flash-lite]: ').strip() or 'gemini-3.5-flash-lite'
    if not re.fullmatch(r'[A-Za-z0-9._-]+', model):
        raise RuntimeError('Gecersiz model adi.')
    print('Pilot deney: 2 gelistirme + 4 bagimsiz test sorusu; toplam 11 API istegi.')
    if input('API kotasi/ucreti olabilir. Baslatilsin mi? (e/h): ').strip().lower() != 'e':
        return
    api = lambda prompt: call(key, model, prompt)
    dev, test = data['gelistirme'][:2], data['test'][:4]
    before = run_rows(api, V1, dev, 'V1', 'Gelistirme')
    generated = optimize(api, dev, before)
    v2 = generated['answer']
    print('\nV1:', V1, '\nV2 (otomatik):', v2, '\n', flush=True)
    a = run_rows(api, V1, test, 'V1', 'Test')
    b = run_rows(api, v2, test, 'V2', 'Test')
    report = {'date_utc': datetime.now(timezone.utc).isoformat(), 'requested_model': model,
              'V1': summary(a), 'V2': summary(b), 'optimization_call': generated,
              'note': 'Small pilot, no statistical claim. Optimization token usage is separate.'}
    folder = ROOT / 'results' / datetime.now(timezone.utc).strftime('%Y%m%d_%H%M%S')
    folder.mkdir(parents=True, exist_ok=False)
    (folder/'prompts.json').write_text(json.dumps({'V1': V1, 'V2': v2}, ensure_ascii=False, indent=2), encoding='utf-8')
    (folder/'ozet.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
    with (folder/'sonuclar.csv').open('w', encoding='utf-8-sig', newline='') as f:
        writer = csv.DictWriter(f, fieldnames=list(a[0]))
        writer.writeheader()
        writer.writerows(before + a + b)
    print('\n--- BAGIMSIZ TEST SONUCLARI ---')
    for v in ('V1', 'V2'):
        print(v, report[v])
    print('Iyilestirme istegi toplam token:', generated['total_tokens'])
    print('Sonuclar:', folder.relative_to(ROOT))
    print('V2 her zaman daha iyi olmayabilir. Bu bir pilot deneydir.')


if __name__ == '__main__':
    try:
        main()
    except (RuntimeError, OSError, ValueError) as e:
        print('Hata:', e)
        raise SystemExit(1)
