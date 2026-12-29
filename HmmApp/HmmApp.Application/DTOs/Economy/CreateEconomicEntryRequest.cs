using HmmApp.Domain.Enums;

namespace HmmApp.Application.DTOs.Economy;

public sealed record CreateEconomicEntryRequest(
    decimal Value,
    DateOnly Date,
    EconomicEntryType? EeType,
    string? Description);
