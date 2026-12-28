namespace HmmApp.Application.DTOs.Homes;

public sealed record HomeDto(
    long Id,
    string Name,
    int MemberCount,
    long? EconomyId);
