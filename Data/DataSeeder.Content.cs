using MYAcademy_AirBnB.Entities;

namespace MYAcademy_AirBnB.Data
{
    // Örnek verinin içeriği (İstanbul). Türkçe asıl alanlarda, İngilizce/Almanca çeviriler sözlüklerde.
    public partial class DataSeeder
    {
        // ------------------------------------------------------------------ Kategoriler (6)
        private static List<Category> BuildCategories() => new()
        {
            new() { CategoryName = "Şehir Dairesi", Icon = "city",
                Description = "Şehrin kalbinde, ulaşımı kolay modern daireler.",
                NameTranslations = Tr("City Apartment", "Stadtwohnung"),
                DescriptionTranslations = Tr("Modern apartments in the heart of the city with easy transport.", "Moderne Wohnungen im Herzen der Stadt mit guter Anbindung.") },
            new() { CategoryName = "Tarihi Ev", Icon = "historic",
                Description = "Restore edilmiş, karakteri korunmuş tarihi yapılar.",
                NameTranslations = Tr("Historic House", "Historisches Haus"),
                DescriptionTranslations = Tr("Restored historic buildings full of character.", "Restaurierte historische Gebäude mit viel Charakter.") },
            new() { CategoryName = "Boğaz Manzaralı", Icon = "lake",
                Description = "Boğaz'a nazır, deniz manzaralı konaklamalar.",
                NameTranslations = Tr("Bosphorus View", "Bosporusblick"),
                DescriptionTranslations = Tr("Stays overlooking the Bosphorus with sea views.", "Unterkünfte mit Blick auf den Bosporus.") },
            new() { CategoryName = "Lüks Villa", Icon = "luxury",
                Description = "Geniş, özel ve üst düzey konforlu villalar.",
                NameTranslations = Tr("Luxury Villa", "Luxusvilla"),
                DescriptionTranslations = Tr("Spacious, private villas with premium comfort.", "Großzügige, private Villen mit erstklassigem Komfort.") },
            new() { CategoryName = "Loft & Stüdyo", Icon = "home",
                Description = "Tek kişi ve çiftler için şık, kompakt alanlar.",
                NameTranslations = Tr("Loft & Studio", "Loft & Studio"),
                DescriptionTranslations = Tr("Stylish, compact spaces for solo travellers and couples.", "Stilvolle, kompakte Räume für Alleinreisende und Paare.") },
            new() { CategoryName = "Aile Evi", Icon = "family",
                Description = "Kalabalık aileler ve gruplar için ferah evler.",
                NameTranslations = Tr("Family Home", "Familienhaus"),
                DescriptionTranslations = Tr("Roomy homes for big families and groups.", "Geräumige Häuser für große Familien und Gruppen.") }
        };

