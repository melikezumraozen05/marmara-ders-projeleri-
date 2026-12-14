"""Uygulama kontrolleri; canlı API yerine açıkça sahte yanıtlar kullanılır."""
import contextlib
import io
import os
from pathlib import Path
import shutil
import sys
import tempfile
from types import SimpleNamespace
import unittest
from unittest.mock import MagicMock, patch

import main as uygulama

ASIL = Path(__file__).resolve().parent


class UygulamaTestleri(unittest.TestCase):
    def setUp(self):
        self.gecici = tempfile.TemporaryDirectory()
        self.addCleanup(self.gecici.cleanup)
        self.klasor = Path(self.gecici.name)
        for ad in ("hedef.py", "hedef_hatali.py", "ornek_test_sablonu.txt"):
            shutil.copy2(ASIL / ad, self.klasor / ad)
        ayar = patch.multiple(uygulama, KLASOR=self.klasor,
                              TEST_DOSYASI=self.klasor / "test_uretilen.py",
                              RAPOR_DOSYASI=self.klasor / "rapor.txt")
        ayar.start()
        self.addCleanup(ayar.stop)
        self.cikti = io.StringIO()
        self.yonlendir = contextlib.redirect_stdout(self.cikti)
        self.yonlendir.__enter__()
        self.addCleanup(self.yonlendir.__exit__, None, None, None)
        self.durum = uygulama.Durum(self.klasor / "hedef.py", demo=True)
        self.ornek_kod = (self.klasor / "ornek_test_sablonu.txt").read_text(encoding="utf-8").replace("__HEDEF_MODULU__", "hedef")

    def test_basarili_akıs(self):
        self.assertTrue(uygulama.tumunu_calistir(self.durum))
        sonuc = uygulama.test_sonucu_analiz_et(self.durum, False)
        self.assertEqual((sonuc["toplam"], sonuc["gecen"], sonuc["basarisiz"], sonuc["hata"], sonuc["returncode"]), (14, 14, 0, 0, 0))
        self.assertTrue(uygulama.RAPOR_DOSYASI.exists())
        self.assertIn("DEMO", uygulama.RAPOR_DOSYASI.read_text(encoding="utf-8"))

    def test_basarisiz_akis_ve_rapor_ekleme(self):
        self.assertTrue(uygulama.tumunu_calistir(self.durum))
        self.durum.hedef = self.klasor / "hedef_hatali.py"
        self.durum.sifirla()
        self.assertFalse(uygulama.tumunu_calistir(self.durum))
        sonuc = uygulama.test_sonucu_analiz_et(self.durum, False)
        self.assertEqual((sonuc["gecen"], sonuc["basarisiz"], sonuc["returncode"]), (13, 1, 1))
        self.assertIn("1050", self.durum.analiz)
        rapor = uygulama.RAPOR_DOSYASI.read_text(encoding="utf-8")
        self.assertEqual(rapor.count("ÇALIŞTIRMA TARİHİ:"), 2)

    def test_eksik_dosya(self):
        self.durum.hedef = self.klasor / "yok.py"
        self.assertIsNone(uygulama.kaynak_kodu_oku(self.durum))
        self.assertIn("Kaynak okunamadı", self.cikti.getvalue())

    def test_sozdizimi_hatasi_apiye_gonderilmez(self):
        self.durum.hedef.write_text("def bozuk(:\n    pass\n", encoding="utf-8")
        self.durum.demo = False
        with patch.object(uygulama, "ai_iste") as istek:
            self.assertFalse(uygulama.tumunu_calistir(self.durum))
            istek.assert_not_called()
        self.assertIn("satır 1", self.cikti.getvalue())
        self.assertFalse(uygulama.TEST_DOSYASI.exists())

    def test_anahtar_yoksa_durdur(self):
        self.durum.demo = False
        with patch.dict(os.environ, {"OPENAI_API_KEY": ""}):
            self.assertFalse(uygulama.tumunu_calistir(self.durum))
        self.assertIn("OPENAI_API_KEY tanımlı değil", self.cikti.getvalue())
        self.assertFalse(uygulama.TEST_DOSYASI.exists())
        self.assertFalse(uygulama.RAPOR_DOSYASI.exists())

    def test_api_istemcisi_ve_istem_mesajlari(self):
        istemci = MagicMock()
        create = istemci.chat.completions.create
        create.return_value = SimpleNamespace(choices=[SimpleNamespace(message=SimpleNamespace(content=self.ornek_kod))])
        openai = MagicMock()
        openai.OpenAI.return_value = istemci
        self.durum.demo = False
        with patch.dict(sys.modules, {"openai": openai}), patch.dict(os.environ, {"OPENAI_API_KEY": "test-key-sahte"}):
            kod = uygulama.test_kodu_uret(self.durum)
        self.assertEqual(kod.strip(), self.ornek_kod.strip())
        self.assertEqual(openai.OpenAI.call_args.kwargs["api_key"], "test-key-sahte")
        mesajlar = create.call_args.kwargs["messages"]
        self.assertIn("en az 8", mesajlar[0]["content"])
        self.assertIn("siparis_tutari", mesajlar[1]["content"])

    def test_bozuk_ai_yaniti_bir_kez_duzeltilir(self):
        self.durum.demo = False
        with patch.object(uygulama, "ai_iste", side_effect=["def x(:", self.ornek_kod]) as istek:
            kod = uygulama.test_kodu_uret(self.durum)
        self.assertEqual(istek.call_count, 2)
        self.assertTrue(uygulama.test_dosyasini_kaydet(self.durum, kod))
        self.assertIn("otomatik düzeltme", self.cikti.getvalue())

    def test_iki_bozuk_yanit_sonrasi_durur(self):
        self.durum.demo = False
        with patch.object(uygulama, "ai_iste", side_effect=["", "print('test yok')"]) as istek:
            self.assertFalse(uygulama.tumunu_calistir(self.durum))
            self.assertEqual(istek.call_count, 2)
        self.assertFalse(uygulama.TEST_DOSYASI.exists())
        self.assertFalse(uygulama.RAPOR_DOSYASI.exists())

    def test_api_baglanti_hatasi_yakalanir(self):
        openai = MagicMock()
        openai.OpenAI.side_effect = ConnectionError("sahte ağ hatası")
        self.durum.demo = False
        with patch.dict(sys.modules, {"openai": openai}), patch.dict(os.environ, {"OPENAI_API_KEY": "test-key-sahte"}):
            self.assertFalse(uygulama.tumunu_calistir(self.durum))
        self.assertIn("ConnectionError", self.cikti.getvalue())
        self.assertNotIn("test-key-sahte", self.cikti.getvalue())

    def test_ai_hata_analizine_kaynak_ve_cikti_gonderilir(self):
        self.durum.demo = False
        self.durum.kaynak = "def ornek(): return 1"
        self.durum.test_kodu = "# unittest kodu"
        self.durum.sonuc = {"returncode": 1, "stdout": "çıktı", "stderr": "Ran 8 tests in 0.001s\nFAILED (failures=1)"}
        with patch.object(uygulama, "ai_iste", return_value="Sahte AI: kaynak kod hatası") as istek:
            self.assertIn("kaynak kod hatası", uygulama.hata_analizi(self.durum))
        sistem, prompt = istek.call_args.args
        self.assertIn("Hata kaynak kodda mı", sistem)
        self.assertIn(self.durum.kaynak, prompt)
        self.assertIn(self.durum.test_kodu, prompt)
        self.assertIn("FAILED (failures=1)", prompt)

    def test_hata_ve_basarisiz_sayilari_ayri(self):
        self.durum.sonuc = {"returncode": 1, "stdout": "", "stderr": "Ran 10 tests in 0.004s\nFAILED (failures=2, errors=1, skipped=1)\n"}
        sonuc = uygulama.test_sonucu_analiz_et(self.durum, False)
        self.assertEqual((sonuc["gecen"], sonuc["basarisiz"], sonuc["hata"], sonuc["atlanan"]), (6, 2, 1, 1))

    def test_mantiksiz_menu_sirasi_ve_gecersiz_secim(self):
        with patch("builtins.input", side_effect=["99", "5", "6", "7", "8", "0"]):
            uygulama.menu(self.durum)
        cikti = self.cikti.getvalue()
        self.assertIn("Geçersiz seçim", cikti)
        self.assertIn("Önce 3", cikti)
        self.assertIn("Önce 5", cikti)
        self.assertIn("Program kapatıldı", cikti)

    def test_dosya_secimi_onceki_durumu_temizler(self):
        self.durum.test_kodu = "eski test"
        with patch("builtins.input", return_value="hedef_hatali.py"):
            uygulama.hedef_sec(self.durum)
        self.assertEqual(self.durum.hedef.name, "hedef_hatali.py")
        self.assertEqual(self.durum.test_kodu, "")

    def test_bos_test_kaydedilmez(self):
        self.assertFalse(uygulama.test_dosyasini_kaydet(self.durum, "  "))
        self.assertFalse(uygulama.TEST_DOSYASI.exists())

    def test_degisiklikten_sonra_eski_test_calistirilmaz(self):
        kod = uygulama.test_kodu_uret(self.durum)
        self.assertTrue(uygulama.test_dosyasini_kaydet(self.durum, kod))
        self.durum.hedef.write_text(self.durum.kaynak + "\n# değişiklik", encoding="utf-8")
        self.assertIsNone(uygulama.testleri_calistir(self.durum))
        self.assertIn("yeniden üretin", self.cikti.getvalue())


if __name__ == "__main__":
    unittest.main(verbosity=2)
