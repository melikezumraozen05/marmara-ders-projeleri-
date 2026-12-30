package tr.etkinlik.giris;

import android.Manifest;
import android.app.Activity;
import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Intent;
import android.content.SharedPreferences;
import android.content.pm.PackageManager;
import android.graphics.Color;
import android.graphics.Typeface;
import android.os.Build;
import android.os.Bundle;
import android.text.InputFilter;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.ScrollView;
import android.widget.TextView;

import org.json.JSONObject;

import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URI;
import java.nio.charset.StandardCharsets;
import java.util.Locale;
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.TimeUnit;

public final class HesapKoduActivity extends Activity {
    private static final String SUNUCU = "http://10.0.2.2:5087";
    private static final String KANAL = "gise-giris-kodu";
    private static final int BILDIRIM = 51;
    private static final String KOD_YONERGESI = "PC giriş ekranında Telefona kod gönder’e bas.";
    private final ScheduledExecutorService ag = Executors.newSingleThreadScheduledExecutor();
    private SharedPreferences ayar;
    private LinearLayout ayarlar;
    private EditText eslesmeKodu;
    private TextView eslesmeDurumu, kodBasligi, kod, durum;
    private Button esle;
    private ScheduledFuture<?> sorgu;
    private volatile boolean acik;
    private String sonKodId = "";

    @Override
    protected void onCreate(Bundle state) {
        super.onCreate(state);
        ayar = getSharedPreferences("gise_hesabi", MODE_PRIVATE);
        LinearLayout ana = new LinearLayout(this);
        ana.setOrientation(LinearLayout.VERTICAL);
        int bosluk = GiseTasarimi.dp(this, 20);
        ana.setPadding(bosluk, bosluk, bosluk, bosluk);
        ana.setBackgroundColor(GiseTasarimi.ZEMIN);
        ScrollView kaydir = new ScrollView(this);
        kaydir.addView(ana);
        setContentView(kaydir);

        ana.addView(GiseTasarimi.baslik(this, "Hesap kodu", "Gişe hesabına giriş"));
        LinearLayout kart = new LinearLayout(this);
        kart.setOrientation(LinearLayout.VERTICAL);
        kart.setPadding(bosluk, bosluk, bosluk, bosluk);
        kart.setBackground(GiseTasarimi.arkaPlan(this, Color.WHITE, 16));
        LinearLayout.LayoutParams kartBoyut = new LinearLayout.LayoutParams(-1, -2);
        kartBoyut.topMargin = bosluk;
        ana.addView(kart, kartBoyut);

        kodBasligi = GiseTasarimi.etiket(this, "", 17, GiseTasarimi.METIN, true);
        kart.addView(kodBasligi);
        kod = GiseTasarimi.etiket(this, "", 33, GiseTasarimi.METIN, true);
        kod.setTypeface(Typeface.MONOSPACE, Typeface.BOLD);
        kart.addView(kod);
        durum = GiseTasarimi.etiket(this, "", 14, GiseTasarimi.IKINCIL, false);
        kart.addView(durum);

        GiseTasarimi.dugme(ana, "Bilet okut", true,
            () -> startActivity(new Intent(this, MainActivity.class)));
        boolean yeniTelefon = anahtar().isEmpty();
        ayarlar = GiseTasarimi.acilirBolum(ana, "Telefon ayarları", yeniTelefon);
        eslesmeKodu = new EditText(this);
        eslesmeKodu.setSingleLine(true);
        eslesmeKodu.setHint("Bilgisayardaki 8 karakterli kod");
        eslesmeKodu.setFilters(new InputFilter[]{new InputFilter.AllCaps(), new InputFilter.LengthFilter(8)});
        ayarlar.addView(eslesmeKodu);
        esle = GiseTasarimi.dugme(ayarlar, "Telefonu eşleştir", false, this::esle);
        eslesmeDurumu = GiseTasarimi.etiket(this, "", 12, GiseTasarimi.IKINCIL, false);
        ayarlar.addView(eslesmeDurumu);
        GiseTasarimi.dugme(ayarlar, "Kod bildirimlerini aç", false, this::bildirimIzni);
        if (yeniTelefon)
            kodYok("Telefonu eşleştir", "Bilgisayarın verdiği 8 karakterli kodu aşağıya yaz.");
        else
            kodYok("Giriş kodu bekleniyor", KOD_YONERGESI);
        getSystemService(NotificationManager.class).createNotificationChannel(
            new NotificationChannel(KANAL, "Gişe giriş kodları", NotificationManager.IMPORTANCE_DEFAULT));
    }

