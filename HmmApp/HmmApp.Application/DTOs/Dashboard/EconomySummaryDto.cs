using HmmApp.Application.Common;

namespace HmmApp.Application.DTOs.Dashboard;

public sealed record EconomySummaryDto(
    long EconomyId,
    EconomyScope Scope,
    long? HomeId,
    string Label,
    decimal TotalIncome,
    decimal TotalExpenses,
    decimal Balance);
