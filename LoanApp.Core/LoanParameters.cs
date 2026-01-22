using System;
using LoanApp.Exceptions;

namespace LoanApp.Models;

public sealed class LoanParameters : ICloneable, IEquatable<LoanParameters>
{
    private decimal _principal;
    private decimal _annualInterestRate;
    private int _termMonths;
    private DateTime _startDate;

    public decimal Principal
    {
        get { return _principal; }
        set
        {
            if (value <= 0)
            {
                throw new InvalidLoanParametersException("Kwota musi być > 0.");
            }
            _principal = value;
        }
    }

    public decimal AnnualInterestRate
    {
        get { return _annualInterestRate; }
        set
        {
            if (value < 0)
            {
                throw new InvalidLoanParametersException("Oprocentowanie nie może być ujemne.");
            }
            _annualInterestRate = value;
        }
    }

    public int TermMonths
    {
        get { return _termMonths; }
        set
        {
            if (value <= 0)
            {
                throw new InvalidLoanParametersException("Okres (miesiące) musi być > 0.");
            }
            _termMonths = value;
        }
    }

    public DateTime StartDate
    {
        get { return _startDate; }
        set
        {
            if (value < new DateTime(2000, 1, 1))
            {
                throw new InvalidLoanParametersException("Data startu jest zbyt wczesna.");
            }
            _startDate = value.Date;
        }
    }

    public object Clone()
    {
        LoanParameters copy = new LoanParameters();
        copy.Principal = this.Principal;
        copy.AnnualInterestRate = this.AnnualInterestRate;
        copy.TermMonths = this.TermMonths;
        copy.StartDate = this.StartDate;
        return copy;
    }

    public bool Equals(LoanParameters? other)
    {
        if (other == null) return false;

        if (Principal != other.Principal) return false;
        if (AnnualInterestRate != other.AnnualInterestRate) return false;
        if (TermMonths != other.TermMonths) return false;
        if (StartDate != other.StartDate) return false;

        return true;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as LoanParameters);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Principal, AnnualInterestRate, TermMonths, StartDate);
    }
}
