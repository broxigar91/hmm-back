using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Economy;

public sealed record EconomicEntryDto(
    long Id,
    long EconomyId,
    decimal Value,
    DateOnly Date,
    EconomicEntryType EeType,
    string? Description);
