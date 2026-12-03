namespace Cafebee.Api.DTOs;

public record TopItemDto(string Name, int Quantity);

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
    IReadOnlyList<TopItemDto> TopItems);
