using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Economy;

public sealed record UpdateEconomicEntryRequest(
    decimal Value,
    DateOnly Date,
    EconomicEntryType? EeType,
    string? Description);
