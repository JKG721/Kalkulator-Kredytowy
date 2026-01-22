using System;
using System.Collections.Generic;

namespace LoanApp.Models;

public sealed class LoanProject : ICloneable, IEquatable<LoanProject>
{
    public string LoanKind { get; set; } = "AnnuityLoan";
    public LoanParameters Parameters { get; set; } = new LoanParameters();
    public List<Installment> Schedule { get; set; } = new List<Installment>();

    public object Clone()
    {
        LoanProject copy = new LoanProject();
        copy.LoanKind = this.LoanKind;
        copy.Parameters = (LoanParameters)this.Parameters.Clone();

        copy.Schedule = new List<Installment>();
        for (int i = 0; i < this.Schedule.Count; i++)
        {
            Installment x = this.Schedule[i];

            Installment inst = new Installment();
            inst.Number = x.Number;
            inst.Date = x.Date;
            inst.CapitalPart = x.CapitalPart;
            inst.InterestPart = x.InterestPart;
            inst.Total = x.Total;
            inst.RemainingBalance = x.RemainingBalance;

            copy.Schedule.Add(inst);
        }

        return copy;
    }

    public bool Equals(LoanProject? other)
    {
        if (other == null) return false;

        if (LoanKind != other.LoanKind) return false;
        if (!Parameters.Equals(other.Parameters)) return false;

        if (Schedule == null && other.Schedule == null) return true;
        if (Schedule == null || other.Schedule == null) return false;
        if (Schedule.Count != other.Schedule.Count) return false;

        for (int i = 0; i < Schedule.Count; i++)
        {
            if (!Schedule[i].Equals(other.Schedule[i]))
            {
                return false;
            }
        }

        return true;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as LoanProject);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(LoanKind, Parameters);
    }
}
