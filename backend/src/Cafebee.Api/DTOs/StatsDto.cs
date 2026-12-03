namespace Cafebee.Api.DTOs;

public record TopItemDto(string Name, int Quantity);

public record LowStockItemDto(int Id, string Name, int Stock);

public record StatsDto(
    int OrdersToday,
    decimal RevenueToday,
    int ActiveOrders,
    int ReservationsToday,
    int PendingReservations,
    int PendingReviews,
    int UnreadMessages,
    int MenuItems,
    int SoldOutItems,
    double AverageRating,
    IReadOnlyList<TopItemDto> TopItems,
    IReadOnlyList<LowStockItemDto> LowStock);
