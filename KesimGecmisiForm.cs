using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    public class KesimGecmisiForm : Form
    {
        private ListView listViewGecmis;
        private Button btnKapat;
        private Label lblBaslik;
        private Panel panelHeader;

        /// <summary>
        /// Seçilen kesim kaydı (çift tıklama ile seçilir)
        /// </summary>
        public KesimKaydi SecilenKayit { get; private set; }

        public KesimGecmisiForm()
        {
            InitializeComponent();
            GecmisiYukle();
        }

        private void InitializeComponent()
        {
            this.Text = Dil.Al("history_title");
            this.Size = new Size(750, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(33, 37, 41);

            // Başlık Panel
            panelHeader = new Panel
            {
                BackColor = Color.FromArgb(52, 58, 64),
                Dock = DockStyle.Top,
                Height = 50
            };
            this.Controls.Add(panelHeader);

            lblBaslik = new Label
            {
                Text = Dil.Al("last_5_cuts"),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(15, 10),
                Size = new Size(400, 30)
            };
            panelHeader.Controls.Add(lblBaslik);

            // ListView
            listViewGecmis = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Location = new Point(15, 65),
                Size = new Size(705, 260),
                BackColor = Color.FromArgb(52, 58, 64),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Sütunlar
            listViewGecmis.Columns.Add(Dil.Al("col_date"), 130, HorizontalAlignment.Left);
            listViewGecmis.Columns.Add(Dil.Al("col_sink"), 60, HorizontalAlignment.Center);
            listViewGecmis.Columns.Add(Dil.Al("col_en"), 60, HorizontalAlignment.Center);
            listViewGecmis.Columns.Add(Dil.Al("col_boy"), 65, HorizontalAlignment.Center);
            listViewGecmis.Columns.Add(Dil.Al("col_kalinlik"), 70, HorizontalAlignment.Center);
            listViewGecmis.Columns.Add(Dil.Al("col_cita"), 55, HorizontalAlignment.Center);
            listViewGecmis.Columns.Add(Dil.Al("col_z_mesafe"), 80, HorizontalAlignment.Center);
            listViewGecmis.Columns.Add(Dil.Al("col_45_edges"), 100, HorizontalAlignment.Center);
            listViewGecmis.Columns.Add(Dil.Al("col_strip_edges"), 100, HorizontalAlignment.Center);

            listViewGecmis.DoubleClick += ListViewGecmis_DoubleClick;
            this.Controls.Add(listViewGecmis);

            // Bilgi etiketi
            var lblInfo = new Label
            {
                Text = Dil.Al("load_cut"),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(173, 181, 189),
                Location = new Point(15, 335),
                AutoSize = true
            };
            this.Controls.Add(lblInfo);

            // Kapat butonu
            btnKapat = new Button
            {
                Text = Dil.Al("close_btn"),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 35),
                Location = new Point(620, 330),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => this.Close();
            this.Controls.Add(btnKapat);
        }

        private void GecmisiYukle()
        {
            listViewGecmis.Items.Clear();

            var kayitlar = KesimGecmisiYonetici.TumKayitlar;

            if (kayitlar.Count == 0)
            {
                var emptyItem = new ListViewItem(Dil.Al("no_records"));
                emptyItem.SubItems.Add("-");
                emptyItem.SubItems.Add("-");
                emptyItem.SubItems.Add("-");
                emptyItem.SubItems.Add("-");
                emptyItem.SubItems.Add("-");
                emptyItem.SubItems.Add("-");
                emptyItem.SubItems.Add("-");
                listViewGecmis.Items.Add(emptyItem);
                return;
            }

            foreach (var kayit in kayitlar)
            {
                var item = new ListViewItem(kayit.Tarih.ToString("dd.MM.yyyy HH:mm"));
                
                // Evye Sayısı
                int evyeSayisi = kayit.Evyeler != null ? kayit.Evyeler.Count : 0;
                item.SubItems.Add(evyeSayisi > 0 ? $"{evyeSayisi} {Dil.Al("pieces")}" : "-");

                item.SubItems.Add($"{kayit.TasEn:F0} mm");
                item.SubItems.Add($"{kayit.TasBoy:F0} mm");
                item.SubItems.Add($"{kayit.TasKalinligi:F0} mm");
                item.SubItems.Add($"{kayit.CitaGenisligi:F0} mm");
                item.SubItems.Add($"{kayit.ZMesafesi:F0} mm");

                // 45 derece kenarları göster
                var kenarlar45 = new List<string>();
                if (kayit.Sol45) kenarlar45.Add(Dil.Al("left_short"));
                if (kayit.On45) kenarlar45.Add(Dil.Al("front_short"));
                if (kayit.Sag45) kenarlar45.Add(Dil.Al("right_short"));
                if (kayit.Arka45) kenarlar45.Add(Dil.Al("back_short"));
                item.SubItems.Add(kenarlar45.Count > 0 ? string.Join(",", kenarlar45) : Dil.Al("none"));

                // Çıta kenarlarını göster
                var citaKenarlar = new List<string>();
                if (kayit.SolCita) citaKenarlar.Add(Dil.Al("left_short"));
                if (kayit.OnCita) citaKenarlar.Add(Dil.Al("front_short"));
                if (kayit.SagCita) citaKenarlar.Add(Dil.Al("right_short"));
                if (kayit.ArkaCita) citaKenarlar.Add(Dil.Al("back_short"));
                item.SubItems.Add(citaKenarlar.Count > 0 ? string.Join(",", citaKenarlar) : Dil.Al("none"));

                item.Tag = kayit; // Kaydı tag olarak sakla
                listViewGecmis.Items.Add(item);
            }
        }

        private void ListViewGecmis_DoubleClick(object sender, EventArgs e)
        {
            if (listViewGecmis.SelectedItems.Count > 0)
            {
                var seciliItem = listViewGecmis.SelectedItems[0];
                if (seciliItem.Tag is KesimKaydi kayit)
                {
                    SecilenKayit = kayit;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}
