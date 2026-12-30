package tr.etkinlik.giris;

import android.content.Context;
import android.graphics.Color;
import android.graphics.Typeface;
import android.graphics.drawable.GradientDrawable;
import android.view.View;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.TextView;

final class GiseTasarimi {
    static final int GECE = Color.rgb(36, 27, 50);
    static final int ZEMIN = Color.rgb(246, 242, 237);
    static final int METIN = Color.rgb(37, 28, 46);
    static final int IKINCIL = Color.rgb(97, 81, 105);
    static final int VURGU = Color.rgb(156, 54, 77);

    private GiseTasarimi() {}

    static int dp(Context c, int n) {
        return Math.round(n * c.getResources().getDisplayMetrics().density);
    }

    static GradientDrawable arkaPlan(Context c, int renk, int yaricap) {
        GradientDrawable arka = new GradientDrawable();
        arka.setColor(renk);
        arka.setCornerRadius(dp(c, yaricap));
        return arka;
    }

    static TextView etiket(Context c, String metin, int boyut, int renk, boolean kalin) {
        TextView etiket = new TextView(c);
        etiket.setText(metin);
        etiket.setTextSize(boyut);
        etiket.setTextColor(renk);
        if (kalin)
            etiket.setTypeface(Typeface.create("sans-serif-medium", Typeface.NORMAL));
        return etiket;
    }

    static LinearLayout baslik(Context c, String ad, String alt) {
        LinearLayout alan = new LinearLayout(c);
        alan.setOrientation(LinearLayout.VERTICAL);
        int p = dp(c, 20);
        alan.setPadding(p, p, p, p);
        alan.setBackground(arkaPlan(c, GECE, 16));
        alan.addView(etiket(c, ad, 24, Color.WHITE, true));
        TextView aciklama = etiket(c, alt, 13, Color.rgb(238, 221, 237), false);
        aciklama.setPadding(0, dp(c, 6), 0, 0);
        alan.addView(aciklama);
        return alan;
    }

    static Button dugme(LinearLayout alan, String metin, boolean birincil, Runnable eylem) {
        Context c = alan.getContext();
        Button b = new Button(c);
        b.setText(metin);
        b.setAllCaps(false);
        b.setTextSize(14);
        b.setTextColor(birincil ? Color.WHITE : METIN);
        b.setBackground(arkaPlan(c, birincil ? VURGU : Color.WHITE, 10));
        b.setMinHeight(dp(c, 46));
        LinearLayout.LayoutParams boyut = new LinearLayout.LayoutParams(
            LinearLayout.LayoutParams.MATCH_PARENT, LinearLayout.LayoutParams.WRAP_CONTENT);
        boyut.topMargin = dp(c, 8);
        alan.addView(b, boyut);
        b.setOnClickListener(v -> eylem.run());
        return b;
    }

    static LinearLayout acilirBolum(LinearLayout govde, String baslik, boolean acik) {
        LinearLayout icerik = new LinearLayout(govde.getContext());
        icerik.setOrientation(LinearLayout.VERTICAL);
        icerik.setVisibility(acik ? View.VISIBLE : View.GONE);
        dugme(govde, baslik, false, () -> {
            boolean goster = icerik.getVisibility() != View.VISIBLE;
            icerik.setVisibility(goster ? View.VISIBLE : View.GONE);
        });
        govde.addView(icerik);
        return icerik;
    }
}
