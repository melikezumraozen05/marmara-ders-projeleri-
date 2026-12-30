package tr.etkinlik.giris;

import android.Manifest;
import android.app.Activity;
import android.app.AlertDialog;
import android.bluetooth.BluetoothAdapter;
import android.bluetooth.BluetoothDevice;
import android.bluetooth.BluetoothManager;
import android.bluetooth.BluetoothServerSocket;
import android.bluetooth.BluetoothSocket;
import android.content.ContentValues;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.graphics.Bitmap;
import android.graphics.ImageDecoder;
import android.hardware.biometrics.BiometricManager;
import android.hardware.biometrics.BiometricPrompt;
import android.net.Uri;
import android.os.Bundle;
import android.os.CancellationSignal;
import android.provider.MediaStore;
import android.provider.Settings;
import android.text.InputFilter;
import android.text.InputType;
import android.view.View;
import android.widget.CheckBox;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.ScrollView;
import android.widget.TextView;

import com.google.zxing.BinaryBitmap;
import com.google.zxing.MultiFormatReader;
import com.google.zxing.RGBLuminanceSource;
import com.google.zxing.common.HybridBinarizer;

import java.io.ByteArrayOutputStream;
import java.io.Closeable;
import java.io.IOException;
import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.URL;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;
import java.util.UUID;
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.TimeUnit;

public final class MainActivity extends Activity {
    private static final int GALERI = 11, KAMERA = 12, BT_IZIN = 13;
    private static final UUID SPP = UUID.fromString("00001101-0000-1000-8000-00805f9b34fb");
    private static final String GIŞE = "http://10.0.2.2:5086/giris";
    private final ScheduledExecutorService ag = Executors.newScheduledThreadPool(3);
    private EditText bilet, pin;
    private CheckBox biyometri;
    private TextView durum;
    private LinearLayout secenekler;
    private Uri fotograf;
    private volatile BluetoothServerSocket dinleyici;
    private Runnable izinSonrasi;
    private CancellationSignal biyometriIptal;

    @Override
    public void onCreate(Bundle state) {
        super.onCreate(state);
        if (state != null)
            fotograf = state.getParcelable("fotograf");

        LinearLayout govde = new LinearLayout(this);
        govde.setOrientation(LinearLayout.VERTICAL);
        govde.setBackgroundColor(GiseTasarimi.ZEMIN);
        int bosluk = Math.round(20 * getResources().getDisplayMetrics().density);
        govde.setPadding(bosluk, bosluk, bosluk, bosluk);
        ScrollView kaydir = new ScrollView(this);
        kaydir.addView(govde);
        setContentView(kaydir);
        govde.addView(GiseTasarimi.baslik(this, "Bilet okut", "Bileti seçip kapıdaki gişeye gönder."));
        durum = GiseTasarimi.etiket(this, "", 14, GiseTasarimi.IKINCIL, false);
        durum.setPadding(0, bosluk, 0, bosluk / 2);
        govde.addView(durum);
        GiseTasarimi.dugme(govde, "QR / barkod görseli seç", true, this::galeriyiAc);
        GiseTasarimi.dugme(govde, "Kameradan okut", false, this::kameraAc);
        pin = kutu(govde, "PC’deki 6 haneli gişe kodu", InputType.TYPE_CLASS_NUMBER, 6);
        GiseTasarimi.dugme(govde, "Gişeye gönder", true, () -> gonder(null));

        secenekler = GiseTasarimi.acilirBolum(govde, "Elle giriş ve Bluetooth seçenekleri",
            state != null && state.getBoolean("secenekler"));
        bilet = kutu(secenekler, "Bilet numarası (TKT-…)", InputType.TYPE_CLASS_TEXT, 20);
        biyometri = new CheckBox(this);
        biyometri.setText("Cihaz biyometrisiyle onayla");
        secenekler.addView(biyometri);
        GiseTasarimi.dugme(secenekler, "Bluetooth ile gönder", false, () -> izinIste(this::cihazSec));
        GiseTasarimi.dugme(secenekler, "Bluetooth aktarıcıyı başlat / durdur", false, () -> izinIste(this::aktariciDegistir));
        GiseTasarimi.dugme(secenekler, "Bluetooth ayarları", false,
            () -> startActivity(new Intent(Settings.ACTION_BLUETOOTH_SETTINGS)));
        GiseTasarimi.dugme(govde, "Hesap kodu ekranına dön", false, this::finish);
        if (state != null) {
            bilet.setText(state.getString("bilet", ""));
            pin.setText(state.getString("pin", ""));
            biyometri.setChecked(state.getBoolean("biyometri"));
            durum.setText(state.getCharSequence("durum", ""));
        }
    }

