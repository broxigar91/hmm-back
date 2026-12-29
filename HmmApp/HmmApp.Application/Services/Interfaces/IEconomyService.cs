using HmmApp.Application.DTOs.Dashboard;
using HmmApp.Application.DTOs.Economy;
using HmmApp.Domain.Enums;

namespace HmmApp.Application.Services.Interfaces;

public interface IEconomyService
{
    Task<IReadOnlyList<EconomySummaryDto>> GetEconomiesAsync(long userId, CancellationToken cancellationToken);

    Task<EconomySummaryDto> GetEconomyByIdAsync(long userId, long economyId, CancellationToken cancellationToken);

    Task<EconomySummaryDto> CreateEconomyAsync(long userId, CreateEconomyRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<EconomicEntryDto>> GetEntriesAsync(
        long userId,
        long economyId,
        DateOnly? from,
        DateOnly? to,
        EconomicEntryType? eeType,
        CancellationToken cancellationToken);

    Task<EconomicEntryDto> CreateEntryAsync(
        long userId,
        long economyId,
        CreateEconomicEntryRequest request,
        CancellationToken cancellationToken);

    Task<EconomicEntryDto> UpdateEntryAsync(
        long userId,
        long economyId,
        long entryId,
        UpdateEconomicEntryRequest request,
        CancellationToken cancellationToken);

    Task DeleteEntryAsync(
        long userId,
        long economyId,
        long entryId,
        CancellationToken cancellationToken);
}
