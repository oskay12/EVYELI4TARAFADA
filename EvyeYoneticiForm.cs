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

        public EvyeYoneticiForm(List<EvyeBilgisi> mevcutListe)
        {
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
            this.Text = "Evye Yönetimi";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // DataGridView Oluştur
            dgvEvyeler = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(565, 300),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = true,
                AutoGenerateColumns = false
            };

            // Sütunları Tanımla
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Tip", HeaderText = "Tipi", Width = 80 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "En", HeaderText = "En (X)", Width = 70 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Boy", HeaderText = "Boy (Y)", Width = 70 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BaslangicX", HeaderText = "X Konumu", Width = 80 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BaslangicY", HeaderText = "Y Konumu", Width = 80 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KoseRadiusu", HeaderText = "Radius (R)", Width = 70 });
            dgvEvyeler.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FrezeCapi", HeaderText = "Freze Çapı", Width = 70 });

            this.Controls.Add(dgvEvyeler);

            // Butonları Oluştur
            btnEkle = new Button { Text = "Ekle", Left = 10, Top = 330, Width = 100, Height = 40, BackColor = Color.LightSkyBlue, FlatStyle = FlatStyle.Flat };
            btnEkle.Click += BtnEkle_Click;

            btnSil = new Button { Text = "Seçiliyi Sil", Left = 120, Top = 330, Width = 100, Height = 40, BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSil.Click += BtnSil_Click;

            btnTamam = new Button { Text = "Tamam (Kaydet)", Left = 475, Top = 330, Width = 100, Height = 40, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnTamam.Click += BtnTamam_Click;

            this.Controls.Add(btnEkle);
            this.Controls.Add(btnSil);
            this.Controls.Add(btnTamam);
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
            // Evye Ekleme formunu aç
            using (var formEkle = new EvyeEkleForm())
            {
                if (formEkle.ShowDialog() == DialogResult.OK)
                {
                    // Yeni evyeyi listeye ekle
                    EvyeListesi.Add(formEkle.YeniEvye);
                    GostericiyiGuncelle(); 

                }
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvEvyeler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir evye seçiniz.");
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