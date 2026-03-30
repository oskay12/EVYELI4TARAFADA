using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    public class YerlestirmeForm : Form
    {
        private TasBilgisi _tas;
        private KesimPlani _plan;
        private SekilCizici _cizici;

        // Tabla boyutları (mm)
        private double _tablaEn = 3500;
        private double _tablaBoy = 2100;

        // Çıktı: Makine koordinat sisteminde ofsetler
        public double SonOfsetX { get; private set; } = 0;
        public double SonOfsetY { get; private set; } = 0;

        // İç durum
        private double _ofsetX = 0;
        private double _ofsetY = 0;
        private bool _surukluyor = false;
        private Point _sonMousePx;

        // Kontroller
        private Panel _cizimPanel;
        private TextBox _txtTablaEn, _txtTablaBoy;
        private Label _lblOfset, _lblTalimat;
        private TextBox _txtOfsetX, _txtOfsetY;

        public YerlestirmeForm(TasBilgisi tas, KesimPlani plan)
        {
            _tas = tas;
            _plan = plan;
            _cizici = new SekilCizici();

            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Plaka Yerleştirme Önizleme";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 30);
            this.KeyPreview = true;
            this.DoubleBuffered = true;

            // ═══════════════════════════════════════
            // ÜST PANEL: Tabla boyutu + ofset girişleri
            // ═══════════════════════════════════════
            Panel ustPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(33, 37, 41),
                Padding = new Padding(10, 8, 10, 8)
            };
            this.Controls.Add(ustPanel);

            int px = 10;

            // Tabla En
            ustPanel.Controls.Add(new Label { Text = "Taş En:", ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(px, 16), AutoSize = true });
            px += 70;
            _txtTablaEn = new TextBox { Text = _tablaEn.ToString(), Location = new Point(px, 13), Width = 65, Font = new Font("Segoe UI", 10F), BackColor = Color.FromArgb(52, 58, 64), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            _txtTablaEn.TextChanged += TablaBoyu_Changed;
            ustPanel.Controls.Add(_txtTablaEn);
            px += 75;

            // Tabla Boy
            ustPanel.Controls.Add(new Label { Text = "Taş Boy:", ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(px, 16), AutoSize = true });
            px += 75;
            _txtTablaBoy = new TextBox { Text = _tablaBoy.ToString(), Location = new Point(px, 13), Width = 65, Font = new Font("Segoe UI", 10F), BackColor = Color.FromArgb(52, 58, 64), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            _txtTablaBoy.TextChanged += TablaBoyu_Changed;
            ustPanel.Controls.Add(_txtTablaBoy);
            px += 90;

            // Ayırıcı
            ustPanel.Controls.Add(new Label { Text = "│", ForeColor = Color.Gray, Font = new Font("Segoe UI", 14F), Location = new Point(px, 8), AutoSize = true });
            px += 20;

            // Ofset X
            ustPanel.Controls.Add(new Label { Text = "Ofset X:", ForeColor = Color.FromArgb(13, 202, 240), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(px, 16), AutoSize = true });
            px += 60;
            _txtOfsetX = new TextBox { Text = "0", Location = new Point(px, 13), Width = 65, Font = new Font("Segoe UI", 10F), BackColor = Color.FromArgb(52, 58, 64), ForeColor = Color.FromArgb(13, 202, 240), BorderStyle = BorderStyle.FixedSingle };
            _txtOfsetX.KeyDown += TxtOfset_KeyDown;
            ustPanel.Controls.Add(_txtOfsetX);
            px += 75;

            // Ofset Y
            ustPanel.Controls.Add(new Label { Text = "Ofset Y:", ForeColor = Color.FromArgb(13, 202, 240), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(px, 16), AutoSize = true });
            px += 60;
            _txtOfsetY = new TextBox { Text = "0", Location = new Point(px, 13), Width = 65, Font = new Font("Segoe UI", 10F), BackColor = Color.FromArgb(52, 58, 64), ForeColor = Color.FromArgb(13, 202, 240), BorderStyle = BorderStyle.FixedSingle };
            _txtOfsetY.KeyDown += TxtOfset_KeyDown;
            ustPanel.Controls.Add(_txtOfsetY);
            px += 90;

            // Uygula butonu
            Button btnUygula = new Button
            {
                Text = "UYGULA",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(80, 30),
                Location = new Point(px, 11),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnUygula.FlatAppearance.BorderSize = 0;
            btnUygula.Click += BtnUygula_Click;
            ustPanel.Controls.Add(btnUygula);

            // ═══════════════════════════════════════
            // ALT PANEL: Ofset bilgisi + Onayla butonu
            // ═══════════════════════════════════════
            Panel altPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.FromArgb(33, 37, 41),
                Padding = new Padding(10)
            };
            this.Controls.Add(altPanel);

            _lblOfset = new Label
            {
                Text = "Ofset: X=0  Y=0",
                ForeColor = Color.FromArgb(13, 202, 240),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(15, 8),
                AutoSize = true
            };
            altPanel.Controls.Add(_lblOfset);

            _lblTalimat = new Label
            {
                Text = "Fare ile sürükle | Ok tuşları: 1mm | M: Hassas öteleme | Enter: Onayla",
                ForeColor = Color.FromArgb(150, 150, 150),
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(15, 35),
                AutoSize = true
            };
            altPanel.Controls.Add(_lblTalimat);

            // Onayla butonu
            Button btnOnayla = new Button
            {
                Text = "✅ ONAYLA",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(180, 45),
                Location = new Point(altPanel.Width - 200, 8),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnOnayla.FlatAppearance.BorderSize = 0;
            btnOnayla.Click += BtnOnayla_Click;
            altPanel.Controls.Add(btnOnayla);

            // İptal butonu
            Button btnIptal = new Button
            {
                Text = "İPTAL",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(100, 45),
                Location = new Point(altPanel.Width - 320, 8),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            altPanel.Controls.Add(btnIptal);

            // ═══════════════════════════════════════
            // ORTA: Çizim Paneli (DoubleBuffered)
            // ═══════════════════════════════════════
            _cizimPanel = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 22),
                Cursor = Cursors.SizeAll
            };
            _cizimPanel.Paint += CizimPanel_Paint;
            _cizimPanel.MouseDown += CizimPanel_MouseDown;
            _cizimPanel.MouseMove += CizimPanel_MouseMove;
            _cizimPanel.MouseUp += CizimPanel_MouseUp;
            this.Controls.Add(_cizimPanel);

            // Kontrolleri doğru sıraya koy (çizim paneli ortada)
            _cizimPanel.BringToFront();
        }

        // ═══════════════════════════════════════
        // ÇİZİM
        // ═══════════════════════════════════════
        private void CizimPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            _cizici.OlcekHesapla(_cizimPanel.Width, _cizimPanel.Height, _tablaEn, _tablaBoy);

            // 1. Tabla (gri arka plan)
            _cizici.TablaCiz(e.Graphics);

            // 2. Plaka (taş)
            _cizici.PlakaCiz(e.Graphics, _tas, _ofsetX, _ofsetY);

            // 3. Kenar kesim çizgileri
            _cizici.KenarlarCiz(e.Graphics, _tas, _plan, _ofsetX, _ofsetY);

            // 4. Evyeler
            _cizici.EvyelerCiz(e.Graphics, _tas, _ofsetX, _ofsetY);

            // 5. Lejant
            _cizici.LejantCiz(e.Graphics, _cizimPanel.Width, _cizimPanel.Height);
        }

        // ═══════════════════════════════════════
        // FARE SÜRÜKLEMESİ
        // ═══════════════════════════════════════
        private void CizimPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _surukluyor = true;
                _sonMousePx = e.Location;
                _cizimPanel.Cursor = Cursors.Hand;
            }
        }

        private void CizimPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_surukluyor) return;

            double olcek = _cizici.Olcek;
            if (olcek <= 0) return;

            // Piksel farkı → mm dönüşümü (makine koordinatlarında)
            double deltaX_mm = (e.X - _sonMousePx.X) / olcek;
            double deltaY_mm = -(e.Y - _sonMousePx.Y) / olcek; // Ekran Y ters çevirme

            _ofsetX += deltaX_mm;
            _ofsetY += deltaY_mm;
            _sonMousePx = e.Location;

            OfsetGuncelle();
            _cizimPanel.Invalidate();
        }

        private void CizimPanel_MouseUp(object sender, MouseEventArgs e)
        {
            _surukluyor = false;
            _cizimPanel.Cursor = Cursors.SizeAll;
        }

        // ═══════════════════════════════════════
        // KLAVYE
        // ═══════════════════════════════════════
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                    _ofsetX -= 1; OfsetGuncelle(); _cizimPanel.Invalidate(); return true;
                case Keys.Right:
                    _ofsetX += 1; OfsetGuncelle(); _cizimPanel.Invalidate(); return true;
                case Keys.Up:
                    _ofsetY += 1; OfsetGuncelle(); _cizimPanel.Invalidate(); return true;
                case Keys.Down:
                    _ofsetY -= 1; OfsetGuncelle(); _cizimPanel.Invalidate(); return true;

                case Keys.M:
                case Keys.M | Keys.Shift:
                    HassasOtelemeGoster();
                    return true;

                case Keys.Enter:
                    BtnOnayla_Click(null, null);
                    return true;

                case Keys.Escape:
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ═══════════════════════════════════════
        // M TUŞU: HASSAS ÖTELEME
        // ═══════════════════════════════════════
        private void HassasOtelemeGoster()
        {
            using (Form inputForm = new Form())
            {
                inputForm.Text = "Hassas Öteleme (mm)";
                inputForm.Size = new Size(320, 200);
                inputForm.StartPosition = FormStartPosition.CenterParent;
                inputForm.BackColor = Color.FromArgb(33, 37, 41);
                inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                inputForm.MaximizeBox = false;
                inputForm.MinimizeBox = false;

                var font = new Font("Segoe UI", 10F);
                var lblFont = new Font("Segoe UI", 10F, FontStyle.Bold);

                inputForm.Controls.Add(new Label { Text = "X Öteleme:", ForeColor = Color.White, Font = lblFont, Location = new Point(20, 20), AutoSize = true });
                TextBox txtX = new TextBox { Text = "0", Location = new Point(130, 18), Width = 120, Font = font, BackColor = Color.FromArgb(52, 58, 64), ForeColor = Color.White };
                inputForm.Controls.Add(txtX);

                inputForm.Controls.Add(new Label { Text = "Y Öteleme:", ForeColor = Color.White, Font = lblFont, Location = new Point(20, 58), AutoSize = true });
                TextBox txtY = new TextBox { Text = "0", Location = new Point(130, 56), Width = 120, Font = font, BackColor = Color.FromArgb(52, 58, 64), ForeColor = Color.White };
                inputForm.Controls.Add(txtY);

                inputForm.Controls.Add(new Label {
                    Text = "+ X=sağa, -X=sola | +Y=arkaya, -Y=öne",
                    ForeColor = Color.Gray, Font = new Font("Segoe UI", 8F),
                    Location = new Point(20, 90), AutoSize = true
                });

                Button btnTamam = new Button
                {
                    Text = "UYGULA", Font = lblFont, Size = new Size(230, 35), Location = new Point(20, 115),
                    BackColor = Color.FromArgb(13, 110, 253), ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
                };
                btnTamam.FlatAppearance.BorderSize = 0;
                btnTamam.Click += (s, e) =>
                {
                    if (double.TryParse(txtX.Text.Replace(",", "."),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double dx))
                        _ofsetX += dx;

                    if (double.TryParse(txtY.Text.Replace(",", "."),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture, out double dy))
                        _ofsetY += dy;

                    inputForm.DialogResult = DialogResult.OK;
                    inputForm.Close();
                };
                inputForm.Controls.Add(btnTamam);
                inputForm.AcceptButton = btnTamam;

                txtX.Focus();
                txtX.SelectAll();

                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    OfsetGuncelle();
                    _cizimPanel.Invalidate();
                }
            }
        }

        // ═══════════════════════════════════════
        // TOOLBAR İŞLEVLERİ
        // ═══════════════════════════════════════
        private void TablaBoyu_Changed(object sender, EventArgs e)
        {
            if (double.TryParse(_txtTablaEn.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double en) && en > 0)
                _tablaEn = en;

            if (double.TryParse(_txtTablaBoy.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double boy) && boy > 0)
                _tablaBoy = boy;

            _cizimPanel.Invalidate();
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            // Ofset kutularından doğrudan değer uygula
            if (double.TryParse(_txtOfsetX.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double ox))
                _ofsetX = ox;

            if (double.TryParse(_txtOfsetY.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double oy))
                _ofsetY = oy;

            OfsetGuncelle();
            _cizimPanel.Invalidate();
        }

        private void TxtOfset_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnUygula_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // ═══════════════════════════════════════
        // ONAY
        // ═══════════════════════════════════════
        private void BtnOnayla_Click(object sender, EventArgs e)
        {
            SonOfsetX = Math.Round(_ofsetX, 3);
            SonOfsetY = Math.Round(_ofsetY, 3);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ═══════════════════════════════════════
        // YARDIMCI
        // ═══════════════════════════════════════
        private void OfsetGuncelle()
        {
            _lblOfset.Text = $"Ofset: X={_ofsetX:F1} mm  Y={_ofsetY:F1} mm";
            _txtOfsetX.Text = _ofsetX.ToString("F1");
            _txtOfsetY.Text = _ofsetY.ToString("F1");
        }
    }

    /// <summary>DoubleBuffered Panel (çizim titrememesi için)</summary>
    internal class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
    }
}