        // ------------------------------------------------------------------ Bölgeler (8)
        private static List<District> BuildDistricts() => new()
        {
            new() { DistrictName = "Beyoğlu", Latitude = 41.0335, Longitude = 28.9770, IsShowcase = true, ImageUrl = Img("beyoglu", 900, 600),
                Description = "İstiklal Caddesi, Galata Kulesi ve canlı gece hayatıyla şehrin kültür merkezi.",
                NameTranslations = Tr("Beyoğlu", "Beyoğlu"),
                DescriptionTranslations = Tr("The cultural heart of the city with İstiklal Avenue, Galata Tower and lively nightlife.", "Das kulturelle Herz der Stadt mit der İstiklal-Straße, dem Galataturm und lebhaftem Nachtleben.") },
            new() { DistrictName = "Kadıköy", Latitude = 40.9905, Longitude = 29.0290, IsShowcase = true, ImageUrl = Img("kadikoy", 900, 600),
                Description = "Moda sahili, çarşısı ve kafeleriyle Anadolu yakasının en hareketli semti.",
                NameTranslations = Tr("Kadıköy", "Kadıköy"),
                DescriptionTranslations = Tr("The liveliest district on the Asian side, with Moda seafront, its market and cafés.", "Der lebendigste Stadtteil auf der asiatischen Seite mit der Moda-Promenade, Markt und Cafés.") },
            new() { DistrictName = "Beşiktaş", Latitude = 41.0430, Longitude = 29.0070, IsShowcase = true, ImageUrl = Img("besiktas", 900, 600),
                Description = "Dolmabahçe Sarayı, Ortaköy ve Boğaz kıyısında genç ve enerjik bir semt.",
                NameTranslations = Tr("Beşiktaş", "Beşiktaş"),
                DescriptionTranslations = Tr("A young, energetic district on the Bosphorus with Dolmabahçe Palace and Ortaköy.", "Ein junger, energiegeladener Stadtteil am Bosporus mit dem Dolmabahçe-Palast und Ortaköy.") },
            new() { DistrictName = "Sultanahmet", Latitude = 41.0055, Longitude = 28.9768, IsShowcase = true, ImageUrl = Img("sultanahmet", 900, 600),
                Description = "Ayasofya, Sultanahmet Camii ve Topkapı Sarayı'na yürüme mesafesinde tarihi yarımada.",
                NameTranslations = Tr("Sultanahmet", "Sultanahmet"),
                DescriptionTranslations = Tr("The historic peninsula within walking distance of Hagia Sophia, the Blue Mosque and Topkapı Palace.", "Die historische Halbinsel in Gehweite zur Hagia Sophia, Blauen Moschee und zum Topkapı-Palast.") },
            new() { DistrictName = "Üsküdar", Latitude = 41.0260, Longitude = 29.0150, IsShowcase = false, ImageUrl = Img("uskudar", 900, 600),
                Description = "Kız Kulesi manzarası ve sakin sahil yürüyüşleriyle huzurlu bir semt.",
                NameTranslations = Tr("Üsküdar", "Üsküdar"),
                DescriptionTranslations = Tr("A peaceful district with Maiden's Tower views and calm seaside walks.", "Ein ruhiger Stadtteil mit Blick auf den Leanderturm und entspannten Uferspaziergängen.") },
            new() { DistrictName = "Sarıyer", Latitude = 41.1680, Longitude = 29.0570, IsShowcase = false, ImageUrl = Img("sariyer", 900, 600),
                Description = "Boğaz köyleri, korular ve balık restoranlarıyla şehrin yeşil kuzeyi.",
                NameTranslations = Tr("Sarıyer", "Sarıyer"),
                DescriptionTranslations = Tr("The green north of the city with Bosphorus villages, woods and fish restaurants.", "Der grüne Norden der Stadt mit Bosporusdörfern, Wäldern und Fischrestaurants.") },
            new() { DistrictName = "Nişantaşı", Latitude = 41.0520, Longitude = 28.9940, IsShowcase = false, ImageUrl = Img("nisantasi", 900, 600),
                Description = "Butik mağazaları, şık restoranları ve tarihi apartmanlarıyla prestijli bir semt.",
                NameTranslations = Tr("Nişantaşı", "Nişantaşı"),
                DescriptionTranslations = Tr("A prestigious district with boutiques, chic restaurants and historic apartment buildings.", "Ein exklusiver Stadtteil mit Boutiquen, schicken Restaurants und historischen Wohnhäusern.") },
            new() { DistrictName = "Balat", Latitude = 41.0300, Longitude = 28.9480, IsShowcase = false, ImageUrl = Img("balat", 900, 600),
                Description = "Renkli evleri, antikacıları ve Haliç kıyısıyla fotoğrafçıların gözdesi.",
                NameTranslations = Tr("Balat", "Balat"),
                DescriptionTranslations = Tr("A photographers' favourite with colourful houses, antique shops and the Golden Horn shore.", "Ein Favorit für Fotografen mit bunten Häusern, Antiquitätenläden und dem Ufer des Goldenen Horns.") }
        };

        // ------------------------------------------------------------------ Olanaklar (12)
        private static List<Amenity> BuildAmenities() => new()
        {
            new() { AmenityName = "Wi-Fi", AmenityIcon = "wifi", NameTranslations = Tr("Wi-Fi", "WLAN") },
            new() { AmenityName = "Mutfak", AmenityIcon = "kitchen", NameTranslations = Tr("Kitchen", "Küche") },
            new() { AmenityName = "Otopark", AmenityIcon = "parking", NameTranslations = Tr("Parking", "Parkplatz") },
            new() { AmenityName = "Klima", AmenityIcon = "ac", NameTranslations = Tr("Air conditioning", "Klimaanlage") },
            new() { AmenityName = "Isıtma", AmenityIcon = "heating", NameTranslations = Tr("Heating", "Heizung") },
            new() { AmenityName = "Çamaşır makinesi", AmenityIcon = "washer", NameTranslations = Tr("Washing machine", "Waschmaschine") },
            new() { AmenityName = "Televizyon", AmenityIcon = "tv", NameTranslations = Tr("TV", "Fernseher") },
            new() { AmenityName = "Çalışma alanı", AmenityIcon = "workspace", NameTranslations = Tr("Workspace", "Arbeitsplatz") },
            new() { AmenityName = "Havuz", AmenityIcon = "pool", NameTranslations = Tr("Pool", "Pool") },
            new() { AmenityName = "Evcil hayvan dostu", AmenityIcon = "pets", NameTranslations = Tr("Pet friendly", "Haustierfreundlich") },
            new() { AmenityName = "Asansör", AmenityIcon = "elevator", NameTranslations = Tr("Elevator", "Aufzug") },
            new() { AmenityName = "Kahvaltı dahil", AmenityIcon = "breakfast", NameTranslations = Tr("Breakfast included", "Frühstück inklusive") }
        };

