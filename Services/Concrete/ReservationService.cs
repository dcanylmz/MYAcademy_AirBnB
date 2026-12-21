using AutoMapper;
using Microsoft.Extensions.Localization;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Dtos.Common;
using MYAcademy_AirBnB.Dtos.ReservationDtos;
using MYAcademy_AirBnB.Entities;
using MYAcademy_AirBnB.Enums;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    // Rezervasyon iş kuralları burada toplanır:
    //  • tarih doğrulaması (çıkış > giriş, aktif rezervasyon geçmişte başlayamaz)
    //  • kapasite doğrulaması
    //  • çakışma kontrolü (iptaller hariç)
    //  • gece sayısına göre ücret hesabı
    //  • geçmiş fiyatın korunması (gecelik fiyat rezervasyon anında kopyalanır)
    public class ReservationService : IReservationService
    {
        public const int MaxNights = 90;

        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IEmailService _emailService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IMapper _mapper;
        private readonly ILogger<ReservationService> _logger;

        public ReservationService(MongoContext context, IEmailService emailService,
            IStringLocalizer<SharedResource> localizer, IMapper mapper, ILogger<ReservationService> logger)
        {
            _reservationCollection = context.Reservations;
            _houseCollection = context.Houses;
            _appUserCollection = context.AppUsers;
            _districtCollection = context.Districts;
            _emailService = emailService;
            _localizer = localizer;
            _mapper = mapper;
            _logger = logger;
        }

        // Tarihler "gün" olarak saklanır: saat bilgisi atılır, UTC gece yarısı olarak kaydedilir.
        public static DateTime ToDay(DateTime value) => DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
        private static DateTime Today => ToDay(DateTime.Now);

        private static bool IsActiveStatus(ReservationStatus s) => s != ReservationStatus.Canceled;

        // ------------------------------------------------------------------
        // Listeleme: Reservation → House (+District) + AppUser  (İLİŞKİLİ SORGU)
        // ------------------------------------------------------------------
        public async Task<List<ResultReservationDto>> GetAllWithDetailsAsync(ReservationFilterDto? filter = null)
        {
            filter ??= new ReservationFilterDto();
            var fb = Builders<Reservation>.Filter;
            var query = fb.Empty;
            if (filter.Status.HasValue) query &= fb.Eq(x => x.Status, filter.Status.Value);
            if (filter.PaymentStatus.HasValue) query &= fb.Eq(x => x.PaymentStatus, filter.PaymentStatus.Value);
            if (IdHelper.IsValid(filter.HouseId)) query &= fb.Eq(x => x.HouseId, filter.HouseId);
            if (filter.From.HasValue) query &= fb.Gt(x => x.CheckOutDate, ToDay(filter.From.Value));
            if (filter.To.HasValue) query &= fb.Lt(x => x.CheckInDate, ToDay(filter.To.Value).AddDays(1));

            var reservations = await _reservationCollection.Find(query).SortByDescending(x => x.CheckInDate).ToListAsync();
            var values = await EnrichAsync(reservations);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var q = filter.Search.Trim().ToLowerInvariant();
                values = values.Where(x =>
                        x.CustomerName.ToLowerInvariant().Contains(q) ||
                        (x.CustomerEmail ?? "").ToLowerInvariant().Contains(q) ||
                        x.HouseTitle.ToLowerInvariant().Contains(q) ||
                        x.DistrictName.ToLowerInvariant().Contains(q) ||
                        x.ReservationId.ToLowerInvariant().EndsWith(q))
                    .ToList();
            }
            return values;
        }

        private async Task<List<ResultReservationDto>> EnrichAsync(List<Reservation> reservations)
        {
            var houseIds = IdHelper.ValidDistinct(reservations.Select(x => x.HouseId));
            var userIds = IdHelper.ValidDistinct(reservations.Select(x => x.AppUserId));

            var houses = await _houseCollection.Find(x => houseIds.Contains(x.HouseId))
                .Project(h => new { h.HouseId, h.Title, h.TitleTranslations, h.DistrictId, h.ImageUrl })
                .ToListAsync();
            var districtIds = IdHelper.ValidDistinct(houses.Select(x => x.DistrictId));
            var districts = await _districtCollection.Find(x => districtIds.Contains(x.DistrictId)).ToListAsync();
            var users = await _appUserCollection.Find(x => userIds.Contains(x.AppUserId)).ToListAsync();

            var houseDict = houses.ToDictionary(x => x.HouseId);
            var districtDict = districts.ToDictionary(x => x.DistrictId, x => x.NameTranslations.Localize(x.DistrictName));
            var userDict = users.ToDictionary(x => x.AppUserId);

            var values = _mapper.Map<List<ResultReservationDto>>(reservations);
            foreach (var item in values)
            {
                var house = houseDict.GetValueOrDefault(item.HouseId ?? "");
                item.HouseTitle = house == null ? _localizer["Bilinmeyen konaklama"] : house.TitleTranslations.Localize(house.Title);
                item.HouseImageUrl = house?.ImageUrl;
                item.DistrictName = house == null ? "—" : districtDict.GetValueOrDefault(house.DistrictId ?? "", "—");

                var user = userDict.GetValueOrDefault(item.AppUserId ?? "");
                item.CustomerName = user == null ? _localizer["Bilinmeyen müşteri"] : $"{user.FirstName} {user.LastName}";
                item.CustomerEmail = user?.Email;
                item.CustomerCountry = user?.Country;
            }
            return values;
        }

        public async Task<ResultReservationDto?> GetDetailAsync(string id)
        {
            if (!IdHelper.IsValid(id)) return null;
            var reservation = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();
            if (reservation == null) return null;
            return (await EnrichAsync(new List<Reservation> { reservation })).First();
        }

        public async Task<GetByIdReservationDto?> GetByIdAsync(string id)
        {
            if (!IdHelper.IsValid(id)) return null;
            var value = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();
            return value == null ? null : _mapper.Map<GetByIdReservationDto>(value);
        }

        public async Task<List<ResultReservationDto>> GetByUserAsync(string appUserId)
        {
            var reservations = await _reservationCollection.Find(x => x.AppUserId == appUserId)
                .SortByDescending(x => x.CheckInDate).ToListAsync();
            return await EnrichAsync(reservations);
        }

        // ------------------------------------------------------------------
        // Oluşturma / Güncelleme (iş kuralları)
        // ------------------------------------------------------------------
        public async Task<OperationResult> CreateAsync(CreateReservationDto dto, bool allowInactiveHouse = true)
        {
            var house = IdHelper.IsValid(dto.HouseId)
                ? await _houseCollection.Find(x => x.HouseId == dto.HouseId).FirstOrDefaultAsync()
                : null;

            var result = await ValidateAsync(house, dto.AppUserId, dto.CheckInDate, dto.CheckOutDate,
                dto.GuestCount, dto.Status, excludeReservationId: null, isNew: true, allowInactiveHouse);
            if (!result.Succeeded) return result;

            var checkIn = ToDay(dto.CheckInDate);
            var checkOut = ToDay(dto.CheckOutDate);
            var nights = (checkOut - checkIn).Days;

            var reservation = new Reservation
            {
                HouseId = house!.HouseId,
                AppUserId = dto.AppUserId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                GuestCount = dto.GuestCount,
                // GEÇMİŞ FİYATIN KORUNMASI: o anki gecelik fiyat rezervasyona kopyalanır.
                // Ev fiyatı sonradan değişse de bu rezervasyonun tutarı değişmez.
                PricePerNight = house.PricePerNight,
                TotalPrice = nights * house.PricePerNight,
                Status = dto.Status,
                PaymentStatus = dto.PaymentStatus,
                CreatedDate = DateTime.UtcNow
            };
            await _reservationCollection.InsertOneAsync(reservation);

            if (reservation.Status == ReservationStatus.Confirmed)
                await TrySendConfirmationAsync(reservation.ReservationId);

            return OperationResult.Success(reservation.ReservationId);
        }

        public async Task<OperationResult> UpdateAsync(UpdateReservationDto dto)
        {
            var existing = IdHelper.IsValid(dto.ReservationId)
                ? await _reservationCollection.Find(x => x.ReservationId == dto.ReservationId).FirstOrDefaultAsync()
                : null;
            if (existing == null) return OperationResult.Fail(_localizer["Rezervasyon bulunamadı."]);

            var house = IdHelper.IsValid(dto.HouseId)
                ? await _houseCollection.Find(x => x.HouseId == dto.HouseId).FirstOrDefaultAsync()
                : null;

            var datesChanged = ToDay(dto.CheckInDate) != existing.CheckInDate || ToDay(dto.CheckOutDate) != existing.CheckOutDate;
            var result = await ValidateAsync(house, dto.AppUserId, dto.CheckInDate, dto.CheckOutDate,
                dto.GuestCount, dto.Status, existing.ReservationId, isNew: datesChanged, allowInactiveHouse: true);
            if (!result.Succeeded) return result;

            var checkIn = ToDay(dto.CheckInDate);
            var checkOut = ToDay(dto.CheckOutDate);
            var nights = (checkOut - checkIn).Days;

            // Ev değişmediyse rezervasyon anındaki fiyat korunur; ev değiştiyse yeni evin güncel fiyatı alınır.
            var pricePerNight = existing.HouseId == house!.HouseId ? existing.PricePerNight : house.PricePerNight;
            var wasConfirmed = existing.Status == ReservationStatus.Confirmed;

            existing.HouseId = house.HouseId;
            existing.AppUserId = dto.AppUserId;
            existing.CheckInDate = checkIn;
            existing.CheckOutDate = checkOut;
            existing.GuestCount = dto.GuestCount;
            existing.PricePerNight = pricePerNight;
            existing.TotalPrice = nights * pricePerNight;
            existing.Status = dto.Status;
            existing.PaymentStatus = NormalizePayment(dto.Status, dto.PaymentStatus);

            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == existing.ReservationId, existing);

            if (!wasConfirmed && existing.Status == ReservationStatus.Confirmed)
                await TrySendConfirmationAsync(existing.ReservationId);

            return OperationResult.Success(existing.ReservationId);
        }

        private async Task<OperationResult> ValidateAsync(House? house, string appUserId, DateTime checkInRaw, DateTime checkOutRaw,
            int guestCount, ReservationStatus status, string? excludeReservationId, bool isNew, bool allowInactiveHouse)
        {
            var result = new OperationResult();

            if (house == null)
            {
                result.Errors.Add(_localizer["Seçilen konaklama bulunamadı."]);
                return result;
            }
            if (!house.IsActive && !allowInactiveHouse)
                result.Errors.Add(_localizer["Bu konaklama şu anda yayında değil."]);

            var customer = IdHelper.IsValid(appUserId)
                ? await _appUserCollection.Find(x => x.AppUserId == appUserId).FirstOrDefaultAsync()
                : null;
            if (customer == null)
                result.Errors.Add(_localizer["Seçilen müşteri bulunamadı."]);
            else if (isNew && !customer.IsActive)
                result.Errors.Add(_localizer["Pasif müşteriler için yeni rezervasyon oluşturulamaz."]);

            var checkIn = ToDay(checkInRaw);
            var checkOut = ToDay(checkOutRaw);
            var nights = (checkOut - checkIn).Days;

            // 1) Tarih doğrulaması
            if (nights <= 0)
                result.Errors.Add(_localizer["Çıkış tarihi giriş tarihinden sonra olmalıdır."]);
            else if (nights > MaxNights)
                result.Errors.Add(_localizer["Bir rezervasyon en fazla {0} gece olabilir.", MaxNights]);

            if (isNew && (status == ReservationStatus.Pending || status == ReservationStatus.Confirmed) && checkIn < Today)
                result.Errors.Add(_localizer["Beklemede veya onaylı bir rezervasyonun giriş tarihi geçmişte olamaz."]);

            if (status == ReservationStatus.Completed && checkOut > Today)
                result.Errors.Add(_localizer["Çıkış tarihi gelmemiş bir rezervasyon tamamlandı olarak işaretlenemez."]);

            // 2) Kapasite doğrulaması
            if (guestCount < 1)
                result.Errors.Add(_localizer["Kişi sayısı en az 1 olmalıdır."]);
            else if (guestCount > house.GuestCapacity)
                result.Errors.Add(_localizer["Kişi sayısı konaklamanın kapasitesini ({0} kişi) aşıyor.", house.GuestCapacity]);

            // 3) Çakışma kontrolü — iptal edilen rezervasyonlar hesaba katılmaz
            if (nights > 0 && IsActiveStatus(status))
            {
                var conflict = await FindConflictAsync(house.HouseId, checkIn, checkOut, excludeReservationId);
                if (conflict != null)
                    result.Errors.Add(_localizer["Seçilen tarihlerde bu konaklamanın başka bir rezervasyonu var ({0} – {1}).",
                        conflict.CheckInDate.ToString("dd.MM.yyyy"), conflict.CheckOutDate.ToString("dd.MM.yyyy")]);
            }
            return result;
        }

        // İki aralık çakışır ⇔ mevcut.Giriş < yeni.Çıkış VE mevcut.Çıkış > yeni.Giriş
        // (Çıkış günü, bir sonraki misafirin giriş günü olabilir.)
        private async Task<Reservation?> FindConflictAsync(string houseId, DateTime checkIn, DateTime checkOut, string? excludeReservationId)
        {
            var fb = Builders<Reservation>.Filter;
            var filter = fb.Eq(x => x.HouseId, houseId)
                         & fb.Ne(x => x.Status, ReservationStatus.Canceled)
                         & fb.Lt(x => x.CheckInDate, checkOut)
                         & fb.Gt(x => x.CheckOutDate, checkIn);
            if (!string.IsNullOrEmpty(excludeReservationId))
                filter &= fb.Ne(x => x.ReservationId, excludeReservationId);
            return await _reservationCollection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<bool> IsAvailableAsync(string houseId, DateTime checkIn, DateTime checkOut, string? excludeReservationId = null)
            => await FindConflictAsync(houseId, ToDay(checkIn), ToDay(checkOut), excludeReservationId) == null;

        // Tarih bazlı ücret hesabı
        public async Task<PriceQuoteDto> GetQuoteAsync(string houseId, DateTime checkIn, DateTime checkOut, int guests, string? excludeReservationId = null)
        {
            var quote = new PriceQuoteDto();
            var house = IdHelper.IsValid(houseId)
                ? await _houseCollection.Find(x => x.HouseId == houseId).FirstOrDefaultAsync()
                : null;
            if (house == null)
            {
                quote.Errors.Add(_localizer["Seçilen konaklama bulunamadı."]);
                return quote;
            }

            var inDay = ToDay(checkIn);
            var outDay = ToDay(checkOut);
            quote.Nights = (outDay - inDay).Days;
            quote.PricePerNight = house.PricePerNight;

            if (quote.Nights <= 0) quote.Errors.Add(_localizer["Çıkış tarihi giriş tarihinden sonra olmalıdır."]);
            else if (quote.Nights > MaxNights) quote.Errors.Add(_localizer["Bir rezervasyon en fazla {0} gece olabilir.", MaxNights]);
            // Düzenlenen mevcut bir kayıtta geçmiş tarih olabilir (ör. tamamlanmış konaklama)
            if (excludeReservationId == null && inDay < Today) quote.Errors.Add(_localizer["Giriş tarihi geçmiş bir tarih olamaz."]);
            if (guests > house.GuestCapacity) quote.Errors.Add(_localizer["Kişi sayısı konaklamanın kapasitesini ({0} kişi) aşıyor.", house.GuestCapacity]);

            quote.IsValid = quote.Errors.Count == 0;
            if (quote.Nights > 0)
            {
                quote.TotalPrice = quote.Nights * house.PricePerNight;
                quote.IsAvailable = await IsAvailableAsync(houseId, inDay, outDay, excludeReservationId);
                if (!quote.IsAvailable) quote.Errors.Add(_localizer["Seçilen tarihler dolu. Lütfen başka tarihler deneyin."]);
            }
            return quote;
        }

        // Ziyaretçi takvimi için: gelecekteki dolu tarih aralıkları (iptaller hariç)
        public async Task<List<(DateTime CheckIn, DateTime CheckOut)>> GetBookedRangesAsync(string houseId)
        {
            var today = Today;
            var values = await _reservationCollection
                .Find(x => x.HouseId == houseId && x.Status != ReservationStatus.Canceled && x.CheckOutDate > today)
                .SortBy(x => x.CheckInDate)
                .Project(x => new { x.CheckInDate, x.CheckOutDate })
                .ToListAsync();
            return values.Select(x => (x.CheckInDate, x.CheckOutDate)).ToList();
        }

        // ------------------------------------------------------------------
        // Durum yönetimi: Beklemede → Onaylandı → Tamamlandı / İptal
        // Sadece değişen alanlar güncellenir (UpdateOne + $set)
        // ------------------------------------------------------------------
        public async Task<OperationResult> ChangeStatusAsync(string id, ReservationStatus status)
        {
            var reservation = IdHelper.IsValid(id)
                ? await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync()
                : null;
            if (reservation == null) return OperationResult.Fail(_localizer["Rezervasyon bulunamadı."]);
            if (reservation.Status == status) return OperationResult.Success(id);

            if (status == ReservationStatus.Completed && reservation.CheckOutDate > Today)
                return OperationResult.Fail(_localizer["Çıkış tarihi gelmemiş bir rezervasyon tamamlandı olarak işaretlenemez."]);

            // İptalden geri alınırken tarihler başkası tarafından alınmış olabilir
            if (reservation.Status == ReservationStatus.Canceled && IsActiveStatus(status))
            {
                var conflict = await FindConflictAsync(reservation.HouseId, reservation.CheckInDate, reservation.CheckOutDate, reservation.ReservationId);
                if (conflict != null)
                    return OperationResult.Fail(_localizer["Seçilen tarihlerde bu konaklamanın başka bir rezervasyonu var ({0} – {1}).",
                        conflict.CheckInDate.ToString("dd.MM.yyyy"), conflict.CheckOutDate.ToString("dd.MM.yyyy")]);
            }

            var payment = NormalizePayment(status, reservation.PaymentStatus);
            await _reservationCollection.UpdateOneAsync(x => x.ReservationId == id,
                Builders<Reservation>.Update.Set(x => x.Status, status).Set(x => x.PaymentStatus, payment));

            if (status == ReservationStatus.Confirmed)
                await TrySendConfirmationAsync(id);

            return OperationResult.Success(id);
        }

        public async Task ChangePaymentStatusAsync(string id, PaymentStatus paymentStatus)
        {
            await _reservationCollection.UpdateOneAsync(x => x.ReservationId == id,
                Builders<Reservation>.Update.Set(x => x.PaymentStatus, paymentStatus));
        }

        // Ödenmiş bir rezervasyon iptal edilirse iade edilmiş sayılır; tamamlanan konaklama ödenmiş sayılır.
        private static PaymentStatus NormalizePayment(ReservationStatus status, PaymentStatus current)
        {
            if (status == ReservationStatus.Canceled && current == PaymentStatus.Paid) return PaymentStatus.Refunded;
            if (status == ReservationStatus.Completed && current == PaymentStatus.Unpaid) return PaymentStatus.Paid;
            if (status != ReservationStatus.Canceled && current == PaymentStatus.Refunded) return PaymentStatus.Unpaid;
            return current;
        }

        public async Task DeleteAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(x => x.ReservationId == id);
        }

        // ------------------------------------------------------------------
        // Takvim
        // ------------------------------------------------------------------
        public async Task<List<ResultReservationDto>> GetInRangeAsync(DateTime from, DateTime to)
        {
            var start = ToDay(from);
            var end = ToDay(to);
            var reservations = await _reservationCollection
                .Find(x => x.CheckInDate <= end && x.CheckOutDate >= start)
                .SortBy(x => x.CheckInDate)
                .ToListAsync();
            return await EnrichAsync(reservations);
        }

        // Yaklaşan 7 gün: girişi veya çıkışı bu aralıkta olan aktif rezervasyonlar
        public async Task<List<ResultReservationDto>> GetUpcomingAsync(int days = 7)
        {
            var start = Today;
            var end = start.AddDays(days);
            var reservations = await _reservationCollection
                .Find(x => x.Status != ReservationStatus.Canceled &&
                           ((x.CheckInDate >= start && x.CheckInDate <= end) || (x.CheckOutDate >= start && x.CheckOutDate <= end)))
                .SortBy(x => x.CheckInDate)
                .ToListAsync();
            return await EnrichAsync(reservations);
        }

        public async Task<long> CountPendingAsync()
            => await _reservationCollection.CountDocumentsAsync(x => x.Status == ReservationStatus.Pending);

        private async Task TrySendConfirmationAsync(string reservationId)
        {
            // E-posta hatası rezervasyon işlemini bozmamalı
            try
            {
                var detail = await GetDetailAsync(reservationId);
                if (detail != null && !string.IsNullOrWhiteSpace(detail.CustomerEmail))
                    await _emailService.SendReservationConfirmationAsync(detail);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Onay e-postası gönderilemedi. Rezervasyon: {Id}", reservationId);
            }
        }
    }
}
