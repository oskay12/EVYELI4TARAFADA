using System.Collections.Generic;

namespace EVYELI4TARAFADA
{
    public enum Diller { Turkce, English, Shqip, Makedonski }

    /// <summary>
    /// Statik çok dilli çeviri motoru.
    /// Kullanım: Dil.Al("anahtar") → seçili dildeki metin
    /// </summary>
    public static class Dil
    {
        public static Diller AktifDil { get; set; } = Diller.Turkce;

        /// <summary>
        /// Anahtara göre aktif dildeki çeviriyi döndürür.
        /// Bulunamazsa anahtarı olduğu gibi döndürür.
        /// </summary>
        public static string Al(string anahtar)
        {
            string dilKodu = DilKodu(AktifDil);
            if (Sozluk.TryGetValue(anahtar, out var ceviriler))
            {
                if (ceviriler.TryGetValue(dilKodu, out var sonuc))
                    return sonuc;
                // Fallback: Türkçe
                if (ceviriler.TryGetValue("tr", out var trSonuc))
                    return trSonuc;
            }
            return anahtar; // Bulunamazsa anahtarı döndür
        }

        /// <summary>
        /// Format parametreleriyle çeviri (string.Format desteği)
        /// </summary>
        public static string Al(string anahtar, params object[] args)
        {
            string sab = Al(anahtar);
            try { return string.Format(sab, args); }
            catch { return sab; }
        }

        private static string DilKodu(Diller dil)
        {
            switch (dil)
            {
                case Diller.English: return "en";
                case Diller.Shqip: return "sq";
                case Diller.Makedonski: return "mk";
                default: return "tr";
            }
        }

        public static string DilKoduStr()
        {
            return DilKodu(AktifDil);
        }

        public static Diller DilKodundanEnum(string kod)
        {
            switch (kod?.ToLower())
            {
                case "en": return Diller.English;
                case "sq": return Diller.Shqip;
                case "mk": return Diller.Makedonski;
                default: return Diller.Turkce;
            }
        }