        // ------------------------------------------------------------------ Konaklamalar (25)
        private record HouseSeed(string Title, string TitleEn, string TitleDe, string District, string Category,
            decimal Price, int Guests, int Bedrooms, int Beds, int Baths, int M2, string Address,
            string[] Amenities, bool Featured, string Desc, string DescEn, string DescDe);

        private static readonly HouseSeed[] HouseSeeds =
        {
            new("Galata Kulesi Manzaralı Loft", "Loft with Galata Tower View", "Loft mit Blick auf den Galataturm", "Beyoğlu", "Loft & Stüdyo",
                3200, 2, 1, 1, 1, 55, "Şahkulu Mah. Serdar-ı Ekrem Sk.", new[] { "wifi", "kitchen", "ac", "heating", "workspace", "tv" }, true,
                "Galata Kulesi'ne bakan geniş pencereleriyle aydınlık bir loft. Karaköy'ün kafeleri ve İstiklal Caddesi birkaç dakika uzaklıkta.",
                "A bright loft with large windows facing Galata Tower. Karaköy's cafés and İstiklal Avenue are minutes away.",
                "Ein helles Loft mit großen Fenstern zum Galataturm. Die Cafés von Karaköy und die İstiklal-Straße sind nur Minuten entfernt."),
            new("Cihangir'de Teraslı Daire", "Cihangir Apartment with Terrace", "Wohnung mit Terrasse in Cihangir", "Beyoğlu", "Şehir Dairesi",
                3900, 4, 2, 2, 1, 95, "Firuzağa Mah. Akarsu Yokuşu", new[] { "wifi", "kitchen", "washer", "heating", "tv", "elevator" }, false,
                "Cihangir'in sakin sokaklarında, Boğaz'ı gören terasıyla iki yatak odalı ferah bir daire.",
                "A spacious two-bedroom flat on Cihangir's quiet streets with a terrace overlooking the Bosphorus.",
                "Eine geräumige Zweizimmerwohnung in den ruhigen Straßen von Cihangir mit Terrasse und Bosporusblick."),
            new("Pera'da Tarihi Apartman Dairesi", "Historic Pera Apartment", "Historische Wohnung in Pera", "Beyoğlu", "Tarihi Ev",
                3500, 3, 1, 2, 1, 80, "Asmalımescit Mah. Meşrutiyet Cd.", new[] { "wifi", "kitchen", "heating", "washer" }, false,
                "Yüksek tavanları ve özgün ahşap detaylarıyla 1900'lerden kalma bir Pera apartmanında konaklayın.",
                "Stay in a 1900s Pera building with high ceilings and original wooden details.",
                "Wohnen Sie in einem Pera-Gebäude aus den 1900ern mit hohen Decken und originalen Holzdetails."),
            new("Karaköy Sanat Stüdyosu", "Karaköy Art Studio", "Kunststudio in Karaköy", "Beyoğlu", "Loft & Stüdyo",
                2400, 2, 1, 1, 1, 40, "Kemankeş Mah. Mumhane Cd.", new[] { "wifi", "ac", "workspace", "kitchen" }, false,
                "Galeriler ve tasarım dükkanları arasında, yerel sanatçı eserleriyle döşenmiş kompakt bir stüdyo.",
                "A compact studio decorated with local artworks, surrounded by galleries and design shops.",
                "Ein kompaktes Studio mit Werken lokaler Künstler, umgeben von Galerien und Designläden."),
            new("Moda Sahiline Yürüme Mesafesinde Daire", "Flat Steps from Moda Seafront", "Wohnung nahe der Moda-Promenade", "Kadıköy", "Şehir Dairesi",
                2800, 4, 2, 3, 1, 90, "Caferağa Mah. Moda Cd.", new[] { "wifi", "kitchen", "washer", "heating", "tv", "pets" }, true,
                "Moda sahiline beş dakika yürüme mesafesinde, evcil hayvan dostu ve aileler için ideal bir daire.",
                "A pet-friendly flat five minutes' walk from Moda seafront, ideal for families.",
                "Eine haustierfreundliche Wohnung fünf Gehminuten von der Moda-Promenade, ideal für Familien."),
            new("Kadıköy Çarşı'da Modern Stüdyo", "Modern Studio in Kadıköy Market", "Modernes Studio am Kadıköy-Markt", "Kadıköy", "Loft & Stüdyo",
                1900, 2, 1, 1, 1, 38, "Osmanağa Mah. Güneşli Bahçe Sk.", new[] { "wifi", "ac", "kitchen", "workspace" }, false,
                "Çarşının renkli tezgahlarının hemen yanında, vapur iskelesine yakın modern bir stüdyo.",
                "A modern studio right next to the colourful market stalls, close to the ferry pier.",
                "Ein modernes Studio direkt neben den bunten Marktständen, nahe dem Fähranleger."),
            new("Fenerbahçe'de Bahçeli Aile Evi", "Family Home with Garden in Fenerbahçe", "Familienhaus mit Garten in Fenerbahçe", "Kadıköy", "Aile Evi",
                5200, 7, 3, 4, 2, 160, "Fenerbahçe Mah. Fener Kalamış Cd.", new[] { "wifi", "kitchen", "parking", "washer", "heating", "tv", "pets" }, false,
                "Çocuklar için güvenli bahçesi ve geniş salonuyla kalabalık aileler için ferah bir ev.",
                "A roomy home for large families with a safe garden for children and a spacious living room.",
                "Ein geräumiges Haus für große Familien mit sicherem Garten für Kinder und großem Wohnzimmer."),
            new("Yeldeğirmeni Tasarım Dairesi", "Yeldeğirmeni Design Flat", "Designwohnung in Yeldeğirmeni", "Kadıköy", "Şehir Dairesi",
                2500, 3, 1, 2, 1, 70, "Rasimpaşa Mah. Karakolhane Cd.", new[] { "wifi", "kitchen", "heating", "workspace", "washer" }, false,
                "Duvar resimleriyle ünlü Yeldeğirmeni'nde, iskandinav tarzı döşenmiş sakin bir daire.",
                "A calm Scandinavian-style flat in Yeldeğirmeni, famous for its murals.",
                "Eine ruhige Wohnung im skandinavischen Stil in Yeldeğirmeni, bekannt für seine Wandbilder."),
            new("Ortaköy'de Boğaz Manzaralı Daire", "Bosphorus View Flat in Ortaköy", "Wohnung mit Bosporusblick in Ortaköy", "Beşiktaş", "Boğaz Manzaralı",
                6800, 4, 2, 2, 2, 120, "Ortaköy Mah. Muallim Naci Cd.", new[] { "wifi", "kitchen", "ac", "heating", "tv", "elevator", "washer" }, true,
                "Salondan Boğaz Köprüsü'nü gören, Ortaköy Camii'ne yürüme mesafesinde şık bir daire.",
                "A stylish flat with Bosphorus Bridge views from the living room, walking distance to Ortaköy Mosque.",
                "Eine elegante Wohnung mit Blick auf die Bosporusbrücke, zu Fuß zur Ortaköy-Moschee."),
            new("Bebek Sahilinde Lüks Rezidans", "Luxury Residence on Bebek Shore", "Luxusresidenz am Ufer von Bebek", "Beşiktaş", "Boğaz Manzaralı",
                11500, 4, 2, 2, 2, 150, "Bebek Mah. Cevdet Paşa Cd.", new[] { "wifi", "kitchen", "ac", "parking", "elevator", "tv", "washer", "breakfast" }, true,
                "Bebek koyuna bakan, kahvaltı servisli ve otoparklı üst düzey bir rezidans dairesi.",
                "A high-end residence overlooking Bebek bay, with breakfast service and parking.",
                "Eine gehobene Residenz mit Blick auf die Bucht von Bebek, inklusive Frühstück und Parkplatz."),
            new("Beşiktaş Çarşı Stüdyosu", "Beşiktaş Market Studio", "Studio am Beşiktaş-Markt", "Beşiktaş", "Loft & Stüdyo",
                2100, 2, 1, 1, 1, 35, "Sinanpaşa Mah. Ihlamurdere Cd.", new[] { "wifi", "ac", "kitchen", "tv" }, false,
                "Çarşının hareketli sokaklarında, metro ve vapura çok yakın pratik bir stüdyo.",
                "A practical studio in the busy market streets, very close to metro and ferry.",
                "Ein praktisches Studio in den belebten Marktstraßen, nah an Metro und Fähre."),
            new("Arnavutköy'de Tarihi Yalı Katı", "Historic Waterside Mansion Floor in Arnavutköy", "Historische Yalı-Etage in Arnavutköy", "Beşiktaş", "Tarihi Ev",
                8900, 5, 2, 3, 2, 140, "Arnavutköy Mah. Bebek-Arnavutköy Cd.", new[] { "wifi", "kitchen", "heating", "tv", "washer" }, false,
                "Restore edilmiş ahşap bir yalının deniz kenarındaki katında, sabahları Boğaz'ın sesiyle uyanın.",
                "Wake up to the sound of the Bosphorus on the waterside floor of a restored wooden mansion.",
                "Erwachen Sie mit dem Rauschen des Bosporus in der Uferetage einer restaurierten Holzvilla."),
            new("Sultanahmet'te Osmanlı Konağı", "Ottoman Mansion in Sultanahmet", "Osmanisches Herrenhaus in Sultanahmet", "Sultanahmet", "Tarihi Ev",
                5400, 6, 3, 4, 2, 170, "Cankurtaran Mah. Akbıyık Cd.", new[] { "wifi", "kitchen", "heating", "ac", "breakfast", "tv" }, true,
                "Ayasofya'ya beş dakika mesafede, avlulu ve kahvaltı dahil restore bir Osmanlı konağı.",
                "A restored Ottoman mansion with a courtyard and breakfast, five minutes from Hagia Sophia.",
                "Ein restauriertes osmanisches Herrenhaus mit Innenhof und Frühstück, fünf Minuten von der Hagia Sophia."),
            new("Ayasofya Manzaralı Teras Daire", "Terrace Flat with Hagia Sophia View", "Terrassenwohnung mit Blick auf die Hagia Sophia", "Sultanahmet", "Şehir Dairesi",
                4300, 4, 2, 2, 1, 85, "Alemdar Mah. Divanyolu Cd.", new[] { "wifi", "kitchen", "ac", "heating", "tv" }, false,
                "Çatı terasından Ayasofya ve Marmara Denizi'ni gören, tarihi yarımadanın tam merkezinde bir daire.",
                "A flat in the very centre of the old city, with Hagia Sophia and Marmara Sea views from the roof terrace.",
                "Eine Wohnung im Zentrum der Altstadt mit Blick auf die Hagia Sophia und das Marmarameer von der Dachterrasse."),
            new("Kapalıçarşı Yakınında Butik Stüdyo", "Boutique Studio near the Grand Bazaar", "Boutique-Studio nahe dem Großen Basar", "Sultanahmet", "Loft & Stüdyo",
                2300, 2, 1, 1, 1, 32, "Mollafenari Mah. Gazi Sinan Paşa Sk.", new[] { "wifi", "ac", "breakfast" }, false,
                "Kapalıçarşı ve Mısır Çarşısı'na yürüyerek gidebileceğiniz, kahvaltı dahil butik bir stüdyo.",
                "A boutique studio with breakfast, walking distance to the Grand Bazaar and Spice Bazaar.",
                "Ein Boutique-Studio mit Frühstück, zu Fuß zum Großen Basar und Gewürzbasar."),
            new("Kuzguncuk'ta Ahşap Ev", "Wooden House in Kuzguncuk", "Holzhaus in Kuzguncuk", "Üsküdar", "Tarihi Ev",
                4100, 5, 2, 3, 1, 110, "Kuzguncuk Mah. İcadiye Cd.", new[] { "wifi", "kitchen", "heating", "washer", "pets" }, false,
                "Dizilere konu olan Kuzguncuk'un renkli sokaklarında, bahçeli iki katlı tarihi bir ahşap ev.",
                "A two-storey historic wooden house with a garden on Kuzguncuk's colourful streets.",
                "Ein zweistöckiges historisches Holzhaus mit Garten in den bunten Straßen von Kuzguncuk."),
            new("Kız Kulesi Manzaralı Sahil Dairesi", "Seaside Flat with Maiden's Tower View", "Wohnung am Meer mit Blick auf den Leanderturm", "Üsküdar", "Boğaz Manzaralı",
                4700, 4, 2, 2, 1, 100, "Salacak Mah. Harem Sahil Yolu", new[] { "wifi", "kitchen", "ac", "heating", "tv", "elevator" }, true,
                "Salacak sahilinde, gün batımında Kız Kulesi ve tarihi yarımadayı izleyebileceğiniz bir daire.",
                "A flat on Salacak shore where you can watch the Maiden's Tower and the old city at sunset.",
                "Eine Wohnung an der Küste von Salacak mit Blick auf Leanderturm und Altstadt bei Sonnenuntergang."),
            new("Çengelköy'de Aile Evi", "Family Home in Çengelköy", "Familienhaus in Çengelköy", "Üsküdar", "Aile Evi",
                4800, 8, 4, 5, 2, 180, "Çengelköy Mah. Çengelköy Cd.", new[] { "wifi", "kitchen", "parking", "washer", "heating", "tv" }, false,
                "Boğaz kıyısındaki köy havasında, dört yatak odalı ve otoparklı geniş bir aile evi.",
                "A large four-bedroom family home with parking in the village atmosphere of the Bosphorus shore.",
                "Ein großes Familienhaus mit vier Schlafzimmern und Parkplatz in dörflicher Atmosphäre am Bosporus."),
            new("Tarabya'da Havuzlu Villa", "Villa with Pool in Tarabya", "Villa mit Pool in Tarabya", "Sarıyer", "Lüks Villa",
                14500, 10, 5, 6, 4, 320, "Tarabya Mah. Haydar Aliyev Cd.", new[] { "wifi", "kitchen", "pool", "parking", "ac", "washer", "tv", "pets" }, true,
                "Özel havuzu, geniş bahçesi ve Boğaz manzarasıyla kalabalık gruplar için lüks bir villa.",
                "A luxury villa for large groups with a private pool, big garden and Bosphorus views.",
                "Eine Luxusvilla für große Gruppen mit privatem Pool, großem Garten und Bosporusblick."),
            new("Rumelihisarı'nda Boğaz Evi", "Bosphorus House in Rumelihisarı", "Bosporushaus in Rumelihisarı", "Sarıyer", "Boğaz Manzaralı",
                7600, 6, 3, 3, 2, 150, "Rumelihisarı Mah. Yahya Kemal Cd.", new[] { "wifi", "kitchen", "heating", "parking", "tv", "washer" }, false,
                "Hisar surlarının yanında, her odasından Boğaz görünen üç yatak odalı bir ev.",
                "A three-bedroom house next to the fortress walls, with Bosphorus views from every room.",
                "Ein Haus mit drei Schlafzimmern neben der Festungsmauer und Bosporusblick aus jedem Zimmer."),
            new("Belgrad Ormanı Kenarında Villa", "Villa by the Belgrad Forest", "Villa am Belgrader Wald", "Sarıyer", "Lüks Villa",
                9800, 8, 4, 5, 3, 260, "Bahçeköy Mah. Orman Yolu", new[] { "wifi", "kitchen", "pool", "parking", "heating", "pets", "washer" }, false,
                "Ormanın hemen yanında, doğa yürüyüşleri ve sessizlik arayanlar için havuzlu bir villa.",
                "A villa with a pool right by the forest, for those seeking nature walks and silence.",
                "Eine Villa mit Pool direkt am Wald für alle, die Natur und Ruhe suchen."),
            new("Nişantaşı'nda Şık Daire", "Chic Flat in Nişantaşı", "Schicke Wohnung in Nişantaşı", "Nişantaşı", "Şehir Dairesi",
                5600, 3, 1, 2, 1, 85, "Teşvikiye Mah. Abdi İpekçi Cd.", new[] { "wifi", "kitchen", "ac", "elevator", "tv", "workspace", "washer" }, true,
                "Abdi İpekçi Caddesi'nin butik mağazalarına adım mesafede, iş seyahatleri için ideal şık bir daire.",
                "A chic flat steps from the boutiques of Abdi İpekçi Avenue, ideal for business trips.",
                "Eine schicke Wohnung nur Schritte von den Boutiquen der Abdi-İpekçi-Straße, ideal für Geschäftsreisen."),
            new("Maçka Parkı Yanında Aile Dairesi", "Family Flat next to Maçka Park", "Familienwohnung am Maçka-Park", "Nişantaşı", "Aile Evi",
                6200, 6, 3, 4, 2, 140, "Teşvikiye Mah. Maçka Cd.", new[] { "wifi", "kitchen", "elevator", "washer", "heating", "tv", "parking" }, false,
                "Maçka Parkı'na bakan, çocuklu aileler için geniş ve güvenli bir daire.",
                "A spacious, safe flat overlooking Maçka Park for families with children.",
                "Eine geräumige, sichere Wohnung mit Blick auf den Maçka-Park für Familien mit Kindern."),
            new("Balat'ta Renkli Tarihi Ev", "Colourful Historic House in Balat", "Buntes historisches Haus in Balat", "Balat", "Tarihi Ev",
                2900, 4, 2, 2, 1, 90, "Balat Mah. Kiremit Cd.", new[] { "wifi", "kitchen", "heating", "washer" }, false,
                "Balat'ın ünlü renkli evlerinden birinde, antikacılar ve kahvecilerle çevrili otantik bir konaklama.",
                "An authentic stay in one of Balat's famous colourful houses, surrounded by antique shops and cafés.",
                "Ein authentischer Aufenthalt in einem der berühmten bunten Häuser von Balat, umgeben von Antiquitätenläden und Cafés."),
            new("Haliç Manzaralı Loft", "Golden Horn View Loft", "Loft mit Blick auf das Goldene Horn", "Balat", "Loft & Stüdyo",
                2600, 2, 1, 1, 1, 50, "Ayvansaray Mah. Abdülezelpaşa Cd.", new[] { "wifi", "kitchen", "ac", "workspace", "tv" }, false,
                "Haliç'e bakan endüstriyel tarzda bir loft; uzaktan çalışanlar için hızlı internet ve çalışma masası.",
                "An industrial-style loft overlooking the Golden Horn, with fast internet and a desk for remote workers.",
                "Ein Loft im Industriestil mit Blick auf das Goldene Horn, schnellem Internet und Schreibtisch für Remote-Arbeit.")
        };

