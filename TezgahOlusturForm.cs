using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    /// <summary>
    /// Bağımsız tezgah parametreleri giriş formu.
    /// Her tezgah için ayrı boyut, kalınlık, kenar tipi, çıta ve evye tanımlama.
    /// </summary>
    public class TezgahOlusturForm : Form
    {
        // Çıktı
        public TezgahKesimGrubu Sonuc { get; private set; }

        // Düzenleme modunda mevcut değerleri içerir
        private TezgahKesimGrubu _mevcut;

        // Kontroller
        private TextBox txtAd, txtEn, txtBoy, txtKalinlik, txtTesterePayi, txtZMesafe, txtCitaGenislik;
        private CheckBox chkSol45, chkOn45, chkSag45, chkArka45;
        private CheckBox chkSolCita, chkOnCita, chkSagCita, chkArkaCita;
        private List<EvyeBilgisi> _evyeler = new List<EvyeBilgisi>();
        private Label lblEvyeDurum;
        private MakineAyarlari _ayarlar;

        public TezgahOlusturForm(MakineAyarlari ayarlar, TezgahKesimGrubu mevcut = null)
        {
            _ayarlar = ayarlar;
            _mevcut = mevcut;
            if (mevcut != null && mevcut.Tas.Evyeler != null)
                _evyeler = new List<EvyeBilgisi>(mevcut.Tas.Evyeler);
            InitializeUI();
            if (mevcut != null) MevcutDegerlerYukle();
        }

        private void InitializeUI()
        {
            this.Text = _mevcut != null ? Dil.Al("edit_bench") : Dil.Al("new_bench");
            this.Size = new Size(520, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(25, 25, 30);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var fBold = new Font("Segoe UI", 10F, FontStyle.Bold);
            var fNormal = new Font("Segoe UI", 9.5F);
            var fSmall = new Font("Segoe UI", 8.5F);
            Color cyan = Color.FromArgb(13, 202, 240);
            Color gold = Color.FromArgb(255, 215, 0);

            int px = 20, py = 15;

            // ═══════════════════════════════════════
            // BÖLÜM 1: TEMEL BİLGİLER
            // ═══════════════════════════════════════
            AddSectionLabel(Dil.Al("bench_info"), px, py, fBold, Color.White); py += 32;

            AddLabel(Dil.Al("bench_name"), px, py, fNormal); txtAd = AddTextBox(Dil.Al("bench_default_name"), 110, py, 180, fNormal); py += 35;
            AddLabel(Dil.Al("width_mm"), px, py, fNormal); txtEn = AddTextBox("600", 110, py, 100, fNormal, cyan); py += 35;
            AddLabel(Dil.Al("length_mm"), px, py, fNormal); txtBoy = AddTextBox("400", 110, py, 100, fNormal, cyan); py += 35;
            AddLabel(Dil.Al("thickness_label"), px, py, fNormal); txtKalinlik = AddTextBox("20", 110, py, 80, fNormal); py += 35;
            AddLabel(Dil.Al("saw_margin_label"), px, py, fNormal); txtTesterePayi = AddTextBox("3.5", 110, py, 80, fNormal); py += 35;
            AddLabel(Dil.Al("z_distance_label"), px, py, fNormal); txtZMesafe = AddTextBox("40", 110, py, 80, fNormal); py += 35;
            AddLabel(Dil.Al("strip_width"), px, py, fNormal); txtCitaGenislik = AddTextBox("0", 110, py, 80, fNormal); py += 42;

            // ═══════════════════════════════════════
            // BÖLÜM 2: KENAR TİPLERİ
            // ═══════════════════════════════════════
            AddSectionLabel(Dil.Al("edge_types"), px, py, fBold, Color.White); py += 30;

            int colW = 110;
            // 45° Satırı
            AddLabel(Dil.Al("angled_45"), px, py + 3, fSmall, Color.FromArgb(40, 167, 69));
            chkSol45 = AddCheckBox(Dil.Al("left_short"), px + 75, py, fSmall, true);
            chkOn45 = AddCheckBox(Dil.Al("front_short"), px + 75 + colW, py, fSmall, true);
            chkSag45 = AddCheckBox(Dil.Al("right_short"), px + 75 + colW * 2, py, fSmall, true);
            chkArka45 = AddCheckBox(Dil.Al("back_short"), px + 75 + colW * 3, py, fSmall, true);
            py += 28;

            // Çıta Satırı
            AddLabel(Dil.Al("strip_line"), px, py + 3, fSmall, Color.FromArgb(13, 110, 253));
            chkSolCita = AddCheckBox(Dil.Al("left_short"), px + 75, py, fSmall, false);
            chkOnCita = AddCheckBox(Dil.Al("front_short"), px + 75 + colW, py, fSmall, false);
            chkSagCita = AddCheckBox(Dil.Al("right_short"), px + 75 + colW * 2, py, fSmall, false);
            chkArkaCita = AddCheckBox(Dil.Al("back_short"), px + 75 + colW * 3, py, fSmall, false);
            py += 38;

            // ═══════════════════════════════════════
            // BÖLÜM 3: EVYE
            // ═══════════════════════════════════════
            AddSectionLabel(Dil.Al("sink_section"), px, py, fBold, Color.White); py += 30;

            lblEvyeDurum = new Label
            {
                Text = Dil.Al("no_sink_defined"),
                ForeColor = Color.FromArgb(173, 181, 189),
                Font = fSmall,
                AutoSize = true,
                Location = new Point(px, py + 5)
            };
            this.Controls.Add(lblEvyeDurum);

            Button btnEvye = MakeButton(Dil.Al("manage_sinks"), 200, py, 120, 30, Color.FromArgb(255, 165, 0), Color.Black);
            btnEvye.Click += (s, e) =>
            {
                double evyeTasEn = ParseSafe(txtEn.Text);
                double evyeTasBoy = ParseSafe(txtBoy.Text);
                double evyeTesterePayi = ParseSafe(txtTesterePayi.Text);
                if (evyeTasEn <= 0 || evyeTasBoy <= 0)
                {
                    MessageBox.Show(Dil.Al("enter_stone_dims"), Dil.Al("warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (evyeTesterePayi <= 0) evyeTesterePayi = 3.5;
                using (var evyeForm = new EvyeYoneticiForm(_evyeler, evyeTasEn, evyeTasBoy, evyeTesterePayi))
                {
                    evyeForm.ShowDialog();
                    _evyeler = evyeForm.EvyeListesi;
                    EvyeDurumGuncelle();
                }
            };
            this.Controls.Add(btnEvye);
            py += 50;

            // ═══════════════════════════════════════
            // ALT BUTONLAR
            // ═══════════════════════════════════════
            Button btnKaydet = MakeButton(_mevcut != null ? Dil.Al("update_btn") : Dil.Al("create_btn"), 20, py, 220, 50,
                Color.FromArgb(40, 167, 69), Color.White);
            btnKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            Button btnIptal = MakeButton(Dil.Al("cancel"), 260, py, 120, 50,
                Color.FromArgb(108, 117, 125), Color.White);
            btnIptal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIptal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnIptal);
        }

        private void MevcutDegerlerYukle()
        {
            if (_mevcut == null) return;
            txtAd.Text = _mevcut.Ad;
            txtEn.Text = _mevcut.Tas.En.ToString();
            txtBoy.Text = _mevcut.Tas.Boy.ToString();
            txtKalinlik.Text = _mevcut.Tas.GercekKalinlik.ToString();
            txtTesterePayi.Text = _mevcut.Tas.TesterePayi.ToString();
            txtZMesafe.Text = _mevcut.Tas.TablaReferansMesafesi.ToString();
            txtCitaGenislik.Text = _mevcut.Tas.CitaGenisligi.ToString();

            chkSol45.Checked = _mevcut.Plan.Kenar1_45Derece;
            chkOn45.Checked = _mevcut.Plan.Kenar2_45Derece;
            chkSag45.Checked = _mevcut.Plan.Kenar3_45Derece;
            chkArka45.Checked = _mevcut.Plan.Kenar4_45Derece;

            chkSolCita.Checked = _mevcut.Plan.Kenar1_Cita;
            chkOnCita.Checked = _mevcut.Plan.Kenar2_Cita;
            chkSagCita.Checked = _mevcut.Plan.Kenar3_Cita;
            chkArkaCita.Checked = _mevcut.Plan.Kenar4_Cita;

            EvyeDurumGuncelle();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                double en = ParseSafe(txtEn.Text);
                double boy = ParseSafe(txtBoy.Text);
                if (en <= 0 || boy <= 0)
                {
                    MessageBox.Show(Dil.Al("width_length_error"), Dil.Al("error"));
                    return;
                }

                double kalinlik = ParseSafe(txtKalinlik.Text);
                double pay = ParseSafe(txtTesterePayi.Text);
                double zRef = ParseSafe(txtZMesafe.Text);

                var tas = new TasBilgisi
                {
                    En = en,
                    Boy = boy,
                    GercekKalinlik = kalinlik > 0 ? kalinlik : 20,
                    TesterePayi = pay > 0 ? pay : 3.5,
                    TablaReferansMesafesi = zRef > 0 ? zRef : 40,
                    CitaGenisligi = ParseSafe(txtCitaGenislik.Text),
                    DalmaMiktari = _ayarlar.DalmaMiktari,
                    Evyeler = _evyeler
                };

                // Mevcut varsa yerleştirme bilgilerini koru
                if (_mevcut != null)
                {
                    tas.OfsetX = _mevcut.Tas.OfsetX;
                    tas.OfsetY = _mevcut.Tas.OfsetY;
                    tas.DondurmeAcisi = _mevcut.Tas.DondurmeAcisi;
                    tas.DondurmeMerkeziX = _mevcut.Tas.DondurmeMerkeziX;
                    tas.DondurmeMerkeziY = _mevcut.Tas.DondurmeMerkeziY;
                }

                var plan = new KesimPlani
                {
                    Kenar1_45Derece = chkSol45.Checked,
                    Kenar2_45Derece = chkOn45.Checked,
                    Kenar3_45Derece = chkSag45.Checked,
                    Kenar4_45Derece = chkArka45.Checked,
                    Kenar1_Cita = chkSolCita.Checked,
                    Kenar2_Cita = chkOnCita.Checked,
                    Kenar3_Cita = chkSagCita.Checked,
                    Kenar4_Cita = chkArkaCita.Checked,
                    Sol_Kesilecek = true, Sol_Sira = 1,
                    On_Kesilecek = true, On_Sira = 2,
                    Sag_Kesilecek = true, Sag_Sira = 3,
                    Arka_Kesilecek = true, Arka_Sira = 4,
                    Evye_Kesilecek = true, Evye_Sira = 5
                };

                // Mevcut varsa sıra bilgilerini koru
                if (_mevcut != null)
                {
                    plan.Sol_Kesilecek = _mevcut.Plan.Sol_Kesilecek;
                    plan.Sol_Sira = _mevcut.Plan.Sol_Sira;
                    plan.On_Kesilecek = _mevcut.Plan.On_Kesilecek;
                    plan.On_Sira = _mevcut.Plan.On_Sira;
                    plan.Sag_Kesilecek = _mevcut.Plan.Sag_Kesilecek;
                    plan.Sag_Sira = _mevcut.Plan.Sag_Sira;
                    plan.Arka_Kesilecek = _mevcut.Plan.Arka_Kesilecek;
                    plan.Arka_Sira = _mevcut.Plan.Arka_Sira;
                    plan.Evye_Kesilecek = _mevcut.Plan.Evye_Kesilecek;
                    plan.Evye_Sira = _mevcut.Plan.Evye_Sira;
                }

                Sonuc = _mevcut ?? new TezgahKesimGrubu();
                Sonuc.Ad = string.IsNullOrWhiteSpace(txtAd.Text) ? "Tezgah" : txtAd.Text;
                Sonuc.Tas = tas;
                Sonuc.Plan = plan;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Dil.Al("error_prefix") + ex.Message, Dil.Al("warning"));
            }
        }

        private void EvyeDurumGuncelle()
        {
            lblEvyeDurum.Text = _evyeler.Count > 0
                ? Dil.Al("sinks_defined_count", _evyeler.Count)
                : Dil.Al("no_sink_defined");
            lblEvyeDurum.ForeColor = _evyeler.Count > 0
                ? Color.FromArgb(255, 165, 0)
                : Color.FromArgb(173, 181, 189);
        }

        // ═══════════════════════════════════════
        // YARDIMCI
        // ═══════════════════════════════════════
        private double ParseSafe(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            if (double.TryParse(text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double val))
                return val;
            return 0;
        }

        private void AddSectionLabel(string text, int x, int y, Font font, Color color)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                ForeColor = color,
                Font = font,
                AutoSize = true,
                Location = new Point(x, y)
            });
            // Alt çizgi
            Panel line = new Panel
            {
                BackColor = Color.FromArgb(60, 63, 65),
                Location = new Point(x, y + 22),
                Size = new Size(460, 1)
            };
            this.Controls.Add(line);
        }

        private void AddLabel(string text, int x, int y, Font font, Color? color = null)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                ForeColor = color ?? Color.White,
                Font = font,
                AutoSize = true,
                Location = new Point(x, y + 3)
            });
        }

        private TextBox AddTextBox(string defaultValue, int x, int y, int w, Font font, Color? foreColor = null)
        {
            var txt = new TextBox
            {
                Text = defaultValue,
                Location = new Point(x, y),
                Width = w,
                Font = font,
                BackColor = Color.FromArgb(52, 58, 64),
                ForeColor = foreColor ?? Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txt);
            return txt;
        }

        private CheckBox AddCheckBox(string text, int x, int y, Font font, bool isChecked)
        {
            var chk = new CheckBox
            {
                Text = text,
                Checked = isChecked,
                ForeColor = Color.White,
                Font = font,
                AutoSize = true,
                Location = new Point(x, y),
                Cursor = Cursors.Hand
            };
            this.Controls.Add(chk);
            return chk;
        }

        private Button MakeButton(string text, int x, int y, int w, int h, Color bg, Color fg)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
