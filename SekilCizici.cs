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
        private static readonly Color Kesim45Renk = Color.FromArgb(40, 167, 69);
        private static readonly Color KesimDuzRenk = Color.FromArgb(220, 53, 69);
        private static readonly Color EvyeRenk = Color.FromArgb(255, 165, 0);
        private static readonly Color EvyeDolguRenk = Color.FromArgb(40, 255, 165, 0);
        private static readonly Color CokertmeRenk = Color.FromArgb(150, 100, 200);
        private static readonly Color IzgaraRenk = Color.FromArgb(40, 255, 255, 255);
        private static readonly Color OlcuRenk = Color.FromArgb(200, 200, 200);
        private static readonly Color SifirNoktaRenk = Color.FromArgb(255, 50, 50);
        private static readonly Color MerkezRenk = Color.FromArgb(255, 215, 0); // Altın sarısı
        private static readonly Color CitaRenk = Color.FromArgb(205, 150, 90);
        private static readonly Color CitaKenarRenk = Color.FromArgb(160, 110, 50);

        private double _olcek;
        private int _marjX, _marjY;
        private double _tablaEn, _tablaBoy;
        private bool _solAlt = false;
        private double _citaBoslugu = 3.0;
        public double CitaBoslugu => _citaBoslugu;

        /// <summary>True ise fotoğraf arka planda var — şekiller yarı-saydam çizilir, taş deseni görünsün.</summary>
        public bool FotoAktif { get; set; } = false;

        public void OlcekHesapla(int panelW, int panelH, double tablaEn, double tablaBoy)
        {
            _tablaEn = tablaEn;
            _tablaBoy = tablaBoy;
            var ayarlar = AyarYoneticisi.Yukle();
            _solAlt = ayarlar?.ReferansNoktasi == ReferansNoktasi.SolAlt;
            _citaBoslugu = (ayarlar != null && ayarlar.TezgahCitaBoslugu > 0) ? ayarlar.TezgahCitaBoslugu : 3.0;

            double olcekX = (panelW - 80) / tablaEn;
            double olcekY = (panelH - 80) / tablaBoy;
            _olcek = Math.Min(olcekX, olcekY);

            _marjX = (int)((panelW - tablaEn * _olcek) / 2);
            // SolAlt: Y=0 ekranın altında olmalı → marjY yukarı kaydırılır
            if (_solAlt)
                _marjY = (int)((panelH + tablaBoy * _olcek) / 2);
            else
                _marjY = (int)((panelH - tablaBoy * _olcek) / 2);
        }

        public double Olcek => _olcek;

        private int ToScreenX(double mm) => (int)(mm * _olcek) + _marjX;
        private int ToScreenY(double mm) => (int)(-mm * _olcek) + _marjY;

        public double ToMachineX(int screenX) => (screenX - _marjX) / _olcek;
        public double ToMachineY(int screenY) => -(screenY - _marjY) / _olcek;

        /// <summary>Tabla alanını çizer. izgaraCiz=false ise ızgara çizgileri atlanır.</summary>
        public void TablaCiz(Graphics g, bool izgaraCiz = true)
        {
            int x = ToScreenX(0);
            int y = _solAlt ? ToScreenY(_tablaBoy) : ToScreenY(0);
            int w = (int)(_tablaEn * _olcek);
            int h = (int)(_tablaBoy * _olcek);

            using (var fill = new SolidBrush(TablaRenk))
            using (var border = new Pen(TablaKenarRenk, 2))
            {
                g.FillRectangle(fill, x, y, w, h);
                g.DrawRectangle(border, x, y, w, h);
            }

            if (izgaraCiz)
            {
                using (var pen = new Pen(IzgaraRenk, 1))
                {
                    for (double mx = 100; mx < _tablaEn; mx += 100)
                    {
                        int sx = ToScreenX(mx);
                        g.DrawLine(pen, sx, y, sx, y + h);
                    }
                    if (_solAlt)
                    {
                        for (double my = 100; my < _tablaBoy; my += 100)
                        {
                            int sy = ToScreenY(my);
                            g.DrawLine(pen, x, sy, x + w, sy);
                        }
                    }
                    else
                    {
                        for (double my = -100; my > -_tablaBoy; my -= 100)
                        {
                            int sy = ToScreenY(my);
                            g.DrawLine(pen, x, sy, x + w, sy);
                        }
                    }
                }
            }

            // Sıfır noktası
            using (var pen = new Pen(SifirNoktaRenk, 2))
            {
                int sx = ToScreenX(0);
                int sy = ToScreenY(0);
                g.DrawLine(pen, sx - 8, sy, sx + 8, sy);
                g.DrawLine(pen, sx, sy - 8, sx, sy + 8);
            }
        }

        /// <summary>
        /// Plaka + Kenarlar + Evyeleri döndürülmüş olarak çizer.
        /// Graphics transform kullanarak döndürme uygular.
        /// </summary>
        public void DondurulmusCiz(Graphics g, TasBilgisi tas, KesimPlani plan,
            double ofsetX, double ofsetY, double aciDerece, double merkezX, double merkezY)
        {
            // Döndürme merkezinin ekran koordinatlarını hesapla
            float pivotSX = (float)((merkezX + ofsetX) * _olcek) + _marjX;
            float pivotSY = (float)(-(merkezY + ofsetY) * _olcek) + _marjY;

            // Transform kaydet
            var savedTransform = g.Transform.Clone();

            // Döndürme uygula (ekran koordinatlarında, saat yönü tersi = pozitif)
            // Ekranda Y ters olduğu için açıyı tersine çeviriyoruz
            g.TranslateTransform(pivotSX, pivotSY);
            g.RotateTransform(-(float)aciDerece); // Ekran Y ters → açı da ters
            g.TranslateTransform(-pivotSX, -pivotSY);

            // Çiz
            PlakaCiz(g, tas, ofsetX, ofsetY);
            KenarlarCiz(g, tas, plan, ofsetX, ofsetY);
            EvyelerCiz(g, tas, ofsetX, ofsetY);
            CitalarCiz(g, tas, plan, ofsetX, ofsetY);

            // Transform geri yükle
            g.Transform = savedTransform;
            savedTransform.Dispose();

            // Döndürme merkezi işareti (transform dışında, her zaman sabit)
            if (aciDerece != 0)
            {
                using (var pen = new Pen(MerkezRenk, 2))
                {
                    int mcx = (int)pivotSX;
                    int mcy = (int)pivotSY;
                    g.DrawLine(pen, mcx - 10, mcy, mcx + 10, mcy);
                    g.DrawLine(pen, mcx, mcy - 10, mcx, mcy + 10);
                    g.DrawEllipse(pen, mcx - 6, mcy - 6, 12, 12);
                }
            }
        }

        private void CitalarCiz(Graphics g, TasBilgisi tas, KesimPlani plan, double ofsetX, double ofsetY, Color? ozelRenk = null)
        {
            if (tas == null || plan == null || tas.CitaGenisligi <= 0) return;
            if (!plan.Kenar1_Cita && !plan.Kenar2_Cita && !plan.Kenar3_Cita && !plan.Kenar4_Cita) return;

            double cw = tas.CitaGenisligi;
            double tp = tas.TesterePayi;
            double gap = (tp / 2.0) + _citaBoslugu;

            Color dolguRenk = ozelRenk.HasValue
                ? Color.FromArgb(100, ozelRenk.Value.R, ozelRenk.Value.G, ozelRenk.Value.B)
                : (FotoAktif ? Color.FromArgb(70, CitaRenk.R, CitaRenk.G, CitaRenk.B) : CitaRenk);

            Color kenarRenk = ozelRenk.HasValue
                ? Color.FromArgb(180, ozelRenk.Value.R, ozelRenk.Value.G, ozelRenk.Value.B)
                : (FotoAktif ? Color.FromArgb(180, CitaKenarRenk.R, CitaKenarRenk.G, CitaKenarRenk.B) : CitaKenarRenk);

            double yArka = _solAlt ? (ofsetY + tas.Boy) : ofsetY;
            double yOn = _solAlt ? ofsetY : (ofsetY - tas.Boy);

            int syArka = ToScreenY(yArka);
            int syOn = ToScreenY(yOn);
            int syTop = Math.Min(syArka, syOn);
            int shBoy = Math.Abs(syOn - syArka);
            if (shBoy < 2) shBoy = 2;

            int sxSol = ToScreenX(ofsetX);
            int swEn = (int)(tas.En * _olcek);
            if (swEn < 2) swEn = 2;

            using (var fill = new SolidBrush(dolguRenk))
            using (var border = new Pen(kenarRenk, 1.5f))
            using (var pen45 = new Pen(Kesim45Renk, 2.5f))
            using (var penDuz = new Pen(KesimDuzRenk, 2.5f))
            using (var penTestere = new Pen(Color.FromArgb(120, 255, 255, 255), 1f) { DashStyle = DashStyle.Dash })
            using (var font = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            using (var textBrush = new SolidBrush(Color.White))
            {
                string stripText = $"{Dil.Al("strip")} {cw:0} mm";

                if (plan.Kenar1_Cita)
                {
                    double xOuter = ofsetX - gap - cw;
                    int sx = ToScreenX(xOuter);
                    int sw = (int)(cw * _olcek);
                    if (sw < 2) sw = 2;

                    g.FillRectangle(fill, sx, syTop, sw, shBoy);
                    g.DrawRectangle(border, sx, syTop, sw, shBoy);
                    g.DrawLine(pen45, sx + sw, syTop, sx + sw, syTop + shBoy);
                    g.DrawLine(penDuz, sx, syTop, sx, syTop + shBoy);

                    int sxGap = ToScreenX(ofsetX - gap / 2.0);
                    g.DrawLine(penTestere, sxGap, syTop, sxGap, syTop + shBoy);

                    CitaMetinDikeyCiz(g, stripText, cw, sx, syTop, sw, shBoy, font, textBrush);
                }

                if (plan.Kenar2_Cita)
                {
                    double yInner = yOn - gap;
                    double yOuter = yOn - gap - cw;
                    int syInner = ToScreenY(yInner);
                    int syOuter = ToScreenY(yOuter);
                    int sy = Math.Min(syInner, syOuter);
                    int sh = Math.Abs(syInner - syOuter);
                    if (sh < 2) sh = 2;

                    g.FillRectangle(fill, sxSol, sy, swEn, sh);
                    g.DrawRectangle(border, sxSol, sy, swEn, sh);

                    int syCita45 = ToScreenY(yInner);
                    int syCitaDuz = ToScreenY(yOuter);
                    g.DrawLine(pen45, sxSol, syCita45, sxSol + swEn, syCita45);
                    g.DrawLine(penDuz, sxSol, syCitaDuz, sxSol + swEn, syCitaDuz);

                    int syGap = ToScreenY(yOn - gap / 2.0);
                    g.DrawLine(penTestere, sxSol, syGap, sxSol + swEn, syGap);

                    CitaMetinYatayCiz(g, stripText, cw, sxSol, sy, swEn, sh, font, textBrush);
                }

                if (plan.Kenar3_Cita)
                {
                    double xInner = ofsetX + tas.En + gap;
                    int sx = ToScreenX(xInner);
                    int sw = (int)(cw * _olcek);
                    if (sw < 2) sw = 2;

                    g.FillRectangle(fill, sx, syTop, sw, shBoy);
                    g.DrawRectangle(border, sx, syTop, sw, shBoy);
                    g.DrawLine(pen45, sx, syTop, sx, syTop + shBoy);
                    g.DrawLine(penDuz, sx + sw, syTop, sx + sw, syTop + shBoy);

                    int sxGap = ToScreenX(ofsetX + tas.En + gap / 2.0);
                    g.DrawLine(penTestere, sxGap, syTop, sxGap, syTop + shBoy);

                    CitaMetinDikeyCiz(g, stripText, cw, sx, syTop, sw, shBoy, font, textBrush);
                }

                if (plan.Kenar4_Cita)
                {
                    double yInner = yArka + gap;
                    double yOuter = yArka + gap + cw;
                    int syInner = ToScreenY(yInner);
                    int syOuter = ToScreenY(yOuter);
                    int sy = Math.Min(syInner, syOuter);
                    int sh = Math.Abs(syInner - syOuter);
                    if (sh < 2) sh = 2;

                    g.FillRectangle(fill, sxSol, sy, swEn, sh);
                    g.DrawRectangle(border, sxSol, sy, swEn, sh);

                    int syCita45 = ToScreenY(yInner);
                    int syCitaDuz = ToScreenY(yOuter);
                    g.DrawLine(pen45, sxSol, syCita45, sxSol + swEn, syCita45);
                    g.DrawLine(penDuz, sxSol, syCitaDuz, sxSol + swEn, syCitaDuz);

                    int syGap = ToScreenY(yArka + gap / 2.0);
                    g.DrawLine(penTestere, sxSol, syGap, sxSol + swEn, syGap);

                    CitaMetinYatayCiz(g, stripText, cw, sxSol, sy, swEn, sh, font, textBrush);
                }
            }
        }

        private void CitaMetinYatayCiz(Graphics g, string text, double cw, int x, int y, int w, int h, Font font, Brush brush)
        {
            if (h < 9) return;
            SizeF sz = g.MeasureString(text, font);
            float cx = x + w / 2f;
            float cy = y + h / 2f;
            if (w > sz.Width + 4 && h >= sz.Height)
            {
                g.DrawString(text, font, brush, cx - sz.Width / 2f, cy - sz.Height / 2f);
            }
            else
            {
                string kisa = $"{cw:0}";
                SizeF sz2 = g.MeasureString(kisa, font);
                if (w > sz2.Width && h >= sz2.Height)
                    g.DrawString(kisa, font, brush, cx - sz2.Width / 2f, cy - sz2.Height / 2f);
            }
        }

        private void CitaMetinDikeyCiz(Graphics g, string text, double cw, int x, int y, int w, int h, Font font, Brush brush)
        {
            if (w < 9) return;
            float cx = x + w / 2f;
            float cy = y + h / 2f;
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(-90);
            SizeF sz = g.MeasureString(text, font);
            if (h > sz.Width + 4 && w >= sz.Height)
            {
                g.DrawString(text, font, brush, -sz.Width / 2f, -sz.Height / 2f);
            }
            else
            {
                string kisa = $"{cw:0}";
                SizeF sz2 = g.MeasureString(kisa, font);
                if (h > sz2.Width && w >= sz2.Height)
                    g.DrawString(kisa, font, brush, -sz2.Width / 2f, -sz2.Height / 2f);
            }
            g.Restore(state);
        }

        private void PlakaCiz(Graphics g, TasBilgisi tas, double ofsetX, double ofsetY)
        {
            int x = ToScreenX(ofsetX);
            int y = _solAlt ? ToScreenY(ofsetY + tas.Boy) : ToScreenY(ofsetY);
            int w = (int)(tas.En * _olcek);
            int h = (int)(tas.Boy * _olcek);

            // Fotoğraf varken plaka yarı-saydam → taş deseni görünsün
            Color dolguRenk = FotoAktif
                ? Color.FromArgb(60, PlakaRenk.R, PlakaRenk.G, PlakaRenk.B)
                : PlakaRenk;
            Color kenarRenk = FotoAktif
                ? Color.FromArgb(180, PlakaKenarRenk.R, PlakaKenarRenk.G, PlakaKenarRenk.B)
                : PlakaKenarRenk;

            using (var fill = new SolidBrush(dolguRenk))
            using (var border = new Pen(kenarRenk, 2))
            {
                g.FillRectangle(fill, x, y, w, h);
                g.DrawRectangle(border, x, y, w, h);
            }

            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(OlcuRenk))
            {
                string enText = $"{tas.En:0} mm";
                SizeF enSize = g.MeasureString(enText, font);
                g.DrawString(enText, font, brush, x + w / 2 - enSize.Width / 2, y - enSize.Height - 2);

                string boyText = $"{tas.Boy:0} mm";
                SizeF boySize = g.MeasureString(boyText, font);
                g.DrawString(boyText, font, brush, x + w + 4, y + h / 2 - boySize.Height / 2);
            }
        }

        private void KenarlarCiz(Graphics g, TasBilgisi tas, KesimPlani plan, double ofsetX, double ofsetY)
        {
            float kalinlik = 3f;
            double yArka = _solAlt ? (ofsetY + tas.Boy) : ofsetY;
            double yOn = _solAlt ? ofsetY : (ofsetY - tas.Boy);

            // SOL KENAR (dikey: yArka → yOn)
            if (plan.Sol_Kesilecek)
            {
                int x = ToScreenX(ofsetX);
                if (plan.Sol_BolmeNoktasi > 0 && plan.Sol_BolmeNoktasi < tas.Boy)
                {
                    double bolmeY = yArka - plan.Sol_BolmeNoktasi;
                    Color ilkRenk = plan.Sol_IlkBolumAcili ? Kesim45Renk : KesimDuzRenk;
                    Color ikinciRenk = plan.Sol_IlkBolumAcili ? KesimDuzRenk : Kesim45Renk;
                    bool ilkIptal = plan.Sol_IlkBolumAcili ? plan.Sol_AciliIptal : plan.Sol_DuzIptal;
                    bool ikinciIptal = plan.Sol_IlkBolumAcili ? plan.Sol_DuzIptal : plan.Sol_AciliIptal;

                    if (!ilkIptal)
                    {
                        using (var pen1 = new Pen(ilkRenk, kalinlik))
                            g.DrawLine(pen1, x, ToScreenY(yArka), x, ToScreenY(bolmeY));
                    }
                    else
                    {
                        using (var pen1 = new Pen(Color.FromArgb(90, 90, 95), kalinlik) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                            g.DrawLine(pen1, x, ToScreenY(yArka), x, ToScreenY(bolmeY));
                    }

                    if (!ikinciIptal)
                    {
                        using (var pen2 = new Pen(ikinciRenk, kalinlik))
                            g.DrawLine(pen2, x, ToScreenY(bolmeY), x, ToScreenY(yOn));
                    }
                    else
                    {
                        using (var pen2 = new Pen(Color.FromArgb(90, 90, 95), kalinlik) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                            g.DrawLine(pen2, x, ToScreenY(bolmeY), x, ToScreenY(yOn));
                    }
                    BolmeIsaretiCiz(g, x, ToScreenY(bolmeY));
                }
                else
                {
                    Color renk = plan.Kenar1_45Derece ? Kesim45Renk : KesimDuzRenk;
                    using (var pen = new Pen(renk, kalinlik))
                        g.DrawLine(pen, x, ToScreenY(yArka), x, ToScreenY(yOn));
                }
            }

            // ÖN KENAR (yatay: xSol → xSag)
            if (plan.On_Kesilecek)
            {
                int y = ToScreenY(yOn);
                if (plan.On_BolmeNoktasi > 0 && plan.On_BolmeNoktasi < tas.En)
                {
                    double bolmeX = ofsetX + plan.On_BolmeNoktasi;
                    Color ilkRenk = plan.On_IlkBolumAcili ? Kesim45Renk : KesimDuzRenk;
                    Color ikinciRenk = plan.On_IlkBolumAcili ? KesimDuzRenk : Kesim45Renk;
                    bool ilkIptal = plan.On_IlkBolumAcili ? plan.On_AciliIptal : plan.On_DuzIptal;
                    bool ikinciIptal = plan.On_IlkBolumAcili ? plan.On_DuzIptal : plan.On_AciliIptal;

                    if (!ilkIptal)
                    {
                        using (var pen1 = new Pen(ilkRenk, kalinlik))
                            g.DrawLine(pen1, ToScreenX(ofsetX), y, ToScreenX(bolmeX), y);
                    }
                    else
                    {
                        using (var pen1 = new Pen(Color.FromArgb(90, 90, 95), kalinlik) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                            g.DrawLine(pen1, ToScreenX(ofsetX), y, ToScreenX(bolmeX), y);
                    }

                    if (!ikinciIptal)
                    {
                        using (var pen2 = new Pen(ikinciRenk, kalinlik))
                            g.DrawLine(pen2, ToScreenX(bolmeX), y, ToScreenX(ofsetX + tas.En), y);
                    }
                    else
                    {
                        using (var pen2 = new Pen(Color.FromArgb(90, 90, 95), kalinlik) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                            g.DrawLine(pen2, ToScreenX(bolmeX), y, ToScreenX(ofsetX + tas.En), y);
                    }
                    BolmeIsaretiCiz(g, ToScreenX(bolmeX), y);
                }
                else
                {
                    Color renk = plan.Kenar2_45Derece ? Kesim45Renk : KesimDuzRenk;
                    using (var pen = new Pen(renk, kalinlik))
                        g.DrawLine(pen, ToScreenX(ofsetX), y, ToScreenX(ofsetX + tas.En), y);
                }
            }

            // SAĞ KENAR (dikey: yOn → yArka)
            if (plan.Sag_Kesilecek)
            {
                int x = ToScreenX(ofsetX + tas.En);
                if (plan.Sag_BolmeNoktasi > 0 && plan.Sag_BolmeNoktasi < tas.Boy)
                {
                    double bolmeY = yOn + plan.Sag_BolmeNoktasi;
                    Color ilkRenk = plan.Sag_IlkBolumAcili ? Kesim45Renk : KesimDuzRenk;
                    Color ikinciRenk = plan.Sag_IlkBolumAcili ? KesimDuzRenk : Kesim45Renk;
                    bool ilkIptal = plan.Sag_IlkBolumAcili ? plan.Sag_AciliIptal : plan.Sag_DuzIptal;
                    bool ikinciIptal = plan.Sag_IlkBolumAcili ? plan.Sag_DuzIptal : plan.Sag_AciliIptal;

                    if (!ilkIptal)
                    {
                        using (var pen1 = new Pen(ilkRenk, kalinlik))
                            g.DrawLine(pen1, x, ToScreenY(yOn), x, ToScreenY(bolmeY));
                    }
                    else
                    {
                        using (var pen1 = new Pen(Color.FromArgb(90, 90, 95), kalinlik) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                            g.DrawLine(pen1, x, ToScreenY(yOn), x, ToScreenY(bolmeY));
                    }

                    if (!ikinciIptal)
                    {
                        using (var pen2 = new Pen(ikinciRenk, kalinlik))
                            g.DrawLine(pen2, x, ToScreenY(bolmeY), x, ToScreenY(yArka));
                    }
                    else
                    {
                        using (var pen2 = new Pen(Color.FromArgb(90, 90, 95), kalinlik) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                            g.DrawLine(pen2, x, ToScreenY(bolmeY), x, ToScreenY(yArka));
                    }
                    BolmeIsaretiCiz(g, x, ToScreenY(bolmeY));
                }
                else
                {
                    Color renk = plan.Kenar3_45Derece ? Kesim45Renk : KesimDuzRenk;
                    using (var pen = new Pen(renk, kalinlik))
                        g.DrawLine(pen, x, ToScreenY(yArka), x, ToScreenY(yOn));
                }
            }

            // ARKA KENAR (yatay: xSag → xSol)
            if (plan.Arka_Kesilecek)
            {
                int y = ToScreenY(yArka);
                if (plan.Arka_BolmeNoktasi > 0 && plan.Arka_BolmeNoktasi < tas.En)
                {
                    double bolmeX = ofsetX + tas.En - plan.Arka_BolmeNoktasi;
                    Color ilkRenk = plan.Arka_IlkBolumAcili ? Kesim45Renk : KesimDuzRenk;
                    Color ikinciRenk = plan.Arka_IlkBolumAcili ? KesimDuzRenk : Kesim45Renk;
                    bool ilkIptal = plan.Arka_IlkBolumAcili ? plan.Arka_AciliIptal : plan.Arka_DuzIptal;
                    bool ikinciIptal = plan.Arka_IlkBolumAcili ? plan.Arka_DuzIptal : plan.Arka_AciliIptal;

                    if (!ilkIptal)
                    {
                        using (var pen1 = new Pen(ilkRenk, kalinlik))
                            g.DrawLine(pen1, ToScreenX(ofsetX + tas.En), y, ToScreenX(bolmeX), y);
                    }
                    else
                    {
                        using (var pen1 = new Pen(Color.FromArgb(90, 90, 95), kalinlik) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                            g.DrawLine(pen1, ToScreenX(ofsetX + tas.En), y, ToScreenX(bolmeX), y);
                    }

                    if (!ikinciIptal)
                    {
                        using (var pen2 = new Pen(ikinciRenk, kalinlik))
                            g.DrawLine(pen2, ToScreenX(bolmeX), y, ToScreenX(ofsetX), y);
                    }
                    else
                    {
                        using (var pen2 = new Pen(Color.FromArgb(90, 90, 95), kalinlik) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                            g.DrawLine(pen2, ToScreenX(bolmeX), y, ToScreenX(ofsetX), y);
                    }
                    BolmeIsaretiCiz(g, ToScreenX(bolmeX), y);
                }
                else
                {
                    Color renk = plan.Kenar4_45Derece ? Kesim45Renk : KesimDuzRenk;
                    using (var pen = new Pen(renk, kalinlik))
                        g.DrawLine(pen, ToScreenX(ofsetX), y, ToScreenX(ofsetX + tas.En), y);
                }
            }
        }

        /// <summary>Bölme noktasını sarı elmas (◆) işaretiyle gösterir.</summary>
        private void BolmeIsaretiCiz(Graphics g, int cx, int cy)
        {
            int s = 6;
            Point[] diamond = { new Point(cx, cy - s), new Point(cx + s, cy), new Point(cx, cy + s), new Point(cx - s, cy) };
            using (var fill = new SolidBrush(Color.FromArgb(255, 215, 0)))
            using (var border = new Pen(Color.FromArgb(200, 170, 0), 1.5f))
            {
                g.FillPolygon(fill, diamond);
                g.DrawPolygon(border, diamond);
            }
        }

         private void EvyelerCiz(Graphics g, TasBilgisi tas, double ofsetX, double ofsetY)
        {
            if (tas.Evyeler == null) return;

            foreach (var evye in tas.Evyeler)
            {
                double evyeX = ofsetX + evye.BaslangicX + tas.TesterePayi;
                double evyeY = _solAlt
                    ? (ofsetY + evye.BaslangicY + tas.TesterePayi)
                    : (ofsetY - evye.BaslangicY - tas.TesterePayi);

                // Batarya Tapası → dairesel çizim
                if (evye.Tip == EvyeTipi.BataryaTapasi)
                {
                    int cap = (int)(evye.En * _olcek);
                    int cx = ToScreenX(evyeX) + cap / 2;
                    int cy = ToScreenY(evyeY) + cap / 2;

                    using (var fill = new SolidBrush(Color.FromArgb(50, 0, 200, 255)))
                    using (var border = new Pen(Color.FromArgb(0, 200, 255), 2))
                    {
                        g.FillEllipse(fill, cx - cap / 2, cy - cap / 2, cap, cap);
                        g.DrawEllipse(border, cx - cap / 2, cy - cap / 2, cap, cap);
                    }

                    // Çapraz çizgi (merkez göstergesi)
                    using (var pen = new Pen(Color.FromArgb(120, 0, 200, 255), 1))
                    {
                        g.DrawLine(pen, cx - 4, cy, cx + 4, cy);
                        g.DrawLine(pen, cx, cy - 4, cx, cy + 4);
                    }

                    using (var font = new Font("Segoe UI", 7F, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.FromArgb(0, 200, 255)))
                    {
                        string text = $"BT ⌀{evye.En:0}";
                        SizeF ts = g.MeasureString(text, font);
                        g.DrawString(text, font, brush, cx - ts.Width / 2, cy - ts.Height / 2);
                    }
                    continue;
                }

                // Dairesel Evye → turuncu daire
                if (evye.Tip == EvyeTipi.DaireselEvye)
                {
                    int cap = (int)(evye.En * _olcek);
                    int cx = ToScreenX(evyeX) + cap / 2;
                    int cy = ToScreenY(evyeY) + cap / 2;

                    using (var fill = new SolidBrush(Color.FromArgb(50, 255, 165, 0)))
                    using (var border = new Pen(Color.FromArgb(255, 165, 0), 2.5f))
                    {
                        g.FillEllipse(fill, cx - cap / 2, cy - cap / 2, cap, cap);
                        g.DrawEllipse(border, cx - cap / 2, cy - cap / 2, cap, cap);
                    }

                    if (evye.CokertmeGenisligi > 0 && evye.CokertmeDerinligi > 0)
                    {
                        int cw = (int)(evye.CokertmeGenisligi * _olcek);
                        int cokCap = cap + 2 * cw;
                        using (var pen = new Pen(CokertmeRenk, 1) { DashStyle = DashStyle.Dash })
                        {
                            g.DrawEllipse(pen, cx - cokCap / 2, cy - cokCap / 2, cokCap, cokCap);
                        }
                    }

                    // Merkez göstergesi
                    using (var pen = new Pen(Color.FromArgb(180, 255, 165, 0), 1.5f))
                    {
                        g.DrawLine(pen, cx - 6, cy, cx + 6, cy);
                        g.DrawLine(pen, cx, cy - 6, cx, cy + 6);
                    }

                    using (var font = new Font("Segoe UI", 7F, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.FromArgb(255, 165, 0)))
                    {
                        string yontem = evye.DaireKesimYontemi == DaireselKesimYontemi.Freze ? "F" : "T";
                        string text = $"{yontem} ⌀{evye.En:0}";
                        SizeF ts = g.MeasureString(text, font);
                        g.DrawString(text, font, brush, cx - ts.Width / 2, cy - ts.Height / 2);
                    }
                    continue;
                }

                int sx = ToScreenX(evyeX);
                int sy = ToScreenY(evyeY);
                int sw = (int)(evye.En * _olcek);
                int sh = (int)(evye.Boy * _olcek);

                using (var fill = new SolidBrush(EvyeDolguRenk))
                using (var border = new Pen(EvyeRenk, 2))
                {
                    if (evye.Tip == EvyeTipi.Radiuslu && evye.KoseRadiusu > 0)
                    {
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

                using (var font = new Font("Segoe UI", 7.5F))
                using (var brush = new SolidBrush(EvyeRenk))
                {
                    string tip = evye.Tip == EvyeTipi.Radiuslu ? "R" : evye.Tip == EvyeTipi.Kose45 ? "45°" : "D";
                    string text = $"{tip} {evye.En:0}x{evye.Boy:0}";
                    SizeF ts = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, sx + sw / 2 - ts.Width / 2, sy + sh / 2 - ts.Height / 2);
                }

                if (evye.CokertmeGenisligi > 0 && evye.CokertmeDerinligi > 0)
                {
                    int cw = (int)(evye.CokertmeGenisligi * _olcek);
                    using (var pen = new Pen(CokertmeRenk, 1) { DashStyle = DashStyle.Dash })
                    {
                        if (evye.Tip == EvyeTipi.Radiuslu && evye.KoseRadiusu > 0)
                        {
                            int cr = (int)(evye.KoseRadiusu * _olcek);
                            using (var path = RoundedRect(sx - cw, sy - cw, sw + 2 * cw, sh + 2 * cw, cr))
                            {
                                g.DrawPath(pen, path);
                            }
                        }
                        else
                        {
                            g.DrawRectangle(pen, sx - cw, sy - cw, sw + 2 * cw, sh + 2 * cw);
                        }
                    }
                }
            }
        }

        private GraphicsPath RoundedRect(int x, int y, int w, int h, int r)
        {
            int d = r * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Önceki yerleştirilmiş plakaları yarı-saydam çizer.
        /// Testere payı çizgileri ve evye dış hatları dahil.
        /// </summary>
        public void OncekiPlakalarCiz(Graphics g, List<TezgahKesimGrubu> oncekiGruplar)
        {
            if (oncekiGruplar == null || oncekiGruplar.Count == 0) return;

            // Her plaka için farklı renk
            Color[] renkler = new Color[]
            {
                Color.FromArgb(100, 100, 149, 237), // Cornflower blue
                Color.FromArgb(100, 144, 238, 144), // Light green
                Color.FromArgb(100, 255, 182, 193), // Light pink
                Color.FromArgb(100, 255, 218, 185), // Peach
                Color.FromArgb(100, 173, 216, 230), // Light blue
                Color.FromArgb(100, 221, 160, 221), // Plum
            };

            for (int gi = 0; gi < oncekiGruplar.Count; gi++)
            {
                var grup = oncekiGruplar[gi];
                var tas = grup.Tas;
                var plan = grup.Plan;
                Color plakaRenk = renkler[gi % renkler.Length];
                double oX = tas.OfsetX;
                double oY = tas.OfsetY;

                var saved = g.Transform.Clone();
                if (tas.DondurmeAcisi != 0)
                {
                    float pX = (float)((tas.DondurmeMerkeziX + oX) * _olcek) + _marjX;
                    float pY = (float)(-(tas.DondurmeMerkeziY + oY) * _olcek) + _marjY;
                    g.TranslateTransform(pX, pY);
                    g.RotateTransform(-(float)tas.DondurmeAcisi);
                    g.TranslateTransform(-pX, -pY);
                }

                int px = ToScreenX(oX);
                int py = _solAlt ? ToScreenY(oY + tas.Boy) : ToScreenY(oY);
                int pw = (int)(tas.En * _olcek);
                int ph = (int)(tas.Boy * _olcek);

                using (var fill = new SolidBrush(plakaRenk))
                using (var border = new Pen(Color.FromArgb(180, plakaRenk.R, plakaRenk.G, plakaRenk.B), 2))
                {
                    g.FillRectangle(fill, px, py, pw, ph);
                    g.DrawRectangle(border, px, py, pw, ph);
                }

                if (tas.CitaGenisligi > 0)
                {
                    CitalarCiz(g, tas, plan, oX, oY, plakaRenk);
                }

                double tp = tas.TesterePayi;
                using (var testPen = new Pen(Color.FromArgb(150, 255, 100, 100), 1) { DashStyle = DashStyle.Dot })
                {
                    if (plan.Sol_Kesilecek)
                    {
                        int xL = ToScreenX(oX - tp / 2);
                        int xR = ToScreenX(oX + tp / 2);
                        g.DrawLine(testPen, xL, py, xL, py + ph);
                        g.DrawLine(testPen, xR, py, xR, py + ph);
                    }
                    if (plan.Sag_Kesilecek)
                    {
                        int xL = ToScreenX(oX + tas.En - tp / 2);
                        int xR = ToScreenX(oX + tas.En + tp / 2);
                        g.DrawLine(testPen, xL, py, xL, py + ph);
                        g.DrawLine(testPen, xR, py, xR, py + ph);
                    }
                    if (plan.Arka_Kesilecek)
                    {
                        double arkaY = _solAlt ? (oY + tas.Boy) : oY;
                        int yT = ToScreenY(arkaY + tp / 2);
                        int yB = ToScreenY(arkaY - tp / 2);
                        g.DrawLine(testPen, px, yT, px + pw, yT);
                        g.DrawLine(testPen, px, yB, px + pw, yB);
                    }
                    if (plan.On_Kesilecek)
                    {
                        double onY = _solAlt ? oY : (oY - tas.Boy);
                        int yT = ToScreenY(onY + tp / 2);
                        int yB = ToScreenY(onY - tp / 2);
                        g.DrawLine(testPen, px, yT, px + pw, yT);
                        g.DrawLine(testPen, px, yB, px + pw, yB);
                    }
                }

                if (tas.Evyeler != null)
                {
                    foreach (var evye in tas.Evyeler)
                    {
                        double evyeX = oX + evye.BaslangicX + tp;
                        double evyeY = _solAlt
                            ? (oY + evye.BaslangicY + tp)
                            : (oY - evye.BaslangicY - tp);
                        int ex = ToScreenX(evyeX);
                        int ey = ToScreenY(evyeY);
                        int ew = (int)(evye.En * _olcek);
                        int eh = (int)(evye.Boy * _olcek);

                        using (var evyePen = new Pen(Color.FromArgb(150, 255, 165, 0), 1.5f) { DashStyle = DashStyle.Dash })
                        {
                            g.DrawRectangle(evyePen, ex, ey, ew, eh);
                        }
                    }
                }

                using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
                {
                    string etiket = $"{grup.Ad} ({tas.En:0}x{tas.Boy:0})";
                    SizeF ts = g.MeasureString(etiket, font);
                    g.DrawString(etiket, font, brush, px + pw / 2 - ts.Width / 2, py + ph / 2 - ts.Height / 2);
                }

                g.Transform = saved;
                saved.Dispose();
            }
        }

        public void LejantCiz(Graphics g, int panelW, int panelH)
        {
            int x = 10, y = panelH - 115;
            using (var font = new Font("Segoe UI", 8F))
            {
                DrawLegendItem(g, x, y, Kesim45Renk, "45° Açılı Kesim", font); y += 18;
                DrawLegendItem(g, x, y, KesimDuzRenk, "Düz Kesim", font); y += 18;
                DrawLegendItem(g, x, y, CitaRenk, "Çıta", font); y += 18;
                DrawLegendItem(g, x, y, EvyeRenk, "Evye", font); y += 18;
                DrawLegendItem(g, x, y, SifirNoktaRenk, "Sıfır Noktası", font); y += 18;
                DrawLegendItem(g, x, y, MerkezRenk, "Dönme Merkezi", font);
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

        /// <summary>
        /// Tabla alanı üzerine kareli (checkered) desen çizer.
        /// Fotoğraf çekilmediğinde varsayılan görünüm olarak kullanılır.
        /// </summary>
        public void KareliDesenCiz(Graphics g)
        {
            int x = ToScreenX(0);
            int y = _solAlt ? ToScreenY(_tablaBoy) : ToScreenY(0);
            int w = (int)(_tablaEn * _olcek);
            int h = (int)(_tablaBoy * _olcek);

            if (w <= 0 || h <= 0) return;

            int karePixel = 20; // Kare boyutu piksel olarak
            Color renk1 = Color.FromArgb(40, 200, 200, 200); // Açık gri, yarı-saydam
            Color renk2 = Color.FromArgb(40, 100, 100, 100); // Koyu gri, yarı-saydam

            // Clip bölgesi ayarla (tabla dışına taşmasın)
            var oncekiClip = g.Clip;
            g.SetClip(new Rectangle(x, y, w, h));

            using (var brush1 = new SolidBrush(renk1))
            using (var brush2 = new SolidBrush(renk2))
            {
                for (int row = 0; row * karePixel < h; row++)
                {
                    for (int col = 0; col * karePixel < w; col++)
                    {
                        var brush = ((row + col) % 2 == 0) ? brush1 : brush2;
                        g.FillRectangle(brush,
                            x + col * karePixel,
                            y + row * karePixel,
                            karePixel, karePixel);
                    }
                }
            }

            g.Clip = oncekiClip;
        }

        /// <summary>
        /// Çekilen fotoğrafı tabla alanı üzerine yarı-saydam olarak çizer.
        /// Taş/plaka şeffaf olarak üstte kalır, yerleştirme yapılabilir.
        /// </summary>
        public void FotoCiz(Graphics g, Image foto)
        {
            if (foto == null) return;

            int x = ToScreenX(0);
            int y = _solAlt ? ToScreenY(_tablaBoy) : ToScreenY(0);
            int w = (int)(_tablaEn * _olcek);
            int h = (int)(_tablaBoy * _olcek);

            if (w <= 0 || h <= 0) return;

            // Yarı-saydam çizim için ColorMatrix
            var cm = new System.Drawing.Imaging.ColorMatrix();
            cm.Matrix33 = 0.95f; // %95 opaklık — taş belirgin görünsün
            using (var ia = new System.Drawing.Imaging.ImageAttributes())
            {
                ia.SetColorMatrix(cm);
                g.DrawImage(foto,
                    new Rectangle(x, y, w, h),
                    0, 0, foto.Width, foto.Height,
                    GraphicsUnit.Pixel, ia);
            }
        }
    }
}