        private static List<House> BuildHouses(List<Category> categories, List<District> districts, List<Amenity> amenities, Random random)
        {
            var categoryIds = categories.ToDictionary(x => x.CategoryName, x => x.CategoryId);
            var districtDict = districts.ToDictionary(x => x.DistrictName);
            var amenityIds = amenities.ToDictionary(x => x.AmenityIcon, x => x.AmenityId);

            var houses = new List<House>();
            for (int i = 0; i < HouseSeeds.Length; i++)
            {
                var s = HouseSeeds[i];
                var district = districtDict[s.District];
                houses.Add(new House
                {
                    Title = s.Title,
                    Description = s.Desc,
                    TitleTranslations = Tr(s.TitleEn, s.TitleDe),
                    DescriptionTranslations = Tr(s.DescEn, s.DescDe),
                    CategoryId = categoryIds[s.Category],
                    DistrictId = district.DistrictId,
                    Address = s.Address + ", " + s.District + ", İstanbul",
                    PricePerNight = s.Price,
                    GuestCapacity = s.Guests,
                    BedroomCount = s.Bedrooms,
                    BedCount = s.Beds,
                    BathroomCount = s.Baths,
                    SquareMeters = s.M2,
                    AmenityIds = s.Amenities.Select(a => amenityIds[a]).ToList(),
                    IsActive = true,
                    IsFeatured = s.Featured,
                    // Bölge merkezinin çevresinde küçük bir sapma ile konum
                    Latitude = Math.Round(district.Latitude + (random.NextDouble() - 0.5) * 0.012, 6),
                    Longitude = Math.Round(district.Longitude + (random.NextDouble() - 0.5) * 0.016, 6),
                    ImageUrl = Img($"house{i + 1}-a"),
                    Images = new List<string> { Img($"house{i + 1}-b"), Img($"house{i + 1}-c"), Img($"house{i + 1}-d") },
                    CreatedDate = DateTime.UtcNow.AddDays(-random.Next(200, 400))
                });
            }
            return houses;
        }

