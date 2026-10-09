# Çökertme Köşe Radiusu ve Boş Paso Güncellemesi

### 1. [KesimMotoru.cs](file:///c:/Users/clabe/source/repos/4%20TARAFI%2045%20ADA%20EVYEL%C4%B0%20KES%C4%B0M/DORT45KESIM/KesimMotoru.cs#L1961)

- Takım yolu köşe radiusundan ofset artışı kaldırıldı, sabit köşe radiusu atandı.
- `currentOffset = 0` olan iç delik boş hava kesimi kaldırıldı; doğrudan talaş adımından (`stepOverXY`) başlatıldı:

```diff
- double currentOffset = 0;
- bool isLastPass = false;
+ double currentOffset = Math.Min(stepOverXY, offsetWidth);
+ bool isLastPass = (currentOffset >= offsetWidth);
  bool isFirstXYPass = true;
```

```diff
- double effectiveCornerR = (cornerR + currentOffset) - toolRad;
+ double effectiveCornerR = cornerR - toolRad;
  if (effectiveCornerR < 0.1) effectiveCornerR = 0.1;
```

### 2. [SekilCizici.cs](file:///c:/Users/clabe/source/repos/4%20TARAFI%2045%20ADA%20EVYEL%C4%B0%20KES%C4%B0M/DORT45KESIM/SekilCizici.cs#L675)

Radiuslu evyelerde çökertme önizlemesinin dikdörtgen yerine evye köşe radiusuyla çizilmesi sağlandı:

```diff
- g.DrawRectangle(pen, sx - cw, sy - cw, sw + 2 * cw, sh + 2 * cw);
+ if (evye.Tip == EvyeTipi.Radiuslu && evye.KoseRadiusu > 0)
+ {
+     int cr = (int)(evye.KoseRadiusu * _olcek);
+     using (var path = RoundedRect(sx - cw, sy - cw, sw + 2 * cw, sh + 2 * cw, cr))
+     {
+         g.DrawPath(pen, path);
+     }
+ }
+ else
+ {
+     g.DrawRectangle(pen, sx - cw, sy - cw, sw + 2 * cw, sh + 2 * cw);
+ }
```
