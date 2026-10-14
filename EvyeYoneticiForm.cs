using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Linq; // Listelerle çalışmak için

namespace EVYELI4TARAFADA
{
    public partial class EvyeYoneticiForm : Form
    {
        // Bu, Form1'e geri dönecek nihai evye listesidir
        public List<EvyeBilgisi> EvyeListesi { get; private set; } = new List<EvyeBilgisi>();
        private DataGridView dgvEvyeler;
        private Button btnEkle, btnSil, btnTamam;
        private double _tasEn;
        private double _tasBoy;
        private double _testerePayi;

        public EvyeYoneticiForm(List<EvyeBilgisi> mevcutListe, double tasEn = 600, double tasBoy = 400, double testerePayi = 3.5)
        {
            _tasEn = tasEn;
            _tasBoy = tasBoy;
            _testerePayi = testerePayi;
            InitializeUI();

            // Mevcut listeyi yükle (Form1'den geleni)
            if (mevcutListe != null)
            {
                EvyeListesi = mevcutListe;
                GostericiyiGuncelle();
            }
        }

        private void InitializeUI()
        {
            this.Text = Dil.Al("sink_management");
            this.Size = new Size(660, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(25, 25, 30);
            this.ForeColor = Color.White;

            var fBold = new Font("Segoe UI", 10F, FontStyle.Bold);
            var fNormal = new Font("Segoe UI", 9.5F);

            // Başlık
            Label lblBaslik = new Label
            {
                Text = Dil.Al("sink_list_title"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 12)
            };
            this.Controls.Add(lblBaslik);

            // Taş boyut bilgisi
            Label lblTasBilgi = new Label
            {
                Text = Dil.Al("stone_info", _tasEn, _tasBoy),
                ForeColor = Color.FromArgb(13, 202, 240),
                Font = fNormal,
                AutoSize = true,
                Location = new Point(15, 38)
            };
            this.Controls.Add(lblTasBilgi);

            // DataGridView
            dgvEvyeler = new DataGridView
            {
                Location = new Point(15, 65),
                Size = new Size(615, 300),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = true,
                AutoGenerateColumns = false,
                BackgroundColor = Color.FromArgb(33, 37, 41),
                GridColor = Color.FromArgb(60, 63, 65),
                BorderStyle = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(52, 58, 64),
                    ForeColor = Color.White,
                    Font = fBold,
                    SelectionBackColor = Color.FromArgb(52, 58, 64),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(40, 44, 48),
                    ForeColor = Color.White,
                    Font = fNormal,
                    SelectionBackColor = Color.FromArgb(13, 110, 253),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };

            // Sütunları Tanımla
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tip", HeaderText = Dil.Al("col_type"), Width = 85 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "En", HeaderText = Dil.Al("col_width"), Width = 75 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Boy", HeaderText = Dil.Al("col_length"), Width = 75 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BaslangicX", HeaderText = Dil.Al("col_x_pos"), Width = 85 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BaslangicY", HeaderText = Dil.Al("col_y_pos"), Width = 85 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KoseRadiusu", HeaderText = Dil.Al("col_radius"), Width = 65 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FrezeCapi", HeaderText = Dil.Al("col_mill_dia"), Width = 75 });

            // Çift tıklama ile düzenleme
            dgvEvyeler.CellDoubleClick += DgvEvyeler_CellDoubleClick;

            this.Controls.Add(dgvEvyeler);

            // Butonları Oluştur
            int btnY = 380;
            btnEkle = new Button
            {
                Text = Dil.Al("add_btn"),
                Font = fBold,
                Size = new Size(120, 44),
                Location = new Point(15, btnY),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;
            this.Controls.Add(btnEkle);

            // Düzenle butonu
            Button btnDuzenle = new Button
            {
                Text = Dil.Al("edit_btn"),
                Font = fBold,
                Size = new Size(120, 44),
                Location = new Point(145, btnY),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDuzenle.FlatAppearance.BorderSize = 0;
            btnDuzenle.Click += BtnDuzenle_Click;
            this.Controls.Add(btnDuzenle);

            btnSil = new Button
            {
                Text = Dil.Al("delete_btn"),
                Font = fBold,
                Size = new Size(100, 44),
                Location = new Point(275, btnY),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;
            this.Controls.Add(btnSil);

            btnTamam = new Button
            {
                Text = Dil.Al("ok_btn"),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(160, 44),
                Location = new Point(470, btnY),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTamam.FlatAppearance.BorderSize = 0;
            btnTamam.Click += BtnTamam_Click;
            this.Controls.Add(btnTamam);

            // Bilgi etiketi
            Label lblBilgi = new Label
            {
                Text = Dil.Al("doubleclick_edit"),
                ForeColor = Color.FromArgb(120, 125, 135),
                Font = new Font("Segoe UI", 8.5F),
                AutoSize = true,
                Location = new Point(15, btnY + 50)
            };
            this.Controls.Add(lblBilgi);
        }

        // DataGridView'i EvyeListesi ile doldurur
        private void GostericiyiGuncelle()
        {
            // Listeyi DataGridView'a bağla
            dgvEvyeler.DataSource = null; // Bağlantıyı kes
            dgvEvyeler.DataSource = EvyeListesi; // Yeni listeyi bağla
            dgvEvyeler.Refresh();
    
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            // Evye Ekleme formunu aç (taş boyutlarıyla)
            using (var formEkle = new EvyeEkleForm(_tasEn, _tasBoy, _testerePayi, EvyeListesi))
            {
                if (formEkle.ShowDialog() == DialogResult.OK)
                {
                    // Yeni evyeyi listeye ekle
                    EvyeListesi.Add(formEkle.YeniEvye);
                    GostericiyiGuncelle(); 

                }
            }
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            EvyeDuzenle();
        }

        private void DgvEvyeler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                EvyeDuzenle();
        }

        private void EvyeDuzenle()
        {
            if (dgvEvyeler.SelectedRows.Count == 0)
            {
                MessageBox.Show(Dil.Al("select_edit"), Dil.Al("warning"));
                return;
            }

            int idx = dgvEvyeler.SelectedRows[0].Index;
            if (idx < 0 || idx >= EvyeListesi.Count) return;

            EvyeBilgisi mevcut = EvyeListesi[idx];

            using (var formDuzenle = new EvyeEkleForm(mevcut, _tasEn, _tasBoy, _testerePayi, EvyeListesi))
            {
                if (formDuzenle.ShowDialog() == DialogResult.OK)
                {
                    // Mevcut evyeyi güncelle
                    EvyeListesi[idx] = formDuzenle.YeniEvye;
                    GostericiyiGuncelle();
                }
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvEvyeler.SelectedRows.Count == 0)
            {
                MessageBox.Show(Dil.Al("select_delete"), Dil.Al("warning"));
                return;
            }

            // Seçili satırları ters sırada döneriz ki indeksler kaymasın
            foreach (DataGridViewRow row in dgvEvyeler.SelectedRows.Cast<DataGridViewRow>().OrderByDescending(r => r.Index))
            {
                EvyeBilgisi silinecekEvye = row.DataBoundItem as EvyeBilgisi;
                if (silinecekEvye != null)
                {
                    EvyeListesi.Remove(silinecekEvye);
                }
            }
            GostericiyiGuncelle();
        }

        private void BtnTamam_Click(object sender, EventArgs e)
        {
            // Tamam butonuna basıldığında DialogResult OK döner
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}