        // ------------------------------------------------------------------ Müşteriler (30)
        private static readonly (string First, string Last, string Country, string Phone)[] UserSeeds =
        {
            ("Ayşe", "Yılmaz", "Türkiye", "+90 532 410 22 18"), ("Mehmet", "Kaya", "Türkiye", "+90 533 287 64 03"),
            ("Zeynep", "Demir", "Türkiye", "+90 535 902 11 47"), ("Emre", "Şahin", "Türkiye", "+90 542 118 39 70"),
            ("Elif", "Çelik", "Türkiye", "+90 505 664 20 81"), ("Can", "Aydın", "Türkiye", "+90 536 771 08 52"),
            ("Selin", "Arslan", "Türkiye", "+90 532 509 87 16"), ("Burak", "Öztürk", "Türkiye", "+90 544 330 65 29"),
            ("Lukas", "Müller", "Almanya", "+49 151 2345 6789"), ("Anna", "Schmidt", "Almanya", "+49 160 9876 5432"),
            ("Jonas", "Weber", "Almanya", "+49 172 4455 6677"), ("Laura", "Fischer", "Almanya", "+49 157 3322 1100"),
            ("Oliver", "Smith", "Birleşik Krallık", "+44 7700 900123"), ("Emily", "Johnson", "Birleşik Krallık", "+44 7700 900456"),
            ("James", "Brown", "ABD", "+1 212 555 0147"), ("Sophia", "Miller", "ABD", "+1 415 555 0193"),
            ("Camille", "Dubois", "Fransa", "+33 6 12 34 56 78"), ("Hugo", "Laurent", "Fransa", "+33 6 98 76 54 32"),
            ("Giulia", "Rossi", "İtalya", "+39 347 123 4567"), ("Marco", "Bianchi", "İtalya", "+39 333 765 4321"),
            ("Sofía", "García", "İspanya", "+34 612 345 678"), ("Daan", "de Vries", "Hollanda", "+31 6 1234 5678"),
            ("Emma", "Jansen", "Hollanda", "+31 6 8765 4321"), ("Ahmed", "Al-Farsi", "BAE", "+971 50 123 4567"),
            ("Layla", "Hassan", "Katar", "+974 3312 4455"), ("Yuki", "Tanaka", "Japonya", "+81 90 1234 5678"),
            ("Nikolai", "Petrov", "Bulgaristan", "+359 88 123 4567"), ("Elena", "Popescu", "Romanya", "+40 721 234 567"),
            ("Murat", "Koç", "Türkiye", "+90 539 445 78 21"), ("Deniz", "Erdoğan", "Türkiye", "+90 530 226 93 47")
        };

