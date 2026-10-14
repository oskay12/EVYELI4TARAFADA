using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Label = System.Windows.Forms.Label;

namespace EVYELI4TARAFADA
{
    public partial class SiraSecimForm : Form
    {
        private TasBilgisi _tas;
        public KesimPlani OlusturulanPlan { get; private set; }

        private FlowLayoutPanel flowPanel;
        
        // Satırlarımız
        private List<SiraSatiri> satirlar = new List<SiraSatiri>();

        public SiraSecimForm(TasBilgisi tas, KesimPlani mevcutPlan)
        {
            _tas = tas;
            // Sıfırdan veya mevcuttan kopyalayarak başlattık
            OlusturulanPlan = mevcutPlan ?? new KesimPlani();
            
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = Dil.Al("cut_order_title");
            this.Size = new Size(500, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(33, 37, 41);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // --- Başlık ---
            Label lblBaslik = new Label
            {
                Text = Dil.Al("select_edges"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(400, 40),
                Location = new Point(25, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblBaslik);

            // --- Kaydırma Paneli ---
            flowPanel = new FlowLayoutPanel
            {
                Location = new Point(25, 70),
                Size = new Size(410, 425),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.FromArgb(40, 44, 52)
            };
            this.Controls.Add(flowPanel);

            // Satırları Ekle
            satirlar.Add(new SiraSatiri(Dil.Al("left_edge"), OlusturulanPlan.Sol_Kesilecek, OlusturulanPlan.Sol_Sira));
            satirlar.Add(new SiraSatiri(Dil.Al("front_edge"), OlusturulanPlan.On_Kesilecek, OlusturulanPlan.On_Sira));
            satirlar.Add(new SiraSatiri(Dil.Al("right_edge"), OlusturulanPlan.Sag_Kesilecek, OlusturulanPlan.Sag_Sira));
            satirlar.Add(new SiraSatiri(Dil.Al("back_edge"), OlusturulanPlan.Arka_Kesilecek, OlusturulanPlan.Arka_Sira));
            
            // Eğer evye varsa evye satırını da ekle
            if (_tas.Evyeler != null && _tas.Evyeler.Count > 0)
            {
                satirlar.Add(new SiraSatiri(Dil.Al("sink_cuts"), OlusturulanPlan.Evye_Kesilecek, OlusturulanPlan.Evye_Sira));
            }

            foreach (var satir in satirlar)
            {
                flowPanel.Controls.Add(satir.PaneliGetir());
            }

            // --- Onay Butonu ---
            Button btnOnay = new Button
            {
                Text = Dil.Al("confirm_start"),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(385, 60),
                Location = new Point(25, 480),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnOnay.FlatAppearance.BorderSize = 0;
            btnOnay.Click += BtnOnay_Click;
            this.Controls.Add(btnOnay);
        }

        private void BtnOnay_Click(object sender, EventArgs e)
        {
            // Plan nesnesine değerleri geçir
            OlusturulanPlan.Sol_Kesilecek = satirlar[0].GecerliMi;
            OlusturulanPlan.Sol_Sira = satirlar[0].Sira;

            OlusturulanPlan.On_Kesilecek = satirlar[1].GecerliMi;
            OlusturulanPlan.On_Sira = satirlar[1].Sira;

            OlusturulanPlan.Sag_Kesilecek = satirlar[2].GecerliMi;
            OlusturulanPlan.Sag_Sira = satirlar[2].Sira;

            OlusturulanPlan.Arka_Kesilecek = satirlar[3].GecerliMi;
            OlusturulanPlan.Arka_Sira = satirlar[3].Sira;

            if (satirlar.Count > 4) // Evye var demektir
            {
                OlusturulanPlan.Evye_Kesilecek = satirlar[4].GecerliMi;
                OlusturulanPlan.Evye_Sira = satirlar[4].Sira;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    // --- YARDIMCI KONTROL SINIFI (Touch-friendly Panel) ---
    public class SiraSatiri
    {
        private Panel container;
        private Label lblSecim;
        private Button btnEksi;
        private Button btnArti;
        private Label lblSira;
        
        public bool GecerliMi { get; private set; }
        public int Sira { get; private set; }

        public SiraSatiri(string text, bool varsayilanGecerli, int varsayilanSira)
        {
            GecerliMi = varsayilanGecerli;
            Sira = varsayilanSira == 0 ? 1 : varsayilanSira; // 0 olmasın

            container = new Panel
            {
                Size = new Size(360, 65),
                Margin = new Padding(10),
                BackColor = GecerliMi ? Color.FromArgb(13, 110, 253) : Color.FromArgb(108, 117, 125)
            };

            // Toggle Text Label
            lblSecim = new Label
            {
                Text = GecerliMi ? $"{text} {Dil.Al("open_status")}" : $"{text} {Dil.Al("closed_status")}",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 20),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            lblSecim.Click += (s, e) => ToggleAcKapat(text);
            container.Controls.Add(lblSecim);

            // Panel tıklanınca da tetiklensin
            container.Click += (s, e) => ToggleAcKapat(text);
            container.Cursor = Cursors.Hand;

            // Sıra - Azalt
            btnEksi = new Button
            {
                Text = "-",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(200, 12),
                BackColor = Color.FromArgb(52, 58, 64),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEksi.Click += (s, e) => { if (Sira > 1) { Sira--; GuncelleGorseller(text); } };
            container.Controls.Add(btnEksi);

            // Sıra Text
            lblSira = new Label
            {
                Text = Sira.ToString(),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(30, 40),
                Location = new Point(250, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            container.Controls.Add(lblSira);

            // Sıra - Arttır
            btnArti = new Button
            {
                Text = "+",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Size = new Size(40, 40),
                Location = new Point(290, 12),
                BackColor = Color.FromArgb(52, 58, 64),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnArti.Click += (s, e) => { if (Sira < 10) { Sira++; GuncelleGorseller(text); } };
            container.Controls.Add(btnArti);
        }

        private void ToggleAcKapat(string anaMetin)
        {
            GecerliMi = !GecerliMi;
            GuncelleGorseller(anaMetin);
        }

        private void GuncelleGorseller(string text)
        {
            lblSecim.Text = GecerliMi ? $"{text} {Dil.Al("open_status")}" : $"{text} {Dil.Al("closed_status")}";
            container.BackColor = GecerliMi ? Color.FromArgb(13, 110, 253) : Color.FromArgb(108, 117, 125);
            
            lblSira.Text = Sira.ToString();
            
            // Eğer pasifse artı/eksi çalışmasın
            btnArti.Enabled = GecerliMi;
            btnEksi.Enabled = GecerliMi;
        }

        public Panel PaneliGetir()
        {
            return container;
        }
    }
}
