import json
import random
from pathlib import Path
from urllib.request import urlopen

URL = 'https://rajpurkar.github.io/SQuAD-explorer/dataset/dev-v2.0.json'
ROOT = Path(__file__).resolve().parent
DATA = ROOT / 'datasets' / 'squad_ornek.json'


def sec(raw):
    rng = random.Random(42)
    articles = list(raw['data'])
    rng.shuffle(articles)
    middle = len(articles) // 2
    result = {}
    for name, group, count in [('gelistirme', articles[:middle], 10),
                               ('test', articles[middle:], 10)]:
        yes, no = [], []
        for article in group:
            for p in article['paragraphs']:
                for q in p['qas']:
                    answers = [a['text'] for a in q['answers'] if a['text'].strip()]
                    row = {'id': q['id'], 'title': article['title'],
                           'context': p['context'], 'question': q['question'],
                           'answers': answers}
                    if q.get('is_impossible', False):
                        row['answers'] = []
                        no.append(row)
                    elif answers:
                        yes.append(row)
        if min(len(yes), len(no)) < count:
            raise ValueError('Yeterli dengeli veri yok.')
        # Dönüşümlü sıralama: küçük gösterim de dengeli kalır.
        result[name] = [r for pair in zip(rng.sample(yes, count), rng.sample(no, count)) for r in pair]
    return result


def main():
    print('SQuAD 2.0 verisi indiriliyor...')
    with urlopen(URL, timeout=60) as response:
        raw = json.load(response)
    data = sec(raw)
    DATA.parent.mkdir(exist_ok=True)
    DATA.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding='utf-8')
    for name, rows in data.items():
        print(f'{name}: {len(rows)} soru, {sum(bool(r["answers"]) for r in rows)} cevapli, {sum(not r["answers"] for r in rows)} cevapsiz')
    print('Kaynak:', URL)
    print('Kaydedildi:', DATA.relative_to(ROOT))
    print('Ornek soru:', data['test'][0]['question'])


if __name__ == '__main__':
    main()