        private static List<AppUser> BuildUsers(Random random)
        {
            var users = new List<AppUser>();
            foreach (var (first, last, country, phone) in UserSeeds)
            {
                var email = $"{Ascii(first)}.{Ascii(last)}@example.com".Replace(" ", "").ToLowerInvariant();
                users.Add(new AppUser
                {
                    FirstName = first,
                    LastName = last,
                    Email = email,
                    Country = country,
                    PhoneNumber = phone,
                    ProfileImageUrl = "",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow.AddDays(-random.Next(3, 420))
                });
            }
            users[^1].IsActive = false;   // bir pasif müşteri örneği
            return users;
        }

        private static string Ascii(string text) => text
            .Replace("ı", "i").Replace("İ", "I").Replace("ş", "s").Replace("Ş", "S").Replace("ğ", "g").Replace("Ğ", "G")
            .Replace("ü", "u").Replace("Ü", "U").Replace("ö", "o").Replace("Ö", "O").Replace("ç", "c").Replace("Ç", "C")
            .Replace("í", "i").Replace("é", "e").Replace("-", "");

        // ------------------------------------------------------------------ Yorum metinleri
        private static readonly string[] FiveStar =
        {
            "Harika bir konum, ev fotoğraflardakinden bile güzeldi. Ev sahibi çok ilgiliydi, kesinlikle tekrar geleceğiz.",
            "Tertemiz, ferah ve çok konforlu. Manzara inanılmazdı, sabah kahvemizi terasta içtik.",
            "Her şey eksiksizdi: mutfak donanımlı, yataklar rahat, internet hızlıydı. Teşekkürler!",
            "Ailecek kaldık, çocuklar için çok uygundu. Bölge güvenli ve her yere yürüme mesafesinde.",
            "Absolutely wonderful stay. Spotless apartment, great location and very responsive host.",
            "The view was breathtaking and the check-in was super easy. Highly recommended!",
            "Tarihi dokusu korunmuş, çok karakterli bir ev. İstanbul'u gerçekten yaşadık.",
            "Fiyatına göre çok iyi bir konaklamaydı, temizlik ve iletişim mükemmeldi."
        };

