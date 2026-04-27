using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace EVYELI4TARAFADA
{
    /// <summary>
    /// 4 nokta taş seçimi: kamera görüntüsü üzerinde taşın 4 köşesini seçer,
    /// seçilen polygon dışını siyah yaparak maskeleme uygular.
    /// Pure C# — ek paket gerekmez (System.Drawing).
    /// </summary>
    public class StoneSelector
    {
        public enum SelectionState { Idle, Selecting, Complete }

        public SelectionState State { get; private set; } = SelectionState.Idle;
        public int SelectedCount => _points.Count;

        private List<PointF> _points = new List<PointF>();
        public IReadOnlyList<PointF> SelectedPoints => _points.AsReadOnly();

        private int _imageWidth;
        private int _imageHeight;

        /// <summary>Seçimi başlatır.</summary>
        public void BeginSelection(int imageWidth, int imageHeight)
        {
            _points.Clear();
            _imageWidth = imageWidth;
            _imageHeight = imageHeight;
            State = SelectionState.Selecting;
        }

        /// <summary>Bir köşe noktası ekler. 4 nokta tamamlandığında State = Complete olur.</summary>
        public bool AddPoint(PointF clickPoint)
        {
            if (State != SelectionState.Selecting) return false;
            _points.Add(clickPoint);
            if (_points.Count >= 4)
            {
                State = SelectionState.Complete;
            }
            return true;
        }

        /// <summary>Seçimi sıfırlar.</summary>
        public void Reset()
        {
            _points.Clear();
            State = SelectionState.Idle;
        }

        /// <summary>
        /// Seçilen 4 noktadan bounding box ile kırpar ve polygon dışını siyah yapar.
        /// Kullanıcının girdiği tasEn/tasBoy değerlerini fiziksel boyut olarak döndürür.
        /// Taş kırık/açılı olsa bile polygon dışı siyah kalır.
        /// </summary>
        /// <param name="fullFrame">Orijinal kamera fotoğrafı</param>
        /// <param name="tasEn">Kullanıcının girdiği taş eni (mm)</param>
        /// <param name="tasBoy">Kullanıcının girdiği taş boyu (mm)</param>
        /// <param name="outPhysW">Çıktı: kırpılmış alanın fiziksel genişliği (mm)</param>
        /// <param name="outPhysH">Çıktı: kırpılmış alanın fiziksel yüksekliği (mm)</param>
        /// <returns>Maskelenmiş bitmap (polygon dışı siyah)</returns>
        public Bitmap GetCroppedStoneImage(Bitmap fullFrame, float tasEn, float tasBoy, out float outPhysW, out float outPhysH)
        {
            outPhysW = tasEn;
            outPhysH = tasBoy;

            if (State != SelectionState.Complete || _points.Count < 4) return null;

            PointF pSolUst = _points[0], pSagUst = _points[1], pSagAlt = _points[2], pSolAlt = _points[3];

            // Seçilen alanın piksel genişlik/yüksekliği (ortalama)
            float pxWidth = (Distance(pSolUst, pSagUst) + Distance(pSolAlt, pSagAlt)) / 2f;
            float pxHeight = (Distance(pSolUst, pSolAlt) + Distance(pSagUst, pSagAlt)) / 2f;

            // Bounding box hesapla
            int minX = (int)Math.Floor(Math.Min(Math.Min(pSolUst.X, pSagUst.X), Math.Min(pSagAlt.X, pSolAlt.X)));
            int minY = (int)Math.Floor(Math.Min(Math.Min(pSolUst.Y, pSagUst.Y), Math.Min(pSagAlt.Y, pSolAlt.Y)));
            int maxX = (int)Math.Ceiling(Math.Max(Math.Max(pSolUst.X, pSagUst.X), Math.Max(pSagAlt.X, pSolAlt.X)));
            int maxY = (int)Math.Ceiling(Math.Max(Math.Max(pSolUst.Y, pSagUst.Y), Math.Max(pSagAlt.Y, pSolAlt.Y)));

            // Taşmaları önle
            int cropX = Math.Max(0, minX);
            int cropY = Math.Max(0, minY);
            int cropW = Math.Min(maxX, fullFrame.Width) - cropX;
            int cropH = Math.Min(maxY, fullFrame.Height) - cropY;

            if (cropW <= 0 || cropH <= 0 || pxWidth <= 0 || pxHeight <= 0) return null;

            // Fiziksel boyutları bounding box oranına göre hesapla
            outPhysW = tasEn * (cropW / pxWidth);
            outPhysH = tasBoy * (cropH / pxHeight);

            // Polygon noktalarını bounding box'a göre offset'le
            PointF[] polyPoints = new PointF[]
            {
                new PointF(pSolUst.X - cropX, pSolUst.Y - cropY),
                new PointF(pSagUst.X - cropX, pSagUst.Y - cropY),
                new PointF(pSagAlt.X - cropX, pSagAlt.Y - cropY),
                new PointF(pSolAlt.X - cropX, pSolAlt.Y - cropY)
            };

            // 1. Siyah arka planlı hedef bitmap oluştur
            Bitmap result = new Bitmap(cropW, cropH, System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            using (Graphics g = Graphics.FromImage(result))
            {
                // Arka planı siyah yap
                g.Clear(Color.Black);

                // 2. Clip bölgesi olarak polygon'u ayarla
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(polyPoints);

                    g.SetClip(path);

                    // 3. Clip bölgesi içine orijinal resmi çiz (kırpılmış bölge)
                    g.DrawImage(fullFrame,
                        new Rectangle(0, 0, cropW, cropH),          // hedef
                        new Rectangle(cropX, cropY, cropW, cropH),  // kaynak
                        GraphicsUnit.Pixel);

                    g.ResetClip();
                }
            }

            return result;
        }

        /// <summary>
        /// Sarı renkle taş köşeleri ve alanı çizer (seçim sırasında overlay).
        /// scaleX/scaleY: orijinal görüntü koordinatlarından PictureBox koordinatlarına dönüşüm oranı.
        /// </summary>
        public void DrawOverlay(Graphics g, float scaleX, float scaleY)
        {
            if (_points.Count == 0) return;

            using (Pen penLine = new Pen(Color.Yellow, 3f))
            using (SolidBrush brushPoint = new SolidBrush(Color.Yellow))
            using (SolidBrush brushText = new SolidBrush(Color.White))
            using (SolidBrush brushShadow = new SolidBrush(Color.FromArgb(120, Color.Black)))
            using (Font font = new Font("Segoe UI", 11f, FontStyle.Bold))
            {
                string[] labels = { "1:Sol-Üst", "2:Sağ-Üst", "3:Sağ-Alt", "4:Sol-Alt" };

                for (int i = 0; i < _points.Count; i++)
                {
                    float x = _points[i].X * scaleX;
                    float y = _points[i].Y * scaleY;

                    // Nokta dairesi
                    g.FillEllipse(brushPoint, x - 8, y - 8, 16, 16);
                    g.DrawEllipse(Pens.Black, x - 8, y - 8, 16, 16);

                    // Etiket
                    g.DrawString(labels[i], font, brushShadow, x + 11, y - 7);
                    g.DrawString(labels[i], font, brushText, x + 10, y - 8);

                    // Önceki noktaya çizgi
                    if (i > 0)
                    {
                        float px = _points[i - 1].X * scaleX;
                        float py = _points[i - 1].Y * scaleY;
                        g.DrawLine(penLine, px, py, x, y);
                    }
                }

                // 4 nokta tamamlandıysa alanı kapat ve yarı-saydam dolgu çiz
                if (_points.Count == 4)
                {
                    float x0 = _points[0].X * scaleX, y0 = _points[0].Y * scaleY;
                    float x3 = _points[3].X * scaleX, y3 = _points[3].Y * scaleY;
                    g.DrawLine(penLine, x3, y3, x0, y0);

                    PointF[] polygon = new PointF[]
                    {
                        new PointF(_points[0].X * scaleX, _points[0].Y * scaleY),
                        new PointF(_points[1].X * scaleX, _points[1].Y * scaleY),
                        new PointF(_points[2].X * scaleX, _points[2].Y * scaleY),
                        new PointF(_points[3].X * scaleX, _points[3].Y * scaleY)
                    };
                    using (SolidBrush brushFill = new SolidBrush(Color.FromArgb(40, Color.Yellow)))
                    {
                        g.FillPolygon(brushFill, polygon);
                    }
                }
            }
        }

        private static float Distance(PointF a, PointF b)
        {
            float dx = a.X - b.X, dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
