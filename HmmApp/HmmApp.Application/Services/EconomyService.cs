using HmmApp.Application.Common;
using HmmApp.Application.DTOs.Dashboard;
using HmmApp.Application.DTOs.Economy;
using HmmApp.Application.Services.Interfaces;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Domain.Entities;
using HmmApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HmmApp.Application.Services;

public sealed class EconomyService : IEconomyService
{
    private const decimal MaxEntryValue = 9999999999.99m;

    private readonly IHmmDbContext _dbContext;

    public EconomyService(IHmmDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<EconomySummaryDto>> GetEconomiesAsync(long userId, CancellationToken cancellationToken)
    {
        var homeIds = await _dbContext.HomeUsers
            .AsNoTracking()
            .Where(hu => hu.UserId == userId)
            .Select(hu => hu.HomeId)
            .ToListAsync(cancellationToken);

        var economies = await _dbContext.Economies
            .AsNoTracking()
            .Where(e => e.UserId == userId || (e.HomeId != null && homeIds.Contains(e.HomeId.Value)))
            .Include(e => e.Home)
            .Include(e => e.EconomicEntries)
            .ToListAsync(cancellationToken);

        return economies
            .OrderBy(e => e.UserId != null ? 0 : 1)
            .ThenBy(e => e.Home != null ? e.Home.Name : string.Empty)
            .Select(MapSummary)
            .ToList();
    }

    public async Task<EconomySummaryDto> GetEconomyByIdAsync(long userId, long economyId, CancellationToken cancellationToken)
    {
        var economy = await EnsureEconomyAccessAsync(userId, economyId, includeEntries: true, cancellationToken);
        return MapSummary(economy);
    }

    public async Task<EconomySummaryDto> CreateEconomyAsync(
        long userId,
        CreateEconomyRequest request,
        CancellationToken cancellationToken)
    {
        if (request.HomeId is null)
        {
            var exists = await _dbContext.Economies
                .AnyAsync(e => e.UserId == userId, cancellationToken);
            if (exists)
            {
                throw AppException.Conflict(ErrorCodes.EconomyAlreadyExists, "Ya existe una economía personal para este usuario.");
            }

            var economy = new Economy { UserId = userId, HomeId = null };
            _dbContext.Economies.Add(economy);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new EconomySummaryDto(economy.Id, EconomyScope.Personal, null, "Economía personal", 0m, 0m, 0m);
        }

        var homeId = request.HomeId.Value;
        var home = await _dbContext.Homes
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == homeId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Hogar no encontrado.");

        var isMember = await _dbContext.HomeUsers
            .AnyAsync(hu => hu.HomeId == homeId && hu.UserId == userId, cancellationToken);
        if (!isMember)
        {
            throw AppException.Forbidden(ErrorCodes.NotHomeMember, "No perteneces a este hogar.");
        }

        var homeEconomyExists = await _dbContext.Economies
            .AnyAsync(e => e.HomeId == homeId, cancellationToken);
        if (homeEconomyExists)
        {
            throw AppException.Conflict(ErrorCodes.EconomyAlreadyExists, "Ya existe una economía para este hogar.");
        }

        var homeEconomy = new Economy { HomeId = homeId, UserId = null };
        _dbContext.Economies.Add(homeEconomy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new EconomySummaryDto(homeEconomy.Id, EconomyScope.Home, home.Id, home.Name, 0m, 0m, 0m);
    }

    public async Task<IReadOnlyList<EconomicEntryDto>> GetEntriesAsync(
        long userId,
        long economyId,
        DateOnly? from,
        DateOnly? to,
        EconomicEntryType? eeType,
        CancellationToken cancellationToken)
    {
        await EnsureEconomyAccessAsync(userId, economyId, includeEntries: false, cancellationToken);

        var query = _dbContext.EconomicEntries
            .AsNoTracking()
            .Where(en => en.EconomyId == economyId);

        if (from.HasValue)
        {
            query = query.Where(en => en.Date >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(en => en.Date <= to.Value);
        }

        if (eeType.HasValue)
        {
            query = query.Where(en => en.EEType == eeType.Value);
        }

        return await query
            .OrderByDescending(en => en.Date)
            .ThenByDescending(en => en.Id)
            .Select(en => new EconomicEntryDto(
                en.Id,
                en.EconomyId,
                en.Value,
                en.Date,
                en.EEType,
                en.Description))
            .ToListAsync(cancellationToken);
    }

    public async Task<EconomicEntryDto> CreateEntryAsync(
        long userId,
        long economyId,
        CreateEconomicEntryRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureEconomyAccessAsync(userId, economyId, includeEntries: false, cancellationToken);

        var description = ValidateEntryFields(request.Value, request.EeType, request.Description);

        var entry = new EconomicEntry
        {
            EconomyId = economyId,
            Value = Math.Round(request.Value, 2, MidpointRounding.AwayFromZero),
            Date = request.Date,
            EEType = request.EeType!.Value,
            Description = description
        };

        _dbContext.EconomicEntries.Add(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new EconomicEntryDto(entry.Id, entry.EconomyId, entry.Value, entry.Date, entry.EEType, entry.Description);
    }

    public async Task<EconomicEntryDto> UpdateEntryAsync(
        long userId,
        long economyId,
        long entryId,
        UpdateEconomicEntryRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureEconomyAccessAsync(userId, economyId, includeEntries: false, cancellationToken);

        var entry = await _dbContext.EconomicEntries
            .FirstOrDefaultAsync(en => en.Id == entryId && en.EconomyId == economyId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Movimiento económico no encontrado.");

        var description = ValidateEntryFields(request.Value, request.EeType, request.Description);

        entry.Value = Math.Round(request.Value, 2, MidpointRounding.AwayFromZero);
        entry.Date = request.Date;
        entry.EEType = request.EeType!.Value;
        entry.Description = description;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new EconomicEntryDto(entry.Id, entry.EconomyId, entry.Value, entry.Date, entry.EEType, entry.Description);
    }

    public async Task DeleteEntryAsync(
        long userId,
        long economyId,
        long entryId,
        CancellationToken cancellationToken)
    {
        await EnsureEconomyAccessAsync(userId, economyId, includeEntries: false, cancellationToken);

        var entry = await _dbContext.EconomicEntries
            .FirstOrDefaultAsync(en => en.Id == entryId && en.EconomyId == economyId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Movimiento económico no encontrado.");

        _dbContext.EconomicEntries.Remove(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Economy> EnsureEconomyAccessAsync(
        long userId,
        long economyId,
        bool includeEntries,
        CancellationToken cancellationToken)
    {
        IQueryable<Economy> query = _dbContext.Economies.AsNoTracking().Include(e => e.Home);
        if (includeEntries)
        {
            query = query.Include(e => e.EconomicEntries);
        }

        var economy = await query.FirstOrDefaultAsync(e => e.Id == economyId, cancellationToken)
            ?? throw AppException.NotFound(ErrorCodes.NotFound, "Economía no encontrada.");

        if (economy.UserId == userId)
        {
            return economy;
        }

        if (economy.HomeId.HasValue)
        {
            var isMember = await _dbContext.HomeUsers
                .AnyAsync(hu => hu.HomeId == economy.HomeId.Value && hu.UserId == userId, cancellationToken);
            if (isMember)
            {
                return economy;
            }
        }

        throw AppException.Forbidden(ErrorCodes.EconomyAccessDenied, "No tienes acceso a esta economía.");
    }

    private static string? ValidateEntryFields(decimal value, EconomicEntryType? eeType, string? rawDescription)
    {
        var errors = new Dictionary<string, List<string>>();

        if (value <= 0 || value > MaxEntryValue)
        {
            ValidationHelper.AddError(errors, "value", "El importe debe ser mayor que 0 y menor o igual a 9999999999.99.");
        }

        if (!eeType.HasValue || !Enum.IsDefined(eeType.Value))
        {
            ValidationHelper.AddError(errors, "eeType", "El tipo de movimiento económico no es válido.");
        }

        var description = string.IsNullOrWhiteSpace(rawDescription) ? null : rawDescription.Trim();
        if (description is not null && description.Length > 300)
        {
            ValidationHelper.AddError(errors, "description", "La descripción no puede superar los 300 caracteres.");
        }

        ValidationHelper.ThrowIfAny(errors);
        return description;
    }

    private static EconomySummaryDto MapSummary(Economy economy)
    {
        var totalIncome = economy.EconomicEntries
            .Where(en => en.EEType == EconomicEntryType.Income)
            .Sum(en => en.Value);
        var totalExpenses = economy.EconomicEntries
            .Where(en => en.EEType != EconomicEntryType.Income)
            .Sum(en => en.Value);
        var scope = economy.UserId != null ? EconomyScope.Personal : EconomyScope.Home;
        var label = economy.UserId != null ? "Economía personal" : (economy.Home?.Name ?? "Hogar");

        return new EconomySummaryDto(
            economy.Id,
            scope,
            economy.HomeId,
            label,
            totalIncome,
            totalExpenses,
            totalIncome - totalExpenses);
    }
}
