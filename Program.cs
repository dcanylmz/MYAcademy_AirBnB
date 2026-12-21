using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.Extensions.WebEncoders;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MongoDB.Driver;
using MYAcademy_AirBnB.Data;
using MYAcademy_AirBnB.Infrastructure;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;
using MYAcademy_AirBnB.Services.Concrete;
using MYAcademy_AirBnB.Settings;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// Ayarlar (appsettings.json + user-secrets)
// ---------------------------------------------------------------------
builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDbSettings"));
builder.Services.Configure<AiSettings>(builder.Configuration.GetSection("AiSettings"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<SeedSettings>(builder.Configuration.GetSection("SeedSettings"));

// ---------------------------------------------------------------------
// MongoDB: client uygulama boyunca TEK nesne (Singleton). Client kendi içinde
// bağlantı havuzu tutar; servisler hazır IMongoDatabase alır.
// ---------------------------------------------------------------------
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDBSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});
builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDBSettings>>().Value;
    return sp.GetRequiredService<IMongoClient>().GetDatabase(settings.DatabaseName);
});

builder.Services.AddSingleton<MongoContext>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// ---------------------------------------------------------------------
// Servisler (Dependency Injection)
// ---------------------------------------------------------------------
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IAppUserService, AppUserService>();
builder.Services.AddScoped<IHouseService, HouseService>();
builder.Services.AddScoped<IDistrictService, DistrictService>();
builder.Services.AddScoped<IAmenityService, AmenityService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IStayService, StayService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<DataSeeder>();

// AI servisi ayrı yönetilir; HttpClient fabrikası üzerinden Gemini'ye bağlanır
builder.Services.AddHttpClient<IAiService, GeminiAiService>((sp, client) =>
{
    var ai = sp.GetRequiredService<IOptions<AiSettings>>().Value;
    client.Timeout = TimeSpan.FromSeconds(Math.Clamp(ai.TimeoutSeconds, 5, 120));
});

// ---------------------------------------------------------------------
// Çoklu dil: tr (varsayılan), en, de. Seçim cookie'de saklanır.
// ---------------------------------------------------------------------
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

var supportedCultures = new[] { "tr", "en", "de" }.Select(c => new CultureInfo(c)).ToList();
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("tr");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    // Önce ?culture=.. sonra cookie, en son tarayıcı dili
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new QueryStringRequestCultureProvider(),
        new CookieRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider()
    };
});

// Türkçe/Almanca karakterler HTML'de &#x131; gibi kodlanmasın
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// ---------------------------------------------------------------------
// Admin yetkilendirmesi: Cookie Authentication.
// Varsayılan olarak TÜM controller'lar giriş ister; ziyaretçi sayfaları [AllowAnonymous] ile açılır.
// ---------------------------------------------------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "Stayora.Admin";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Model binding'in kendi hata mesajları (ör. sayı alanına harf yazılması) da seçili dile çevrilsin
builder.Services.AddOptions<MvcOptions>().Configure<IStringLocalizerFactory>((options, factory) =>
{
    var l = factory.Create(typeof(SharedResource));
    var m = options.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => l["Bu alan zorunludur."]);
    m.SetMissingBindRequiredValueAccessor(field => l["{0} için bir değer girilmelidir.", field]);
    m.SetAttemptedValueIsInvalidAccessor((value, field) => l["'{0}' değeri {1} için geçerli değil.", value, field]);
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(value => l["'{0}' değeri geçerli değil.", value]);
    m.SetUnknownValueIsInvalidAccessor(field => l["Girilen değer {0} için geçerli değil.", field]);
    m.SetNonPropertyUnknownValueIsInvalidAccessor(() => l["Girilen değer geçerli değil."]);
    m.SetValueIsInvalidAccessor(value => l["'{0}' değeri geçerli değil.", value]);
    m.SetValueMustBeANumberAccessor(field => l["{0} bir sayı olmalıdır.", field]);
    m.SetNonPropertyValueMustBeANumberAccessor(() => l["Bu alan bir sayı olmalıdır."]);
});

builder.Services.AddControllersWithViews(options =>
    {
        // Sadece [Required] yazılan alanlar zorunlu olsun (nullable olmayan string'ler otomatik zorunlu sayılmasın)
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        // Ondalık sayılar "." ile de doğru okunsun (koordinatlar, fiyat)
        options.ModelBinderProviders.Insert(0, new InvariantNumberModelBinderProvider());
        var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        options.Filters.Add(new AuthorizeFilter(policy));
    })
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
    {
        // DTO'lardaki [Display] ve doğrulama mesajları da SharedResource'tan çevrilir
        options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(SharedResource));
    });

var app = builder.Build();

// ---------------------------------------------------------------------
// Başlangıç: index'ler ve (veritabanı boşsa) örnek veri
// MongoDB çalışmıyorsa uygulama yine açılır, hata loglanır.
// ---------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
        await seeder.EnsureIndexesAsync();
        await seeder.SeedAsync();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Başlangıç verisi hazırlanamadı. MongoDB çalışıyor mu? ({Message})", ex.Message);
    }
}

// ---------------------------------------------------------------------
// Global hata yönetimi
// ---------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");

app.UseHttpsRedirection();
app.UseRequestLocalization(app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
