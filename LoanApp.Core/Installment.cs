using System;

namespace LoanApp.Models;

public sealed class Installment : IComparable<Installment>, IEquatable<Installment>
{
    public int Number { get; set; }
    public DateTime Date { get; set; }
    public decimal CapitalPart { get; set; }
    public decimal InterestPart { get; set; }
    public decimal Total { get; set; }
    public decimal RemainingBalance { get; set; }

    public int CompareTo(Installment? other)
    {
        if (other == null) return 1;
        return Number.CompareTo(other.Number);
    }

    public bool Equals(Installment? other)
    {
        if (other == null) return false;

        if (Number != other.Number) return false;
        if (Date != other.Date) return false;
        if (CapitalPart != other.CapitalPart) return false;
        if (InterestPart != other.InterestPart) return false;
        if (Total != other.Total) return false;
        if (RemainingBalance != other.RemainingBalance) return false;

        return true;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Installment);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Number, Date, CapitalPart, InterestPart, Total, RemainingBalance);
    }
}
