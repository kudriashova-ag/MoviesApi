using System.Diagnostics;
using System.Reflection;
using AutoMapper;
using MoviesApi.Application.Movies;
using MoviesApi.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MoviesApi.Infrastructure.Persistence;
using MoviesApi.Application.Files;
using MoviesApi.Infrastructure.Files;
using MoviesApi.Infrastructure.Movies;
using FluentValidation;
using System.Globalization;
using MoviesApi.Application.Movies.Validators;
using MoviesApi.Application.Genres;
using MoviesApi.Infrastructure.Genres;
using MoviesApi.Infractructure.Demo;

var builder = WebApplication.CreateBuilder(args);

// впровадження залежностей DI (dependency injection)
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Movies API",
        Version = "v1",
        Description = "Навчальний API для роботи з фільмами"
    });

    options.SwaggerDoc("v2", new()
    {
        Title = "Movies API",
        Version = "v2",
        Description = "Друга версія API для роботи з фільмами"
    });

     // документ містить усі ендпоинти своєї групи
    options.DocInclusionPredicate((docName, apiDesc) => 
        apiDesc.GroupName == docName || apiDesc.GroupName == null
    );


    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Реєструємо AutoMapper
builder.Services.AddAutoMapper(typeof(MovieProfile));

// підключення до БД
var connectionString = builder.Configuration.GetConnectionString("MoviesDb")
    ?? throw new InvalidOperationException("Не знайдено рядок підключення 'MoviesDb' в appsettings.json.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));



builder.Services.AddScoped<IMovieService, EfMovieService>();
builder.Services.AddScoped<IMovieFileService, EfMovieFileService>();
builder.Services.AddScoped<IMovieCastService, EfMovieCastService>();
builder.Services.AddScoped<IGenreService, EfGenreService>();

// FluentValidator
builder.Services.AddValidatorsFromAssemblyContaining<SetCastRoleDtoValidator>();
ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("uk");


// Один клас Operation — три реєстрації з різним життєвим циклом.
builder.Services.AddTransient<ITransientOperation, Operation>();   // новий об'єкт КОЖНОГО разу, коли його просять
builder.Services.AddScoped<IScopedOperation, Operation>();         // один об'єкт на ОДИН HTTP-запит
builder.Services.AddSingleton<ISingletonOperation, Operation>();   // один об'єкт на ВЕСЬ час роботи застосунку
// ⚠️ Спробуйте замінити AddTransient на AddSingleton у рядку нижче: застосунок не запуститься —
// «Cannot consume scoped service 'IScopedOperation' from singleton 'OperationReporter'».
builder.Services.AddTransient<OperationReporter>();


var publicRoot = Path.Combine(builder.Environment.WebRootPath, "uploads"); // "wwwroot/uploads"
var privateRoot = Path.Combine(builder.Environment.ContentRootPath, "storage"); // "storage"
builder.Services.AddSingleton<IFileStorageService>(new LocalFileStorageService(publicRoot, privateRoot));



builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        // instance — «на який запит це відповідь»: метод і шлях.
        ctx.ProblemDetails.Instance = $"{ctx.HttpContext.Request.Method} {ctx.HttpContext.Request.Path}";
        // correlationId — той самий номер, що в заголовку X-Correlation-Id і в логах (CorrelationIdMiddleware).
        ctx.ProblemDetails.Extensions["correlationId"] = ctx.HttpContext.TraceIdentifier;
    };
});


var app = builder.Build();

// глобальна обробка помилок для 409 та 500 помилок
app.UseExceptionHandler();
// Якщо 4xx/5xx помилки без тіла, то то тіло отримує ProblemDetails
app.UseStatusCodePages();

// конвеєр обробки запитів (middleware pipeline)
if (app.Environment.IsDevelopment())
{
    // перевіряємо маппінги на помилки
    app.Services.GetRequiredService<IMapper>().ConfigurationProvider.AssertConfigurationIsValid();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "v2");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseStaticFiles();
app.MapControllers();


app.Run();