    @Override protected void onStart() {
        super.onStart();
        acik = true;
        sorgu = ag.scheduleWithFixedDelay(this::sorgula, 0, 2, TimeUnit.SECONDS);
    }

    @Override protected void onStop() {
        acik = false;
        if (sorgu != null)
            sorgu.cancel(false);
        super.onStop();
    }

    @Override protected void onDestroy() {
        ag.shutdownNow();
        super.onDestroy();
    }

    private String anahtar() {
        return ayar.getString("telefon_anahtari", "");
    }

    private void esle() {
        String metin = eslesmeKodu.getText().toString().trim().toUpperCase(Locale.ROOT);
        if (!metin.matches("[0-9A-F]{8}")) {
            eslesmeDurumu.setText("Bilgisayarda görünen 8 karakterli kodu yaz.");
            return;
        }
        esle.setEnabled(false);
        eslesmeDurumu.setText("Eşleştiriliyor…");
        ag.execute(() -> {
            try {
                Yanit yanit = baglan("/mobil/esle", "", metin);
                if (yanit.durum != 200 || !yanit.govde.matches("[0-9A-F]{64}")) {
                    guncelle(() -> eslesmeDurumu.setText("Kod geçersiz veya süresi doldu. Bilgisayardan yeniden başlat."));
                    return;
                }
                ayar.edit().putString("telefon_anahtari", yanit.govde).apply();
                guncelle(() -> {
                    eslesmeKodu.setText("");
                    eslesmeDurumu.setText("");
                    ayarlar.setVisibility(View.GONE);
                    kodYok("Telefon eşleşti", KOD_YONERGESI);
                });
            } catch (IOException hata) {
                guncelle(() -> eslesmeDurumu.setText("Bilgisayardaki gişe uygulamasını açıp tekrar dene."));
            } finally {
                guncelle(() -> esle.setEnabled(true));
            }
        });
    }

    private void sorgula() {
        String token = anahtar();
        if (token.isEmpty())
            return;
        try {
            Yanit yanit = baglan("/mobil/kod", token, null);
            if (yanit.durum == 401) {
                if (anahtar().equals(token))
                    ayar.edit().remove("telefon_anahtari").apply();
                guncelle(() -> {
                    kodYok("Telefonu yeniden eşleştir", "PC’de Telefonu değiştir’i açıp yeni eşleştirme kodu al.");
                    ayarlar.setVisibility(View.VISIBLE);
                    bildirimiKapat();
                });
            } else if (yanit.durum == 204) {
                guncelle(() -> {
                    kodYok("Giriş kodu bekleniyor", KOD_YONERGESI);
                    bildirimiKapat();
                });
            } else if (yanit.durum == 200) {
                JSONObject kayit = new JSONObject(yanit.govde);
                String deger = kayit.getString("kod");
                if (!deger.matches("[0-9]{6}"))
                    return;
                String id = kayit.getString("id");
                int saniye = kayit.getInt("kalanSaniye");
                guncelle(() -> {
                    kodBasligi.setText("Giriş kodun");
                    kod.setVisibility(View.VISIBLE);
                    kod.setText(deger.substring(0, 3) + " " + deger.substring(3));
                    durum.setText("Bilgisayara yaz · Kalan süre " + saniye + " sn");
                    if (!id.equals(sonKodId)) {
                        sonKodId = id;
                        bildirimGonder(deger, saniye);
                    }
                });
            }
        } catch (IOException | org.json.JSONException hata) {
            guncelle(() -> {
                kodYok("Bilgisayar bekleniyor", "Windows’ta gişe uygulamasını açık tut.");
                bildirimiKapat();
            });
        }
    }

