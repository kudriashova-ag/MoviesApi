using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MoviesApi.Web.Errors;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetails,
        ILogger<GlobalExceptionHandler> logger,
        IHostEnvironment environment)
    {
        _problemDetails = problemDetails;
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // Який виняток → який статус. Усе, чого не знаємо, — 500.
        var (status, title, detail) = exception switch
        {
            // База відхилила зміну: зовнішній ключ (жанр видалили між перевіркою і INSERT),
            // унікальний індекс (два однакові жанри одночасно), Restrict… Клієнт може повторити запит.
            // 🔎 Веб-шар знає тип з EF Core — це допустимо: Program.cs і так «бачить» усі шари.
            DbUpdateException => (StatusCodes.Status409Conflict,
                "Конфлікт даних.",
                "Зміни не збережено: дані конфліктують з іншими записами. Оновіть дані й повторіть запит."),
            _ => (StatusCodes.Status500InternalServerError,
                "Сталася помилка на сервері.",
                "Спробуйте пізніше. Якщо помилка повториться, передайте correlationId в підтримку.")
        };

        // Лог — для нас: повний виняток зі стеком. Відповідь — для клієнта: без подробиць.
        if (status >= 500)
            _logger.LogError(exception, "Необроблений виняток під час {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        else
            _logger.LogWarning(exception, "Конфлікт даних під час {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);

        var problem = new ProblemDetails { Status = status, Title = title, Detail = detail };

        // ⚠️ Текст винятку — лише в Development. На сервері він може розкрити назви таблиць,
        // фрагменти SQL чи шляхи до файлів — подарунок для зловмисника.
        if (_environment.IsDevelopment())
            problem.Extensions["exception"] = $"{exception.GetType().Name}: {exception.Message}";

        httpContext.Response.StatusCode = status;

        // TryWriteAsync пише тіло через той самий сервіс, що й решта помилок —
        // тож тут спрацює і CustomizeProblemDetails з Program.cs (correlationId, instance).
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }
}