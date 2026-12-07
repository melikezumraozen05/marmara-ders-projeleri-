"""Gerçek Gemini anahtarı gerektirmeyen CLI ve API sözleşmesi kontrolleri."""

import io
import json
import os
import tempfile
import unittest
from contextlib import redirect_stdout
from pathlib import Path
from unittest.mock import patch
from urllib.error import HTTPError

import rag


# Soru, beklenen kaynak numarası ve HTTP isteği beklenip beklenmediği.
SORULAR = [
    ("Yarı zamanlı personelin çalışma saatleri nedir?", 1, True),
    ("Yıllık izin talebi ne zaman yapılmalıdır?", 4, True),
    ("Sağlık raporu kaç gün içinde teslim edilmelidir?", 6, True),
    ("Uzaktan çalışma için kimden onay alınmalıdır?", 7, True),
    ("Yarı zamanlı personellerin puantaj kayıtları ne zaman sisteme girilmelidir?", 3, True),
    ("Personelin yıllık izin süresi kaç iş günüdür?", 5, True),
    ("Çalışanlara yemek kartı veriliyor mu?", None, True),
    ("Şirketin kaç çalışanı vardır?", None, False),
    ("Maaşlar hangi gün ödenmektedir?", None, False),
]


def api_yaniti(cevap, alintilar):
    cikti = json.dumps({"cevap": cevap, "alintilar": alintilar}, ensure_ascii=False)
    return io.StringIO(json.dumps({"candidates": [{"content": {"parts": [{"text": cikti}]}}]}))


class RagTestleri(unittest.TestCase):
    def setUp(self):
        self.parcalar = rag.belgeyi_parcala(rag.BELGE.read_text(encoding="utf-8"))
        self.addCleanup(patch.stopall)
        patch.dict(os.environ, {"GEMINI_API_KEY": "yerel-test", "GEMINI_MODEL": ""}).start()

    def cli_calistir(self, sorular, api):
        """Gerçek komut satırı döngüsünü geçici günlük ve test girdileriyle çalıştırır."""
        cikti = io.StringIO()
        with tempfile.TemporaryDirectory() as klasor:
            log = Path(klasor) / "rag_log.txt"
            with (
                patch.object(rag, "LOG", log),
                patch.object(rag, "urlopen", side_effect=api),
                patch("builtins.input", side_effect=[*sorular, "q"]),
                redirect_stdout(cikti),
            ):
                rag.rag_sistemi_calistir()
            kayitlar = [json.loads(satir) for satir in log.read_text(encoding="utf-8").splitlines()]
        return cikti.getvalue(), kayitlar

    def test_dokuz_soru(self):
        self.assertGreaterEqual(len(self.parcalar), 10)
        gercek_istekler = []

        def sahte_api(istek, timeout):
            govde = json.loads(istek.data)
            self.assertEqual(istek.get_method(), "POST")
            self.assertEqual(istek.get_header("X-goog-api-key"), "yerel-test")
            self.assertEqual(govde["systemInstruction"]["parts"][0]["text"], rag.SISTEM_KURALI)
            girdi = json.loads(govde["contents"][0]["parts"][0]["text"])
            soru = girdi["soru"]
            baglam = {parca["parca"]: parca["metin"] for parca in girdi["baglam"]}
            self.assertTrue(1 <= len(baglam) <= 3)
            self.assertEqual(baglam, {
                numara: metin for numara, metin, puan in rag.ilgili_parcalari_getir(soru, self.parcalar)
                if puan >= rag.EN_AZ_PUAN
            })
            gercek_istekler.append(soru)
            numara = next(numara for metin, numara, _ in SORULAR if metin == soru)
            if numara is None:
                return api_yaniti(rag.BILGI_YOK, [])
            self.assertEqual(girdi["baglam"][0]["parca"], numara)
            metin = self.parcalar[numara - 1]
            return api_yaniti(metin, [{"parca": numara, "metin": metin}])

        cikti, kayitlar = self.cli_calistir([soru for soru, _, _ in SORULAR], sahte_api)
        self.assertEqual(gercek_istekler, [soru for soru, _, istek in SORULAR if istek])
        self.assertEqual(len(kayitlar), len(SORULAR))
        self.assertIn("Belgedeki toplam parça sayısı: 12", cikti)
        self.assertIn("Program kapatıldı.", cikti)
        for (soru, numara, _), kayit in zip(SORULAR, kayitlar):
            with self.subTest(soru=soru):
                beklenen = self.parcalar[numara - 1] if numara else rag.BILGI_YOK
                self.assertEqual(kayit["soru"], soru)
                self.assertEqual(kayit["cevap"], beklenen)
                self.assertIsNotNone(rag.datetime.fromisoformat(kayit["tarih_saat"]).tzinfo)
                if numara:
                    self.assertIn(f"Kullanılan kaynak: [{numara:02d}]", cikti)

    def test_dogrulanamayan_cevap(self):
        soru = SORULAR[0][0]
        cikti, kayitlar = self.cli_calistir([soru], lambda *_args, **_kwargs:
            api_yaniti("Saatler 09:00-17:00 arasındadır.",
                       [{"parca": 1, "metin": "Saatler 09:00-17:00 arasındadır."}]))
        self.assertEqual(kayitlar[0]["cevap"], rag.BILGI_YOK)
        self.assertNotIn("Kullanılan kaynak:", cikti)

    def test_api_hatasindan_sonra_devam(self):
        def hata_dondur(istek, timeout):
            raise HTTPError(istek.full_url, 503, "Unavailable", {}, None)

        cikti, kayitlar = self.cli_calistir([SORULAR[0][0], SORULAR[-1][0]], hata_dondur)
        self.assertIn("Gemini HTTP 503", cikti)
        self.assertIn("Gemini HTTP 503", kayitlar[0]["cevap"])
        self.assertEqual(kayitlar[1]["cevap"], rag.BILGI_YOK)

    def test_eksik_api_anahtari(self):
        with patch.dict(os.environ, {"GEMINI_API_KEY": ""}):
            cikti, kayitlar = self.cli_calistir([SORULAR[0][0]], AssertionError("Ağa çıkmamalı"))
        self.assertIn("GEMINI_API_KEY tanımlı değil", cikti)
        self.assertTrue(kayitlar[0]["cevap"].startswith("Hata:"))


if __name__ == "__main__":
    unittest.main(verbosity=2)