    private void kodYok(String baslik, String aciklama) {
        kodBasligi.setText(baslik);
        kod.setVisibility(View.GONE);
        kod.setText("");
        durum.setText(aciklama);
    }

    private void bildirimIzni() {
        if (Build.VERSION.SDK_INT >= 33 && checkSelfPermission(Manifest.permission.POST_NOTIFICATIONS) != PackageManager.PERMISSION_GRANTED)
            requestPermissions(new String[]{Manifest.permission.POST_NOTIFICATIONS}, 18);
        else
            eslesmeDurumu.setText("Kod bildirimi açık.");
    }

    private void bildirimGonder(String deger, int saniye) {
        if (Build.VERSION.SDK_INT >= 33 && checkSelfPermission(Manifest.permission.POST_NOTIFICATIONS) != PackageManager.PERMISSION_GRANTED)
            return;

        PendingIntent ac = PendingIntent.getActivity(this, 0,
            new Intent(this, HesapKoduActivity.class).addFlags(Intent.FLAG_ACTIVITY_SINGLE_TOP),
            PendingIntent.FLAG_UPDATE_CURRENT | PendingIntent.FLAG_IMMUTABLE);
        Notification not = new Notification.Builder(this, KANAL)
            .setSmallIcon(android.R.drawable.ic_lock_idle_lock)
            .setContentTitle("Gişe giriş kodu").setContentText(deger)
            .setContentIntent(ac).setAutoCancel(true)
            .setVisibility(Notification.VISIBILITY_PRIVATE).setTimeoutAfter(saniye * 1000L)
            .build();
        getSystemService(NotificationManager.class).notify(BILDIRIM, not);
    }

    private void bildirimiKapat() {
        getSystemService(NotificationManager.class).cancel(BILDIRIM);
    }

    private void guncelle(Runnable eylem) {
        runOnUiThread(() -> { if (acik && !isDestroyed()) eylem.run(); });
    }

    private static final class Yanit {
        final int durum;
        final String govde;

        Yanit(int durum, String govde) {
            this.durum = durum;
            this.govde = govde;
        }
    }

    private static Yanit baglan(String yol, String token, String veri) throws IOException {
        HttpURLConnection c = (HttpURLConnection) URI.create(SUNUCU + yol).toURL().openConnection();
        c.setConnectTimeout(2500);
        c.setReadTimeout(2500);
        try {
            if (!token.isEmpty())
                c.setRequestProperty("Authorization", "Bearer " + token);
            if (veri != null) {
                byte[] ham = veri.getBytes(StandardCharsets.UTF_8);
                c.setRequestMethod("POST");
                c.setDoOutput(true);
                c.setFixedLengthStreamingMode(ham.length);
                c.setRequestProperty("Content-Type", "text/plain; charset=utf-8");
                try (OutputStream o = c.getOutputStream()) { o.write(ham); }
            }

            int durum = c.getResponseCode();
            if (durum != 200)
                return new Yanit(durum, "");
            try (InputStream i = c.getInputStream(); ByteArrayOutputStream govde = new ByteArrayOutputStream()) {
                byte[] tampon = new byte[256];
                int n;
                while ((n = i.read(tampon)) != -1) {
                    govde.write(tampon, 0, n);
                    if (govde.size() > 512)
                        throw new IOException("Yanıt boyutu geçersiz.");
                }
                return new Yanit(durum, new String(govde.toByteArray(), StandardCharsets.UTF_8).trim());
            }
        } finally { c.disconnect(); }
    }
}
