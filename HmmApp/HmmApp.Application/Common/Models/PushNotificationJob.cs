namespace HmmApp.Application.Common.Models;

public sealed record PushNotificationJob(
    long UserId,
    NotificationPayload Payload);