        private static readonly string[] FourStar =
        {
            "Konum ve ev çok güzeldi, sadece akşamları sokak biraz gürültülü olabiliyor.",
            "Genel olarak çok memnun kaldık. Mutfakta birkaç eksik malzeme vardı ama sorun olmadı.",
            "Great place and very clean. Wi-Fi was a bit slow in the bedroom but otherwise perfect.",
            "Ev rahat ve temizdi, giriş biraz gecikti ama ev sahibi hemen ilgilendi.",
            "Manzara harikaydı, banyo biraz küçük ama yine de keyifli bir konaklamaydı.",
            "Nice flat in a lively area. Stairs were steep with luggage, otherwise lovely."
        };

        private static readonly string[] ThreeStar =
        {
            "Konum iyi ama ev ilan fotoğraflarına göre daha eski görünüyordu.",
            "Fena değildi; klima düzgün çalışmadı ve havlular yetersizdi.",
            "Average stay. The location is great but the apartment needs some maintenance.",
            "Temizlik daha iyi olabilirdi, ev sahibiyle iletişim ise iyiydi."
        };

        private static readonly string[] TwoStar =
        {
            "Gece çok gürültülüydü, uyumakta zorlandık. Sıcak su da sık sık kesildi.",
            "Ev beklediğimizden küçüktü ve temizlik yetersizdi.",
            "Check-in took over an hour and the heating did not work properly."
        };

        private static readonly string[] OneStar =
        {
            "Ev kirliydi ve ilandaki olanakların bir kısmı yoktu. Memnun kalmadık.",
            "Very disappointing: dirty bathroom and no response from the host for hours."
        };
    }
}
