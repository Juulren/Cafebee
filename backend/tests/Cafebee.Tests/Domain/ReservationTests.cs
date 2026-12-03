using Cafebee.Api.Exceptions;
using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Tests.Domain;

public class ReservationTests
{
    [Fact]
    public void NewReservation_IsPendingWithACode()
    {
        var reservation = new Reservation();

        Assert.Equal(ReservationStatus.Pending, reservation.Status);
        Assert.Equal(ReferenceCode.Length, reservation.Code.Length);
    }

    [Fact]
    public void Confirm_AfterCancel_IsRejected()
    {
        var reservation = new Reservation();
        reservation.Cancel();

        Assert.Throws<BusinessRuleException>(reservation.Confirm);
    }

    [Fact]
    public void ChangeStatus_BackToPending_IsRejected()
    {
        var reservation = new Reservation();
        reservation.Confirm();

        Assert.Throws<BusinessRuleException>(() => reservation.ChangeStatus(ReservationStatus.Pending));
    }

    [Fact]
    public void ReferenceCodes_AreReadableAndUnique()
    {
        var codes = Enumerable.Range(0, 500).Select(_ => ReferenceCode.New()).ToList();

        Assert.Equal(codes.Count, codes.Distinct().Count());
        Assert.All(codes, c => Assert.DoesNotMatch("[01IO]", c));
    }
}
