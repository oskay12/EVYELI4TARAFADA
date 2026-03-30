using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic; // List için gerekli

namespace EVYELI4TARAFADA
{
    public partial class EvyeEkleForm : Form
    {
        public EvyeBilgisi YeniEvye { get; private set; }
        private MakineAyarlari _genelAyarlar;

        // Kontroller
        private ComboBox cmbTip;
        private TextBox txtEn, txtBoy, txtX, txtY, txtRadius;
        private TextBox txtCokertmeGen, txtCokertmeDer;

        // Görünürlük kontrolü için etiketler ve kutulara referans
        private Label lblCokertmeBaslik, lblCokertmeGen, lblCokertmeDer, lblCokertmeBilgi;

        private Button btnKaydet, btnIptal;

        public EvyeEkleForm()
        {
            _genelAyarlar = AyarYoneticisi.Yukle();
            InitializeUI();

            // Form açıldığında varsayılan duruma göre UI ayarla
            UpdateUIState();
        }

        private void InitializeUI()
        {
            this.Text = "Yeni Evye Parametreleri";
            this.Size = new Size(350, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;
            int lblW = 110;
            int txtW = 130;
            int gap = 40;

            // 1. Evye Tipi
            Label lblTip = new Label { Text = "Evye Tipi:", Left = 20, Top = y + 3, Width = lblW, Font = new Font("Segoe UI", 10) };
            cmbTip = new ComboBox { Left = 140, Top = y, Width = txtW, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };

            // --- FİLTRELEME MANTIĞI ---
            // Freze Modu Kapalıysa "Radiuslu" seçeneğini listeye ekleme.
            List<EvyeTipi> tipler = new List<EvyeTipi>();

            if (_genelAyarlar.FrezeModuAktif)
                tipler.Add(EvyeTipi.Radiuslu);

            tipler.Add(EvyeTipi.Kose45);
            tipler.Add(EvyeTipi.Duz);

            if (_genelAyarlar.FrezeModuAktif)
                tipler.Add(EvyeTipi.BataryaTapasi);

            // KRİTİK DÜZELTME: Önce kontrolü forma ekle, sonra veri kaynağını bağla ve seçim yap.
            this.Controls.Add(lblTip);
            this.Controls.Add(cmbTip);

            cmbTip.DataSource = tipler;

            // Eğer liste boş değilse ilkini seç (Hata önlemi)
            if (cmbTip.Items.Count > 0)
            {
                cmbTip.SelectedIndex = 0;
            }

            cmbTip.SelectedIndexChanged += CmbTip_SelectedIndexChanged;

            y += gap;

            AddField("En (X Boyutu):", ref txtEn, y); y += gap;
            AddField("Boy (Y Boyutu):", ref txtBoy, y); y += gap;
            AddField("X Konumu (Sol):", ref txtX, y); y += gap;
            AddField("Y Konumu (Ön):", ref txtY, y); y += gap;
            AddField("Köşe Radiusu:", ref txtRadius, y); y += gap;

            // --- ÇÖKERTME ALANLARI (Referansları tutuyoruz ki gizleyebilelim) ---
            lblCokertmeBaslik = new Label { Text = "--- Çökertme Ayarları --- ", Left = 20, Top = y, Width = 300, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            this.Controls.Add(lblCokertmeBaslik);
            y += 25;

            // Genişlik
            lblCokertmeGen = new Label { Text = "Genişliği:", Left = 20, Top = y + 3, Width = lblW, Font = new Font("Segoe UI", 10) };
            txtCokertmeGen = new TextBox { Left = 140, Top = y, Width = txtW, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(lblCokertmeGen); this.Controls.Add(txtCokertmeGen);
            y += gap;

            // Derinlik
            lblCokertmeDer = new Label { Text = "Derinliği:", Left = 20, Top = y + 3, Width = lblW, Font = new Font("Segoe UI", 10) };
            txtCokertmeDer = new TextBox { Left = 140, Top = y, Width = txtW, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(lblCokertmeDer); this.Controls.Add(txtCokertmeDer);
            y += gap;

            // Bilgi
            lblCokertmeBilgi = new Label { Text = "Boş bırakılırsa işleme alınmaz", Left = 20, Top = y - 10, Width = 300, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            this.Controls.Add(lblCokertmeBilgi);

            // BUTONLAR
            btnKaydet = new Button { Text = "EKLE", Left = 60, Top = y + 20, Width = 100, Height = 40, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnKaydet.Click += BtnKaydet_Click;

            btnIptal = new Button { Text = "İPTAL", Left = 170, Top = y + 20, Width = 100, Height = 40, BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnIptal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.Add(btnKaydet);
            this.Controls.Add(btnIptal);
        }

        private void AddField(string labelText, ref TextBox txt, int top)
        {
            Label lbl = new Label { Text = labelText, Left = 20, Top = top + 3, Width = 110, Font = new Font("Segoe UI", 10) };
            txt = new TextBox { Left = 140, Top = top, Width = 130, Font = new Font("Segoe UI", 10) };
            this.Controls.Add(lbl);
            this.Controls.Add(txt);
        }

        private void CmbTip_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUIState();
        }

        // Seçime Göre UI Durumunu Güncelle (Gizle/Göster/Pasif Yap)
        private void UpdateUIState()
        {
            if (cmbTip.SelectedItem == null) return;

            EvyeTipi secilen = (EvyeTipi)cmbTip.SelectedItem;

            if (secilen == EvyeTipi.BataryaTapasi)
            {
                // Batarya Tapası: Sadece çap (En) ve konum gerekli
                txtEn.Enabled = true;
                txtEn.BackColor = Color.White;
                txtBoy.Text = txtEn.Text; // Boy = En (çap)
                txtBoy.Enabled = false;
                txtBoy.BackColor = Color.LightGray;
                txtRadius.Text = "0";
                txtRadius.Enabled = false;
                txtRadius.BackColor = Color.LightGray;
                SetCokertmeVisible(false);
                txtCokertmeGen.Text = "";
                txtCokertmeDer.Text = "";
            }
            else if (secilen == EvyeTipi.Radiuslu)
            {
                txtEn.Enabled = true;
                txtBoy.Enabled = true;
                txtBoy.BackColor = Color.White;
                txtRadius.Enabled = true;
                txtRadius.BackColor = Color.White;
                if (txtRadius.Text == "0") txtRadius.Text = "10";
                SetCokertmeVisible(true);
            }
            else
            {
                txtEn.Enabled = true;
                txtBoy.Enabled = true;
                txtBoy.BackColor = Color.White;
                txtRadius.Text = "0";
                txtRadius.Enabled = false;
                txtRadius.BackColor = Color.LightGray;
                SetCokertmeVisible(false);
                txtCokertmeGen.Text = "";
                txtCokertmeDer.Text = "";
            }
        }

        private void SetCokertmeVisible(bool visible)
        {
            if (lblCokertmeBaslik != null) lblCokertmeBaslik.Visible = visible;
            if (lblCokertmeGen != null) lblCokertmeGen.Visible = visible;
            if (txtCokertmeGen != null) txtCokertmeGen.Visible = visible;
            if (lblCokertmeDer != null) lblCokertmeDer.Visible = visible;
            if (txtCokertmeDer != null) txtCokertmeDer.Visible = visible;
            if (lblCokertmeBilgi != null) lblCokertmeBilgi.Visible = visible;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                YeniEvye = new EvyeBilgisi();
                YeniEvye.Tip = (EvyeTipi)cmbTip.SelectedItem;

                YeniEvye.En = ParseDouble(txtEn.Text, "En");
                YeniEvye.Boy = ParseDouble(string.IsNullOrWhiteSpace(txtBoy.Text) ? "0" : txtBoy.Text, "Boy");
                YeniEvye.BaslangicX = ParseDouble(txtX.Text, "X Konumu");
                YeniEvye.BaslangicY = ParseDouble(txtY.Text, "Y Konumu");

                if (YeniEvye.Tip == EvyeTipi.Radiuslu)
                    YeniEvye.KoseRadiusu = ParseDouble(txtRadius.Text, "Radius");
                else
                    YeniEvye.KoseRadiusu = 0;

                // Batarya Tapası: Boy = En (çap)
                if (YeniEvye.Tip == EvyeTipi.BataryaTapasi)
                    YeniEvye.Boy = YeniEvye.En;

                // Çökertme Değerleri (Sadece görünürse al)
                if (txtCokertmeGen.Visible)
                {
                    double.TryParse(txtCokertmeGen.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double gen);
                    double.TryParse(txtCokertmeDer.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double der);
                    YeniEvye.CokertmeGenisligi = gen;
                    YeniEvye.CokertmeDerinligi = der;
                }

                YeniEvye.FrezeCapi = _genelAyarlar.Freze.Cap;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private double ParseDouble(string text, string name)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new Exception($"{name} alanı boş olamaz.");
            if (!double.TryParse(text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double val))
                throw new Exception($"{name} alanına geçerli bir sayı giriniz.");
            return val;
        }
    }
}