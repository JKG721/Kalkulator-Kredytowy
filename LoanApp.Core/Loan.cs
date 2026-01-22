using System;
using System.Collections.Generic;
using LoanApp.Abstractions;
using LoanApp.Models;

namespace LoanApp.Loans;

public abstract class Loan : IScheduleProvider
{
    protected Loan(LoanParameters parameters)
    {
        if (parameters == null)
        {
            throw new ArgumentNullException(nameof(parameters));
        }

        Parameters = parameters;
    }

    public LoanParameters Parameters { get; private set; }

    protected decimal MonthlyRate
    {
        get
        {
            decimal yearly = Parameters.AnnualInterestRate / 100m;
            decimal monthly = yearly / 12m;
            return monthly;
        }
    }

    public abstract List<Installment> GenerateSchedule();

    protected static decimal Round2(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    public virtual string GetDisplayName()
    {
        return GetType().Name;
    }
}
