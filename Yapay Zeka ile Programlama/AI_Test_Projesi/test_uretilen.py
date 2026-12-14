import unittest
from hedef import siparis_tutari


class SiparisTestleri(unittest.TestCase):
    def test_normal_siparis(self):
        self.assertAlmostEqual(siparis_tutari(200, 2, 10), 410.00, places=2)

    def test_sifir_indirim(self):
        self.assertAlmostEqual(siparis_tutari(100, 2, 0), 250.00, places=2)

    def test_yuzde_yuz_indirim(self):
        self.assertAlmostEqual(siparis_tutari(1000, 2, 100), 50.00, places=2)

    def test_kargo_esigi_alti(self):
        self.assertAlmostEqual(siparis_tutari(999, 1), 1049.00, places=2)

    def test_kargo_esigi_tam(self):
        self.assertAlmostEqual(siparis_tutari(1000, 1), 1000.00, places=2)

    def test_kargo_esigi_ustu(self):
        self.assertAlmostEqual(siparis_tutari(1001, 1), 1001.00, places=2)

    def test_negatif_fiyat(self):
        with self.assertRaises(ValueError):
            siparis_tutari(-50, 1)

    def test_sifir_adet(self):
        with self.assertRaises(ValueError):
            siparis_tutari(50, 0)

    def test_negatif_adet(self):
        with self.assertRaises(ValueError):
            siparis_tutari(50, -2)

    def test_negatif_indirim(self):
        with self.assertRaises(ValueError):
            siparis_tutari(50, 1, -10)

    def test_yuzden_buyuk_indirim(self):
        with self.assertRaises(ValueError):
            siparis_tutari(50, 1, 101)

    def test_ondalik_fiyat(self):
        self.assertAlmostEqual(siparis_tutari(99.90, 3, 10), 319.73, places=2)

    def test_buyuk_deger(self):
        self.assertAlmostEqual(siparis_tutari(100000, 100, 20), 8000000.00, places=2)

    def test_gecersiz_tur(self):
        with self.assertRaises(ValueError):
            siparis_tutari("100", 1)


if __name__ == "__main__":
    unittest.main()
