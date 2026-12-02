"""CyberGear'ın yerel önizlemesini tarayıcıda açar."""

from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import threading
import webbrowser

klasor = Path(__file__).resolve().parent
istekleri_karsila = partial(SimpleHTTPRequestHandler, directory=str(klasor))

try:
    sunucu = ThreadingHTTPServer(("127.0.0.1", 8000), istekleri_karsila)
except OSError:
    sunucu = ThreadingHTTPServer(("127.0.0.1", 0), istekleri_karsila)

with sunucu:
    adres = f"http://127.0.0.1:{sunucu.server_port}/"
    print(f"CyberGear acildi: {adres}\nDurdurmak icin bu pencereyi kapatin.", flush=True)
    threading.Thread(target=webbrowser.open, args=(adres,), daemon=True).start()
    try:
        sunucu.serve_forever()
    except KeyboardInterrupt:
        pass
