"""PromptLab: localhost web app using only Python standard library."""
from __future__ import annotations
import argparse
import csv
import json
import os
import re
import secrets
import threading
import uuid
import webbrowser
from datetime import datetime, timezone
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import urlparse

from main import V1, score, call, summary
from veri_hazirla import DATA, ROOT

WEB = ROOT / "web"
RESULTS = ROOT / "results"
TOKEN = secrets.token_urlsafe(32)
LOCK = threading.Lock()
JOB = {"status": "idle", "done": 0, "total": 0, "message": ""}
NO = "NO_ANSWER"


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def load_run(folder):
    report = read_json(folder / "ozet.json")
    prompts = read_json(folder / "prompts.json")
    with (folder / "sonuclar.csv").open(encoding="utf-8-sig", newline="") as f:
        rows = list(csv.DictReader(f))
    for row in rows:
        for k in ("seconds", "input_tokens", "output_tokens", "thinking_tokens", "total_tokens", "exact_match", "f1", "unsupported_answer"):
            value = row.get(k)
            row[k] = float(value) if value not in ("", None) else None
    return {"id": folder.name, "report": report, "prompts": prompts, "rows": rows}


def list_runs():
    runs = []
    for folder in sorted(RESULTS.iterdir(), reverse=True):
        if folder.is_dir() and all((folder / n).is_file() for n in ("ozet.json", "prompts.json", "sonuclar.csv")):
            runs.append(load_run(folder))
    return runs


def dataset():
    return read_json(DATA)


def run_info():
    return {"runs": list_runs(), "dataset": dataset(),
            "translations": read_json(ROOT / "datasets" / "turkce_gorunum.json"),
            "base_prompt": "Verilen metni kullanarak soruyu cevapla. Cevabı metindeki özgün dilde ve kelimeleri değiştirmeden, yalnızca cevap metni olarak ver. Metinde yeterli bilgi yoksa NO_ANSWER yaz."}


def progress(**fields):
    with LOCK:
        JOB.update(fields)


def execute_experiment(api, base, dev, test, notify=lambda *_: None):
    """Optimize using development feedback only. Evaluate both on identical held-out rows."""
    records = []
    def evaluate(prompt, rows, version, phase):
        outputs = []
        for row in rows:
            request = f"{prompt}\n\nPassage:\n{row['context']}\n\nQuestion:\n{row['question']}"
            out = api(request)
            exact, f1 = score(out["answer"], row["answers"])
            result = {"phase": phase, "version": version, "id": row["id"],
                      "question": row["question"], "references": row["answers"], **out,
                      "exact_match": exact, "f1": round(f1, 4),
                      "unsupported_answer": int(not row["answers"] and out["answer"] != NO)}
            outputs.append(result)
            records.append(result)
            notify(phase + " " + version)
        return outputs

    before = evaluate(base, dev, "V1", "Gelistirme")
    feedback = [{"passage": row["context"], "question": row["question"],
                 "expected": row["answers"] or [NO], "actual": result["answer"],
                 "exact_match": result["exact_match"]} for row, result in zip(dev, before)]
    instruction = ("Improve these general instructions for extractive question answering. "
                   "Keep the output contract: return only a verbatim passage span or NO_ANSWER if unsupported. "
                   "Use the development feedback to fix weaknesses; do not include specific examples, answers or questions. "
                   "Write the revised instruction in the same language as the original instruction. Return only the revised general instruction, no markdown.\nOriginal: " + base +
                   "\nDevelopment feedback: " + json.dumps(feedback, ensure_ascii=False))
    generated = api(instruction)
    v2 = generated["answer"]
    if not v2.strip():
        raise RuntimeError("Model boş bir prompt üretti.")
    notify("V2 promptu oluşturuldu")
    a = evaluate(base, test, "V1", "Test")
    b = evaluate(v2, test, "V2", "Test")
    return {"V1": summary(a), "V2": summary(b), "optimization_call": generated}, {"V1": base, "V2": v2}, records


def save_run(report, prompts, rows):
    folder = RESULTS / (datetime.now(timezone.utc).strftime("%Y%m%d_%H%M%S") + "_" + uuid.uuid4().hex[:6])
    folder.mkdir(parents=True, exist_ok=False)
    # Completion is marked by the summary, written last.
    (folder / "prompts.json").write_text(json.dumps(prompts, indent=2, ensure_ascii=False), encoding="utf-8")
    with (folder / "sonuclar.csv").open("w", encoding="utf-8-sig", newline="") as f:
        writer = csv.DictWriter(f, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)
    (folder / "ozet.json").write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
    return folder.name


