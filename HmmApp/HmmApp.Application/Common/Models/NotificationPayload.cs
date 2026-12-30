namespace HmmApp.Application.Common.Models;

public sealed record NotificationPayload(
    string Title,
    string Body,
    string Route,
    string Type,
    DateTimeOffset CreatedAt);
