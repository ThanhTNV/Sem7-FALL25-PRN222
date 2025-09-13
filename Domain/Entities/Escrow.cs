using Domain.Abstractions;
using Domain.Enum;

namespace Domain.Entities;

public class Escrow : BaseEntity
{
    public string Provider { get; set; } = string.Empty; // e.g., name of PSP/escrow
    public decimal HoldAmount { get; set; }
    public decimal Fee { get; set; }
    public EscrowState State { get; set; } = EscrowState.Created;


    public virtual Order Order { get; set; } = default!;
}