    @Override
    protected void onSaveInstanceState(Bundle out) {
        super.onSaveInstanceState(out);
        out.putParcelable("fotograf", fotograf);
        out.putBoolean("secenekler", secenekler.getVisibility() == View.VISIBLE);
        out.putString("bilet", bilet.getText().toString());
        out.putString("pin", pin.getText().toString());
        out.putBoolean("biyometri", biyometri.isChecked());
        out.putCharSequence("durum", durum.getText());
    }

    private EditText kutu(LinearLayout govde, String ipucu, int tur, int enFazla) {
        EditText alan = new EditText(this);
        alan.setHint(ipucu);
        alan.setInputType(tur);
        alan.setSingleLine(true);
        alan.setFilters(new InputFilter[]{new InputFilter.LengthFilter(enFazla)});
        govde.addView(alan);
        return alan;
    }

    private void galeriyiAc() {
        Intent sec = new Intent(Intent.ACTION_OPEN_DOCUMENT).setType("image/*");
        sec.addCategory(Intent.CATEGORY_OPENABLE);
        startActivityForResult(sec, GALERI);
    }

    private void kameraAc() {
        try {
            ContentValues meta = new ContentValues();
            meta.put(MediaStore.Images.Media.DISPLAY_NAME, "Etkinlik-QR-" + System.currentTimeMillis() + ".jpg");
            meta.put(MediaStore.Images.Media.MIME_TYPE, "image/jpeg");
            fotograf = getContentResolver().insert(MediaStore.Images.Media.EXTERNAL_CONTENT_URI, meta);
            if (fotograf == null)
                throw new IOException("Kamera dosyası açılamadı.");
            Intent cek = new Intent(MediaStore.ACTION_IMAGE_CAPTURE);
            cek.putExtra(MediaStore.EXTRA_OUTPUT, fotograf);
            cek.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION | Intent.FLAG_GRANT_WRITE_URI_PERMISSION);
            startActivityForResult(cek, KAMERA);
        } catch (Exception hata) {
            fotografiSil();
            durum.setText("Kamera açılamadı. QR görselini dosyadan seçebilirsiniz.");
        }
    }

    @Override
    protected void onActivityResult(int kod, int sonuc, Intent veri) {
        super.onActivityResult(kod, sonuc, veri);
        if (kod == KAMERA && sonuc != RESULT_OK)
            fotografiSil();
        if (sonuc != RESULT_OK)
            return;
        Uri uri = kod == KAMERA ? fotograf : veri == null ? null : veri.getData();
        if ((kod == KAMERA || kod == GALERI) && uri != null)
            ag.execute(() -> qrOku(uri, kod == KAMERA));
    }

    private void qrOku(Uri uri, boolean gecici) {
        try {
            Bitmap bitmap = ImageDecoder.decodeBitmap(ImageDecoder.createSource(getContentResolver(), uri),
                (decoder, info, src) -> {
                    decoder.setAllocator(ImageDecoder.ALLOCATOR_SOFTWARE);
                    int w = info.getSize().getWidth(), h = info.getSize().getHeight();
                    int bolen = Math.max(1, (Math.max(w, h) + 1599) / 1600);
                    decoder.setTargetSize(Math.max(1, w / bolen), Math.max(1, h / bolen));
                });
            int w = bitmap.getWidth(), h = bitmap.getHeight();
            int[] pikseller = new int[w * h];
            bitmap.getPixels(pikseller, 0, w, 0, 0, w, h);
            bitmap.recycle();
            BinaryBitmap siyahBeyaz = new BinaryBitmap(new HybridBinarizer(new RGBLuminanceSource(w, h, pikseller)));
            String metin = new MultiFormatReader().decode(siyahBeyaz).getText().trim().toUpperCase(Locale.ROOT);
            if (!metin.matches("TKT-[A-Z0-9-]{1,16}"))
                throw new IOException("Bu kod Etkinlik Bilet Yönetimi bileti değil.");
            runOnUiThread(() -> {
                bilet.setText(metin);
                durum.setText("Bilet okundu · " + metin);
            });
        } catch (Exception hata) {
            yaz("Geçerli bilet kodu okunamadı. QR görselini kontrol edin.");
        } finally {
            if (gecici)
                runOnUiThread(this::fotografiSil);
        }
    }

    private void fotografiSil() {
        if (fotograf != null) {
            getContentResolver().delete(fotograf, null, null);
            fotograf = null;
        }
    }

    private void gonder(BluetoothDevice cihaz) {
        String kod = pin.getText().toString().trim();
        String biletNo = bilet.getText().toString().trim().toUpperCase(Locale.ROOT);
        if (!biletNo.matches("TKT-[A-Z0-9-]{1,16}")) {
            durum.setText("Önce biletin QR’ını okut veya bilet numarasını yaz.");
            return;
        }
        if (!kod.matches("[0-9]{6}")) {
            durum.setText("PC’de Giriş kontrolü ekranında verilen 6 haneli gişe kodunu yaz.");
            return;
        }
        String mesaj = kod + "|" + biletNo;
        Runnable onayliIslem = () -> ag.execute(() -> {
            try {
                yaz(cihaz == null ? httpGiris(mesaj) : bluetoothGiris(cihaz, mesaj));
            } catch (Exception hata) {
                yaz("Bağlantı başarısız. Gişeyi ve cihaz bağlantısını kontrol edin.");
            }
        });

        if (!biyometri.isChecked()) {
            onayliIslem.run();
            return;
        }

        int yontem = BiometricManager.Authenticators.BIOMETRIC_WEAK;
        BiometricManager yonetici = getSystemService(BiometricManager.class);
        if (yonetici == null || yonetici.canAuthenticate(yontem) != BiometricManager.BIOMETRIC_SUCCESS) {
            durum.setText("Cihazda bu doğrulama için kayıtlı yüz veya parmak izi yok.");
            return;
        }
        if (biyometriIptal != null)
            biyometriIptal.cancel();
        biyometriIptal = new CancellationSignal();
        new BiometricPrompt.Builder(this)
            .setTitle("Giriş işlemini onayla")
            .setSubtitle("Cihazdaki yüz veya parmak izi ile doğrula")
            .setAllowedAuthenticators(yontem)
            .setNegativeButton("Vazgeç", getMainExecutor(), (dialog, which) -> yaz("Onay iptal edildi."))
            .build()
            .authenticate(biyometriIptal, getMainExecutor(), new BiometricPrompt.AuthenticationCallback() {
                @Override public void onAuthenticationSucceeded(BiometricPrompt.AuthenticationResult sonuc) {
                    onayliIslem.run();
                }

                @Override public void onAuthenticationError(int kod, CharSequence mesaj) {
                    yaz("Biyometrik onay tamamlanmadı.");
                }
            });
    }

    private BluetoothAdapter adaptoruAl() throws IOException {
        BluetoothManager yonetici = getSystemService(BluetoothManager.class);
        BluetoothAdapter adapter = yonetici == null ? null : yonetici.getAdapter();
        if (adapter == null || !adapter.isEnabled())
            throw new IOException("Bluetooth'u açın.");
        return adapter;
    }

    private void izinIste(Runnable tamam) {
        if (checkSelfPermission(Manifest.permission.BLUETOOTH_CONNECT) == PackageManager.PERMISSION_GRANTED)
            tamam.run();
        else {
            izinSonrasi = tamam;
            requestPermissions(new String[]{Manifest.permission.BLUETOOTH_CONNECT}, BT_IZIN);
        }
    }

    @Override
    public void onRequestPermissionsResult(int kod, String[] izinler, int[] sonuc) {
        super.onRequestPermissionsResult(kod, izinler, sonuc);
        if (kod != BT_IZIN)
            return;
        Runnable devam = izinSonrasi;
        izinSonrasi = null;
        if (sonuc.length > 0 && sonuc[0] == PackageManager.PERMISSION_GRANTED && devam != null)
            devam.run();
        else
            durum.setText("Bluetooth iletişimi için Yakındaki cihazlar izni gerekli.");
    }

    private void cihazSec() {
        try {
            List<BluetoothDevice> cihazlar = new ArrayList<>(adaptoruAl().getBondedDevices());
            if (cihazlar.isEmpty()) {
                yaz("Önce Android ayarlarında gişe cihazıyla eşleşin.");
                return;
            }
            String[] adlar = cihazlar.stream()
                .map(c -> (c.getName() == null ? "Bluetooth cihazı" : c.getName()) + " · " + c.getAddress())
                .toArray(String[]::new);
            new AlertDialog.Builder(this).setTitle("Eşleşmiş cihaz")
                .setItems(adlar, (dialog, indeks) -> gonder(cihazlar.get(indeks))).show();
        } catch (IOException | SecurityException hata) {
            yaz(hata.getMessage());
        }
    }

    private void aktariciDegistir() {
        if (dinleyici != null) {
            kapat(dinleyici);
            dinleyici = null;
            yaz("Bluetooth aktarıcısı kapatıldı.");
            return;
        }
        try {
            BluetoothServerSocket soket = adaptoruAl().listenUsingRfcommWithServiceRecord("EtkinlikGise", SPP);
            dinleyici = soket;
            yaz("Bluetooth aktarıcısı hazır. Eşleşmiş okuyucudan bilet gönderin.");
            ag.execute(() -> {
                try {
                    while (dinleyici == soket) {
                        BluetoothSocket gelen = soket.accept();
                        ag.execute(() -> ilet(gelen));
                    }
                } catch (IOException hata) {
                    if (dinleyici == soket) {
                        dinleyici = null;
                        yaz("Bluetooth dinlemesi kesildi.");
                    }
                } finally { kapat(soket); }
            });
        } catch (IOException | SecurityException hata) { yaz(hata.getMessage()); }
    }

    private void ilet(BluetoothSocket cihaz) {
        java.util.concurrent.ScheduledFuture<?> sinir = ag.schedule(() -> kapat(cihaz), 10, TimeUnit.SECONDS);
        try (BluetoothSocket soket = cihaz) {
            String mesaj = satirOku(soket.getInputStream(), 96);
            String cevap = httpGiris(mesaj);
            soket.getOutputStream().write((cevap + "\n").getBytes(StandardCharsets.UTF_8));
            yaz(cevap);
        } catch (IOException hata) {
            yaz("Aktarıcı gişeye ulaşamadı veya Bluetooth bağlantısı kesildi.");
        } finally { sinir.cancel(false); }
    }

    private String bluetoothGiris(BluetoothDevice cihaz, String mesaj) throws IOException {
        try (BluetoothSocket soket = cihaz.createRfcommSocketToServiceRecord(SPP)) {
            java.util.concurrent.ScheduledFuture<?> sinir = ag.schedule(() -> kapat(soket), 10, TimeUnit.SECONDS);
            try {
                soket.connect();
                soket.getOutputStream().write((mesaj + "\n").getBytes(StandardCharsets.UTF_8));
                return satirOku(soket.getInputStream(), 256);
            } finally { sinir.cancel(false); }
        }
    }

    private static String httpGiris(String mesaj) throws IOException {
        HttpURLConnection c = (HttpURLConnection) new URL(GIŞE).openConnection();
        try {
            c.setRequestMethod("POST");
            c.setConnectTimeout(4000);
            c.setReadTimeout(4000);
            c.setDoOutput(true);
            byte[] veri = mesaj.getBytes(StandardCharsets.UTF_8);
            c.setFixedLengthStreamingMode(veri.length);
            c.setRequestProperty("Content-Type", "text/plain; charset=utf-8");
            try (java.io.OutputStream akis = c.getOutputStream()) { akis.write(veri); }
            int kod = c.getResponseCode();
            try (InputStream cevap = kod >= 400 ? c.getErrorStream() : c.getInputStream()) {
                if (cevap == null)
                    throw new IOException("Gişeden yanıt alınamadı.");
                return satirOku(cevap, 256);
            }
        } finally { c.disconnect(); }
    }

    private static String satirOku(InputStream akis, int enFazla) throws IOException {
        ByteArrayOutputStream gelen = new ByteArrayOutputStream();
        for (int i = 0; i <= enFazla; i++) {
            int b = akis.read();
            if (b == -1 || b == '\n')
                return new String(gelen.toByteArray(), StandardCharsets.UTF_8).trim();
            if (i == enFazla)
                throw new IOException("İleti fazla uzun.");
            gelen.write(b);
        }
        throw new IOException("Geçersiz ileti.");
    }

    private static void kapat(Closeable cihaz) {
        if (cihaz != null) {
            try { cihaz.close(); }
            catch (IOException hata) { android.util.Log.d("EtkinlikGiris", "Bağlantı kapatıldı.", hata); }
        }
    }

    private void yaz(String metin) {
        runOnUiThread(() -> { if (!isDestroyed()) durum.setText(metin); });
    }

    @Override
    protected void onDestroy() {
        kapat(dinleyici);
        dinleyici = null;
        if (biyometriIptal != null)
            biyometriIptal.cancel();
        ag.shutdownNow();
        super.onDestroy();
    }
}