def worker(key, model, base, dev_count, test_count, parent):
    n = 0
    def notify(message):
        nonlocal n
        n += 1
        progress(done=n, message=message)
    try:
        data = dataset()
        report, prompts, rows = execute_experiment(lambda p: call(key, model, p),
            base, data["gelistirme"][:dev_count], data["test"][:test_count], notify)
        report.update(date_utc=datetime.now(timezone.utc).isoformat(), requested_model=model,
                      parent_version=parent, development_count=dev_count, test_count=test_count,
                      note="Pilot; sonuçlar yalnızca seçilen bağımsız test soruları için geçerlidir.")
        run_id = save_run(report, prompts, rows)
        progress(status="done", run_id=run_id, message="Deney tamamlandı ve dosyalara kaydedildi.")
    except Exception as exc:
        # Do not expose any secret or persist incomplete results.
        message = str(exc).replace(key, "[gizli]") if key else str(exc)
        progress(status="error", message=message[:400])


class Handler(BaseHTTPRequestHandler):
    def log_message(self, fmt, *args):
        pass  # API secrets never enter console logs.

    def reply(self, payload, status=200):
        raw = json.dumps(payload, ensure_ascii=False).encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Cache-Control", "no-store")
        self.send_header("Content-Length", len(raw))
        self.end_headers()
        self.wfile.write(raw)

    def valid_host(self):
        return self.headers.get("Host", "").split(":")[0] in ("127.0.0.1", "localhost")

    def do_GET(self):
        if not self.valid_host():
            return self.reply({"error": "Yalnızca yerel bağlantı."}, 403)
        path = urlparse(self.path).path
        if path == "/api/state":
            return self.reply(run_info())
        if path == "/api/job":
            with LOCK:
                return self.reply(dict(JOB))
        allowed = {"/": ("index.html", "text/html; charset=utf-8"),
                   "/style.css": ("style.css", "text/css; charset=utf-8"),
                   "/app.js": ("app.js", "application/javascript; charset=utf-8")}
        if path not in allowed:
            return self.reply({"error": "Dosya bulunamadı."}, 404)
        filename, mime = allowed[path]
        raw = (WEB / filename).read_bytes()
        if path == "/":
            raw = raw.replace(b"__SESSION_TOKEN__", TOKEN.encode())
        self.send_response(200)
        self.send_header("Content-Type", mime)
        self.send_header("Content-Length", len(raw))
        self.send_header("Cache-Control", "no-store")
        self.send_header("X-Content-Type-Options", "nosniff")
        self.send_header("Content-Security-Policy", "default-src 'self'; style-src 'self' 'unsafe-inline'; script-src 'self'; connect-src 'self'; frame-ancestors 'none'")
        self.end_headers()
        self.wfile.write(raw)

    def do_POST(self):
        if not self.valid_host():
            return self.reply({"error": "Yalnızca yerel bağlantı."}, 403)
        if self.path != "/api/run":
            return self.reply({"error": "Bulunamadı."}, 404)
        if self.headers.get("X-Session-Token") != TOKEN:
            return self.reply({"error": "Geçersiz oturum."}, 403)
        try:
            length = int(self.headers.get("Content-Length", "0"))
            if length <= 0 or length > 30000:
                raise ValueError("Geçersiz istek boyutu.")
            p = json.loads(self.rfile.read(length))
            key = str(p.get("key", "")).strip() or os.environ.get("GEMINI_API_KEY", "")
            model = str(p["model"]).strip()
            base = str(p["prompt"]).strip()
            dev = int(p["dev"])
            test = int(p["test"])
            parent = str(p.get("parent", ""))[:120]
            if not key or not re.fullmatch(r"[A-Za-z0-9._-]+", model):
                raise ValueError("API anahtarı ve geçerli model adı gerekli.")
            if not base or len(base) > 12000 or dev not in (2, 4, 10, 20) or test not in (4, 10, 20):
                raise ValueError("Prompt veya deney boyutu geçersiz.")
            if p.get("consent") is not True:
                raise ValueError("API kullanım onayı gerekli.")
        except (KeyError, TypeError, ValueError) as exc:
            return self.reply({"error": str(exc)}, 400)
        with LOCK:
            if JOB["status"] == "running":
                return self.reply({"error": "Bir deney zaten çalışıyor."}, 409)
            JOB.clear()
            JOB.update(status="running", done=0, total=dev+1+test*2, message="Gemini API bağlantısı kuruluyor...")
        threading.Thread(target=worker, args=(key, model, base, dev, test, parent), daemon=True).start()
        return self.reply({"started": True}, 202)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--port", type=int, default=8765)
    parser.add_argument("--no-browser", action="store_true")
    args = parser.parse_args()
    server = ThreadingHTTPServer(("127.0.0.1", args.port), Handler)
    url = f"http://127.0.0.1:{server.server_port}/"
    print("PromptLab:", url, "\nKapatmak icin Ctrl+C.")
    if not args.no_browser:
        threading.Timer(.4, lambda: webbrowser.open(url)).start()
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()


if __name__ == "__main__":
    main()
