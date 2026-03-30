using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace EVYELI4TARAFADA
{
    /// <summary>
    /// Plaka, kenarlar ve evyeleri Graphics ile çizen yardımcı sınıf.
    /// Koordinat sistemi: Makine (X sağa, Y yukarı = arka) → Ekran (X sağa, Y aşağı)
    /// </summary>
    public class SekilCizici
    {
        // Renkler
        private static readonly Color TablaRenk = Color.FromArgb(60, 63, 65);
        private static readonly Color TablaKenarRenk = Color.FromArgb(100, 100, 100);
        private static readonly Color PlakaRenk = Color.FromArgb(180, 160, 140);
        private static readonly Color PlakaKenarRenk = Color.FromArgb(120, 100, 80);
        private static readonly Color Kesim45Renk = Color.FromArgb(40, 167, 69);      // Yeşil
        private static readonly Color KesimDuzRenk = Color.FromArgb(220, 53, 69);      // Kırmızı
        private static readonly Color EvyeRenk = Color.FromArgb(255, 165, 0);          // Turuncu
        private static readonly Color EvyeDolguRenk = Color.FromArgb(40, 255, 165, 0); // Saydam turuncu
        private static readonly Color CokertmeRenk = Color.FromArgb(150, 100, 200);    // Mor
        private static readonly Color IzgaraRenk = Color.FromArgb(40, 255, 255, 255);  // Çok saydam beyaz
        private static readonly Color OlcuRenk = Color.FromArgb(200, 200, 200);
        private static readonly Color SifirNoktaRenk = Color.FromArgb(255, 50, 50);

        private double _olcek;
        private int _marjX, _marjY;
        private double _tablaEn, _tablaBoy;

        /// <summary>
        /// Çizim ölçeğini hesaplar.
        /// </summary>
        public void OlcekHesapla(int panelW, int panelH, double tablaEn, double tablaBoy)
        {
            _tablaEn = tablaEn;
            _tablaBoy = tablaBoy;

            double olcekX = (panelW - 80) / tablaEn;
            double olcekY = (panelH - 80) / tablaBoy;
            _olcek = Math.Min(olcekX, olcekY);

            // Ortala
            _marjX = (int)((panelW - tablaEn * _olcek) / 2);
            _marjY = (int)((panelH - tablaBoy * _olcek) / 2);
        }

        public double Olcek => _olcek;

        // Makine X (mm) → Ekran X (px)
        private int ToScreenX(double mm) => (int)(mm * _olcek) + _marjX;
        
        // Makine Y (mm) → Ekran Y (px). Makine Y+ = arka = ekranda üst
        // Makine Y- = ön = ekranda alt
        // Tabla: Y aralığı [0, -tablaBoy] → ekranda [marjY, marjY + tablaBoy*olcek]
        private int ToScreenY(double mm) => (int)(-mm * _olcek) + _marjY;

        // Ekran → Makine dönüşümleri (fare sürükleme için)
        public double ToMachineX(int screenX) => (screenX - _marjX) / _olcek;
        public double ToMachineY(int screenY) => -(screenY - _marjY) / _olcek;

        /// <summary>
        /// Tabla alanını çizer (koyu gri dikdörtgen).
        /// Tabla: X=[0, tablaEn], Y=[0, -tablaBoy]
        /// </summary>
        public void TablaCiz(Graphics g)
        {
            int x = ToScreenX(0);
            int y = ToScreenY(0);
            int w = (int)(_tablaEn * _olcek);
            int h = (int)(_tablaBoy * _olcek);

            using (var fill = new SolidBrush(TablaRenk))
            using (var border = new Pen(TablaKenarRenk, 2))
            {
                g.FillRectangle(fill, x, y, w, h);
                g.DrawRectangle(border, x, y, w, h);
            }

            // Izgaralar (100mm aralıklı)
            using (var pen = new Pen(IzgaraRenk, 1))
            {
                for (double mx = 100; mx < _tablaEn; mx += 100)
                {
                    int sx = ToScreenX(mx);
                    g.DrawLine(pen, sx, y, sx, y + h);
                }
                for (double my = -100; my > -_tablaBoy; my -= 100)
                {
                    int sy = ToScreenY(my);
                    g.DrawLine(pen, x, sy, x + w, sy);
                }
            }

            // Sıfır noktası işareti
            using (var pen = new Pen(SifirNoktaRenk, 2))
            {
                int sx = ToScreenX(0);
                int sy = ToScreenY(0);
                g.DrawLine(pen, sx - 8, sy, sx + 8, sy);
                g.DrawLine(pen, sx, sy - 8, sx, sy + 8);
            }
        }

        /// <summary>
        /// Plaka dikdörtgenini çizer (ofsetli konum).
        /// Plaka: X=[ofsetX, ofsetX+En], Y=[-ofsetY, -(ofsetY+Boy)]
        /// NOT: Makine koordinatında ofsetY negatif = öne kayma
        /// </summary>
        public void PlakaCiz(Graphics g, TasBilgisi tas, double ofsetX, double ofsetY)
        {
            int x = ToScreenX(ofsetX);
            int y = ToScreenY(ofsetY);  // ofsetY: makine koordinatında (+ = arka)
            int w = (int)(tas.En * _olcek);
            int h = (int)(tas.Boy * _olcek);

            using (var fill = new SolidBrush(PlakaRenk))
            using (var border = new Pen(PlakaKenarRenk, 2))
            {
                g.FillRectangle(fill, x, y, w, h);
                g.DrawRectangle(border, x, y, w, h);
            }

            // Boyut yazıları
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(OlcuRenk))
            {
                // En (üst)
                string enText = $"{tas.En:0} mm";
                SizeF enSize = g.MeasureString(enText, font);
                g.DrawString(enText, font, brush, x + w / 2 - enSize.Width / 2, y - enSize.Height - 2);

                // Boy (sağ)
                string boyText = $"{tas.Boy:0} mm";
                SizeF boySize = g.MeasureString(boyText, font);
                g.DrawString(boyText, font, brush, x + w + 4, y + h / 2 - boySize.Height / 2);
            }
        }

        /// <summary>
        /// Kenar kesim çizgilerini çizer.
        /// </summary>
        public void KenarlarCiz(Graphics g, TasBilgisi tas, KesimPlani plan, double ofsetX, double ofsetY)
        {
            float kalinlik = 3f;

            // Sol kenar
            if (plan.Sol_Kesilecek)
            {
                Color renk = plan.Kenar1_45Derece ? Kesim45Renk : KesimDuzRenk;
                using (var pen = new Pen(renk, kalinlik))
                {
                    int x = ToScreenX(ofsetX);
                    g.DrawLine(pen, x, ToScreenY(ofsetY), x, ToScreenY(ofsetY - tas.Boy));
                }
            }

            // Ön kenar (alt)
            if (plan.On_Kesilecek)
            {
                Color renk = plan.Kenar2_45Derece ? Kesim45Renk : KesimDuzRenk;
                using (var pen = new Pen(renk, kalinlik))
                {
                    int y = ToScreenY(ofsetY - tas.Boy);
                    g.DrawLine(pen, ToScreenX(ofsetX), y, ToScreenX(ofsetX + tas.En), y);
                }
            }

            // Sağ kenar
            if (plan.Sag_Kesilecek)
            {
                Color renk = plan.Kenar3_45Derece ? Kesim45Renk : KesimDuzRenk;
                using (var pen = new Pen(renk, kalinlik))
                {
                    int x = ToScreenX(ofsetX + tas.En);
                    g.DrawLine(pen, x, ToScreenY(ofsetY), x, ToScreenY(ofsetY - tas.Boy));
                }
            }

            // Arka kenar (üst)
            if (plan.Arka_Kesilecek)
            {
                Color renk = plan.Kenar4_45Derece ? Kesim45Renk : KesimDuzRenk;
                using (var pen = new Pen(renk, kalinlik))
                {
                    int y = ToScreenY(ofsetY);
                    g.DrawLine(pen, ToScreenX(ofsetX), y, ToScreenX(ofsetX + tas.En), y);
                }
            }
        }

        /// <summary>
        /// Evyeleri çizer.
        /// EvyeBilgisi.BaslangicX/Y: Plakanın sol/arka kenarından mesafe
        /// </summary>
        public void EvyelerCiz(Graphics g, TasBilgisi tas, double ofsetX, double ofsetY)
        {
            if (tas.Evyeler == null) return;

            foreach (var evye in tas.Evyeler)
            {
                // Evye makine konumu (plaka orijinine göre)
                double evyeX = ofsetX + evye.BaslangicX + tas.TesterePayi;
                double evyeY = ofsetY - evye.BaslangicY - tas.TesterePayi;

                int sx = ToScreenX(evyeX);
                int sy = ToScreenY(evyeY);
                int sw = (int)(evye.En * _olcek);
                int sh = (int)(evye.Boy * _olcek);

                using (var fill = new SolidBrush(EvyeDolguRenk))
                using (var border = new Pen(EvyeRenk, 2))
                {
                    if (evye.Tip == EvyeTipi.Radiuslu && evye.KoseRadiusu > 0)
                    {
                        // Radiuslu dikdörtgen
                        int r = (int)(evye.KoseRadiusu * _olcek);
                        if (r > sw / 2) r = sw / 2;
                        if (r > sh / 2) r = sh / 2;

                        using (var path = RoundedRect(sx, sy, sw, sh, r))
                        {
                            g.FillPath(fill, path);
                            g.DrawPath(border, path);
                        }
                    }
                    else
                    {
                        g.FillRectangle(fill, sx, sy, sw, sh);
                        g.DrawRectangle(border, sx, sy, sw, sh);
                    }
                }

                // Evye bilgi yazısı
                using (var font = new Font("Segoe UI", 7.5F))
                using (var brush = new SolidBrush(EvyeRenk))
                {
                    string tip = evye.Tip == EvyeTipi.Radiuslu ? "R" : evye.Tip == EvyeTipi.Kose45 ? "45°" : "D";
                    string text = $"{tip} {evye.En:0}x{evye.Boy:0}";
                    SizeF ts = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, sx + sw / 2 - ts.Width / 2, sy + sh / 2 - ts.Height / 2);
                }

                // Çökertme göster
                if (evye.CokertmeGenisligi > 0 && evye.CokertmeDerinligi > 0)
                {
                    int cw = (int)(evye.CokertmeGenisligi * _olcek);
                    using (var pen = new Pen(CokertmeRenk, 1) { DashStyle = DashStyle.Dash })
                    {
                        g.DrawRectangle(pen, sx - cw, sy - cw, sw + 2 * cw, sh + 2 * cw);
                    }
                }
            }
        }

        /// <summary>Yuvarlak köşeli dikdörtgen GraphicsPath oluşturur.</summary>
        private GraphicsPath RoundedRect(int x, int y, int w, int h, int r)
        {
            int d = r * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(x, y, d, d, 180, 90);           // Sol üst
            path.AddArc(x + w - d, y, d, d, 270, 90);    // Sağ üst
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);  // Sağ alt
            path.AddArc(x, y + h - d, d, d, 90, 90);     // Sol alt
            path.CloseFigure();
            return path;
        }

        /// <summary>Lejant çizer.</summary>
        public void LejantCiz(Graphics g, int panelW, int panelH)
        {
            int x = 10, y = panelH - 80;
            using (var font = new Font("Segoe UI", 8F))
            {
                DrawLegendItem(g, x, y, Kesim45Renk, "45° Açılı Kesim", font); y += 18;
                DrawLegendItem(g, x, y, KesimDuzRenk, "Düz Kesim", font); y += 18;
                DrawLegendItem(g, x, y, EvyeRenk, "Evye", font); y += 18;
                DrawLegendItem(g, x, y, SifirNoktaRenk, "Sıfır Noktası", font);
            }
        }

        private void DrawLegendItem(Graphics g, int x, int y, Color color, string text, Font font)
        {
            using (var brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, x, y + 2, 12, 12);
                g.DrawString(text, font, Brushes.White, x + 18, y);
            }
        }
    }
}
