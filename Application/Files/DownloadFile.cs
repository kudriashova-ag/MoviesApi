namespace MoviesApi.Application.Files;

/// <param name="Content">Потік з байтами файлу.</param>
/// <param name="ContentType">MIME-тип, наприклад "application/pdf".</param>
/// <param name="FileName">Ім'я, з яким браузер збереже файл.</param>
public sealed record DownloadFile(Stream Content, string ContentType, string FileName);