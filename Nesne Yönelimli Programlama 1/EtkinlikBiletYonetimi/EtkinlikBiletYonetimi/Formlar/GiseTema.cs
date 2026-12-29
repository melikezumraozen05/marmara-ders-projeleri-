namespace EtkinlikBiletYonetimi.Formlar;

internal static class GiseTema
{
    public static readonly Color Gece = Color.FromArgb(36, 27, 50);
    public static readonly Color GeceAcik = Color.FromArgb(62, 45, 73);
    public static readonly Color Zemin = Color.FromArgb(246, 242, 237);
    public static readonly Color Yuzey = Color.White;
    public static readonly Color Metin = Color.FromArgb(37, 28, 46);
    public static readonly Color Ikincil = Color.FromArgb(97, 81, 105);
    public static readonly Color Vurgu = Color.FromArgb(156, 54, 77);
    public static readonly Color Cizgi = Color.FromArgb(226, 217, 224);

    public static Label Etiket(string metin, int boyut, bool kalin = false, Color? renk = null) => new()
    {
        Text = metin,
        AutoSize = true,
        Font = new Font("Segoe UI", boyut, kalin ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = renk ?? Metin
    };

    public static void Dugme(Button dugme, bool birincil = false)
    {
        dugme.FlatStyle = FlatStyle.Flat;
        dugme.FlatAppearance.BorderSize = birincil ? 0 : 1;
        dugme.FlatAppearance.BorderColor = Cizgi;
        dugme.FlatAppearance.MouseOverBackColor = birincil ? Color.FromArgb(129, 43, 64) : Zemin;
        dugme.BackColor = birincil ? Vurgu : Yuzey;
        dugme.ForeColor = birincil ? Color.White : Metin;
        dugme.UseVisualStyleBackColor = false;
        dugme.Cursor = Cursors.Hand;
    }

    public static void Tablo(DataGridView tablo)
    {
        tablo.BackgroundColor = Yuzey;
        tablo.BorderStyle = BorderStyle.None;
        tablo.GridColor = Cizgi;
        tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tablo.EnableHeadersVisualStyles = false;
        tablo.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Gece, ForeColor = Color.White };
        tablo.ColumnHeadersHeight = 37;
        tablo.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Yuzey, ForeColor = Metin,
            SelectionBackColor = Color.FromArgb(245, 218, 226), SelectionForeColor = Metin
        };
        tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 249, 248);
        tablo.RowTemplate.Height = 33;
    }

    public static void FormuBicimlendir(Form form)
    {
        form.Font = new Font("Segoe UI", 9.5f);
        form.BackColor = Zemin;
        form.ForeColor = Metin;
        AltKontroller(form);
    }

    private static void AltKontroller(Control ebeveyn)
    {
        foreach (Control kontrol in ebeveyn.Controls)
        {
            if (kontrol is Button dugme)
                Dugme(dugme, dugme == (ebeveyn.FindForm() as Form)?.AcceptButton);
            else if (kontrol is DataGridView tablo)
                Tablo(tablo);
            else
                AltKontroller(kontrol);
        }
    }
}