        // ═══════════════════════════════════════════════════════
        // SÖZLÜK — Tüm çeviriler
        // ═══════════════════════════════════════════════════════
        private static readonly Dictionary<string, Dictionary<string, string>> Sozluk = new Dictionary<string, Dictionary<string, string>>
        {
            // ═══════════════════════════════════════
            // 1. BAŞLANGIÇ FORMU
            // ═══════════════════════════════════════
            ["app_title"] = new Dictionary<string, string> {
                ["tr"] = "⚡ GELİŞİM OTOMASYON",
                ["en"] = "⚡ GELISIM AUTOMATION",
                ["sq"] = "⚡ GELISIM AUTOMATIZIM",
                ["mk"] = "⚡ ГЕЛИШИМ АВТОМАТИЗАЦИЈА"
            },
            ["cnc_marble_system"] = new Dictionary<string, string> {
                ["tr"] = "CNC MERMER KESİM SİSTEMİ",
                ["en"] = "CNC MARBLE CUTTING SYSTEM",
                ["sq"] = "SISTEMI CNC PËR PRERJEN E MERMERIT",
                ["mk"] = "CNC СИСТЕМ ЗА СЕЧЕЊЕ МЕРМЕР"
            },
            ["select_mode"] = new Dictionary<string, string> {
                ["tr"] = "Çalışma modunu seçerek başlayın",
                ["en"] = "Select operating mode to begin",
                ["sq"] = "Zgjidhni mënyrën e punës për të filluar",
                ["mk"] = "Изберете режим на работа за почеток"
            },
            ["single_cut"] = new Dictionary<string, string> {
                ["tr"] = "TEKLİ KESİM",
                ["en"] = "SINGLE CUT",
                ["sq"] = "PRERJE E VETME",
                ["mk"] = "ЕДИНЕЧНО СЕЧЕЊЕ"
            },
            ["single_desc"] = new Dictionary<string, string> {
                ["tr"] = "Tek bir tezgah için boyut, kenar\ntipi ve evye parametreleri girerek\nG-Code oluşturun.",
                ["en"] = "Enter dimensions, edge types\nand sink parameters for a single\ncountertop to generate G-Code.",
                ["sq"] = "Vendosni dimensionet, llojet e skajeve\ndhe parametrat e lavamanit për një\ntavolinë pune për të gjeneruar G-Code.",
                ["mk"] = "Внесете димензии, типови на рабови\nи параметри за мијалник за еден\nработен плот за генерирање G-Code."
            },
            ["multi_cut"] = new Dictionary<string, string> {
                ["tr"] = "ÇOKLU KESİM",
                ["en"] = "MULTI CUT",
                ["sq"] = "PRERJE E SHUMËFISHTË",
                ["mk"] = "ПОВЕЌЕКРАТНО СЕЧЕЊЕ"
            },
            ["multi_desc"] = new Dictionary<string, string> {
                ["tr"] = "Birden fazla tezgah tanımlayın,\ntablaya yerleştirin ve tek seferde\nG-Code oluşturun.",
                ["en"] = "Define multiple countertops,\nplace on the table and generate\nG-Code at once.",
                ["sq"] = "Përcaktoni disa tavolina pune,\nvendosini në tavolinë dhe gjeneroni\nG-Code njëherësh.",
                ["mk"] = "Дефинирајте повеќе работни плотови,\nпоставете на масата и генерирајте\nG-Code одеднаш."
            },
            ["start"] = new Dictionary<string, string> {
                ["tr"] = "→ Başla", ["en"] = "→ Start", ["sq"] = "→ Fillo", ["mk"] = "→ Почни"
            },
            ["history"] = new Dictionary<string, string> {
                ["tr"] = "📁 Geçmiş", ["en"] = "📁 History", ["sq"] = "📁 Historiku", ["mk"] = "📁 Историја"
            },
            ["settings"] = new Dictionary<string, string> {
                ["tr"] = "⚙ Ayarlar", ["en"] = "⚙ Settings", ["sq"] = "⚙ Cilësimet", ["mk"] = "⚙ Поставки"
            },
            ["exit"] = new Dictionary<string, string> {
                ["tr"] = "Çıkış", ["en"] = "Exit", ["sq"] = "Dil", ["mk"] = "Излез"
            },
            ["version_info"] = new Dictionary<string, string> {
                ["tr"] = "v2.0 — 4 Taraflı 45° Ada Evyeli Kesim",
                ["en"] = "v2.0 — 4-Side 45° Island Sink Cut",
                ["sq"] = "v2.0 — Prerje 45° me Lavamanë Ishull 4-Anësh",
                ["mk"] = "v2.0 — 4-Страно 45° Островско Сечење со Мијалник"
            },
            ["password"] = new Dictionary<string, string> {
                ["tr"] = "Şifre:", ["en"] = "Password:", ["sq"] = "Fjalëkalimi:", ["mk"] = "Лозинка:"
            },
            ["login"] = new Dictionary<string, string> {
                ["tr"] = "GİRİŞ", ["en"] = "LOGIN", ["sq"] = "HYRJE", ["mk"] = "ВЛЕЗ"
            },
            ["wrong_password"] = new Dictionary<string, string> {
                ["tr"] = "Hatalı Şifre!", ["en"] = "Wrong Password!", ["sq"] = "Fjalëkalim i gabuar!", ["mk"] = "Погрешна лозинка!"
            },

            // ═══════════════════════════════════════
            // 2. ANA FORM (Form1)
            // ═══════════════════════════════════════
            ["angled_cut"] = new Dictionary<string, string> {
                ["tr"] = "Açılı Kesim", ["en"] = "Angled Cut", ["sq"] = "Prerje në Kënd", ["mk"] = "Аголно Сечење"
            },
            ["straight_cut"] = new Dictionary<string, string> {
                ["tr"] = "Düz Kesim", ["en"] = "Straight Cut", ["sq"] = "Prerje e Drejtë", ["mk"] = "Право Сечење"
            },
            ["strip"] = new Dictionary<string, string> {
                ["tr"] = "ÇITA", ["en"] = "STRIP", ["sq"] = "SHIRIT", ["mk"] = "ЛАЈСНА"
            },
            ["z_distance"] = new Dictionary<string, string> {
                ["tr"] = "📍 Z MESAFESİ", ["en"] = "📍 Z DISTANCE", ["sq"] = "📍 DISTANCA Z", ["mk"] = "📍 Z РАСТОЈАНИЕ"
            },
            ["stone_thickness"] = new Dictionary<string, string> {
                ["tr"] = "📐 Taş Kalınlığı", ["en"] = "📐 Stone Thickness", ["sq"] = "📐 Trashësia e Gurit", ["mk"] = "📐 Дебелина на Камен"
            },
            ["saw_margin"] = new Dictionary<string, string> {
                ["tr"] = "🔪 Testere Payı", ["en"] = "🔪 Saw Margin", ["sq"] = "🔪 Hapësira e Sharrës", ["mk"] = "🔪 Маргина на Пила"
            },
            ["info_saw_margin"] = new Dictionary<string, string> {
                ["tr"] = "ℹ️ Boş bırakılırsa 3.5mm kabul edilir",
                ["en"] = "ℹ️ If empty, 3.5mm is assumed",
                ["sq"] = "ℹ️ Nëse lihet bosh, merret 3.5mm",
                ["mk"] = "ℹ️ Ако е празно, се зема 3.5мм"
            },
            ["strip_label"] = new Dictionary<string, string> {
                ["tr"] = "📏 Çıta (MM)", ["en"] = "📏 Strip (MM)", ["sq"] = "📏 Shirit (MM)", ["mk"] = "📏 Лајсна (ММ)"
            },
            ["info_strip"] = new Dictionary<string, string> {
                ["tr"] = "ℹ️ 0 bırakılırsa damar takibi olmaz",
                ["en"] = "ℹ️ If 0, no vein tracking",
                ["sq"] = "ℹ️ Nëse 0, nuk ka ndjekje vene",
                ["mk"] = "ℹ️ Ако е 0, нема следење на вена"
            },
            ["password_lock"] = new Dictionary<string, string> {
                ["tr"] = "🔒 ŞİFRE", ["en"] = "🔒 PASSWORD", ["sq"] = "🔒 FJALËKALIMI", ["mk"] = "🔒 ЛОЗИНКА"
            },
            ["spindle_speed"] = new Dictionary<string, string> {
                ["tr"] = "SPINDLE SPEED", ["en"] = "SPINDLE SPEED", ["sq"] = "SHPEJTËSIA BOSHTIT", ["mk"] = "БРЗИНА НА ВРЕТЕНО"
            },
            ["feedrate"] = new Dictionary<string, string> {
                ["tr"] = "FEEDRATE", ["en"] = "FEEDRATE", ["sq"] = "SHPEJTËSIA USHQYESE", ["mk"] = "БРЗИНА НА ХРАНА"
            },
            ["plunge_rate"] = new Dictionary<string, string> {
                ["tr"] = "PLUNGE RANTE", ["en"] = "PLUNGE RATE", ["sq"] = "SHPEJTËSIA E ZHYTJES", ["mk"] = "БРЗИНА НА ПРОДОР"
            },
            ["part_height"] = new Dictionary<string, string> {
                ["tr"] = "PART HEIGHT", ["en"] = "PART HEIGHT", ["sq"] = "LARTËSIA E PJESËS", ["mk"] = "ВИСИНА НА ДЕЛОТ"
            },
            ["z_safety_distance"] = new Dictionary<string, string> {
                ["tr"] = "Z GÜVENLİK MESAFESİ", ["en"] = "Z SAFETY DISTANCE", ["sq"] = "DISTANCA E SIGURISË Z", ["mk"] = "Z БЕЗБЕДНОСНО РАСТОЈАНИЕ"
            },
            ["saw_thickness"] = new Dictionary<string, string> {
                ["tr"] = "SAW THICKNESS", ["en"] = "SAW THICKNESS", ["sq"] = "TRASHËSIA E SHARRËS", ["mk"] = "ДЕБЕЛИНА НА ПИЛА"
            },
            ["z_offset"] = new Dictionary<string, string> {
                ["tr"] = "Z OFFSET", ["en"] = "Z OFFSET", ["sq"] = "OFFSET Z", ["mk"] = "Z ОФСЕТ"
            },
            ["xy_offset"] = new Dictionary<string, string> {
                ["tr"] = "X Y OFFSET", ["en"] = "X Y OFFSET", ["sq"] = "OFFSET X Y", ["mk"] = "X Y ОФСЕТ"
            },
            ["sink_button"] = new Dictionary<string, string> {
                ["tr"] = "EVYE (SINK)", ["en"] = "SINK", ["sq"] = "LAVAMAN", ["mk"] = "МИЈАЛНИК"
            },
            ["sink_cut_btn"] = new Dictionary<string, string> {
                ["tr"] = "💧 EVYE\r\nKESİM", ["en"] = "💧 SINK\r\nCUT", ["sq"] = "💧 PRERJE\r\nLAVAMANI", ["mk"] = "💧 СЕЧЕЊЕ\r\nМИЈАЛНИК"
            },
            ["front_edge_angled"] = new Dictionary<string, string> {
                ["tr"] = "ÖN KENAR AÇILI", ["en"] = "FRONT EDGE ANGLED", ["sq"] = "SKAJI PËRPARMË NË KËND", ["mk"] = "ПРЕДЕН РАБ АГОЛЕН"
            },
            ["back_edge_angled"] = new Dictionary<string, string> {
                ["tr"] = "ARKA KENAR AÇILI", ["en"] = "BACK EDGE ANGLED", ["sq"] = "SKAJI PASMË NË KËND", ["mk"] = "ЗАДЕН РАБ АГОЛЕН"
            },
            ["export_btn"] = new Dictionary<string, string> {
                ["tr"] = "EXPORT", ["en"] = "EXPORT", ["sq"] = "EKSPORTO", ["mk"] = "ИЗВЕЗИ"
            },
            ["rectangle"] = new Dictionary<string, string> {
                ["tr"] = "DİKDÖRTGEN", ["en"] = "RECTANGLE", ["sq"] = "DREJTKËNDËSH", ["mk"] = "ПРАВОАГОЛНИК"
            },
            ["circle"] = new Dictionary<string, string> {
                ["tr"] = "DAİRE", ["en"] = "CIRCLE", ["sq"] = "RRETH", ["mk"] = "КРУГ"
            },
            ["cnc_title_format"] = new Dictionary<string, string> {
                ["tr"] = "CNC Mermer ({0}) - Testere: {1}mm",
                ["en"] = "CNC Marble ({0}) - Saw: {1}mm",
                ["sq"] = "CNC Mermer ({0}) - Sharrë: {1}mm",
                ["mk"] = "CNC Мермер ({0}) - Пила: {1}мм"
            },
            ["milling_active"] = new Dictionary<string, string> {
                ["tr"] = "FREZE AKTİF", ["en"] = "MILLING ACTIVE", ["sq"] = "FREZIMI AKTIV", ["mk"] = "ГЛОДАЊЕ АКТИВНО"
            },
            ["saw_only"] = new Dictionary<string, string> {
                ["tr"] = "SADECE TESTERE", ["en"] = "SAW ONLY", ["sq"] = "VETËM SHARRË", ["mk"] = "САМО ПИЛА"
            },

            // ═══════════════════════════════════════
            // 3. MESAJ KUTULARI
            // ═══════════════════════════════════════
            ["placement_cancelled"] = new Dictionary<string, string> {
                ["tr"] = "Yerleştirme iptal edildi.", ["en"] = "Placement cancelled.",
                ["sq"] = "Vendosja u anulua.", ["mk"] = "Поставувањето е откажано."
            },
            ["production_cancelled"] = new Dictionary<string, string> {
                ["tr"] = "Üretim iptal edildi. Kesim Sırası seçilmedi.",
                ["en"] = "Production cancelled. Cutting order not selected.",
                ["sq"] = "Prodhimi u anulua. Radhitja e prerjes nuk u zgjodh.",
                ["mk"] = "Производството е откажано. Не е избран редослед на сечење."
            },
            ["error_prefix"] = new Dictionary<string, string> {
                ["tr"] = "Hata: ", ["en"] = "Error: ", ["sq"] = "Gabim: ", ["mk"] = "Грешка: "
            },
            ["warning"] = new Dictionary<string, string> {
                ["tr"] = "Uyarı", ["en"] = "Warning", ["sq"] = "Paralajmërim", ["mk"] = "Предупредување"
            },
            ["info"] = new Dictionary<string, string> {
                ["tr"] = "Bilgi", ["en"] = "Info", ["sq"] = "Informacion", ["mk"] = "Информација"
            },
            ["milling_off"] = new Dictionary<string, string> {
                ["tr"] = "Freze Modu KAPATILDI.", ["en"] = "Milling Mode DISABLED.",
                ["sq"] = "Modaliteti i Frezimit U ÇAKTIVIZUA.", ["mk"] = "Режимот за Глодање е ИСКЛУЧЕН."
            },
            ["milling_on"] = new Dictionary<string, string> {
                ["tr"] = "Freze Modu AÇILDI.", ["en"] = "Milling Mode ENABLED.",
                ["sq"] = "Modaliteti i Frezimit U AKTIVIZUA.", ["mk"] = "Режимот за Глодање е ВКЛУЧЕН."
            },
            ["system_setting"] = new Dictionary<string, string> {
                ["tr"] = "Sistem Ayarı", ["en"] = "System Setting", ["sq"] = "Cilësimi i Sistemit", ["mk"] = "Системско Поставување"
            },
            ["enter_stone_dims"] = new Dictionary<string, string> {
                ["tr"] = "Evye eklemeden önce taş boyutlarını (En / Boy) doğru giriniz.",
                ["en"] = "Enter stone dimensions (Width/Length) correctly before adding sink.",
                ["sq"] = "Vendosni saktë dimensionet e gurit (Gjerësi/Gjatësi) para se të shtoni lavamanin.",
                ["mk"] = "Внесете ги димензиите на каменот (Ширина/Должина) правилно пред додавање мијалник."
            },
            ["milling_warning"] = new Dictionary<string, string> {
                ["tr"] = "DİKKAT: Freze Modu KAPALI!\nRadiuslu evyeler köşe dönüşü yapılmadan (DİKDÖRTGEN) açılacaktır.",
                ["en"] = "WARNING: Milling Mode OFF!\nRadiused sinks will be cut as RECTANGLE without corner radius.",
                ["sq"] = "KUJDES: Modaliteti i Frezimit JOAKTIV!\nLavamanët me rreze do të priten si DREJTKËNDËSH pa rreze këndi.",
                ["mk"] = "ВНИМАНИЕ: Режимот за Глодање е ИСКЛУЧЕН!\nМијалниците со радиус ќе се сечат како ПРАВОАГОЛНИК без радиус."
            },
            ["sinks_defined"] = new Dictionary<string, string> {
                ["tr"] = "{0} adet evye tanımlandı.", ["en"] = "{0} sink(s) defined.",
                ["sq"] = "{0} lavaman(ë) u përcaktuan.", ["mk"] = "{0} мијалник(ци) дефинирани."
            },
            ["cut_loaded"] = new Dictionary<string, string> {
                ["tr"] = "✅ Kesim {0} başarıyla yüklendi.\nBoyut: {1}x{2} mm",
                ["en"] = "✅ Cut {0} loaded successfully.\nSize: {1}x{2} mm",
                ["sq"] = "✅ Prerja {0} u ngarkua me sukses.\nMadhësia: {1}x{2} mm",
                ["mk"] = "✅ Сечењето {0} е успешно вчитано.\nГолемина: {1}x{2} мм"
            },
            ["history_loaded"] = new Dictionary<string, string> {
                ["tr"] = "Geçmiş Yüklendi", ["en"] = "History Loaded",
                ["sq"] = "Historiku u Ngarkua", ["mk"] = "Историјата е Вчитана"
            },
            ["sinks_count"] = new Dictionary<string, string> {
                ["tr"] = "ve {0} adet evye", ["en"] = "and {0} sink(s)",
                ["sq"] = "dhe {0} lavaman(ë)", ["mk"] = "и {0} мијалник(ци)"
            },
            ["no_sinks"] = new Dictionary<string, string> {
                ["tr"] = "(Evye yok)", ["en"] = "(No sinks)", ["sq"] = "(Pa lavaman)", ["mk"] = "(Нема мијалник)"
            },
            ["valid_number"] = new Dictionary<string, string> {
                ["tr"] = "{0} alanına geçerli bir sayı giriniz.",
                ["en"] = "Enter a valid number in {0} field.",
                ["sq"] = "Vendosni një numër të vlefshëm në fushën {0}.",
                ["mk"] = "Внесете валиден број во полето {0}."
            },

            // ═══════════════════════════════════════
            // 4. AYARLAR FORMU
            // ═══════════════════════════════════════
            ["settings_title"] = new Dictionary<string, string> {
                ["tr"] = "Makine Ayarları", ["en"] = "Machine Settings",
                ["sq"] = "Cilësimet e Makinës", ["mk"] = "Поставки на Машина"
            },
            ["tab_general"] = new Dictionary<string, string> {
                ["tr"] = "Genel Ayarlar", ["en"] = "General Settings",
                ["sq"] = "Cilësimet e Përgjithshme", ["mk"] = "Општи Поставки"
            },
            ["tab_calibration"] = new Dictionary<string, string> {
                ["tr"] = "Kalibrasyon", ["en"] = "Calibration", ["sq"] = "Kalibrim", ["mk"] = "Калибрација"
            },
            ["tab_head_system"] = new Dictionary<string, string> {
                ["tr"] = "Kafa Sistemi", ["en"] = "Head System",
                ["sq"] = "Sistemi i Kokës", ["mk"] = "Систем на Глава"
            },
            ["tab_milling"] = new Dictionary<string, string> {
                ["tr"] = "Freze", ["en"] = "Milling", ["sq"] = "Frezim", ["mk"] = "Глодање"
            },
            ["tab_tolerances"] = new Dictionary<string, string> {
                ["tr"] = "Toleranslar", ["en"] = "Tolerances", ["sq"] = "Tolerancat", ["mk"] = "Толеранции"
            },
            ["card_kinematic"] = new Dictionary<string, string> {
                ["tr"] = "Kinematik Parametreler", ["en"] = "Kinematic Parameters",
                ["sq"] = "Parametrat Kinematikë", ["mk"] = "Кинематички Параметри"
            },
            ["pivot_distance"] = new Dictionary<string, string> {
                ["tr"] = "Pivot Mesafesi", ["en"] = "Pivot Distance",
                ["sq"] = "Distanca e Pivotit", ["mk"] = "Растојание на Пивот"
            },
            ["tilt_angle"] = new Dictionary<string, string> {
                ["tr"] = "Yatma Açısı", ["en"] = "Tilt Angle",
                ["sq"] = "Këndi i Pjerrjes", ["mk"] = "Агол на Наклон"
            },
            ["z_safety_45"] = new Dictionary<string, string> {
                ["tr"] = "Z Güvenlik (45°)", ["en"] = "Z Safety (45°)",
                ["sq"] = "Siguria Z (45°)", ["mk"] = "Z Безбедност (45°)"
            },
            ["z_safety_straight"] = new Dictionary<string, string> {
                ["tr"] = "Z Güvenlik (Düz)", ["en"] = "Z Safety (Straight)",
                ["sq"] = "Siguria Z (E drejtë)", ["mk"] = "Z Безбедност (Право)"
            },
            ["calib_stone_thickness"] = new Dictionary<string, string> {
                ["tr"] = "Kalib. Taş Kalınlığı", ["en"] = "Calib. Stone Thickness",
                ["sq"] = "Trashësia Kalib. e Gurit", ["mk"] = "Калибр. Дебелина на Камен"
            },
            ["card_speeds"] = new Dictionary<string, string> {
                ["tr"] = "İşleme Hızları", ["en"] = "Processing Speeds",
                ["sq"] = "Shpejtësitë e Procesimit", ["mk"] = "Брзини на Обработка"
            },
            ["spindle_rpm"] = new Dictionary<string, string> {
                ["tr"] = "Devir Hızı", ["en"] = "Spindle Speed",
                ["sq"] = "Shpejtësia e Boshtit", ["mk"] = "Брзина на Вретено"
            },
            ["feed_speed"] = new Dictionary<string, string> {
                ["tr"] = "İlerleme Hızı", ["en"] = "Feed Rate",
                ["sq"] = "Shpejtësia Ushqyese", ["mk"] = "Брзина на Храна"
            },
            ["plunge_speed"] = new Dictionary<string, string> {
                ["tr"] = "Dalma Hızı", ["en"] = "Plunge Rate",
                ["sq"] = "Shpejtësia e Zhytjes", ["mk"] = "Брзина на Продор"
            },
            ["card_position"] = new Dictionary<string, string> {
                ["tr"] = "Pozisyon Ayarları", ["en"] = "Position Settings",
                ["sq"] = "Cilësimet e Pozicionit", ["mk"] = "Поставки за Позиција"
            },
            ["clamp_tolerance"] = new Dictionary<string, string> {
                ["tr"] = "Bukmec Ara Tolerans", ["en"] = "Clamp Tolerance",
                ["sq"] = "Toleranca e Kapëses", ["mk"] = "Толеранција на Стега"
            },
            ["board_plunge"] = new Dictionary<string, string> {
                ["tr"] = "Tahtaya Dalma", ["en"] = "Board Plunge",
                ["sq"] = "Zhytja në Tabelë", ["mk"] = "Продор во Табла"
            },
            ["angled_approach"] = new Dictionary<string, string> {
                ["tr"] = "Açılı Yaklaşma", ["en"] = "Angled Approach",
                ["sq"] = "Afrimi në Kënd", ["mk"] = "Аголно Приближување"
            },
            ["entry_distance"] = new Dictionary<string, string> {
                ["tr"] = "Giriş Mesafesi", ["en"] = "Entry Distance",
                ["sq"] = "Distanca e Hyrjes", ["mk"] = "Растојание на Влез"
            },
            ["exit_distance"] = new Dictionary<string, string> {
                ["tr"] = "Çıkış Mesafesi", ["en"] = "Exit Distance",
                ["sq"] = "Distanca e Daljes", ["mk"] = "Растојание на Излез"
            },
            ["manual_z_title"] = new Dictionary<string, string> {
                ["tr"] = "Manuel Yatık Z Ayarı", ["en"] = "Manual Tilted Z Setting",
                ["sq"] = "Cilësimi Manual Z i Pjerrët", ["mk"] = "Мануелно Наклонето Z Поставување"
            },
            ["manual_z_warning"] = new Dictionary<string, string> {
                ["tr"] = "⚠ DİKKAT: Bu değer girilirse otomatik Z hesaplaması devre dışı kalır!",
                ["en"] = "⚠ WARNING: If set, automatic Z calculation will be disabled!",
                ["sq"] = "⚠ KUJDES: Nëse vendoset, llogaritja automatike Z do të çaktivizohet!",
                ["mk"] = "⚠ ВНИМАНИЕ: Ако се постави, автоматската Z пресметка ќе биде исклучена!"
            },
            ["manual_45_z"] = new Dictionary<string, string> {
                ["tr"] = "Manuel 45° Z", ["en"] = "Manual 45° Z",
                ["sq"] = "Z Manual 45°", ["mk"] = "Мануелно 45° Z"
            },
            ["theoretical_z"] = new Dictionary<string, string> {
                ["tr"] = "Teorik İniş (Z): ---", ["en"] = "Theoretical Descent (Z): ---",
                ["sq"] = "Zbritja Teorike (Z): ---", ["mk"] = "Теоретски Спуст (Z): ---"
            },
            ["estimated_z"] = new Dictionary<string, string> {
                ["tr"] = "Tahmini Z: {0} mm", ["en"] = "Est. Z: {0} mm",
                ["sq"] = "Z e Vlerësuar: {0} mm", ["mk"] = "Проценето Z: {0} мм"
            },
            ["z_dik_required"] = new Dictionary<string, string> {
                ["tr"] = "Hesaplama için Z-Dik giriniz...",
                ["en"] = "Enter Z-Vertical for calculation...",
                ["sq"] = "Vendosni Z-Vertikal për llogaritje...",
                ["mk"] = "Внесете Z-Вертикално за пресметка..."
            },
            ["pivot_calculator"] = new Dictionary<string, string> {
                ["tr"] = "Pivot Hesaplayıcı - SADECE İLK KURULUMDA",
                ["en"] = "Pivot Calculator - FIRST SETUP ONLY",
                ["sq"] = "Llogaritësi i Pivotit - VETËM INSTALIMI I PARË",
                ["mk"] = "Пивот Калкулатор - САМО ПРИ ПРВО ИНСТАЛИРАЊЕ"
            },
            ["pivot_warning"] = new Dictionary<string, string> {
                ["tr"] = "⚠ BU İŞLEM SADECE MAKİNE İLK KURULURKEN VEYA MOTOR SÖKÜLDÜĞÜNDE YAPILIR!\nTestere değişiminde bu hesaplamayı YAPMAYIN!",
                ["en"] = "⚠ THIS OPERATION IS ONLY FOR FIRST MACHINE SETUP OR WHEN MOTOR IS REMOVED!\nDo NOT perform this when changing saw blade!",
                ["sq"] = "⚠ KY VEPRIM BËHET VETËM GJATË INSTALIMIT TË PARË TË MAKINËS OSE KUR HIQET MOTORI!\nMos e bëni kur ndërroni diskun e sharrës!",
                ["mk"] = "⚠ ОВАА ОПЕРАЦИЈА Е САМО ПРИ ПРВО ИНСТАЛИРАЊЕ НА МАШИНАТА ИЛИ КОГА СЕ ВАДИ МОТОРОТ!\nНЕ правете го ова при замена на пила!"
            },
            ["saw_diameter"] = new Dictionary<string, string> {
                ["tr"] = "Testere Çapı", ["en"] = "Saw Diameter",
                ["sq"] = "Diametri i Sharrës", ["mk"] = "Дијаметар на Пила"
            },
            ["z_vertical"] = new Dictionary<string, string> {
                ["tr"] = "Dik Z Koordinatı", ["en"] = "Vertical Z Coordinate",
                ["sq"] = "Koordinata Z Vertikale", ["mk"] = "Вертикална Z Координата"
            },
            ["z_tilted"] = new Dictionary<string, string> {
                ["tr"] = "Yatık Z Koordinatı", ["en"] = "Tilted Z Coordinate",
                ["sq"] = "Koordinata Z e Pjerrët", ["mk"] = "Наклонета Z Координата"
            },
            ["calc_pivot"] = new Dictionary<string, string> {
                ["tr"] = "PIVOT HESAPLA", ["en"] = "CALCULATE PIVOT",
                ["sq"] = "LLOGARIT PIVOTIN", ["mk"] = "ПРЕСМЕТАЈ ПИВОТ"
            },
            ["sink_offset_calc"] = new Dictionary<string, string> {
                ["tr"] = "Evye İç Ofset Hesaplayıcı", ["en"] = "Sink Inner Offset Calculator",
                ["sq"] = "Llogaritësi i Offsetit të Brendshëm", ["mk"] = "Калкулатор за Внатрешен Офсет на Мијалник"
            },
            ["saved_offset"] = new Dictionary<string, string> {
                ["tr"] = "Kayıtlı İç Ofset", ["en"] = "Saved Inner Offset",
                ["sq"] = "Offseti i Ruajtur", ["mk"] = "Зачуван Внатрешен Офсет"
            },
            ["test_thickness"] = new Dictionary<string, string> {
                ["tr"] = "Test Taş Kalınlığı", ["en"] = "Test Stone Thickness",
                ["sq"] = "Trashësia e Gurit Test", ["mk"] = "Тест Дебелина на Камен"
            },
            ["calc_offset"] = new Dictionary<string, string> {
                ["tr"] = "İÇ OFSET HESAPLA", ["en"] = "CALCULATE INNER OFFSET",
                ["sq"] = "LLOGARIT OFFSETIN", ["mk"] = "ПРЕСМЕТАЈ ВНАТРЕШЕН ОФСЕТ"
            },
            ["axis_type"] = new Dictionary<string, string> {
                ["tr"] = "Açı Ekseni Tipi", ["en"] = "Angle Axis Type",
                ["sq"] = "Lloji i Boshtit të Këndit", ["mk"] = "Тип на Оска за Агол"
            },
            ["servo_motor"] = new Dictionary<string, string> {
                ["tr"] = "  Servo Motorlu Açı Ekseni (A) Kullan",
                ["en"] = "  Use Servo Motor Angle Axis (A)",
                ["sq"] = "  Përdor Boshtin e Këndit me Servomotor (A)",
                ["mk"] = "  Користи Серво Мотор Оска за Агол (A)"
            },
            ["pneumatic_settings"] = new Dictionary<string, string> {
                ["tr"] = "Pnömatik Sistem Ayarları", ["en"] = "Pneumatic System Settings",
                ["sq"] = "Cilësimet e Sistemit Pneumatik", ["mk"] = "Поставки за Пневматски Систем"
            },
            ["wait_time"] = new Dictionary<string, string> {
                ["tr"] = "Bekleme Süresi", ["en"] = "Wait Time",
                ["sq"] = "Koha e Pritjes", ["mk"] = "Време на Чекање"
            },
            ["m_code_definitions"] = new Dictionary<string, string> {
                ["tr"] = "M Kod Tanımlamaları", ["en"] = "M Code Definitions",
                ["sq"] = "Përkufizimet e Kodit M", ["mk"] = "Дефиниции на М Код"
            },
            ["tilt_45_trigger"] = new Dictionary<string, string> {
                ["tr"] = "45°'ye Yatır - Tetik", ["en"] = "Tilt to 45° - Trigger",
                ["sq"] = "Përkulje në 45° - Shkrepje", ["mk"] = "Наклони на 45° - Старт"
            },
            ["tilt_45_action"] = new Dictionary<string, string> {
                ["tr"] = "45°'ye Yatır İşlem", ["en"] = "Tilt to 45° - Action",
                ["sq"] = "Përkulje në 45° - Veprim", ["mk"] = "Наклони на 45° - Дејство"
            },
            ["raise_0_trigger"] = new Dictionary<string, string> {
                ["tr"] = "0°'a Kaldır - Tetik", ["en"] = "Raise to 0° - Trigger",
                ["sq"] = "Ngrije në 0° - Shkrepje", ["mk"] = "Крени на 0° - Старт"
            },
            ["raise_0_action"] = new Dictionary<string, string> {
                ["tr"] = "0°'a Kaldır - İşlem", ["en"] = "Raise to 0° - Action",
                ["sq"] = "Ngrije në 0° - Veprim", ["mk"] = "Крени на 0° - Дејство"
            },
            ["milling_params"] = new Dictionary<string, string> {
                ["tr"] = "Freze Parametreleri", ["en"] = "Milling Parameters",
                ["sq"] = "Parametrat e Frezimit", ["mk"] = "Параметри за Глодање"
            },
            ["x_offset_label"] = new Dictionary<string, string> {
                ["tr"] = "X Ofseti", ["en"] = "X Offset", ["sq"] = "Offseti X", ["mk"] = "X Офсет"
            },
            ["y_offset_label"] = new Dictionary<string, string> {
                ["tr"] = "Y Ofseti", ["en"] = "Y Offset", ["sq"] = "Offseti Y", ["mk"] = "Y Офсет"
            },
            ["z_offset_label"] = new Dictionary<string, string> {
                ["tr"] = "Z Ofseti", ["en"] = "Z Offset", ["sq"] = "Offseti Z", ["mk"] = "Z Офсет"
            },
            ["bit_diameter"] = new Dictionary<string, string> {
                ["tr"] = "Uç Çapı", ["en"] = "Bit Diameter",
                ["sq"] = "Diametri i Majës", ["mk"] = "Дијаметар на Врв"
            },
            ["corner_extension"] = new Dictionary<string, string> {
                ["tr"] = "Köşe Uzatma Mesafesi", ["en"] = "Corner Extension Distance",
                ["sq"] = "Distanca e Zgjatjes së Këndit", ["mk"] = "Растојание на Продолжување на Агол"
            },
            ["milling_feed"] = new Dictionary<string, string> {
                ["tr"] = "Freze İlerleme Hızı", ["en"] = "Milling Feed Rate",
                ["sq"] = "Shpejtësia Ushqyese e Frezimit", ["mk"] = "Брзина на Храна за Глодање"
            },
            ["milling_plunge"] = new Dictionary<string, string> {
                ["tr"] = "Freze Dalma Hızı", ["en"] = "Milling Plunge Rate",
                ["sq"] = "Shpejtësia e Zhytjes së Frezimit", ["mk"] = "Брзина на Продор за Глодање"
            },
            ["milling_rpm"] = new Dictionary<string, string> {
                ["tr"] = "Freze Devri", ["en"] = "Milling RPM",
                ["sq"] = "RPM e Frezimit", ["mk"] = "Вртежи за Глодање"
            },
            ["active_m_code"] = new Dictionary<string, string> {
                ["tr"] = "Aktif M Kodu", ["en"] = "Active M Code",
                ["sq"] = "Kodi M Aktiv", ["mk"] = "Активен М Код"
            },
            ["passive_m_code"] = new Dictionary<string, string> {
                ["tr"] = "Pasif M Kodu", ["en"] = "Passive M Code",
                ["sq"] = "Kodi M Pasiv", ["mk"] = "Пасивен М Код"
            },
            ["front_tolerances"] = new Dictionary<string, string> {
                ["tr"] = "ÖN (0°) Toleranslar", ["en"] = "FRONT (0°) Tolerances",
                ["sq"] = "PËRPARA (0°) Tolerancat", ["mk"] = "НАПРЕД (0°) Толеранции"
            },
            ["back_tolerances"] = new Dictionary<string, string> {
                ["tr"] = "ARKA (180°) Toleranslar", ["en"] = "BACK (180°) Tolerances",
                ["sq"] = "MBRAPA (180°) Tolerancat", ["mk"] = "НАЗАД (180°) Толеранции"
            },
            ["right_tolerances"] = new Dictionary<string, string> {
                ["tr"] = "SAĞ (90°) Toleranslar", ["en"] = "RIGHT (90°) Tolerances",
                ["sq"] = "DJATHTAS (90°) Tolerancat", ["mk"] = "ДЕСНО (90°) Толеранции"
            },
            ["left_tolerances"] = new Dictionary<string, string> {
                ["tr"] = "SOL (-90°) Toleranslar", ["en"] = "LEFT (-90°) Tolerances",
                ["sq"] = "MAJTAS (-90°) Tolerancat", ["mk"] = "ЛЕВО (-90°) Толеранции"
            },
            ["z_difference"] = new Dictionary<string, string> {
                ["tr"] = "Z Farkı", ["en"] = "Z Difference", ["sq"] = "Ndryshimi Z", ["mk"] = "Z Разлика"
            },
            ["offset_difference"] = new Dictionary<string, string> {
                ["tr"] = "Kaçıklık Farkı", ["en"] = "Offset Difference",
                ["sq"] = "Ndryshimi i Devijimit", ["mk"] = "Разлика на Девијација"
            },
            ["import_btn"] = new Dictionary<string, string> {
                ["tr"] = "📤 İçe Aktar", ["en"] = "📤 Import", ["sq"] = "📤 Importo", ["mk"] = "📤 Увези"
            },
            ["export_settings"] = new Dictionary<string, string> {
                ["tr"] = "📥 Dışa Aktar", ["en"] = "📥 Export", ["sq"] = "📥 Eksporto", ["mk"] = "📥 Извези"
            },
            ["save_close"] = new Dictionary<string, string> {
                ["tr"] = "✅ KAYDET VE KAPAT", ["en"] = "✅ SAVE AND CLOSE",
                ["sq"] = "✅ RUAJ DHE MBYLL", ["mk"] = "✅ ЗАЧУВАЈ И ЗАТВОРИ"
            },
            ["settings_saved"] = new Dictionary<string, string> {
                ["tr"] = "Ayarlar ve Parametreler başarıyla kaydedildi.",
                ["en"] = "Settings and parameters saved successfully.",
                ["sq"] = "Cilësimet dhe parametrat u ruajtën me sukses.",
                ["mk"] = "Поставките и параметрите се успешно зачувани."
            },
            ["manual_z_reminder"] = new Dictionary<string, string> {
                ["tr"] = "DİKKAT: Manuel Yatık Z ({0} mm) tanımlı!\nMakine Z hesaplamasını yok sayacak ve bu değere inecek.",
                ["en"] = "WARNING: Manual Tilted Z ({0} mm) defined!\nMachine will override Z calculation and go to this value.",
                ["sq"] = "KUJDES: Z Manual i Pjerrët ({0} mm) i përcaktuar!\nMakina do të anashkalojë llogaritjen Z dhe do të shkojë në këtë vlerë.",
                ["mk"] = "ВНИМАНИЕ: Мануелно Наклонето Z ({0} мм) дефинирано!\nМашината ќе ја игнорира Z пресметката и ќе оди на оваа вредност."
            },
            ["critical_reminder"] = new Dictionary<string, string> {
                ["tr"] = "Kritik Hatırlatma", ["en"] = "Critical Reminder",
                ["sq"] = "Kujtesë Kritike", ["mk"] = "Критичко Потсетување"
            },
            ["export_title"] = new Dictionary<string, string> {
                ["tr"] = "Makine Ayarlarını Dışa Aktar", ["en"] = "Export Machine Settings",
                ["sq"] = "Eksporto Cilësimet e Makinës", ["mk"] = "Извези Поставки на Машина"
            },
            ["import_title"] = new Dictionary<string, string> {
                ["tr"] = "Makine Ayarlarını İçe Aktar", ["en"] = "Import Machine Settings",
                ["sq"] = "Importo Cilësimet e Makinës", ["mk"] = "Увези Поставки на Машина"
            },
            ["export_success"] = new Dictionary<string, string> {
                ["tr"] = "Ayarlar başarıyla dışa aktarıldı.", ["en"] = "Settings exported successfully.",
                ["sq"] = "Cilësimet u eksportuan me sukses.", ["mk"] = "Поставките се успешно извезени."
            },
            ["import_success"] = new Dictionary<string, string> {
                ["tr"] = "Ayarlar başarıyla yüklendi ve forma yansıtıldı.\nKalıcı olması için KAYDET butonuna basmayı unutmayın.",
                ["en"] = "Settings loaded and applied to form.\nDon't forget to press SAVE for permanent changes.",
                ["sq"] = "Cilësimet u ngarkuan dhe u aplikuan në formë.\nMos harroni të shtypni RUAJ për ndryshime të përhershme.",
                ["mk"] = "Поставките се вчитани и применети на формата.\nНе заборавајте да притиснете ЗАЧУВАЈ за трајни промени."
            },
            ["pivot_confirm"] = new Dictionary<string, string> {
                ["tr"] = "DİKKAT! Pivot Mesafesi Hesaplama Modu.\n\nBu işlem SADECE makine ilk kurulurken veya motor sökülüp takıldığında yapılmalıdır.\nSadece testere değiştirdiyseniz bu işlemi YAPMAYIN!\n\nYine de Pivotu yeniden hesaplamak istiyor musunuz?",
                ["en"] = "WARNING! Pivot Distance Calculation Mode.\n\nThis should ONLY be done during first machine setup or when the motor is removed.\nDo NOT do this if you only changed the saw blade!\n\nDo you still want to recalculate the Pivot?",
                ["sq"] = "KUJDES! Modaliteti i Llogaritjes së Pivotit.\n\nKjo duhet bërë VETËM gjatë instalimit të parë ose kur hiqet motori.\nMOS e bëni nëse vetëm keni ndërruar diskun!\n\nA dëshironi ende të rillogaritni Pivotin?",
                ["mk"] = "ВНИМАНИЕ! Режим за Пресметка на Пивот.\n\nОва треба да се прави САМО при прво инсталирање или кога се вади моторот.\nНЕ правете го ова ако само ја сменивте пилата!\n\nДали сè уште сакате да го пресметате Пивотот?"
            },
            ["calculated_pivot"] = new Dictionary<string, string> {
                ["tr"] = "Hesaplanan Pivot: {0} mm", ["en"] = "Calculated Pivot: {0} mm",
                ["sq"] = "Pivoti i Llogaritur: {0} mm", ["mk"] = "Пресметан Пивот: {0} мм"
            },
            ["success"] = new Dictionary<string, string> {
                ["tr"] = "Başarılı", ["en"] = "Success", ["sq"] = "Sukses", ["mk"] = "Успешно"
            },
            ["enter_thickness"] = new Dictionary<string, string> {
                ["tr"] = "Taş kalınlığı giriniz.", ["en"] = "Enter stone thickness.",
                ["sq"] = "Vendosni trashësinë e gurit.", ["mk"] = "Внесете дебелина на камен."
            },
            ["enter_diameter"] = new Dictionary<string, string> {
                ["tr"] = "Çap giriniz.", ["en"] = "Enter diameter.",
                ["sq"] = "Vendosni diametrin.", ["mk"] = "Внесете дијаметар."
            },
            ["enter_z_dik"] = new Dictionary<string, string> {
                ["tr"] = "Dik Z giriniz.", ["en"] = "Enter Vertical Z.",
                ["sq"] = "Vendosni Z Vertikal.", ["mk"] = "Внесете Вертикално Z."
            },
            ["enter_z_yatik"] = new Dictionary<string, string> {
                ["tr"] = "Yatık Z giriniz.", ["en"] = "Enter Tilted Z.",
                ["sq"] = "Vendosni Z të Pjerrët.", ["mk"] = "Внесете Наклонето Z."
            },
            ["enter_z_dik_val"] = new Dictionary<string, string> {
                ["tr"] = "Dik Z koordinatını giriniz.", ["en"] = "Enter Vertical Z coordinate.",
                ["sq"] = "Vendosni koordinatën Z Vertikale.", ["mk"] = "Внесете Вертикална Z координата."
            },
            ["x_vertical"] = new Dictionary<string, string> {
                ["tr"] = "Dik X Koordinatı", ["en"] = "Vertical X Coordinate",
                ["sq"] = "Koordinata X Vertikale", ["mk"] = "Вертикална X Координата"
            },
            ["x_tilted"] = new Dictionary<string, string> {
                ["tr"] = "Yatık X Koordinatı", ["en"] = "Tilted X Coordinate",
                ["sq"] = "Koordinata X e Pjerrët", ["mk"] = "Наклонета X Координата"
            },
            ["horizontal_motor_offset"] = new Dictionary<string, string> {
                ["tr"] = "Yatay Motor Ofseti (d_x)", ["en"] = "Horizontal Motor Offset (d_x)",
                ["sq"] = "Offseti Horizontal i Motorit (d_x)", ["mk"] = "Хоризонтален Офсет на Мотор (d_x)"
            },
            ["calc_pivot_full"] = new Dictionary<string, string> {
                ["tr"] = "✅ Tam Kalibrasyon Tamamlandı!\n\nPivot Mesafesi: {0:F2} mm\nYatay Motor Ofseti (d_x): {1:F2} mm\n\nBu değerler otomatik olarak kaydedildi.",
                ["en"] = "✅ Full Calibration Complete!\n\nPivot Distance: {0:F2} mm\nHorizontal Motor Offset (d_x): {1:F2} mm\n\nValues saved automatically.",
                ["sq"] = "✅ Kalibrim i Plotë u Kompletua!\n\nDistanca e Pivotit: {0:F2} mm\nOffseti Horizontal i Motorit (d_x): {1:F2} mm\n\nVlerat u ruajtën automatikisht.",
                ["mk"] = "✅ Целосна Калибрација Завршена!\n\nРастојание на Пивот: {0:F2} мм\nХоризонтален Офсет на Мотор (d_x): {1:F2} мм\n\nВредностите се зачувани автоматски."
            },
            ["x_calib_hint"] = new Dictionary<string, string> {
                ["tr"] = "💡 X ölçümleri girilmedi. Daha hassas sonuç için X Dik ve X Yatık değerlerini de giriniz.\nX girilmeden yatay motor ofseti (d_x) hesaplanamaz.",
                ["en"] = "💡 X measurements not entered. For more accurate results, also enter X Vertical and X Tilted values.\nHorizontal motor offset (d_x) cannot be calculated without X.",
                ["sq"] = "💡 Matjet X nuk u vendosën. Për rezultate më të sakta, vendosni edhe X Vertikale dhe X të Pjerrët.\nOffseti Horizontal (d_x) nuk llogaritet pa X.",
                ["mk"] = "💡 X мерења не се внесени. За попрецизни резултати, внесете и X Вертикална и X Наклонета.\nХоризонталниот офсет (d_x) не може да се пресмета без X."
            },
            ["x_calib_info"] = new Dictionary<string, string> {
                ["tr"] = "ℹ️ X ölçümleri isteğe bağlıdır. Girilirse Yatay Motor Ofseti (d_x) otomatik hesaplanır ve XY tolerans ihtiyacı ortadan kalkar.",
                ["en"] = "ℹ️ X measurements are optional. If entered, Horizontal Motor Offset (d_x) will be calculated automatically, eliminating the need for XY tolerances.",
                ["sq"] = "ℹ️ Matjet X janë opsionale. Nëse vendosen, Offseti Horizontal i Motorit (d_x) llogaritet automatikisht.",
                ["mk"] = "ℹ️ X мерења се опционални. Ако се внесат, Хоризонталниот Офсет на Моторот (d_x) ќе се пресмета автоматски."
            },
            ["calc_pivot_btn"] = new Dictionary<string, string> {
                ["tr"] = "PIVOT HESAPLA", ["en"] = "CALCULATE PIVOT",
                ["sq"] = "LLOGARIT PIVOTIN", ["mk"] = "ПРЕСМЕТАЈ ПИВОТ"
            },
            ["kinematic_params"] = new Dictionary<string, string> {
                ["tr"] = "Kinematik Parametreler", ["en"] = "Kinematic Parameters",
                ["sq"] = "Parametrat Kinematikë", ["mk"] = "Кинематички Параметри"
            },
            ["calib_thickness"] = new Dictionary<string, string> {
                ["tr"] = "Kalib. Taş Kalınlığı", ["en"] = "Calib. Stone Thickness",
                ["sq"] = "Trashësia Kalib. e Gurit", ["mk"] = "Калибр. Дебелина на Камен"
            },
            ["critical_warning"] = new Dictionary<string, string> {
                ["tr"] = "Kritik Uyarı", ["en"] = "Critical Warning",
                ["sq"] = "Paralajmërim Kritik", ["mk"] = "Критично Предупредување"
            },

            // ═══════════════════════════════════════
            // 4B. KENAR BÖLME (Split Edge)
            // ═══════════════════════════════════════
            ["edge_split_panel"] = new Dictionary<string, string> {
                ["tr"] = "✂️ Kenar Bölme", ["en"] = "✂️ Edge Split",
                ["sq"] = "✂️ Ndarja e Skajit", ["mk"] = "✂️ Делење на Раб"
            },
            ["split_point"] = new Dictionary<string, string> {
                ["tr"] = "Bölme Noktası (mm)", ["en"] = "Split Point (mm)",
                ["sq"] = "Pika e Ndarjes (mm)", ["mk"] = "Точка на Делење (мм)"
            },
            ["angled_first"] = new Dictionary<string, string> {
                ["tr"] = "Açılı → Düz", ["en"] = "Angled → Straight",
                ["sq"] = "Këndi → Drejtë", ["mk"] = "Аголно → Право"
            },
            ["straight_first"] = new Dictionary<string, string> {
                ["tr"] = "Düz → Açılı", ["en"] = "Straight → Angled",
                ["sq"] = "Drejtë → Këndi", ["mk"] = "Право → Аголно"
            },
            ["no_split"] = new Dictionary<string, string> {
                ["tr"] = "Bölme Yok", ["en"] = "No Split",
                ["sq"] = "Pa Ndarje", ["mk"] = "Без Делење"
            },
            ["left_edge"] = new Dictionary<string, string> {
                ["tr"] = "SOL", ["en"] = "LEFT", ["sq"] = "MAJTAS", ["mk"] = "ЛЕВО"
            },
            ["front_edge"] = new Dictionary<string, string> {
                ["tr"] = "ÖN", ["en"] = "FRONT", ["sq"] = "PARA", ["mk"] = "НАПРЕД"
            },
            ["right_edge"] = new Dictionary<string, string> {
                ["tr"] = "SAĞ", ["en"] = "RIGHT", ["sq"] = "DJATHTAS", ["mk"] = "ДЕСНО"
            },
            ["back_edge"] = new Dictionary<string, string> {
                ["tr"] = "ARKA", ["en"] = "BACK", ["sq"] = "MBRAPA", ["mk"] = "НАЗАД"
            },
            ["split_info"] = new Dictionary<string, string> {
                ["tr"] = "0 = bölme yok. Kenarın başından itibaren mm giriniz.",
                ["en"] = "0 = no split. Enter mm from edge start.",
                ["sq"] = "0 = pa ndarje. Vendosni mm nga fillimi i skajit.",
                ["mk"] = "0 = без делење. Внесете мм од почетокот на работ."
            },
            ["split_applied"] = new Dictionary<string, string> {
                ["tr"] = "{0} kenarı: {1}mm'de bölündü ({2})",
                ["en"] = "{0} edge: Split at {1}mm ({2})",
                ["sq"] = "Skaji {0}: Ndarje në {1}mm ({2})",
                ["mk"] = "Раб {0}: Делење на {1}мм ({2})"
            },
            ["cancel_cuts_title"] = new Dictionary<string, string> {
                ["tr"] = "Kesim İptal", ["en"] = "Cancel Cut",
                ["sq"] = "Anulo Prerjen", ["mk"] = "Откажи Сечење"
            },
            ["cancel_angled"] = new Dictionary<string, string> {
                ["tr"] = "Açılı Kesimi İptal", ["en"] = "Cancel Angled",
                ["sq"] = "Anulo me Kënd", ["mk"] = "Откажи Аголно"
            },
            ["cancel_straight"] = new Dictionary<string, string> {
                ["tr"] = "Düz Kesimi İptal", ["en"] = "Cancel Straight",
                ["sq"] = "Anulo Drejtë", ["mk"] = "Откажи Право"
            },

            // ═══════════════════════════════════════
            // 5. EVYE YÖNETİCİ FORMU
            // ═══════════════════════════════════════
            ["sink_management"] = new Dictionary<string, string> {
                ["tr"] = "Evye Yönetimi", ["en"] = "Sink Management",
                ["sq"] = "Menaxhimi i Lavamanit", ["mk"] = "Управување со Мијалник"
            },
            ["sink_list"] = new Dictionary<string, string> {
                ["tr"] = "🔲 Evye Listesi", ["en"] = "🔲 Sink List",
                ["sq"] = "🔲 Lista e Lavamanëve", ["mk"] = "🔲 Листа на Мијалници"
            },
            ["stone_info"] = new Dictionary<string, string> {
                ["tr"] = "Taş: {0} x {1} mm", ["en"] = "Stone: {0} x {1} mm",
                ["sq"] = "Guri: {0} x {1} mm", ["mk"] = "Камен: {0} x {1} мм"
            },
            ["col_type"] = new Dictionary<string, string> {
                ["tr"] = "Tipi", ["en"] = "Type", ["sq"] = "Lloji", ["mk"] = "Тип"
            },
            ["col_width"] = new Dictionary<string, string> {
                ["tr"] = "En (X)", ["en"] = "Width (X)", ["sq"] = "Gjerësi (X)", ["mk"] = "Ширина (X)"
            },
            ["col_length"] = new Dictionary<string, string> {
                ["tr"] = "Boy (Y)", ["en"] = "Length (Y)", ["sq"] = "Gjatësi (Y)", ["mk"] = "Должина (Y)"
            },
            ["col_x_pos"] = new Dictionary<string, string> {
                ["tr"] = "X Konumu", ["en"] = "X Position", ["sq"] = "Pozicioni X", ["mk"] = "X Позиција"
            },
            ["col_y_pos"] = new Dictionary<string, string> {
                ["tr"] = "Y Konumu", ["en"] = "Y Position", ["sq"] = "Pozicioni Y", ["mk"] = "Y Позиција"
            },
            ["col_radius"] = new Dictionary<string, string> {
                ["tr"] = "Radius", ["en"] = "Radius", ["sq"] = "Rreze", ["mk"] = "Радиус"
            },
            ["col_mill_dia"] = new Dictionary<string, string> {
                ["tr"] = "Freze Çapı", ["en"] = "Mill Diameter",
                ["sq"] = "Diametri Frezë", ["mk"] = "Дијаметар на Глодало"
            },
            ["add_btn"] = new Dictionary<string, string> {
                ["tr"] = "➕ Ekle", ["en"] = "➕ Add", ["sq"] = "➕ Shto", ["mk"] = "➕ Додај"
            },
            ["edit_btn"] = new Dictionary<string, string> {
                ["tr"] = "✏ Düzenle", ["en"] = "✏ Edit", ["sq"] = "✏ Ndrysho", ["mk"] = "✏ Уреди"
            },
            ["delete_btn"] = new Dictionary<string, string> {
                ["tr"] = "🗑 Sil", ["en"] = "🗑 Delete", ["sq"] = "🗑 Fshi", ["mk"] = "🗑 Избриши"
            },
            ["ok_btn"] = new Dictionary<string, string> {
                ["tr"] = "✅ Tamam", ["en"] = "✅ OK", ["sq"] = "✅ Në rregull", ["mk"] = "✅ ОК"
            },
            ["doubleclick_edit"] = new Dictionary<string, string> {
                ["tr"] = "💡 Düzenlemek için satıra çift tıklayın",
                ["en"] = "💡 Double-click a row to edit",
                ["sq"] = "💡 Klikoni dy herë për të ndryshuar",
                ["mk"] = "💡 Двоен клик на ред за уредување"
            },
            ["select_edit"] = new Dictionary<string, string> {
                ["tr"] = "Lütfen düzenlemek için bir evye seçiniz.",
                ["en"] = "Please select a sink to edit.",
                ["sq"] = "Ju lutemi zgjidhni një lavaman për ndryshim.",
                ["mk"] = "Изберете мијалник за уредување."
            },
            ["select_delete"] = new Dictionary<string, string> {
                ["tr"] = "Lütfen silmek için bir evye seçiniz.",
                ["en"] = "Please select a sink to delete.",
                ["sq"] = "Ju lutemi zgjidhni një lavaman për fshirje.",
                ["mk"] = "Изберете мијалник за бришење."
            },

            // ═══════════════════════════════════════
            // 6. EVYE EKLEME FORMU
            // ═══════════════════════════════════════
            ["new_sink_params"] = new Dictionary<string, string> {
                ["tr"] = "Yeni Evye Parametreleri", ["en"] = "New Sink Parameters",
                ["sq"] = "Parametrat e Lavamanit të Ri", ["mk"] = "Параметри на Нов Мијалник"
            },
            ["edit_sink"] = new Dictionary<string, string> {
                ["tr"] = "Evye Düzenle", ["en"] = "Edit Sink",
                ["sq"] = "Ndrysho Lavamanin", ["mk"] = "Уреди Мијалник"
            },
            ["sink_type"] = new Dictionary<string, string> {
                ["tr"] = "🔧 Evye Tipi", ["en"] = "🔧 Sink Type",
                ["sq"] = "🔧 Lloji i Lavamanit", ["mk"] = "🔧 Тип на Мијалник"
            },
            ["dimensions"] = new Dictionary<string, string> {
                ["tr"] = "📐 Boyutlar", ["en"] = "📐 Dimensions",
                ["sq"] = "📐 Dimensionet", ["mk"] = "📐 Димензии"
            },
            ["positioning"] = new Dictionary<string, string> {
                ["tr"] = "📍 Konumlandırma", ["en"] = "📍 Positioning",
                ["sq"] = "📍 Pozicionimi", ["mk"] = "📍 Позиционирање"
            },
            ["measure_point"] = new Dictionary<string, string> {
                ["tr"] = "Ölçü Noktası:", ["en"] = "Measure Point:",
                ["sq"] = "Pika e Matjes:", ["mk"] = "Точка на Мерење:"
            },
            ["sink_edge"] = new Dictionary<string, string> {
                ["tr"] = "📏 Evye Kenarı", ["en"] = "📏 Sink Edge",
                ["sq"] = "📏 Skaji i Lavamanit", ["mk"] = "📏 Раб на Мијалник"
            },
            ["sink_center"] = new Dictionary<string, string> {
                ["tr"] = "✚ Evye Merkezi", ["en"] = "✚ Sink Center",
                ["sq"] = "✚ Qendra e Lavamanit", ["mk"] = "✚ Центар на Мијалник"
            },
            ["x_direction"] = new Dictionary<string, string> {
                ["tr"] = "X Ölçü Yönü:", ["en"] = "X Measure Direction:",
                ["sq"] = "Drejtimi i Matjes X:", ["mk"] = "X Насока на Мерење:"
            },
            ["from_left"] = new Dictionary<string, string> {
                ["tr"] = "◀ Soldan", ["en"] = "◀ From Left",
                ["sq"] = "◀ Nga e Majta", ["mk"] = "◀ Од Лево"
            },
            ["from_right"] = new Dictionary<string, string> {
                ["tr"] = "Sağdan ▶", ["en"] = "From Right ▶",
                ["sq"] = "Nga e Djathta ▶", ["mk"] = "Од Десно ▶"
            },
            ["y_direction"] = new Dictionary<string, string> {
                ["tr"] = "Y Ölçü Yönü:", ["en"] = "Y Measure Direction:",
                ["sq"] = "Drejtimi i Matjes Y:", ["mk"] = "Y Насока на Мерење:"
            },
            ["from_back"] = new Dictionary<string, string> {
                ["tr"] = "▲ Arkadan (Üst)", ["en"] = "▲ From Back (Top)",
                ["sq"] = "▲ Nga Mbrapa (Lart)", ["mk"] = "▲ Од Назад (Горе)"
            },
            ["from_front"] = new Dictionary<string, string> {
                ["tr"] = "▼ Önden (Alt)", ["en"] = "▼ From Front (Bottom)",
                ["sq"] = "▼ Nga Përpara (Poshtë)", ["mk"] = "▼ Од Напред (Долу)"
            },
            ["faucet_position"] = new Dictionary<string, string> {
                ["tr"] = "🔩 Batarya Tapası Konumu",
                ["en"] = "🔩 Faucet Hole Position",
                ["sq"] = "🔩 Pozicioni i Vrimës së Rubinettit",
                ["mk"] = "🔩 Позиција на Дупка за Славина"
            },
            ["linked_sink"] = new Dictionary<string, string> {
                ["tr"] = "Bağlı Evye:", ["en"] = "Linked Sink:",
                ["sq"] = "Lavamani i Lidhur:", ["mk"] = "Поврзан Мијалник:"
            },
            ["x_position"] = new Dictionary<string, string> {
                ["tr"] = "X Pozisyonu:", ["en"] = "X Position:",
                ["sq"] = "Pozicioni X:", ["mk"] = "X Позиција:"
            },
            ["at_center"] = new Dictionary<string, string> {
                ["tr"] = "⊕ Evye Merkezinde", ["en"] = "⊕ At Sink Center",
                ["sq"] = "⊕ Në Qendër të Lavamanit", ["mk"] = "⊕ Во Центар на Мијалник"
            },
            ["distances"] = new Dictionary<string, string> {
                ["tr"] = "📏 Mesafeler", ["en"] = "📏 Distances",
                ["sq"] = "📏 Distancat", ["mk"] = "📏 Растојанија"
            },
            ["recess_settings"] = new Dictionary<string, string> {
                ["tr"] = "--- Çökertme Ayarları ---", ["en"] = "--- Recess Settings ---",
                ["sq"] = "--- Cilësimet e Gropës ---", ["mk"] = "--- Поставки за Вдлабнатина ---"
            },
            ["recess_width"] = new Dictionary<string, string> {
                ["tr"] = "Genişliği:", ["en"] = "Width:", ["sq"] = "Gjerësia:", ["mk"] = "Ширина:"
            },
            ["recess_depth"] = new Dictionary<string, string> {
                ["tr"] = "Derinliği:", ["en"] = "Depth:", ["sq"] = "Thellësia:", ["mk"] = "Длабочина:"
            },
            ["recess_info"] = new Dictionary<string, string> {
                ["tr"] = "Boş bırakılırsa işleme alınmaz",
                ["en"] = "Leave empty to skip processing",
                ["sq"] = "Lini bosh për të anashkaluar",
                ["mk"] = "Оставете празно за прескокне"
            },
            ["add_sink"] = new Dictionary<string, string> {
                ["tr"] = "✅ EKLE", ["en"] = "✅ ADD", ["sq"] = "✅ SHTO", ["mk"] = "✅ ДОДАЈ"
            },
            ["update_sink"] = new Dictionary<string, string> {
                ["tr"] = "💾 GÜNCELLE", ["en"] = "💾 UPDATE",
                ["sq"] = "💾 PËRDITËSO", ["mk"] = "💾 АЖУРИРАЈ"
            },
            ["cancel"] = new Dictionary<string, string> {
                ["tr"] = "İPTAL", ["en"] = "CANCEL", ["sq"] = "ANULO", ["mk"] = "ОТКАЖИ"
            },
            ["live_preview"] = new Dictionary<string, string> {
                ["tr"] = "📐 Canlı Önizleme", ["en"] = "📐 Live Preview",
                ["sq"] = "📐 Pamje Paraprake Live", ["mk"] = "📐 Преглед во Живо"
            },
            ["faucet_preview"] = new Dictionary<string, string> {
                ["tr"] = "🔩 Batarya Tapası Önizleme", ["en"] = "🔩 Faucet Hole Preview",
                ["sq"] = "🔩 Pamja Paraprake e Vrimës", ["mk"] = "🔩 Преглед на Дупка за Славина"
            },
            ["new_sink_label"] = new Dictionary<string, string> {
                ["tr"] = "YENİ EVYE", ["en"] = "NEW SINK",
                ["sq"] = "LAVAMAN I RI", ["mk"] = "НОВ МИЈАЛНИК"
            },
            ["back_label"] = new Dictionary<string, string> {
                ["tr"] = "ARKA", ["en"] = "BACK", ["sq"] = "MBRAPA", ["mk"] = "НАЗАД"
            },
            ["front_label"] = new Dictionary<string, string> {
                ["tr"] = "ÖN", ["en"] = "FRONT", ["sq"] = "PËRPARA", ["mk"] = "НАПРЕД"
            },
            ["add_sink_first"] = new Dictionary<string, string> {
                ["tr"] = "⚠ Önce bir evye ekleyin,\nsonra batarya tapasını\nekleyebilirsiniz.",
                ["en"] = "⚠ Add a sink first,\nthen you can add\nthe faucet hole.",
                ["sq"] = "⚠ Shtoni fillimisht një lavaman,\npastaj mund të shtoni\nvrimën e rubinettit.",
                ["mk"] = "⚠ Прво додајте мијалник,\nпотоа можете да додадете\nдупка за славина."
            },
            ["table_top_edge"] = new Dictionary<string, string> {
                ["tr"] = "▲ TEZGAH ÜST KENARI (ARKA)",
                ["en"] = "▲ TABLE TOP EDGE (BACK)",
                ["sq"] = "▲ SKAJI I SIPËRM I TAVOLINËS (MBRAPA)",
                ["mk"] = "▲ ГОРЕН РАБ НА МАСА (НАЗАД)"
            },
            ["sink_center_label"] = new Dictionary<string, string> {
                ["tr"] = "evye merkezi", ["en"] = "sink center",
                ["sq"] = "qendra e lavamanit", ["mk"] = "центар на мијалник"
            },
            ["measure_to_center"] = new Dictionary<string, string> {
                ["tr"] = "💡 Ölçüler batarya deliği MERKEZİNE göre",
                ["en"] = "💡 Measurements relative to faucet hole CENTER",
                ["sq"] = "💡 Matjet sipas QENDRËS së vrimës së rubinettit",
                ["mk"] = "💡 Мерења спрема ЦЕНТАРОТ на дупката за славина"
            },
            ["x_from_left_edge"] = new Dictionary<string, string> {
                ["tr"] = "X: Soldan kenara:", ["en"] = "X: From left to edge:",
                ["sq"] = "X: Nga e majta në skaj:", ["mk"] = "X: Од лево до раб:"
            },
            ["y_from_back_edge"] = new Dictionary<string, string> {
                ["tr"] = "Y: Arkadan kenara:", ["en"] = "Y: From back to edge:",
                ["sq"] = "Y: Nga mbrapa në skaj:", ["mk"] = "Y: Од назад до раб:"
            },
            ["faucet_info"] = new Dictionary<string, string> {
                ["tr"] = "💡 Batarya tapası seçili evyeye göre konumlandırılacak",
                ["en"] = "💡 Faucet hole will be positioned relative to selected sink",
                ["sq"] = "💡 Vrima e rubinettit do të pozicionohet sipas lavamanit të zgjedhur",
                ["mk"] = "💡 Дупката за славина ќе се позиционира спрема избраниот мијалник"
            },
            ["independent"] = new Dictionary<string, string> {
                ["tr"] = "🔓 Bağımsız", ["en"] = "🔓 Independent",
                ["sq"] = "🔓 I Pavarur", ["mk"] = "🔓 Независно"
            },
            ["linked_to_sink"] = new Dictionary<string, string> {
                ["tr"] = "🔗 Evyeye Bağlı", ["en"] = "🔗 Linked to Sink",
                ["sq"] = "🔗 Lidhur me Lavaman", ["mk"] = "🔗 Поврзан со Мијалник"
            },
            ["independent_mode_info"] = new Dictionary<string, string> {
                ["tr"] = "💡 Delik doğrudan taş üzerinde konumlandırılacak",
                ["en"] = "💡 Hole will be positioned directly on the stone",
                ["sq"] = "💡 Vrima do të pozicionohet direkt në gur",
                ["mk"] = "💡 Дупката ќе се позиционира директно на каменот"
            },
            ["hole_preview"] = new Dictionary<string, string> {
                ["tr"] = "🔩 Delik Önizleme", ["en"] = "🔩 Hole Preview",
                ["sq"] = "🔩 Pamja e Vrimës", ["mk"] = "🔩 Преглед на Дупка"
            },
            ["no_sink_available"] = new Dictionary<string, string> {
                ["tr"] = "(Önce evye ekleyin)", ["en"] = "(Add a sink first)",
                ["sq"] = "(Shtoni fillimisht një lavaman)", ["mk"] = "(Прво додајте мијалник)"
            },
            ["x_distance_label"] = new Dictionary<string, string> {
                ["tr"] = "X Mesafe:", ["en"] = "X Distance:",
                ["sq"] = "Distanca X:", ["mk"] = "X Растојание:"
            },
            ["y_distance_label"] = new Dictionary<string, string> {
                ["tr"] = "Y Mesafe:", ["en"] = "Y Distance:",
                ["sq"] = "Distanca Y:", ["mk"] = "Y Растојание:"
            },
            ["from_top_edge"] = new Dictionary<string, string> {
                ["tr"] = "(evye üst kenarından)", ["en"] = "(from sink top edge)",
                ["sq"] = "(nga skaji i sipërm i lavamanit)", ["mk"] = "(од горниот раб на мијалник)"
            },
            ["select_linked_sink"] = new Dictionary<string, string> {
                ["tr"] = "Lütfen batarya tapası için bir bağlı evye seçiniz.",
                ["en"] = "Please select a linked sink for the faucet hole.",
                ["sq"] = "Ju lutemi zgjidhni një lavaman të lidhur për vrimën e rubinettit.",
                ["mk"] = "Изберете поврзан мијалник за дупката за славина."
            },
            ["linked_sink_required"] = new Dictionary<string, string> {
                ["tr"] = "Bağlı Evye Gerekli", ["en"] = "Linked Sink Required",
                ["sq"] = "Kërkohet Lavaman i Lidhur", ["mk"] = "Потребен Поврзан Мијалник"
            },
            ["invalid_input"] = new Dictionary<string, string> {
                ["tr"] = "Hatalı Giriş", ["en"] = "Invalid Input",
                ["sq"] = "Hyrje e Pavlefshme", ["mk"] = "Невалиден Внес"
            },
            ["field_empty"] = new Dictionary<string, string> {
                ["tr"] = "{0} alanı boş olamaz.", ["en"] = "{0} field cannot be empty.",
                ["sq"] = "Fusha {0} nuk mund të jetë bosh.", ["mk"] = "Полето {0} не може да биде празно."
            },
            ["from_left_x"] = new Dictionary<string, string> {
                ["tr"] = "Soldan X:", ["en"] = "Left X:", ["sq"] = "X Majtas:", ["mk"] = "Лево X:"
            },
            ["from_right_x"] = new Dictionary<string, string> {
                ["tr"] = "Sağdan X:", ["en"] = "Right X:", ["sq"] = "X Djathtas:", ["mk"] = "Десно X:"
            },

            // ═══════════════════════════════════════
            // 6B. DAİRESEL EVYE ANAHTARLARI
            // ═══════════════════════════════════════
            ["circular_sink"] = new Dictionary<string, string> {
                ["tr"] = "Dairesel Evye", ["en"] = "Circular Sink",
                ["sq"] = "Lavaman Rrethore", ["mk"] = "Кружен Мијалник"
            },
            ["cutting_method"] = new Dictionary<string, string> {
                ["tr"] = "🔧 Kesim Yöntemi", ["en"] = "🔧 Cutting Method",
                ["sq"] = "🔧 Metoda e Prerjes", ["mk"] = "🔧 Метод на Сечење"
            },
            ["saw_cutting"] = new Dictionary<string, string> {
                ["tr"] = "🪚 Testere ile Kesim", ["en"] = "🪚 Saw Cutting",
                ["sq"] = "🪚 Prerje me Sharrë", ["mk"] = "🪚 Сечење со Пила"
            },
            ["mill_cutting"] = new Dictionary<string, string> {
                ["tr"] = "⚙ Freze ile Kesim", ["en"] = "⚙ Milling Cut",
                ["sq"] = "⚙ Prerje me Frezë", ["mk"] = "⚙ Сечење со Глодалка"
            },
            ["step_count"] = new Dictionary<string, string> {
                ["tr"] = "Adım Sayısı", ["en"] = "Step Count",
                ["sq"] = "Numri i Hapave", ["mk"] = "Број на Чекори"
            },
            ["diameter"] = new Dictionary<string, string> {
                ["tr"] = "Çap", ["en"] = "Diameter",
                ["sq"] = "Diametri", ["mk"] = "Дијаметар"
            },
            ["step_info"] = new Dictionary<string, string> {
                ["tr"] = "💡 Taş kalınlığı kademeli kesilecek (adım sayısına bölünür)",
                ["en"] = "💡 Stone will be cut in steps (divided by step count)",
                ["sq"] = "💡 Guri do të pritet në hapa (ndahet sipas numrit)",
                ["mk"] = "💡 Каменот ќе се сече поетапно (поделено со бр. чекори)"
            },
            ["mill_required_warning"] = new Dictionary<string, string> {
                ["tr"] = "⚠ Freze modu aktif olmalı! Ayarlardan açın.",
                ["en"] = "⚠ Mill mode must be active! Enable in Settings.",
                ["sq"] = "⚠ Modaliteti i frezës duhet aktiv! Aktivizoni në Cilësimet.",
                ["mk"] = "⚠ Режимот за глодање мора да е активен! Вклучете во Поставки."
            },
            ["circle_speed_reduction"] = new Dictionary<string, string> {
                ["tr"] = "Daire Kesim Hız Azaltma", ["en"] = "Circle Cut Speed Reduction",
                ["sq"] = "Ulja e Shpejtësisë së Prerjes Rrethore", ["mk"] = "Намалување на Брзина за Кружно Сечење"
            },
            ["circle_speed_reduction_info"] = new Dictionary<string, string> {
                ["tr"] = "Daire kesimde ilerleme ve dalma hızı bu oranda düşürülür",
                ["en"] = "Feed and plunge rates reduced by this percentage for circle cuts",
                ["sq"] = "Shpejtësia e ushqimit dhe zhytjes ulet me këtë përqindje për prerje rrethore",
                ["mk"] = "Брзината на храна и продор е намалена за овој процент при кружно сечење"
            },

            // ═══════════════════════════════════════
            // 7. YERLEŞTİRME FORMU
            // ═══════════════════════════════════════
            ["placement_title"] = new Dictionary<string, string> {
                ["tr"] = "Plaka Yerleştirme ve Döndürme Önizleme",
                ["en"] = "Slab Placement and Rotation Preview",
                ["sq"] = "Vendosja dhe Rrotullimi i Pllakës",
                ["mk"] = "Поставување и Ротирање на Плоча"
            },
            ["table_width"] = new Dictionary<string, string> {
                ["tr"] = "Tabla En:", ["en"] = "Table Width:",
                ["sq"] = "Gjerësia e Tavolinës:", ["mk"] = "Ширина на Маса:"
            },
            ["table_length"] = new Dictionary<string, string> {
                ["tr"] = "Boy:", ["en"] = "Length:", ["sq"] = "Gjatësi:", ["mk"] = "Должина:"
            },
            ["offset_x"] = new Dictionary<string, string> {
                ["tr"] = "Ofset X:", ["en"] = "Offset X:", ["sq"] = "Offseti X:", ["mk"] = "Офсет X:"
            },
            ["angle_deg"] = new Dictionary<string, string> {
                ["tr"] = "Açı (°):", ["en"] = "Angle (°):",
                ["sq"] = "Këndi (°):", ["mk"] = "Агол (°):"
            },
            ["center_label"] = new Dictionary<string, string> {
                ["tr"] = "Merkez:", ["en"] = "Center:", ["sq"] = "Qendra:", ["mk"] = "Центар:"
            },
            ["center_slab"] = new Dictionary<string, string> {
                ["tr"] = "Plaka Merkezi", ["en"] = "Slab Center",
                ["sq"] = "Qendra e Pllakës", ["mk"] = "Центар на Плоча"
            },
            ["center_corner"] = new Dictionary<string, string> {
                ["tr"] = "Sol-Arka Köşe", ["en"] = "Left-Back Corner",
                ["sq"] = "Këndi Majtas-Mbrapa", ["mk"] = "Лево-Заден Агол"
            },
            ["center_origin"] = new Dictionary<string, string> {
                ["tr"] = "Sıfır Noktası", ["en"] = "Zero Point",
                ["sq"] = "Pika Zero", ["mk"] = "Нулта Точка"
            },
            ["apply_btn"] = new Dictionary<string, string> {
                ["tr"] = "UYGULA", ["en"] = "APPLY", ["sq"] = "ZBATO", ["mk"] = "ПРИМЕНИ"
            },
            ["confirm_btn"] = new Dictionary<string, string> {
                ["tr"] = "✅ ONAYLA", ["en"] = "✅ CONFIRM",
                ["sq"] = "✅ KONFIRMO", ["mk"] = "✅ ПОТВРДИ"
            },
            ["instructions"] = new Dictionary<string, string> {
                ["tr"] = "Fare: sürükle | Scroll: döndür (±1°) | Ok: 1mm | M: hassas öteleme | R: hassas açı | Enter: onayla",
                ["en"] = "Mouse: drag | Scroll: rotate (±1°) | Arrow: 1mm | M: precise offset | R: precise angle | Enter: confirm",
                ["sq"] = "Miu: tërhiq | Scroll: rrotullo (±1°) | Shigjetat: 1mm | M: offset preciz | R: kënd preciz | Enter: konfirmo",
                ["mk"] = "Глушец: влечи | Scroll: ротирај (±1°) | Стрелки: 1мм | M: прецизен офсет | R: прецизен агол | Enter: потврди"
            },
            ["slab_too_big"] = new Dictionary<string, string> {
                ["tr"] = "⚠ Plaka tablaya sığmıyor!", ["en"] = "⚠ Slab doesn't fit on table!",
                ["sq"] = "⚠ Pllaka nuk nxë në tavolinë!", ["mk"] = "⚠ Плочата не собира на масата!"
            },
            ["table_size_warning"] = new Dictionary<string, string> {
                ["tr"] = "Tabla Boyutu Uyarısı", ["en"] = "Table Size Warning",
                ["sq"] = "Paralajmërim Madhësie Tavoline", ["mk"] = "Предупредување за Големина на Маса"
            },
            ["continue_anyway"] = new Dictionary<string, string> {
                ["tr"] = "Yine de devam etmek istiyor musunuz?",
                ["en"] = "Do you want to continue anyway?",
                ["sq"] = "Dëshironi të vazhdoni gjithsesi?",
                ["mk"] = "Дали сакате да продолжите?"
            },
            ["precise_offset"] = new Dictionary<string, string> {
                ["tr"] = "Hassas Öteleme (mm)", ["en"] = "Precise Offset (mm)",
                ["sq"] = "Offset Preciz (mm)", ["mk"] = "Прецизен Офсет (мм)"
            },
            ["x_translate"] = new Dictionary<string, string> {
                ["tr"] = "X Öteleme:", ["en"] = "X Offset:",
                ["sq"] = "Offseti X:", ["mk"] = "X Офсет:"
            },
            ["y_translate"] = new Dictionary<string, string> {
                ["tr"] = "Y Öteleme:", ["en"] = "Y Offset:",
                ["sq"] = "Offseti Y:", ["mk"] = "Y Офсет:"
            },
            ["precise_rotation"] = new Dictionary<string, string> {
                ["tr"] = "Hassas Döndürme (°)", ["en"] = "Precise Rotation (°)",
                ["sq"] = "Rrotullim Preciz (°)", ["mk"] = "Прецизна Ротација (°)"
            },
            ["angle_degrees"] = new Dictionary<string, string> {
                ["tr"] = "Açı (derece):", ["en"] = "Angle (degrees):",
                ["sq"] = "Këndi (gradë):", ["mk"] = "Агол (степени):"
            },
            ["clock_info"] = new Dictionary<string, string> {
                ["tr"] = "- = saat yönü  |  + = saat tersi",
                ["en"] = "- = clockwise  |  + = counter-clockwise",
                ["sq"] = "- = orar  |  + = kundërorar",
                ["mk"] = "- = во правец на стрелка  |  + = спротивно"
            },
            ["offset_info"] = new Dictionary<string, string> {
                ["tr"] = "+X=sağa  -X=sola  |  +Y=arkaya  -Y=öne",
                ["en"] = "+X=right  -X=left  |  +Y=back  -Y=front",
                ["sq"] = "+X=djathtas  -X=majtas  |  +Y=mbrapa  -Y=përpara",
                ["mk"] = "+X=десно  -X=лево  |  +Y=назад  -Y=напред"
            },
            ["clock_neg_cw"] = new Dictionary<string, string> {
                ["tr"] = "( - saat yönü / + saat tersi )",
                ["en"] = "( - clockwise / + counter-clockwise )",
                ["sq"] = "( - orar / + kundërorar )",
                ["mk"] = "( - стрелка / + спротивно )"
            },

            // ═══════════════════════════════════════
            // 7B. KAMERA ÖZELLİĞİ
            // ═══════════════════════════════════════
            ["camera_btn"] = new Dictionary<string, string> {
                ["tr"] = "📷 Kamera", ["en"] = "📷 Camera",
                ["sq"] = "📷 Kamera", ["mk"] = "📷 Камера"
            },
            ["camera_on"] = new Dictionary<string, string> {
                ["tr"] = "📷 Kamera AÇIK", ["en"] = "📷 Camera ON",
                ["sq"] = "📷 Kamera AKTIVE", ["mk"] = "📷 Камера ВКЛУЧЕНА"
            },
            ["camera_off"] = new Dictionary<string, string> {
                ["tr"] = "📷 Kamera KAPALI", ["en"] = "📷 Camera OFF",
                ["sq"] = "📷 Kamera JOAKTIVE", ["mk"] = "📷 Камера ИСКЛУЧЕНА"
            },
            ["camera_capture"] = new Dictionary<string, string> {
                ["tr"] = "📸 Çek", ["en"] = "📸 Capture",
                ["sq"] = "📸 Kap", ["mk"] = "📸 Сними"
            },
            ["camera_clear"] = new Dictionary<string, string> {
                ["tr"] = "🗑 Sil", ["en"] = "🗑 Clear",
                ["sq"] = "🗑 Pastro", ["mk"] = "🗑 Избриши"
            },
            ["camera_not_found"] = new Dictionary<string, string> {
                ["tr"] = "Kamera bulunamadı! Bilgisayara bir kamera bağlayın.",
                ["en"] = "Camera not found! Connect a camera to the computer.",
                ["sq"] = "Kamera nuk u gjet! Lidhni një kamerë me kompjuterin.",
                ["mk"] = "Камерата не е пронајдена! Поврзете камера со компјутерот."
            },
            ["camera_shortcut_hint"] = new Dictionary<string, string> {
                ["tr"] = "Ctrl+Shift+K", ["en"] = "Ctrl+Shift+K",
                ["sq"] = "Ctrl+Shift+K", ["mk"] = "Ctrl+Shift+K"
            },
            ["camera_settings"] = new Dictionary<string, string> {
                ["tr"] = "📷 Kamera Ayarları", ["en"] = "📷 Camera Settings",
                ["sq"] = "📷 Cilësimet e Kamerës", ["mk"] = "📷 Поставки за Камера"
            },
            ["camera_select_desc"] = new Dictionary<string, string> {
                ["tr"] = "Yerleştirme ekranında fotoğraf çekmek için kullanılacak kamerayı seçin.",
                ["en"] = "Select the camera to use for taking photos on the placement screen.",
                ["sq"] = "Zgjidhni kamerën për të bërë foto në ekranin e vendosjes.",
                ["mk"] = "Изберете камера за фотографирање на екранот за поставување."
            },
            ["camera_device"] = new Dictionary<string, string> {
                ["tr"] = "Kamera Cihazı:", ["en"] = "Camera Device:",
                ["sq"] = "Pajisja e Kamerës:", ["mk"] = "Уред за Камера:"
            },
            ["camera_refresh"] = new Dictionary<string, string> {
                ["tr"] = "🔄 Yenile", ["en"] = "🔄 Refresh",
                ["sq"] = "🔄 Rifresko", ["mk"] = "🔄 Освежи"
            },
            ["tabla_dimensions"] = new Dictionary<string, string> {
                ["tr"] = "Tabla Boyutları", ["en"] = "Table Dimensions",
                ["sq"] = "Dimensionet e Tavolinës", ["mk"] = "Димензии на Маса"
            },

            // ═══════════════════════════════════════
            // 8. SIRA SEÇİM FORMU
            // ═══════════════════════════════════════
            ["cut_order_title"] = new Dictionary<string, string> {
                ["tr"] = "Kesim Sırası ve Seçimi", ["en"] = "Cutting Order and Selection",
                ["sq"] = "Radhitja dhe Zgjedhja e Prerjes", ["mk"] = "Редослед и Избор на Сечење"
            },
            ["select_edges"] = new Dictionary<string, string> {
                ["tr"] = "Kesilecek Kenarları ve Sırasını Belirleyin",
                ["en"] = "Select Edges to Cut and Their Order",
                ["sq"] = "Zgjidhni Skajët për Prerje dhe Radhitjen e Tyre",
                ["mk"] = "Изберете Рабови за Сечење и Нивен Редослед"
            },
            ["left_edge"] = new Dictionary<string, string> {
                ["tr"] = "Sol Kenar", ["en"] = "Left Edge",
                ["sq"] = "Skaji i Majtë", ["mk"] = "Лев Раб"
            },
            ["front_edge"] = new Dictionary<string, string> {
                ["tr"] = "Ön Kenar", ["en"] = "Front Edge",
                ["sq"] = "Skaji i Përparmë", ["mk"] = "Преден Раб"
            },
            ["right_edge"] = new Dictionary<string, string> {
                ["tr"] = "Sağ Kenar", ["en"] = "Right Edge",
                ["sq"] = "Skaji i Djathtë", ["mk"] = "Десен Раб"
            },
            ["back_edge"] = new Dictionary<string, string> {
                ["tr"] = "Arka Kenar", ["en"] = "Back Edge",
                ["sq"] = "Skaji i Pasmë", ["mk"] = "Заден Раб"
            },
            ["sink_cuts"] = new Dictionary<string, string> {
                ["tr"] = "Evye Kesimleri", ["en"] = "Sink Cuts",
                ["sq"] = "Prerjet e Lavamanit", ["mk"] = "Сечења на Мијалник"
            },
            ["confirm_start"] = new Dictionary<string, string> {
                ["tr"] = "ONAYLA VE KESİME BAŞLA", ["en"] = "CONFIRM AND START CUTTING",
                ["sq"] = "KONFIRMO DHE FILLO PRERJEN", ["mk"] = "ПОТВРДИ И ПОЧНИ СЕЧЕЊЕ"
            },
            ["open_status"] = new Dictionary<string, string> {
                ["tr"] = "(AÇIK)", ["en"] = "(ON)", ["sq"] = "(AKTIV)", ["mk"] = "(ВКЛУЧЕНО)"
            },
            ["closed_status"] = new Dictionary<string, string> {
                ["tr"] = "(KAPALI)", ["en"] = "(OFF)", ["sq"] = "(JOAKTIV)", ["mk"] = "(ИСКЛУЧЕНО)"
            },

            // ═══════════════════════════════════════
            // 9. KESİM GEÇMİŞİ FORMU
            // ═══════════════════════════════════════
            ["history_title"] = new Dictionary<string, string> {
                ["tr"] = "📁 Önceki Kesimler", ["en"] = "📁 Previous Cuts",
                ["sq"] = "📁 Prerjet e Mëparshme", ["mk"] = "📁 Претходни Сечења"
            },
            ["last_5_cuts"] = new Dictionary<string, string> {
                ["tr"] = "📋 Son 5 Kesim Geçmişi", ["en"] = "📋 Last 5 Cutting History",
                ["sq"] = "📋 Historiku i 5 Prerjeve të Fundit", ["mk"] = "📋 Историја на Последни 5 Сечења"
            },
            ["col_date"] = new Dictionary<string, string> {
                ["tr"] = "Tarih", ["en"] = "Date", ["sq"] = "Data", ["mk"] = "Датум"
            },
            ["col_sink"] = new Dictionary<string, string> {
                ["tr"] = "Evye", ["en"] = "Sink", ["sq"] = "Lavaman", ["mk"] = "Мијалник"
            },
            ["col_en"] = new Dictionary<string, string> {
                ["tr"] = "En", ["en"] = "Width", ["sq"] = "Gjerësi", ["mk"] = "Ширина"
            },
            ["col_boy"] = new Dictionary<string, string> {
                ["tr"] = "Boy", ["en"] = "Length", ["sq"] = "Gjatësi", ["mk"] = "Должина"
            },
            ["col_kalinlik"] = new Dictionary<string, string> {
                ["tr"] = "Kalınlık", ["en"] = "Thickness", ["sq"] = "Trashësi", ["mk"] = "Дебелина"
            },
            ["col_cita"] = new Dictionary<string, string> {
                ["tr"] = "Çıta", ["en"] = "Strip", ["sq"] = "Shirit", ["mk"] = "Лајсна"
            },
            ["col_z_mesafe"] = new Dictionary<string, string> {
                ["tr"] = "Z Mesafe", ["en"] = "Z Distance", ["sq"] = "Distanca Z", ["mk"] = "Z Растојание"
            },
            ["col_45_edges"] = new Dictionary<string, string> {
                ["tr"] = "45° Kenarlar", ["en"] = "45° Edges",
                ["sq"] = "Skajët 45°", ["mk"] = "45° Рабови"
            },
            ["col_strip_edges"] = new Dictionary<string, string> {
                ["tr"] = "Çıta Kenarlar", ["en"] = "Strip Edges",
                ["sq"] = "Skajët Shirit", ["mk"] = "Лајсна Рабови"
            },
            ["no_records"] = new Dictionary<string, string> {
                ["tr"] = "Henüz kayıt yok", ["en"] = "No records yet",
                ["sq"] = "Ende pa regjistrime", ["mk"] = "Сè уште нема записи"
            },
            ["load_cut"] = new Dictionary<string, string> {
                ["tr"] = "💡 Bir kesimi yüklemek için çift tıklayın",
                ["en"] = "💡 Double-click to load a cut",
                ["sq"] = "💡 Klikoni dy herë për të ngarkuar",
                ["mk"] = "💡 Двоен клик за вчитување"
            },
            ["close_btn"] = new Dictionary<string, string> {
                ["tr"] = "Kapat", ["en"] = "Close", ["sq"] = "Mbyll", ["mk"] = "Затвори"
            },
            ["pieces"] = new Dictionary<string, string> {
                ["tr"] = "Adet", ["en"] = "Pcs", ["sq"] = "Copë", ["mk"] = "Парчиња"
            },
            ["left_short"] = new Dictionary<string, string> {
                ["tr"] = "Sol", ["en"] = "Left", ["sq"] = "Majtas", ["mk"] = "Лево"
            },
            ["front_short"] = new Dictionary<string, string> {
                ["tr"] = "Ön", ["en"] = "Front", ["sq"] = "Përpara", ["mk"] = "Напред"
            },
            ["right_short"] = new Dictionary<string, string> {
                ["tr"] = "Sağ", ["en"] = "Right", ["sq"] = "Djathtas", ["mk"] = "Десно"
            },
            ["back_short"] = new Dictionary<string, string> {
                ["tr"] = "Arka", ["en"] = "Back", ["sq"] = "Mbrapa", ["mk"] = "Назад"
            },
            ["none"] = new Dictionary<string, string> {
                ["tr"] = "Yok", ["en"] = "None", ["sq"] = "Asnjë", ["mk"] = "Нема"
            },

            // ═══════════════════════════════════════
            // 10. ÇOKLU TEZGAH & OLUŞTUR FORMLARI
            // ═══════════════════════════════════════
            ["multi_bench_title"] = new Dictionary<string, string> {
                ["tr"] = "🔧 Çoklu Tezgah Kesim Listesi",
                ["en"] = "🔧 Multi Countertop Cut List",
                ["sq"] = "🔧 Lista e Prerjes së Shumëfishtë",
                ["mk"] = "🔧 Листа на Повеќекратно Сечење"
            },
            ["go_back"] = new Dictionary<string, string> {
                ["tr"] = "◀ Geri Dön", ["en"] = "◀ Go Back",
                ["sq"] = "◀ Kthehu", ["mk"] = "◀ Назад"
            },
            ["col_order"] = new Dictionary<string, string> {
                ["tr"] = "Sıra", ["en"] = "Order", ["sq"] = "Radhitja", ["mk"] = "Редослед"
            },
            ["col_name"] = new Dictionary<string, string> {
                ["tr"] = "Ad", ["en"] = "Name", ["sq"] = "Emri", ["mk"] = "Име"
            },
            ["col_size"] = new Dictionary<string, string> {
                ["tr"] = "Boyut", ["en"] = "Size", ["sq"] = "Madhësia", ["mk"] = "Големина"
            },
            ["col_placement"] = new Dictionary<string, string> {
                ["tr"] = "Yerleştirme", ["en"] = "Placement", ["sq"] = "Vendosja", ["mk"] = "Поставување"
            },
            ["col_cut_order"] = new Dictionary<string, string> {
                ["tr"] = "Kesim Sırası", ["en"] = "Cut Order",
                ["sq"] = "Radhitja e Prerjes", ["mk"] = "Редослед на Сечење"
            },
            ["create_bench"] = new Dictionary<string, string> {
                ["tr"] = "➕ Tezgah Oluştur", ["en"] = "➕ Create Countertop",
                ["sq"] = "➕ Krijo Tavolinë Pune", ["mk"] = "➕ Креирај Работен Плот"
            },
            ["place_on_table"] = new Dictionary<string, string> {
                ["tr"] = "🎯 Tablaya Yerleştir", ["en"] = "🎯 Place on Table",
                ["sq"] = "🎯 Vendos në Tavolinë", ["mk"] = "🎯 Постави на Маса"
            },
            ["set_cut_order"] = new Dictionary<string, string> {
                ["tr"] = "📋 Kesim Sırası Belirle", ["en"] = "📋 Set Cutting Order",
                ["sq"] = "📋 Cakto Radhitjen e Prerjes", ["mk"] = "📋 Одреди Редослед"
            },
            ["approve_gcode"] = new Dictionary<string, string> {
                ["tr"] = "✅ ONAYLA VE G-CODE OLUŞTUR",
                ["en"] = "✅ CONFIRM AND GENERATE G-CODE",
                ["sq"] = "✅ KONFIRMO DHE GJENERO G-CODE",
                ["mk"] = "✅ ПОТВРДИ И ГЕНЕРИРАЈ G-CODE"
            },
            ["at_least_one"] = new Dictionary<string, string> {
                ["tr"] = "En az bir tezgah eklemelisiniz.",
                ["en"] = "You must add at least one countertop.",
                ["sq"] = "Duhet të shtoni të paktën një tavolinë pune.",
                ["mk"] = "Мора да додадете барем еден работен плот."
            },
            ["not_placed"] = new Dictionary<string, string> {
                ["tr"] = "{0} tezgah henüz yerleştirilmedi.\nVarsayılan konumlarla devam edilsin mi?",
                ["en"] = "{0} countertop(s) not yet placed.\nContinue with default positions?",
                ["sq"] = "{0} tavolina pune ende pa vendosur.\nVazhdoni me pozicionet e paracaktuara?",
                ["mk"] = "{0} работен плот(ови) не се поставени.\nПродолжи со стандардни позиции?"
            },
            ["select_bench_first"] = new Dictionary<string, string> {
                ["tr"] = "Önce bir tezgah seçin.", ["en"] = "Select a countertop first.",
                ["sq"] = "Zgjidhni fillimisht një tavolinë pune.", ["mk"] = "Прво изберете работен плот."
            },
            ["benches_info"] = new Dictionary<string, string> {
                ["tr"] = "💡 Her tezgahın ayarları bağımsızdır. Yerleştirmede tüm plakalar görünür.",
                ["en"] = "💡 Each countertop has independent settings. All slabs visible during placement.",
                ["sq"] = "💡 Çdo tavolinë pune ka cilësime të pavarura. Të gjitha pllakat dukshme gjatë vendosjes.",
                ["mk"] = "💡 Секој работен плот има независни поставки. Сите плочи видливи при поставување."
            },
            ["create_bench_info"] = new Dictionary<string, string> {
                ["tr"] = "Tezgah oluşturmak için\n➕ butonuna basın",
                ["en"] = "Press ➕ button to\ncreate a countertop",
                ["sq"] = "Shtypni butonin ➕ për\ntë krijuar tavolinë pune",
                ["mk"] = "Притиснете ➕ копче за\nкреирање работен плот"
            },
            ["new_bench"] = new Dictionary<string, string> {
                ["tr"] = "Yeni Tezgah Oluştur", ["en"] = "Create New Countertop",
                ["sq"] = "Krijo Tavolinë Pune të Re", ["mk"] = "Креирај Нов Работен Плот"
            },
            ["edit_bench"] = new Dictionary<string, string> {
                ["tr"] = "Tezgah Düzenle", ["en"] = "Edit Countertop",
                ["sq"] = "Ndrysho Tavolinën e Punës", ["mk"] = "Уреди Работен Плот"
            },
            ["bench_info"] = new Dictionary<string, string> {
                ["tr"] = "📐 Tezgah Bilgileri", ["en"] = "📐 Countertop Info",
                ["sq"] = "📐 Informacioni i Tavolinës", ["mk"] = "📐 Информации за Работен Плот"
            },
            ["bench_name"] = new Dictionary<string, string> {
                ["tr"] = "İsim:", ["en"] = "Name:", ["sq"] = "Emri:", ["mk"] = "Име:"
            },
            ["width_mm"] = new Dictionary<string, string> {
                ["tr"] = "En (mm):", ["en"] = "Width (mm):",
                ["sq"] = "Gjerësi (mm):", ["mk"] = "Ширина (мм):"
            },
            ["length_mm"] = new Dictionary<string, string> {
                ["tr"] = "Boy (mm):", ["en"] = "Length (mm):",
                ["sq"] = "Gjatësi (mm):", ["mk"] = "Должина (мм):"
            },
            ["thickness_label"] = new Dictionary<string, string> {
                ["tr"] = "Kalınlık:", ["en"] = "Thickness:",
                ["sq"] = "Trashësia:", ["mk"] = "Дебелина:"
            },
            ["saw_margin_label"] = new Dictionary<string, string> {
                ["tr"] = "Testere Payı:", ["en"] = "Saw Margin:",
                ["sq"] = "Hapësira e Sharrës:", ["mk"] = "Маргина на Пила:"
            },
            ["z_distance_label"] = new Dictionary<string, string> {
                ["tr"] = "Z Mesafe:", ["en"] = "Z Distance:",
                ["sq"] = "Distanca Z:", ["mk"] = "Z Растојание:"
            },
            ["strip_width"] = new Dictionary<string, string> {
                ["tr"] = "Çıta Gen.:", ["en"] = "Strip Width:",
                ["sq"] = "Gjer. Shirit:", ["mk"] = "Шир. Лајсна:"
            },
            ["edge_types"] = new Dictionary<string, string> {
                ["tr"] = "🔧 Kenar Tipleri", ["en"] = "🔧 Edge Types",
                ["sq"] = "🔧 Llojet e Skajeve", ["mk"] = "🔧 Типови на Рабови"
            },
            ["angled_45"] = new Dictionary<string, string> {
                ["tr"] = "45° Açılı:", ["en"] = "45° Angled:",
                ["sq"] = "45° Në Kënd:", ["mk"] = "45° Аголно:"
            },
            ["strip_line"] = new Dictionary<string, string> {
                ["tr"] = "Çıta:", ["en"] = "Strip:", ["sq"] = "Shirit:", ["mk"] = "Лајсна:"
            },
            ["sink_section"] = new Dictionary<string, string> {
                ["tr"] = "🔲 Evye", ["en"] = "🔲 Sink",
                ["sq"] = "🔲 Lavaman", ["mk"] = "🔲 Мијалник"
            },
            ["no_sink_defined"] = new Dictionary<string, string> {
                ["tr"] = "Evye tanımlı değil", ["en"] = "No sink defined",
                ["sq"] = "Asnjë lavaman i përcaktuar", ["mk"] = "Нема дефиниран мијалник"
            },
            ["sinks_defined_count"] = new Dictionary<string, string> {
                ["tr"] = "{0} adet evye tanımlı", ["en"] = "{0} sink(s) defined",
                ["sq"] = "{0} lavaman(ë) të përcaktuar", ["mk"] = "{0} дефиниран(и) мијалник(ци)"
            },
            ["manage_sinks"] = new Dictionary<string, string> {
                ["tr"] = "Evye Yönet", ["en"] = "Manage Sinks",
                ["sq"] = "Menaxho Lavamanët", ["mk"] = "Управувај со Мијалници"
            },
            ["create_btn"] = new Dictionary<string, string> {
                ["tr"] = "✅ OLUŞTUR", ["en"] = "✅ CREATE",
                ["sq"] = "✅ KRIJO", ["mk"] = "✅ КРЕИРАЈ"
            },
            ["update_btn"] = new Dictionary<string, string> {
                ["tr"] = "💾 GÜNCELLE", ["en"] = "💾 UPDATE",
                ["sq"] = "💾 PËRDITËSO", ["mk"] = "💾 АЖУРИРАЈ"
            },
            ["width_length_error"] = new Dictionary<string, string> {
                ["tr"] = "En ve Boy değerleri sıfırdan büyük olmalıdır.",
                ["en"] = "Width and Length must be greater than zero.",
                ["sq"] = "Gjerësia dhe Gjatësia duhet të jenë më të mëdha se zero.",
                ["mk"] = "Ширината и Должината мора да бидат поголеми од нула."
            },
            ["gcode_success"] = new Dictionary<string, string> {
                ["tr"] = "✅ {0} tezgah için G-Code başarıyla üretildi!",
                ["en"] = "✅ G-Code generated successfully for {0} countertop(s)!",
                ["sq"] = "✅ G-Code u gjenerua me sukses për {0} tavolina pune!",
                ["mk"] = "✅ G-Code успешно генериран за {0} работен плот(ови)!"
            },
            ["multi_cut_done"] = new Dictionary<string, string> {
                ["tr"] = "Çoklu Kesim Tamamlandı", ["en"] = "Multi Cut Completed",
                ["sq"] = "Prerja e Shumëfishtë Përfundoi", ["mk"] = "Повеќекратното Сечење Заврши"
            },
            ["gcode_error"] = new Dictionary<string, string> {
                ["tr"] = "G-Code hatası: ", ["en"] = "G-Code error: ",
                ["sq"] = "Gabim G-Code: ", ["mk"] = "G-Code грешка: "
            },
            ["all_edges_straight"] = new Dictionary<string, string> {
                ["tr"] = "Tüm kenarlar düz", ["en"] = "All edges straight",
                ["sq"] = "Të gjitha skajët të drejtë", ["mk"] = "Сите рабови прави"
            },
            ["placement_done"] = new Dictionary<string, string> {
                ["tr"] = "✅ Tamam", ["en"] = "✅ Done", ["sq"] = "✅ Kryer", ["mk"] = "✅ Завршено"
            },
            ["placement_pending"] = new Dictionary<string, string> {
                ["tr"] = "❌ Bekliyor", ["en"] = "❌ Pending",
                ["sq"] = "❌ Në pritje", ["mk"] = "❌ Чека"
            },
            ["confirm_delete"] = new Dictionary<string, string> {
                ["tr"] = "\"{0}\" silinsin mi?", ["en"] = "Delete \"{0}\"?",
                ["sq"] = "Të fshihet \"{0}\"?", ["mk"] = "Да се избрише \"{0}\"?"
            },
            ["confirm"] = new Dictionary<string, string> {
                ["tr"] = "Onay", ["en"] = "Confirm", ["sq"] = "Konfirmim", ["mk"] = "Потврда"
            },
            ["error"] = new Dictionary<string, string> {
                ["tr"] = "Hata", ["en"] = "Error", ["sq"] = "Gabim", ["mk"] = "Грешка"
            },
            ["bench_default_name"] = new Dictionary<string, string> {
                ["tr"] = "Tezgah 1", ["en"] = "Countertop 1",
                ["sq"] = "Tavolina 1", ["mk"] = "Плот 1"
            },
            ["settings_password_title"] = new Dictionary<string, string> {
                ["tr"] = "🔒 Ayarlar Şifresi", ["en"] = "🔒 Settings Password",
                ["sq"] = "🔒 Fjalëkalimi i Cilësimeve", ["mk"] = "🔒 Лозинка за Поставки"
            },
            ["history_selected"] = new Dictionary<string, string> {
                ["tr"] = "✅ Geçmiş kaydı seçildi.\nBoyut: {0}x{1} mm\n\nForm açıldıktan sonra 📁 butonuyla yükleyebilirsiniz.",
                ["en"] = "✅ History record selected.\nSize: {0}x{1} mm\n\nYou can load it with 📁 button after form opens.",
                ["sq"] = "✅ Regjistrimi i historikut u zgjodh.\nMadhësia: {0}x{1} mm\n\nMund ta ngarkoni me butonin 📁 pasi të hapet forma.",
                ["mk"] = "✅ Избран запис од историја.\nГолемина: {0}x{1} мм\n\nМожете да го вчитате со копчето 📁 откако ќе се отвори формата."
            },
            ["left_label"] = new Dictionary<string, string> {
                ["tr"] = "Sol", ["en"] = "Left", ["sq"] = "Majtas", ["mk"] = "Лево"
            },
            ["right_label"] = new Dictionary<string, string> {
                ["tr"] = "Sağ", ["en"] = "Right", ["sq"] = "Djathtas", ["mk"] = "Десно"
            },

            // ═══════════════════════════════════════
            // 11. EKSİK KEY'LER (Form1, AyarlarForm, EvyeEkleForm)
            // ═══════════════════════════════════════
            ["cnc_marble"] = new Dictionary<string, string> {
                ["tr"] = "CNC Mermer", ["en"] = "CNC Marble", ["sq"] = "CNC Mermer", ["mk"] = "CNC Мермер"
            },
            ["saw_label"] = new Dictionary<string, string> {
                ["tr"] = "Testere", ["en"] = "Saw", ["sq"] = "Sharrë", ["mk"] = "Пила"
            },
            ["milling_warn_radius"] = new Dictionary<string, string> {
                ["tr"] = "DİKKAT: Freze Modu KAPALI!\nRadiuslu evyeler köşe dönüşü yapılmadan (DİKDÖRTGEN) açılacaktır.",
                ["en"] = "WARNING: Milling Mode OFF!\nRadiused sinks will be cut as RECTANGLE without corner radius.",
                ["sq"] = "KUJDES: Modaliteti i Frezimit JOAKTIV!\nLavamanët me rreze do të priten si DREJTKËNDËSH pa rreze këndi.",
                ["mk"] = "ВНИМАНИЕ: Режимот за Глодање е ИСКЛУЧЕН!\nМијалниците со радиус ќе се сечат како ПРАВОАГОЛНИК без радиус."
            },
            ["and_sinks"] = new Dictionary<string, string> {
                ["tr"] = "ve {0} adet evye", ["en"] = "and {0} sink(s)",
                ["sq"] = "dhe {0} lavaman(ë)", ["mk"] = "и {0} мијалник(ци)"
            },
            ["no_sink"] = new Dictionary<string, string> {
                ["tr"] = "(Evye yok)", ["en"] = "(No sinks)", ["sq"] = "(Pa lavaman)", ["mk"] = "(Нема мијалник)"
            },

            // --- AyarlarForm Aliases ---
            ["machine_settings"] = new Dictionary<string, string> {
                ["tr"] = "Makine Ayarları", ["en"] = "Machine Settings",
                ["sq"] = "Cilësimet e Makinës", ["mk"] = "Поставки на Машина"
            },
            ["general_settings"] = new Dictionary<string, string> {
                ["tr"] = "Genel Ayarlar", ["en"] = "General Settings",
                ["sq"] = "Cilësimet e Përgjithshme", ["mk"] = "Општи Поставки"
            },
            ["kinematic_params"] = new Dictionary<string, string> {
                ["tr"] = "Kinematik Parametreler", ["en"] = "Kinematic Parameters",
                ["sq"] = "Parametrat Kinematikë", ["mk"] = "Кинематички Параметри"
            },
            ["calib_thickness"] = new Dictionary<string, string> {
                ["tr"] = "Kalib. Taş Kalınlığı", ["en"] = "Calib. Stone Thickness",
                ["sq"] = "Trashësia Kalib. e Gurit", ["mk"] = "Калибр. Дебелина на Камен"
            },
            ["calib_saw_diameter"] = new Dictionary<string, string> {
                ["tr"] = "Kalib. Testere Çapı", ["en"] = "Calib. Saw Diameter",
                ["sq"] = "Diametri Kalib. i Sharrës", ["mk"] = "Калибр. Дијаметар на Пила"
            },
            ["processing_speeds"] = new Dictionary<string, string> {
                ["tr"] = "İşleme Hızları", ["en"] = "Processing Speeds",
                ["sq"] = "Shpejtësitë e Procesimit", ["mk"] = "Брзини на Обработка"
            },
            ["feed_rate"] = new Dictionary<string, string> {
                ["tr"] = "İlerleme Hızı", ["en"] = "Feed Rate",
                ["sq"] = "Shpejtësia Ushqyese", ["mk"] = "Брзина на Храна"
            },
            ["position_settings"] = new Dictionary<string, string> {
                ["tr"] = "Pozisyon Ayarları", ["en"] = "Position Settings",
                ["sq"] = "Cilësimet e Pozicionit", ["mk"] = "Поставки за Позиција"
            },
            ["strip_gap"] = new Dictionary<string, string> {
                ["tr"] = "Bukmec Ara Tolerans", ["en"] = "Clamp Tolerance",
                ["sq"] = "Toleranca e Kapëses", ["mk"] = "Толеранција на Стега"
            },
            ["table_plunge"] = new Dictionary<string, string> {
                ["tr"] = "Tahtaya Dalma", ["en"] = "Board Plunge",
                ["sq"] = "Zhytja në Tabelë", ["mk"] = "Продор во Табла"
            },
            ["manual_z_setting"] = new Dictionary<string, string> {
                ["tr"] = "Manuel Yatık Z Ayarı", ["en"] = "Manual Tilted Z Setting",
                ["sq"] = "Cilësimi Manual Z i Pjerrët", ["mk"] = "Мануелно Наклонето Z Поставување"
            },
            ["z_auto_off_warning"] = new Dictionary<string, string> {
                ["tr"] = "⚠ DİKKAT: Bu değer girilirse otomatik Z hesaplaması devre dışı kalır!",
                ["en"] = "⚠ WARNING: If set, automatic Z calculation will be disabled!",
                ["sq"] = "⚠ KUJDES: Nëse vendoset, llogaritja automatike Z do të çaktivizohet!",
                ["mk"] = "⚠ ВНИМАНИЕ: Ако се постави, автоматската Z пресметка ќе биде исклучена!"
            },
            ["calibration"] = new Dictionary<string, string> {
                ["tr"] = "Kalibrasyon", ["en"] = "Calibration", ["sq"] = "Kalibrim", ["mk"] = "Калибрација"
            },
            ["pivot_calc_initial"] = new Dictionary<string, string> {
                ["tr"] = "Pivot Hesaplayıcı - SADECE İLK KURULUMDA",
                ["en"] = "Pivot Calculator - FIRST SETUP ONLY",
                ["sq"] = "Llogaritësi i Pivotit - VETËM INSTALIMI I PARË",
                ["mk"] = "Пивот Калкулатор - САМО ПРИ ПРВО ИНСТАЛИРАЊЕ"
            },
            ["pivot_initial_warning"] = new Dictionary<string, string> {
                ["tr"] = "⚠ BU İŞLEM SADECE MAKİNE İLK KURULURKEN VEYA MOTOR SÖKÜLDÜĞÜNDE YAPILIR!\nTestere değişiminde bu hesaplamayı YAPMAYIN!",
                ["en"] = "⚠ THIS OPERATION IS ONLY FOR FIRST MACHINE SETUP OR WHEN MOTOR IS REMOVED!\nDo NOT perform this when changing saw blade!",
                ["sq"] = "⚠ KY VEPRIM BËHET VETËM GJATË INSTALIMIT TË PARË TË MAKINËS OSE KUR HIQET MOTORI!\nMos e bëni kur ndërroni diskun e sharrës!",
                ["mk"] = "⚠ ОВАА ОПЕРАЦИЈА Е САМО ПРИ ПРВО ИНСТАЛИРАЊЕ НА МАШИНАТА ИЛИ КОГА СЕ ВАДИ МОТОРОТ!\nНЕ правете го ова при замена на пила!"
            },
            ["calc_pivot_btn"] = new Dictionary<string, string> {
                ["tr"] = "PIVOT HESAPLA", ["en"] = "CALCULATE PIVOT",
                ["sq"] = "LLOGARIT PIVOTIN", ["mk"] = "ПРЕСМЕТАЈ ПИВОТ"
            },
            ["saved_inner_offset"] = new Dictionary<string, string> {
                ["tr"] = "Kayıtlı İç Ofset", ["en"] = "Saved Inner Offset",
                ["sq"] = "Offseti i Ruajtur", ["mk"] = "Зачуван Внатрешен Офсет"
            },
            ["calc_offset_btn"] = new Dictionary<string, string> {
                ["tr"] = "İÇ OFSET HESAPLA", ["en"] = "CALCULATE INNER OFFSET",
                ["sq"] = "LLOGARIT OFFSETIN", ["mk"] = "ПРЕСМЕТАЈ ВНАТРЕШЕН ОФСЕТ"
            },
            ["head_system"] = new Dictionary<string, string> {
                ["tr"] = "Kafa Sistemi", ["en"] = "Head System",
                ["sq"] = "Sistemi i Kokës", ["mk"] = "Систем на Глава"
            },
            ["angle_axis_type"] = new Dictionary<string, string> {
                ["tr"] = "Açı Ekseni Tipi", ["en"] = "Angle Axis Type",
                ["sq"] = "Lloji i Boshtit të Këndit", ["mk"] = "Тип на Оска за Агол"
            },
            ["servo_motor_axis"] = new Dictionary<string, string> {
                ["tr"] = "Servo Motorlu Açı Ekseni (A) Kullan",
                ["en"] = "Use Servo Motor Angle Axis (A)",
                ["sq"] = "Përdor Boshtin e Këndit me Servomotor (A)",
                ["mk"] = "Користи Серво Мотор Оска за Агол (A)"
            },
            ["seconds"] = new Dictionary<string, string> {
                ["tr"] = "sn", ["en"] = "sec", ["sq"] = "sek", ["mk"] = "сек"
            },
            ["m_code_defs"] = new Dictionary<string, string> {
                ["tr"] = "M Kod Tanımlamaları", ["en"] = "M Code Definitions",
                ["sq"] = "Përkufizimet e Kodit M", ["mk"] = "Дефиниции на М Код"
            },
            ["milling_tab"] = new Dictionary<string, string> {
                ["tr"] = "Freze", ["en"] = "Milling", ["sq"] = "Frezim", ["mk"] = "Глодање"
            },
            ["x_offset"] = new Dictionary<string, string> {
                ["tr"] = "X Ofseti", ["en"] = "X Offset", ["sq"] = "Offseti X", ["mk"] = "X Офсет"
            },
            ["y_offset"] = new Dictionary<string, string> {
                ["tr"] = "Y Ofseti", ["en"] = "Y Offset", ["sq"] = "Offseti Y", ["mk"] = "Y Офсет"
            },
            ["mill_feed_rate"] = new Dictionary<string, string> {
                ["tr"] = "Freze İlerleme Hızı", ["en"] = "Milling Feed Rate",
                ["sq"] = "Shpejtësia Ushqyese e Frezimit", ["mk"] = "Брзина на Храна за Глодање"
            },
            ["mill_plunge_rate"] = new Dictionary<string, string> {
                ["tr"] = "Freze Dalma Hızı", ["en"] = "Milling Plunge Rate",
                ["sq"] = "Shpejtësia e Zhytjes së Frezimit", ["mk"] = "Брзина на Продор за Глодање"
            },
            ["mill_spindle"] = new Dictionary<string, string> {
                ["tr"] = "Freze Devri", ["en"] = "Milling RPM",
                ["sq"] = "RPM e Frezimit", ["mk"] = "Вртежи за Глодање"
            },
            ["tolerances_tab"] = new Dictionary<string, string> {
                ["tr"] = "Toleranslar", ["en"] = "Tolerances", ["sq"] = "Tolerancat", ["mk"] = "Толеранции"
            },
            ["z_diff"] = new Dictionary<string, string> {
                ["tr"] = "Z Farkı", ["en"] = "Z Difference", ["sq"] = "Ndryshimi Z", ["mk"] = "Z Разлика"
            },
            ["offset_diff"] = new Dictionary<string, string> {
                ["tr"] = "Kaçıklık Farkı", ["en"] = "Offset Difference",
                ["sq"] = "Ndryshimi i Devijimit", ["mk"] = "Разлика на Девијација"
            },
            ["angled_c_tol"] = new Dictionary<string, string> {
                ["tr"] = "Açılı C Tolerans", ["en"] = "Angled C Tolerance",
                ["sq"] = "Toleranca C me Kënd", ["mk"] = "Аголна C Толеранција"
            },
            ["straight_c_tol"] = new Dictionary<string, string> {
                ["tr"] = "Düz C Tolerans", ["en"] = "Straight C Tolerance",
                ["sq"] = "Toleranca C e Drejtë", ["mk"] = "Рамна C Толеранција"
            },
            ["export_done"] = new Dictionary<string, string> {
                ["tr"] = "Export Başarılı", ["en"] = "Export Successful",
                ["sq"] = "Eksportimi i Suksesshëm", ["mk"] = "Извозот Успешен"
            },
            ["import_done"] = new Dictionary<string, string> {
                ["tr"] = "Import Başarılı", ["en"] = "Import Successful",
                ["sq"] = "Importimi i Suksesshëm", ["mk"] = "Увозот Успешен"
            },
            ["file_load_error"] = new Dictionary<string, string> {
                ["tr"] = "Dosya yüklenirken hata: ", ["en"] = "Error loading file: ",
                ["sq"] = "Gabim gjatë ngarkimit të skedarit: ", ["mk"] = "Грешка при вчитување датотека: "
            },
            ["critical_warning"] = new Dictionary<string, string> {
                ["tr"] = "Kritik Uyarı", ["en"] = "Critical Warning",
                ["sq"] = "Paralajmërim Kritik", ["mk"] = "Критично Предупредување"
            },
            ["enter_z_dik_val"] = new Dictionary<string, string> {
                ["tr"] = "Dik Z giriniz.", ["en"] = "Enter Vertical Z.",
                ["sq"] = "Vendosni Z Vertikal.", ["mk"] = "Внесете Вертикално Z."
            },
            ["offset_result"] = new Dictionary<string, string> {
                ["tr"] = "Fiziksel Hesaplanan İç Ofset:\nTestere Çapı: {0} mm\nTaş Kalınlığı: {1} mm\nDalma Miktarı: {2} mm\n\nSonuç: {3:F2} mm",
                ["en"] = "Physically Calculated Inner Offset:\nSaw Diameter: {0} mm\nStone Thickness: {1} mm\nPlunge Amount: {2} mm\n\nResult: {3:F2} mm",
                ["sq"] = "Offseti i Brendshëm i Llogaritur Fizikisht:\nDiametri i Sharrës: {0} mm\nTrashësia e Gurit: {1} mm\nSasia e Zhytjes: {2} mm\n\nRezultati: {3:F2} mm",
                ["mk"] = "Физички Пресметан Внатрешен Офсет:\nДијаметар на Пила: {0} мм\nДебелина на Камен: {1} мм\nКоличина на Продор: {2} мм\n\nРезултат: {3:F2} мм"
            },
            ["offset_calc_result"] = new Dictionary<string, string> {
                ["tr"] = "Kusursuz Ofset Sonucu", ["en"] = "Perfect Offset Result",
                ["sq"] = "Rezultati i Përsosur i Offsetit", ["mk"] = "Перфектен Резултат на Офсет"
            },

            // ═══════════════════════════════════════
            // 12. MOTOR MERKEZ KOMPANZASYONU
            // ═══════════════════════════════════════
            ["motor_center_tab"] = new Dictionary<string, string> {
                ["tr"] = "Motor Merkez", ["en"] = "Motor Center",
                ["sq"] = "Qendra e Motorit", ["mk"] = "Центар на Мотор"
            },
            ["motor_center_title"] = new Dictionary<string, string> {
                ["tr"] = "Motor Merkez Kompanzasyonu", ["en"] = "Motor Center Compensation",
                ["sq"] = "Kompensimi i Qendrës së Motorit", ["mk"] = "Компензација на Центарот на Моторот"
            },
            ["motor_center_desc"] = new Dictionary<string, string> {
                ["tr"] = "Motor tam merkeze oturmadığında, kafa 180° veya 90° döndüğünde kesim çizgisi kayar.\nBu farkı kapatmak için aşağıdaki değerleri girin.",
                ["en"] = "When the motor is not perfectly centered, the cut line shifts when the head rotates 180° or 90°.\nEnter the values below to compensate for this offset.",
                ["sq"] = "Kur motori nuk është i përqendruar mirë, linja e prerjes zhvendoset kur koka rrotullohet 180° ose 90°.\nVendosni vlerat më poshtë për të kompensuar.",
                ["mk"] = "Кога моторот не е совршено центриран, линијата на сечење се поместува при ротација од 180° или 90°.\nВнесете вредности подолу за компензација."
            },
            ["offset_180_label"] = new Dictionary<string, string> {
                ["tr"] = "+180° Kompanzasyon", ["en"] = "+180° Compensation",
                ["sq"] = "Kompensimi +180°", ["mk"] = "Компензација +180°"
            },
            ["offset_90_label"] = new Dictionary<string, string> {
                ["tr"] = "+90° Kompanzasyon", ["en"] = "+90° Compensation",
                ["sq"] = "Kompensimi +90°", ["mk"] = "Компензација +90°"
            },
            ["offset_180_info"] = new Dictionary<string, string> {
                ["tr"] = "💡 +180°: (−) değer = aşağı öteleme  |  (+) değer = yukarı öteleme",
                ["en"] = "💡 +180°: (−) value = shift down  |  (+) value = shift up",
                ["sq"] = "💡 +180°: (−) vlerë = zhvendosje poshtë  |  (+) vlerë = zhvendosje lart",
                ["mk"] = "💡 +180°: (−) вредност = поместување надолу  |  (+) вредност = поместување нагоре"
            },
            ["offset_90_info"] = new Dictionary<string, string> {
                ["tr"] = "💡 +90°: (+) değer = sağa öteleme  |  (−) değer = sola öteleme",
                ["en"] = "💡 +90°: (+) value = shift right  |  (−) value = shift left",
                ["sq"] = "💡 +90°: (+) vlerë = zhvendosje djathtas  |  (−) vlerë = zhvendosje majtas",
                ["mk"] = "💡 +90°: (+) вредност = поместување десно  |  (−) вредност = поместување лево"
            },
            ["motor_center_warning"] = new Dictionary<string, string> {
                ["tr"] = "⚠ Bu değerler tüm kesim operasyonlarında otomatik uygulanır.\nÖnce test kesimi yaparak doğrulayın!",
                ["en"] = "⚠ These values are automatically applied to all cutting operations.\nVerify with a test cut first!",
                ["sq"] = "⚠ Këto vlera aplikohen automatikisht në të gjitha operacionet e prerjes.\nVerifikoni me një prerje testuese fillimisht!",
                ["mk"] = "⚠ Овие вредности автоматски се применуваат на сите операции за сечење.\nПроверете со тест сечење прво!"
            },

            // ═══════════════════════════════════════
            // 13. REFERANS NOKTASI
            // ═══════════════════════════════════════
            ["ref_point_title"] = new Dictionary<string, string> {
                ["tr"] = "Koordinat Referans Noktası", ["en"] = "Coordinate Reference Point",
                ["sq"] = "Pika e Referencës së Koordinatave", ["mk"] = "Референтна Точка на Координати"
            },
            ["ref_point_desc"] = new Dictionary<string, string> {
                ["tr"] = "Kesim koordinatlarının başlangıç noktasını belirler.\nSol-Üst: Mevcut sistem (arka-sol köşe referans)\nSol-Alt: Yeni sistem (ön-sol köşe referans, X+Y+)",
                ["en"] = "Determines the origin point for cutting coordinates.\nTop-Left: Current system (back-left corner reference)\nBottom-Left: New system (front-left corner reference, X+Y+)",
                ["sq"] = "Përcakton pikën e origjinës për koordinatat e prerjes.\nLart-Majtas: Sistemi aktual (referenca këndi i pasmë-majtas)\nPoshtë-Majtas: Sistemi i ri (referenca këndi i përparmë-majtas, X+Y+)",
                ["mk"] = "Ја одредува почетната точка за координатите на сечење.\nГоре-Лево: Тековен систем (референца заден-лев агол)\nДолу-Лево: Нов систем (референца преден-лев агол, X+Y+)"
            },
            ["ref_sol_ust"] = new Dictionary<string, string> {
                ["tr"] = "Sol-Üst (Arka-Sol) — Mevcut", ["en"] = "Top-Left (Back-Left) — Current",
                ["sq"] = "Lart-Majtas (Mbrapa-Majtas) — Aktual", ["mk"] = "Горе-Лево (Назад-Лево) — Тековен"
            },
            ["ref_sol_alt"] = new Dictionary<string, string> {
                ["tr"] = "Sol-Alt (Ön-Sol) — X+ Y+", ["en"] = "Bottom-Left (Front-Left) — X+ Y+",
                ["sq"] = "Poshtë-Majtas (Përpara-Majtas) — X+ Y+", ["mk"] = "Долу-Лево (Напред-Лево) — X+ Y+"
            },
            ["ref_warning"] = new Dictionary<string, string> {
                ["tr"] = "⚠ Referans noktası değiştirildiğinde makine sıfır noktası da fiziksel olarak değiştirilmelidir!",
                ["en"] = "⚠ When reference point is changed, the machine zero point must also be physically changed!",
                ["sq"] = "⚠ Kur ndryshon pika e referencës, pika zero e makinës duhet gjithashtu të ndryshojë fizikisht!",
                ["mk"] = "⚠ Кога се менува референтната точка, нултата точка на машината мора физички да се промени!"
            },

            // ═══════════════════════════════════════
            // 14. KAMERA SİSTEMİ
            // ═══════════════════════════════════════
            ["camera_btn"] = new Dictionary<string, string> {
                ["tr"] = "📷 Kamera", ["en"] = "📷 Camera", ["sq"] = "📷 Kamera", ["mk"] = "📷 Камера"
            },
            ["camera_capture"] = new Dictionary<string, string> {
                ["tr"] = "📸 ÇEK", ["en"] = "📸 CAPTURE", ["sq"] = "📸 KAPE", ["mk"] = "📸 СНИМИ"
            },
            ["camera_clear"] = new Dictionary<string, string> {
                ["tr"] = "Mevcut fotoğrafı silip yeniden çekmek ister misiniz",
                ["en"] = "Do you want to clear the current photo and retake",
                ["sq"] = "Dëshironi të fshini foton aktuale dhe të ribëni",
                ["mk"] = "Дали сакате да ја избришете тековната фотографија и да повторите"
            },
            ["camera_not_found"] = new Dictionary<string, string> {
                ["tr"] = "Kamera bulunamadı!", ["en"] = "Camera not found!",
                ["sq"] = "Kamera nuk u gjet!", ["mk"] = "Камерата не е пронајдена!"
            },
            ["stone_select_corners"] = new Dictionary<string, string> {
                ["tr"] = "Taş Köşe Seçimi", ["en"] = "Stone Corner Selection",
                ["sq"] = "Zgjedhja e Këndit të Gurit", ["mk"] = "Избор на Агол на Камен"
            },
            ["stone_click_corner"] = new Dictionary<string, string> {
                ["tr"] = "Taş köşesini tıklayın:", ["en"] = "Click stone corner:",
                ["sq"] = "Klikoni këndin e gurit:", ["mk"] = "Кликнете агол на камен:"
            },
            ["remaining"] = new Dictionary<string, string> {
                ["tr"] = "kaldı", ["en"] = "remaining", ["sq"] = "mbetur", ["mk"] = "останува"
            },
            ["stone_selection_done"] = new Dictionary<string, string> {
                ["tr"] = "✅ 4 köşe seçildi! Devam ediliyor...",
                ["en"] = "✅ 4 corners selected! Continuing...",
                ["sq"] = "✅ 4 kënde u zgjodhën! Duke vazhduar...",
                ["mk"] = "✅ 4 агли избрани! Се продолжува..."
            },
            ["reset"] = new Dictionary<string, string> {
                ["tr"] = "Sıfırla", ["en"] = "Reset", ["sq"] = "Rivendos", ["mk"] = "Ресетирај"
            },
            ["stone_size_title"] = new Dictionary<string, string> {
                ["tr"] = "Taş Boyutu Girin (mm)", ["en"] = "Enter Stone Size (mm)",
                ["sq"] = "Vendosni Madhësinë e Gurit (mm)", ["mk"] = "Внесете Големина на Камен (мм)"
            },
            ["stone_width_mm"] = new Dictionary<string, string> {
                ["tr"] = "Taş Eni (mm):", ["en"] = "Stone Width (mm):",
                ["sq"] = "Gjerësia e Gurit (mm):", ["mk"] = "Ширина на Камен (мм):"
            },
            ["stone_height_mm"] = new Dictionary<string, string> {
                ["tr"] = "Taş Boyu (mm):", ["en"] = "Stone Height (mm):",
                ["sq"] = "Gjatësia e Gurit (mm):", ["mk"] = "Должина на Камен (мм):"
            },
            ["invalid_size"] = new Dictionary<string, string> {
                ["tr"] = "Geçersiz boyut!", ["en"] = "Invalid size!",
                ["sq"] = "Madhësi e pavlefshme!", ["mk"] = "Невалидна големина!"
            },
            ["stone_crop_failed"] = new Dictionary<string, string> {
                ["tr"] = "Taş kırpılamadı!", ["en"] = "Stone crop failed!",
                ["sq"] = "Prerja e gurit dështoi!", ["mk"] = "Отсекувањето на каменот не успеа!"
            },
            ["spindle_stop_wait"] = new Dictionary<string, string> {
                ["tr"] = "Spindle Durma Beklemesi", ["en"] = "Spindle Stop Wait",
                ["sq"] = "Pritja e Ndalimit të Spindlit", ["mk"] = "Чекање за запирање на вретеното"
            },
            ["milling_system_type"] = new Dictionary<string, string> {
                ["tr"] = "Freze Sistemi / Montaj Tipi", ["en"] = "Milling System / Mounting Type",
                ["sq"] = "Lloji i Sistemit të Frezimit", ["mk"] = "Тип на систем за глодање"
            },
            ["milling_side_pneumatic"] = new Dictionary<string, string> {
                ["tr"] = "Yandan Pnömatik Çıkan Spindle", ["en"] = "Side Pneumatic Spindle",
                ["sq"] = "Spindle Pneumatik Anësor", ["mk"] = "Странично пневматско вретено"
            },
            ["milling_saw_shaft"] = new Dictionary<string, string> {
                ["tr"] = "Testere Milinde (Kafadan A-90 Yatmalı)", ["en"] = "On Saw Shaft (Head A-90 Tilt)",
                ["sq"] = "Në Boshtin e Sharrës (Me anim Koke A-90)", ["mk"] = "На оската на пилата (со навалување A-90)"
            },
            ["mill_safety_distance"] = new Dictionary<string, string> {
                ["tr"] = "Freze Güvenlik Mesafesi (Z)", ["en"] = "Milling Safety Distance (Z)",
                ["sq"] = "Distanca e Sigurisë së Frezimit (Z)", ["mk"] = "Безбедносно растојание за глодање (Z)"
            },
        };
    }
}
