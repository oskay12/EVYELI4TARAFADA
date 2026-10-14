using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    /// <summary>
    /// Çoklu tezgah kesim listesi yönetim formu.
    /// Birden fazla tezgah parçasını listeler, sıralar ve her biri için
    /// yerleştirme + kesim sırası ayarlamaya erişim sağlar.
    /// </summary>
    public class CokluTezgahForm : Form
    {
        private MakineAyarlari _ayarlar;
        private List<TezgahKesimGrubu> _gruplar;
        private ListView _listView;
        private Panel _detayPanel;
        private Label _lblDetay;

        // Çoklu kesim sonucu
        public CokluKesimListesi Sonuc { get; private set; }

        public CokluTezgahForm(MakineAyarlari ayarlar)
        {
            _ayarlar = ayarlar;
            _gruplar = new List<TezgahKesimGrubu>();

            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = Dil.Al("multi_bench_title");
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 30);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var fntBold = new Font("Segoe UI", 10F, FontStyle.Bold);
            var fntNormal = new Font("Segoe UI", 9.5F);

            // ═══════════════════════════════════════
            // ÜST BAŞLIK
            // ═══════════════════════════════════════
            Panel ustPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(33, 37, 41),
                Padding = new Padding(15, 10, 15, 10)
            };
            this.Controls.Add(ustPanel);

            Label lblBaslik = new Label
            {
                Text = Dil.Al("multi_bench_title"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 12)
            };
            ustPanel.Controls.Add(lblBaslik);

            // Mod geçiş butonu
            Button btnTekliMod = new Button
            {
                Text = Dil.Al("go_back"),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(110, 35),
                Location = new Point(this.Width - 140, 8),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTekliMod.FlatAppearance.BorderSize = 0;
            btnTekliMod.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            ustPanel.Controls.Add(btnTekliMod);

            // ═══════════════════════════════════════
            // SOL PANEL: LİSTE + BUTONLAR
            // ═══════════════════════════════════════
            Panel solPanel = new Panel
            {
                Location = new Point(0, 55),
                Size = new Size(560, 500),
                BackColor = Color.FromArgb(30, 30, 35)
            };
            this.Controls.Add(solPanel);

            // ListView
            _listView = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Location = new Point(15, 10),
                Size = new Size(530, 380),
                BackColor = Color.FromArgb(52, 58, 64),
                ForeColor = Color.White,
                Font = fntNormal,
                BorderStyle = BorderStyle.FixedSingle
            };
            _listView.Columns.Add(Dil.Al("col_order"), 45, HorizontalAlignment.Center);
            _listView.Columns.Add(Dil.Al("col_name"), 100, HorizontalAlignment.Left);
            _listView.Columns.Add(Dil.Al("col_size"), 95, HorizontalAlignment.Center);
            _listView.Columns.Add(Dil.Al("col_kalinlik"), 65, HorizontalAlignment.Center);
            _listView.Columns.Add(Dil.Al("col_sink"), 50, HorizontalAlignment.Center);
            _listView.Columns.Add(Dil.Al("col_placement"), 80, HorizontalAlignment.Center);
            _listView.Columns.Add(Dil.Al("col_cut_order"), 80, HorizontalAlignment.Center);
            _listView.SelectedIndexChanged += ListView_SelectedIndexChanged;
            solPanel.Controls.Add(_listView);

            // Buton paneli
            int btnY = 400;
            int btnH = 38;
            Color btnColor = Color.FromArgb(52, 58, 64);

            Button btnEkle = MakeButton(Dil.Al("create_bench"), 15, btnY, 150, btnH, Color.FromArgb(40, 167, 69));
            btnEkle.Click += BtnEkle_Click;
            solPanel.Controls.Add(btnEkle);

            Button btnDuzenle = MakeButton(Dil.Al("edit_btn"), 175, btnY, 100, btnH, Color.FromArgb(13, 110, 253));
            btnDuzenle.Click += BtnDuzenle_Click;
            solPanel.Controls.Add(btnDuzenle);

            Button btnSil = MakeButton(Dil.Al("delete_btn"), 285, btnY, 65, btnH, Color.FromArgb(220, 53, 69));
            btnSil.Click += BtnSil_Click;
            solPanel.Controls.Add(btnSil);

            Button btnYukari = MakeButton("▲", 380, btnY, 45, btnH, btnColor);
            btnYukari.Click += BtnYukari_Click;
            solPanel.Controls.Add(btnYukari);

            Button btnAsagi = MakeButton("▼", 435, btnY, 45, btnH, btnColor);
            btnAsagi.Click += BtnAsagi_Click;
            solPanel.Controls.Add(btnAsagi);

            // Bilgi etiketi
            Label lblBilgi = new Label
            {
                Text = Dil.Al("benches_info"),
                ForeColor = Color.FromArgb(150, 150, 150),
                Font = new Font("Segoe UI", 8.5F),
                AutoSize = true,
                Location = new Point(15, 448)
            };
            solPanel.Controls.Add(lblBilgi);

            // ═══════════════════════════════════════
            // SAĞ PANEL: DETAY + İŞLEMLER
            // ═══════════════════════════════════════
            _detayPanel = new Panel
            {
                Location = new Point(565, 55),
                Size = new Size(320, 500),
                BackColor = Color.FromArgb(33, 37, 41)
            };
            this.Controls.Add(_detayPanel);

            _lblDetay = new Label
            {
                Text = Dil.Al("create_bench_info"),
                ForeColor = Color.FromArgb(173, 181, 189),
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                AutoSize = false,
                Size = new Size(290, 120),
                Location = new Point(15, 15),
                TextAlign = ContentAlignment.TopLeft
            };
            _detayPanel.Controls.Add(_lblDetay);

            Button btnYerlestir = MakeButton(Dil.Al("place_on_table"), 15, 140, 280, 55, Color.FromArgb(13, 110, 253));
            btnYerlestir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnYerlestir.Click += BtnYerlestir_Click;
            _detayPanel.Controls.Add(btnYerlestir);

            Button btnSiraSecim = MakeButton(Dil.Al("set_cut_order"), 15, 210, 280, 55, Color.FromArgb(111, 66, 193));
            btnSiraSecim.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSiraSecim.Click += BtnSiraSecim_Click;
            _detayPanel.Controls.Add(btnSiraSecim);

            // ═══════════════════════════════════════
            // ALT PANEL: ONAY
            // ═══════════════════════════════════════
            Panel altPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(33, 37, 41)
            };
            this.Controls.Add(altPanel);

            Button btnOnayla = new Button
            {
                Text = Dil.Al("approve_gcode"),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Size = new Size(400, 50),
                Location = new Point(250, 8),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnOnayla.FlatAppearance.BorderSize = 0;
            btnOnayla.Click += BtnOnayla_Click;
            altPanel.Controls.Add(btnOnayla);

            Button btnIptal = new Button
            {
                Text = Dil.Al("cancel"),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(120, 50),
                Location = new Point(120, 8),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            altPanel.Controls.Add(btnIptal);
        }

        // ═══════════════════════════════════════
        // TEZGAH OLUŞTUR / DÜZENLE / SİL
        // ═══════════════════════════════════════
        private void BtnEkle_Click(object sender, EventArgs e)
        {
            using (var olusturForm = new TezgahOlusturForm(_ayarlar))
            {
                if (olusturForm.ShowDialog() == DialogResult.OK && olusturForm.Sonuc != null)
                {
                    var grup = olusturForm.Sonuc;
                    grup.GlobalSira = _gruplar.Count + 1;
                    _gruplar.Add(grup);
                    ListeGuncelle();

                    if (_listView.Items.Count > 0)
                        _listView.Items[_listView.Items.Count - 1].Selected = true;
                }
            }
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            int idx = SeciliIndex();
            if (idx < 0) { MessageBox.Show(Dil.Al("select_bench_first"), Dil.Al("info")); return; }

            using (var duzenleForm = new TezgahOlusturForm(_ayarlar, _gruplar[idx]))
            {
                if (duzenleForm.ShowDialog() == DialogResult.OK && duzenleForm.Sonuc != null)
                {
                    _gruplar[idx] = duzenleForm.Sonuc;
                    _gruplar[idx].GlobalSira = idx + 1;
                    ListeGuncelle();
                    DetayGuncelle(idx);
                }
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            int idx = SeciliIndex();
            if (idx < 0) { MessageBox.Show(Dil.Al("select_bench_first"), Dil.Al("info")); return; }

            if (MessageBox.Show(Dil.Al("confirm_delete", _gruplar[idx].Ad), Dil.Al("confirm"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _gruplar.RemoveAt(idx);
                SiralariYenidenAta();
                ListeGuncelle();
            }
        }

        // ═══════════════════════════════════════
        // SIRALAMA
        // ═══════════════════════════════════════
        private void BtnYukari_Click(object sender, EventArgs e)
        {
            int idx = SeciliIndex();
            if (idx <= 0) return;

            var temp = _gruplar[idx];
            _gruplar[idx] = _gruplar[idx - 1];
            _gruplar[idx - 1] = temp;
            SiralariYenidenAta();
            ListeGuncelle();
            _listView.Items[idx - 1].Selected = true;
        }

        private void BtnAsagi_Click(object sender, EventArgs e)
        {
            int idx = SeciliIndex();
            if (idx < 0 || idx >= _gruplar.Count - 1) return;

            var temp = _gruplar[idx];
            _gruplar[idx] = _gruplar[idx + 1];
            _gruplar[idx + 1] = temp;
            SiralariYenidenAta();
            ListeGuncelle();
            _listView.Items[idx + 1].Selected = true;
        }

        // ═══════════════════════════════════════
        // YERLEŞTİRME + SIRA SEÇİMİ
        // ═══════════════════════════════════════
        private void BtnYerlestir_Click(object sender, EventArgs e)
        {
            int idx = SeciliIndex();
            if (idx < 0) { MessageBox.Show(Dil.Al("select_bench_first"), Dil.Al("info")); return; }

            var grup = _gruplar[idx];

            // Önceki grupları topla (bu tezgah hariç)
            var oncekiGruplar = _gruplar.Where((g, i) => i != idx && g.Yerlestirildi).ToList();

            using (var yerForm = new YerlestirmeForm(grup.Tas, grup.Plan, oncekiGruplar))
            {
                if (yerForm.ShowDialog() == DialogResult.OK)
                {
                    grup.Tas.OfsetX = yerForm.SonOfsetX;
                    grup.Tas.OfsetY = yerForm.SonOfsetY;
                    grup.Tas.DondurmeAcisi = yerForm.SonAci;
                    grup.Tas.DondurmeMerkeziX = yerForm.SonMerkezX;
                    grup.Tas.DondurmeMerkeziY = yerForm.SonMerkezY;
                    grup.Yerlestirildi = true;
                    ListeGuncelle();
                    DetayGuncelle(idx);
                }
            }
        }

        private void BtnSiraSecim_Click(object sender, EventArgs e)
        {
            int idx = SeciliIndex();
            if (idx < 0) { MessageBox.Show(Dil.Al("select_bench_first"), Dil.Al("info")); return; }

            var grup = _gruplar[idx];
            using (var siraForm = new SiraSecimForm(grup.Tas, grup.Plan))
            {
                if (siraForm.ShowDialog() == DialogResult.OK)
                {
                    grup.Plan = siraForm.OlusturulanPlan;
                    grup.SiraSecildi = true;
                    ListeGuncelle();
                    DetayGuncelle(idx);
                }
            }
        }

        // ═══════════════════════════════════════
        // ONAY
        // ═══════════════════════════════════════
        private void BtnOnayla_Click(object sender, EventArgs e)
        {
            if (_gruplar.Count == 0)
            {
                MessageBox.Show(Dil.Al("at_least_one"), Dil.Al("warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var yerlestirilmemis = _gruplar.Where(g => !g.Yerlestirildi).ToList();
            if (yerlestirilmemis.Count > 0)
            {
                var sonuc = MessageBox.Show(
                    Dil.Al("not_placed", yerlestirilmemis.Count),
                    Dil.Al("warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (sonuc == DialogResult.No) return;
            }

            Sonuc = new CokluKesimListesi();
            Sonuc.Gruplar = _gruplar.OrderBy(g => g.GlobalSira).ToList();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ═══════════════════════════════════════
        // LİSTE GÜNCELLEME
        // ═══════════════════════════════════════
        private void ListeGuncelle()
        {
            _listView.Items.Clear();

            foreach (var grup in _gruplar)
            {
                var item = new ListViewItem(grup.GlobalSira.ToString());
                item.SubItems.Add(grup.Ad);
                item.SubItems.Add($"{grup.Tas.En:0}x{grup.Tas.Boy:0}");
                item.SubItems.Add($"{grup.Tas.GercekKalinlik:0}");

                int evyeSayisi = grup.Tas.Evyeler != null ? grup.Tas.Evyeler.Count : 0;
                item.SubItems.Add(evyeSayisi > 0 ? $"{evyeSayisi}" : "-");

                item.SubItems.Add(grup.Yerlestirildi ? "✅" : "❌");
                item.SubItems.Add(grup.SiraSecildi ? "✅" : "❌");

                if (grup.Yerlestirildi && grup.SiraSecildi)
                    item.ForeColor = Color.FromArgb(40, 167, 69);
                else
                    item.ForeColor = Color.White;

                item.Tag = grup;
                _listView.Items.Add(item);
            }
        }

        private void ListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = SeciliIndex();
            if (idx >= 0) DetayGuncelle(idx);
        }

        private void DetayGuncelle(int idx)
        {
            if (idx < 0 || idx >= _gruplar.Count) return;
            var g = _gruplar[idx];

            int evyeSayisi = g.Tas.Evyeler != null ? g.Tas.Evyeler.Count : 0;
            string evyeStr = evyeSayisi > 0 ? $"{evyeSayisi} adet evye" : "Evye yok";

            string kenarlar = "";
            if (g.Plan.Kenar1_45Derece) kenarlar += "Sol-45° ";
            if (g.Plan.Kenar2_45Derece) kenarlar += "Ön-45° ";
            if (g.Plan.Kenar3_45Derece) kenarlar += "Sağ-45° ";
            if (g.Plan.Kenar4_45Derece) kenarlar += "Arka-45° ";
            if (string.IsNullOrEmpty(kenarlar)) kenarlar = Dil.Al("all_edges_straight");

            _lblDetay.Text = $"📐 {g.Ad}\n" +
                             $"Boyut: {g.Tas.En:0} x {g.Tas.Boy:0} mm\n" +
                             $"Kalınlık: {g.Tas.GercekKalinlik:0} mm\n" +
                             $"Kenarlar: {kenarlar}\n" +
                             $"Evye: {evyeStr}\n" +
                             $"{Dil.Al("col_placement")}: {(g.Yerlestirildi ? Dil.Al("placement_done") : Dil.Al("placement_pending"))}\n" +
                             $"{Dil.Al("col_cut_order")}: {(g.SiraSecildi ? Dil.Al("placement_done") : Dil.Al("placement_pending"))}";
            _lblDetay.ForeColor = Color.White;
            _lblDetay.Font = new Font("Segoe UI", 10F);
        }

        // ═══════════════════════════════════════
        // YARDIMCI
        // ═══════════════════════════════════════
        private int SeciliIndex()
        {
            if (_listView.SelectedIndices.Count == 0) return -1;
            return _listView.SelectedIndices[0];
        }

        private void SiralariYenidenAta()
        {
            for (int i = 0; i < _gruplar.Count; i++)
                _gruplar[i].GlobalSira = i + 1;
        }

        private Button MakeButton(string text, int x, int y, int w, int h, Color bgColor)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
