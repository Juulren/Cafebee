using Cafebee.Api.Localization;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Api.Models;

public class Reservation : BaseEntity
{
    public string Code { get; private set; } = ReferenceCode.New();
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public int PartySize { get; set; }
    public string? Notes { get; set; }
    public ReservationStatus Status { get; private set; } = ReservationStatus.Pending;

    public void Confirm()
    {
        if (Status == ReservationStatus.Cancelled)
            throw new BusinessRuleException(Messages.Get("A cancelled reservation cannot be confirmed."));
        Status = ReservationStatus.Confirmed;
    }

    public void Cancel() => Status = ReservationStatus.Cancelled;

    public void ChangeStatus(ReservationStatus next)
    {
        switch (next)
        {
            case ReservationStatus.Confirmed: Confirm(); break;
            case ReservationStatus.Cancelled: Cancel(); break;
            case ReservationStatus.Pending when Status != ReservationStatus.Pending:
                throw new BusinessRuleException(Messages.Get("A reservation cannot go back to Pending."));
        }
    }
}
