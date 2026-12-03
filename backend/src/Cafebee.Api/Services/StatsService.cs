using Cafebee.Api.Localization;
using Cafebee.Api.Data;
using Cafebee.Api.DTOs;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Services;

/// <summary>Read-only numbers for the admin dashboard.</summary>
public class StatsService(CafebeeDbContext db, ICafeClock clock) : IStatsService
{
    public async Task<StatsDto> GetAsync(CancellationToken ct = default)
    {
        var today = clock.Today;
        var startOfTodayUtc = clock.StartOfTodayUtc;

        var todaysOrders = await db.Orders.AsNoTracking()
            .Where(o => o.CreatedAt >= startOfTodayUtc)
            .Select(o => new { o.Status, o.Total })
            .ToListAsync(ct);

        var activeOrders = await db.Orders.CountAsync(o =>
            o.Status == OrderStatus.Pending || o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Ready, ct);

        var topRows = await db.OrderItems.AsNoTracking()
            .GroupBy(i => new { i.MenuItemId, i.MenuItemName })
            .Select(g => new { g.Key.MenuItemId, Name = g.Key.MenuItemName, Quantity = g.Sum(i => i.Quantity) })
            .OrderByDescending(t => t.Quantity)
            .Take(5)
            .ToListAsync(ct);

        // Names in the staff member's language (falls back to the name saved with the order).
        var topIds = topRows.Select(t => t.MenuItemId).ToList();
        var menuNames = (await db.MenuItems.AsNoTracking().Where(m => topIds.Contains(m.Id)).ToListAsync(ct))
            .ToDictionary(m => m.Id, m => m.LocalizedName());
        var topItems = topRows
            .Select(t => new TopItemDto(menuNames.GetValueOrDefault(t.MenuItemId, t.Name), t.Quantity))
            .ToList();

        var lowStock = (await db.MenuItems.AsNoTracking()
                .Where(m => m.Stock <= 5)
                .OrderBy(m => m.Stock).ThenBy(m => m.Name)
                .ToListAsync(ct))
            .Select(m => new LowStockItemDto(m.Id, m.LocalizedName(), m.Stock))
            .ToList();

        var ratings = await db.Reviews.Where(r => r.IsApproved).Select(r => r.Rating).ToListAsync(ct);

        return new StatsDto(
            OrdersToday: todaysOrders.Count,
            RevenueToday: todaysOrders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.Total),
            ActiveOrders: activeOrders,
            ReservationsToday: await db.Reservations.CountAsync(r => r.Date == today && r.Status != ReservationStatus.Cancelled, ct),
            PendingReservations: await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending, ct),
            PendingReviews: await db.Reviews.CountAsync(r => !r.IsApproved, ct),
            UnreadMessages: await db.ContactMessages.CountAsync(m => !m.IsRead, ct),
            MenuItems: await db.MenuItems.CountAsync(ct),
            SoldOutItems: await db.MenuItems.CountAsync(m => !m.IsAvailable, ct),
            AverageRating: ratings.Count == 0 ? 0 : Math.Round(ratings.Average(), 1),
            TopItems: topItems,
            LowStock: lowStock);
    }
}
