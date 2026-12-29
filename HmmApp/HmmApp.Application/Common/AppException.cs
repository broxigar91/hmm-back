namespace HmmApp.Application.Common;

public sealed class AppException : Exception
{
    public AppException(
        int statusCode,
        string code,
        string title,
        string detail,
        IDictionary<string, string[]>? errors = null)
        : base(detail)
    {
        StatusCode = statusCode;
        Code = code;
        Title = title;
        Detail = detail;
        Errors = errors;
    }

    public int StatusCode { get; }

    public string Code { get; }

    public string Title { get; }

    public string Detail { get; }

    public IDictionary<string, string[]>? Errors { get; }

    public static AppException Validation(IDictionary<string, string[]> errors, string detail = "Uno o más campos no son válidos.") =>
        new(400, ErrorCodes.ValidationError, "Validation Error", detail, errors);

    public static AppException BadRequest(string code, string title, string detail) =>
        new(400, code, title, detail);

    public static AppException Unauthorized(string code, string detail) =>
        new(401, code, "Unauthorized", detail);

    public static AppException Forbidden(string code, string detail) =>
        new(403, code, "Forbidden", detail);

    public static AppException NotFound(string code, string detail) =>
        new(404, code, "Not Found", detail);

    public static AppException Conflict(string code, string detail) =>
        new(409, code, "Conflict", detail);
}
